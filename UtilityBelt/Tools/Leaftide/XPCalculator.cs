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



        // No UI controls - those belong in LeaftideView

        // Auto-Upgrade Settings
        [Summary("Enable auto-upgrade of attributes")]
        public readonly Setting<bool> AutoUpgradeEnabled = new Setting<bool>(false);
        
        [Summary("Check interval for auto-upgrade in minutes")]
        public readonly Setting<int> AutoUpgradeInterval = new Setting<int>(5);
        
        [Summary("Priority order for auto-upgrade (comma-separated attribute names)")]
        public readonly Setting<string> AutoUpgradePriority = new Setting<string>("Coordination,Quickness,Strength,Endurance,Focus,Self,MaxHealth,MaxStamina,MaxMana");
        
        [Summary("Auto-upgrade enabled for Strength")]
        public readonly Setting<bool> AutoUpgradeStrength = new Setting<bool>(false);
        [Summary("Auto-upgrade enabled for Endurance")]
        public readonly Setting<bool> AutoUpgradeEndurance = new Setting<bool>(false);
        [Summary("Auto-upgrade enabled for Coordination")]
        public readonly Setting<bool> AutoUpgradeCoordination = new Setting<bool>(false);
        [Summary("Auto-upgrade enabled for Quickness")]
        public readonly Setting<bool> AutoUpgradeQuickness = new Setting<bool>(false);
        [Summary("Auto-upgrade enabled for Focus")]
        public readonly Setting<bool> AutoUpgradeFocus = new Setting<bool>(false);
        [Summary("Auto-upgrade enabled for Self")]
        public readonly Setting<bool> AutoUpgradeSelf = new Setting<bool>(false);
        [Summary("Auto-upgrade enabled for MaxHealth")]
        public readonly Setting<bool> AutoUpgradeHealth = new Setting<bool>(false);
        [Summary("Auto-upgrade enabled for MaxStamina")]
        public readonly Setting<bool> AutoUpgradeStamina = new Setting<bool>(false);
        [Summary("Auto-upgrade enabled for MaxMana")]
        public readonly Setting<bool> AutoUpgradeMana = new Setting<bool>(false);

        // Data storage
        private Dictionary<PropertyAttribute, AttributeXPData> attributeData = new Dictionary<PropertyAttribute, AttributeXPData>();
        private bool isToolTriggeredXP = false;
        private bool hasBeenInitialized = false;
        
        // Auto-upgrade state
        private bool renderFrameSubscribed = false;
        private bool waitingForConfirmation = false;
        private PropertyAttribute currentUpgradeAttribute = PropertyAttribute.Undef;
        private DateTime lastUpgradeAttempt = DateTime.MinValue;
        private DateTime lastAutoUpgradeCheck = DateTime.MinValue;

        /// <summary>
        /// Public access to attribute data for LeaftideView
        /// </summary>
        public Dictionary<PropertyAttribute, AttributeXPData> AttributeData => attributeData;

        /// <summary>
        /// Debug method to check current state
        /// </summary>
        public void DebugState() {
            Logger.Debug($"XP Calculator Debug State:");
            Logger.Debug($"  - hasBeenInitialized: {hasBeenInitialized}");
            Logger.Debug($"  - isToolTriggeredXP: {isToolTriggeredXP}");
            Logger.Debug($"  - CharacterFilter exists: {UB.Core.CharacterFilter != null}");
            Logger.Debug($"  - Server: {UB.Core.CharacterFilter?.Server ?? "null"}");
            Logger.Debug($"  - ChatBoxMessage event: Event handler registered");
        }

        /// <summary>
        /// Refresh XP data by triggering /xp all command
        /// </summary>
        public void RefreshXPData() {
            try {
                // Prevent multiple simultaneous calls
                if (isToolTriggeredXP) {
                    return;
                }
                
                // Set flag to indicate this XP command was triggered by the tool
                isToolTriggeredXP = true;

                // Trigger the /xp all command to get fresh data
                UB.Core.Actions.InvokeChatParser("/xp all");

                // Reset the flag after a delay to handle all incoming XP messages
                System.Threading.Timer resetTimer = null;
                resetTimer = new System.Threading.Timer(_ => {
                    try {
                        isToolTriggeredXP = false;
                        resetTimer?.Dispose();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                }, null, 5000, System.Threading.Timeout.Infinite); // Reset after 5 seconds
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        /// <summary>
        /// Get current character's XP and level data
        /// </summary>
        public (int Level, long TotalXP, long UnassignedXP) GetCurrentXPData() {
            try {
                if (UB.Core.CharacterFilter != null) {
                    return (
                        UB.Core.CharacterFilter.Level,
                        UB.Core.CharacterFilter.TotalXP,
                        UB.Core.CharacterFilter.UnassignedXP
                    );
                }
                return (0, 0, 0);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return (0, 0, 0);
            }
        }

        /// <summary>
        /// Format XP value in human-readable format (B for billions, T for trillions, etc.)
        /// </summary>
        public static string FormatXPInBillions(long xp) {
            if (xp >= 1_000_000_000_000_000) {
                // Quadrillions
                double quadrillions = xp / 1_000_000_000_000_000.0;
                return $"{quadrillions:F1}Q";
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









        public XPCalculator(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            if (UB.WorldName != "InfiniteLeaftide" && !UB.Plugin.ForceLeaftideFeatures.Value) return;
            base.Init();

            InitializeAttributeData();

            // Re-enable chat message processing for attribute raising and XP cost parsing
            UB.Core.ChatBoxMessage += Core_ChatBoxMessage;
            
            // Update RenderFrame subscription based on auto-upgrade setting
            AutoUpgradeEnabled.Changed += (s, e) => UpdateRenderFrameSubscription();
            UpdateRenderFrameSubscription();
        }

        /// <summary>
        /// Initialize XP Calculator after Leaftide is fully active
        /// </summary>
        public void InitAfterLeaftide() {
            try {
                // Prevent duplicate initialization
                if (hasBeenInitialized) {
                    return;
                }
                
                // Check if we're on a Leaftide server
                if (UB.Core.CharacterFilter?.Server?.ToLowerInvariant().Contains("leaftide") == true) {
                    // Trigger initial XP data collection
                    RefreshXPData();
                    
                    // Mark as initialized
                    hasBeenInitialized = true;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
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





        private void Core_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                // Handle XP cost messages
                if (e.Text.StartsWith("[XP] Your XP cost for next")) {
                    // Always process XP data when the tool triggered it
                    if (isToolTriggeredXP) {
                        ParseXPCostLine(e.Text);
                        e.Eat = true;
                    } else {
                        // Only process data when UI is visible for manual XP commands
                        if (UB.LeaftideView?.view?.Visible == true) {
                            ParseXPCostLine(e.Text);
                        }
                    }
                }

                // --- Handle /xp commands from LeaftideView ---
                // Example: "/xp Strength 10" -> convert to "/attr str 10"
                var xpCommandMatch = Regex.Match(e.Text, @"^/xp\s+(\w+)\s+(\d+)$", RegexOptions.IgnoreCase);
                if (xpCommandMatch.Success) {
                    string attributeName = xpCommandMatch.Groups[1].Value;
                    int levels = int.Parse(xpCommandMatch.Groups[2].Value);
                    
                    // Convert attribute name to abbreviation
                    string attrAbbrev = GetAttributeAbbreviation(attributeName);
                    if (!string.IsNullOrEmpty(attrAbbrev)) {
                        // Eat the original /xp command
                        e.Eat = true;
                        
                        // Send the proper /attr command
                        string attrCommand = $"/attr {attrAbbrev} {levels}";
                        UB.Core.Actions.InvokeChatParser(attrCommand);
                        
                        Logger.Debug($"Converted /xp {attributeName} {levels} to {attrCommand}");
                    } else {
                        Logger.WriteToChat($"Unknown attribute: {attributeName}. Valid attributes: Strength, Endurance, Coordination, Quickness, Focus, Self, MaxHealth, MaxStamina, MaxMana");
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
                    }
                }
                // --- End new stat change parsing ---
                
                // --- Handle confirmation messages for auto-upgrade ---
                if (waitingForConfirmation && currentUpgradeAttribute != PropertyAttribute.Undef) {
                    // Check if this is a confirmation for the attribute we're upgrading
                    var confirmMatch = Regex.Match(e.Text, @"Your base (\w+) is now (\d+)!", RegexOptions.IgnoreCase);
                    if (!confirmMatch.Success) {
                        confirmMatch = Regex.Match(e.Text, @"Your base Maximum (\w+) is now (\d+)!", RegexOptions.IgnoreCase);
                    }
                    if (confirmMatch.Success) {
                        string attrName = confirmMatch.Groups[1].Value.ToLower();
                        PropertyAttribute confirmedAttr = PropertyAttribute.Undef;
                        switch (attrName) {
                            case "strength": confirmedAttr = PropertyAttribute.Strength; break;
                            case "endurance": confirmedAttr = PropertyAttribute.Endurance; break;
                            case "coordination": confirmedAttr = PropertyAttribute.Coordination; break;
                            case "quickness": confirmedAttr = PropertyAttribute.Quickness; break;
                            case "focus": confirmedAttr = PropertyAttribute.Focus; break;
                            case "self": confirmedAttr = PropertyAttribute.Self; break;
                            case "health": confirmedAttr = PropertyAttribute.Health; break;
                            case "stamina": confirmedAttr = PropertyAttribute.Stamina; break;
                            case "mana": confirmedAttr = PropertyAttribute.Mana; break;
                        }
                        if (confirmedAttr == currentUpgradeAttribute) {
                            waitingForConfirmation = false;
                            currentUpgradeAttribute = PropertyAttribute.Undef;
                            lastUpgradeAttempt = DateTime.Now;
                            // Brief delay before next upgrade attempt
                            System.Threading.Timer delayTimer = null;
                            delayTimer = new System.Threading.Timer(_ => {
                                try {
                                    delayTimer?.Dispose();
                                }
                                catch (Exception ex2) {
                                    Logger.LogException(ex2);
                                }
                            }, null, 500, System.Threading.Timeout.Infinite);
                        }
                    }
                }
                // --- End confirmation handling ---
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

        /// <summary>
        /// Convert attribute name to abbreviation for /attr command
        /// </summary>
        private string GetAttributeAbbreviation(string attributeName) {
            switch (attributeName.ToLower()) {
                case "strength": return "str";
                case "endurance": return "end";
                case "coordination": return "coo";
                case "quickness": return "qui";
                case "focus": return "foc";
                case "self": return "sel";
                case "maxhealth": return "hea";
                case "maxstamina": return "sta";
                case "maxmana": return "man";
                default: return null;
            }
        }

        /// <summary>
        /// Update RenderFrame subscription based on auto-upgrade setting
        /// </summary>
        private void UpdateRenderFrameSubscription() {
            bool shouldSubscribe = AutoUpgradeEnabled.Value;
            if (shouldSubscribe && !renderFrameSubscribed) {
                UB.Core.RenderFrame += Core_RenderFrame_AutoUpgrade;
                renderFrameSubscribed = true;
                Logger.Debug("[XP] Subscribed to RenderFrame for auto-upgrade");
            }
            else if (!shouldSubscribe && renderFrameSubscribed) {
                UB.Core.RenderFrame -= Core_RenderFrame_AutoUpgrade;
                renderFrameSubscribed = false;
                waitingForConfirmation = false;
                currentUpgradeAttribute = PropertyAttribute.Undef;
                Logger.Debug("[XP] Unsubscribed from RenderFrame for auto-upgrade");
            }
        }
        
        /// <summary>
        /// RenderFrame handler for auto-upgrade checks
        /// </summary>
        private void Core_RenderFrame_AutoUpgrade(object sender, EventArgs e) {
            try {
                if (!AutoUpgradeEnabled.Value) {
                    return;
                }
                
                // Check if enough time has passed since last check (interval is in minutes, convert to milliseconds)
                if (lastAutoUpgradeCheck != DateTime.MinValue) {
                    double timeSinceLastCheck = (DateTime.Now - lastAutoUpgradeCheck).TotalMilliseconds;
                    int intervalMs = AutoUpgradeInterval.Value * 60 * 1000; // Convert minutes to milliseconds
                    if (timeSinceLastCheck < intervalMs) {
                        return; // Not time yet
                    }
                }
                
                lastAutoUpgradeCheck = DateTime.Now;
                
                // Don't process if waiting for confirmation
                if (waitingForConfirmation) {
                    return;
                }
                
                ProcessAutoUpgrade();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        /// <summary>
        /// Process one auto-upgrade cycle
        /// </summary>
        private void ProcessAutoUpgrade() {
            try {
                if (!AutoUpgradeEnabled.Value || waitingForConfirmation) {
                    return;
                }
                
                // Check if enough time has passed since last upgrade attempt (brief delay between upgrades)
                if (lastUpgradeAttempt != DateTime.MinValue && (DateTime.Now - lastUpgradeAttempt).TotalMilliseconds < 500) {
                    return;
                }
                
                var (level, totalXP, unassignedXP) = GetCurrentXPData();
                
                // Get priority-ordered list of enabled attributes
                var enabledAttributes = GetEnabledAttributesInPriorityOrder();
                if (enabledAttributes.Count == 0) {
                    return; // No attributes enabled
                }
                
                // Try to upgrade each attribute in priority order
                foreach (var attr in enabledAttributes) {
                    if (waitingForConfirmation) {
                        break; // Already processing an upgrade
                    }
                    
                    if (!attributeData.ContainsKey(attr)) {
                        continue;
                    }
                    
                    var data = attributeData[attr];
                    if (data.NextLevelCost <= 0) {
                        continue; // No cost data available
                    }
                    
                    // Check if we have enough XP for this upgrade
                    if (unassignedXP >= data.NextLevelCost) {
                        // Perform upgrade
                        PerformAttributeUpgrade(attr, data);
                        return; // Exit after first successful upgrade attempt
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        /// <summary>
        /// Get list of enabled attributes in priority order
        /// </summary>
        private List<PropertyAttribute> GetEnabledAttributesInPriorityOrder() {
            var enabled = new List<PropertyAttribute>();
            
            // Build priority map from setting
            var priorityList = AutoUpgradePriority.Value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToList();
            
            var attributeMap = new Dictionary<string, PropertyAttribute> {
                { "Strength", PropertyAttribute.Strength },
                { "Endurance", PropertyAttribute.Endurance },
                { "Coordination", PropertyAttribute.Coordination },
                { "Quickness", PropertyAttribute.Quickness },
                { "Focus", PropertyAttribute.Focus },
                { "Self", PropertyAttribute.Self },
                { "MaxHealth", PropertyAttribute.Health },
                { "MaxStamina", PropertyAttribute.Stamina },
                { "MaxMana", PropertyAttribute.Mana }
            };
            
            // Add enabled attributes in priority order
            foreach (var priorityName in priorityList) {
                if (attributeMap.ContainsKey(priorityName)) {
                    var attr = attributeMap[priorityName];
                    if (IsAttributeAutoUpgradeEnabled(attr)) {
                        enabled.Add(attr);
                    }
                }
            }
            
            // Add any enabled attributes not in priority list (shouldn't happen, but just in case)
            var allAttributes = new[] {
                PropertyAttribute.Strength, PropertyAttribute.Endurance, PropertyAttribute.Coordination,
                PropertyAttribute.Quickness, PropertyAttribute.Focus, PropertyAttribute.Self,
                PropertyAttribute.Health, PropertyAttribute.Stamina, PropertyAttribute.Mana
            };
            foreach (var attr in allAttributes) {
                if (!enabled.Contains(attr) && IsAttributeAutoUpgradeEnabled(attr)) {
                    enabled.Add(attr);
                }
            }
            
            return enabled;
        }
        
        /// <summary>
        /// Check if an attribute has auto-upgrade enabled
        /// </summary>
        private bool IsAttributeAutoUpgradeEnabled(PropertyAttribute attr) {
            switch (attr) {
                case PropertyAttribute.Strength: return AutoUpgradeStrength.Value;
                case PropertyAttribute.Endurance: return AutoUpgradeEndurance.Value;
                case PropertyAttribute.Coordination: return AutoUpgradeCoordination.Value;
                case PropertyAttribute.Quickness: return AutoUpgradeQuickness.Value;
                case PropertyAttribute.Focus: return AutoUpgradeFocus.Value;
                case PropertyAttribute.Self: return AutoUpgradeSelf.Value;
                case PropertyAttribute.Health: return AutoUpgradeHealth.Value;
                case PropertyAttribute.Stamina: return AutoUpgradeStamina.Value;
                case PropertyAttribute.Mana: return AutoUpgradeMana.Value;
                default: return false;
            }
        }
        
        /// <summary>
        /// Perform a single attribute upgrade (+1)
        /// </summary>
        private void PerformAttributeUpgrade(PropertyAttribute attr, AttributeXPData data) {
            try {
                if (waitingForConfirmation) {
                    return; // Already waiting for a confirmation
                }
                
                string attrAbbrev = GetAttributeAbbreviation(data.Name);
                if (string.IsNullOrEmpty(attrAbbrev)) {
                    return;
                }
                
                // Check XP one more time
                var (level, totalXP, unassignedXP) = GetCurrentXPData();
                if (unassignedXP < data.NextLevelCost) {
                    return; // Not enough XP
                }
                
                // Set waiting state
                waitingForConfirmation = true;
                currentUpgradeAttribute = attr;
                
                // Send upgrade command
                string command = $"/attr {attrAbbrev} 1";
                UB.Core.Actions.InvokeChatParser(command);
                
                Logger.WriteToChat($"[XP] Auto-upgrading {data.Name} +1 (cost: {FormatXPInBillions(data.NextLevelCost)})");
                
                // Set timeout in case confirmation never arrives
                System.Threading.Timer timeoutTimer = null;
                timeoutTimer = new System.Threading.Timer(_ => {
                    try {
                        if (waitingForConfirmation && currentUpgradeAttribute == attr) {
                            waitingForConfirmation = false;
                            currentUpgradeAttribute = PropertyAttribute.Undef;
                            lastUpgradeAttempt = DateTime.Now;
                            Logger.WriteToChat($"[XP] Auto-upgrade timeout for {data.Name}, retrying next cycle");
                        }
                        timeoutTimer?.Dispose();
                    }
                    catch (Exception ex2) {
                        Logger.LogException(ex2);
                    }
                }, null, 5000, System.Threading.Timeout.Infinite);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                waitingForConfirmation = false;
                currentUpgradeAttribute = PropertyAttribute.Undef;
            }
        }
        
        #region Commands
        #region /ub xpdebug
        [Summary("Debug XP Calculator state")]
        [Usage("/ub xpdebug")]
        [CommandPattern("xpdebug", @"^$")]
        public void DoXPDebug(string _, Match _2) {
            DebugState();
        }
        #endregion
        #endregion Commands












































        protected override void Dispose(bool disposing) {
            if (disposing) {
                try {
                    // Unsubscribe from RenderFrame
                    if (renderFrameSubscribed) {
                        UB.Core.RenderFrame -= Core_RenderFrame_AutoUpgrade;
                        renderFrameSubscribed = false;
                    }
                    
                    // Unsubscribe from settings change events
                    AutoUpgradeEnabled.Changed -= (s, e) => UpdateRenderFrameSubscription();
                    
                    UB.Core.ChatBoxMessage -= Core_ChatBoxMessage;
                }
                catch (Exception ex) {
                    Logger.LogException(ex);
                }
            }
            base.Dispose(disposing);
        }
    }
}