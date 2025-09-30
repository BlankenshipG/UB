using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using UtilityBelt.Lib;
using UtilityBelt.Service.Lib.Settings;

namespace UtilityBelt.Tools {
    [Name("StatusHUD")]
    [Summary("Adds UtilityBelt stat tracking entries to VTank's StatusHUD.")]
    [FullDescription(@"
    Tracks useful statistics like XP/hour, Luminance/hour, and Enlightenment coins/hour and displays them in VTank's StatusHUD interface.
    ")]
    public class StatusHUD : ToolBase {

        // Simple tracking
        private DateTime sessionStartTime = DateTime.Now;
        private long startingXP;
        private long baselineBankLuminance;
        private long baselineBankPyreals;
        private int baselineBankEnlightenedCoins;
        private bool hasSetBankBaseline = false;
        private long baselineTotalPyreals; // new field for total pyreals (bank + inventory)

        // Simple timer
        private System.Windows.Forms.Timer updateTimer = new System.Windows.Forms.Timer();
        private int updateCounter = 0;

        // Item to coin conversion tracking (persisted to separate file)
        private ObservableCollection<ItemConversion> itemConversions = new ObservableCollection<ItemConversion>();
        // Helper for fast lookup
        private Dictionary<string, ItemConversion> itemConversionsDict = new Dictionary<string, ItemConversion>();
        private Dictionary<string, int> sessionItemCounts = new Dictionary<string, int>();
        
        // Prevent duplicate subscriptions
        private bool chatBoxMessageSubscribed = false;
        
        // File path for persistence
        private string itemConversionsFilePath;

        // Add at the top of the class (fields)
        private List<(DateTime time, long lum)> lumHistory = new List<(DateTime, long)>();
        private const int RollingWindowMinutes = 5;

        #region Config
        [Summary("Enable UtilityBelt stat tracking in VTank StatusHUD")]
        public readonly Setting<bool> Enabled = new Setting<bool>(false);

        [Summary("Show XP per hour tracking")]
        public readonly Setting<bool> ShowXPPerHour = new Setting<bool>(true);

        [Summary("Show Luminance per hour tracking")]
        public readonly Setting<bool> ShowLumPerHour = new Setting<bool>(true);

        [Summary("Show Enlightened Coins per hour tracking")]
        public readonly Setting<bool> ShowCoinsPerHour = new Setting<bool>(true);

        [Summary("Show Pyreals per hour tracking")]
        public readonly Setting<bool> ShowPyrealsPerHour = new Setting<bool>(true);

        [Summary("Show session elapsed time")]
        public readonly Setting<bool> ShowElapsedTime = new Setting<bool>(true);

        [Summary("Auto-reset session on login")]
        public readonly Setting<bool> AutoResetOnLogin = new Setting<bool>(true);

        [Summary("Show converted coins from items")]
        public readonly Setting<bool> ShowConvertedCoins = new Setting<bool>(true);

        [Summary("Debug chat message parsing")]
        public readonly Setting<bool> DebugChatParsing = new Setting<bool>(true);
        #endregion

        #region Item Conversion Classes
        [Serializable]
        public class ItemConversion {
            public string ItemName { get; set; }
            public int ItemsPerConversion { get; set; }
            public int CoinsPerConversion { get; set; }
            public double CoinsPerItem => (double)CoinsPerConversion / ItemsPerConversion;

            public ItemConversion() { }
            public ItemConversion(string itemName, int itemsPerConversion, int coinsPerConversion) {
                ItemName = itemName;
                ItemsPerConversion = itemsPerConversion;
                CoinsPerConversion = coinsPerConversion;
            }
        }
        #endregion

        #region Commands
        [Summary("Control UtilityBelt stat tracking in VTank StatusHUD.")]
        [Usage("/ub statushud <action>")]
        [Example("/ub statushud toggle", "Toggle UtilityBelt stat tracking in StatusHUD")]
        [Example("/ub statushud reset", "Reset stat tracking session")]
        [Example("/ub statushud status", "Show current tracking status")]
        [CommandPattern("statushud", @"^ *(?<Action>(toggle|reset|status|test|start|stop|enable|debug))$|^ *track +(?<ItemName>.+?) +(?<Count>\d+)$|^ *test +(?<ItemName>.+?) +(?<Count>\d+)$")]
        public void DoStatusHUD(string command, Match args) {
            // Check if this is a track or test command
            if (args.Groups["ItemName"].Success) {
                try {
                    var itemName = args.Groups["ItemName"].Value.Trim();
                    var count = int.Parse(args.Groups["Count"].Value);
                    
                    if (args.Groups[0].Value.Contains("test")) {
                        TrackItemCount(itemName, count);
                        Logger.WriteToChat($"Test: Added {count} {itemName}");
                    } else {
                        AddItemConversion(itemName, count, 1); // Default 1:1 conversion
                    }
                } catch (Exception ex) {
                    Logger.WriteToChat("Usage: /ub statushud track <itemname> <count>");
                    Logger.WriteToChat("Usage: /ub statushud test <itemname> <count>");
                    Logger.WriteToChat("Example: /ub statushud track \"Strawberry Jam Jar\" 100");
                    Logger.WriteToChat("Example: /ub statushud test \"Strawberry Jam Jar\" 5");
                }
                return;
            }

            var action = args.Groups["Action"].Value.ToLower();
            switch (action) {
                case "toggle":
                    Enabled.Value = !Enabled.Value;
                    Logger.WriteToChat($"StatusHUD tracking {(Enabled.Value ? "enabled" : "disabled")}");
                    break;
                case "reset":
                    ResetSession();
                    Logger.Debug("StatusHUD session reset");
                    break;
                case "status":
                    ShowCurrentStats();
                    break;
                case "test":
                    try {
                        VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Test", "StatusHUD Working!");
                        Logger.WriteToChat("Testing StatusHUD API...");
                        Logger.WriteToChat("Test entry added - check StatusHUD");
                    } catch (Exception ex) {
                        Logger.WriteToChat($"StatusHUD test failed: {ex.Message}");
                    }
                    break;
                case "start":
                    Enabled.Value = true;
                    Logger.WriteToChat("Session started and tracking enabled");
                    break;
                case "stop":
                    Enabled.Value = false;
                    Logger.WriteToChat("Tracking stopped");
                    break;
                case "enable":
                    Enabled.Value = true;
                    Logger.WriteToChat("StatusHUD fully enabled with debug");
                    break;
                case "debug":
                    Logger.WriteToChat($"Chat debug {(DebugChatParsing.Value ? "enabled" : "disabled")}");
                    Logger.WriteToChat($"Leaftide debug mode: {(IsLeaftideDebugEnabled() ? "enabled" : "disabled")}");
                    Logger.WriteToChat("Note: StatusHUD debug output is controlled by Leaftide's debug mode");
                    break;
            }
        }
        #endregion

        public StatusHUD(UtilityBeltPlugin ub, string name) : base(ub, name) {
            // Set up file path for item conversions (follows AutoVendor pattern: char -> server -> global)
            itemConversionsFilePath = GetItemConversionsFilePath();
            
            Logger.Debug($"StatusHUD constructor called - itemConversions.Count before init: {itemConversions.Count}");
            
            // Initialize item conversions
            InitializeItemConversions();

            // Register entries immediately
            try {
                VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Session Time", "");
                VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "XP Per Hour", "");
                VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Lum Per Hour", "");
                VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Coins Per Hour", "");
                VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Pyreals Per Hour", "");
                VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Converted Coins/h", "");
                Logger.Debug("StatusHUD entries registered");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"StatusHUD registration failed: {ex.Message}");
            }
        }

        private string GetItemConversionsFilePath() {
            var charPath = Path.Combine(Util.GetCharacterDirectory(), "itemconversions.json");
            var serverPath = Path.Combine(Util.GetServerDirectory(), "itemconversions.json");
            var globalPath = Path.Combine(Util.GetPluginDirectory(), "itemconversions.json");

            // Check in order: character -> server -> global
            if (File.Exists(charPath)) {
                Logger.Debug($"Using character-specific item conversions: {charPath}");
                return charPath;
            } else if (File.Exists(serverPath)) {
                Logger.Debug($"Using server-specific item conversions: {serverPath}");
                return serverPath;
            } else if (File.Exists(globalPath)) {
                Logger.Debug($"Using global item conversions: {globalPath}");
                return globalPath;
            } else {
                // Default to character-specific for new files
                Logger.Debug($"No existing file found, will create character-specific: {charPath}");
                return charPath;
            }
        }

        private void InitializeItemConversions() {
            Logger.Debug($"InitializeItemConversions called - current count: {itemConversions.Count}");
            
            // Try to load from file first
            if (LoadItemConversionsFromFile()) {
                Logger.Debug($"Loaded {itemConversions.Count} conversions from file");
                foreach (var conv in itemConversions) {
                    Logger.Debug($"  Loaded: {conv.ItemName} - {conv.ItemsPerConversion} -> {conv.CoinsPerConversion}");
                }
            } else {
                Logger.Debug("No file found or failed to load, adding defaults");
                // Add known item conversions if none exist
                itemConversions.Add(new ItemConversion("Strawberry Jam Jar", 100, 10));
                itemConversions.Add(new ItemConversion("Ancient Pyreal", 100, 37));
                Logger.Debug("Default conversions added");
                
                // Save the defaults to file
                SaveItemConversionsToFile();
            }
            
            BuildItemConversionsDict();
            Logger.Debug($"Initialized {itemConversions.Count} item conversions");
        }

        private bool LoadItemConversionsFromFile() {
            try {
                if (!File.Exists(itemConversionsFilePath)) {
                    Logger.Debug("ItemConversions file does not exist");
                    return false;
                }

                var json = File.ReadAllText(itemConversionsFilePath);
                var loadedConversions = Newtonsoft.Json.JsonConvert.DeserializeObject<ObservableCollection<ItemConversion>>(json);
                
                if (loadedConversions != null) {
                    itemConversions.Clear();
                    foreach (var conv in loadedConversions) {
                        itemConversions.Add(conv);
                    }
                    Logger.Debug($"Successfully loaded {itemConversions.Count} conversions from file");
                    return true;
                }
            }
            catch (Exception ex) {
                Logger.Debug($"Failed to load ItemConversions from file: {ex.Message}");
            }
            return false;
        }

        private void SaveItemConversionsToFile() {
            try {
                // Always save to character-specific location (allows overriding server/global settings)
                var charPath = Path.Combine(Util.GetCharacterDirectory(), "itemconversions.json");
                
                // Ensure directory exists
                var directory = Path.GetDirectoryName(charPath);
                if (!Directory.Exists(directory)) {
                    Directory.CreateDirectory(directory);
                }

                var json = Newtonsoft.Json.JsonConvert.SerializeObject(itemConversions, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(charPath, json);
                Logger.Debug($"Successfully saved {itemConversions.Count} conversions to character-specific file: {charPath}");
                
                // Update the file path to point to the character-specific file
                itemConversionsFilePath = charPath;
            }
            catch (Exception ex) {
                Logger.Debug($"Failed to save ItemConversions to file: {ex.Message}");
            }
        }

        private void BuildItemConversionsDict() {
            Logger.Debug($"BuildItemConversionsDict called. itemConversions count: {itemConversions.Count}");
            foreach (var conv in itemConversions) {
                Logger.Debug($"  Conversion: {conv.ItemName} - {conv.ItemsPerConversion} items -> {conv.CoinsPerConversion} coins");
            }
            itemConversionsDict.Clear();
            foreach (var conv in itemConversions) {
                if (!string.IsNullOrWhiteSpace(conv.ItemName))
                    itemConversionsDict[conv.ItemName] = conv;
            }
        }

        // Only run updateTimer when enabled and UI is visible
        private bool statusHudTimerRunning = false;
        private void UpdateStatusHudTimer() {
            if (Enabled.Value) {
                if (!statusHudTimerRunning) {
                    updateTimer.Start();
                    statusHudTimerRunning = true;
                    Logger.Debug("StatusHUD timer started (optimized)");
                }
            } else {
                if (statusHudTimerRunning) {
                    updateTimer.Stop();
                    statusHudTimerRunning = false;
                    Logger.WriteToChat("StatusHUD timer stopped (optimized)");
                }
            }
        }

        public override void Init() {
            if (UB.WorldName != "InfiniteLeaftide" && !UB.Plugin.ForceLeaftideFeatures.Value) return;
            base.Init();

            // Auto-enable for InfiniteLeaftide or when ForceLeaftideFeatures is enabled
            if (UB.Core.CharacterFilter != null && (UB.Core.CharacterFilter.Server == "InfiniteLeaftide" || UB.Plugin.ForceLeaftideFeatures.Value)) {
                Enabled.Value = true;
            }

            // Subscribe to UI visibility and enabled changes
            Enabled.Changed += (s, e) => UpdateStatusHudTimer();
            if (UB.LeaftideView != null) {
                UB.LeaftideView.ViewVisibleChanged += (s, e) => UpdateStatusHudTimer();
            }
            UpdateStatusHudTimer();

            // Auto-reset on login if enabled
            if (AutoResetOnLogin.Value) {
                ResetSession();
                Logger.Debug("Session auto-reset on login");
            }

            // Subscribe to chat messages for automatic item tracking (prevent duplicate subscriptions)
            if (!chatBoxMessageSubscribed) {
                UB.Core.ChatBoxMessage += Core_ChatBoxMessage;
                chatBoxMessageSubscribed = true;
            }

            // Set initial baselines and refresh bank data
            RefreshBankData();

            // Simple timer setup
            updateTimer.Tick += UpdateTimer_Tick;
            updateTimer.Interval = 5000; // 5 seconds
            updateTimer.Start();

            // Enable/disable timer based on setting
            Enabled.Changed += (s, e) => {
                if (Enabled.Value) {
                    updateTimer.Start();
                    Logger.Debug("StatusHUD timer started");
                } else {
                    updateTimer.Stop();
                    Logger.WriteToChat("StatusHUD timer stopped");
                }
            };
        }

        private void Core_ChatBoxMessage(object sender, Decal.Adapter.ChatTextInterceptEventArgs e) {
            try {
                // Debug: Log all chat messages if debug is enabled AND Leaftide debug mode is on
                if (DebugChatParsing.Value && IsLeaftideDebugEnabled()) {
                    Logger.Debug($"Chat: {e.Text}");
                }
                
                // Parse chat messages for automatic item tracking
                ParseChatMessageForItems(e.Text);
            }
            catch (Exception ex) {
                if (IsLeaftideDebugEnabled()) {
                    Logger.Debug($"Chat message parsing error: {ex.Message}");
                }
            }
        }

        private void UpdateTimer_Tick(object sender, EventArgs e) {
            try {
                // Only run if enabled
                if (!Enabled.Value) return;
                // Throttle: Only run expensive work every 5 seconds (already timer interval)
                // If you have a lot of tracked items, consider batching or limiting per tick
                updateCounter++;
                var elapsed = DateTime.Now - sessionStartTime;

                // Refresh bank data every 30 seconds (every 6th tick at 5-second intervals)
                if (updateCounter % 12 == 0) {
                    RefreshBankData();
                }

                // Session Time
                if (ShowElapsedTime.Value) {
                    var elapsedText = FormatElapsedTime(elapsed);
                    VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Session Time", elapsedText);
                }

                // XP Per Hour
                if (ShowXPPerHour.Value && elapsed.TotalSeconds >= 1) {
                    var currentXP = UB.Core.CharacterFilter.TotalXP;
                    var xpGained = currentXP - startingXP;
                    var xpPerHour = xpGained / elapsed.TotalHours;
                    var xpText = xpPerHour >= 0 ? FormatNumber(xpPerHour) + "/h" : "";
                    VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "XP Per Hour", xpText);
                }

                // Luminance Per Hour
                if (ShowLumPerHour.Value && hasSetBankBaseline && elapsed.TotalSeconds >= 1) {
                    if (UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();
                        var lumGained = bankData.Luminance - baselineBankLuminance;
                        var lumPerHour = lumGained / elapsed.TotalHours;
                        UpdateLumHistory(bankData.Luminance);
                        var rollingLumPerHour = GetRollingLumPerHour();
                        var lumText = lumPerHour >= 0 ? FormatNumber(lumPerHour) + "/h" : "";
                        var rollingText = rollingLumPerHour >= 0 ? FormatNumber(rollingLumPerHour) + "/h (5m avg)" : "";
                        VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Lum Per Hour", lumText + (rollingText != "" ? " | " + rollingText : ""));
                    }
                }

                // Enlightened Coins Per Hour
                if (ShowCoinsPerHour.Value && hasSetBankBaseline && elapsed.TotalSeconds >= 1) {
                    if (UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();
                        var coinsGained = bankData.EnlightenedCoins - baselineBankEnlightenedCoins;
                        var coinsPerHour = coinsGained / elapsed.TotalHours;
                        var coinsText = coinsPerHour >= 0 ? FormatNumber(coinsPerHour) + "/h" : "";
                        VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Coins Per Hour", coinsText);
                    }
                }

                // Pyreals Per Hour
                if (ShowPyrealsPerHour.Value && hasSetBankBaseline && elapsed.TotalSeconds >= 1) {
                    if (UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();
                        var currentTotalPyreals = bankData.Pyreals + GetInventoryPyreals();
                        var pyrealsGained = currentTotalPyreals - baselineTotalPyreals;
                        var pyrealsPerHour = pyrealsGained / elapsed.TotalHours;
                        var mmdsPerHour = pyrealsPerHour / 250000.0; // 1 MMD = 250,000 pyreals
                        var pyrealsText = pyrealsPerHour >= 0 ? FormatNumber(pyrealsPerHour) + "/h = " + mmdsPerHour.ToString("F1") + " MMD/h" : "";
                        VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Pyreals Per Hour", pyrealsText);
                    }
                }

                // Converted Coins Per Hour
                if (ShowConvertedCoins.Value && elapsed.TotalSeconds >= 1) {
                    var convertedCoins = CalculateConvertedCoins();
                    var convertedCoinsPerHour = convertedCoins / elapsed.TotalHours;
                    var convertedText = convertedCoinsPerHour >= 0 ? FormatNumber(convertedCoinsPerHour) + "/h" : "";
                    VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Converted Coins/h", convertedText);
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"StatusHUD update error: {ex.Message}");
            }
        }

        public void ResetSession() {
            try {
                sessionStartTime = DateTime.Now;
                startingXP = UB.Core.CharacterFilter.TotalXP;

                // Reset item tracking
                sessionItemCounts.Clear();

                if (UB.BankBalances != null) {
                    var bankData = UB.BankBalances.GetBankData();
                    baselineBankLuminance = bankData.Luminance;
                    baselineBankPyreals = bankData.Pyreals;
                    baselineBankEnlightenedCoins = bankData.EnlightenedCoins;
                    baselineTotalPyreals = bankData.Pyreals + GetInventoryPyreals(); // set total pyreals baseline
                    hasSetBankBaseline = true;
                    Logger.Debug($"Session reset - XP: {startingXP:N0}, Lum: {baselineBankLuminance:N0}, Coins: {baselineBankEnlightenedCoins}, Pyreals: {baselineBankPyreals:N0}, Total Pyreals: {baselineTotalPyreals:N0}");
                } else {
                    hasSetBankBaseline = false;
                    Logger.WriteToChat("Session reset - bank data unavailable");
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Reset failed: {ex.Message}");
            }
        }

        private void RefreshBankData() {
            try {
                if (UB.BankBalances != null) {
                    UB.BankBalances.GetBankBalances();
                    //Logger.WriteToChat($"Bank data refresh requested (tick #{updateCounter})");
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Bank refresh failed: {ex.Message}");
            }
        }

        public void TrackItemCount(string itemName, int count) {
            try {
                if (itemConversionsDict.ContainsKey(itemName)) {
                    if (!sessionItemCounts.ContainsKey(itemName)) {
                        sessionItemCounts[itemName] = 0;
                    }
                    sessionItemCounts[itemName] += count;
                    if (IsLeaftideDebugEnabled()) {
                        Logger.Debug($"Auto-tracked {count} {itemName} (Total: {sessionItemCounts[itemName]})");
                    }
                }
            }
            catch (Exception ex) {
                if (IsLeaftideDebugEnabled()) {
                    Logger.Debug($"Item tracking failed: {ex.Message}");
                }
            }
        }

        public void ParseChatMessageForItems(string message) {
            try {
                
                // Parse patterns like:
                // "Strawberry Jam Golem gives you Strawberry Jam Jar."
                // "Ancient Warrior gives you Ancient Pyreal."
                // "You receive Strawberry Jam Jar from Strawberry Jam Golem."
                var patterns = new[] {
                    @"(\w+(?:\s+\w+)*)\s+gives\s+you\s+(\w+(?:\s+\w+)*)\.",
                    @"(\w+(?:\s+\w+)*)\s+has\s+given\s+you\s+(\w+(?:\s+\w+)*)\.",
                    @"You\s+receive\s+(\w+(?:\s+\w+)*)\s+from\s+(\w+(?:\s+\w+)*)\.",
                    @"You\s+found\s+(\w+(?:\s+\w+)*)\.",
                    @"(\w+(?:\s+\w+)*)\s+drops\s+(\w+(?:\s+\w+)*)\."
                };

                foreach (var pattern in patterns) {
                    var match = Regex.Match(message, pattern, RegexOptions.IgnoreCase);
                    if (match.Success) {
                        string itemName;
                        string source;
                        
                        // Handle different pattern groups
                        if (pattern.Contains("You receive") || pattern.Contains("You found")) {
                            itemName = match.Groups[1].Value.Trim();
                            source = "Unknown";
                        } else {
                            itemName = match.Groups[2].Value.Trim();
                            source = match.Groups[1].Value.Trim();
                        }
                        
                        // Check if this item has a conversion rate defined
                        if (itemConversionsDict.ContainsKey(itemName)) {
                            TrackItemCount(itemName, 1);
                            // Only log the user-facing message, TrackItemCount handles debug logging
                            Logger.WriteToChat($"[UB] Auto-tracked: {itemName} from {source}");
                        }
                        break;
                    }
                }
            }
            catch (Exception ex) {
                if (IsLeaftideDebugEnabled()) {
                    Logger.Debug($"Chat parsing failed: {ex.Message}");
                }
            }
        }

        public void AddItemConversion(string itemName, int itemsPerConversion, int coinsPerConversion) {
            Logger.Debug($"AddItemConversion called: {itemName} = {itemsPerConversion} -> {coinsPerConversion}");
            Logger.Debug($"itemConversions.Count before add: {itemConversions.Count}");
            
            // Remove existing if present
            var existing = itemConversions.FirstOrDefault(x => x.ItemName == itemName);
            if (existing != null) {
                Logger.Debug($"Removing existing conversion for: {itemName}");
                itemConversions.Remove(existing);
            }
            itemConversions.Add(new ItemConversion(itemName, itemsPerConversion, coinsPerConversion));
            Logger.Debug($"itemConversions.Count after add: {itemConversions.Count}");
            
            BuildItemConversionsDict();
            
            // Save to file
            SaveItemConversionsToFile();
            
            Logger.WriteToChat($"Added conversion: {itemName} = {itemsPerConversion} items → {coinsPerConversion} coins");
        }

        public void RemoveItemConversion(string itemName) {
            var existing = itemConversions.FirstOrDefault(x => x.ItemName == itemName);
            if (existing != null) {
                itemConversions.Remove(existing);
                BuildItemConversionsDict();
                SaveItemConversionsToFile();
                Logger.WriteToChat($"Removed conversion for: {itemName}");
            } else {
                Logger.WriteToChat($"No conversion found for: {itemName}");
            }
        }

        private double CalculateConvertedCoins() {
            double totalCoins = 0;
            foreach (var kvp in sessionItemCounts) {
                if (itemConversionsDict.ContainsKey(kvp.Key)) {
                    var conversion = itemConversionsDict[kvp.Key];
                    // Use double division to get fractional conversions
                    var conversions = (double)kvp.Value / conversion.ItemsPerConversion;
                    totalCoins += conversions * conversion.CoinsPerConversion;
                }
            }
            return totalCoins;
        }

        public Dictionary<string, ItemConversion> GetItemConversions() {
            return new Dictionary<string, ItemConversion>(itemConversionsDict);
        }

        // Public properties for MiniRemote integration
        public DateTime SessionStartTime => sessionStartTime;
        public long StartingXP => startingXP;
        public long BaselineBankLuminance => baselineBankLuminance;
        public int BaselineBankEnlightenedCoins => baselineBankEnlightenedCoins;
        public bool HasSetBankBaseline => hasSetBankBaseline;
        public long BaselineTotalPyreals => baselineTotalPyreals;
        public double GetConvertedCoins() => CalculateConvertedCoins();
        public double GetRollingXPPerHour() => 0; // Placeholder - implement if needed

        public string GetTrackingSummary() {
            try {
                var summary = "Session Tracking Summary:\n\n";
                
                if (sessionItemCounts.Count == 0) {
                    summary += "No items tracked yet.\n";
                    summary += "Select an item and add count to start tracking.";
                    return summary;
                }

                double totalCoins = 0;
                foreach (var kvp in sessionItemCounts) {
                    if (itemConversionsDict.ContainsKey(kvp.Key)) {
                        var conversion = itemConversionsDict[kvp.Key];
                        // Use double division to get fractional conversions
                        var potentialCoins = ((double)kvp.Value / conversion.ItemsPerConversion) * conversion.CoinsPerConversion;
                        totalCoins += potentialCoins;
                        
                        summary += $"{kvp.Key}: {kvp.Value} items\n";
                        summary += $"  → {potentialCoins:F1} potential coins\n\n";
                    }
                }

                summary += $"Total Potential Coins: {totalCoins:F1}\n";
                
                var elapsed = DateTime.Now - sessionStartTime;
                if (elapsed.TotalHours > 0) {
                    var coinsPerHour = totalCoins / elapsed.TotalHours;
                    var mmdsPerHour = coinsPerHour / 250000.0; // 1 MMD = 250,000 pyreals
                    summary += $"Rate: {coinsPerHour:F1} coins/hour ({mmdsPerHour:F2} MMD/h)";
                }

                return summary;
            }
            catch (Exception ex) {
                return $"Error generating summary: {ex.Message}";
            }
        }

        private string FormatElapsedTime(TimeSpan elapsed) {
            if (elapsed.TotalDays >= 1) {
                return $"{elapsed.Days}d {elapsed.Hours}h {elapsed.Minutes}m";
            }
            else if (elapsed.TotalHours >= 1) {
                return $"{elapsed.Hours}h {elapsed.Minutes}m";
            }
            else if (elapsed.TotalMinutes >= 1) {
                return $"{elapsed.Minutes}m {elapsed.Seconds}s";
            }
            else {
                return $"{elapsed.Seconds}s";
            }
        }

        private string FormatNumber(double number) {
            if (number >= 1000000) {
                return (number / 1000000).ToString("N1") + "M";
            }
            else if (number >= 1000) {
                return (number / 1000).ToString("N1") + "K";
            }
            else {
                return number.ToString("N0");
            }
        }

        private void ShowCurrentStats() {
            try {
                var elapsed = DateTime.Now - sessionStartTime;
                Logger.WriteToChat($"Tracking for {FormatElapsedTime(elapsed)}");
                
                if (elapsed.TotalSeconds >= 1) {
                    var currentXP = UB.Core.CharacterFilter.TotalXP;
                    var xpGained = currentXP - startingXP;
                    var xpPerHour = xpGained / elapsed.TotalHours;
                    Logger.WriteToChat($"XP: {FormatNumber(xpGained)} gained ({FormatNumber(xpPerHour)}/h)");

                    if (hasSetBankBaseline && UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();
                        var lumGained = bankData.Luminance - baselineBankLuminance;
                        var lumPerHour = lumGained / elapsed.TotalHours;
                        Logger.WriteToChat($"Lum: {FormatNumber(lumGained)} gained ({FormatNumber(lumPerHour)}/h)");

                        var coinsGained = bankData.EnlightenedCoins - baselineBankEnlightenedCoins;
                        var coinsPerHour = coinsGained / elapsed.TotalHours;
                        Logger.WriteToChat($"Coins: {coinsGained} gained ({FormatNumber(coinsPerHour)}/h)");

                        var currentTotalPyreals = bankData.Pyreals + GetInventoryPyreals();
                        var pyrealsGained = currentTotalPyreals - baselineTotalPyreals;
                        var pyrealsPerHour = pyrealsGained / elapsed.TotalHours;
                        var mmdsPerHour = pyrealsPerHour / 250000.0; // 1 MMD = 250,000 pyreals
                        Logger.WriteToChat($"Total Pyreals: {FormatNumber(currentTotalPyreals)} ({FormatNumber(pyrealsGained)} gained, {FormatNumber(pyrealsPerHour)}/h = {mmdsPerHour:F2} MMD/h)");
                    }

                    // Show converted coins
                    var convertedCoins = CalculateConvertedCoins();
                    var convertedCoinsPerHour = convertedCoins / elapsed.TotalHours;
                    Logger.WriteToChat($"Converted Coins: {convertedCoins:F1} ({FormatNumber(convertedCoinsPerHour)}/h)");

                    // Show tracked items
                    if (sessionItemCounts.Count > 0) {
                        Logger.WriteToChat("Tracked Items:");
                        foreach (var kvp in sessionItemCounts) {
                            if (itemConversionsDict.ContainsKey(kvp.Key)) {
                                var conversion = itemConversionsDict[kvp.Key];
                                // Use double division to get fractional conversions
                                var potentialCoins = ((double)kvp.Value / conversion.ItemsPerConversion) * conversion.CoinsPerConversion;
                                Logger.WriteToChat($"  {kvp.Key}: {kvp.Value} items ({potentialCoins:F1} potential coins)");
                            }
                        }
                    }
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Status error: {ex.Message}");
            }
        }

        protected override void Dispose(bool disposing) {
            if (disposing) {
                // Unsubscribe from chat messages
                if (UB.Core != null && chatBoxMessageSubscribed) {
                    UB.Core.ChatBoxMessage -= Core_ChatBoxMessage;
                    chatBoxMessageSubscribed = false;
                }
                
                if (updateTimer != null) {
                    updateTimer.Stop();
                    updateTimer.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        private long GetInventoryPyreals() {
            long total = 0;
            try {
                var inv = new List<int>();
                UBHelper.InventoryManager.GetInventory(ref inv, UBHelper.InventoryManager.GetInventoryType.AllItems);
                foreach (int i in inv) {
                    UBHelper.Weenie w = new UBHelper.Weenie(i);
                    // Pyreal stack WCID is 273
                    if (w.WCID == 273)
                        total += w.StackCount;
                }
            } catch {}
            return total;
        }

        private void UpdateLumHistory(long currentLum) {
            var now = DateTime.Now;
            lumHistory.Add((now, currentLum));
            // Remove old entries
            lumHistory.RemoveAll(entry => (now - entry.time).TotalMinutes > RollingWindowMinutes);
        }

        private double GetRollingLumPerHour() {
            if (lumHistory.Count < 2) return 0;
            var oldest = lumHistory.First();
            var newest = lumHistory.Last();
            var lumGained = newest.lum - oldest.lum;
            var hours = (newest.time - oldest.time).TotalHours;
            if (hours <= 0) return 0;
            return lumGained / hours;
        }

        /// <summary>
        /// Checks if Leaftide's debug mode is enabled to control debug logging verbosity
        /// </summary>
        private bool IsLeaftideDebugEnabled() {
            try {
                return UB.Leaftide.DebugMode.Value;
            }
            catch {
                return false; // Default to false on any error
            }
        }
    }
}