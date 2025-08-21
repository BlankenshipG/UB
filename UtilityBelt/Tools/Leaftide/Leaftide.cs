using AcClient;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Decal.Filters;
using System;
using System.Configuration;
using System.IO.Ports;
using System.Linq;
using System.Text.RegularExpressions;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Dungeon;
using UtilityBelt.Lib.Settings;
using UtilityBelt.Service.Lib.Settings;
using UtilityBelt.Views;

namespace UtilityBelt.Tools.Leaftide {
    [Name("Leaftide")]
    [Summary("Leaftide ILT augmentation tool")]
    [FullDescription("Tool for managing ILT augmentation calculations and planning")]
    public class Leaftide : ToolBase {

        #region Settings
        [Summary("Enabled")]
        [Hotkey("Leaftide", "Toggle Leaftide display")]
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        [Summary("WindowVisible")]
        [Hotkey("WindowVisible", "Toggle Leaftide display")]
        public readonly Setting<bool> WindowVisible = new Setting<bool>(false);

        [Summary("Enable auto chunking of Coalesced Aetheria")]
        public readonly Setting<bool> AutoChunkAetheria = new Setting<bool>(false);

        [Summary("Interval in ms for auto chunking (0 = as fast as possible)")]
        public readonly Setting<int> CheckChunkIntervalMs = new Setting<int>(2000);

        [Summary("Enable auto clap aetheria/trinkets to create coins")]
        public readonly Setting<bool> AutoClap = new Setting<bool>(false);

        [Summary("Interval in ms for auto clapping (15 minute minimum to not overload server)")]
        public readonly Setting<int> CheckClapIntervalMs = new Setting<int>(15 * 60 * 1000);

        [Summary("Timeout in ms for waiting for chunk result (default: 10000)")]
        public readonly Setting<int> TimeoutMs = new Setting<int>(10000);
        
        [Summary("This is the level aetheria you want to chunk under.")]
        public readonly Setting<int> ChunkUnderLevel = new Setting<int>(4);

        // Auto-Clap settings
        [Summary("Enable auto-clap (combine items for enlightened coins)")]
        public readonly Setting<bool> AutoClapEnabled = new Setting<bool>(false);

        #endregion

        // Simplified Auto-Chunk variables
        private bool waitingForChunkResult = false;
        private DateTime lastChunkTime = DateTime.MinValue;
        private DateTime lastClapTime = DateTime.MinValue;
        private bool renderFrameSubscribed = false;
        private int retryCount = 0;
        private const int MaxRetries = 3;

        // Performance optimization: State management and event subscription
        private bool canClap = false;
        private bool canChunk = false;
        //private bool needsInventoryRescan = true; // Start true to scan on first run
        private bool isInventoryEventSubscribed = false;

        public Leaftide(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            base.Init();

            try {
                // Listen for window visibility changes
                WindowVisible.Changed += WindowVisible_Changed;

                // Listen for tool enable/disable
                Enabled.Changed += Enabled_Changed;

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
            if (IsRelevantItem(e.New)) {
                UpdateActionFlags();
                Logger.Debug($"[Leaftide] Relevant item added: {e.New.Name}");
            }
        }

        private void OnInventoryItemRemoved(object sender, ReleaseObjectEventArgs e) {
            if (IsRelevantItem(e.Released)) {
                UpdateActionFlags();
                Logger.Debug($"[Leaftide] Relevant item removed: {e.Released.Name}");
            }
        }

        private void OnInventoryItemChanged(object sender, ChangeObjectEventArgs e) {
            if (IsRelevantItem(e.Changed)) {
                UpdateActionFlags();
                Logger.Debug($"[Leaftide] Relevant item changed: {e.Changed.Name}");
            }
        }

        private bool IsRelevantItem(WorldObject obj) {
            if (obj == null) return false;

            // Check if this is an aetheria or trinket
            return obj.Name == "Coalesced Aetheria" ||
                   obj.Name == "Ancient Empyrean Trinket" ||
                   obj.Name == "Ancient Falatacot Trinket";
        }

        private void UpdateActionFlags() {
            try {
                bool hasEmpTrinket = false;
                bool hasFalaTrinket = false;
                bool hasRedAetheria = false;
                bool hasBlueAetheria = false;

                var inv = UB.Core.WorldFilter.GetInventory();

                hasEmpTrinket = Util.GetItemCountInInventoryByName("Ancient Empyrean Trinket") > 0;
                hasFalaTrinket = Util.GetItemCountInInventoryByName("Ancient Falatacot Trinket") > 0;


                foreach (var item in inv) {
                        if (item.Name == "Coalesced Aetheria") {
                            if (item.HasIdData) {
                                hasRedAetheria = item.Type == 42636 && item.Values((LongValueKey)319, 0) <= 3;
                                hasBlueAetheria = item.Type == 42635 && item.Values((LongValueKey)319, 0) <= 3;
                            }
                            else {
                                Logger.Debug("Requesting info for " + item.Name.ToString());
                                UB.Assessor.Request(item.Id);
                            }
                        }
                        canClap = (hasEmpTrinket && hasRedAetheria) || (hasFalaTrinket && hasBlueAetheria);
                        if (canClap) break;
                    }

                // Update chunk flag (only basic info needed - no assessment)
                bool hasAnyAetheria = inv.Any(i => i.Name == "Coalesced Aetheria");
                canChunk = hasAnyAetheria && (!AutoClapEnabled.Value || !canClap); // Only chunk if we can't/won't clap

                Logger.Debug($"[Leaftide] Action flags updated: canClap={canClap}, canChunk={canChunk}");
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

        [CommandPattern("chunkstatus", @"^$")]
        public void DoChunkStatus(string command, Match args) {
            DoChunkStatusCommand();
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
            var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");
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

        [CommandPattern("clapstatus", @"^$")]
        public void DoClapStatus(string command, Match args) {
            var inv = UB.Core.WorldFilter.GetInventory();
            bool hasRed = inv.Any(i => i.Name == "Coalesced Aetheria" && i.Type == 42636 && i.Values((LongValueKey)319, 0) <= 3);
            bool hasBlue = inv.Any(i => i.Name == "Coalesced Aetheria" && i.Type == 42635 && i.Values((LongValueKey)319, 0) <= 3);
            bool hasEmpTrinket = inv.Any(i => i.Name == "Ancient Empyrean Trinket");
            bool hasFalaTrinket = inv.Any(i => i.Name == "Ancient Falatacot Trinket");

            // Show all aetheria levels for debugging
            var redAetheria = inv.Where(i => i.Name == "Coalesced Aetheria" && i.Type == 42636).ToList();
            var blueAetheria = inv.Where(i => i.Name == "Coalesced Aetheria" && i.Type == 42635).ToList();

            Logger.WriteToChat($"[AutoClap] Status:");
            Logger.WriteToChat($"  Enabled: {AutoClapEnabled.Value}");
            Logger.WriteToChat($"  Interval: {CheckClapIntervalMs.Value}ms");
            Logger.WriteToChat($"  Last clap: {lastClapTime}");
            Logger.WriteToChat($"  BusyState: {UB.Core.Actions.BusyState}");
            Logger.WriteToChat($"  Red Aetheria (≤3): {hasRed} ({redAetheria.Count} total)");
            Logger.WriteToChat($"  Blue Aetheria (≤3): {hasBlue} ({blueAetheria.Count} total)");
            Logger.WriteToChat($"  Empyrean Trinket: {hasEmpTrinket}");
            Logger.WriteToChat($"  Falatacot Trinket: {hasFalaTrinket}");
            Logger.WriteToChat($"  Can clap: {((hasRed && hasEmpTrinket) || (hasBlue && hasFalaTrinket))}");

            // Show aetheria levels
            if (redAetheria.Any()) {
                var levels = redAetheria.Select(a => a.Values((LongValueKey)319, 0)).OrderBy(l => l);
                Logger.WriteToChat($"  Red Aetheria levels: {string.Join(", ", levels)}");
            }
            if (blueAetheria.Any()) {
                var levels = blueAetheria.Select(a => a.Values((LongValueKey)319, 0)).OrderBy(l => l);
                Logger.WriteToChat($"  Blue Aetheria levels: {string.Join(", ", levels)}");
            }
        }

        private void UpdateRenderFrameSubscription() {
            bool shouldSubscribe = AutoChunkAetheria.Value || AutoClapEnabled.Value;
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

            // Only proceed if not busy and at least one auto-action is enabled
            if (UB.Core.Actions.BusyState != 0) {
                return;
            }
            if (!AutoChunkAetheria.Value && !AutoClapEnabled.Value) {
                return;
            }

            // Priority 1: Auto-Clap (when materials available)
            if (AutoClapEnabled.Value && canClap) {
                if (lastClapTime == DateTime.MinValue) lastClapTime = DateTime.Now;
                int clapInterval = Math.Max(CheckClapIntervalMs.Value, (30 * 60 * 1000));
                bool shouldClap = clapInterval == 0 || (DateTime.Now - lastClapTime).TotalMilliseconds >= clapInterval;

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
                        Logger.Debug("[AutoChunk] Skipping chunk - not in peace mode (required for safety)");
                        // Don't update lastChunkTime when skipping
                    }
                }
            }
        }

        private void TryClap() {
            try {
                // Only now do we need to check aetheria levels for clapping (assessment required)
                var inv = UB.Core.WorldFilter.GetInventory();

                // Check for Red Coalesced Aetheria (Type 42636) - level 3 and below only
                bool hasRed = inv.Any(i => i.Name == "Coalesced Aetheria" && i.Type == 42636 && i.Values((LongValueKey)319, 0) <= 3);
                bool hasBlue = inv.Any(i => i.Name == "Coalesced Aetheria" && i.Type == 42635 && i.Values((LongValueKey)319, 0) <= 3);

                // Check trinkets again (basic info, no assessment)
                bool hasEmpTrinket = inv.Any(i => i.Name == "Ancient Empyrean Trinket");
                bool hasFalaTrinket = inv.Any(i => i.Name == "Ancient Falatacot Trinket");

                // Only clap if we have both aetheria AND the required trinkets
                bool canClapRed = hasRed && hasEmpTrinket;
                bool canClapBlue = hasBlue && hasFalaTrinket;

                if (canClapRed || canClapBlue) {
                    Logger.Debug("[AutoClap] Materials available, executing /clap all");
                    UB.Core.Actions.InvokeChatParser("/clap all");
                    lastClapTime = DateTime.Now;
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
                var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");

                if (UB.Assessor.NeedsInventoryData(allAetheria.Select(a => a.Id))) {
                    Logger.Debug("[AutoChunk] Waiting for aetheria data to load (assessor)");
                    return;
                }

                var eligibleAetheria = allAetheria
                    .Where(a => a.ObjectClass == ObjectClass.Gem)
                    .Select(a => new { Obj = a, Level = a.Values((LongValueKey)319, 0) })
                    .Where(x => x.Level > 0 && x.Level < ChunkUnderLevel)
                    .Select(x => x.Obj)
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

        private void Core_ChatBoxMessage(object sender, Decal.Adapter.ChatTextInterceptEventArgs e) {
            if (waitingForChunkResult && e.Text != null) {
                // Simple success/failure detection
                if (e.Text.Contains("You smash the aetheria with the hammer.") ||
                    e.Text.Contains("The two artifacts link together effortlessly.") ||
                    e.Text.Contains("You successfully chunk the aetheria.") ||
                    e.Text.Contains("You fail to chunk the aetheria.") ||
                    e.Text.Contains("The aetheria is too powerful to chunk.") ||
                    e.Text.Contains("You cannot chunk this aetheria.")) {
                    waitingForChunkResult = false;
                    retryCount = 0; // Reset retry count on success/failure
                    UpdateActionFlags();
                    Logger.Debug("[AutoChunk] Success/failure message detected, resetting waitingForChunkResult and retry count");
                }
            }
        }

        // Optionally, add a public method to output chunking state for debugging
        public void DoChunkStatusCommand() {
            var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
            var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");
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