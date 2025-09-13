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
    [Name("SurgingStrength")]
    [Summary("Automatically uses Empowered Volcanic Ember to keep Surging Strength spell active.")]
    [FullDescription(@"
    Monitors character for Surging Strength spell and automatically uses Empowered Volcanic Ember 
    to maintain the spell when it expires. Provides configurable settings for timing controls.
    ")]
    public class SurgingStrength : ToolBase {
        private Timer spellMonitorTimer = new Timer();
        private DateTime lastUseTime = DateTime.MinValue;
        private bool spellInProgress = false;
        private int useAttemptCount = 0;
        private const int MAX_USE_RETRIES = 3;
        
        // Better spell tracking
        private DateTime lastSpellActionTime = DateTime.MinValue;
        private bool waitingForSpellResponse = false;
        private Timer spellStateCheckTimer = new Timer();

        // UI Controls
        private HudCheckBox UISurgingStrengthEnabled;
        private HudButton UISurgingStrengthNow;
        private HudStaticText UISurgingStrengthStatus;
        private HudTextBox UISurgingStrengthCooldown;
        private HudCheckBox UISurgingStrengthStayActive;

        public SurgingStrength(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        #region Tool Integration
        [Summary("Enable the Surging Strength Tool and show in toolbar")]
        public readonly Setting<bool> Enabled = new Setting<bool>(false);

        [Summary("Surging Strength commands")]
        [Usage("/ub surgingstrength [now|status|help|reset|stayactive]")]
        [Example("/ub surgingstrength now", "Uses Empowered Volcanic Ember immediately")]
        [Example("/ub surgingstrength status", "Shows current status")]
        [Example("/ub surgingstrength reset", "Resets stuck state")]
        [Example("/ub surgingstrength stayactive", "Toggles Stay Active mode")]
        [CommandPattern("surgingstrength", @"^ *(?<subcmd>now|status|help|reset|stayactive)(?: +(?<arg>.+))?$")]
        public void DoSurgingStrength(string command, Match args) {
            var subcmd = args.Groups["subcmd"].Value.Trim().ToLower();
            var arg = args.Groups["arg"].Success ? args.Groups["arg"].Value.Trim() : null;

            Logger.Debug($"SurgingStrength command: '{subcmd}' with arg: '{arg}'");

            switch (subcmd) {
                case "help":
                    WriteToChat("=== Surging Strength Commands ===");
                    WriteToChat("/ub surgingstrength now - Use Empowered Volcanic Ember immediately");
                    WriteToChat("/ub surgingstrength status - Show current status");
                    WriteToChat("/ub surgingstrength reset - Reset stuck state");
                    WriteToChat("/ub surgingstrength stayactive - Toggle Stay Active mode");
                    WriteToChat("");
                    WriteToChat("Stay Active Mode:");
                    WriteToChat("  ENABLED: Casts immediately when spell expires (5s minimum)");
                    WriteToChat("  DISABLED: Waits for full cooldown between casts");
                    break;
                case "now":
                    Logger.Debug("Executing manual spell use...");
                    AttemptUseSpell(true);
                    break;
                case "status":
                    Logger.Debug("Showing status...");
                    ShowStatus();
                    break;
                case "reset":
                    Logger.Debug("Resetting stuck state...");
                    spellInProgress = false;
                    useAttemptCount = 0;
                    lastUseTime = DateTime.MinValue;
                    lastSpellActionTime = DateTime.MinValue;
                    Logger.Debug("State reset complete");
                    break;
                case "stayactive":
                    StayActive.Value = !StayActive.Value;
                    Logger.Debug($"Stay Active toggled to: {StayActive.Value}");
                    WriteToChat($"Stay Active mode: {(StayActive.Value ? "ENABLED" : "DISABLED")}");
                    if (StayActive.Value) {
                        WriteToChat("Tool will now cast immediately when spell expires (5s minimum spam prevention)");
                    } else {
                        WriteToChat($"Tool will now wait for full {UseCooldownSeconds.Value}s cooldown between casts");
                    }
                    break;
                default:
                    WriteToChat($"Unknown surgingstrength subcommand: '{subcmd}'. Type '/ub surgingstrength help' for usage.");
                    break;
            }
        }
        #endregion

        #region Settings
        [Summary("Cooldown in seconds between spell use attempts")]
        public readonly Setting<int> UseCooldownSeconds = new Setting<int>(15);

        [Summary("Minimum time in seconds to allow spell use (prevents spam)")]
        public readonly Setting<int> MinUseTimeSeconds = new Setting<int>(5);

        [Summary("Stay Active - Cast immediately when spell expires instead of waiting for cooldown")]
        public readonly Setting<bool> StayActive = new Setting<bool>(true);
        #endregion

        public override void Init() {
            if (UB.WorldName != "InfiniteLeaftide" && !UB.Settings.ForceLeaftideFeatures.Value) return;
            base.Init();

            Logger.Debug("SurgingStrength: Initializing...");

            // Check if we're on a compatible server
            if (!IsCompatibleServer()) {
                Logger.WriteToChat("SurgingStrength: Not available on this server");
                return;
            }

            // Hook up the main enable/disable functionality
            Enabled.Changed += Enabled_Changed;

            try {
                // Initialize UI controls - only if LeaftideView exists
                if (UB.LeaftideView != null && UB.LeaftideView.view != null) {
                    try { UISurgingStrengthEnabled = (HudCheckBox)UB.LeaftideView.view["SurgingStrengthEnabled"]; } catch { UISurgingStrengthEnabled = null; }
                    try { UISurgingStrengthStatus = (HudStaticText)UB.LeaftideView.view["SurgingStrengthStatus"]; } catch { UISurgingStrengthStatus = null; }
                    try { UISurgingStrengthNow = (HudButton)UB.LeaftideView.view["SurgingStrengthNow"]; } catch { UISurgingStrengthNow = null; }
                    try { UISurgingStrengthCooldown = (HudTextBox)UB.LeaftideView.view["SurgingStrengthCooldown"]; } catch { UISurgingStrengthCooldown = null; }
                    try { UISurgingStrengthStayActive = (HudCheckBox)UB.LeaftideView.view["SurgingStrengthStayActive"]; } catch { UISurgingStrengthStayActive = null; }
                    
                    // Debug logging for UI controls
                    Logger.Debug($"SurgingStrength: UI Controls - Enabled: {UISurgingStrengthEnabled != null}, Status: {UISurgingStrengthStatus != null}, Now: {UISurgingStrengthNow != null}, Cooldown: {UISurgingStrengthCooldown != null}, StayActive: {UISurgingStrengthStayActive != null}");
                } else {
                    Logger.Debug("SurgingStrength: LeaftideView not available - UI controls disabled");
                }

                // Wire up event handlers
                if (UISurgingStrengthEnabled != null) {
                    UISurgingStrengthEnabled.Change += (s, e) => {
                        Enabled.Value = UISurgingStrengthEnabled.Checked;
                        UpdateUI();
                    };
                }

                if (UISurgingStrengthNow != null) {
                    UISurgingStrengthNow.Hit += (s, e) => AttemptUseSpell(true);
                }

                if (UISurgingStrengthCooldown != null) {
                    UISurgingStrengthCooldown.LostFocus += (s, e) => {
                        if (int.TryParse(UISurgingStrengthCooldown.Text, out int cooldown)) {
                            UseCooldownSeconds.Value = Math.Max(5, cooldown);
                        }
                        UpdateUI();
                    };
                }

                if (UISurgingStrengthStayActive != null) {
                    UISurgingStrengthStayActive.Change += (s, e) => {
                        StayActive.Value = UISurgingStrengthStayActive.Checked;
                        UpdateUI();
                    };
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }

            // Set up monitoring timer
            spellMonitorTimer.Tick += SpellMonitorTimer_Tick;
            spellMonitorTimer.Interval = 1000; // Check every second

            // Set up spell state monitoring
            StartSpellStateCheck();

            // Hook into game events
            UB.Core.CharacterFilter.StatusMessage += CharacterFilter_StatusMessage;
            UB.Core.ChatBoxMessage += ChatBoxMessage_Handler;

            // Test event registration
            Logger.Debug("SurgingStrength: Chat event handlers registered");

            // Update UI and visibility based on enabled state
            UpdateToolVisibility();
            UpdateUI();

            // Start timer if tool is already enabled (handles script restart while in-game)
            if (Enabled.Value) {
                spellMonitorTimer.Start();
                Logger.Debug("SurgingStrength: Timer started");
            }

            // Reset state on startup
            CheckSpellStatusOnStart();

            Logger.Debug("SurgingStrength: Initialization complete");
        }

        private void Enabled_Changed(object sender, SettingChangedEventArgs e) {
            Logger.Debug($"SurgingStrength: Enabled changed to {Enabled.Value}");
            UpdateToolVisibility();
            if (Enabled.Value) {
                // Start monitoring when enabled
                spellMonitorTimer.Start();
                Logger.Debug("Surging Strength enabled");
            }
            else {
                // Stop monitoring when disabled
                spellMonitorTimer.Stop();
                Logger.Debug("Surging Strength disabled");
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

        private void CheckSpellStatusOnStart() {
            try {
                // When the tool starts, we need to determine if the spell is actually active
                // We can't directly check if the spell exists, so we'll assume it's not active
                // and let the first use attempt determine the actual state
                spellInProgress = false;
                useAttemptCount = 0;
                
                if (UB.Plugin.Debug) {
                    Logger.Debug("Tool started - assuming spell is not active, will check on first use attempt");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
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

        private void SpellMonitorTimer_Tick(object sender, EventArgs e) {
            if (!Enabled.Value) {
                return;
            }

            try {
                // Check if we need to use the spell
                CheckForAutoUse();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CheckForAutoUse() {
            try {
                if (!Enabled.Value) return;

                // If StayActive is enabled, we only check the minimum time to prevent spam
                // If StayActive is disabled, we check the full cooldown
                var timeSinceLastUse = (DateTime.Now - lastUseTime).TotalSeconds;
                var requiredWaitTime = StayActive.Value ? MinUseTimeSeconds.Value : UseCooldownSeconds.Value;
                
                if (timeSinceLastUse >= requiredWaitTime) {
                    // Check if character is not busy and spell is not in progress
                    if (!IsCharacterBusy() && !spellInProgress) {
                        Logger.Debug($"Auto-use triggered - {timeSinceLastUse:F1}s since last use, required wait: {requiredWaitTime}s (StayActive: {StayActive.Value})");
                        AttemptUseSpell(false);
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CharacterFilter_StatusMessage(object sender, StatusMessageEventArgs e) {
            try {
                // Test: Log any message containing "surging" to verify handler is working
                if (e.Text.ToLower().Contains("surging")) {
                    Logger.Debug($"[DEBUG] StatusMessage handler working - found 'surging' in: {e.Text}");
                }

                // Monitor for spell use messages
                var message = e.Text.ToLower();

                // Look for the specific Surging Strength spell message pattern
                // Format: "You cast Surging Strength on yourself."
                if (message.Contains("you cast") && 
                    message.Contains("surging strength") && 
                    message.Contains("on yourself")) {
                    
                    if (UB.Plugin.Debug) {
                        Logger.Debug($"[DEBUG] Surging Strength spell message detected in StatusMessage: {e.Text}");
                    }

                    // Mark that spell use is completed
                    spellInProgress = false;
                    lastUseTime = DateTime.Now;

                    UpdateStatusText("Spell cast successfully!");
                }
                
                // Look for spell expiration message
                // Format: "Surging Strength has expired."
                if (message.Contains("surging strength") && 
                    message.Contains("has expired")) {
                    
                    if (UB.Plugin.Debug) {
                        Logger.Debug($"[DEBUG] Surging Strength expiration detected in StatusMessage: {e.Text}");
                    }

                    // Reset cooldown when spell expires so we can cast again immediately
                    lastUseTime = DateTime.MinValue;
                    UpdateStatusText("Spell expired - ready to recast");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ChatBoxMessage_Handler(object sender, ChatTextInterceptEventArgs e) {
            try {
                // Test: Log any message containing "surging" to verify handler is working
                if (e.Text.ToLower().Contains("surging")) {
                    Logger.Debug($"[DEBUG] ChatBoxMessage handler working - found 'surging' in: {e.Text}");
                }

                // Monitor for spell use messages
                var message = e.Text.ToLower();

                // Look for the specific Surging Strength spell message pattern
                // Format: "You cast Surging Strength on yourself."
                if (message.Contains("you cast") && 
                    message.Contains("surging strength") && 
                    message.Contains("on yourself")) {
                    
                    if (UB.Plugin.Debug) {
                        Logger.Debug($"[DEBUG] Surging Strength spell message detected in ChatBoxMessage: {e.Text}");
                    }

                    // Mark that spell use is completed
                    spellInProgress = false;
                    lastUseTime = DateTime.Now;

                    UpdateStatusText("Spell cast successfully!");
                }
                
                // Look for spell expiration message
                // Format: "Surging Strength has expired."
                if (message.Contains("surging strength") && 
                    message.Contains("has expired")) {
                    
                    if (UB.Plugin.Debug) {
                        Logger.Debug($"[DEBUG] Surging Strength expiration detected in ChatBoxMessage: {e.Text}");
                    }

                    // Reset cooldown when spell expires so we can cast again immediately
                    lastUseTime = DateTime.MinValue;
                    UpdateStatusText("Spell expired - ready to recast");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private bool IsCharacterBusy() {
            try {
                // Check if character is performing actions (but allow in combat)
                
                // Check if we're casting a spell or moving
                var busyState = UB.Core.Actions.BusyState;
                var isBusy = busyState != 0;
                
                if (UB.Plugin.Debug) {
                    Logger.Debug($"IsCharacterBusy check - BusyState: {busyState}, IsBusy: {isBusy}");
                }
                
                if (isBusy) {
                    return true;
                }

                return false;
            }
            catch (Exception ex) {
                Logger.Debug($"Exception in IsCharacterBusy: {ex.Message}");
                return false;
            }
        }

        private bool IsSurgingStrengthActive() {
            try {
                // Check if Surging Strength spell is active on the character
                // This would require checking the character's spell effects
                // For now, we'll assume it's not active and let the use attempt determine
                return false;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return false;
            }
        }

        private void AttemptUseSpell(bool manual) {
            try {
                Logger.Debug($"AttemptUseSpell called - Manual: {manual}, SpellInProgress: {spellInProgress}");
                
                // Log busy state and combat state for debugging
                var busyState = UB.Core.Actions.BusyState;
                var combatMode = UB.Core.Actions.CombatMode;
                Logger.Debug($"Character state - BusyState: {busyState}, CombatMode: {combatMode}");
                
                if (!manual && (DateTime.Now - lastUseTime).TotalSeconds < UseCooldownSeconds.Value) {
                    var cooldownRemaining = UseCooldownSeconds.Value - (DateTime.Now - lastUseTime).TotalSeconds;
                    Logger.Debug($"Spell use on cooldown - {cooldownRemaining:F1}s remaining");
                    UpdateStatusText("Spell use on cooldown");
                    return;
                }

                // Find Empowered Volcanic Ember in inventory
                Logger.Debug("Searching for Empowered Volcanic Ember...");
                var ember = FindEmpoweredVolcanicEmber();
                if (ember == null) {
                    Logger.Debug("No Empowered Volcanic Ember found in inventory");
                    UpdateStatusText("No Empowered Volcanic Ember found");
                    Logger.WriteToChat("Spell use failed: No Empowered Volcanic Ember found in inventory");
                    useAttemptCount = 0;
                    return;
                }

                Logger.Debug($"Found Empowered Volcanic Ember: {ember.Name} (ID: {ember.Id})");

                // Track attempt timing
                lastSpellActionTime = DateTime.Now;
                useAttemptCount++;

                // Log before using the item
                Logger.Debug($"About to use Empowered Volcanic Ember (ID: {ember.Id}) - Attempt {useAttemptCount}");
                Logger.Debug($"Current busy state before use: {UB.Core.Actions.BusyState}");
                
                // Use the Empowered Volcanic Ember
                Logger.Debug($"Calling UB.Core.Actions.UseItem({ember.Id}, 0)");
                UB.Core.Actions.UseItem(ember.Id, 0);
                
                // Log after using the item
                Logger.Debug("UseItem call completed");
                Logger.Debug($"Busy state after use: {UB.Core.Actions.BusyState}");
                
                lastSpellActionTime = DateTime.Now;
                waitingForSpellResponse = true;
                
                // Set spell as in progress and start monitoring for response
                spellInProgress = true;
                
                if (UB.Plugin.Debug) {
                    Logger.Debug("Spell action initiated - monitoring for response");
                    Logger.Debug($"State updated - SpellInProgress: {spellInProgress}");
                }

                UpdateStatusText($"Spell cast! (Attempt {useAttemptCount})");
                if (manual) {
                    Logger.WriteToChat($"Manual Surging Strength cast - Attempt {useAttemptCount}");
                }
                else {
                    Logger.Debug($"Auto-cast triggered - Attempt {useAttemptCount}");
                }

                // Schedule a check to see if the spell use worked
                Timer verifyTimer = new Timer();
                verifyTimer.Interval = 5000; // Check after 5 seconds
                verifyTimer.Tick += (s, e) => {
                    verifyTimer.Stop();
                    verifyTimer.Dispose();
                    Logger.Debug("Verify timer triggered");
                    Logger.Debug($"Verify timer - SpellInProgress: {spellInProgress}");
                    VerifySpellUseSuccess(manual);
                };
                verifyTimer.Start();
                Logger.Debug("Verify timer started (5 seconds)");

            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Exception in AttemptUseSpell: {ex.Message}");
                Logger.Debug($"Exception stack trace: {ex.StackTrace}");
                UpdateStatusText("Spell use failed - error");
                useAttemptCount = 0;
            }
        }

        private void VerifySpellUseSuccess(bool wasManual) {
            try {
                Logger.Debug($"VerifySpellUseSuccess called - wasManual: {wasManual}, spellInProgress: {spellInProgress}");
                Logger.Debug($"Current state - UseAttemptCount: {useAttemptCount}, Enabled: {Enabled.Value}");
                
                // Check if we received a spell message
                if (!spellInProgress) {
                    Logger.Debug("Spell use appears to have succeeded (spellInProgress = false)");
                    // Spell use was successful
                    useAttemptCount = 0;
                }
                else {
                    // No spell message received, consider it a failure
                    if (useAttemptCount < MAX_USE_RETRIES && Enabled.Value && !wasManual) {
                        if (UB.Plugin.Debug) {
                            Logger.Debug($"Spell use failed, retrying... ({useAttemptCount}/{MAX_USE_RETRIES})");
                        }

                        // Wait a bit before retry
                        Timer retryTimer = new Timer();
                        retryTimer.Interval = 2000; // 2 second delay
                        retryTimer.Tick += (s, e) => {
                            retryTimer.Stop();
                            retryTimer.Dispose();
                            Logger.Debug("Retry timer triggered - attempting spell use again");

                            // Reset the cooldown for retry
                            lastUseTime = DateTime.MinValue;
                            spellInProgress = false;
                            AttemptUseSpell(false);
                        };
                        retryTimer.Start();
                        Logger.Debug("Retry timer started (2 second delay)");
                    }
                    else {
                        // Max retries reached or manual cast
                        Logger.Debug("Max retries reached or manual cast - stopping retries");
                        useAttemptCount = 0;
                        spellInProgress = false;
                        UpdateStatusText("Spell use failed");
                        if (useAttemptCount >= MAX_USE_RETRIES) {
                            Logger.Debug($"Spell use failed after {MAX_USE_RETRIES} attempts. Check your Empowered Volcanic Ember.");
                        }
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Exception in VerifySpellUseSuccess: {ex.Message}");
                Logger.Debug($"Exception stack trace: {ex.StackTrace}");
                useAttemptCount = 0;
                spellInProgress = false;
            }
        }

        private WorldObject FindEmpoweredVolcanicEmber() {
            try {
                Logger.Debug("Searching inventory for Empowered Volcanic Ember...");
                var inventory = UB.Core.WorldFilter.GetInventory();
                Logger.Debug($"Inventory count: {inventory.Count}");
                
                foreach (var item in inventory) {
                    var itemName = item.Name?.ToLower() ?? "";

                    // Look for Empowered Volcanic Ember
                    if (itemName.Contains("empowered") && itemName.Contains("volcanic") && itemName.Contains("ember")) {
                        if (UB.Plugin.Debug) {
                            Logger.Debug($"[DEBUG] Found Empowered Volcanic Ember: {item.Name} (ID: {item.Id})");
                        }
                        return item;
                    }
                }

                if (UB.Plugin.Debug) {
                    Logger.Debug("[DEBUG] No Empowered Volcanic Ember found in inventory");
                }
                return null;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Exception in FindEmpoweredVolcanicEmber: {ex.Message}");
                return null;
            }
        }

        private void StartSpellStateCheck() {
            try {
                // Set up a timer to periodically check if our spell state is correct
                // Check every 500ms for immediate responsiveness to spell state changes
                spellStateCheckTimer.Interval = 500; // Check every 0.5 seconds
                spellStateCheckTimer.Tick += SpellStateCheckTimer_Tick;
                spellStateCheckTimer.Start();
                
                if (UB.Plugin.Debug) {
                    Logger.Debug("Started spell state check timer (500ms intervals)");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void SpellStateCheckTimer_Tick(object sender, EventArgs e) {
            try {
                if (!Enabled.Value) return;

                // Additional debugging: if spell use is stuck in progress, force reset after a timeout
                if (spellInProgress) {
                    var timeSinceLastSpellAction = (DateTime.Now - lastSpellActionTime).TotalSeconds;
                    if (timeSinceLastSpellAction > 10) { // 10 second timeout
                        if (UB.Plugin.Debug) {
                            Logger.Debug($"Spell use stuck in progress for {timeSinceLastSpellAction:F1}s - forcing reset");
                        }
                        spellInProgress = false;
                        useAttemptCount = 0;
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateUI() {
            try {
                if (UB.Plugin.Debug) {
                    Logger.Debug($"UpdateUI called - Enabled: {Enabled.Value}, Cooldown: {UseCooldownSeconds.Value}");
                }

                if (UISurgingStrengthEnabled != null) {
                    UISurgingStrengthEnabled.Checked = Enabled.Value;
                    if (UB.Plugin.Debug) Logger.Debug("Updated UISurgingStrengthEnabled");
                }

                if (UISurgingStrengthCooldown != null) {
                    UISurgingStrengthCooldown.Text = UseCooldownSeconds.Value.ToString();
                    if (UB.Plugin.Debug) Logger.Debug("Updated UISurgingStrengthCooldown");
                }

                if (UISurgingStrengthStayActive != null) {
                    UISurgingStrengthStayActive.Checked = StayActive.Value;
                    if (UB.Plugin.Debug) Logger.Debug("Updated UISurgingStrengthStayActive");
                }

                UpdateStatusText();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateStatusText(string customText = null) {
            try {
                if (UISurgingStrengthStatus != null) {
                    if (!string.IsNullOrEmpty(customText)) {
                        UISurgingStrengthStatus.Text = customText;
                        if (UB.Plugin.Debug) Logger.Debug($"Updated status with custom text: {customText}");
                    }
                    else if (Enabled.Value) {
                        var cooldownRemaining = Math.Max(0, UseCooldownSeconds.Value - (DateTime.Now - lastUseTime).TotalSeconds);
                        
                        if (cooldownRemaining > 0) {
                            var modeText = StayActive.Value ? " (Stay Active)" : " (Cooldown)";
                            UISurgingStrengthStatus.Text = $"Ready in {cooldownRemaining:F0}s{modeText}";
                            if (UB.Plugin.Debug) Logger.Debug($"Updated status: Ready in {cooldownRemaining:F0}s{modeText}");
                        }
                        else {
                            var modeText = StayActive.Value ? " (Stay Active)" : " (Cooldown)";
                            UISurgingStrengthStatus.Text = $"Monitoring{modeText}";
                            if (UB.Plugin.Debug) Logger.Debug($"Updated status: Monitoring{modeText}");
                        }
                    }
                    else {
                        UISurgingStrengthStatus.Text = "Disabled";
                        if (UB.Plugin.Debug) Logger.Debug("Updated status: Disabled");
                    }
                }
                else if (UB.Plugin.Debug) {
                    Logger.Debug("UISurgingStrengthStatus is null - cannot update status");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        #region Commands
        private void ShowStatus() {
            WriteToChat($"=== Surging Strength Status ===");
            WriteToChat($"Tool Enabled: {Enabled.Value}");
            WriteToChat($"Stay Active: {StayActive.Value}");
            
            if (StayActive.Value) {
                WriteToChat($"Use Cooldown: {MinUseTimeSeconds.Value}s (minimum spam prevention)");
                WriteToChat($"Note: Will cast immediately when spell expires");
            } else {
                WriteToChat($"Use Cooldown: {UseCooldownSeconds.Value}s (full cooldown)");
                WriteToChat($"Note: Will wait for full cooldown between casts");
            }
            
            WriteToChat($"Last Use: {(lastUseTime == DateTime.MinValue ? "Never" : $"{(DateTime.Now - lastUseTime).TotalSeconds:F0}s ago")}");
            WriteToChat($"Spell In Progress: {spellInProgress}");
            WriteToChat($"Use Attempt Count: {useAttemptCount}");
            
            // Check if character is busy
            var isBusy = IsCharacterBusy();
            WriteToChat($"Character Busy: {isBusy}");
            Logger.Debug($"Combat Mode: {UB.Core.Actions.CombatMode}, Busy State: {UB.Core.Actions.BusyState}");
            
            // Check for Empowered Volcanic Ember
            var ember = FindEmpoweredVolcanicEmber();
            WriteToChat($"Empowered Volcanic Ember Found: {(ember != null ? $"Yes (ID: {ember.Id})" : "No")}");
        }
        #endregion

        protected override void Dispose(bool disposing) {
            try {
                if (disposing) {
                    spellMonitorTimer?.Stop();
                    spellMonitorTimer?.Dispose();
                    spellStateCheckTimer?.Stop();
                    spellStateCheckTimer?.Dispose();

                    if (UB?.Core?.CharacterFilter != null) {
                        UB.Core.CharacterFilter.StatusMessage -= CharacterFilter_StatusMessage;
                    }
                    if (UB?.Core != null) {
                        UB.Core.ChatBoxMessage -= ChatBoxMessage_Handler;
                    }
                }

                base.Dispose(disposing);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
    }
} 