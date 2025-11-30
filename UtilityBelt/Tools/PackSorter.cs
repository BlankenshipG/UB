using Decal.Adapter.Wrappers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Settings;
using UtilityBelt.Service.Lib.Settings;
using Newtonsoft.Json;

namespace UtilityBelt.Tools {
    [Name("PackSorter")]
    [Summary("Automatically sorts inventory items into designated pack slots")]
    [FullDescription(@"
PackSorter organizes your inventory by moving items from your main backpack into 
the appropriate side pack based on customizable rules. Rules are evaluated top-to-bottom,
with the first matching rule determining the destination pack.
    ")]
    public class PackSorter : ToolBase {
        
        #region Settings
        [Summary("Enable/disable the PackSorter tool")]
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        [Summary("Show/hide the PackSorter configuration window")]
        [Hotkey("WindowVisible", "Toggle PackSorter window")]
        public readonly Setting<bool> WindowVisible = new Setting<bool>(false);

        [Summary("Current sorting profile name")]
        public readonly Setting<string> ActiveProfile = new Setting<string>("default");

        [Summary("Automatically cram packs after sorting")]
        public readonly Setting<bool> AutoCramAfterSort = new Setting<bool>(true);

        [Summary("Think to yourself when sorting completes")]
        public readonly Setting<bool> ThinkOnComplete = new Setting<bool>(false);
        #endregion

        #region Private Fields
        private PackSortProfile currentProfile;
        private string profilesPath;
        private bool isRunning = false;
        private int itemsMoved = 0;
        private List<DetectedPack> detectedPacks = new List<DetectedPack>();
        #endregion

        public PackSorter(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            base.Init();
            
            profilesPath = Path.Combine(Util.GetPluginDirectory(), "packsorter");
            Directory.CreateDirectory(profilesPath);
            
            DetectSidePacks();
            LoadProfile(ActiveProfile.Value);
            
            WindowVisible.Changed += WindowVisible_Changed;
            Enabled.Changed += Enabled_Changed;
        }

        private void DetectSidePacks() {
            detectedPacks.Clear();
            
            try {
                // Get all containers
                List<int> containers = new List<int>();
                UBHelper.InventoryManager.GetInventory(ref containers, 
                    UBHelper.InventoryManager.GetInventoryType.Containers);

                int slotIndex = 0;
                foreach (int containerId in containers) {
                    var container = UB.Core.WorldFilter[containerId];
                    if (container == null) continue;

                    // Skip foci - only include actual packs
                    if (container.ObjectClass == ObjectClass.Foci) continue;

                    // Add detected pack
                    detectedPacks.Add(new DetectedPack {
                        SlotIndex = slotIndex,
                        PackId = containerId,
                        PackName = container.Name
                    });

                    slotIndex++;
                }

                Logger.Debug($"[PackSorter] Detected {detectedPacks.Count} side packs");
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        public List<DetectedPack> GetDetectedPacks() {
            return detectedPacks;
        }

        #region Commands
        [Summary("Sort items into packs based on the current profile")]
        [Usage("/ub packsort [profile]")]
        [Example("/ub packsort", "Sort using the currently active profile")]
        [Example("/ub packsort arrows", "Sort using the 'arrows' profile")]
        [CommandPattern("packsort", @"^(?<Profile>\w+)?$")]
        public void DoPackSort(string command, Match args) {
            if (isRunning) {
                LogError("PackSorter is already running");
                return;
            }

            string profileName = args.Groups["Profile"].Value;
            if (!string.IsNullOrEmpty(profileName)) {
                if (!LoadProfile(profileName)) {
                    LogError($"Profile '{profileName}' not found");
                    return;
                }
            }

            StartSorting();
        }

        [Summary("Show current PackSorter rules")]
        [Usage("/ub packsort show")]
        [CommandPattern("packsortshow", @"^$")]
        public void DoPackSortShow(string command, Match args) {
            if (currentProfile == null || currentProfile.PackSlots.Count == 0) {
                WriteToChat("No sorting rules configured");
                return;
            }

            WriteToChat($"=== PackSorter Profile: {currentProfile.Name} ===");
            foreach (var slot in currentProfile.PackSlots.OrderBy(s => s.Key)) {
                WriteToChat($"Pack Slot {slot.Key}: {slot.Value.Name}");
                foreach (var rule in slot.Value.Rules) {
                    WriteToChat($"  - {rule}");
                }
            }
        }

        [Summary("Reload the current profile from disk")]
        [Usage("/ub packsort reload")]
        [CommandPattern("packsortreload", @"^$")]
        public void DoPackSortReload(string command, Match args) {
            if (LoadProfile(ActiveProfile.Value)) {
                WriteToChat($"Reloaded profile: {ActiveProfile.Value}");
            } else {
                LogError($"Failed to reload profile: {ActiveProfile.Value}");
            }
        }

        [Summary("List all available profiles")]
        [Usage("/ub packsort list")]
        [CommandPattern("packsortlist", @"^$")]
        public void DoPackSortList(string command, Match args) {
            var files = Directory.GetFiles(profilesPath, "*.json");
            if (files.Length == 0) {
                WriteToChat("No profiles found");
                return;
            }

            WriteToChat("=== Available Profiles ===");
            foreach (var file in files) {
                string name = Path.GetFileNameWithoutExtension(file);
                string marker = (name == ActiveProfile.Value) ? " (active)" : "";
                WriteToChat($"  {name}{marker}");
            }
        }
        #endregion

        #region Sorting Logic
        private void StartSorting() {
            isRunning = true;
            itemsMoved = 0;

            try {
                // Refresh detected packs
                DetectSidePacks();

                if (detectedPacks.Count == 0) {
                    WriteToChat("No side packs found");
                    isRunning = false;
                    return;
                }

                // Get all items in main pack
                List<int> mainPackItems = new List<int>();
                UBHelper.InventoryManager.GetInventory(ref mainPackItems, 
                    UBHelper.InventoryManager.GetInventoryType.MainPack);

                // Create action queue
                ActionQueue.Item queue = new ActionQueue.Item((didSomething) => {
                    isRunning = false;
                    OnSortingComplete();
                });

                // Process each item
                foreach (int itemId in mainPackItems) {
                    try {
                        var item = UB.Core.WorldFilter[itemId];
                        if (item == null) continue;

                        // Skip equipped items
                        if (item.Container != UB.Core.CharacterFilter.Id) continue;

                        // Find matching rule
                        int? targetSlot = FindTargetPackSlot(item);
                        if (!targetSlot.HasValue) continue;

                        // Get the actual pack at that slot position
                        var targetPack = detectedPacks.FirstOrDefault(p => p.SlotIndex == targetSlot.Value);
                        if (targetPack == null) continue;

                        // Check if pack has space
                        var pack = new UBHelper.Weenie(targetPack.PackId);
                        if (pack.FreeSpace <= 0) continue;

                        // Queue the move
                        queue.Queue(itemId);
                        var weenie = new UBHelper.Weenie(itemId);
                        weenie.MoveTo(targetPack.PackId, 0);
                        itemsMoved++;

                    } catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                }

                if (itemsMoved == 0) {
                    WriteToChat("No items to sort");
                    queue.Dispose();
                    isRunning = false;
                }

            } catch (Exception ex) {
                Logger.LogException(ex);
                isRunning = false;
            }
        }

        private int? FindTargetPackSlot(WorldObject item) {
            if (currentProfile == null) return null;

            // Iterate through pack slots in order
            foreach (var slot in currentProfile.PackSlots.OrderBy(s => s.Key)) {
                foreach (var rule in slot.Value.Rules) {
                    if (ItemMatchesRule(item, rule)) {
                        return slot.Key;
                    }
                }
            }

            return null;
        }

        private bool ItemMatchesRule(WorldObject item, PackSortRule rule) {
            try {
                switch (rule.MatchType) {
                    case RuleMatchType.NameContains:
                        return item.Name.IndexOf(rule.Pattern, 
                            StringComparison.OrdinalIgnoreCase) >= 0;

                    case RuleMatchType.NameEquals:
                        return item.Name.Equals(rule.Pattern, 
                            StringComparison.OrdinalIgnoreCase);

                    case RuleMatchType.NameRegex:
                        return Regex.IsMatch(item.Name, rule.Pattern, 
                            RegexOptions.IgnoreCase);

                    case RuleMatchType.ObjectClass:
                        if (Enum.TryParse<ObjectClass>(rule.Pattern, out var objClass)) {
                            return item.ObjectClass == objClass;
                        }
                        return false;

                    case RuleMatchType.VTankRule:
                        var itemInfo = uTank2.PluginCore.PC.FWorldTracker_GetWithID(item.Id);
                        if (itemInfo != null) {
                            var result = uTank2.PluginCore.PC.FLootPluginClassifyImmediate(item.Id);
                            return result.RuleName == rule.Pattern;
                        }
                        return false;

                    default:
                        return false;
                }
            } catch (Exception ex) {
                Logger.Debug($"Error matching rule: {ex.Message}");
                return false;
            }
        }

        private void OnSortingComplete() {
            string message = $"PackSorter complete: {itemsMoved} item(s) moved";
            
            if (AutoCramAfterSort.Value && itemsMoved > 0) {
                // Run AutoCram after sorting
                if (Lib.Inventory.AutoCram((didSomething) => {
                    Util.ThinkOrWrite(message + " (crammed)", ThinkOnComplete.Value);
                })) {
                    WriteToChat("Running AutoCram...");
                } else {
                    Util.ThinkOrWrite(message, ThinkOnComplete.Value);
                }
            } else {
                Util.ThinkOrWrite(message, ThinkOnComplete.Value);
            }
        }
        #endregion

        #region Profile Management
        public bool LoadProfile(string profileName) {
            string profileFile = Path.Combine(profilesPath, $"{profileName}.json");
            
            if (!File.Exists(profileFile)) {
                // Create default profile
                currentProfile = CreateDefaultProfile(profileName);
                SaveProfile(currentProfile);
                return true;
            }

            try {
                string json = File.ReadAllText(profileFile);
                currentProfile = JsonConvert.DeserializeObject<PackSortProfile>(json);
                ActiveProfile.Value = profileName;
                return true;
            } catch (Exception ex) {
                Logger.LogException(ex);
                return false;
            }
        }

        public void SaveProfile(PackSortProfile profile) {
            try {
                string profileFile = Path.Combine(profilesPath, $"{profile.Name}.json");
                string json = JsonConvert.SerializeObject(profile, Formatting.Indented);
                File.WriteAllText(profileFile, json);
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        public PackSortProfile GetCurrentProfile() {
            return currentProfile;
        }

        private PackSortProfile CreateDefaultProfile(string name) {
            var profile = new PackSortProfile { Name = name };
            
            // Add some example rules
            profile.PackSlots.Add(0, new PackSlotConfig {
                Name = "Arrows",
                Rules = new List<PackSortRule> {
                    new PackSortRule { MatchType = RuleMatchType.NameContains, Pattern = "Arrow" },
                    new PackSortRule { MatchType = RuleMatchType.NameContains, Pattern = "Quarrel" }
                }
            });

            profile.PackSlots.Add(1, new PackSlotConfig {
                Name = "Salvage",
                Rules = new List<PackSortRule> {
                    new PackSortRule { MatchType = RuleMatchType.NameContains, Pattern = "Salvage" }
                }
            });

            return profile;
        }
        #endregion

        #region Event Handlers
        private void WindowVisible_Changed(object sender, SettingChangedEventArgs e) {
            UpdateViewState();
        }

        private void Enabled_Changed(object sender, SettingChangedEventArgs e) {
            UpdateViewState();
        }

        private void UpdateViewState() {
            if (UB?.PackSorterView != null && UB.PackSorterView.view != null) {
                if (Enabled.Value && WindowVisible.Value) {
                    UB.PackSorterView.view.Visible = true;
                } else {
                    UB.PackSorterView.view.Visible = false;
                }
            }
        }
        #endregion

        protected override void Dispose(bool disposing) {
            if (disposing) {
                WindowVisible.Changed -= WindowVisible_Changed;
                Enabled.Changed -= Enabled_Changed;
            }
            base.Dispose(disposing);
        }
    }

    #region Configuration Classes
    public class DetectedPack {
        public int SlotIndex { get; set; }
        public int PackId { get; set; }
        public string PackName { get; set; }
    }

    public class PackSortProfile {
        public string Name { get; set; }
        public Dictionary<int, PackSlotConfig> PackSlots { get; set; } = new Dictionary<int, PackSlotConfig>();
    }

    public class PackSlotConfig {
        public string Name { get; set; }
        public List<PackSortRule> Rules { get; set; } = new List<PackSortRule>();
    }

    public class PackSortRule {
        public RuleMatchType MatchType { get; set; }
        public string Pattern { get; set; }

        public override string ToString() {
            return $"{MatchType}: {Pattern}";
        }
    }

    public enum RuleMatchType {
        NameContains,
        NameEquals,
        NameRegex,
        ObjectClass,
        VTankRule
    }
    #endregion
}

