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
    [Name("DuleHealer")]
    [Summary("Automatically uses Dule in a Box pet for healing when health is low.")]
    [FullDescription(@"
    Monitors character health and automatically uses Dule in a Box pet for healing.
    The pet will heal the character and then be despawned and respawned for the next use.
    Provides configurable settings for health thresholds and timing controls.
    ")]
    public class DuleHealer : ToolBase {
        private Timer healMonitorTimer = new Timer();
        private DateTime lastHealTime = DateTime.MinValue;
        private DateTime lastPetUseTime = DateTime.MinValue;
        private bool petIsOut = false;
        private bool healInProgress = false;
        private int healAttemptCount = 0;
        private const int MAX_HEAL_RETRIES = 3;
        
        // Better pet tracking
        private DateTime lastPetActionTime = DateTime.MinValue;
        private DateTime petSpawnTime = DateTime.MinValue;
        private bool waitingForPetResponse = false;
        private Timer petStateCheckTimer = new Timer();
        private Timer petTimeoutTimer = new Timer();

        // UI Controls
        private HudCheckBox UIDuleHealerEnabled;
        private HudButton UIDuleHealerNow;
        private HudStaticText UIDuleHealerStatus;
        private HudTextBox UIDuleHealerCooldown;
        private HudTextBox UIDuleHealerHealthThreshold;
        private HudTextBox UIDuleHealerPetTimeout;
        private HudTextBox UIDuleHealerPetRange;
        private HudCheckBox UIDuleHealerAutoDespawn;

        public DuleHealer(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        #region Tool Integration
        [Summary("Enable the Dule Healer Tool and show in toolbar")]
        public readonly Setting<bool> Enabled = new Setting<bool>(false);

        [Summary("Dule Healer commands")]
        [Usage("/ub dulehealer [now|status|help|reset]")]
        [Example("/ub dulehealer now", "Uses Dule in a Box immediately")]
        [Example("/ub dulehealer status", "Shows current status and health")]
        [Example("/ub dulehealer reset", "Resets stuck state")]
        [CommandPattern("dulehealer", @"^ *(?<subcmd>now|status|help|reset)(?: +(?<arg>.+))?$")]
        public void DoDuleHealer(string command, Match args) {
            var subcmd = args.Groups["subcmd"].Value.Trim().ToLower();
            var arg = args.Groups["arg"].Success ? args.Groups["arg"].Value.Trim() : null;

            Logger.Debug($"DuleHealer command: '{subcmd}' with arg: '{arg}'");

            switch (subcmd) {
                case "help":
                    WriteToChat("=== Dule Healer Commands ===");
                    WriteToChat("/ub dulehealer now - Use Dule in a Box immediately");
                    WriteToChat("/ub dulehealer status - Show current status and health");
                    WriteToChat("/ub dulehealer reset - Reset stuck state");
                    break;
                case "now":
                    Logger.Debug("Executing manual heal...");
                    AttemptHeal(true);
                    break;
                case "status":
                    Logger.Debug("Showing status...");
                    ShowStatus();
                    break;
                case "reset":
                    Logger.Debug("Resetting stuck state...");
                    healInProgress = false;
                    healAttemptCount = 0;
                    petIsOut = false;
                    lastHealTime = DateTime.MinValue;
                    lastPetActionTime = DateTime.MinValue;
                    Logger.Debug("State reset complete");
                    break;
                default:
                    WriteToChat($"Unknown dulehealer subcommand: '{subcmd}'. Type '/ub dulehealer help' for usage.");
                    break;
            }
        }
        #endregion

        #region Settings
        [Summary("Cooldown in seconds between heal attempts")]
        public readonly Setting<int> HealCooldownSeconds = new Setting<int>(30);

        [Summary("Health percentage threshold to trigger healing (0-100)")]
        public readonly Setting<int> HealthThresholdPercent = new Setting<int>(80);

        [Summary("Automatically despawn and respawn pet after healing")]
        public readonly Setting<bool> AutoDespawnPet = new Setting<bool>(true);

        [Summary("Delay in seconds before respawning pet after despawn")]
        public readonly Setting<int> RespawnDelaySeconds = new Setting<int>(2);

        [Summary("Minimum health points to allow healing (prevents spam)")]
        public readonly Setting<int> MinHealthPoints = new Setting<int>(100);

        [Summary("Auto-put away pet after X seconds if no heal detected")]
        public readonly Setting<int> PetTimeoutSeconds = new Setting<int>(30);

        [Summary("Range in units to detect pet (default: 50)")]
        public readonly Setting<int> PetDetectionRange = new Setting<int>(50);
        #endregion

        public override void Init() {
            base.Init();

            Logger.Debug("DuleHealer: Initializing...");

            // Check if we're on a compatible server
            if (!IsCompatibleServer()) {
                Logger.WriteToChat("DuleHealer: Not available on this server");
                return;
            }

            // Hook up the main enable/disable functionality
            Enabled.Changed += Enabled_Changed;

            try {
                // Initialize UI controls - only if LeaftideView exists
                if (UB.LeaftideView != null && UB.LeaftideView.view != null) {
                    try { UIDuleHealerEnabled = (HudCheckBox)UB.LeaftideView.view["DuleHealerEnabled"]; } catch { UIDuleHealerEnabled = null; }
                    try { UIDuleHealerStatus = (HudStaticText)UB.LeaftideView.view["DuleHealerStatus"]; } catch { UIDuleHealerStatus = null; }
                    try { UIDuleHealerNow = (HudButton)UB.LeaftideView.view["DuleHealerNow"]; } catch { UIDuleHealerNow = null; }
                    try { UIDuleHealerCooldown = (HudTextBox)UB.LeaftideView.view["DuleHealerCooldown"]; } catch { UIDuleHealerCooldown = null; }
                    try { UIDuleHealerHealthThreshold = (HudTextBox)UB.LeaftideView.view["DuleHealerHealthThreshold"]; } catch { UIDuleHealerHealthThreshold = null; }
                    try { UIDuleHealerPetTimeout = (HudTextBox)UB.LeaftideView.view["DuleHealerPetTimeout"]; } catch { UIDuleHealerPetTimeout = null; }
                    try { UIDuleHealerPetRange = (HudTextBox)UB.LeaftideView.view["DuleHealerPetRange"]; } catch { UIDuleHealerPetRange = null; }
                    try { UIDuleHealerAutoDespawn = (HudCheckBox)UB.LeaftideView.view["DuleHealerAutoDespawn"]; } catch { UIDuleHealerAutoDespawn = null; }
                    
                    // Debug logging for UI controls
                    Logger.Debug($"DuleHealer: UI Controls - Enabled: {UIDuleHealerEnabled != null}, Status: {UIDuleHealerStatus != null}, Now: {UIDuleHealerNow != null}, Cooldown: {UIDuleHealerCooldown != null}, Health: {UIDuleHealerHealthThreshold != null}, Timeout: {UIDuleHealerPetTimeout != null}, AutoDespawn: {UIDuleHealerAutoDespawn != null}");
                } else {
                    Logger.Debug("DuleHealer: LeaftideView not available - UI controls disabled");
                }

                // Wire up event handlers
                if (UIDuleHealerEnabled != null) {
                    UIDuleHealerEnabled.Change += (s, e) => {
                        Enabled.Value = UIDuleHealerEnabled.Checked;
                        UpdateUI();
                    };
                }

                if (UIDuleHealerNow != null) {
                    UIDuleHealerNow.Hit += (s, e) => AttemptHeal(true);
                }

                if (UIDuleHealerCooldown != null) {
                    UIDuleHealerCooldown.LostFocus += (s, e) => {
                        if (int.TryParse(UIDuleHealerCooldown.Text, out int cooldown)) {
                            HealCooldownSeconds.Value = Math.Max(5, cooldown);
                        }
                        UpdateUI();
                    };
                }

                if (UIDuleHealerHealthThreshold != null) {
                    UIDuleHealerHealthThreshold.LostFocus += (s, e) => {
                        if (int.TryParse(UIDuleHealerHealthThreshold.Text, out int threshold)) {
                            HealthThresholdPercent.Value = Math.Max(1, Math.Min(100, threshold));
                        }
                        UpdateUI();
                    };
                }

                if (UIDuleHealerPetTimeout != null) {
                    UIDuleHealerPetTimeout.LostFocus += (s, e) => {
                        if (int.TryParse(UIDuleHealerPetTimeout.Text, out int timeout)) {
                            PetTimeoutSeconds.Value = Math.Max(5, timeout);
                        }
                        UpdateUI();
                    };
                }

                if (UIDuleHealerPetRange != null) {
                    UIDuleHealerPetRange.LostFocus += (s, e) => {
                        if (int.TryParse(UIDuleHealerPetRange.Text, out int range)) {
                            PetDetectionRange.Value = Math.Max(10, range); // Ensure a minimum range
                        }
                        UpdateUI();
                    };
                }

                if (UIDuleHealerAutoDespawn != null) {
                    UIDuleHealerAutoDespawn.Change += (s, e) => {
                        AutoDespawnPet.Value = UIDuleHealerAutoDespawn.Checked;
                        UpdateUI();
                    };
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }

            // Set up monitoring timer
            healMonitorTimer.Tick += HealMonitorTimer_Tick;
            healMonitorTimer.Interval = 1000; // Check every second

            // Set up pet state monitoring
            StartPetStateCheck();
            StartPetTimeoutTimer();

            // Hook into game events
            UB.Core.CharacterFilter.StatusMessage += CharacterFilter_StatusMessage;
            UB.Core.ChatBoxMessage += ChatBoxMessage_Handler;

            // Test event registration
            Logger.Debug("DuleHealer: Chat event handlers registered");

            // Update UI and visibility based on enabled state
            UpdateToolVisibility();
            UpdateUI();

            // Start timer if tool is already enabled (handles script restart while in-game)
            if (Enabled.Value) {
                healMonitorTimer.Start();
                Logger.Debug("DuleHealer: Timer started");
            }

            // Reset state on startup
            CheckPetStatusOnStart();

            Logger.Debug("DuleHealer: Initialization complete");
        }



        private void Enabled_Changed(object sender, SettingChangedEventArgs e) {
            Logger.Debug($"DuleHealer: Enabled changed to {Enabled.Value}");
            UpdateToolVisibility();
            if (Enabled.Value) {
                // Start monitoring when enabled
                healMonitorTimer.Start();
                Logger.Debug("Dule Healer enabled");
            }
            else {
                // Stop monitoring when disabled
                healMonitorTimer.Stop();
                Logger.Debug("Dule Healer disabled");
            }
        }

        private bool IsCompatibleServer() {
            try {
                // Use the exact same server detection as UtilityBelt main class
                return UB.WorldName == "InfiniteLeaftide";
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return false;
            }
        }

        private void CheckPetStatusOnStart() {
            try {
                // When the tool starts, we need to determine if the pet is actually out
                // We can't directly check if the pet exists, so we'll assume it's not out
                // and let the first heal attempt determine the actual state
                petIsOut = false;
                healInProgress = false;
                healAttemptCount = 0;
                
                if (UB.Plugin.Debug) {
                    Logger.Debug("Tool started - assuming pet is not out, will check on first heal attempt");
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

        private void HealMonitorTimer_Tick(object sender, EventArgs e) {
            if (!Enabled.Value) {
                return;
            }

            try {
                // Check if we need healing
                CheckForAutoHeal();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CharacterFilter_StatusMessage(object sender, StatusMessageEventArgs e) {
            try {
                // Test: Log any message containing "dule" to verify handler is working
                if (e.Text.ToLower().Contains("dule")) {
                    Logger.WriteToChat($"[DEBUG] StatusMessage handler working - found 'dule' in: {e.Text}");
                }

                // Monitor for healing messages from Dule
                var message = e.Text.ToLower();

                // Look for the specific Dule heal message pattern
                // Format: "Reawakener's Shade of Dule casts Incantation of Heal Other and restores X points of your health."
                if (message.Contains("shade of dule") && 
                    message.Contains("casts incantation of heal other") && 
                    message.Contains("restores") && 
                    message.Contains("points of your health")) {
                    
                    if (UB.Plugin.Debug) {
                        Logger.WriteToChat($"[DEBUG] Dule heal message detected in StatusMessage: {e.Text}");
                    }

                    // Mark that healing is completed
                    healInProgress = false;
                    lastHealTime = DateTime.Now;

                    // If auto-despawn is enabled, schedule despawn and respawn
                    if (AutoDespawnPet.Value) {
                        if (UB.Plugin.Debug) {
                            Logger.WriteToChat("[DEBUG] Scheduling pet despawn and respawn");
                        }
                        SchedulePetDespawnAndRespawn();
                    }
                    else {
                        // Just mark the pet as out and reset heal progress
                        petIsOut = true;
                        healAttemptCount = 0;
                        if (UB.Plugin.Debug) {
                            Logger.WriteToChat("[DEBUG] Auto-despawn disabled, keeping pet out");
                        }
                    }

                    UpdateStatusText("Healing completed!");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ChatBoxMessage_Handler(object sender, ChatTextInterceptEventArgs e) {
            try {
                // Test: Log any message containing "dule" to verify handler is working
                if (e.Text.ToLower().Contains("dule")) {
                    Logger.WriteToChat($"[DEBUG] ChatBoxMessage handler working - found 'dule' in: {e.Text}");
                }

                // Monitor for healing messages from Dule
                var message = e.Text.ToLower();

                // Look for the specific Dule heal message pattern
                // Format: "Reawakener's Shade of Dule casts Incantation of Heal Other and restores X points of your health."
                if (message.Contains("shade of dule") && 
                    message.Contains("casts incantation of heal other") && 
                    message.Contains("restores") && 
                    message.Contains("points of your health")) {
                    
                    if (UB.Plugin.Debug) {
                        Logger.WriteToChat($"[DEBUG] Dule heal message detected in ChatBoxMessage: {e.Text}");
                    }

                    // Mark that healing is completed
                    healInProgress = false;
                    lastHealTime = DateTime.Now;

                    // If auto-despawn is enabled, schedule despawn and respawn
                    if (AutoDespawnPet.Value) {
                        if (UB.Plugin.Debug) {
                            Logger.WriteToChat("[DEBUG] Scheduling pet despawn and respawn");
                        }
                        SchedulePetDespawnAndRespawn();
                    }
                    else {
                        // Just mark the pet as out and reset heal progress
                        petIsOut = true;
                        healAttemptCount = 0;
                        if (UB.Plugin.Debug) {
                            Logger.WriteToChat("[DEBUG] Auto-despawn disabled, keeping pet out");
                        }
                    }

                    UpdateStatusText("Healing completed!");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void SchedulePetDespawnAndRespawn() {
            try {
                // Schedule despawn after a short delay
                Timer despawnTimer = new Timer();
                despawnTimer.Interval = 1000; // 1 second delay
                despawnTimer.Tick += (s, e) => {
                    despawnTimer.Stop();
                    despawnTimer.Dispose();
                    DespawnPet();
                };
                despawnTimer.Start();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void DespawnPet() {
            try {
                // Find and use Dule in a Box to despawn the pet
                var duleBox = FindDuleInBox();
                if (duleBox != null) {
                    UB.Core.Actions.UseItem(duleBox.Id, 0);
                    petIsOut = false;
                    
                    if (UB.Plugin.Debug) {
                        Logger.WriteToChat("[DEBUG] Despawning Dule pet");
                    }

                    // Schedule respawn after delay
                    Timer respawnTimer = new Timer();
                    respawnTimer.Interval = RespawnDelaySeconds.Value * 1000;
                    respawnTimer.Tick += (s, e) => {
                        respawnTimer.Stop();
                        respawnTimer.Dispose();
                        RespawnPet();
                    };
                    respawnTimer.Start();
                }
                else {
                    if (UB.Plugin.Debug) {
                        Logger.WriteToChat("[DEBUG] Could not find Dule in a Box for despawn");
                    }
                    // Reset state even if we can't despawn
                    petIsOut = false;
                    healInProgress = false;
                    healAttemptCount = 0;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void RespawnPet() {
            try {
                // Find and use Dule in a Box to spawn the pet
                var duleBox = FindDuleInBox();
                if (duleBox != null) {
                    UB.Core.Actions.UseItem(duleBox.Id, 0);
                    petIsOut = true;
                    healInProgress = false;
                    healAttemptCount = 0;
                    petSpawnTime = DateTime.Now; // Track when pet was spawned
                    
                    if (UB.Plugin.Debug) {
                        Logger.WriteToChat("[DEBUG] Respawning Dule pet");
                    }
                }
                else {
                    if (UB.Plugin.Debug) {
                        Logger.WriteToChat("[DEBUG] Could not find Dule in a Box for respawn");
                    }
                    // Reset state even if we can't respawn
                    petIsOut = false;
                    healInProgress = false;
                    healAttemptCount = 0;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ForcePetDespawn() {
            try {
                if (UB.Plugin.Debug) {
                    Logger.Debug("Force despawning pet due to timeout");
                }
                
                // Find and use Dule in a Box to despawn the pet
                var duleBox = FindDuleInBox();
                if (duleBox != null) {
                    UB.Core.Actions.UseItem(duleBox.Id, 0);
                    petIsOut = false;
                    healInProgress = false;
                    healAttemptCount = 0;
                    petSpawnTime = DateTime.MinValue;
                    
                    if (UB.Plugin.Debug) {
                        Logger.WriteToChat("[DEBUG] Pet force despawned due to timeout");
                    }
                    
                    UpdateStatusText("Pet auto-put away (timeout)");
                }
                else {
                    if (UB.Plugin.Debug) {
                        Logger.WriteToChat("[DEBUG] Could not find Dule in a Box for force despawn");
                    }
                    // Reset state even if we can't despawn
                    petIsOut = false;
                    healInProgress = false;
                    healAttemptCount = 0;
                    petSpawnTime = DateTime.MinValue;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CheckForAutoHeal() {
            if (UB.Plugin.Debug) {
                Logger.Debug($"CheckForAutoHeal - HealInProgress: {healInProgress}, PetOut: {petIsOut}, AutoDespawn: {AutoDespawnPet.Value}");
            }

            // Check for stuck state: heal in progress but pet not out
            if (healInProgress && !petIsOut) {
                var timeSinceLastPetAction = (DateTime.Now - lastPetActionTime).TotalSeconds;
                if (timeSinceLastPetAction > 2) { // 2 second timeout for stuck state
                    if (UB.Plugin.Debug) {
                        Logger.Debug($"Stuck state detected - heal in progress but pet not out for {timeSinceLastPetAction:F1}s, resetting");
                    }
                    healInProgress = false;
                    healAttemptCount = 0;
                    // Continue with heal attempt below
                } else {
                    if (UB.Plugin.Debug) {
                        Logger.Debug("Skipping auto-heal - heal in progress but pet not out (waiting for timeout)");
                    }
                    return;
                }
            }

            // Don't heal if we're already healing or if pet is out and we're waiting for heal
            if (healInProgress || (petIsOut && !AutoDespawnPet.Value)) {
                if (UB.Plugin.Debug) {
                    Logger.Debug("Skipping auto-heal - heal in progress or pet out");
                }
                return;
            }

            // Check cooldown
            var cooldownRemaining = HealCooldownSeconds.Value - (DateTime.Now - lastHealTime).TotalSeconds;
            if (cooldownRemaining > 0) {
                if (UB.Plugin.Debug) {
                    Logger.Debug($"Skipping auto-heal - cooldown remaining: {cooldownRemaining:F1}s");
                }
                return;
            }

            // Check if we're busy (casting spells, etc.) - but allow in combat
            if (IsCharacterBusy()) {
                if (UB.Plugin.Debug) {
                    Logger.Debug("Skipping auto-heal - character is busy (casting/moving)");
                }
                return;
            }

            // Check health threshold - FIXED: Only heal when health is BELOW threshold
            var currentHealth = GetCurrentHealthPercent();
            var currentHealthPoints = GetCurrentHealthRaw();
            var maxHealthPoints = GetMaxHealthRaw();
            
            if (UB.Plugin.Debug) {
                Logger.Debug($"Health check - Current: {currentHealthPoints}/{maxHealthPoints} ({currentHealth}%), Threshold: {HealthThresholdPercent.Value}%");
            }
            
            // FIXED: Only heal when health is BELOW threshold (not above or equal)
            if (currentHealth >= HealthThresholdPercent.Value) {
                if (UB.Plugin.Debug) {
                    Logger.Debug($"Skipping auto-heal - health {currentHealth}% >= threshold {HealthThresholdPercent.Value}% (health too high)");
                }
                return;
            }

            // Check minimum health points to prevent spam
            if (currentHealthPoints < MinHealthPoints.Value) {
                if (UB.Plugin.Debug) {
                    Logger.Debug($"Skipping auto-heal - health {currentHealthPoints} < minimum {MinHealthPoints.Value}");
                }
                return;
            }

            // All checks passed, attempt to heal
            if (UB.Plugin.Debug) {
                Logger.Debug($"All checks passed, attempting heal at {currentHealth}% health");
            }
            AttemptHeal(false);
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

        private int GetCurrentHealthPercent() {
            try {
                var currentHealth = UB.Core.Actions.Vital[VitalType.CurrentHealth];
                var maxHealth = UB.Core.Actions.Vital[VitalType.MaximumHealth];
                
                if (maxHealth > 0) {
                    var percent = (int)((currentHealth * 100) / maxHealth);
                                    if (UB.Plugin.Debug) {
                    Logger.Debug($"GetCurrentHealthPercent - Current: {currentHealth}, Max: {maxHealth}, Percent: {percent}%");
                }
                    return percent;
                }
                return 100; // Default to 100% if we can't get health info
            }
            catch {
                return 100;
            }
        }

        private int GetCurrentHealthRaw() {
            try {
                return UB.Core.Actions.Vital[VitalType.CurrentHealth];
            }
            catch {
                return 0;
            }
        }

        private int GetMaxHealthRaw() {
            try {
                return UB.Core.Actions.Vital[VitalType.MaximumHealth];
            }
            catch {
                return 0;
            }
        }

        private void AttemptHeal(bool manual) {
            try {
                Logger.Debug($"AttemptHeal called - Manual: {manual}, PetOut: {petIsOut}, HealInProgress: {healInProgress}");
                
                // Log busy state and combat state for debugging
                var busyState = UB.Core.Actions.BusyState;
                var combatMode = UB.Core.Actions.CombatMode;
                Logger.Debug($"Character state - BusyState: {busyState}, CombatMode: {combatMode}");
                
                // Check health threshold for both manual and auto heals
                var currentHealth = GetCurrentHealthPercent();
                Logger.Debug($"Health check - Current: {currentHealth}%, Threshold: {HealthThresholdPercent.Value}%");
                
                if (currentHealth >= HealthThresholdPercent.Value) {
                    if (UB.Plugin.Debug) {
                        Logger.Debug($"Skipping heal - health {currentHealth}% >= threshold {HealthThresholdPercent.Value}% (health too high)");
                    }
                    UpdateStatusText($"Health too high ({currentHealth}%)");
                    return;
                }
                
                // Check if pet is already out
                if (petIsOut && !manual) {
                    Logger.Debug("Pet already out, skipping auto-heal");
                    UpdateStatusText("Pet already out, waiting for heal");
                    return;
                }

                if (!manual && (DateTime.Now - lastHealTime).TotalSeconds < HealCooldownSeconds.Value) {
                    var cooldownRemaining = HealCooldownSeconds.Value - (DateTime.Now - lastHealTime).TotalSeconds;
                    Logger.Debug($"Heal on cooldown - {cooldownRemaining:F1}s remaining");
                    UpdateStatusText("Heal on cooldown");
                    return;
                }

                // Find Dule in a Box in inventory
                Logger.Debug("Searching for Dule in a Box...");
                var duleBox = FindDuleInBox();
                if (duleBox == null) {
                    Logger.Debug("No Dule in a Box found in inventory");
                    UpdateStatusText("No Dule in a Box found");
                    Logger.WriteToChat("Heal failed: No Dule in a Box found in inventory");
                    healAttemptCount = 0;
                    return;
                }

                Logger.Debug($"Found Dule in a Box: {duleBox.Name} (ID: {duleBox.Id})");

                // Track attempt timing
                lastPetUseTime = DateTime.Now;
                healAttemptCount++;

                // Log before using the item
                Logger.Debug($"About to use Dule in a Box (ID: {duleBox.Id}) - Attempt {healAttemptCount}");
                Logger.Debug($"Current busy state before use: {UB.Core.Actions.BusyState}");
                
                // Use the Dule in a Box
                Logger.Debug($"Calling UB.Core.Actions.UseItem({duleBox.Id}, 0)");
                UB.Core.Actions.UseItem(duleBox.Id, 0);
                
                // Log after using the item
                Logger.Debug("UseItem call completed");
                Logger.Debug($"Busy state after use: {UB.Core.Actions.BusyState}");
                
                lastPetActionTime = DateTime.Now;
                waitingForPetResponse = true;
                
                // Set pet as out and start monitoring for response
                petIsOut = true;
                healInProgress = true;
                petSpawnTime = DateTime.Now; // Track when pet was spawned
                
                if (UB.Plugin.Debug) {
                    Logger.Debug("Pet action initiated - monitoring for response");
                    Logger.Debug($"State updated - PetOut: {petIsOut}, HealInProgress: {healInProgress}, SpawnTime: {petSpawnTime}");
                }

                UpdateStatusText($"Dule summoned! (Attempt {healAttemptCount})");
                if (manual) {
                    Logger.WriteToChat($"Manual Dule summon - Attempt {healAttemptCount}");
                }
                else {
                    Logger.WriteToChat($"Auto-heal triggered at {GetCurrentHealthPercent()}% health - Attempt {healAttemptCount}");
                }

                // Schedule a check to see if the heal worked
                Timer verifyTimer = new Timer();
                verifyTimer.Interval = 5000; // Check after 5 seconds
                verifyTimer.Tick += (s, e) => {
                    verifyTimer.Stop();
                    verifyTimer.Dispose();
                    Logger.Debug("Verify timer triggered");
                    Logger.Debug($"Verify timer - HealInProgress: {healInProgress}, PetOut: {petIsOut}");
                    VerifyHealSuccess(manual);
                };
                verifyTimer.Start();
                Logger.Debug("Verify timer started (5 seconds)");

            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Exception in AttemptHeal: {ex.Message}");
                Logger.Debug($"Exception stack trace: {ex.StackTrace}");
                UpdateStatusText("Heal failed - error");
                healAttemptCount = 0;
            }
        }

        private void VerifyHealSuccess(bool wasManual) {
            try {
                Logger.Debug($"VerifyHealSuccess called - wasManual: {wasManual}, healInProgress: {healInProgress}");
                Logger.Debug($"Current state - PetOut: {petIsOut}, HealAttemptCount: {healAttemptCount}, Enabled: {Enabled.Value}");
                
                // Check if we received a heal message
                if (!healInProgress) {
                    Logger.Debug("Heal appears to have succeeded (healInProgress = false)");
                    // No heal message received, consider it a failure
                    if (healAttemptCount < MAX_HEAL_RETRIES && Enabled.Value && !wasManual) {
                        if (UB.Plugin.Debug) {
                            Logger.Debug($"Heal failed, retrying... ({healAttemptCount}/{MAX_HEAL_RETRIES})");
                        }

                        // Wait a bit before retry
                        Timer retryTimer = new Timer();
                        retryTimer.Interval = 2000; // 2 second delay
                        retryTimer.Tick += (s, e) => {
                            retryTimer.Stop();
                            retryTimer.Dispose();
                            Logger.Debug("Retry timer triggered - attempting heal again");

                            // Reset the cooldown for retry
                            lastHealTime = DateTime.MinValue;
                            petIsOut = false;
                            healInProgress = false;
                            AttemptHeal(false);
                        };
                        retryTimer.Start();
                        Logger.Debug("Retry timer started (2 second delay)");
                    }
                    else {
                        // Max retries reached or manual cast
                        Logger.Debug("Max retries reached or manual cast - stopping retries");
                        healAttemptCount = 0;
                        petIsOut = false;
                        healInProgress = false;
                        UpdateStatusText("Heal failed");
                        if (healAttemptCount >= MAX_HEAL_RETRIES) {
                            Logger.Debug($"Heal failed after {MAX_HEAL_RETRIES} attempts. Check your Dule in a Box.");
                        }
                    }
                }
                else {
                    // Heal was successful (handled in StatusMessage)
                    Logger.Debug("Heal was successful (handled in StatusMessage)");
                    healAttemptCount = 0;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Exception in VerifyHealSuccess: {ex.Message}");
                Logger.Debug($"Exception stack trace: {ex.StackTrace}");
                healAttemptCount = 0;
                petIsOut = false;
                healInProgress = false;
            }
        }

        private WorldObject FindDuleInBox() {
            try {
                Logger.Debug("Searching inventory for Dule in a Box...");
                var inventory = UB.Core.WorldFilter.GetInventory();
                Logger.Debug($"Inventory count: {inventory.Count}");
                
                foreach (var item in inventory) {
                    var itemName = item.Name?.ToLower() ?? "";

                    // Look for Dule in a Box
                    if (itemName.Contains("dule") && itemName.Contains("box")) {
                        if (UB.Plugin.Debug) {
                            Logger.WriteToChat($"[DEBUG] Found Dule in a Box: {item.Name} (ID: {item.Id})");
                        }
                        return item;
                    }
                }

                if (UB.Plugin.Debug) {
                    Logger.WriteToChat("[DEBUG] No Dule in a Box found in inventory");
                }
                return null;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Exception in FindDuleInBox: {ex.Message}");
                return null;
            }
        }

        private bool IsPetActuallyOut() {
            try {
                // Look for the pet in the world around the player within a reasonable range
                // The pet has ObjectClass = Npc (37), not Monster
                var petRange = PetDetectionRange.Value; // Use the configurable range
                
                foreach (var obj in UB.Core.WorldFilter.GetByObjectClass(ObjectClass.Npc)) {
                    var name = obj.Name?.ToLower() ?? "";
                    if (name.Contains("shade of dule") || name.Contains("dule")) {
                        // Check if pet is within range
                        var distance = GetDistance(obj);
                        if (distance <= petRange) {
                            if (UB.Plugin.Debug) {
                                Logger.Debug($"Found pet in world: {obj.Name} (ID: {obj.Id}) at distance {distance:F1}");
                            }
                            return true;
                        } else {
                            if (UB.Plugin.Debug) {
                                Logger.Debug($"Found pet but out of range: {obj.Name} at distance {distance:F1} (max: {petRange})");
                            }
                        }
                    }
                }
                
                if (UB.Plugin.Debug) {
                    Logger.Debug("No pet found in world within range");
                }
                return false;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return false;
            }
        }

        private double GetDistance(WorldObject obj) {
            try {
                var playerX = UB.Core.Actions.LocationX;
                var playerY = UB.Core.Actions.LocationY;
                var playerZ = UB.Core.Actions.LocationZ;
                
                var objPos = PhysicsObject.GetPosition(obj.Id);
                var objX = objPos.X;
                var objY = objPos.Y;
                var objZ = objPos.Z;
                
                var dx = playerX - objX;
                var dy = playerY - objY;
                var dz = playerZ - objZ;
                return Math.Sqrt(dx * dx + dy * dy + dz * dz);
            }
            catch {
                return double.MaxValue; // Return max distance if calculation fails
            }
        }

        private void StartPetStateCheck() {
            try {
                // Set up a timer to periodically check if our pet state is correct
                // Check every 500ms for immediate responsiveness to pet state changes
                petStateCheckTimer.Interval = 500; // Check every 0.5 seconds
                petStateCheckTimer.Tick += PetStateCheckTimer_Tick;
                petStateCheckTimer.Start();
                
                if (UB.Plugin.Debug) {
                    Logger.Debug("Started pet state check timer (500ms intervals)");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void StartPetTimeoutTimer() {
            try {
                // Set up a timer to check if pet has been out too long
                petTimeoutTimer.Interval = 1000; // Check every second
                petTimeoutTimer.Tick += PetTimeoutTimer_Tick;
                petTimeoutTimer.Start();
                
                if (UB.Plugin.Debug) {
                    Logger.Debug("Started pet timeout timer (1s intervals)");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void PetStateCheckTimer_Tick(object sender, EventArgs e) {
            try {
                if (!Enabled.Value) return;

                var actualPetOut = IsPetActuallyOut();
                
                // If our tracked state doesn't match reality, fix it
                if (petIsOut != actualPetOut) {
                    if (UB.Plugin.Debug) {
                        Logger.Debug($"Pet state mismatch detected - correcting tracked state from {petIsOut} to {actualPetOut}");
                    }
                    petIsOut = actualPetOut;
                    
                    // If pet is actually out but we thought it wasn't, reset heal progress
                    if (actualPetOut && healInProgress) {
                        healInProgress = false;
                        healAttemptCount = 0;
                        if (UB.Plugin.Debug) {
                            Logger.Debug("Reset heal progress due to pet state correction");
                        }
                    }
                }
                
                // Additional debugging: if heal is stuck in progress, force reset after a timeout
                if (healInProgress && !petIsOut) {
                    var timeSinceLastPetAction = (DateTime.Now - lastPetActionTime).TotalSeconds;
                    if (timeSinceLastPetAction > 10) { // 10 second timeout
                        if (UB.Plugin.Debug) {
                            Logger.Debug($"Heal stuck in progress for {timeSinceLastPetAction:F1}s - forcing reset");
                        }
                        healInProgress = false;
                        healAttemptCount = 0;
                        petIsOut = false;
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void PetTimeoutTimer_Tick(object sender, EventArgs e) {
            try {
                if (!Enabled.Value || !petIsOut) return;

                // Check if pet has been out too long
                var timeSinceSpawn = (DateTime.Now - petSpawnTime).TotalSeconds;
                if (timeSinceSpawn > PetTimeoutSeconds.Value) {
                    if (UB.Plugin.Debug) {
                        Logger.Debug($"Pet timeout reached - pet out for {timeSinceSpawn:F1}s, timeout: {PetTimeoutSeconds.Value}s");
                    }
                    
                    // Auto-put away the pet
                    ForcePetDespawn();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateUI() {
            try {
                if (UB.Plugin.Debug) {
                    Logger.Debug($"UpdateUI called - Enabled: {Enabled.Value}, Cooldown: {HealCooldownSeconds.Value}, Health: {HealthThresholdPercent.Value}, AutoDespawn: {AutoDespawnPet.Value}");
                }

                if (UIDuleHealerEnabled != null) {
                    UIDuleHealerEnabled.Checked = Enabled.Value;
                    if (UB.Plugin.Debug) Logger.Debug("Updated UIDuleHealerEnabled");
                }

                if (UIDuleHealerCooldown != null) {
                    UIDuleHealerCooldown.Text = HealCooldownSeconds.Value.ToString();
                    if (UB.Plugin.Debug) Logger.Debug("Updated UIDuleHealerCooldown");
                }

                if (UIDuleHealerHealthThreshold != null) {
                    UIDuleHealerHealthThreshold.Text = HealthThresholdPercent.Value.ToString();
                    if (UB.Plugin.Debug) Logger.Debug("Updated UIDuleHealerHealthThreshold");
                }

                if (UIDuleHealerPetTimeout != null) {
                    UIDuleHealerPetTimeout.Text = PetTimeoutSeconds.Value.ToString();
                    if (UB.Plugin.Debug) Logger.Debug("Updated UIDuleHealerPetTimeout");
                }

                if (UIDuleHealerPetRange != null) {
                    UIDuleHealerPetRange.Text = PetDetectionRange.Value.ToString();
                    if (UB.Plugin.Debug) Logger.Debug("Updated UIDuleHealerPetRange");
                }

                if (UIDuleHealerAutoDespawn != null) {
                    UIDuleHealerAutoDespawn.Checked = AutoDespawnPet.Value;
                    if (UB.Plugin.Debug) Logger.Debug("Updated UIDuleHealerAutoDespawn");
                }

                UpdateStatusText();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateStatusText(string customText = null) {
            try {
                if (UIDuleHealerStatus != null) {
                    if (!string.IsNullOrEmpty(customText)) {
                        UIDuleHealerStatus.Text = customText;
                        if (UB.Plugin.Debug) Logger.Debug($"Updated status with custom text: {customText}");
                    }
                    else if (Enabled.Value) {
                        var cooldownRemaining = Math.Max(0, HealCooldownSeconds.Value - (DateTime.Now - lastHealTime).TotalSeconds);
                        var healthPercent = GetCurrentHealthPercent();
                        
                        if (cooldownRemaining > 0) {
                            UIDuleHealerStatus.Text = $"Ready in {cooldownRemaining:F0}s ({healthPercent}% health)";
                            if (UB.Plugin.Debug) Logger.Debug($"Updated status: Ready in {cooldownRemaining:F0}s ({healthPercent}% health)");
                        }
                        else if (petIsOut) {
                            UIDuleHealerStatus.Text = $"Pet out ({healthPercent}% health)";
                            if (UB.Plugin.Debug) Logger.Debug($"Updated status: Pet out ({healthPercent}% health)");
                        }
                        else {
                            UIDuleHealerStatus.Text = $"Monitoring ({healthPercent}% health)";
                            if (UB.Plugin.Debug) Logger.Debug($"Updated status: Monitoring ({healthPercent}% health)");
                        }
                    }
                    else {
                        UIDuleHealerStatus.Text = "Disabled";
                        if (UB.Plugin.Debug) Logger.Debug("Updated status: Disabled");
                    }
                }
                else if (UB.Plugin.Debug) {
                    Logger.Debug("UIDuleHealerStatus is null - cannot update status");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        #region Commands
        private void ShowStatus() {
            WriteToChat($"=== Dule Healer Status ===");
            WriteToChat($"Tool Enabled: {Enabled.Value}");
            
            var healthPercent = GetCurrentHealthPercent();
            WriteToChat($"Current Health: {healthPercent}%");
            Logger.Debug($"Health details - Current: {GetCurrentHealthRaw()}, Max: {GetMaxHealthRaw()}");
            
            WriteToChat($"Health Threshold: {HealthThresholdPercent.Value}%");
            WriteToChat($"Heal Cooldown: {HealCooldownSeconds.Value}s");
            WriteToChat($"Last Heal: {(lastHealTime == DateTime.MinValue ? "Never" : $"{(DateTime.Now - lastHealTime).TotalSeconds:F0}s ago")}");
            WriteToChat($"Pet Status: {(petIsOut ? "Out" : "Not Out")}");
            WriteToChat($"Heal In Progress: {healInProgress}");
            WriteToChat($"Heal Attempt Count: {healAttemptCount}");
            WriteToChat($"Auto-Despawn: {AutoDespawnPet.Value}");
            WriteToChat($"Pet Timeout: {PetTimeoutSeconds.Value}s");
            WriteToChat($"Pet Detection Range: {PetDetectionRange.Value} units");
            
            // Show pet timeout info
            if (petIsOut && petSpawnTime != DateTime.MinValue) {
                var timeSinceSpawn = (DateTime.Now - petSpawnTime).TotalSeconds;
                WriteToChat($"Pet out for: {timeSinceSpawn:F1}s (timeout: {PetTimeoutSeconds.Value}s)");
            }
            
            // Check if character is busy
            var isBusy = IsCharacterBusy();
            WriteToChat($"Character Busy: {isBusy}");
            Logger.Debug($"Combat Mode: {UB.Core.Actions.CombatMode}, Busy State: {UB.Core.Actions.BusyState}");
            
            // Check for Dule in a Box
            var duleBox = FindDuleInBox();
            WriteToChat($"Dule in a Box Found: {(duleBox != null ? $"Yes (ID: {duleBox.Id})" : "No")}");
        }
        #endregion

                protected override void Dispose(bool disposing) {
            try {
                if (disposing) {
                    healMonitorTimer?.Stop();
                    healMonitorTimer?.Dispose();
                    petStateCheckTimer?.Stop();
                    petStateCheckTimer?.Dispose();
                    petTimeoutTimer?.Stop();
                    petTimeoutTimer?.Dispose();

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