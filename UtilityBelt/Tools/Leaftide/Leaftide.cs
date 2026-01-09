using AcClient;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Decal.Filters;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Constants;
using UtilityBelt.Lib.Dungeon;
using UtilityBelt.Lib.Settings;
using UtilityBelt.Scripting.Interop;
using UtilityBelt.Scripting.Lib;
using UtilityBelt.Service.Lib.Settings;
using UtilityBelt.Views;
using WorldObject = Decal.Adapter.Wrappers.WorldObject;

namespace UtilityBelt.Tools.Leaftide {
    [Name("Leaftide")]
    [Summary("Leaftide ILT augmentation tool")]
    [FullDescription("Tool for managing ILT augmentation calculations and planning")]
    public class Leaftide : ToolBase {

        #region Settings

        [Summary("Enable/disable the Leaftide tool")]
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        [Summary("Show/hide the Leaftide window")]
        [Hotkey("WindowVisible", "Toggle Leaftide display")]
        public readonly Setting<bool> WindowVisible = new Setting<bool>(false);

        // Auto-Chunk Aetheria Settings
        [Summary("Enable automatic chunking of Coalesced Aetheria")]
        public readonly Setting<bool> AutoChunkAetheria = new Setting<bool>(false);

        [Summary("Interval in milliseconds between chunk attempts (0 = as fast as possible)")]
        public readonly Setting<int> CheckChunkIntervalMs = new Setting<int>(2000);

        [Summary("Maximum aetheria level to chunk (aetheria above this level will be skipped)")]
        public readonly Setting<int> ChunkUnderLevel = new Setting<int>(4);

        [Summary("Use VTank loot profile rules for aetheria chunking. If enabled, items matching a rule containing 'Chunk Aetheria' will chunk regardless of level. If disabled, only ChunkUnderLevel is used.")]
        public readonly Setting<bool> UseLootProfileForAetheriaChunking = new Setting<bool>(false);

        // Auto-Chunk Corrupted Weapons Settings
        [Summary("Enable automatic chunking of corrupted weapons based on loaded vtank loot profile rules. Will chunk anything matching rule named 'Chunk Corrupted'")]
        public readonly Setting<bool> AutoChunkCorrupted = new Setting<bool>(false);

        // Auto-Clap Settings
        [Summary("Enable automatic clapping of aetheria/trinkets to create enlightened coins")]
        public readonly Setting<bool> AutoClapEnabled = new Setting<bool>(false);

        // Split Arrow Settings
        [Summary("Default target split arrow count for missile weapons (max 10)")]
        public readonly Setting<int> SplitArrowTarget = new Setting<int>(3);

        [Summary("Ignore imbued items when scanning for split arrow weapons")]
        public readonly Setting<bool> SplitArrowIgnoreImbued = new Setting<bool>(true);

        // Jewelry Imbuing Settings
        [Summary("Default selection for Copper material in jewelry imbuing")]
        public readonly Setting<bool> JewelryCopperSelected = new Setting<bool>(false);

        [Summary("Default selection for Silver material in jewelry imbuing")]
        public readonly Setting<bool> JewelrySilverSelected = new Setting<bool>(false);

        [Summary("Default selection for Green Jade material in jewelry imbuing")]
        public readonly Setting<bool> JewelryGreenJadeSelected = new Setting<bool>(false);

        [Summary("Default selection for Tourmaline material in jewelry imbuing")]
        public readonly Setting<bool> JewelryTourmalineSelected = new Setting<bool>(false);

        [Summary("Minimum interval in milliseconds between clap attempts (30 minute minimum recommended)")]
        public readonly Setting<int> CheckClapIntervalMs = new Setting<int>(30 * 60 * 1000);

        // General Settings
        [Summary("Timeout in milliseconds for waiting for chunk/clap results")]
        public readonly Setting<int> TimeoutMs = new Setting<int>(10000);

        [Summary("Enable debug logging for troubleshooting")]
        public readonly Setting<bool> DebugMode = new Setting<bool>(false);

        [Summary("Suppress auto-action notification messages (auto-heal, auto-dispel, etc)")]
        public readonly Setting<bool> SuppressAutoMessages = new Setting<bool>(false);

        #endregion

        // Simplified Auto-Chunk variables
        private bool waitingForChunkResult = false;
        private DateTime lastChunkTime = DateTime.Now;
        private DateTime lastCorruptedChunkTime = DateTime.Now; // Separate timing for corrupted weapons
        private DateTime lastClapTime = DateTime.Now;
        private int lastClapInterval = 0; // Store the actual interval used for clapping
        private DateTime lastPeaceModeLogTime = DateTime.Now; // Throttle peace mode logging
        private bool renderFrameSubscribed = false;
        private int retryCount = 0;
        private const int MaxRetries = 3;
        
        // Add clap result tracking
        private bool waitingForClapResult = false;
        private DateTime clapAttemptTime = DateTime.MinValue;
        
        // Item tracking queues - reduce inventory scans
        private List<WorldObject> clappableItems = new List<WorldObject>();
        private List<WorldObject> chunkableAetheria = new List<WorldObject>();
        private List<WorldObject> chunkableCorruptedWeapons = new List<WorldObject>();
        private DateTime lastInventoryScan = DateTime.MinValue;
        private const int INVENTORY_SCAN_COOLDOWN_MS = 60000; // Only scan inventory every 60 seconds max

        // Performance optimization: State management and event subscription
        private bool canClap = false;
        private bool canChunk = false;
        private bool canChunkCorrupted = false;
        //private bool needsInventoryRescan = true; // Start true to scan on first run
        private bool isInventoryEventSubscribed = false;

        public Leaftide(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            try {
                if (UB.WorldName != "InfiniteLeaftide" && !UB.Plugin.ForceLeaftideFeatures.Value) return;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
            base.Init();

            try {
                // Listen for window visibility changes
                WindowVisible.Changed += WindowVisible_Changed;

                // Listen for tool enable/disable
                Enabled.Changed += Enabled_Changed;
                
                // Initialize queues with current inventory
                InitializeQueues();

                // Set initial state - delay to ensure view is ready
                var initTimer = new System.Windows.Forms.Timer();
                initTimer.Interval = 1000; // Wait 1 second for view to be ready
                initTimer.Tick += (s, e) => {
                    initTimer.Stop();
                    initTimer.Dispose();
                    try {
                        Logger.Debug($"Leaftide tool initializing with Enabled={Enabled.Value}, WindowVisible={WindowVisible.Value}");
                        UpdateViewState();
                        AutoChunkAetheria.Changed += (s, e) => UpdateRenderFrameSubscription();
                        AutoClapEnabled.Changed += (s, e) => UpdateRenderFrameSubscription();
                        UpdateRenderFrameSubscription();
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Error in delayed inits: {ex.Message}");
                        Logger.LogException(ex);
                    }
                };
                initTimer.Start();


                // Initialize XP Calculator after Leaftide is fully active
                Logger.Debug("MainView: Initializing XP Calculator after Leaftide activation...");
                UB.XPCalculator.InitAfterLeaftide();
                

            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateEventSubscriptions() {
            bool shouldSubscribe = AutoChunkAetheria.Value || AutoClapEnabled.Value;

            if (shouldSubscribe && !isInventoryEventSubscribed) {
                // Subscribe when features are enabled
                SubscribeToInventoryEvents();
                isInventoryEventSubscribed = true;
                Logger.Debug("[Leaftide] Subscribed to inventory events");
            }
            else if (!shouldSubscribe && isInventoryEventSubscribed) {
                // Unsubscribe when features are disabled
                UnsubscribeFromInventoryEvents();
                isInventoryEventSubscribed = false;
                Logger.Debug("[Leaftide] Unsubscribed from inventory events");
            }
        }

        private void SubscribeToInventoryEvents() {
            try {
                UB.Core.WorldFilter.CreateObject += OnInventoryItemAdded;
                UB.Core.WorldFilter.ReleaseObject += OnInventoryItemRemoved;
                UB.Core.WorldFilter.ChangeObject += OnInventoryItemChanged;
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Error subscribing to inventory events: {ex.Message}");
            }
        }

        private void UnsubscribeFromInventoryEvents() {
            try {
                UB.Core.WorldFilter.CreateObject -= OnInventoryItemAdded;
                UB.Core.WorldFilter.ReleaseObject -= OnInventoryItemRemoved;
                UB.Core.WorldFilter.ChangeObject -= OnInventoryItemChanged;
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Error unsubscribing from inventory events: {ex.Message}");
            }
        }

        private void OnInventoryItemAdded(object sender, CreateObjectEventArgs e) {
            // Only process items that are actually in our inventory (including sidepacks)
            if (IsItemInPlayerInventory(e.New) && IsRelevantItem(e.New)) {
                AddToClappableQueue(e.New);
                AddToChunkableQueue(e.New);
                Logger.Debug($"[Leaftide] Relevant inventory item added to queues: {e.New.Name}");
            }
        }

        private void OnInventoryItemRemoved(object sender, ReleaseObjectEventArgs e) {
            // Only process items that were in our inventory (including sidepacks)
            if (IsItemInPlayerInventory(e.Released) && IsRelevantItem(e.Released)) {
                RemoveFromQueues(e.Released.Id);
                Logger.Debug($"[Leaftide] Relevant inventory item removed from queues: {e.Released.Name}");
            }
        }

        private void OnInventoryItemChanged(object sender, ChangeObjectEventArgs e) {
            // Only process items that are actually in our inventory (including sidepacks)
            if (IsItemInPlayerInventory(e.Changed) && IsRelevantItem(e.Changed)) {
                // Re-add to ensure we have the latest data
                RemoveFromQueues(e.Changed.Id);
                AddToClappableQueue(e.Changed);
                AddToChunkableQueue(e.Changed);
                Logger.Debug($"[Leaftide] Relevant inventory item updated in queues: {e.Changed.Name}");
            }
        }

        private bool IsItemInPlayerInventory(WorldObject obj) {
            if (obj == null) return false;
            
            try {
                // Check if the item is in our inventory by comparing against the actual inventory list
                // This ensures we catch items in main pack, sidepacks, and any other containers we own
                var inv = UB.Core.WorldFilter.GetInventory();
                return inv.Any(invItem => invItem.Id == obj.Id);
            }
            catch (Exception ex) {
                Logger.Debug($"[Leaftide] Error checking if item is in inventory: {ex.Message}");
                return false;
            }
        }

        private bool IsRelevantItem(WorldObject obj) {
            if (obj == null) return false;

            // Check if this is an aetheria, trinket, aetheria chunks, or corrupted weapon
            return obj.Name == "Coalesced Aetheria" ||
                   obj.Name == "Aetheria" ||
                   obj.Name == "Ancient Empyrean Trinket" ||
                   obj.Name == "Ancient Falatacot Trinket" ||
                   obj.Name == "Red Aetheria Chunk" ||
                   obj.Name == "Blue Aetheria Chunk" ||
                   (obj.Name.IndexOf("Corrupted", StringComparison.OrdinalIgnoreCase) >= 0 && 
                    (obj.ObjectClass == ObjectClass.MissileWeapon || obj.ObjectClass == ObjectClass.MeleeWeapon));
        }

        private void AddToClappableQueue(WorldObject obj) {
            if (obj.Name == "Coalesced Aetheria" || 
                obj.Name == "Ancient Empyrean Trinket" || 
                obj.Name == "Ancient Falatacot Trinket" ||
                obj.Name == "Red Aetheria Chunk" ||
                obj.Name == "Blue Aetheria Chunk") {
                
                if (!clappableItems.Any(i => i.Id == obj.Id)) {
                    clappableItems.Add(obj);
                    Logger.Debug($"[Leaftide] Added to clappable queue: {obj.Name} (ID: {obj.Id})");
                    // Update action flags immediately when adding new items
                    UpdateActionFlags();
                }
            }
        }
        
        private void AddToChunkableQueue(WorldObject obj) {
            // Accept both "Coalesced Aetheria" (unleveled) and "Aetheria" (leveled)
            if (obj.Name == "Coalesced Aetheria" || obj.Name == "Aetheria") {
                if (!chunkableAetheria.Any(i => i.Id == obj.Id)) {
                    chunkableAetheria.Add(obj);
                    Logger.Debug($"[Leaftide] Added to aetheria chunk queue: {obj.Name} (ID: {obj.Id})");
                    // Update action flags immediately when adding new items
                    UpdateActionFlags();
                }
            } else if (obj.Name.IndexOf("Corrupted", StringComparison.OrdinalIgnoreCase) >= 0 &&
                       (obj.ObjectClass == ObjectClass.MissileWeapon || obj.ObjectClass == ObjectClass.MeleeWeapon)) {
                if (!chunkableCorruptedWeapons.Any(i => i.Id == obj.Id)) {
                    chunkableCorruptedWeapons.Add(obj);
                    Logger.Debug($"[Leaftide] Added to corrupted weapon chunk queue: {obj.Name} (ID: {obj.Id})");
                    // Update action flags immediately when adding new items
                    UpdateActionFlags();
                }
            }
        }
        
        private void RemoveFromQueues(int objectId) {
            clappableItems.RemoveAll(i => i.Id == objectId);
            chunkableAetheria.RemoveAll(i => i.Id == objectId);
            chunkableCorruptedWeapons.RemoveAll(i => i.Id == objectId);
        }
        
        private void InitializeQueues() {
            try {
                var inv = UB.Core.WorldFilter.GetInventory();
                
                foreach (var item in inv) {
                    AddToClappableQueue(item);
                    AddToChunkableQueue(item);
                }
                
                Logger.Debug($"[Leaftide] Queues initialized - Clappable: {clappableItems.Count}, Aetheria: {chunkableAetheria.Count}, Corrupted: {chunkableCorruptedWeapons.Count}");
            }
            catch (Exception ex) {
                Logger.Debug($"[Leaftide] Error initializing queues: {ex.Message}");
            }
        }
        
        private void ValidateQueues() {
            // Remove items that no longer exist in inventory
            var inv = UB.Core.WorldFilter.GetInventory();
            var validIds = inv.Select(i => i.Id).ToHashSet();
            
            clappableItems.RemoveAll(i => !validIds.Contains(i.Id));
            chunkableAetheria.RemoveAll(i => !validIds.Contains(i.Id));
            chunkableCorruptedWeapons.RemoveAll(i => !validIds.Contains(i.Id));
            
            // Clean up corrupted weapons queue - remove any non-weapon items that might have been added before the fix
            chunkableCorruptedWeapons.RemoveAll(i => 
                i.ObjectClass != ObjectClass.MissileWeapon && i.ObjectClass != ObjectClass.MeleeWeapon);
            
            // Re-validate corrupted weapons against loot profile rules
            var weaponsToRemove = chunkableCorruptedWeapons.Where(i => !ShouldChunkCorruptedWeapon(i)).ToList();
            foreach (var weapon in weaponsToRemove) {
                Logger.Debug($"[Leaftide] Removing corrupted weapon from chunk queue (loot profile rule changed): {weapon.Name}");
                chunkableCorruptedWeapons.Remove(weapon);
            }
            
            // Re-validate aetheria against loot profile rules (only for items with ID data)
            var aetheriaToRemove = chunkableAetheria.Where(i => i.HasIdData && !ShouldChunkAetheria(i)).ToList();
            foreach (var aetheria in aetheriaToRemove) {
                Logger.Debug($"[Leaftide] Removing aetheria from chunk queue (no longer matches criteria): {aetheria.Name}");
                chunkableAetheria.Remove(aetheria);
            }
            
            // Re-validate items that now have ID data
            RevalidateItemsWithNewData();
        }
        
        private void RevalidateItemsWithNewData() {
            bool needsActionFlagUpdate = false;
            
            // Check aetheria that now have ID data
            var aetheriaToRevalidate = chunkableAetheria.Where(i => !i.HasIdData).ToList();
            foreach (var item in aetheriaToRevalidate) {
                if (item.HasIdData) {
                    Logger.Debug($"[Leaftide] {item.Name} now has ID data, re-validating");
                    needsActionFlagUpdate = true;
                } else {
                    // Request data for items that still don't have it
                    Logger.Debug($"[Leaftide] Requesting ID data for {item.Name}");
                    UB.Assessor.Request(item.Id);
                }
            }
            
            // Check corrupted weapons that now have ID data
            var weaponsToRevalidate = chunkableCorruptedWeapons.Where(i => !i.HasIdData).ToList();
            foreach (var item in weaponsToRevalidate) {
                if (item.HasIdData) {
                    Logger.Debug($"[Leaftide] {item.Name} now has ID data, re-validating");
                    needsActionFlagUpdate = true;
                } else {
                    // Request data for items that still don't have it
                    Logger.Debug($"[Leaftide] Requesting ID data for {item.Name}");
                    UB.Assessor.Request(item.Id);
                }
            }
            
            // If any items got new data, update action flags immediately
            if (needsActionFlagUpdate) {
                Logger.Debug("[Leaftide] Items with new data detected, updating action flags");
                UpdateActionFlags();
            }
        }
        
        private bool IsValidCorruptedWep(WorldObject obj) {
            try {
                Logger.Debug($"[Leaftide] IsValidCorruptedWep called for: {obj.Name}");
                
                // Must be a corrupted weapon
                if (obj.Name.IndexOf("Corrupted", StringComparison.OrdinalIgnoreCase) < 0) {
                    Logger.Debug($"[Leaftide] Rejected {obj.Name} - not a corrupted weapon");
                    return false;
                }
                
                // Must be a weapon
                if (obj.ObjectClass != ObjectClass.MissileWeapon && obj.ObjectClass != ObjectClass.MeleeWeapon) {
                    Logger.Debug($"[Leaftide] Rejected {obj.Name} - not a weapon (ObjectClass: {obj.ObjectClass})");
                    return false;
                }
                
                // Never chunk items with bool value 9030 = true
                if (obj.Values((BoolValueKey)9030, false)) {
                    Logger.Debug($"[Leaftide] Rejected {obj.Name} - has never chunk flag (9030=true)");
                    return false;
                }
                
                // Never chunk tinkered items
                if (obj.Values(LongValueKey.NumberTimesTinkered, 0) > 0) {
                    Logger.Debug($"[Leaftide] Rejected {obj.Name} - has been tinkered {obj.Values(LongValueKey.NumberTimesTinkered, 0)} times");
                    return false;
                }
                
                // Must have salvage workmanship > 0
                if (obj.Values(DoubleValueKey.SalvageWorkmanship, 0) <= 0) {
                    Logger.Debug($"[Leaftide] Rejected {obj.Name} - no salvage workmanship");
                    return false;
                }
                
                // Check cleaving logic based on whether it's naturally cleaving or not
                int attackType = obj.Values((LongValueKey)47, 0);
                int cleavingLevel = obj.Values((LongValueKey)292, 0);
                int wieldReq = obj.Values(LongValueKey.WieldReqAttribute, 0);
                
                // Check if it's a two-handed weapon that is NOT naturally cleaving
                bool isTwoHandedCleaving = wieldReq == (int)Skills.TwoHandedCombat && attackType != 2;
                
                Logger.Debug($"[Leaftide] {obj.Name} - WieldReq: {wieldReq}, TwoHandedCombat: {(int)Skills.TwoHandedCombat}, AttackType: {attackType}, isTwoHandedCleaving: {isTwoHandedCleaving}");
                
                // If it's a two-handed cleaving weapon and cleaving > 2, reject
                if (isTwoHandedCleaving && cleavingLevel > 2) {
                    Logger.Debug($"[Leaftide] Rejected {obj.Name} - two-handed cleaving weapon with cleaving > 2");
                    return false;
                }
                
                // If it's a two-handed non-cleaving weapon and cleaving > 1, reject
                if (!isTwoHandedCleaving && cleavingLevel > 1) {
                    Logger.Debug($"[Leaftide] Rejected {obj.Name} - non-two-handed-cleaving weapon with cleaving > 1");
                    return false;
                }
                
                // Log the weapon details for debugging
                Logger.Debug($"[Leaftide] Weapon validation: {obj.Name} - AttackType: {attackType}, Cleaving: {cleavingLevel}, WieldReq: {wieldReq}, Is2HNonCleaving: {isTwoHandedCleaving}");
                
                Logger.Debug($"[Leaftide] Valid corrupted weapon found: {obj.Name} (AttackType: {attackType}, Cleaving: {cleavingLevel}, WieldReq: {wieldReq})");
                return true;
            }
            catch (Exception ex) {
                Logger.Debug($"[Leaftide] Error validating corrupted weapon {obj.Name}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Shared method to check if an item matches a specific loot profile rule.
        /// Uses case-insensitive contains matching (e.g., "Chunk Aetheria" matches "Chunk Aetheria (Level 3+)").
        /// </summary>
        private bool CheckLootProfileRule(WorldObject obj, string requiredRuleName) {
            try {
                if (!obj.HasIdData) {
                    UB.Assessor.Request(obj.Id);
                    return false;
                }
                var result = uTank2.PluginCore.PC.FLootPluginClassifyImmediate(obj.Id);
                bool matches = result.RuleName.IndexOf(requiredRuleName, StringComparison.OrdinalIgnoreCase) >= 0;
                Logger.Debug($"[Leaftide] {obj.Name} loot profile: {result.RuleName} -> Matches '{requiredRuleName}': {matches}");
                return matches;
            }
            catch (Exception ex) {
                Logger.Debug($"[Leaftide] Error checking loot profile for {obj.Name}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Determines if an aetheria item should be chunked based on all criteria including loot profile.
        /// </summary>
        private bool ShouldChunkAetheria(WorldObject obj) {
            try {
                // First check if item has complete data
                if (!obj.HasIdData) {
                    Logger.Debug($"[Leaftide] {obj.Name}: Missing ID data, requesting...");
                    UB.Assessor.Request(obj.Id);
                    return false;
                }

                // Skip equipped or wielded items (but allow items in containers)
                int equippedSlots = obj.Values(LongValueKey.EquippedSlots, 0);
                if (equippedSlots > 0) {
                    Logger.Debug($"[Leaftide] {obj.Name}: Skipping - equipped (EquippedSlots={equippedSlots})");
                    return false;
                }

                // Never chunk items with bool value 9030 = true
                if (obj.Values((BoolValueKey)9030, false)) {
                    Logger.Debug($"[Leaftide] {obj.Name}: Skipping - has never chunk flag (9030=true)");
                    return false;
                }

                // Skip tinkered items
                int tinkered = obj.Values(LongValueKey.NumberTimesTinkered, 0);
                if (tinkered > 0) {
                    Logger.Debug($"[Leaftide] {obj.Name}: Skipping - tinkered {tinkered} times");
                    return false;
                }

                // Must be a gem
                if (obj.ObjectClass != ObjectClass.Gem) {
                    Logger.Debug($"[Leaftide] {obj.Name}: Skipping - not a gem (ObjectClass={obj.ObjectClass})");
                    return false;
                }

                // Check level against ChunkUnderLevel setting
                int level = obj.Values((LongValueKey)319, 0);
                if (level <= 0) {
                    Logger.Debug($"[Leaftide] {obj.Name}: Skipping - invalid level {level}");
                    return false;
                }

                // Check loot profile for "Chunk Aetheria" rule if enabled
                if (UseLootProfileForAetheriaChunking.Value) {
                    bool matchesLootProfile = CheckLootProfileRule(obj, "Chunk Aetheria");
                    
                    if (matchesLootProfile) {
                        // If loot profile matches, allow chunking regardless of level (loot profile is authority)
                        Logger.Debug($"[Leaftide] {obj.Name}: Loot profile matches - should chunk (level={level}, ChunkUnderLevel={ChunkUnderLevel})");
                        return true;
                    }
                }
                
                // If loot profile is disabled or doesn't match, use ChunkUnderLevel check (preserve existing behavior)
                if (level >= ChunkUnderLevel) {
                    Logger.Debug($"[Leaftide] {obj.Name}: Skipping - level {level} is not < ChunkUnderLevel ({ChunkUnderLevel})");
                    return false;
                }

                Logger.Debug($"[Leaftide] {obj.Name}: All checks passed - should chunk (level={level}, ChunkUnderLevel={ChunkUnderLevel})");
                return true;
            }
            catch (Exception ex) {
                Logger.Debug($"[Leaftide] Error checking if should chunk aetheria {obj.Name}: {ex.Message}");
                return false;
            }
        }

        private bool ShouldChunkCorruptedWeapon(WorldObject obj) {
            try {
                // First check if item has complete data
                if (!obj.HasIdData) {
                    Logger.Debug($"[Leaftide] {obj.Name} doesn't have complete data yet, requesting...");
                    UB.Assessor.Request(obj.Id);
                    return false; // Can't make decision without data
                }

                // Skip equipped or wielded weapons (but allow items in containers)
                if (obj.Values(LongValueKey.EquippedSlots, 0) > 0) {
                    Logger.Debug($"[Leaftide] Skipping {obj.Name} - item is equipped or wielded");
                    return false;
                }

                // Never chunk items with bool value 9030 = true
                if (obj.Values((BoolValueKey)9030, false)) {
                    Logger.Debug($"[Leaftide] Skipping {obj.Name} - has never chunk flag (9030=true)");
                    return false;
                }

                // Skip tinkered weapons - they're too valuable to chunk
                if (obj.Values(LongValueKey.NumberTimesTinkered, 0) > 0) {
                    Logger.Debug($"[Leaftide] Skipping tinkered weapon: {obj.Name} (tinkered {obj.Values(LongValueKey.NumberTimesTinkered, 0)} times)");
                    return false;
                }

                // Skip imbued weapons - they're too valuable to chunk
                if (obj.Values(LongValueKey.Imbued, 0) > 0) {
                    Logger.Debug($"[Leaftide] Skipping imbued weapon: {obj.Name}");
                    return false;
                }

                // Check loot profile for "Chunk Corrupted" rule
                return CheckLootProfileRule(obj, "Chunk Corrupted");
            }
            catch (Exception ex) {
                Logger.Debug($"[Leaftide] Error checking loot profile for {obj.Name}: {ex.Message}");
                return false; // Default to not chunking on error
            }
        }

        private void UpdateActionFlags() {
            try {
                Logger.Debug($"[Leaftide] UpdateActionFlags called at {DateTime.Now:HH:mm:ss.fff}");
                
                // Only scan inventory if cooldown has passed or queues are empty
                if ((DateTime.Now - lastInventoryScan).TotalMilliseconds >= INVENTORY_SCAN_COOLDOWN_MS || 
                    !clappableItems.Any() || !chunkableAetheria.Any()) {
                    
                    ValidateQueues();
                    lastInventoryScan = DateTime.Now;
                    Logger.Debug($"[Leaftide] Inventory scan performed - queues validated");
                }
                
                Logger.Debug($"[Leaftide] Starting action flag logic - clappableItems count: {clappableItems.Count}");
                
                // Use queues instead of scanning inventory
                bool hasEmpTrinket = clappableItems.Any(i => i.Name == "Ancient Empyrean Trinket");
                bool hasFalaTrinket = clappableItems.Any(i => i.Name == "Ancient Falatacot Trinket");

                // Initialize aetheria flags
                bool hasRedAetheria = false;
                bool hasBlueAetheria = false;

                // Check for both raw aetheria and aetheria chunks in the clappable items queue
                foreach (var item in clappableItems) {
                    if ((item.Name == "Coalesced Aetheria" || item.Name == "Aetheria") && item.HasIdData) {
                        if (item.Type == 42636 && item.Values((LongValueKey)319, 0) <= 3) {
                            hasRedAetheria = true;
                        }
                        if (item.Type == 42635 && item.Values((LongValueKey)319, 0) <= 3) {
                            hasBlueAetheria = true;
                        }
                    }
                    else if (item.Name == "Red Aetheria Chunk") {
                        hasRedAetheria = true;
                    }
                    else if (item.Name == "Blue Aetheria Chunk") {
                        hasBlueAetheria = true;
                    }
                }
                
                // Check if we have materials AND enough time has passed since last clap
                bool hasMaterials = (hasEmpTrinket && hasRedAetheria) || (hasFalaTrinket && hasBlueAetheria);
                
                // Use centralized clap timing logic
                bool timeHasPassed = ShouldAllowClapping();
                
                canClap = hasMaterials && timeHasPassed;
                
                // Debug the clapping logic
                Logger.Debug($"[Leaftide] Clapping logic debug:");
                Logger.Debug($"[Leaftide]   hasEmpTrinket: {hasEmpTrinket}");
                Logger.Debug($"[Leaftide]   hasFalaTrinket: {hasFalaTrinket}");
                Logger.Debug($"[Leaftide]   hasRedAetheria: {hasRedAetheria}");
                Logger.Debug($"[Leaftide]   hasBlueAetheria: {hasBlueAetheria}");
                Logger.Debug($"[Leaftide]   hasMaterials: {hasMaterials}");
                Logger.Debug($"[Leaftide]   lastClapTime: {lastClapTime}");
                Logger.Debug($"[Leaftide]   lastClapInterval: {lastClapInterval}");
                Logger.Debug($"[Leaftide]   timeHasPassed: {timeHasPassed}");
                Logger.Debug($"[Leaftide]   canClap: {canClap}");

                // Update chunk flag using queues instead of scanning inventory
                // Only check items with ID data to prevent chunking before data is loaded
                bool hasAnyAetheria = chunkableAetheria
                    .Where(a => a.HasIdData)
                    .Any(a => ShouldChunkAetheria(a));
                Logger.Debug($"[Leaftide] About to validate corrupted weapons from queue...");
                bool hasAnyCorruptedWep = chunkableCorruptedWeapons
                    .Where(i => i.HasIdData)
                    .Any(i => IsValidCorruptedWep(i));
                Logger.Debug($"[Leaftide] Finished validating corrupted weapons from queue, result: {hasAnyCorruptedWep}");

                canChunk = hasAnyAetheria && (!AutoClapEnabled.Value || !canClap); // Only chunk if we can't/won't clap
                canChunkCorrupted = hasAnyCorruptedWep && AutoChunkCorrupted.Value;
                
                // Always log corrupted weapon detection status
                Logger.Debug($"[Leaftide] AutoChunkCorrupted setting: {AutoChunkCorrupted.Value}");
                Logger.Debug($"[Leaftide] hasAnyCorruptedWep: {hasAnyCorruptedWep}");
                Logger.Debug($"[Leaftide] canChunkCorrupted: {canChunkCorrupted}");

                Logger.Debug($"[Leaftide] Action flags updated: canClap={canClap}, canChunk={canChunk}, canChunkCorrupted={canChunkCorrupted}");
                
                // Debug queue status
                Logger.Debug($"[Leaftide] Queue status - Clappable: {clappableItems.Count}, Aetheria: {chunkableAetheria.Count}, Corrupted: {chunkableCorruptedWeapons.Count}");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Error updating action flags: {ex.Message}");
            }
        }

        private void UpdateViewState() {
            try {
                Logger.Debug($"UpdateViewState called: Enabled={Enabled.Value}, WindowVisible={WindowVisible.Value}");

                if (UB?.LeaftideView != null) {
                    if (Enabled.Value) {
                        // Tool is enabled - show in bar and handle window visibility
                        //Logger.Debug("Leaftide enabled - showing in bar");
                        UB.LeaftideView.ShowInBar();

                        // Show window if WindowVisible is true
                        if (WindowVisible.Value) {
                            //Logger.Debug("Showing Leaftide window");
                            UB.LeaftideView.Show();
                        }
                        else {
                            //Logger.Debug("Hiding Leaftide window (but keeping in bar)");
                            UB.LeaftideView.Hide();
                        }
                    }
                    else {
                        // Tool is disabled - hide from bar completely (no icon slot)
                        //Logger.Debug("Leaftide disabled - hiding from bar completely");
                        UB.LeaftideView.HideFromBar();
                        UB.LeaftideView.Hide();
                    }
                }
                else {
                    Logger.Debug("UB.LeaftideView is null in UpdateViewState");
                }
            }
            catch (Exception ex) {
                Logger.Debug($"Error in UpdateViewState: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void WindowVisible_Changed(object sender, SettingChangedEventArgs e) {
            try {
                if (UB?.LeaftideView != null && Enabled.Value) {
                    if (WindowVisible.Value) {
                        UB.LeaftideView.Show();
                    }
                    else {
                        UB.LeaftideView.Hide();
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void Enabled_Changed(object sender, SettingChangedEventArgs e) {
            try {
                Logger.Debug($"Leaftide Enabled changed to: {Enabled.Value}");

                if (Enabled.Value) {
                    // Tool was enabled - show in bar and open window
                    Logger.Debug("Leaftide tool was enabled - creating bar icon and opening window");

                    // Set WindowVisible to true so the window openss
                    //WindowVisible.Value = true;

                    // Update view state (this will show bar icon and window)
                    UpdateViewState();
                }
                else {
                    // Tool was disabled - remove from bar completely (removes icon slot)
                    Logger.Debug("Leaftide tool was disabled - removing bar icon completely");
                    if (UB?.LeaftideView != null) {
                        UB.LeaftideView.HideFromBar();
                        UB.LeaftideView.Hide();
                        Logger.Debug("Successfully removed Leaftide from bar");
                    }
                    else {
                        Logger.Debug("ERROR: UB.LeaftideView is null when trying to hide");
                    }

                    // Set WindowVisible to false when disabled
                    Logger.Debug("Setting WindowVisible to false");
                    WindowVisible.Value = false;
                }
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR in Enabled_Changed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        [CommandPattern("chunkdebug", @"^$")]
        public void DoChunkDebug(string command, Match args) {
            long timeWaiting = waitingForChunkResult ? (long)(DateTime.Now - lastChunkTime).TotalMilliseconds : 0;

            Logger.WriteToChat($"[AutoChunk] Debug Info:");
            Logger.WriteToChat($"  Enabled: {AutoChunkAetheria.Value}");
            Logger.WriteToChat($"  Interval: {CheckChunkIntervalMs.Value}ms");
            Logger.WriteToChat($"  Timeout: {TimeoutMs.Value}ms");
            Logger.WriteToChat($"  Waiting for result: {waitingForChunkResult}");
            Logger.WriteToChat($"  Time waiting: {timeWaiting}ms");
            Logger.WriteToChat($"  BusyState: {UB.Core.Actions.BusyState}");
            Logger.WriteToChat($"  Combat mode: {UB.Core.Actions.CombatMode}");
            Logger.WriteToChat($"  Retry count: {retryCount}/{MaxRetries}");
            Logger.WriteToChat($"  canClap: {canClap}");
            Logger.WriteToChat($"  canChunk: {canChunk}");
            //Logger.WriteToChat($"  needsInventoryRescan: {needsInventoryRescan}");

            var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
            var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria" || item.Name == "Aetheria");
            var eligibleAetheria = allAetheria.FirstOrDefault(a => a.ObjectClass == ObjectClass.Gem && a.Values((LongValueKey)319, 0) < ChunkUnderLevel);

            Logger.WriteToChat($"  Hammer found: {hammer != null}");
            Logger.WriteToChat($"  Eligible aetheria found: {eligibleAetheria != null}");
            if (eligibleAetheria != null) {
                Logger.WriteToChat($"  Aetheria level: {eligibleAetheria.Values((LongValueKey)319, 0)}");
            }
        }

        [CommandPattern("chunkreset", @"^$")]
        public void DoChunkReset(string command, Match args) {
            waitingForChunkResult = false;
            retryCount = 0;
            lastChunkTime = DateTime.Now;
            Logger.WriteToChat("[AutoChunk] Manually reset - ready to chunk again");
        }

        [CommandPattern("queuestatus", @"^$")]
        public void DoQueueStatus(string command, Match args) {
            // Simple queue status - removed verbose logging
            Logger.WriteToChat($"[Leaftide] Queue Status:");
            Logger.WriteToChat($"  Clappable Items: {clappableItems.Count}");
            Logger.WriteToChat($"  Chunkable Aetheria: {chunkableAetheria.Count}");
            Logger.WriteToChat($"  Chunkable Corrupted Weapons: {chunkableCorruptedWeapons.Count}");
            
            // Show details of items in each queue
            if (clappableItems.Any()) {
                Logger.WriteToChat($"  Clappable Items Details:");
                foreach (var item in clappableItems) {
                    Logger.WriteToChat($"    - {item.Name} (ID: {item.Id})");
                }
            }
            
            if (chunkableAetheria.Any()) {
                Logger.WriteToChat($"  Chunkable Aetheria Details:");
                foreach (var item in chunkableAetheria) {
                    if (item.HasIdData) {
                        var level = item.Values((LongValueKey)319, 0);
                        var type = item.Type == 42636 ? "Red" : item.Type == 42635 ? "Blue" : "Unknown";
                        Logger.WriteToChat($"    - {item.Name} ({type}, Level: {level})");
                    } else {
                        Logger.WriteToChat($"    - {item.Name} (No ID data yet)");
                    }
                }
            }
            
            if (chunkableCorruptedWeapons.Any()) {
                Logger.WriteToChat($"  Corrupted Weapons Details:");
                foreach (var item in chunkableCorruptedWeapons) {
                    if (item.HasIdData) {
                        var attackType = item.Values((LongValueKey)47, 0);
                        var cleaving = item.Values((LongValueKey)292, 0);
                        var wieldReq = item.Values(LongValueKey.WieldReqAttribute, 0);
                        Logger.WriteToChat($"    - {item.Name} (AttackType: {attackType}, Cleaving: {cleaving}, WieldReq: {wieldReq})");
                    } else {
                        Logger.WriteToChat($"    - {item.Name} (No ID data yet)");
                    }
                }
            }
            
            // Show current action flags
            Logger.WriteToChat($"  Current Status:");
            Logger.WriteToChat($"    canClap: {canClap}");
            Logger.WriteToChat($"    canChunk: {canChunk}");
            Logger.WriteToChat($"    canChunkCorrupted: {canChunkCorrupted}");
            
            // Show last scan time
            Logger.WriteToChat($"  Last Inventory Scan: {lastInventoryScan:HH:mm:ss}");
            Logger.WriteToChat($"  Scan Cooldown: {INVENTORY_SCAN_COOLDOWN_MS/1000}s");

        }

        [CommandPattern("revalidate", @"^$")]
        public void DoRevalidate(string command, Match args) {
            Logger.WriteToChat("[Leaftide] Manually triggering re-validation...");
            RevalidateItemsWithNewData();
            Logger.WriteToChat("[Leaftide] Re-validation complete!");
        }

        [CommandPattern("chunkstatus", @"^$")]
        public void DoChunkStatus(string command, Match args) {
            Logger.WriteToChat("[Leaftide] Chunking Status:");
            Logger.WriteToChat($"  AutoChunkCorrupted enabled: {AutoChunkCorrupted.Value}");
            Logger.WriteToChat($"  canChunkCorrupted: {canChunkCorrupted}");
            Logger.WriteToChat($"  Corrupted weapons in queue: {chunkableCorruptedWeapons.Count}");
            Logger.WriteToChat($"  Valid corrupted weapons: {chunkableCorruptedWeapons.Count(i => IsValidCorruptedWep(i))}");
            Logger.WriteToChat($"  In peace mode: {UB.Core.Actions.CombatMode == CombatState.Peace}");
            Logger.WriteToChat($"  Busy state: {UB.Core.Actions.BusyState}");
            
            if (chunkableCorruptedWeapons.Any()) {
                Logger.WriteToChat("  Corrupted weapons found:");
                foreach (var weapon in chunkableCorruptedWeapons.Take(5)) {
                    Logger.WriteToChat($"    - {weapon.Name} (Valid: {IsValidCorruptedWep(weapon)})");
                }
            }
        }

        [CommandPattern("clapstatus", @"^$")]
        public void DoClapStatus(string command, Match args) {
            // Use the same logic as UpdateActionFlags for consistency
            bool hasEmpTrinket = clappableItems.Any(i => i.Name == "Ancient Empyrean Trinket");
            bool hasFalaTrinket = clappableItems.Any(i => i.Name == "Ancient Falatacot Trinket");
            
            bool hasRedAetheria = false;
            bool hasBlueAetheria = false;
            
            // Check for both raw aetheria and aetheria chunks
            foreach (var item in clappableItems) {
                if ((item.Name == "Coalesced Aetheria" || item.Name == "Aetheria") && item.HasIdData) {
                    if (item.Type == 42636 && item.Values((LongValueKey)319, 0) <= 3) {
                        hasRedAetheria = true;
                    }
                    if (item.Type == 42635 && item.Values((LongValueKey)319, 0) <= 3) {
                        hasBlueAetheria = true;
                    }
                }
                else if (item.Name == "Red Aetheria Chunk") {
                    hasRedAetheria = true;
                }
                else if (item.Name == "Blue Aetheria Chunk") {
                    hasBlueAetheria = true;
                }
            }

            Logger.WriteToChat($"[AutoClap] Status:");
            Logger.WriteToChat($"  Enabled: {AutoClapEnabled.Value}");
            Logger.WriteToChat($"  Interval: {CheckClapIntervalMs.Value}ms");
            Logger.WriteToChat($"  Last clap: {lastClapTime}");
            Logger.WriteToChat($"  Waiting for result: {waitingForClapResult}");
            if (waitingForClapResult) {
                Logger.WriteToChat($"  Clap attempt time: {clapAttemptTime}");
                Logger.WriteToChat($"  Time since attempt: {(DateTime.Now - clapAttemptTime).TotalSeconds:F1}s");
            }
            Logger.WriteToChat($"  BusyState: {UB.Core.Actions.BusyState}");
            Logger.WriteToChat($"  Red Aetheria/Chunks: {hasRedAetheria}");
            Logger.WriteToChat($"  Blue Aetheria/Chunks: {hasBlueAetheria}");
            Logger.WriteToChat($"  Empyrean Trinket: {hasEmpTrinket}");
            Logger.WriteToChat($"  Falatacot Trinket: {hasFalaTrinket}");
            Logger.WriteToChat($"  Can clap: {((hasRedAetheria && hasEmpTrinket) || (hasBlueAetheria && hasFalaTrinket))}");

            // Calculate and show time until next autoclap
            if (AutoClapEnabled.Value && lastClapTime != DateTime.MinValue && lastClapInterval > 0) {
                var timeSinceLastClap = DateTime.Now - lastClapTime;
                var timeRemaining = TimeSpan.FromMilliseconds(lastClapInterval) - timeSinceLastClap;
                
                if (timeRemaining.TotalSeconds > 0) {
                    var minutes = (int)timeRemaining.TotalMinutes;
                    var seconds = (int)(timeRemaining.TotalSeconds % 60);
                    Logger.WriteToChat($"  Next autoclap in: {minutes}m {seconds}s (actual interval: {lastClapInterval/1000}s)");
                } else {
                    Logger.WriteToChat($"  Ready for autoclap now!");
                }
            } else if (AutoClapEnabled.Value && lastClapTime == DateTime.MinValue) {
                Logger.WriteToChat($"  Autoclap enabled but never run yet");
            }
            
            // Use centralized timing logic for consistency
            bool canClapNow = ShouldAllowClapping();
            Logger.WriteToChat($"  Can clap now: {canClapNow}");

            // Show queue counts for debugging
            Logger.WriteToChat($"  Queue counts - Clappable: {clappableItems.Count}, Aetheria: {chunkableAetheria.Count}, Corrupted: {chunkableCorruptedWeapons.Count}");
        }

        private void UpdateRenderFrameSubscription() {
            bool shouldSubscribe = AutoChunkAetheria.Value || AutoClapEnabled.Value || AutoChunkCorrupted.Value;
            if (shouldSubscribe && !renderFrameSubscribed) {
                UB.Core.RenderFrame += Core_RenderFrame_AutoActions;
                UB.Core.ChatBoxMessage += Core_ChatBoxMessage;
                renderFrameSubscribed = true;
                Logger.Debug("[Leaftide] Subscribed to RenderFrame and ChatBoxMessage");
            }
            else if (!shouldSubscribe && renderFrameSubscribed) {
                UB.Core.RenderFrame -= Core_RenderFrame_AutoActions;
                UB.Core.ChatBoxMessage -= Core_ChatBoxMessage;
                renderFrameSubscribed = false;
                Logger.Debug("[Leaftide] Unsubscribed from RenderFrame and ChatBoxMessage");
            }

            // Update inventory event subscriptions as well
            UpdateEventSubscriptions();
        }

        private void Core_RenderFrame_AutoActions(object sender, EventArgs e) {
            // Auto-Chunk Logic - Add timeout fallback with retry
            if (waitingForChunkResult) {
                double timeSinceChunk = (DateTime.Now - lastChunkTime).TotalMilliseconds;

                if (timeSinceChunk > TimeoutMs.Value) {
                    Logger.Debug($"[AutoChunk] Timeout after {TimeoutMs.Value}ms, retry {retryCount + 1}/{MaxRetries}");
                    waitingForChunkResult = false;


                    // Retry if we haven't exceeded max retries
                    if (retryCount < MaxRetries) {
                        retryCount++;
                        Logger.Debug($"[AutoChunk] Retrying chunk attempt {retryCount}/{MaxRetries}");
                        // Don't reset lastChunkTime so it retries immediately
                    }
                    else {
                        Logger.Debug("[AutoChunk] Max retries exceeded, waiting for next interval");
                        retryCount = 0;
                        lastChunkTime = DateTime.Now; // Reset for next interval
                    }
                }
                return; // Don't do anything else while waiting for chunk result
            }

            // Add clap timeout handling
            if (waitingForClapResult) {
                double timeSinceClapAttempt = (DateTime.Now - clapAttemptTime).TotalMilliseconds;
                if (timeSinceClapAttempt > 10000) { // 10 second timeout for clapping
                    Logger.Debug("[AutoClap] Timeout after 10s, assuming clap failed or succeeded silently");
                    waitingForClapResult = false;
                    lastClapTime = DateTime.MinValue; // Allow immediate retry
                    UpdateActionFlags(); // Re-evaluate what's possible
                }
                return; // Don't do anything else while waiting for clap result
            }

            // Only proceed if not busy and at least one auto-action is enabled
            if (UB.Core.Actions.BusyState != 0) {
                return;
            }
            if (!AutoChunkAetheria.Value && !AutoClapEnabled.Value && !AutoChunkCorrupted.Value) {
                return;
            }

            // Priority 1: Auto-Clap (when materials available)
            if (AutoClapEnabled.Value && canClap) {
                if (lastClapTime == DateTime.MinValue) lastClapTime = DateTime.Now;
                
                // Only calculate the interval if we haven't already calculated one for this cycle
                if (lastClapInterval == 0) {
                    int baseInterval = Math.Max(CheckClapIntervalMs.Value, (30 * 60 * 1000));
                    int randomOffset = new Random().Next(-120000, 120001); // ±120 seconds in milliseconds
                    lastClapInterval = baseInterval + randomOffset; // Store the actual interval used
                }
                
                bool shouldClap = lastClapInterval == 0 || (DateTime.Now - lastClapTime).TotalMilliseconds >= lastClapInterval;

                if (shouldClap) {
                    TryClap();
                    return; // Exit early since clapping was attempted
                }
            }


            // Priority 2: Auto-Chunk (only when clapping not possible and in peace mode)
            if (AutoChunkAetheria.Value && canChunk && !waitingForChunkResult) {
                if (lastChunkTime == DateTime.MinValue) lastChunkTime = DateTime.Now;
                // Check if we're in peace mode (CombatMode == Peace)
                bool inPeaceMode = UB.Core.Actions.CombatMode == CombatState.Peace;
                int chunkInterval = Math.Max(CheckChunkIntervalMs.Value, 1000);
                bool shouldChunk = chunkInterval == 0 || (DateTime.Now - lastChunkTime).TotalMilliseconds >= chunkInterval;

                if (shouldChunk) {
                    if (inPeaceMode) {
                        TryChunk();
                        lastChunkTime = DateTime.Now;  // Only update when chunk actually happens
                    }
                    else {
                        // Throttle peace mode logging to avoid spam
                        if ((DateTime.Now - lastPeaceModeLogTime).TotalSeconds >= 5) {
                            Logger.Debug("[AutoChunk] Skipping chunk - not in peace mode (required for safety)");
                            lastPeaceModeLogTime = DateTime.Now;
                        }
                        // Don't update lastChunkTime when skipping
                    }
                }
            }


            // Priority 3: Auto-Chunk Corrupted Weapons (separate timing from regular chunking)
            if (AutoChunkCorrupted.Value && canChunkCorrupted && !waitingForChunkResult) {
                if (lastCorruptedChunkTime == DateTime.MinValue) lastCorruptedChunkTime = DateTime.Now;
                // Check if we're in peace mode (CombatMode == Peace)
                bool inPeaceMode = UB.Core.Actions.CombatMode == CombatState.Peace;
                int chunkInterval = Math.Max(CheckChunkIntervalMs.Value, 1000);
                bool shouldChunk = chunkInterval == 0 || (DateTime.Now - lastCorruptedChunkTime).TotalMilliseconds >= chunkInterval;

                if (shouldChunk) {
                    if (inPeaceMode) {
                        TryChunkCorrupted();
                        lastCorruptedChunkTime = DateTime.Now;  // Only update when chunk actually happens
                    }
                    else {
                        // Throttle peace mode logging to avoid spam
                        if ((DateTime.Now - lastPeaceModeLogTime).TotalSeconds >= 5) {
                            Logger.Debug("[AutoChunk] Skipping chunk - not in peace mode (required for safety)");
                            lastPeaceModeLogTime = DateTime.Now;
                        }
                        // Don't update lastCorruptedChunkTime when skipping
                    }
                }
            }
        }

        private void TryClap() {
            try {
                // Only now do we need to check aetheria levels for clapping (assessment required)
                var inv = UB.Core.WorldFilter.GetInventory();

                // Check for both raw Coalesced Aetheria AND aetheria chunks
                bool hasRed = inv.Any(i => ((i.Name == "Coalesced Aetheria" || i.Name == "Aetheria") && i.Type == 42636 && i.Values((LongValueKey)319, 0) <= 3) ||
                                           i.Name == "Red Aetheria Chunk");
                bool hasBlue = inv.Any(i => ((i.Name == "Coalesced Aetheria" || i.Name == "Aetheria") && i.Type == 42635 && i.Values((LongValueKey)319, 0) <= 3) ||
                                            i.Name == "Blue Aetheria Chunk");

                // Check trinkets again (basic info, no assessment)
                bool hasEmpTrinket = inv.Any(i => i.Name == "Ancient Empyrean Trinket");
                bool hasFalaTrinket = inv.Any(i => i.Name == "Ancient Falatacot Trinket");

                // Only clap if we have both aetheria AND the required trinkets
                bool canClapRed = hasRed && hasEmpTrinket;
                bool canClapBlue = hasBlue && hasFalaTrinket;

                if (canClapRed || canClapBlue) {
                    Logger.Debug("[AutoClap] Materials available, executing /clap all");
                    waitingForClapResult = true;
                    clapAttemptTime = DateTime.Now;
                    UB.Core.Actions.InvokeChatParser("/clap all");
                    // Don't set lastClapTime yet - wait for success confirmation
                    //lastClapInterval = 0; // Reset interval so next cycle calculates a new random offset
                }
                else {
                    // Update flags since clapping conditions changed
                    UpdateActionFlags();
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Error in TryClap: {ex.Message}");
            }
        }

        private void TryChunk() {
            try {
                // Only now do we need to assess aetheria levels for chunking
                var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
                var allAetheria = chunkableAetheria; // Use queue instead of scanning inventory

                // Filter to only items with ID data before checking if they should be chunked
                var aetheriaWithData = allAetheria.Where(a => a.HasIdData).ToList();
                if (aetheriaWithData.Count == 0) {
                    Logger.Debug("[AutoChunk] No aetheria with ID data available yet");
                    return;
                }

                if (UB.Assessor.NeedsInventoryData(aetheriaWithData.Select(a => a.Id))) {
                    Logger.Debug("[AutoChunk] Waiting for aetheria data to load (assessor)");
                    return;
                }

                var eligibleAetheria = aetheriaWithData
                    .Where(a => ShouldChunkAetheria(a))
                    .FirstOrDefault();

                if (hammer != null && eligibleAetheria != null) {
                    UB.Core.Actions.SelectItem(eligibleAetheria.Id);
                    UB.Core.Actions.UseItem(hammer.Id, 1, eligibleAetheria.Id);
                    waitingForChunkResult = true;
                    lastChunkTime = DateTime.Now;
                    Logger.Debug($"[AutoChunk] Attempting chunk (retry {retryCount + 1}/{MaxRetries})");
                }
                else {
                    // Update flags since chunking conditions changed   
                    UpdateActionFlags();
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Error in TryChunk: {ex.Message}");
            }
        }

        private void TryChunkCorrupted() {
            try {
                // Only now do we need to assess aetheria levels for chunking
                var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);

                // Filter to only weapons with ID data before checking if they should be chunked
                var corruptedWep = chunkableCorruptedWeapons
                    .Where(w => w.HasIdData)
                    .FirstOrDefault(); // Use queue instead of scanning inventory
                
                if (hammer != null && corruptedWep != null) {
                    // Double-check loot profile rule before chunking
                    if (ShouldChunkCorruptedWeapon(corruptedWep)) {
                        UB.Core.Actions.SelectItem(corruptedWep.Id);
                        UB.Core.Actions.UseItem(hammer.Id, 1, corruptedWep.Id);
                        waitingForChunkResult = true;
                        lastChunkTime = DateTime.Now;
                        Logger.Debug($"[AutoChunk] Attempting corrupted weapon chunk (retry {retryCount + 1}/{MaxRetries}): {corruptedWep.Name}");
                    } else {
                        Logger.Debug($"[Leaftide] Corrupted weapon no longer matches loot profile rule, removing from queue: {corruptedWep.Name}");
                        chunkableCorruptedWeapons.Remove(corruptedWep);
                        UpdateActionFlags();
                    }
                }
                else {
                    // Update flags since chunking conditions changed   
                    UpdateActionFlags();
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Error in TryChunk: {ex.Message}");
            }
        }

        private void Core_ChatBoxMessage(object sender, Decal.Adapter.ChatTextInterceptEventArgs e) {
            if (waitingForChunkResult && e.Text != null) {
                // Simple success/failure detection for aetheria chunking
                if (e.Text.Contains("You smash the aetheria with the hammer.") ||
                    e.Text.Contains("The two artifacts link together effortlessly.") ||
                    e.Text.Contains("You successfully chunk the aetheria.") ||
                    e.Text.Contains("You fail to chunk the aetheria.") ||
                    e.Text.Contains("The aetheria is too powerful to chunk.") ||
                    e.Text.Contains("You cannot chunk this aetheria.")) {
                    waitingForChunkResult = false;
                    retryCount = 0; // Reset retry count on success/failure
                    UpdateActionFlags();
                    Logger.Debug("[AutoChunk] Aetheria success/failure message detected, resetting waitingForChunkResult and retry count");
                }
                
                // Success/failure detection for corrupted weapon chunking
                if (e.Text.Contains("The corrupted weapon is crushed into a fine powder.") ||
                    e.Text.Contains("You smash the corrupted weapon with the hammer.") ||
                    e.Text.Contains("The corrupted weapon shatters into fragments.") ||
                    e.Text.Contains("You fail to chunk the corrupted weapon.") ||
                    e.Text.Contains("The corrupted weapon is too powerful to chunk.") ||
                    e.Text.Contains("You cannot chunk this corrupted weapon.")) {
                    waitingForChunkResult = false;
                    retryCount = 0; // Reset retry count on success/failure
                    UpdateActionFlags();
                    Logger.Debug("[AutoChunk] Corrupted weapon success/failure message detected, resetting waitingForChunkResult and retry count");
                }
            }
            
            // Add clap result detection
            if (waitingForClapResult && e.Text != null && (
                e.Text.Contains("enlightened coin") || 
                e.Text.Contains("Weakly Enlightened Coins") ||
                e.Text.Contains("Enlightened Coins") ||
                e.Text.Contains("Deposited") && e.Text.Contains("Enlightened Coins") ||
                e.Text.Contains("Deposited") && e.Text.Contains("Weakly Enlightened Coins") ||
                e.Text.Contains("clap") && e.Text.Contains("success") ||
                e.Text.Contains("combine") && e.Text.Contains("success") ||
                e.Text.Contains("Deposited") && e.Text.Contains("Total cost") ||
                e.Text.Contains("Deposited") && e.Text.Contains("pyreals"))) {
                // Clap was successful, reset state and allow chunking
                waitingForClapResult = false;
                lastClapTime = DateTime.Now; // Mark as successful clap
                lastClapInterval = 0; // Reset interval for next cycle
                
                // Refresh queues after successful clap since materials were consumed
                Logger.Debug("[AutoClap] Success message detected, refreshing queues after successful clap");
                // Use a timer to refresh queues after a short delay to ensure inventory is updated
                System.Threading.Timer refreshTimer = null;
                refreshTimer = new System.Threading.Timer(_ => {
                    InitializeQueues(); // Re-scan inventory and rebuild queues
                    UpdateActionFlags(); // Re-evaluate what's possible
                    refreshTimer?.Dispose();
                }, null, 1000, System.Threading.Timeout.Infinite); // 1 second delay
            }
            else if (waitingForClapResult && e.Text != null && (
                e.Text.Contains("items refuse to combine") || 
                e.Text.Contains("don't have the right materials") || 
                e.Text.Contains("cannot combine") ||
                e.Text.Contains("clap") && e.Text.Contains("fail") ||
                e.Text.Contains("combine") && e.Text.Contains("fail") ||
                e.Text.Contains("materials") && e.Text.Contains("insufficient") ||
                e.Text.Contains("not enough") && e.Text.Contains("materials"))) {
                // Clap failed, reset state and allow immediate retry
                waitingForClapResult = false;
                lastClapTime = DateTime.MinValue; // Allow immediate retry
                
                // Refresh queues after failed clap to ensure accurate state
                Logger.Debug("[AutoClap] Failure message detected, refreshing queues and allowing immediate retry");
                // Use a timer to refresh queues after a short delay to ensure inventory is updated
                System.Threading.Timer refreshTimer = null;
                refreshTimer = new System.Threading.Timer(_ => {
                    InitializeQueues(); // Re-scan inventory and rebuild queues
                    UpdateActionFlags(); // Re-evaluate what's possible
                    refreshTimer?.Dispose();
                }, null, 1000, System.Threading.Timeout.Infinite); // 1 second delay
            }
        }

        // Optionally, add a public method to output chunking state for debugging
        public void DoChunkStatusCommand() {
            var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
            var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria" || item.Name == "Aetheria");
            var eligibleAetheria = allAetheria.FirstOrDefault(a => a.ObjectClass == ObjectClass.Gem && a.Values((LongValueKey)319, 0) < ChunkUnderLevel);

            Logger.WriteToChat($"[AutoChunk] Status:");
            Logger.WriteToChat($"  Waiting for result: {waitingForChunkResult}");
            Logger.WriteToChat($"  Last chunk time: {lastChunkTime}");
            Logger.WriteToChat($"  Last clap time: {lastClapTime}");
            Logger.WriteToChat($"  BusyState: {UB.Core.Actions.BusyState}");
            Logger.WriteToChat($"  Hammer found: {hammer != null}");
            Logger.WriteToChat($"  Eligible aetheria found: {eligibleAetheria != null}");
            Logger.WriteToChat($"  RenderFrame subscribed: {renderFrameSubscribed}");
            Logger.WriteToChat($"  Inventory events subscribed: {isInventoryEventSubscribed}");
            Logger.WriteToChat($"  canClap: {canClap}");
            Logger.WriteToChat($"  canChunk: {canChunk}");
        }

        [CommandPattern("refreshqueues", @"^$")]
        public void DoRefreshQueues(string command, Match args) {
            Logger.WriteToChat("[Leaftide] Manually refreshing queues...");
            InitializeQueues();
            UpdateActionFlags();
            Logger.WriteToChat("[Leaftide] Queue refresh complete!");
        }

        [CommandPattern("lootprofilestatus", @"^$")]
        public void DoLootProfileStatus(string command, Match args) {
            Logger.WriteToChat("[Leaftide] Corrupted Weapon Loot Profile Status:");
            Logger.WriteToChat($"  AutoChunkCorrupted Enabled: {AutoChunkCorrupted.Value}");
            Logger.WriteToChat($"  Corrupted Weapons in Queue: {chunkableCorruptedWeapons.Count}");
            Logger.WriteToChat($"  Note: Uses currently loaded VTank loot profile");
            Logger.WriteToChat($"  Rule required: 'Chunk Corrupted'");
        }

        [CommandPattern("debug", @"^(?<enable>on|off)$")]
        public void DoDebug(string command, Match args) {
            bool enable = args.Groups["enable"].Value.ToLower() == "on";
            DebugMode.Value = enable;
            if (enable) {
                Logger.WriteToChat("[Leaftide] Debug mode enabled - detailed logging will be shown");
                Logger.WriteToChat("[Leaftide] Use '/debug off' to disable");
            } else {
                Logger.WriteToChat("[Leaftide] Debug mode disabled");
            }
        }

        // Add centralized clap timing logic
        private bool ShouldAllowClapping() {
            if (lastClapTime == DateTime.MinValue) return true;
            
            // Calculate interval if not already set
            if (lastClapInterval == 0) {
                int baseInterval = Math.Max(CheckClapIntervalMs.Value, (5 * 60 * 1000));
                int randomOffset = new Random().Next(-120000, 120001); // ±120 seconds in milliseconds
                lastClapInterval = baseInterval + randomOffset;
                Logger.Debug($"[Leaftide] Calculated clap interval: {lastClapInterval}ms (base: {baseInterval}ms, random: {randomOffset}ms)");
            }
            
            bool timeHasPassed = (DateTime.Now - lastClapTime).TotalMilliseconds >= lastClapInterval;
            return timeHasPassed;
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue && disposing) {
                try {
                    if (WindowVisible != null) {
                        WindowVisible.Changed -= WindowVisible_Changed;
                    }
                    if (Enabled != null) {
                        Enabled.Changed -= Enabled_Changed;
                    }
                    if (AutoChunkAetheria != null) {
                        AutoChunkAetheria.Changed -= (s, e) => UpdateRenderFrameSubscription();
                    }
                    if (AutoClapEnabled != null) {
                        AutoClapEnabled.Changed -= (s, e) => UpdateRenderFrameSubscription();
                    }
                    // Properly unsubscribe from RenderFrame if subscribed
                    if (renderFrameSubscribed) {
                        UB.Core.RenderFrame -= Core_RenderFrame_AutoActions;
                        UB.Core.ChatBoxMessage -= Core_ChatBoxMessage;
                        renderFrameSubscribed = false;
                    }
                    // Unsubscribe from inventory events
                    UnsubscribeFromInventoryEvents();
                }
                catch (Exception ex) {
                    Logger.LogException(ex);
                }
            }
            base.Dispose(disposing);
        }
    }
}