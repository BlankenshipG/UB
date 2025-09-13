using System;
using Decal.Adapter;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using VirindiViewService.Controls;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Settings;
using UtilityBelt.Service.Lib.Settings;
using Decal.Adapter.Wrappers;
using System.Collections.ObjectModel;

namespace UtilityBelt.Tools {
    [Name("DispelTool")]
    [Summary("Automatically uses Rune of Dispel when needed based on configurable conditions.")]
    [FullDescription(@"
    Monitors character status and automatically uses Rune of Dispel when harmful debuffs are detected.
    Provides configurable settings for which debuffs to dispel and timing controls.
    Only available on InfiniteLeaftide server.
    ")]
    public class DispelTool : ToolBase {
        private Timer dispelMonitorTimer = new Timer();
        private DateTime lastDispelTime = DateTime.MinValue;
        private List<DebuffInfo> currentDebuffs = new List<DebuffInfo>();
        private int dispelAttemptCount = 0;
        private DateTime lastAttemptTime = DateTime.MinValue;
        private const int MAX_DISPEL_RETRIES = 3;

        // Auto-Enlighten variables
        private DateTime lastEnlightenTime = DateTime.MinValue;
        private int enlightenAttemptCount = 0;
        private const int MAX_ENLIGHTEN_RETRIES = 2;

        // UI Controls
        private HudCheckBox UIDispelEnabled;
        private HudButton UIDispelNow;
        private HudStaticText UIDispelStatus;
        private HudList UIDebuffList;
        private HudTextBox UIDispelCooldown;
        private HudCheckBox UIAutoDispelVuln;
        private HudCheckBox UIAutoDispelImperil;
        private HudCheckBox UIAutoDispelWeakness;
        private HudCheckBox UIAutoDispelSlowness;
        private HudCheckBox UIAutoDispelBane;

        public DispelTool(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        #region Tool Integration
        [Summary("Enable the Dispel Tool and show in toolbar")]
        public readonly Setting<bool> Enabled = new Setting<bool>(false);
        [Summary("List all enchantments with beneficial status")]
        [Usage("/ub dispeltool all")]
        [Example("/ub dispeltool all", "Lists all enchantments showing beneficial/harmful status")]
        [CommandPattern("dispeltool", @"^ *all *$", true)]
        public void DoListAll(string command, Match args) {
            Logger.WriteToChat("=== All Enchantments ===");

            int total = 0;
            int beneficial = 0;
            int harmful = 0;

            foreach (EnchantmentWrapper enchantment in UB.Core.CharacterFilter.Enchantments) {
                var name = GetEnchantmentName(enchantment);
                total++;

                // Get spell data to check if it's offensive/harmful
                var spell = Lib.Spells.GetSpell(enchantment.SpellId);
                string status = "UNKNOWN";

                if (spell != null) {
                    if (spell.IsOffensive || spell.IsDebuff) {
                        status = "HARMFUL";
                        harmful++;
                    }
                    else {
                        status = "BENEFICIAL";
                        beneficial++;
                    }
                }
                else {
                    // Fallback detection if no spell data
                    if (IsHarmfulDebuff(enchantment)) {
                        status = "HARMFUL";
                        harmful++;
                    }
                    else {
                        status = "BENEFICIAL";
                        beneficial++;
                    }
                }

                // Highlight weakness spells specifically
                if (name.ToLower().Contains("weakness")) {
                    Logger.WriteToChat($">>> {name} (ID: {enchantment.SpellId}) - {status} <<<");
                }
                else {
                    Logger.WriteToChat($"{name} (ID: {enchantment.SpellId}) - {status}");
                }
            }

            Logger.WriteToChat($"Total: {beneficial} beneficial, {harmful} harmful, {total} total");
        }

        [CommandPattern("dispel", @"^ *(?<subcmd>include add|include remove|include list|include clear|help|now|status|toggle|enable|disable)(?: +(?<arg>.+))?$")]
        public void DoDispel(string command, Match args) {
            var subcmd = args.Groups["subcmd"].Value.Trim().ToLower();
            var arg = args.Groups["arg"].Success ? args.Groups["arg"].Value.Trim() : null;

            switch (subcmd) {
                case "include add":
                    if (!IsCompatibleServer()) {
                        WriteToChat("Dispel Tool is only available on InfiniteLeaftide server or when ForceLeaftideFeatures is enabled");
                        return;
                    }
                    if (string.IsNullOrEmpty(arg)) {
                        WriteToChat("Please specify a spell name to include");
                        return;
                    }
                    if (!DispelInclusions.Value.Contains(arg)) {
                        DispelInclusions.Value.Add(arg);
                        WriteToChat($"Added '{arg}' to dispel inclusions (will always be dispelled)");
                    } else {
                        WriteToChat($"'{arg}' is already in inclusions list");
                    }
                    break;
                case "include remove":
                    if (!IsCompatibleServer()) {
                        WriteToChat("Dispel Tool is only available on InfiniteLeaftide server or when ForceLeaftideFeatures is enabled");
                        return;
                    }
                    if (DispelInclusions.Value.Remove(arg)) {
                        WriteToChat($"Removed '{arg}' from dispel inclusions");
                    } else {
                        WriteToChat($"'{arg}' was not found in inclusions list");
                    }
                    break;
                case "include list":
                    if (!IsCompatibleServer()) {
                        WriteToChat("Dispel Tool is only available on InfiniteLeaftide server or when ForceLeaftideFeatures is enabled");
                        return;
                    }
                    WriteToChat("=== Dispel Inclusions (Always Dispel) ===");
                    if (DispelInclusions.Value.Count == 0) {
                        WriteToChat("No inclusions configured");
                    } else {
                        foreach (var inclusion in DispelInclusions.Value) {
                            WriteToChat($"  - {inclusion}");
                        }
                    }
                    break;
                case "include clear":
                    if (!IsCompatibleServer()) {
                        WriteToChat("Dispel Tool is only available on InfiniteLeaftide server or when ForceLeaftideFeatures is enabled");
                        return;
                    }
                    DispelInclusions.Value.Clear();
                    WriteToChat("Cleared all dispel inclusions");
                    break;
                case "help":
                    if (!IsCompatibleServer()) {
                        WriteToChat("Dispel Tool is only available on InfiniteLeaftide server or when ForceLeaftideFeatures is enabled");
                        return;
                    }
                    WriteToChat("=== Dispel Tool Commands ===");
                    WriteToChat("/ub dispel now - Cast dispel immediately");
                    WriteToChat("/ub dispel status - Show current status");
                    WriteToChat("/ub dispel toggle|enable|disable - Control auto-dispel");
                    WriteToChat("");
                    WriteToChat("=== Inclusions (Always Dispel) ===");
                    WriteToChat("/ub dispel include add <spell> - Add to always dispel list");
                    WriteToChat("/ub dispel include remove <spell> - Remove from always dispel list");
                    WriteToChat("/ub dispel include list - Show always dispel list");
                    WriteToChat("/ub dispel include clear - Clear always dispel list");
                    WriteToChat("");
                    WriteToChat("=== Exclusions (Never Dispel) ===");
                    WriteToChat("/ub dispel exclude add <spell> - Add to never dispel list");
                    WriteToChat("/ub dispel exclude remove <spell> - Remove from never dispel list");
                    WriteToChat("/ub dispel exclude list - Show never dispel list");
                    WriteToChat("/ub dispel exclude clear - Clear never dispel list");
                    WriteToChat("");
                    WriteToChat("Note: Inclusions take priority over automatic detection and exclusions");
                    break;
                case "now":
                    AttemptDispel(true);
                    break;
                case "status":
                    ShowStatus();
                    break;
                case "toggle":
                    AutoDispelEnabled.Value = !AutoDispelEnabled.Value;
                    WriteToChat($"Auto-dispel {(AutoDispelEnabled.Value ? "enabled" : "disabled")}");
                    break;
                case "enable":
                    AutoDispelEnabled.Value = true;
                    WriteToChat("Auto-dispel enabled");
                    break;
                case "disable":
                    AutoDispelEnabled.Value = false;
                    WriteToChat("Auto-dispel disabled");
                    break;
                default:
                    WriteToChat("Unknown dispel subcommand. Type '/ub dispel help' for usage.");
                    break;
            }
        }
        #endregion

        #region Settings
        [Summary("Enable automatic dispelling when harmful debuffs are detected")]
        public readonly Setting<bool> AutoDispelEnabled = new Setting<bool>(false);

        [Summary("Cooldown in seconds between dispel attempts")]
        public readonly Setting<int> DispelCooldownSeconds = new Setting<int>(10);

        [Summary("Delay in milliseconds before reacting to debuffs")]
        public readonly Setting<int> ReactionDelayMs = new Setting<int>(500);

        [Summary("Automatically dispel vulnerability debuffs")]
        public readonly Setting<bool> DispelVulnerability = new Setting<bool>(true);

        [Summary("Automatically dispel imperil debuffs")]
        public readonly Setting<bool> DispelImperil = new Setting<bool>(true);

        [Summary("Automatically dispel weakness debuffs")]
        public readonly Setting<bool> DispelWeakness = new Setting<bool>(true);

        [Summary("Automatically dispel slowness debuffs")]
        public readonly Setting<bool> DispelSlowness = new Setting<bool>(true);

        [Summary("Automatically dispel bane debuffs")]
        public readonly Setting<bool> DispelBane = new Setting<bool>(true);

        [Summary("Use intelligent debuff detection based on spell properties (recommended)")]
        public readonly Setting<bool> DispelILSpecific = new Setting<bool>(true);

        [Summary("Use conservative debuff detection (only dispel known harmful spells)")]
        public readonly Setting<bool> ConservativeMode = new Setting<bool>(true);

        [Summary("Enable instant dispel on debuff detection (no delay)")]
        public readonly Setting<bool> InstantDispel = new Setting<bool>(false);

        [Summary("Avoid dispelling while character is in the air")]
        public readonly Setting<bool> AvoidDispelInAir = new Setting<bool>(true);

        [Summary("List of spell names or patterns to never dispel (case-insensitive). Use comma separation for multiple entries.")]
        public readonly CharacterState<ObservableCollection<string>> DispelExclusions = new CharacterState<ObservableCollection<string>>(new ObservableCollection<string>());

        [Summary("List of spell names or patterns to always dispel (case-insensitive). Takes priority over automatic detection and exclusions.")]
        public readonly CharacterState<ObservableCollection<string>> DispelInclusions = new CharacterState<ObservableCollection<string>>(new ObservableCollection<string>());
        #endregion


        public override void Init() {
            if (UB.WorldName != "InfiniteLeaftide" && !UB.Settings.ForceLeaftideFeatures.Value) return;
            base.Init();

            // Check if we're on a compatible server
            if (!IsCompatibleServer()) {
                Logger.WriteToChat("DispelTool: Not available on this server");
                return;
            }

            // Hook up the main enable/disable functionality
            Enabled.Changed += Enabled_Changed;

            // Hook up auto-dispel enable/disable (separate from tool visibility)
            AutoDispelEnabled.Changed += AutoDispelEnabled_Changed;

            // Hook up exclusions change handler
            DispelExclusions.Changed += DispelExclusions_Changed;
            DispelInclusions.Changed += DispelInclusions_Changed;

            try {
                // Initialize UI controls - only if LeaftideView exists
                if (UB.LeaftideView != null && UB.LeaftideView.view != null) {
                    try { UIDispelEnabled = (HudCheckBox)UB.LeaftideView.view["DispelEnabled"]; } catch { UIDispelEnabled = null; }
                    try { UIDispelStatus = (HudStaticText)UB.LeaftideView.view["DispelStatus"]; } catch { UIDispelStatus = null; }
                    try { UIDispelNow = (HudButton)UB.LeaftideView.view["DispelNow"]; } catch { UIDispelNow = null; }
                    try { UIDebuffList = (HudList)UB.LeaftideView.view["DebuffList"]; } catch { UIDebuffList = null; }
                    try { UIDispelCooldown = (HudTextBox)UB.LeaftideView.view["DispelCooldown"]; } catch { UIDispelCooldown = null; }
                    try { UIAutoDispelVuln = (HudCheckBox)UB.LeaftideView.view["AutoDispelVuln"]; } catch { UIAutoDispelVuln = null; }
                    try { UIAutoDispelImperil = (HudCheckBox)UB.LeaftideView.view["AutoDispelImperil"]; } catch { UIAutoDispelImperil = null; }
                    try { UIAutoDispelWeakness = (HudCheckBox)UB.LeaftideView.view["AutoDispelWeakness"]; } catch { UIAutoDispelWeakness = null; }
                    try { UIAutoDispelSlowness = (HudCheckBox)UB.LeaftideView.view["AutoDispelSlowness"]; } catch { UIAutoDispelSlowness = null; }
                    try { UIAutoDispelBane = (HudCheckBox)UB.LeaftideView.view["AutoDispelBane"]; } catch { UIAutoDispelBane = null; }
                } else {
                    WriteToChat("DispelTool: LeaftideView not available - UI controls disabled");
                }

                // Wire up event handlers
                if (UIDispelEnabled != null) {
                    UIDispelEnabled.Change += (s, e) => {
                        AutoDispelEnabled.Value = UIDispelEnabled.Checked;
                        UpdateUI();
                    };
                }

                if (UIDispelNow != null) {
                    UIDispelNow.Hit += (s, e) => AttemptDispel(true);
                }

                if (UIDispelCooldown != null) {
                    UIDispelCooldown.LostFocus += (s, e) => {
                        if (int.TryParse(UIDispelCooldown.Text, out int cooldown)) {
                            DispelCooldownSeconds.Value = Math.Max(5, cooldown);
                        }
                        UpdateUI();
                    };
                }

                // Wire up debuff type checkboxes
                WireDebuffCheckbox(UIAutoDispelVuln, DispelVulnerability);
                WireDebuffCheckbox(UIAutoDispelImperil, DispelImperil);
                WireDebuffCheckbox(UIAutoDispelWeakness, DispelWeakness);
                WireDebuffCheckbox(UIAutoDispelSlowness, DispelSlowness);
                WireDebuffCheckbox(UIAutoDispelBane, DispelBane);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }

            // Set up monitoring timer
            dispelMonitorTimer.Tick += DispelMonitorTimer_Tick;
            dispelMonitorTimer.Interval = 1000; // Check every second

            // Hook into game events
            UB.Core.CharacterFilter.StatusMessage += CharacterFilter_StatusMessage;
            UB.Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;

            // Update UI and visibility based on enabled state
            UpdateToolVisibility();
            UpdateUI();

            // Start timer if tool is already enabled (handles script restart while in-game)
            if (Enabled.Value) {
                dispelMonitorTimer.Start();
                Logger.Debug("Dispel Tool enabled (restored from settings)");
            }
        }

        private void AutoDispelEnabled_Changed(object sender, SettingChangedEventArgs e) {
            // Don't call UpdateToolVisibility() here - only update UI and start/stop monitoring
            UpdateUI();

            if (AutoDispelEnabled.Value && Enabled.Value) {
                WriteToChat("Auto-dispel enabled");
            }
            else if (!AutoDispelEnabled.Value) {
                WriteToChat("Auto-dispel disabled");
            }
        }

        private void Enabled_Changed(object sender, SettingChangedEventArgs e) {
            UpdateToolVisibility();
            if (Enabled.Value) {
                // Start monitoring when enabled
                dispelMonitorTimer.Start();
                Logger.Debug("Dispel Tool enabled");
            }
            else {
                // Stop monitoring when disabled
                dispelMonitorTimer.Stop();
                WriteToChat("Dispel Tool disabled");
            }
        }
        private void DispelExclusions_Changed(object sender, SettingChangedEventArgs e) {
            if (UB.Plugin.Debug) {
                Logger.WriteToChat($"[DEBUG] Dispel exclusions updated: {DispelExclusions.Value.Count} entries");
                foreach (var exclusion in DispelExclusions.Value) {
                    Logger.WriteToChat($"[DEBUG] - Exclusion: {exclusion}");
                }
            }
        }

        private void DispelInclusions_Changed(object sender, SettingChangedEventArgs e) {
            if (UB.Plugin.Debug) {
                Logger.WriteToChat($"[DEBUG] Dispel inclusions updated: {DispelInclusions.Value.Count} entries");
                foreach (var inclusion in DispelInclusions.Value) {
                    Logger.WriteToChat($"[DEBUG] - Inclusion: {inclusion}");
                }
            }
        }

        private void UpdateToolVisibility() {
            try {
                // Update the LeaftideView visibility based on any enabled tools
                //UB.LeaftideView?.UpdateToolVisibility();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private bool IsCompatibleServer() {
            try {
                // Use the exact same server detection as UtilityBelt main class
                return UB.WorldName == "InfiniteLeaftide" || UB.Settings.ForceLeaftideFeatures.Value;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return false;
            }
        }

        private bool CheckForInfiniteLeaftideFeatures() {
            try {
                // This method can be used as a backup if WorldName detection fails
                // Check for IL-specific features like the Rune of Dispel item
                // For now, we'll rely on the WorldName check
                return false;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return false;
            }
        }

        private void WireDebuffCheckbox(HudCheckBox checkbox, Setting<bool> setting) {
            if (checkbox != null && setting != null) {
                checkbox.Change += (s, e) => {
                    setting.Value = checkbox.Checked;
                    UpdateUI();
                };
                setting.Changed += (s, e) => {
                    if (checkbox.Checked != setting.Value) {
                        checkbox.Checked = setting.Value;
                    }
                };
            }
        }

        private void DispelMonitorTimer_Tick(object sender, EventArgs e) {

            if (!AutoDispelEnabled.Value || !Enabled.Value) return;

            try {
                UpdateDebuffsList();

                if (UB.Plugin.Debug) {
                    Logger.WriteToChat($"[DEBUG] After UpdateDebuffsList: {currentDebuffs.Count} debuffs");
                }

                // Only attempt dispel if we actually have harmful debuffs
                if (currentDebuffs.Count > 0) {
                    CheckForAutoDispel();
                }

                // Check for auto-enlightenment
                // Removed auto-enlightenment logic from DispelTool
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CharacterFilter_StatusMessage(object sender, StatusMessageEventArgs e) {
            try {
                // Monitor for debuff-related status messages
                var message = e.Text.ToLower();

                if (message.Contains("vulnerable") || message.Contains("imperil") ||
                    message.Contains("weakness") || message.Contains("slowness") ||
                    message.Contains("bane")) {

                    if (InstantDispel.Value && AutoDispelEnabled.Value && Enabled.Value) {
                        // Check cooldown here too
                        var timeSinceLastDispel = (DateTime.Now - lastDispelTime).TotalSeconds;
                        if (timeSinceLastDispel >= DispelCooldownSeconds.Value) {
                            AttemptDispel(false);
                        }
                        else if (UB.Plugin.Debug) {
                            Logger.WriteToChat($"[DEBUG] StatusMessage dispel blocked by cooldown: {DispelCooldownSeconds.Value - timeSinceLastDispel:F1}s remaining");
                        }
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void EchoFilter_ServerDispatch(object sender, NetworkMessageEventArgs e) {
            try {
                // Monitor network messages for debuff applications
                // This would need to be implemented based on AC protocol knowledge
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateDebuffsList() {
            currentDebuffs.Clear();

            try {
                // Scan for current debuffs on character
                var enchantments = UB.Core.CharacterFilter.Enchantments;

                foreach (var enchantment in enchantments) {
                    var spellName = GetEnchantmentName(enchantment);
                    bool isHarmful = false;

                    // Check inclusions FIRST (takes priority over everything)
                    if (IsIncludedSpell(spellName)) {
                        if (UB.Plugin.Debug) {
                            Logger.WriteToChat($"[DEBUG] Spell included by user setting (FORCE DISPEL): {spellName}");
                        }
                        isHarmful = true;
                    }
                    else {
                        // Use the same logic as DoListAll - check spell database first
                        var spell = Lib.Spells.GetSpell(enchantment.SpellId);
                        if (spell != null) {
                            // First check if it's explicitly beneficial to avoid false positives
                            spellName = GetEnchantmentName(enchantment);
                            if (IsBeneficialSpell(spellName)) {
                                isHarmful = false;
                            }
                            else if (spell.IsOffensive || spell.IsDebuff) {
                                isHarmful = true;
                            }
                        }
                        else {
                            // Only use IsHarmfulDebuff fallback if no spell data exists
                            isHarmful = IsHarmfulDebuff(enchantment);
                        }

                        // Check exclusions AFTER determining if it's harmful (regardless of spell data)
                        if (isHarmful && IsExcludedSpell(spellName)) {
                            if (UB.Plugin.Debug) {
                                Logger.WriteToChat($"[DEBUG] Spell excluded by user setting: {spellName}");
                            }
                            isHarmful = false; // Override to not harmful
                        }
                    }

                    if (isHarmful) {
                        currentDebuffs.Add(new DebuffInfo {
                            Name = spellName,
                            SpellId = enchantment.SpellId,
                            Duration = enchantment.Duration,
                            AppliedTime = DateTime.Now.AddSeconds(-enchantment.Duration)
                        });

                        //Logger.WriteToChat($"[UpdateDebuffsList] *** HARMFUL: {spellName} (ID: {enchantment.SpellId})");
                    }
                    else if (UB.Plugin.Debug) {
                        //Logger.WriteToChat($"[UpdateDebuffsList] Beneficial: {spellName} (ID: {enchantment.SpellId})");
                    }
                }

                // Show final count (always visible for debugging)
                if (UB.Plugin.Debug) {
                    Logger.WriteToChat($"[DEBUG] Found {currentDebuffs.Count} harmful debuffs out of {enchantments.Count} total enchantments");
                }

                UpdateDebuffsUI();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private static readonly HashSet<string> KnownHarmfulSpells = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            // Standard AC debuffs
            "weakness other", "incantation of weakness other",
            "vulnerability other", "incantation of vulnerability other",
            "imperil other", "incantation of imperil other",
            "slowness other", "incantation of slowness other",
            "bane other", "incantation of bane other",
            "exhaustion other", "incantation of exhaustion other",
            "mana burn other", "incantation of mana burn other",
            "fester other", "incantation of fester other",
            
            // InfiniteLeaftide specific
            "belly of lead", "gelidite's gift", "inferno's gift", "senescence",
            "archer's gift", "swordsman's gift",
            
            // Add more as you encounter them
            "leaden feet", "heart of ice", "burning soul", "withering",
        };

        private static readonly HashSet<string> KnownHarmfulPatterns = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "vulnerability", "imperil", "weakness", "slowness", "bane", "exhaustion",
            "mana burn", "fester", "curse of", "blight of", "burden of"
        };

        private bool IsIncludedSpell(string spellName) {
            try {
                var lowerName = spellName.ToLower();

                foreach (var inclusion in DispelInclusions.Value) {
                    var lowerInclusion = inclusion.ToLower().Trim();

                    if (string.IsNullOrEmpty(lowerInclusion)) continue;

                    // Support both exact matches and pattern matching
                    if (lowerName == lowerInclusion || lowerName.Contains(lowerInclusion)) {
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return false;
            }
        }

        private bool IsExcludedSpell(string spellName) {
            try {
                var lowerName = spellName.ToLower();

                foreach (var exclusion in DispelExclusions.Value) {
                    var lowerExclusion = exclusion.ToLower().Trim();

                    if (string.IsNullOrEmpty(lowerExclusion)) continue;

                    // Support both exact matches and pattern matching
                    if (lowerName == lowerExclusion || lowerName.Contains(lowerExclusion)) {
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return false;
            }
        }

        private bool IsHarmfulDebuff(EnchantmentWrapper enchantment) {
            var name = GetEnchantmentName(enchantment);
            var lowerName = name.ToLower();

            if (IsIncludedSpell(name)) {
                if (UB.Plugin.Debug) {
                    Logger.WriteToChat($"[DEBUG] Spell included by user setting (FORCE DISPEL): {name}");
                }
                return true;
            }

            // First, check if it's explicitly a beneficial spell
            if (IsBeneficialSpell(name)) {
                if (UB.Plugin.Debug) {
                    Logger.WriteToChat($"[DEBUG] Identified as beneficial spell: {name}");
                }
                return false;
            }

            // Second, check if it's in the user's exclusion list
            if (IsExcludedSpell(name)) {
                if (UB.Plugin.Debug) {
                    Logger.WriteToChat($"[DEBUG] Spell excluded by user setting: {name}");
                }
                return false;
            }

            // Try using the spell database IsOffensive property first
            try {
                var spell = Lib.Spells.GetSpell(enchantment.SpellId);
                if (spell != null) {
                    // If it's marked as offensive or a debuff, it's harmful
                    if (spell.IsOffensive || spell.IsDebuff) {
                        return true;
                    }

                    // If we have spell data and it's not marked as harmful, trust that
                    return false;
                }
            }
            catch (Exception ex) {
                // Silent error handling - spell data not available
            }

            // Only proceed with fallback detection if no spell data was found
            // Fallback to known harmful spell list for edge cases
            if (KnownHarmfulSpells.Contains(name)) {
                return true;
            }

            // Final fallback to pattern matching - but be more careful about beneficial spells
            foreach (var pattern in KnownHarmfulPatterns) {
                // Use word boundary matching to avoid "vulnerability" matching "invulnerability"
                if (Regex.IsMatch(lowerName, $@"\b{Regex.Escape(pattern.ToLower())}\b")) {
                    return true;
                }
            }

            return false;
        }

        private bool IsHarmfulBySpellProperties(EnchantmentWrapper enchantment) {
            try {
                // Use the UtilityBelt spell library to get spell data
                var spell = Lib.Spells.GetSpell(enchantment.SpellId);

                if (spell == null) {
                    return false;
                }

                // The IsDebuff property should tell us exactly what we need!
                if (spell.IsDebuff) {
                    return true;
                }

                // Additional check: some harmful spells might not be flagged as debuffs
                // but are offensive creature enchantments with duration
                if (spell.IsOffensive && spell.School.Name == "Creature Enchantment" && spell.Duration > 0) {
                    return true;
                }

                return false;
            }
            catch (Exception ex) {
                // Silent error handling
                return false;
            }
        }

        private bool IsSpecificHarmfulDebuff(string name) {
            // Only check IL-specific debuffs if the setting is enabled
            if (!DispelILSpecific.Value) {
                return false;
            }

            // Known harmful debuffs on InfiniteLeaftide (add more as discovered)
            string[] harmfulDebuffs = {
                "belly of lead",        // Stamina debuff
                "gelidite's gift",      // Cold damage vulnerability
                "inferno's gift",       // Fire damage vulnerability  
                "senescence",           // Aging/decay debuff
                "archer's gift",        // Probably bow skill debuff
                "swordsman's gift",     // Probably sword skill debuff
                
                // Add more specific IL debuffs here as you encounter them
                "leaden feet",
                "heart of ice",
                "burning soul",
                "withering",
                "curse of",
                "blight of",
                "burden of",
                "weight of"
            };

            foreach (var debuff in harmfulDebuffs) {
                if (name.Contains(debuff)) {
                    return true;
                }
            }

            return false;
        }

        private bool IsBeneficialSpell(string name) {
            var lowerName = name.ToLower();

            // List of beneficial spell patterns that should never be dispelled
            string[] beneficialPatterns = {
                "invulnerability", "invulnerable", "protection", "ward", "armor", "blessing",
                "strength", "coordination", "endurance", "quickness", "focus", "willpower",
                "regeneration", "mana renewal", "stamina renewal", "health renewal",
                "arcanum", "cantrap", "enhancement", "augmentation",
                "weave of", "shroud of", "mantle of", "cloak of", "veil of",
                "master's blessing", "society", "fellowship", "loyalty", "devotion"
            };

            foreach (var pattern in beneficialPatterns) {
                if (lowerName.Contains(pattern.ToLower())) {
                    return true;
                }
            }

            return false;
        }

        private string GetEnchantmentName(EnchantmentWrapper enchantment) {
            try {
                // Try to get spell name from database
                var spell = UB.PortalDat.SpellTable.Spells.ContainsKey((uint)enchantment.SpellId)
                    ? UB.PortalDat.SpellTable.Spells[(uint)enchantment.SpellId]
                    : null;

                return spell?.Name ?? $"Spell {enchantment.SpellId}";
            }
            catch {
                return $"Spell {enchantment.SpellId}";
            }
        }

        private void CheckForAutoDispel() {
            if (currentDebuffs.Count == 0) {
                return;
            }

            // Check cooldown
            var cooldownRemaining = DispelCooldownSeconds.Value - (DateTime.Now - lastDispelTime).TotalSeconds;
            if (cooldownRemaining > 0) {
                return;
            }

            // Check if we're in the air
            if (AvoidDispelInAir.Value && IsCharacterInAir()) {
                return;
            }

            // Attempt dispel
            AttemptDispel(false);
        }

        private bool IsCharacterInAir() {
            try {
                // Check if character is jumping/falling
                var playerObj = UB.Core.CharacterFilter;
                // This would need proper implementation based on AC character state
                return false; // Placeholder
            }
            catch {
                return false;
            }
        }

        private void AttemptDispel(bool manual) {
            try {
                // Double-check we still have debuffs if this is auto-dispel
                if (!manual && currentDebuffs.Count == 0) {
                    UpdateStatusText("No debuffs to dispel");
                    dispelAttemptCount = 0; // Reset retry counter
                    return;
                }

                if (!manual && (DateTime.Now - lastDispelTime).TotalSeconds < DispelCooldownSeconds.Value) {
                    UpdateStatusText("Dispel on cooldown");
                    return;
                }

                // Find Rune of Dispel in inventory
                var dispelRune = FindDispelRune();
                if (dispelRune == null) {
                    UpdateStatusText("No Rune of Dispel found");
                    Logger.WriteToChat("Dispel failed: No Rune of Dispel found in inventory");
                    dispelAttemptCount = 0; // Reset retry counter
                    return;
                }

                // Track attempt timing
                lastAttemptTime = DateTime.Now;
                dispelAttemptCount++;

                // Use the rune
                UB.Core.Actions.UseItem(dispelRune.Id, 0);
                lastDispelTime = DateTime.Now;

                UpdateStatusText($"Dispel cast! ({currentDebuffs.Count} debuffs) - Attempt {dispelAttemptCount}");
                if (manual) {
                    Logger.WriteToChat($"Manual dispel cast targeting {currentDebuffs.Count} debuff(s) - Attempt {dispelAttemptCount}");
                }
                else {
                    Logger.WriteToChat($"Auto-dispel triggered for {currentDebuffs.Count} debuff(s) - Attempt {dispelAttemptCount}");
                }

                // Schedule a check to see if the dispel worked
                Timer verifyTimer = new Timer();
                verifyTimer.Interval = 2000; // Check after 2 seconds
                verifyTimer.Tick += (s, e) => {
                    verifyTimer.Stop();
                    verifyTimer.Dispose();
                    VerifyDispelSuccess(manual);
                };
                verifyTimer.Start();

            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateStatusText("Dispel failed - error");
                dispelAttemptCount = 0; // Reset on error
            }
        }

        private void VerifyDispelSuccess(bool wasManual) {
            try {
                // Store the debuff count before verification
                int debuffsBeforeCheck = currentDebuffs.Count;

                // Update our debuffs list to see current state
                UpdateDebuffsList();

                // Check if we successfully removed debuffs
                bool dispelWorked = currentDebuffs.Count < debuffsBeforeCheck || currentDebuffs.Count == 0;

                if (dispelWorked) {
                    // Success - reset retry counter
                    dispelAttemptCount = 0;
                    UpdateStatusText($"Dispel successful! ({currentDebuffs.Count} remaining)");
                    if (UB.Plugin.Debug) {
                        WriteToChat($"[DEBUG] Dispel verified successful. {debuffsBeforeCheck} -> {currentDebuffs.Count} debuffs");
                    }
                }
                else {
                    // Dispel didn't work - consider retry
                    if (dispelAttemptCount < MAX_DISPEL_RETRIES && AutoDispelEnabled.Value && !wasManual) {
                        if (UB.Plugin.Debug) {
                            WriteToChat($"[DEBUG] Dispel failed to remove debuffs, retrying... ({dispelAttemptCount}/{MAX_DISPEL_RETRIES})");
                        }

                        // Wait a bit before retry to avoid spam
                        Timer retryTimer = new Timer();
                        retryTimer.Interval = 1500; // 1.5 second delay
                        retryTimer.Tick += (s, e) => {
                            retryTimer.Stop();
                            retryTimer.Dispose();

                            // Reset the cooldown for retry
                            lastDispelTime = DateTime.MinValue;
                            AttemptDispel(false);
                        };
                        retryTimer.Start();
                    }
                    else {
                        // Max retries reached or manual cast
                        dispelAttemptCount = 0;
                        UpdateStatusText($"Dispel failed ({currentDebuffs.Count} debuffs remain)");
                        if (dispelAttemptCount >= MAX_DISPEL_RETRIES) {
                            WriteToChat($"Dispel failed after {MAX_DISPEL_RETRIES} attempts. Check your Rune of Dispel.");
                        }
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                dispelAttemptCount = 0;
            }
        }

        private WorldObject FindDispelRune() {
            try {
                foreach (var item in UB.Core.WorldFilter.GetInventory()) {
                    var itemName = item.Name.ToLower();

                    // More specific matching to avoid false positives
                    if (itemName.Contains("rune of dispel") ||
                        (itemName.Contains("dispel") && itemName.Contains("rune"))) {

                        if (UB.Plugin.Debug) {
                            Logger.WriteToChat($"[DEBUG] Found dispel rune: {item.Name} (ID: {item.Id})");
                        }
                        return item;
                    }
                }

                if (UB.Plugin.Debug) {
                    Logger.WriteToChat("[DEBUG] No dispel rune found in inventory");
                }
                return null;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return null;
            }
        }

        private void UpdateUI() {
            try {
                if (UIDispelEnabled != null) {
                    UIDispelEnabled.Checked = AutoDispelEnabled.Value;
                }

                if (UIDispelCooldown != null) {
                    UIDispelCooldown.Text = DispelCooldownSeconds.Value.ToString();
                }

                // Update debuff type checkboxes
                if (UIAutoDispelVuln != null) UIAutoDispelVuln.Checked = DispelVulnerability.Value;
                if (UIAutoDispelImperil != null) UIAutoDispelImperil.Checked = DispelImperil.Value;
                if (UIAutoDispelWeakness != null) UIAutoDispelWeakness.Checked = DispelWeakness.Value;
                if (UIAutoDispelSlowness != null) UIAutoDispelSlowness.Checked = DispelSlowness.Value;
                if (UIAutoDispelBane != null) UIAutoDispelBane.Checked = DispelBane.Value;

                UpdateStatusText();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateStatusText(string customText = null) {
            try {
                if (UIDispelStatus != null) {
                    if (!string.IsNullOrEmpty(customText)) {
                        UIDispelStatus.Text = customText;
                    }
                    else if (AutoDispelEnabled.Value) {
                        var cooldownRemaining = Math.Max(0, DispelCooldownSeconds.Value - (DateTime.Now - lastDispelTime).TotalSeconds);
                        if (cooldownRemaining > 0) {
                            UIDispelStatus.Text = $"Ready in {cooldownRemaining:F0}s";
                        }
                        else {
                            UIDispelStatus.Text = $"Monitoring ({currentDebuffs.Count} debuffs)";
                        }
                    }
                    else {
                        UIDispelStatus.Text = "Disabled";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateDebuffsUI() {
            try {
                if (UIDebuffList != null) {
                    UIDebuffList.ClearRows();

                    foreach (var debuff in currentDebuffs) {
                        var row = UIDebuffList.AddRow();
                        ((HudStaticText)row[0]).Text = debuff.Name;
                        ((HudStaticText)row[1]).Text = $"{(DateTime.Now - debuff.AppliedTime).TotalSeconds:F0}s";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        #region Commands
        private void ShowStatus() {
            WriteToChat($"=== Dispel Tool Status ===");
            WriteToChat($"Tool Enabled: {Enabled.Value}");
            WriteToChat($"Auto-Dispel: {AutoDispelEnabled.Value}");
            WriteToChat($"Current Debuffs: {currentDebuffs.Count}");
            WriteToChat($"Dispel Cooldown: {DispelCooldownSeconds.Value}s");
            WriteToChat($"Last Dispel: {(lastDispelTime == DateTime.MinValue ? "Never" : $"{(DateTime.Now - lastDispelTime).TotalSeconds:F0}s ago")}");

            if (currentDebuffs.Count > 0) {
                WriteToChat("Active Debuffs:");
                foreach (var debuff in currentDebuffs) {
                    WriteToChat($"  - {debuff.Name} ({(DateTime.Now - debuff.AppliedTime).TotalSeconds:F0}s old)");
                }
            }

            WriteToChat($"Exclusions: {DispelExclusions.Value.Count}");
            if (DispelExclusions.Value.Count > 0) {
                WriteToChat("Excluded Spells:");
                foreach (var exclusion in DispelExclusions.Value) {
                    WriteToChat($"  - {exclusion}");
                }
            }
        }

        // Removed CheckForAutoEnlighten and CanEnlighten methods
        // Removed AttemptEnlighten and FindEnlightenmentToken/Medallion methods
        // Removed FindVoDTrophy and FindYellowPowder methods
        #endregion

        protected override void Dispose(bool disposing) {
            try {
                if (disposing) {
                    dispelMonitorTimer?.Stop();
                    dispelMonitorTimer?.Dispose();

                    if (UB?.Core?.CharacterFilter != null) {
                        UB.Core.CharacterFilter.StatusMessage -= CharacterFilter_StatusMessage;
                    }
                    if (UB?.Core?.EchoFilter != null) {
                        UB.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
                    }
                }

                base.Dispose(disposing);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
    }

    public class DebuffInfo {
        public string Name { get; set; }
        public int SpellId { get; set; }
        public double Duration { get; set; }
        public DateTime AppliedTime { get; set; }
    }
}