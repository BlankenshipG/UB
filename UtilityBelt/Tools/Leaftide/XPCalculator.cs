using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Models;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using UtilityBelt.Service.Lib.Settings;
using VirindiViewService.Controls;

namespace UtilityBelt.Tools.Leaftide {
    [Name("XPCalculator")]
    [Summary("Calculate XP costs for attribute leveling beyond retail maximums")]
    [FullDescription("Tracks XP costs from /xp all command and calculates costs for future attribute levels. Useful for planning attribute increases on servers that allow beyond retail maximums.")]
    public class XPCalculator : ToolBase {

        public enum PropertyAttribute : ushort {
            Undef = 0,
            Strength = 1,
            Endurance = 2,
            Quickness = 3,
            Coordination = 4,
            Focus = 5,
            Self = 6,
            Health = 7,
            Stamina = 8,
            Mana = 9
        }

        // XP cost data structure
        public class AttributeXPData {
            public PropertyAttribute Attribute { get; set; }
            public string Name { get; set; }
            public int CurrentValue { get; set; }
            public long NextLevelCost { get; set; }
            public DateTime LastUpdated { get; set; }
        }

        // Level calculation data structure
        public class LevelXPData {
            public int CurrentLevel { get; set; }
            public long TotalXP { get; set; }
            public long UnassignedXP { get; set; }
        }

        // UI Controls - Attributes
        private HudButton UIRefreshXPButton;
        private HudStaticText UIUnassignedXP;
        private HudStaticText UILastUpdated;

        // Individual Attribute Name Controls
        private HudStaticText UIStrengthDisplay;
        private HudStaticText UIEnduranceDisplay;
        private HudStaticText UICoordinationDisplay;
        private HudStaticText UIQuicknessDisplay;
        private HudStaticText UIFocusDisplay;
        private HudStaticText UISelfDisplay;
        private HudStaticText UIHealthDisplay;
        private HudStaticText UIStaminaDisplay;
        private HudStaticText UIManaDisplay;

        // Individual Attribute Controls
        private HudButton UIStrengthPlus1;
        private HudButton UIStrengthPlus10;

        private HudButton UIEndurancePlus1;
        private HudButton UIEndurancePlus10;

        private HudButton UICoordinationPlus1;
        private HudButton UICoordinationPlus10;

        private HudButton UIQuicknessPlus1;
        private HudButton UIQuicknessPlus10;

        private HudButton UIFocusPlus1;
        private HudButton UIFocusPlus10;

        private HudButton UISelfPlus1;
        private HudButton UISelfPlus10;

        private HudButton UIHealthPlus1;
        private HudButton UIHealthPlus10;

        private HudButton UIStaminaPlus1;
        private HudButton UIStaminaPlus10;

        private HudButton UIManaPlus1;
        private HudButton UIManaPlus10;

        // UI Controls - Level Calculator
        private HudTextBox UITargetLevelInput;
        private HudButton UICalculateLevelButton;
        private HudStaticText UICurrentLevelDisplay;
        private HudStaticText UICurrentXPDisplay;
        private HudStaticText UIXPToTargetLevel;
        private HudList UILevelBreakdown;

        // Data storage
        private Dictionary<PropertyAttribute, AttributeXPData> attributeData = new Dictionary<PropertyAttribute, AttributeXPData>();
        private LevelXPData currentLevelData = new LevelXPData();
        private bool isToolTriggeredXP = false;

        // Level calculation helper (from ACE source)
        public static class LevelingHelper {
            // Constants from ACE source
            public const long xp275 = 191_226_310_247;
            public const long xp274to275delta = 3_390_451_400;
            public const double levelRatio = 0.014234603;

            /// <summary>
            /// Calculates total XP needed to reach a specific level (matches your GenerateDynamicLevelPostMax)
            /// </summary>
            public static long GetTotalXPForLevel(int targetLevel) {
                if (targetLevel <= 275) {
                    // For levels 1-275, we'd need the actual table
                    // This is a rough approximation - replace with actual table if needed
                    return (long)(Math.Pow(targetLevel - 1, 2.5) * 1000);
                }
                else {
                    // Post-275 calculation using your exact algorithm
                    return (long)GenerateDynamicLevelPostMax(targetLevel);
                }
            }

            /// <summary>
            /// Your exact algorithm for post-275 levels
            /// </summary>
            public static double GenerateDynamicLevelPostMax(int? startingLevel) {
                double nextXpDelta = (xp274to275delta + (xp274to275delta * levelRatio));
                double prevXpDelta = xp274to275delta;
                double nextXpCost = xp275;

                for (int i = 275; i < startingLevel; i++) {
                    nextXpDelta = (prevXpDelta + (prevXpDelta * levelRatio));
                    nextXpCost += nextXpDelta;
                    prevXpDelta = nextXpDelta;
                }

                return nextXpCost;
            }

            /// <summary>
            /// Calculates XP needed between two levels
            /// </summary>
            public static long GetXPBetweenLevels(int fromLevel, int toLevel) {
                if (toLevel <= fromLevel) return 0;

                long fromLevelXP = GetTotalXPForLevel(fromLevel);
                long toLevelXP = GetTotalXPForLevel(toLevel);

                return toLevelXP - fromLevelXP;
            }

            /// <summary>
            /// Calculates XP needed for the next level from current level
            /// </summary>
            public static long GetXPForNextLevel(int currentLevel) {
                return GetXPBetweenLevels(currentLevel, currentLevel + 1);
            }
        }

        public static class AttributeXPHelper {
            public const double AttributeXpMod = 0.077;

            // Simulated XP table for levels 1-190 (you'd need the actual values from ACE)
            // This is a rough approximation - replace with actual table if you have access to it
            private static readonly ulong[] AttributeXpTable = GenerateAttributeXpTable();

            private static ulong[] GenerateAttributeXpTable() {
                var table = new ulong[191]; // 0-190
                table[0] = 0;
                table[1] = 0;

                // Rough approximation of early levels (replace with actual values)
                for (int i = 2; i <= 190; i++) {
                    if (i <= 10) {
                        table[i] = (ulong)(Math.Pow(i - 1, 2.2) * 100);
                    }
                    else {
                        table[i] = (ulong)(table[i - 1] * 1.08);
                    }
                }
                return table;
            }

            /// <summary>
            /// Returns XP cost for a specific rank (matches ACE GetXPCostByRank)
            /// </summary>
            public static double GetXPCostByRank(uint rank) {
                if (rank == 0 || rank == 1) return 0;

                if (rank < AttributeXpTable.Length) {
                    // For ranks in the table, return the difference between this rank and previous
                    if (rank == 2) return (double)AttributeXpTable[2];
                    return (double)(AttributeXpTable[rank] - AttributeXpTable[rank - 1]);
                }
                else {
                    // For ranks beyond the table, calculate the cost for this specific rank
                    double rankCost = (double)AttributeXpTable[190];
                    if (AttributeXpTable.Length > 190) {
                        rankCost = (double)(AttributeXpTable[190] - AttributeXpTable[189]);
                    }

                    for (int i = 190; i < rank; i++) {
                        rankCost += rankCost * AttributeXpMod;
                    }
                    return rankCost;
                }
            }

            /// <summary>
            /// Returns XP needed between two ranks (matches ACE GetXPDeltaCostByRank)
            /// </summary>
            public static ulong GetXPDeltaCostByRank(uint destinationRank, uint currentRank) {
                if (destinationRank <= currentRank) return 0;

                ulong totalCost = 0;

                // Sum up the individual costs for each rank increase
                for (uint rank = currentRank; rank < destinationRank; rank++) {
                    totalCost += (ulong)GetXPCostByRank(rank + 1);
                }

                return totalCost;
            }
        }

        /// <summary>
        /// Calculate XP cost to raise an attribute by a specific number of levels
        /// </summary>
        public long CalculateAttributeXPCost(PropertyAttribute attribute, int levels) {
            try {
                if (!attributeData.ContainsKey(attribute) || levels <= 0) return 0;

                var data = attributeData[attribute];
                return (long)AttributeXPHelper.GetXPDeltaCostByRank(
                    (uint)(data.CurrentValue + levels),
                    (uint)data.CurrentValue
                );
            }
            catch {
                return 0;
            }
        }

        private System.Timers.Timer uiUpdateTimer;
        private bool xpUiTimerRunning = false;
        private bool renderFrameSubscribed = false;
        private DateTime lastUiUpdate = DateTime.MinValue;

        public XPCalculator(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();

            InitializeAttributeData();
            InitializeUI();

            // Set up timer for UI updates - updates every second when tab is open
            uiUpdateTimer = new System.Timers.Timer(1000);
            uiUpdateTimer.Elapsed += UiUpdateTimer_Elapsed;
            uiUpdateTimer.AutoReset = true;

            Logger.WriteToChat("XP Calculator initialized. Use /xp all to populate current costs.");
            UB.Core.RenderFrame += Core_RenderFrame;
        }

        private void InitializeAttributeData() {
            attributeData[PropertyAttribute.Strength] = new AttributeXPData {
                Attribute = PropertyAttribute.Strength,
                Name = "Strength"
            };
            attributeData[PropertyAttribute.Endurance] = new AttributeXPData {
                Attribute = PropertyAttribute.Endurance,
                Name = "Endurance"
            };
            attributeData[PropertyAttribute.Coordination] = new AttributeXPData {
                Attribute = PropertyAttribute.Coordination,
                Name = "Coordination"
            };
            attributeData[PropertyAttribute.Quickness] = new AttributeXPData {
                Attribute = PropertyAttribute.Quickness,
                Name = "Quickness"
            };
            attributeData[PropertyAttribute.Focus] = new AttributeXPData {
                Attribute = PropertyAttribute.Focus,
                Name = "Focus"
            };
            attributeData[PropertyAttribute.Self] = new AttributeXPData {
                Attribute = PropertyAttribute.Self,
                Name = "Self"
            };
            attributeData[PropertyAttribute.Health] = new AttributeXPData {
                Attribute = PropertyAttribute.Health,
                Name = "MaxHealth"
            };
            attributeData[PropertyAttribute.Stamina] = new AttributeXPData {
                Attribute = PropertyAttribute.Stamina,
                Name = "MaxStamina"
            };
            attributeData[PropertyAttribute.Mana] = new AttributeXPData {
                Attribute = PropertyAttribute.Mana,
                Name = "MaxMana"
            };
        }

        private void InitializeUI() {
            try {
                var leaftideView = UB.LeaftideView?.view;
                if (leaftideView == null) {
                    Logger.WriteToChat("ERROR: LeaftideView not available for XP Calculator UI initialization");
                    return;
                }

                // Get UI controls
                try { UIRefreshXPButton = (HudButton)leaftideView["XPRefreshButton"]; } catch { }

                // Individual attribute name displays
                try { UIStrengthDisplay = (HudStaticText)leaftideView["XPStrengthDisplay"]; } catch { }
                try { UIEnduranceDisplay = (HudStaticText)leaftideView["XPEnduranceDisplay"]; } catch { }
                try { UICoordinationDisplay = (HudStaticText)leaftideView["XPCoordinationDisplay"]; } catch { }
                try { UIQuicknessDisplay = (HudStaticText)leaftideView["XPQuicknessDisplay"]; } catch { }
                try { UIFocusDisplay = (HudStaticText)leaftideView["XPFocusDisplay"]; } catch { }
                try { UISelfDisplay = (HudStaticText)leaftideView["XPSelfDisplay"]; } catch { }
                try { UIHealthDisplay = (HudStaticText)leaftideView["XPHealthDisplay"]; } catch { }
                try { UIStaminaDisplay = (HudStaticText)leaftideView["XPStaminaDisplay"]; } catch { }
                try { UIManaDisplay = (HudStaticText)leaftideView["XPManaDisplay"]; } catch { }

                // Individual attribute controls
                try { UIStrengthPlus1 = (HudButton)leaftideView["XPStrengthPlus1"]; } catch { }
                try { UIStrengthPlus10 = (HudButton)leaftideView["XPStrengthPlus10"]; } catch { }

                try { UIEndurancePlus1 = (HudButton)leaftideView["XPEndurancePlus1"]; } catch { }
                try { UIEndurancePlus10 = (HudButton)leaftideView["XPEndurancePlus10"]; } catch { }

                try { UICoordinationPlus1 = (HudButton)leaftideView["XPCoordinationPlus1"]; } catch { }
                try { UICoordinationPlus10 = (HudButton)leaftideView["XPCoordinationPlus10"]; } catch { }

                try { UIQuicknessPlus1 = (HudButton)leaftideView["XPQuicknessPlus1"]; } catch { }
                try { UIQuicknessPlus10 = (HudButton)leaftideView["XPQuicknessPlus10"]; } catch { }

                try { UIFocusPlus1 = (HudButton)leaftideView["XPFocusPlus1"]; } catch { }
                try { UIFocusPlus10 = (HudButton)leaftideView["XPFocusPlus10"]; } catch { }

                try { UISelfPlus1 = (HudButton)leaftideView["XPSelfPlus1"]; } catch { }
                try { UISelfPlus10 = (HudButton)leaftideView["XPSelfPlus10"]; } catch { }

                // Vital attributes
                try { UIHealthPlus1 = (HudButton)leaftideView["XPHealthPlus1"]; } catch { }
                try { UIHealthPlus10 = (HudButton)leaftideView["XPHealthPlus10"]; } catch { }

                try { UIStaminaPlus1 = (HudButton)leaftideView["XPStaminaPlus1"]; } catch { }
                try { UIStaminaPlus10 = (HudButton)leaftideView["XPStaminaPlus10"]; } catch { }

                try { UIManaPlus1 = (HudButton)leaftideView["XPManaPlus1"]; } catch { }
                try { UIManaPlus10 = (HudButton)leaftideView["XPManaPlus10"]; } catch { }

                // Cost display controls

                try { UIUnassignedXP = (HudStaticText)leaftideView["XPUnassigned"]; } catch { }
                try { UILastUpdated = (HudStaticText)leaftideView["XPLastUpdated"]; } catch { }

                // Level Calculator UI controls
                try { UITargetLevelInput = (HudTextBox)leaftideView["XPTargetLevelInput"]; } catch { }
                try { UICalculateLevelButton = (HudButton)leaftideView["XPCalculateLevelButton"]; } catch { }
                try { UICurrentLevelDisplay = (HudStaticText)leaftideView["XPCurrentLevel"]; } catch { }
                try { UICurrentXPDisplay = (HudStaticText)leaftideView["XPCurrentXPDisplay"]; } catch { }
                try { UIXPToTargetLevel = (HudStaticText)leaftideView["XPToTargetLevel"]; } catch { }
                try { UILevelBreakdown = (HudList)leaftideView["XPLevelBreakdown"]; } catch { }

                // Set up event handlers
                if (UIRefreshXPButton != null) {
                    UIRefreshXPButton.Hit += (s, e) => {
                        try {
                            isToolTriggeredXP = true;
                            UB.Core.Actions.InvokeChatParser("/xp all");

                            // Reset the flag after a delay to handle all incoming XP messages
                            System.Threading.Timer resetTimer = null;
                            resetTimer = new System.Threading.Timer(_ => {
                                isToolTriggeredXP = false;
                                resetTimer?.Dispose();
                            }, null, 5000, System.Threading.Timeout.Infinite); // Reset after 5 seconds

                            //WriteToChat("Refreshing XP data...");
                        }
                        catch (Exception ex) {
                            WriteToChat($"Error executing /xp all: {ex.Message}");
                            Logger.LogException(ex);
                        }
                    };
                }

                if (UICalculateLevelButton != null) {
                    UICalculateLevelButton.Hit += (s, e) => CalculateLevelProgression();
                }

                // Set up attribute button handlers
                SetupAttributeButton(UIStrengthPlus1, PropertyAttribute.Strength, 1);
                SetupAttributeButton(UIStrengthPlus10, PropertyAttribute.Strength, 10);
                SetupAttributeButton(UIEndurancePlus1, PropertyAttribute.Endurance, 1);
                SetupAttributeButton(UIEndurancePlus10, PropertyAttribute.Endurance, 10);
                SetupAttributeButton(UICoordinationPlus1, PropertyAttribute.Coordination, 1);
                SetupAttributeButton(UICoordinationPlus10, PropertyAttribute.Coordination, 10);
                SetupAttributeButton(UIQuicknessPlus1, PropertyAttribute.Quickness, 1);
                SetupAttributeButton(UIQuicknessPlus10, PropertyAttribute.Quickness, 10);
                SetupAttributeButton(UIFocusPlus1, PropertyAttribute.Focus, 1);
                SetupAttributeButton(UIFocusPlus10, PropertyAttribute.Focus, 10);
                SetupAttributeButton(UISelfPlus1, PropertyAttribute.Self, 1);
                SetupAttributeButton(UISelfPlus10, PropertyAttribute.Self, 10);
                SetupAttributeButton(UIHealthPlus1, PropertyAttribute.Health, 1);
                SetupAttributeButton(UIHealthPlus10, PropertyAttribute.Health, 10);
                SetupAttributeButton(UIStaminaPlus1, PropertyAttribute.Stamina, 1);
                SetupAttributeButton(UIStaminaPlus10, PropertyAttribute.Stamina, 10);
                SetupAttributeButton(UIManaPlus1, PropertyAttribute.Mana, 1);
                SetupAttributeButton(UIManaPlus10, PropertyAttribute.Mana, 10);

                // Set up chat message monitoring
                UB.Core.ChatBoxMessage += Core_ChatBoxMessage;

                // Set up view change handlers
                if (UB.LeaftideView?.view != null) {
                    UB.LeaftideView.view.VisibleChanged += LeaftideView_VisibleChanged;
                }

                Logger.WriteToChat("XP Calculator UI initialized successfully!");

                // Initial display update
                UpdateAttributeDisplay();
                UpdateCurrentXP();
                UpdateLevelDisplay();

            }
            catch (Exception ex) {
                Logger.WriteToChat($"ERROR: XP Calculator UI Init failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void Core_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                // Always process XP data when the UI is visible
                if (UB.LeaftideView?.view?.Visible == true && e.Text.StartsWith("[XP] Your XP cost for next")) {
                    ParseXPCostLine(e.Text);

                    // Only eat the output if the tool triggered it
                    if (isToolTriggeredXP) {
                        e.Eat = true;
                    }
                }

                // --- New: Parse stat change chat messages ---
                // Example: "Your base Strength is now 377!"
                var match = Regex.Match(e.Text, @"Your base (\w+) is now (\d+)!", RegexOptions.IgnoreCase);
                if (!match.Success) {
                    // Example: "Your base Maximum Stamina is now 648!"
                    match = Regex.Match(e.Text, @"Your base Maximum (\w+) is now (\d+)!", RegexOptions.IgnoreCase);
                }
                if (match.Success) {
                    string attrName = match.Groups[1].Value.ToLower();
                    int newValue = int.Parse(match.Groups[2].Value);
                    PropertyAttribute attr = PropertyAttribute.Undef;
                    switch (attrName) {
                        case "strength": attr = PropertyAttribute.Strength; break;
                        case "endurance": attr = PropertyAttribute.Endurance; break;
                        case "coordination": attr = PropertyAttribute.Coordination; break;
                        case "quickness": attr = PropertyAttribute.Quickness; break;
                        case "focus": attr = PropertyAttribute.Focus; break;
                        case "self": attr = PropertyAttribute.Self; break;
                        case "health": attr = PropertyAttribute.Health; break;
                        case "stamina": attr = PropertyAttribute.Stamina; break;
                        case "mana": attr = PropertyAttribute.Mana; break;
                    }
                    if (attr != PropertyAttribute.Undef && attributeData.ContainsKey(attr)) {
                        attributeData[attr].CurrentValue = newValue;
                        attributeData[attr].LastUpdated = DateTime.Now; // Mark as updated by chat
                        UpdateAttributeDisplay();
                    }
                }
                // --- End new stat change parsing ---
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ParseXPCostLine(string line) {
            try {
                // Pattern: "[XP] Your XP cost for next 1 Strength level is: 5,535,144,505,95s0"
                var pattern = @"\[XP\] Your XP cost for next 1 (\w+) level is: ([\d,]+)";
                var match = Regex.Match(line, pattern);

                if (match.Success) {
                    var attributeName = match.Groups[1].Value;
                    var costStr = match.Groups[2].Value.Replace(",", "");

                    if (long.TryParse(costStr, out long cost)) {
                        var attribute = GetAttributeFromName(attributeName);
                        if (attribute != PropertyAttribute.Undef && attributeData.ContainsKey(attribute)) {
                            attributeData[attribute].NextLevelCost = cost;
                            attributeData[attribute].LastUpdated = DateTime.Now;

                            // Get current attribute value from character
                            UpdateCurrentAttributeValue(attribute);

                            // Refresh the UI immediately
                            UpdateAttributeDisplay();

                            //Logger.WriteToChat($"Updated {attributeName}: {FormatXPInBillions(cost)} for next level");
                        }
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private PropertyAttribute GetAttributeFromName(string name) {
            switch (name.ToLower()) {
                case "strength": return PropertyAttribute.Strength;
                case "endurance": return PropertyAttribute.Endurance;
                case "coordination": return PropertyAttribute.Coordination;
                case "quickness": return PropertyAttribute.Quickness;
                case "focus": return PropertyAttribute.Focus;
                case "self": return PropertyAttribute.Self;
                case "maxhealth": return PropertyAttribute.Health;
                case "maxstamina": return PropertyAttribute.Stamina;
                case "maxmana": return PropertyAttribute.Mana;
                default: return PropertyAttribute.Undef;
            }
        }

        private void UpdateCurrentAttributeValue(PropertyAttribute attribute) {
            try {
                if (UB.Core.CharacterFilter == null) return;

                // Don't overwrite values that were recently updated by chat messages
                if (attributeData.ContainsKey(attribute)) {
                    var data = attributeData[attribute];
                    // If the value was updated within the last 5 seconds, don't overwrite it
                    if (data.LastUpdated > DateTime.Now.AddSeconds(-5)) {
                        return;
                    }
                }

                int currentValue = 0;

                // Handle vital attributes differently from regular attributes
                if (attribute == PropertyAttribute.Health || attribute == PropertyAttribute.Stamina || attribute == PropertyAttribute.Mana) {
                    // Use vital attribute access for Health, Stamina, Mana
                    switch (attribute) {
                        case PropertyAttribute.Health:
                            currentValue = (int)UB.Core.CharacterFilter.Vitals[CharFilterVitalType.Health].Base;
                            break;
                        case PropertyAttribute.Stamina:
                            currentValue = (int)UB.Core.CharacterFilter.Vitals[CharFilterVitalType.Stamina].Base;
                            break;
                        case PropertyAttribute.Mana:
                            currentValue = (int)UB.Core.CharacterFilter.Vitals[CharFilterVitalType.Mana].Base;
                            break;
                    }
                }
                else {
                    // Handle regular attributes (Strength, Endurance, etc.)
                    var attributeId = (int)attribute;
                    var characterAttribute = UB.Core.CharacterFilter.Underlying.Attribute[(Decal.Interop.Filters.eAttributeID)attributeId];
                    var baseAttribute = (int)characterAttribute.Base;
                    var innateAttribute = (int)characterAttribute.Creation;

                    // Total effective attribute for XP calculations should include innate
                    currentValue = baseAttribute;// + innateAttribute;
                }

                if (attributeData.ContainsKey(attribute)) {
                    attributeData[attribute].CurrentValue = currentValue;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void OnAttributeCalculatorOpened() {
            try {
                // Always auto-refresh XP data when the tab is opened
                RefreshXPData();
                // Load initial attribute values (but don't overwrite recently updated ones)
                UpdateAllCurrentAttributeValues();
                UpdateAttributeDisplay();
                UpdateCurrentXP();
                UpdateLevelDisplay();

            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateAttributeNameDisplays() {
            try {
                if (UIStrengthDisplay != null && attributeData.ContainsKey(PropertyAttribute.Strength)) {
                    var data = attributeData[PropertyAttribute.Strength];
                    UIStrengthDisplay.Text = $"{data.Name} ({data.CurrentValue})";
                }

                if (UIEnduranceDisplay != null && attributeData.ContainsKey(PropertyAttribute.Endurance)) {
                    var data = attributeData[PropertyAttribute.Endurance];
                    UIEnduranceDisplay.Text = $"{data.Name} ({data.CurrentValue})";
                }

                // Repeat for all other attributes...
                if (UICoordinationDisplay != null && attributeData.ContainsKey(PropertyAttribute.Coordination)) {
                    var data = attributeData[PropertyAttribute.Coordination];
                    UICoordinationDisplay.Text = $"{data.Name} ({data.CurrentValue})";
                }

                if (UIQuicknessDisplay != null && attributeData.ContainsKey(PropertyAttribute.Quickness)) {
                    var data = attributeData[PropertyAttribute.Quickness];
                    UIQuicknessDisplay.Text = $"{data.Name} ({data.CurrentValue})";
                }

                if (UIFocusDisplay != null && attributeData.ContainsKey(PropertyAttribute.Focus)) {
                    var data = attributeData[PropertyAttribute.Focus];
                    UIFocusDisplay.Text = $"{data.Name} ({data.CurrentValue})";
                }

                if (UISelfDisplay != null && attributeData.ContainsKey(PropertyAttribute.Self)) {
                    var data = attributeData[PropertyAttribute.Self];
                    UISelfDisplay.Text = $"{data.Name} ({data.CurrentValue})";
                }

                if (UIHealthDisplay != null && attributeData.ContainsKey(PropertyAttribute.Health)) {
                    var data = attributeData[PropertyAttribute.Health];
                    UIHealthDisplay.Text = $"{data.Name} ({data.CurrentValue})";
                }

                if (UIStaminaDisplay != null && attributeData.ContainsKey(PropertyAttribute.Stamina)) {
                    var data = attributeData[PropertyAttribute.Stamina];
                    UIStaminaDisplay.Text = $"{data.Name} ({data.CurrentValue})";
                }

                if (UIManaDisplay != null && attributeData.ContainsKey(PropertyAttribute.Mana)) {
                    var data = attributeData[PropertyAttribute.Mana];
                    UIManaDisplay.Text = $"{data.Name} ({data.CurrentValue})";
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateAttributeDisplay() {
            try {
                // Update attribute name displays with current values
                UpdateAttributeNameDisplays();

                // Update button text with costs
                UpdateAttributeButtonText();

                // Update last updated time with relative format
                var validUpdates = attributeData.Values.Where(x => x.LastUpdated != DateTime.MinValue).ToList();
                var lastUpdate = validUpdates.Any() ? validUpdates.Max(x => x.LastUpdated) : DateTime.MinValue;
                if (UILastUpdated != null && lastUpdate != DateTime.MinValue) {
                    UILastUpdated.Text = GetRelativeTimeString(lastUpdate);
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private string GetRelativeTimeString(DateTime updateTime) {
            var timeSpan = DateTime.Now - updateTime;

            if (timeSpan.TotalMinutes < 1) {
                return $"{(int)timeSpan.TotalSeconds} seconds ago";
            }
            else if (timeSpan.TotalHours < 1) {
                return $"{(int)timeSpan.TotalMinutes} minutes ago";
            }
            else {
                return $"{(int)timeSpan.TotalHours} hours ago";
            }
        }

        private void SetupAttributeButton(HudButton button, PropertyAttribute attribute, int levels) {
            if (button != null) {
                button.Hit += (s, e) => RaiseAttribute(attribute, levels);
            }
        }

        private void RaiseAttribute(PropertyAttribute attribute, int levels) {
            try {
                var data = attributeData[attribute];

                // Calculate the total cost for multiple levels
                long totalCost = CalculateMultiLevelCost(data, levels);

                // Verify we have actual cost data
                if (data.NextLevelCost <= 0) {
                    WriteToChat($"No XP cost data for {data.Name}. Please use '/xp all' first.");
                    return;
                }

                if (currentLevelData.UnassignedXP >= totalCost) {
                    // Get the correct abbreviated attribute name for the command
                    string attrAbbrev = GetAttributeAbbreviation(attribute);

                    // Execute the raise command with correct abbreviation
                    UB.Core.Actions.InvokeChatParser($"/attr {attrAbbrev} {levels}");
                    WriteToChat($"Raising {data.Name} by {levels} levels for {FormatXPInBillions(totalCost)}");

                    // Refresh data after raising attribute
                    System.Threading.Timer refreshTimer = null;
                    refreshTimer = new System.Threading.Timer(_ => {
                        try {
                            RefreshXPData();
                            // Don't call UpdateAllCurrentAttributeValues() here as it overwrites chat-updated values
                            UpdateAttributeDisplay();
                            UpdateCurrentXP();
                            UpdateLevelDisplay();
                            refreshTimer?.Dispose();
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    }, null, 1000, System.Threading.Timeout.Infinite); // Refresh after 1 second
                }
                else {
                    WriteToChat($"Not enough XP! Need {FormatXPInBillions(totalCost)}, have {FormatXPInBillions(currentLevelData.UnassignedXP)}");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error raising {attribute}: {ex.Message}");
            }
        }

        private long CalculateMultiLevelCost(AttributeXPData data, int levels) {
            try {
                if (levels == 1) {
                    // For single level, use the exact cost from /xp all
                    return data.NextLevelCost;
                }
                else {
                    // For multiple levels, estimate based on the exponential growth pattern
                    // Since we know the exact cost for the next level, we can estimate subsequent levels
                    long totalCost = 0;
                    long currentLevelCost = data.NextLevelCost;

                    for (int i = 0; i < levels; i++) {
                        totalCost += currentLevelCost;
                        // Each subsequent level costs approximately 7.7% more (AttributeXpMod)
                        currentLevelCost = (long)(currentLevelCost * (1 + AttributeXPHelper.AttributeXpMod));
                    }

                    return totalCost;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                // Fallback to simple multiplication if calculation fails
                return data.NextLevelCost * levels;
            }
        }

        private string GetAttributeAbbreviation(PropertyAttribute attribute) {
            switch (attribute) {
                case PropertyAttribute.Strength: return "str";
                case PropertyAttribute.Endurance: return "end";
                case PropertyAttribute.Coordination: return "coo";
                case PropertyAttribute.Quickness: return "qui";
                case PropertyAttribute.Focus: return "foc";
                case PropertyAttribute.Self: return "sel";
                case PropertyAttribute.Health: return "hea";
                case PropertyAttribute.Stamina: return "sta";
                case PropertyAttribute.Mana: return "man";
                default: return attribute.ToString().ToLower();
            }
        }


        private void UpdateAttributeButtonText() {
            try {
                // Update +1 buttons with actual costs
                UpdateButtonText(UIStrengthPlus1, PropertyAttribute.Strength, 1);
                UpdateButtonText(UIEndurancePlus1, PropertyAttribute.Endurance, 1);
                UpdateButtonText(UICoordinationPlus1, PropertyAttribute.Coordination, 1);
                UpdateButtonText(UIQuicknessPlus1, PropertyAttribute.Quickness, 1);
                UpdateButtonText(UIFocusPlus1, PropertyAttribute.Focus, 1);
                UpdateButtonText(UISelfPlus1, PropertyAttribute.Self, 1);
                UpdateButtonText(UIHealthPlus1, PropertyAttribute.Health, 1);
                UpdateButtonText(UIStaminaPlus1, PropertyAttribute.Stamina, 1);
                UpdateButtonText(UIManaPlus1, PropertyAttribute.Mana, 1);

                // Update +10 buttons with actual costs
                UpdateButtonText(UIStrengthPlus10, PropertyAttribute.Strength, 10);
                UpdateButtonText(UIEndurancePlus10, PropertyAttribute.Endurance, 10);
                UpdateButtonText(UICoordinationPlus10, PropertyAttribute.Coordination, 10);
                UpdateButtonText(UIQuicknessPlus10, PropertyAttribute.Quickness, 10);
                UpdateButtonText(UIFocusPlus10, PropertyAttribute.Focus, 10);
                UpdateButtonText(UISelfPlus10, PropertyAttribute.Self, 10);
                UpdateButtonText(UIHealthPlus10, PropertyAttribute.Health, 10);
                UpdateButtonText(UIStaminaPlus10, PropertyAttribute.Stamina, 10);
                UpdateButtonText(UIManaPlus10, PropertyAttribute.Mana, 10);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateButtonText(HudButton button, PropertyAttribute attribute, int levels) {
            try {
                if (button == null || !attributeData.ContainsKey(attribute)) return;

                var data = attributeData[attribute];
                if (data.NextLevelCost > 0) {
                    long cost = levels == 1 ? data.NextLevelCost : CalculateMultiLevelCost(data, levels);
                    button.Text = $" {FormatXPInBillions(cost)}";

                    // Only show red image if cost is higher than available XP
                    if (cost > currentLevelData.UnassignedXP) {
                        // Red - cannot afford (cost > available XP)
                        button.Image = 0x06003357;
                    }
                    else {
                        // Can afford - no image
                    }
                }
                else {
                    button.Text = $"(?)";
                    // Unknown cost - no image
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateCurrentXP() {
            try {
                if (UB.Core.CharacterFilter != null) {
                    // Update level data
                    currentLevelData.CurrentLevel = UB.Core.CharacterFilter.Level;
                    currentLevelData.TotalXP = UB.Core.CharacterFilter.TotalXP;
                    currentLevelData.UnassignedXP = UB.Core.CharacterFilter.UnassignedXP;

                    // Update the unassigned XP display
                    if (UIUnassignedXP != null) {
                        UIUnassignedXP.Text = $"Unassigned: {FormatXPInBillions(currentLevelData.UnassignedXP)}";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateLevelDisplay() {
            try {
                if (UICurrentLevelDisplay != null) {
                    UICurrentLevelDisplay.Text = $"Current Level: {currentLevelData.CurrentLevel}";
                }

                if (UICurrentXPDisplay != null) {
                    UICurrentXPDisplay.Text = $"Total: {FormatXPInBillions(currentLevelData.TotalXP)}";
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private string FormatXPInBillions(long xp) {
            if (xp >= 1_000_000_000_000_000) {
                // Trillions
                double trillions = xp / 1_000_000_000_000_000.0;
                return $"{trillions:F1}Q";
            }
            else if (xp >= 1_000_000_000_000) {
                // Trillions
                double trillions = xp / 1_000_000_000_000.0;
                return $"{trillions:F1}T";
            }
            else if (xp >= 1_000_000_000) {
                // Billions
                double billions = xp / 1_000_000_000.0;
                return $"{billions:F1}B";
            }
            else if (xp >= 1_000_000) {
                // Millions
                double millions = xp / 1_000_000.0;
                return $"{millions:F1}M";
            }
            else {
                return $"{xp:N0}";
            }
        }

        private void CalculateLevelProgression() {
            try {
                var targetLevelText = UITargetLevelInput?.Text ?? "";
                if (!int.TryParse(targetLevelText, out int targetLevel) || targetLevel <= currentLevelData.CurrentLevel) {
                    WriteToChat($"Please enter a valid target level higher than your current level ({currentLevelData.CurrentLevel})");
                    return;
                }

                if (targetLevel > 999) {
                    WriteToChat("Maximum level 999 for calculations");
                    return;
                }

                // Calculate XP needed for target level
                long totalXPNeeded = LevelingHelper.GetXPBetweenLevels(currentLevelData.CurrentLevel, targetLevel);

                // Update the XP needed display
                if (UIXPToTargetLevel != null) {
                    UIXPToTargetLevel.Text = $"XP needed: {FormatXPInBillions(totalXPNeeded)}";
                }

                // Populate level breakdown with individual level costs
                UpdateLevelBreakdownWithIndividualLevels(currentLevelData.CurrentLevel, targetLevel);

                WriteToChat($"XP needed to reach level {targetLevel}: {FormatXPInBillions(totalXPNeeded)}");

            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error calculating level progression: {ex.Message}");
            }
        }

        private void UpdateAllCurrentAttributeValues() {
            try {
                // Update all current attribute values from character
                foreach (PropertyAttribute attribute in Enum.GetValues(typeof(PropertyAttribute))) {
                    if (attribute != PropertyAttribute.Undef) {
                        UpdateCurrentAttributeValue(attribute);
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void RefreshXPData() {
            try {
                // Set flag to indicate this XP command was triggered by the tool
                isToolTriggeredXP = true;

                // Trigger the /xp all command to get fresh data
                UB.Core.Actions.InvokeChatParser("/xp all");

                // Reset the flag after a delay to handle all incoming XP messages
                System.Threading.Timer resetTimer = null;
                resetTimer = new System.Threading.Timer(_ => {
                    isToolTriggeredXP = false;
                    resetTimer?.Dispose();
                }, null, 5000, System.Threading.Timeout.Infinite); // Reset after 5 seconds

                // Update current XP values immediately
                UpdateCurrentXP();

                // Load initial attribute values (but don't overwrite recently updated ones)
                UpdateAllCurrentAttributeValues();

                //WriteToChat("Refreshing XP data...");

            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error refreshing XP data: {ex.Message}");
            }
        }

        private void UpdateLevelBreakdownWithIndividualLevels(int startLevel, int targetLevel) {
            try {
                if (UILevelBreakdown == null) return;

                UILevelBreakdown.ClearRows();

                // Show each individual level and its cost
                for (int level = startLevel + 1; level <= targetLevel && UILevelBreakdown.RowCount < 12; level++) {
                    long xpForThisLevel = LevelingHelper.GetXPForNextLevel(level - 1);

                    var row = UILevelBreakdown.AddRow();
                    var displayText = $"Level {level}: {FormatXPInBillions(xpForThisLevel)}";
                    ((HudStaticText)row[0]).Text = displayText;
                }

                // If we have more levels than can fit, show a summary
                if (targetLevel - startLevel > 12) {
                    var row = UILevelBreakdown.AddRow();
                    ((HudStaticText)row[0]).Text = $"... and {targetLevel - startLevel - 12} more levels";
                }

            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UiUpdateTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e) {
            if ((DateTime.Now - lastUiUpdate).TotalMilliseconds < 500) return;
            lastUiUpdate = DateTime.Now;
            try {
                // Only update when the XP Calculator tab is visible
                if (UB.LeaftideView?.view?.Visible == true) {
                    UpdateCurrentXP();
                    UpdateLevelDisplay();
                    UpdateAttributeDisplay();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateXPCalcTimers(bool tabVisible) {
            if (tabVisible) {
                if (!xpUiTimerRunning) {
                    uiUpdateTimer.Start();
                    xpUiTimerRunning = true;
                }
                if (!renderFrameSubscribed) {
                    UB.Core.RenderFrame += Core_RenderFrame;
                    renderFrameSubscribed = true;
                }
            } else {
                if (xpUiTimerRunning) {
                    uiUpdateTimer.Stop();
                    xpUiTimerRunning = false;
                }
                if (renderFrameSubscribed) {
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    renderFrameSubscribed = false;
                }
            }
        }

        // Call UpdateXPCalcTimers when the tab is shown/hidden
        private void LeaftideView_VisibleChanged(object sender, EventArgs e) {
            bool tabVisible = UB.LeaftideView?.view?.Visible == true && /* check if XP tab is selected */ true; // TODO: add actual tab check
            UpdateXPCalcTimers(tabVisible);
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            if ((DateTime.Now - lastUiUpdate).TotalMilliseconds < 500) return;
            lastUiUpdate = DateTime.Now;
            // No polling logic here anymore
        }

        protected override void Dispose(bool disposing) {
            if (disposing) {
                try {
                    if (uiUpdateTimer != null) {
                        uiUpdateTimer.Stop();
                        uiUpdateTimer.Dispose();
                    }

                    UB.Core.ChatBoxMessage -= Core_ChatBoxMessage;

                    if (UB.LeaftideView?.view != null) {
                        UB.LeaftideView.view.VisibleChanged -= LeaftideView_VisibleChanged;
                    }
                    UB.Core.RenderFrame -= Core_RenderFrame;
                }
                catch (Exception ex) {
                    Logger.LogException(ex);
                }
            }
            base.Dispose(disposing);
        }
    }
}