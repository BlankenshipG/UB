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
    [Name("Pets")]
    [Summary("Manages pets for healing, stamina restoration, or cosmetic display.")]
    [FullDescription(@"
    Supports three types of pets:
    - Healing: Automatically uses healing pets when health drops below threshold
    - Stamina: Automatically uses stamina pets when stamina drops below threshold
    - Cosmetic: Keeps pets out permanently for display
    
    Only one pet type can be active at a time. You can store multiple pets per type and switch between them.
    ")]
    public class Pets : ToolBase {
        private Timer healMonitorTimer = new Timer();
        private DateTime lastHealTime = DateTime.MinValue;
        private DateTime lastHealProcessedTime = DateTime.MinValue;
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
        
        // Spawned pet tracking
        private int? spawnedPetId = null;
        private DateTime? petUseTime = null;
        private bool trackingPetSpawn = false;
        
        // Timer tracking to prevent duplicates
        private Timer activeDespawnTimer = null;
        private Timer activeRespawnTimer = null;

        // UI Controls
        private HudCombo UIPetsTypeSelector;
        private HudCheckBox UIPetsEnabled;
        private HudButton UIPetsActionButton;
        private HudButton UIPetsTestButton;
        private HudCombo UIPetsPetSelector;
        private HudButton UIPetsAddSelectedPet;
        private HudButton UIPetsRemovePet;
        private HudStaticText UIPetsStatus;
        private HudTextBox UIPetsThreshold;
        private HudTextBox UIPetsCooldown;
        private HudTextBox UIPetsPetTimeout;
        private HudTextBox UIPetsPetRange;
        private HudCheckBox UIPetsAutoDespawn;
        private HudButton UIPetsDespawnButton;
        private HudStaticText UIPetsThresholdLabel;
        private HudFixedLayout UIPetsSettingsRow1;
        private HudFixedLayout UIPetsSettingsRow2;
        private HudFixedLayout UIPetsSettingsRow3;

        public Pets(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        #region Tool Integration
        // Commands removed - UI only as per user request
        // Settings can be changed via /ub opt set if needed
        #endregion

        #region Settings
        // Pet lists stored as "WeenieId:PetName"
        [Summary("List of healing pets (format: WeenieId:PetName)")]
        public readonly Setting<List<string>> HealingPets = new Setting<List<string>>(new List<string>());

        [Summary("List of stamina pets (format: WeenieId:PetName)")]
        public readonly Setting<List<string>> StaminaPets = new Setting<List<string>>(new List<string>());

        [Summary("List of cosmetic pets (format: WeenieId:PetName)")]
        public readonly Setting<List<string>> CosmeticPets = new Setting<List<string>>(new List<string>());

        // Active pet index for each type (-1 = none)
        [Summary("Index of active healing pet in HealingPets list (-1 = none)")]
        public readonly Setting<int> ActiveHealingPetIndex = new Setting<int>(-1);

        [Summary("Index of active stamina pet in StaminaPets list (-1 = none)")]
        public readonly Setting<int> ActiveStaminaPetIndex = new Setting<int>(-1);

        [Summary("Index of active cosmetic pet in CosmeticPets list (-1 = none)")]
        public readonly Setting<int> ActiveCosmeticPetIndex = new Setting<int>(-1);

        // Which pet type is currently active (only one can be enabled)
        [Summary("Currently active pet type (Healing, Stamina, Cosmetic, or empty)")]
        public readonly Setting<string> ActivePetType = new Setting<string>("");

        // Enabled flags (mutually exclusive - only one can be true)
        [Summary("Enable healing pet auto-healing")]
        public readonly Setting<bool> HealingEnabled = new Setting<bool>(false);

        [Summary("Enable stamina pet auto-restoration")]
        public readonly Setting<bool> StaminaEnabled = new Setting<bool>(false);

        [Summary("Keep cosmetic pet out permanently")]
        public readonly Setting<bool> CosmeticKeepOut = new Setting<bool>(false);

        // Healing pet settings
        [Summary("Cooldown in seconds between heal attempts")]
        public readonly Setting<int> HealCooldownSeconds = new Setting<int>(30);

        [Summary("Health percentage threshold to trigger healing (0-100)")]
        public readonly Setting<int> HealthThresholdPercent = new Setting<int>(80);

        [Summary("Automatically despawn and respawn healing pet after healing")]
        public readonly Setting<bool> AutoDespawnHealingPet = new Setting<bool>(true);

        [Summary("Minimum health points to allow healing (prevents spam)")]
        public readonly Setting<int> MinHealthPoints = new Setting<int>(100);

        [Summary("Auto-put away healing pet after X seconds if no heal detected")]
        public readonly Setting<int> HealingPetTimeoutSeconds = new Setting<int>(30);

        // Stamina pet settings
        [Summary("Cooldown in seconds between stamina restoration attempts")]
        public readonly Setting<int> StaminaCooldownSeconds = new Setting<int>(30);

        [Summary("Stamina percentage threshold to trigger restoration (0-100)")]
        public readonly Setting<int> StaminaThresholdPercent = new Setting<int>(80);

        [Summary("Automatically despawn and respawn stamina pet after restoration")]
        public readonly Setting<bool> AutoDespawnStaminaPet = new Setting<bool>(true);

        [Summary("Auto-put away stamina pet after X seconds if no restoration detected")]
        public readonly Setting<int> StaminaPetTimeoutSeconds = new Setting<int>(30);

        // Shared settings
        [Summary("Delay in seconds before respawning pet after despawn")]
        public readonly Setting<int> RespawnDelaySeconds = new Setting<int>(2);

        [Summary("Range in units to detect pet (default: 50)")]
        public readonly Setting<int> PetDetectionRange = new Setting<int>(50);

        // Backward compatibility settings (kept for migration)
        [Summary("Pet Type - Enter 'dule' or 'healingbuddy' (kept for backward compatibility)")]
        public readonly Setting<string> PetType = new Setting<string>("");

        [Summary("Pet Weenie ID (Type) - Set by registering a pet item (kept for backward compatibility)")]
        public readonly Setting<int> PetWeenieId = new Setting<int>(0); // 0 = not set

        [Summary("Pet Name - Display name of registered pet (kept for backward compatibility)")]
        public readonly Setting<string> PetName = new Setting<string>("[None]");

        // Legacy setting for backward compatibility
        [Summary("Enable the Dule Healer Tool and show in toolbar (kept for backward compatibility)")]
        public readonly Setting<bool> Enabled = new Setting<bool>(false);
        #endregion

        #region Pet Management Helpers
        /// <summary>
        /// Parses a pet string in format "WeenieId:PetName" into a tuple
        /// </summary>
        private (int weenieId, string name) ParsePetString(string petString) {
            if (string.IsNullOrEmpty(petString)) return (0, "");
            var parts = petString.Split(':');
            if (parts.Length >= 2 && int.TryParse(parts[0], out int weenieId)) {
                return (weenieId, string.Join(":", parts.Skip(1))); // Rejoin name in case it contains ':'
            }
            return (0, "");
        }

        /// <summary>
        /// Creates a pet string in format "WeenieId:PetName"
        /// </summary>
        private string CreatePetString(int weenieId, string name) {
            return $"{weenieId}:{name}";
        }

        /// <summary>
        /// Gets the list of pets for a given type
        /// </summary>
        private List<string> GetPetList(string petType) {
            switch (petType.ToLower()) {
                case "healing": return HealingPets.Value;
                case "stamina": return StaminaPets.Value;
                case "cosmetic": return CosmeticPets.Value;
                default: return new List<string>();
            }
        }

        /// <summary>
        /// Gets the active pet index for a given type
        /// </summary>
        private int GetActivePetIndex(string petType) {
            switch (petType.ToLower()) {
                case "healing": return ActiveHealingPetIndex.Value;
                case "stamina": return ActiveStaminaPetIndex.Value;
                case "cosmetic": return ActiveCosmeticPetIndex.Value;
                default: return -1;
            }
        }

        /// <summary>
        /// Sets the active pet index for a given type
        /// </summary>
        private void SetActivePetIndex(string petType, int index) {
            switch (petType.ToLower()) {
                case "healing": ActiveHealingPetIndex.Value = index; break;
                case "stamina": ActiveStaminaPetIndex.Value = index; break;
                case "cosmetic": ActiveCosmeticPetIndex.Value = index; break;
            }
        }

        /// <summary>
        /// Gets the active pet info for a given type (returns (0, "") if none)
        /// </summary>
        private (int weenieId, string name) GetActivePet(string petType) {
            var petList = GetPetList(petType);
            var activeIndex = GetActivePetIndex(petType);
            
            if (activeIndex >= 0 && activeIndex < petList.Count) {
                var result = ParsePetString(petList[activeIndex]);
                return result;
            }
            return (0, "");
        }

        /// <summary>
        /// Adds a pet to the list for a given type and sets it as active
        /// </summary>
        private void AddPet(string petType, int weenieId, string name) {
            var petList = GetPetList(petType);
            var petString = CreatePetString(weenieId, name);
            
            // Check if pet already exists
            var existingIndex = petList.FindIndex(p => ParsePetString(p).weenieId == weenieId);
            if (existingIndex >= 0) {
                // Update existing
                petList[existingIndex] = petString;
                SetActivePetIndex(petType, existingIndex);
            } else {
                // Add new
                petList.Add(petString);
                var newIndex = petList.Count - 1;
                SetActivePetIndex(petType, newIndex);
            }
        }

        /// <summary>
        /// Removes a pet from the list for a given type by index
        /// </summary>
        private void RemovePet(string petType, int index) {
            var petList = GetPetList(petType);
            if (index >= 0 && index < petList.Count) {
                var activeIndex = GetActivePetIndex(petType);
                petList.RemoveAt(index);
                
                // Adjust active index if needed
                if (activeIndex == index) {
                    // Removed the active pet - clear it
                    SetActivePetIndex(petType, -1);
                } else if (activeIndex > index) {
                    // Active pet index needs to be decremented
                    SetActivePetIndex(petType, activeIndex - 1);
                }
            }
        }

        /// <summary>
        /// Gets whether a pet type is enabled
        /// </summary>
        private bool IsPetTypeEnabled(string petType) {
            switch (petType.ToLower()) {
                case "healing": return HealingEnabled.Value;
                case "stamina": return StaminaEnabled.Value;
                case "cosmetic": return CosmeticKeepOut.Value;
                default: return false;
            }
        }

        /// <summary>
        /// Sets a pet type as enabled, disabling others (mutual exclusion)
        /// </summary>
        private void SetPetTypeEnabled(string petType, bool enabled) {
            if (enabled) {
                // Disable other types
                if (petType.ToLower() != "healing") HealingEnabled.Value = false;
                if (petType.ToLower() != "stamina") StaminaEnabled.Value = false;
                if (petType.ToLower() != "cosmetic") CosmeticKeepOut.Value = false;
                
                // Enable this type
                switch (petType.ToLower()) {
                    case "healing": HealingEnabled.Value = true; ActivePetType.Value = "Healing"; break;
                    case "stamina": StaminaEnabled.Value = true; ActivePetType.Value = "Stamina"; break;
                    case "cosmetic": CosmeticKeepOut.Value = true; ActivePetType.Value = "Cosmetic"; break;
                }
                
                // Set Enabled.Value to true if any pet type is enabled
                Enabled.Value = true;
            } else {
                // Disable this type
                switch (petType.ToLower()) {
                    case "healing": HealingEnabled.Value = false; break;
                    case "stamina": StaminaEnabled.Value = false; break;
                    case "cosmetic": CosmeticKeepOut.Value = false; break;
                }
                
                // Set Enabled.Value to false if no types are enabled
                if (!HealingEnabled.Value && !StaminaEnabled.Value && !CosmeticKeepOut.Value) {
                    ActivePetType.Value = "";
                    Enabled.Value = false;
                }
            }
            
            // Start/stop timer based on Enabled.Value
            if (Enabled.Value) {
                healMonitorTimer.Start();
            } else {
                healMonitorTimer.Stop();
            }
        }

        /// <summary>
        /// Gets the auto-despawn setting for the active pet type (defaults to healing if none active)
        /// </summary>
        private bool GetAutoDespawnSetting() {
            if (HealingEnabled.Value) return AutoDespawnHealingPet.Value;
            if (StaminaEnabled.Value) return AutoDespawnStaminaPet.Value;
            return AutoDespawnHealingPet.Value; // Default to healing
        }

        /// <summary>
        /// Gets the timeout setting for the active pet type (defaults to healing if none active)
        /// </summary>
        private int GetPetTimeoutSetting() {
            if (HealingEnabled.Value) return HealingPetTimeoutSeconds.Value;
            if (StaminaEnabled.Value) return StaminaPetTimeoutSeconds.Value;
            return HealingPetTimeoutSeconds.Value; // Default to healing
        }
        #endregion

        public override void Init() {
            if (UB.WorldName != "InfiniteLeaftide" && !UB.Plugin.ForceLeaftideFeatures.Value) return;
            base.Init();

            Logger.Debug("HealingBuddy: Initializing...");

            // Hook up the main enable/disable functionality
            Enabled.Changed += Enabled_Changed;

            try {
                // Initialize UI controls - only if LeaftideView exists
                if (UB.LeaftideView != null && UB.LeaftideView.view != null) {
                    try { UIPetsTypeSelector = (HudCombo)UB.LeaftideView.view["PetsTypeSelector"]; } catch { UIPetsTypeSelector = null; }
                    try { UIPetsEnabled = (HudCheckBox)UB.LeaftideView.view["PetsEnabled"]; } catch { UIPetsEnabled = null; }
                    try { UIPetsActionButton = (HudButton)UB.LeaftideView.view["PetsActionButton"]; } catch { UIPetsActionButton = null; }
                    try { UIPetsTestButton = (HudButton)UB.LeaftideView.view["PetsTestButton"]; } catch { UIPetsTestButton = null; }
                    try { UIPetsPetSelector = (HudCombo)UB.LeaftideView.view["PetsPetSelector"]; } catch { UIPetsPetSelector = null; }
                    try { UIPetsAddSelectedPet = (HudButton)UB.LeaftideView.view["PetsAddSelectedPet"]; } catch { UIPetsAddSelectedPet = null; }
                    try { UIPetsRemovePet = (HudButton)UB.LeaftideView.view["PetsRemovePet"]; } catch { UIPetsRemovePet = null; }
                    try { UIPetsStatus = (HudStaticText)UB.LeaftideView.view["PetsStatus"]; } catch { UIPetsStatus = null; }
                    try { UIPetsThreshold = (HudTextBox)UB.LeaftideView.view["PetsThreshold"]; } catch { UIPetsThreshold = null; }
                    try { UIPetsCooldown = (HudTextBox)UB.LeaftideView.view["PetsCooldown"]; } catch { UIPetsCooldown = null; }
                    try { UIPetsPetTimeout = (HudTextBox)UB.LeaftideView.view["PetsPetTimeout"]; } catch { UIPetsPetTimeout = null; }
                    try { UIPetsPetRange = (HudTextBox)UB.LeaftideView.view["PetsPetRange"]; } catch { UIPetsPetRange = null; }
                    try { UIPetsAutoDespawn = (HudCheckBox)UB.LeaftideView.view["PetsAutoDespawn"]; } catch { UIPetsAutoDespawn = null; }
                    try { UIPetsDespawnButton = (HudButton)UB.LeaftideView.view["PetsDespawnButton"]; } catch { UIPetsDespawnButton = null; }
                    try { UIPetsThresholdLabel = (HudStaticText)UB.LeaftideView.view["PetsThresholdLabel"]; } catch { UIPetsThresholdLabel = null; }
                    try { UIPetsSettingsRow1 = (HudFixedLayout)UB.LeaftideView.view["PetsSettingsRow1"]; } catch { UIPetsSettingsRow1 = null; }
                    try { UIPetsSettingsRow2 = (HudFixedLayout)UB.LeaftideView.view["PetsSettingsRow2"]; } catch { UIPetsSettingsRow2 = null; }
                    try { UIPetsSettingsRow3 = (HudFixedLayout)UB.LeaftideView.view["PetsSettingsRow3"]; } catch { UIPetsSettingsRow3 = null; }
                    
                    Logger.Debug($"Pets: UI Controls initialized - TypeSelector: {UIPetsTypeSelector != null}, Enabled: {UIPetsEnabled != null}, PetSelector: {UIPetsPetSelector != null}");
                    
                    // Initialize pet type selector dropdown
                    InitializePetTypeSelector();
                    
                    // Initialize pet selector dropdown
                    UpdatePetSelector();
                } else {
                    Logger.Debug("Pets: LeaftideView not available - UI controls disabled");
                }

                // Wire up event handlers for new Pets UI (only if not already wired)
                if (UIPetsAddSelectedPet != null) {
                    // Unsubscribe first to prevent duplicate handlers
                    UIPetsAddSelectedPet.Hit -= UIPetsAddSelectedPet_Hit;
                    UIPetsAddSelectedPet.Hit += UIPetsAddSelectedPet_Hit;
                    Logger.Debug("[Pets] Add Selected Pet button wired up successfully");
                } else {
                    Logger.Debug("[Pets] WARNING: UIPetsAddSelectedPet control not found in UI");
                }
                
                if (UIPetsRemovePet != null) {
                    UIPetsRemovePet.Hit -= UIPetsRemovePet_Hit;
                    UIPetsRemovePet.Hit += UIPetsRemovePet_Hit;
                }
                
                if (UIPetsTypeSelector != null) {
                    UIPetsTypeSelector.Change -= UIPetsTypeSelector_Change;
                    UIPetsTypeSelector.Change += UIPetsTypeSelector_Change;
                }
                
                if (UIPetsPetSelector != null) {
                    UIPetsPetSelector.Change -= UIPetsPetSelector_Change;
                    UIPetsPetSelector.Change += UIPetsPetSelector_Change;
                }
                
                if (UIPetsEnabled != null) {
                    UIPetsEnabled.Change -= UIPetsEnabled_Change;
                    UIPetsEnabled.Change += UIPetsEnabled_Change;
                }
                
                if (UIPetsActionButton != null) {
                    UIPetsActionButton.Hit -= UIPetsActionButton_Hit;
                    UIPetsActionButton.Hit += UIPetsActionButton_Hit;
                    Logger.Debug("[Pets] Action button wired up successfully");
                } else {
                    Logger.Debug("[Pets] WARNING: UIPetsActionButton control not found in UI");
                }
                
                if (UIPetsTestButton != null) {
                    UIPetsTestButton.Hit -= UIPetsTestButton_Hit;
                    UIPetsTestButton.Hit += UIPetsTestButton_Hit;
                    Logger.Debug("[Pets] Test button wired up successfully");
                } else {
                    Logger.Debug("[Pets] WARNING: UIPetsTestButton control not found in UI");
                }
                
                // Wire up text box LostFocus events to save settings (LostFocus is more reliable than Change)
                if (UIPetsThreshold != null) {
                    UIPetsThreshold.LostFocus -= UIPetsThreshold_LostFocus;
                    UIPetsThreshold.LostFocus += UIPetsThreshold_LostFocus;
                }
                
                if (UIPetsCooldown != null) {
                    UIPetsCooldown.LostFocus -= UIPetsCooldown_LostFocus;
                    UIPetsCooldown.LostFocus += UIPetsCooldown_LostFocus;
                }
                
                if (UIPetsPetTimeout != null) {
                    UIPetsPetTimeout.LostFocus -= UIPetsPetTimeout_LostFocus;
                    UIPetsPetTimeout.LostFocus += UIPetsPetTimeout_LostFocus;
                }
                
                if (UIPetsPetRange != null) {
                    UIPetsPetRange.LostFocus -= UIPetsPetRange_LostFocus;
                    UIPetsPetRange.LostFocus += UIPetsPetRange_LostFocus;
                }
                
                if (UIPetsAutoDespawn != null) {
                    UIPetsAutoDespawn.Change -= UIPetsAutoDespawn_Change;
                    UIPetsAutoDespawn.Change += UIPetsAutoDespawn_Change;
                }
                
                if (UIPetsDespawnButton != null) {
                    UIPetsDespawnButton.Hit -= UIPetsDespawnButton_Hit;
                    UIPetsDespawnButton.Hit += UIPetsDespawnButton_Hit;
                    Logger.Debug("[Pets] Despawn button wired up successfully");
                } else {
                    Logger.Debug("[Pets] WARNING: UIPetsDespawnButton control not found in UI");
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
            UB.Core.WorldFilter.CreateObject += WorldFilter_CreateObject;
            UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;

            // Test event registration
            Logger.Debug("HealingBuddy: Chat event handlers registered");

            // Update UI and visibility based on enabled state
            UpdateToolVisibility();
            UpdateUI();

            // Start timer if tool is already enabled (handles script restart while in-game)
            if (Enabled.Value) {
                healMonitorTimer.Start();
            }

            // Reset state on startup
            CheckPetStatusOnStart();

            Logger.Debug("HealingBuddy: Initialization complete");
        }



        private void Enabled_Changed(object sender, SettingChangedEventArgs e) {
            Logger.Debug($"HealingBuddy: Enabled changed to {Enabled.Value}");
            UpdateToolVisibility();
            if (Enabled.Value) {
                // Start monitoring when enabled
                healMonitorTimer.Start();
                Logger.Debug("HealingBuddy enabled");
            }
            else {
                // Stop monitoring when disabled
                healMonitorTimer.Stop();
                Logger.Debug("HealingBuddy disabled");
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

        private DateTime lastCosmeticPetCheck = DateTime.MinValue;
        private const int COSMETIC_PET_CHECK_INTERVAL_SECONDS = 5; // Check every 5 seconds for cosmetic pets

        private void HealMonitorTimer_Tick(object sender, EventArgs e) {
            try {
                // Check for healing pets
                if (HealingEnabled.Value) {
                    CheckForAutoHeal();
                }
                
                // Check for cosmetic pets - keep them out permanently
                // Use a longer interval (5 seconds) since cosmetic pets should stay out and rarely despawn
                if (CosmeticKeepOut.Value) {
                    var timeSinceLastCheck = (DateTime.Now - lastCosmeticPetCheck).TotalSeconds;
                    if (timeSinceLastCheck >= COSMETIC_PET_CHECK_INTERVAL_SECONDS) {
                        CheckForCosmeticPet();
                        lastCosmeticPetCheck = DateTime.Now;
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Error in HealMonitorTimer_Tick: {ex.Message}");
            }
        }
        
        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            try {
                // Auto-summon cosmetic pet on login if enabled
                if (CosmeticKeepOut.Value) {
                    System.Threading.Thread.Sleep(2000); // Wait 2 seconds for character to fully load
                    CheckForCosmeticPet();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CharacterFilter_StatusMessage(object sender, StatusMessageEventArgs e) {
            try {
                // Monitor for healing messages from pets (generic - works for any pet)
                var message = e.Text.ToLower();

                // Generic healing message detection - works for any pet that casts Heal Other
                // Format variations:
                // "... casts Incantation of Heal Other and restores X points of your health."
                // "... casts Heal Other VI and restores X points of your health."
                bool isHealMessage = (message.Contains("casts") && 
                                     (message.Contains("heal other") || message.Contains("incantation of heal other")) &&
                                   message.Contains("restores") && 
                                     message.Contains("points of your health"));
                
                if (isHealMessage) {
                    ProcessHealMessage();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ChatBoxMessage_Handler(object sender, ChatTextInterceptEventArgs e) {
            try {
                // Monitor for healing messages from pets (generic - works for any pet)
                var message = e.Text.ToLower();

                // Generic healing message detection - works for any pet that casts Heal Other
                // Format variations:
                // "... casts Incantation of Heal Other and restores X points of your health."
                // "... casts Heal Other VI and restores X points of your health."
                bool isHealMessage = (message.Contains("casts") && 
                                     (message.Contains("heal other") || message.Contains("incantation of heal other")) &&
                                   message.Contains("restores") && 
                                     message.Contains("points of your health"));
                
                if (isHealMessage) {
                    Logger.WriteToChat($"[Pets] Heal detected: {e.Text}");
                    ProcessHealMessage();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void ProcessHealMessage() {
            try {
                // Prevent duplicate processing - both StatusMessage and ChatBoxMessage can fire for the same heal
                var timeSinceLastProcessed = (DateTime.Now - lastHealProcessedTime).TotalSeconds;
                if (timeSinceLastProcessed < 0.5) {
                    // Already processed this heal recently (within 0.5 seconds), skip
                    return;
                }
                
                lastHealProcessedTime = DateTime.Now;

                    // Mark that healing is completed
                    healInProgress = false;
                    lastHealTime = DateTime.Now;

                // Cosmetic pets should never despawn - they stay out permanently
                if (CosmeticKeepOut.Value) {
                    petIsOut = true;
                    healAttemptCount = 0;
                    UpdateStatusText("Cosmetic pet active");
                }
                    // If auto-despawn is enabled, schedule despawn and respawn
                else if (GetAutoDespawnSetting()) {
                        SchedulePetDespawnAndRespawn();
                    }
                    else {
                        // Just mark the pet as out and reset heal progress
                        petIsOut = true;
                        healAttemptCount = 0;
                    }

                if (!CosmeticKeepOut.Value) {
                    UpdateStatusText("Healing completed!");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void SchedulePetDespawnAndRespawn() {
            try {
                // Cancel any existing despawn timer
                if (activeDespawnTimer != null) {
                    activeDespawnTimer.Stop();
                    activeDespawnTimer.Dispose();
                    activeDespawnTimer = null;
                }
                
                // Schedule despawn after a short delay
                activeDespawnTimer = new Timer();
                activeDespawnTimer.Interval = 1000; // 1 second delay
                activeDespawnTimer.Tick += (s, e) => {
                    activeDespawnTimer.Stop();
                    activeDespawnTimer.Dispose();
                    activeDespawnTimer = null;
                    DespawnPet();
                };
                activeDespawnTimer.Start();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"[Pets] Error in SchedulePetDespawnAndRespawn: {ex.Message}");
            }
        }

        private void DespawnPet() {
            try {
                // Find the active pet based on current pet type
                WorldObject petItem = null;
                string activeType = ActivePetType.Value;
                
                if (activeType.ToLower() == "cosmetic") {
                    petItem = FindCosmeticPet();
                } else if (activeType.ToLower() == "healing") {
                    petItem = FindHealingPet();
                } else if (activeType.ToLower() == "stamina") {
                    // TODO: Implement FindStaminaPet when stamina pets are implemented
                    Logger.WriteToChat("[Pets] Stamina pet despawn not yet implemented");
                    return;
                } else {
                    // Fallback to healing pet for backward compatibility
                    petItem = FindHealingPet();
                }
                
                if (petItem != null) {
                    Logger.WriteToChat($"[Pets] Despawning pet: {petItem.Name}");
                    UB.Core.Actions.UseItem(petItem.Id, 0);
                    petIsOut = false;
                    spawnedPetId = null; // Clear tracked spawned pet
                    trackingPetSpawn = false;
                    petUseTime = null;
                    
                    // Cancel any existing respawn timer
                    if (activeRespawnTimer != null) {
                        activeRespawnTimer.Stop();
                        activeRespawnTimer.Dispose();
                        activeRespawnTimer = null;
                    }

                    // Only schedule respawn for healing/stamina pets, not cosmetic
                    if (activeType.ToLower() != "cosmetic") {
                        // Schedule respawn after delay
                        activeRespawnTimer = new Timer();
                        activeRespawnTimer.Interval = RespawnDelaySeconds.Value * 1000;
                        activeRespawnTimer.Tick += (s, e) => {
                            activeRespawnTimer.Stop();
                            activeRespawnTimer.Dispose();
                            activeRespawnTimer = null;
                            RespawnPet();
                        };
                        activeRespawnTimer.Start();
                    }
                }
                else {
                    Logger.WriteToChat("[Pets] Could not find pet for despawn - resetting state");
                    // Could not find pet for despawn
                    // Reset state even if we can't despawn
                    petIsOut = false;
                    healInProgress = false;
                    healAttemptCount = 0;
                    spawnedPetId = null; // Clear tracked spawned pet
                    trackingPetSpawn = false;
                    petUseTime = null;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"[Pets] Error in DespawnPet: {ex.Message}");
            }
        }

        private void RespawnPet() {
            try {
                // Prevent multiple simultaneous respawn attempts
                if (trackingPetSpawn || petIsOut) {
                    return; // Already spawning or pet is out
                }
                
                // Check if we actually need healing before respawning
                var currentHealth = GetCurrentHealthPercent();
                if (currentHealth >= HealthThresholdPercent.Value) {
                    // Health is above threshold, don't respawn pet - clear the timer so it doesn't keep trying
                    if (activeRespawnTimer != null) {
                        activeRespawnTimer.Stop();
                        activeRespawnTimer.Dispose();
                        activeRespawnTimer = null;
                    }
                    petIsOut = false;
                    healInProgress = false;
                    healAttemptCount = 0;
                    return;
                }
                
                // Find and use pet to spawn it
                var petItem = FindHealingPet();
                if (petItem != null) {
                    Logger.WriteToChat($"[Pets] Respawning pet: {petItem.Name}");
                    // Start tracking for spawned pet BEFORE UseItem
                    trackingPetSpawn = true;
                    petUseTime = DateTime.Now;
                    spawnedPetId = null; // Clear previous spawn
                    
                    UB.Core.Actions.UseItem(petItem.Id, 0);
                    petIsOut = true;
                    healInProgress = false; // Don't mark as in progress - let CheckForAutoHeal handle it
                    healAttemptCount = 0;
                    petSpawnTime = DateTime.Now; // Track when pet was spawned
                }
                else {
                    Logger.WriteToChat("[Pets] Could not find pet for respawn - resetting state");
                    // Could not find pet for respawn
                    // Reset state even if we can't respawn
                    petIsOut = false;
                    healInProgress = false;
                    healAttemptCount = 0;
                    spawnedPetId = null;
                    trackingPetSpawn = false;
                    petUseTime = null;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"[Pets] Error in RespawnPet: {ex.Message}");
            }
        }

        private void ForcePetDespawn() {
            try {
                if (UB.Plugin.Debug) {
                    Logger.Debug("Force despawning pet due to timeout");
                }
                
                // Find and use Dule in a Box to despawn the pet
                var duleBox = FindHealingPet();
                if (duleBox != null) {
                    UB.Core.Actions.UseItem(duleBox.Id, 0);
                    petIsOut = false;
                    healInProgress = false;
                    healAttemptCount = 0;
                    petSpawnTime = DateTime.MinValue;
                    spawnedPetId = null; // Clear tracked spawned pet
                    trackingPetSpawn = false;
                    petUseTime = null;
                    
                    // Pet force despawned due to timeout
                    
                    UpdateStatusText("Pet auto-put away (timeout)");
                }
                else {
                    // Could not find pet for force despawn
                    // Reset state even if we can't despawn
                    petIsOut = false;
                    healInProgress = false;
                    healAttemptCount = 0;
                    petSpawnTime = DateTime.MinValue;
                    spawnedPetId = null; // Clear tracked spawned pet
                    trackingPetSpawn = false;
                    petUseTime = null;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CheckForAutoHeal() {
            if (UB.Plugin.Debug) {
                Logger.Debug($"CheckForAutoHeal - HealInProgress: {healInProgress}, PetOut: {petIsOut}, AutoDespawn: {GetAutoDespawnSetting()}");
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
                    return; // Still waiting, no need to log
                }
            }

            // Don't heal if we're already healing or if pet is out and we're waiting for heal
            if (healInProgress || (petIsOut && !GetAutoDespawnSetting())) {
                return; // Normal state, no need to log
            }

            // Check cooldown
            var cooldownRemaining = HealCooldownSeconds.Value - (DateTime.Now - lastHealTime).TotalSeconds;
            if (cooldownRemaining > 0) {
                return; // Normal cooldown, no need to log
            }

            // Check if we're busy (casting spells, etc.) - but allow in combat
            if (IsCharacterBusy()) {
                return; // Normal busy state, no need to log
            }

            // Check health threshold - FIXED: Only heal when health is BELOW threshold
            var currentHealth = GetCurrentHealthPercent();
            var currentHealthPoints = GetCurrentHealthRaw();
            var maxHealthPoints = GetMaxHealthRaw();
            
            // FIXED: Only heal when health is BELOW threshold (not above or equal)
            if (currentHealth >= HealthThresholdPercent.Value) {
                return; // Health above threshold, normal state, no need to log
            }

            // Check minimum health points to prevent spam
            if (currentHealthPoints < MinHealthPoints.Value) {
                return;
            }

            // All checks passed, attempt to heal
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

        private void AttemptHeal(bool manual, bool bypassThreshold = false) {
            try {
                // Check health threshold - skip if bypassThreshold is true
                if (!bypassThreshold) {
                var currentHealth = GetCurrentHealthPercent();
                if (currentHealth >= HealthThresholdPercent.Value) {
                    UpdateStatusText($"Health too high ({currentHealth}%)");
                    return;
                    }
                }
                
                // Check if pet is already out (for auto-heal only, manual/test can override)
                if (petIsOut && !manual) {
                    UpdateStatusText("Pet already out, waiting for heal");
                    return;
                }
                
                // For manual/test: if pet is already out and heal is in progress, skip to avoid spam
                if (petIsOut && manual && healInProgress) {
                    UpdateStatusText("Pet already out, heal in progress");
                    return;
                }

                if (!manual && (DateTime.Now - lastHealTime).TotalSeconds < HealCooldownSeconds.Value) {
                    UpdateStatusText("Heal on cooldown");
                    return;
                }

                // Find healing pet in inventory
                var healingPet = FindHealingPet();
                if (healingPet == null) {
                    var petDisplayName = PetWeenieId.Value != 0 ? PetName.Value : (string.IsNullOrEmpty(PetType.Value) ? "pet" : PetType.Value);
                    UpdateStatusText($"No {petDisplayName} pet found");
                    Logger.WriteToChat($"Heal failed: No {petDisplayName} pet found in inventory");
                    healAttemptCount = 0;
                    return;
                }

                // Track attempt timing
                lastPetActionTime = DateTime.Now;
                healAttemptCount++;

                // Start tracking for spawned pet
                trackingPetSpawn = true;
                petUseTime = DateTime.Now;
                spawnedPetId = null; // Clear previous spawn
                
                // Use the healing pet
                UB.Core.Actions.UseItem(healingPet.Id, 0);
                
                lastPetActionTime = DateTime.Now;
                waitingForPetResponse = true;
                
                // Set pet as out and start monitoring for response
                petIsOut = true;
                healInProgress = true;
                petSpawnTime = DateTime.Now; // Track when pet was spawned
                
                var petDisplayName2 = PetWeenieId.Value != 0 ? PetName.Value : (string.IsNullOrEmpty(PetType.Value) ? "Pet" : PetType.Value);
                UpdateStatusText($"{petDisplayName2} summoned! (Attempt {healAttemptCount})");
                if (manual) {
                    Logger.WriteToChat($"Manual {petDisplayName2} summon - Attempt {healAttemptCount}");
                }
                else if (!UB.Leaftide.SuppressAutoMessages.Value) {
                    Logger.Debug($"Auto-heal triggered at {GetCurrentHealthPercent()}% health - Attempt {healAttemptCount}");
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
                            var petDisplayName = PetWeenieId.Value != 0 ? PetName.Value : (string.IsNullOrEmpty(PetType.Value) ? "pet" : PetType.Value);
                            Logger.Debug($"Heal failed after {MAX_HEAL_RETRIES} attempts. Check your {petDisplayName} pet.");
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

        private void UIPetsAddSelectedPet_Hit(object sender, EventArgs e) {
            Logger.Debug("[Pets] Add Selected Pet button clicked");
            RegisterSelectedPet();
        }
        
        private void UIPetsRemovePet_Hit(object sender, EventArgs e) {
            RemoveSelectedPet();
        }
        
        private void UIPetsTypeSelector_Change(object sender, EventArgs e) {
            OnPetTypeChanged();
        }
        
        private void UIPetsPetSelector_Change(object sender, EventArgs e) {
            OnPetSelected();
        }
        
        private void UIPetsEnabled_Change(object sender, EventArgs e) {
            OnEnabledChanged();
        }
        
        private void UIPetsActionButton_Hit(object sender, EventArgs e) {
            OnActionButtonClicked();
        }
        
        private void UIPetsTestButton_Hit(object sender, EventArgs e) {
            // Test button: spawn pet if not out, despawn if out (for testing auto-despawn)
            if (petIsOut) {
                // Pet is out - despawn it (this will test auto-despawn if enabled)
                DespawnPet();
            } else {
                // Pet not out - spawn it with threshold bypass
                AttemptHeal(true, bypassThreshold: true);
            }
        }
        
        private void UIPetsDespawnButton_Hit(object sender, EventArgs e) {
            try {
                // Despawn button is only visible for cosmetic pets
                // Check if pet is actually out before despawning
                if (petIsOut) {
                    DespawnPet();
                } else {
                    Logger.WriteToChat("[Pets] No pet is currently out.");
                    UpdateStatusText("No pet out");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"[Pets] Error in despawn button: {ex.Message}");
            }
        }
        
        private void UIPetsThreshold_LostFocus(object sender, EventArgs e) {
            try {
                if (UIPetsThreshold == null) return;
                
                string petType = GetActivePetType();
                if (int.TryParse(UIPetsThreshold.Text, out int value)) {
                    // Clamp values to reasonable ranges
                    value = Math.Max(1, Math.Min(100, value)); // 1-100%
                    if (petType.ToLower() == "healing") {
                        HealthThresholdPercent.Value = value;
                        UIPetsThreshold.Text = value.ToString(); // Update UI in case value was clamped
                    } else if (petType.ToLower() == "stamina") {
                        StaminaThresholdPercent.Value = value;
                        UIPetsThreshold.Text = value.ToString();
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UIPetsCooldown_LostFocus(object sender, EventArgs e) {
            try {
                if (UIPetsCooldown == null) return;
                
                string petType = GetActivePetType();
                if (int.TryParse(UIPetsCooldown.Text, out int value)) {
                    // Clamp values to reasonable ranges
                    value = Math.Max(1, Math.Min(300, value)); // 1-300 seconds
                    if (petType.ToLower() == "healing") {
                        HealCooldownSeconds.Value = value;
                        UIPetsCooldown.Text = value.ToString();
                    } else if (petType.ToLower() == "stamina") {
                        StaminaCooldownSeconds.Value = value;
                        UIPetsCooldown.Text = value.ToString();
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UIPetsPetTimeout_LostFocus(object sender, EventArgs e) {
            try {
                if (UIPetsPetTimeout == null) return;
                
                string petType = GetActivePetType();
                if (int.TryParse(UIPetsPetTimeout.Text, out int value)) {
                    // Clamp values to reasonable ranges
                    value = Math.Max(5, Math.Min(300, value)); // 5-300 seconds
                    if (petType.ToLower() == "healing") {
                        HealingPetTimeoutSeconds.Value = value;
                        UIPetsPetTimeout.Text = value.ToString();
                    } else if (petType.ToLower() == "stamina") {
                        StaminaPetTimeoutSeconds.Value = value;
                        UIPetsPetTimeout.Text = value.ToString();
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UIPetsPetRange_LostFocus(object sender, EventArgs e) {
            try {
                if (UIPetsPetRange == null) return;
                
                if (int.TryParse(UIPetsPetRange.Text, out int value)) {
                    // Clamp values to reasonable ranges
                    value = Math.Max(10, Math.Min(200, value)); // 10-200 units
                    PetDetectionRange.Value = value;
                    UIPetsPetRange.Text = value.ToString();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UIPetsAutoDespawn_Change(object sender, EventArgs e) {
            try {
                if (UIPetsAutoDespawn == null) return;
                
                string petType = GetActivePetType();
                if (petType.ToLower() == "healing") {
                    AutoDespawnHealingPet.Value = UIPetsAutoDespawn.Checked;
                } else if (petType.ToLower() == "stamina") {
                    AutoDespawnStaminaPet.Value = UIPetsAutoDespawn.Checked;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private string GetActivePetType() {
            if (UIPetsTypeSelector == null || UIPetsTypeSelector.Current < 0) {
                return "healing"; // Default
            }
            var selectedType = UIPetsTypeSelector[UIPetsTypeSelector.Current] as HudStaticText;
            return selectedType?.Text.ToLower() ?? "healing";
        }
        
        private void OnActionButtonClicked() {
            try {
                if (UIPetsTypeSelector == null) return;
                
                string petType = "healing";
                if (UIPetsTypeSelector.Current >= 0) {
                    var selectedType = UIPetsTypeSelector[UIPetsTypeSelector.Current] as HudStaticText;
                    if (selectedType != null) {
                        petType = selectedType.Text.ToLower();
                    }
                }
                
                switch (petType) {
                    case "healing":
                        if (petIsOut) {
                            DespawnPet();
                        } else {
                            AttemptHeal(true); // Manual heal
                        }
                        break;
                    case "stamina":
                        // TODO: Implement stamina pet summon/despawn
                        Logger.WriteToChat("Stamina pet action not yet implemented");
                        break;
                    case "cosmetic":
                        if (petIsOut) {
                            DespawnPet();
                        } else {
                            RespawnPet();
                        }
                        break;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void RegisterSelectedPet() {
            try {
                Logger.Debug("[Pets] RegisterSelectedPet called");
                int selectedId = UB.Core.Actions.CurrentSelection;
                Logger.Debug($"[Pets] Current selection: {selectedId}");
                if (selectedId == 0) {
                    Logger.WriteToChat("No item selected. Please select a pet item from your inventory.");
                    return;
                }

                var selectedItem = UB.Core.WorldFilter[selectedId];
                if (selectedItem == null) {
                    Logger.WriteToChat("Selected item not found.");
                    return;
                }

                // Check if item is in inventory
                var inventory = UB.Core.WorldFilter.GetInventory();
                if (!inventory.Any(item => item.Id == selectedId)) {
                    Logger.WriteToChat("Selected item must be in your inventory.");
                    return;
                }

                // Get the currently selected pet type from the UI (default to healing)
                string petType = "healing";
                if (UIPetsTypeSelector != null && UIPetsTypeSelector.Current >= 0) {
                    var selectedType = UIPetsTypeSelector[UIPetsTypeSelector.Current] as HudStaticText;
                    if (selectedType != null) {
                        petType = selectedType.Text.ToLower();
                    }
                }

                // Add pet to the appropriate list using the new pet management system
                int weenieId = selectedItem.Type;
                string petName = selectedItem.Name ?? "[Unknown]";
                AddPet(petType, weenieId, petName);
                
                // Also update backward compatibility settings for healing pets
                if (petType == "healing") {
                    PetWeenieId.Value = weenieId;
                    PetName.Value = petName;
                    // Try to infer PetType for backward compatibility
                    var itemNameLower = petName.ToLower();
                    if (itemNameLower.Contains("dule")) {
                        PetType.Value = "dule";
                    } else if (itemNameLower.Contains("healing") && itemNameLower.Contains("buddy")) {
                        PetType.Value = "healingbuddy";
                    }
                }
                
                Logger.WriteToChat($"Pet registered: {petName} (Weenie ID: {weenieId}) for {petType} type");
                
                // Refresh pet selector dropdown to show the new pet
                UpdatePetSelector();
                UpdateUI();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat("Error registering pet.");
            }
        }

        private void CheckForCosmeticPet() {
            try {
                // Check if cosmetic pet is out (this will do proper name-based checking)
                if (IsPetActuallyOut()) {
                    return; // Pet is already out
                }
                
                // Find and summon cosmetic pet
                var petItem = FindCosmeticPet();
                if (petItem != null) {
                    trackingPetSpawn = true;
                    petUseTime = DateTime.Now;
                    spawnedPetId = null;
                    
                    UB.Core.Actions.UseItem(petItem.Id, 0);
                    // DON'T set petIsOut = true here - wait for WorldFilter_CreateObject to confirm
                    petSpawnTime = DateTime.Now;
                } else {
                    petIsOut = false; // Ensure state is correct
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private WorldObject FindCosmeticPet() {
            try {
                // Get active cosmetic pet
                var (weenieId, name) = GetActivePet("cosmetic");
                if (weenieId != 0) {
                    var inventory = UB.Core.WorldFilter.GetInventory();
                    
                    foreach (var item in inventory) {
                        if (item.Type == weenieId) {
                            Logger.Debug($"Found cosmetic pet: {item.Name} (ID: {item.Id}, Type: {item.Type})");
                            return item;
                        }
                    }
                    
                    Logger.Debug($"Active cosmetic pet '{name}' (Weenie ID: {weenieId}) not found in inventory");
                    return null;
                }
                
                return null;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return null;
            }
        }

        private WorldObject FindHealingPet() {
            try {
                // First try new pet system - get active healing pet
                var (weenieId, name) = GetActivePet("healing");
                if (weenieId != 0) {
                    if (UB.Plugin.Debug) {
                        Logger.Debug($"Searching inventory for active healing pet with Weenie ID: {weenieId}...");
                    }
                    var inventory = UB.Core.WorldFilter.GetInventory();
                    
                    foreach (var item in inventory) {
                        if (item.Type == weenieId) {
                            if (UB.Plugin.Debug) {
                                Logger.Debug($"Found active healing pet: {item.Name} (ID: {item.Id}, Type: {item.Type})");
                            }
                            return item;
                        }
                    }
                    
                    Logger.WriteToChat($"[Pets] Active healing pet '{name}' (Weenie ID: {weenieId}) not found in inventory");
                    Logger.Debug($"Active healing pet (Weenie ID: {weenieId}, Name: {name}) not found in inventory.");
                    return null;
                }
                
                // Fallback to old system for backward compatibility
                if (PetWeenieId.Value != 0) {
                    var inventory = UB.Core.WorldFilter.GetInventory();
                    
                    foreach (var item in inventory) {
                        if (item.Type == PetWeenieId.Value) {
                            return item;
                        }
                    }
                    
                    // Pet not found - might have been consumed/destroyed
                    Logger.WriteToChat($"Registered pet '{PetName.Value}' not found in inventory. Please re-register.");
                    // Clear registration
                    PetWeenieId.Value = 0;
                    PetName.Value = "[None]";
                    UpdateUI();
                    return null;
                }
                
                // Fallback: Use name matching for backward compatibility
                var petType = PetType.Value.ToLower();
                if (!string.IsNullOrEmpty(petType)) {
                var inventory = UB.Core.WorldFilter.GetInventory();
                
                foreach (var item in inventory) {
                    var itemName = item.Name?.ToLower() ?? "";

                    if (petType == "dule") {
                        if (itemName.Contains("dule") && itemName.Contains("box")) {
                            return item;
                        }
                    } else if (petType == "healingbuddy") {
                        if (itemName.Contains("healing") && itemName.Contains("buddy")) {
                            return item;
                            }
                        }
                    }
                }

                // No pet found
                return null;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Exception in FindHealingPet: {ex.Message}");
                return null;
            }
        }

        private void WorldFilter_CreateObject(object sender, CreateObjectEventArgs e) {
            try {
                // Only track if we're waiting for a pet spawn
                if (!trackingPetSpawn || !petUseTime.HasValue) {
                    return;
                }

                // Check if this object appeared within 5 seconds of using the pet
                var timeSinceUse = (DateTime.Now - petUseTime.Value).TotalSeconds;
                if (timeSinceUse > 5.0) {
                    // Timeout - stop tracking
                    trackingPetSpawn = false;
                    petUseTime = null;
                    return;
                }

                var obj = e.New;
                if (obj == null || string.IsNullOrEmpty(obj.Name)) {
                    return;
                }

                // Check by name pattern only - no ObjectClass restriction
                var characterName = UB.Core.CharacterFilter.Name;
                if (string.IsNullOrEmpty(characterName)) {
                    return;
                }
                
                var objName = obj.Name;
                // Use PhysicsObject.GetDistance (same as Util.FindLandscapeObjectByName)
                var distance = PhysicsObject.GetDistance(obj.Id);
                
                if (distance <= PetDetectionRange.Value) {
                    // Pattern: "<CharacterName>'s Pet <PetName>" or "<CharacterName>'s <PetName>"
                    if (objName.Contains(characterName + "'s Pet", StringComparison.OrdinalIgnoreCase) ||
                        objName.Contains(characterName + "'s", StringComparison.OrdinalIgnoreCase)) {
                        // This is our spawned pet
                        spawnedPetId = obj.Id;
                        trackingPetSpawn = false;
                        petUseTime = null;
                        petIsOut = true; // Confirm pet is out
                        
                        Logger.WriteToChat($"[Pets] Pet spawned: {obj.Name}");
                            if (UB.Plugin.Debug) {
                            Logger.Debug($"Tracked spawned pet: {obj.Name} (ID: {obj.Id}) at distance {distance:F1}");
                        }
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"[Pets] Error in WorldFilter_CreateObject: {ex.Message}");
            }
        }

        private bool IsPetActuallyOut() {
            try {
                var characterName = UB.Core.CharacterFilter.Name;
                if (string.IsNullOrEmpty(characterName)) {
                    return false;
                }
                
                // Primary method: Use tracked spawned pet ID
                if (spawnedPetId.HasValue) {
                    var pet = UB.Core.WorldFilter[spawnedPetId.Value];
                    if (pet != null) {
                        var petName = pet.Name ?? "";
                        // Use PhysicsObject.GetDistance (same as Util.FindLandscapeObjectByName)
                        var distance = PhysicsObject.GetDistance(pet.Id);
                        
                        // Validate it's still our pet by name
                        if ((petName.Contains(characterName + "'s Pet", StringComparison.OrdinalIgnoreCase) ||
                             petName.Contains(characterName + "'s", StringComparison.OrdinalIgnoreCase)) &&
                            distance <= PetDetectionRange.Value) {
                            return true;
                        } else {
                            // Pet name doesn't match or out of range - clear tracking
                            spawnedPetId = null;
                        }
                    } else {
                        // Pet no longer exists - clear tracking
                        spawnedPetId = null;
                    }
                }
                
                // Secondary method: Use existing Util function to find pet by name pattern
                // Pattern "CharacterName's" will match both "CharacterName's Pet X" and "CharacterName's X"
                var foundPet = Util.FindLandscapeObjectByName(characterName + "'s", partial: true);
                
                if (foundPet != null) {
                    // Verify it's within range
                    var distance = PhysicsObject.GetDistance(foundPet.Id);
                    if (distance <= PetDetectionRange.Value) {
                        // Found our pet - track it
                        if (!spawnedPetId.HasValue) {
                            spawnedPetId = foundPet.Id;
                        }
                        petIsOut = true; // Sync state
                        return true;
                    }
                }
                
                // No pet found - clear optimistic state
                if (petIsOut && !spawnedPetId.HasValue) {
                    petIsOut = false;
                }
                
                return false;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return false;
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
                if (!Enabled.Value) {
                    return;
                }

                var actualPetOut = IsPetActuallyOut();
                
                // If our tracked state doesn't match reality, fix it
                if (petIsOut != actualPetOut) {
                    petIsOut = actualPetOut;
                    
                    // If pet is actually out but we thought it wasn't, reset heal progress
                    if (actualPetOut && healInProgress) {
                        healInProgress = false;
                        healAttemptCount = 0;
                        }
                    
                    // If pet is no longer out but we thought it was, clear tracking
                    if (!actualPetOut && spawnedPetId.HasValue) {
                        spawnedPetId = null;
                    }
                }
                
                // Additional debugging: if heal is stuck in progress, force reset after a timeout
                if (healInProgress && !petIsOut) {
                    var timeSinceLastPetAction = (DateTime.Now - lastPetActionTime).TotalSeconds;
                    if (timeSinceLastPetAction > 10) { // 10 second timeout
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
                if (!Enabled.Value || !petIsOut) {
                    return;
                }
                
                // Cosmetic pets should never timeout - they stay out permanently
                if (CosmeticKeepOut.Value) {
                    return;
                }

                // Check if pet has been out too long
                var timeSinceSpawn = (DateTime.Now - petSpawnTime).TotalSeconds;
                var timeoutSetting = GetPetTimeoutSetting();
                if (timeSinceSpawn > timeoutSetting) {
                    // Auto-put away the pet
                    ForcePetDespawn();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Error in PetTimeoutTimer_Tick: {ex.Message}");
            }
        }

        private void InitializePetTypeSelector() {
            try {
                if (UIPetsTypeSelector == null) return;
                
                UIPetsTypeSelector.Clear();
                UIPetsTypeSelector.AddItem("Healing", null);
                UIPetsTypeSelector.AddItem("Stamina", null);
                UIPetsTypeSelector.AddItem("Cosmetic", null);
                
                // Set current selection based on active pet type
                string activeType = ActivePetType.Value;
                if (string.IsNullOrEmpty(activeType)) {
                    UIPetsTypeSelector.Current = 0; // Default to Healing
                } else {
                    switch (activeType.ToLower()) {
                        case "healing": UIPetsTypeSelector.Current = 0; break;
                        case "stamina": UIPetsTypeSelector.Current = 1; break;
                        case "cosmetic": UIPetsTypeSelector.Current = 2; break;
                        default: UIPetsTypeSelector.Current = 0; break;
                    }
                }
                
                // Update UI for the selected type
                OnPetTypeChanged();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UpdatePetSelector() {
            try {
                if (UIPetsPetSelector == null) return;
                
                UIPetsPetSelector.Clear();
                
                // Get current pet type
                string petType = "healing";
                if (UIPetsTypeSelector != null && UIPetsTypeSelector.Current >= 0) {
                    var selectedType = UIPetsTypeSelector[UIPetsTypeSelector.Current] as HudStaticText;
                    if (selectedType != null) {
                        petType = selectedType.Text.ToLower();
                    }
                }
                
                // Get pets for this type
                var petList = GetPetList(petType);
                
                foreach (var petString in petList) {
                    var (weenieId, name) = ParsePetString(petString);
                    if (weenieId != 0 && !string.IsNullOrEmpty(name)) {
                        UIPetsPetSelector.AddItem(name, null);
                    }
                }
                
                // Set current selection to active pet for this type
                int activeIndex = GetActivePetIndex(petType);
                
                // If there are pets but no active index is set, automatically set the first one as active
                if (activeIndex < 0 && petList.Count > 0) {
                    SetActivePetIndex(petType, 0);
                    activeIndex = 0;
                }
                
                if (activeIndex >= 0 && activeIndex < petList.Count) {
                    UIPetsPetSelector.Current = activeIndex;
                } else {
                    UIPetsPetSelector.Current = -1; // No selection
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void OnPetTypeChanged() {
            try {
                if (UIPetsTypeSelector == null) return;
                
                string petType = "healing";
                if (UIPetsTypeSelector.Current >= 0) {
                    var selectedType = UIPetsTypeSelector[UIPetsTypeSelector.Current] as HudStaticText;
                    if (selectedType != null) {
                        petType = selectedType.Text.ToLower();
                    }
                }
                
                // Update pet selector for this type
                UpdatePetSelector();
                
                // Update enabled checkbox and other UI based on type
                UpdateUIForPetType(petType);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void OnPetSelected() {
            try {
                if (UIPetsPetSelector == null || UIPetsTypeSelector == null) return;
                
                string petType = "healing";
                if (UIPetsTypeSelector.Current >= 0) {
                    var selectedType = UIPetsTypeSelector[UIPetsTypeSelector.Current] as HudStaticText;
                    if (selectedType != null) {
                        petType = selectedType.Text.ToLower();
                    }
                }
                
                // Set active pet index
                if (UIPetsPetSelector.Current >= 0) {
                    SetActivePetIndex(petType, UIPetsPetSelector.Current);
                    
                    // Also update ActivePetType if needed
                    if (petType == "cosmetic" && CosmeticKeepOut.Value) {
                        ActivePetType.Value = "Cosmetic";
                    } else if (petType == "healing" && HealingEnabled.Value) {
                        ActivePetType.Value = "Healing";
                    } else if (petType == "stamina" && StaminaEnabled.Value) {
                        ActivePetType.Value = "Stamina";
                    }
                    
                    UpdateStatusText(); // Refresh status after selection
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void OnEnabledChanged() {
            try {
                if (UIPetsEnabled == null || UIPetsTypeSelector == null) return;
                
                string petType = "healing";
                if (UIPetsTypeSelector.Current >= 0) {
                    var selectedType = UIPetsTypeSelector[UIPetsTypeSelector.Current] as HudStaticText;
                    if (selectedType != null) {
                        petType = selectedType.Text.ToLower();
                    }
                }
                
                SetPetTypeEnabled(petType, UIPetsEnabled.Checked);
                UpdateUI();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UpdateUIForPetType(string petType) {
            try {
                // Update enabled checkbox
                if (UIPetsEnabled != null) {
                    UIPetsEnabled.Checked = IsPetTypeEnabled(petType);
                }
                
                // Update threshold label and value based on type
                if (UIPetsThresholdLabel != null) {
                    switch (petType.ToLower()) {
                        case "healing":
                            UIPetsThresholdLabel.Text = "Health Threshold:";
                            if (UIPetsThreshold != null) {
                                UIPetsThreshold.Text = HealthThresholdPercent.Value.ToString();
                            }
                            break;
                        case "stamina":
                            UIPetsThresholdLabel.Text = "Stamina Threshold:";
                            if (UIPetsThreshold != null) {
                                UIPetsThreshold.Text = StaminaThresholdPercent.Value.ToString();
                            }
                            break;
                        case "cosmetic":
                            // Hide threshold for cosmetic pets
                            if (UIPetsSettingsRow1 != null) {
                                UIPetsSettingsRow1.Visible = false;
                            }
                            break;
                    }
                }
                
                // Update cooldown
                if (UIPetsCooldown != null) {
                    if (petType.ToLower() == "healing") {
                        UIPetsCooldown.Text = HealCooldownSeconds.Value.ToString();
                    } else if (petType.ToLower() == "stamina") {
                        UIPetsCooldown.Text = StaminaCooldownSeconds.Value.ToString();
                    }
                }
                
                // Update timeout
                if (UIPetsPetTimeout != null) {
                    if (petType.ToLower() == "healing") {
                        UIPetsPetTimeout.Text = HealingPetTimeoutSeconds.Value.ToString();
                    } else if (petType.ToLower() == "stamina") {
                        UIPetsPetTimeout.Text = StaminaPetTimeoutSeconds.Value.ToString();
                    }
                }
                
                // Update auto-despawn checkbox
                if (UIPetsAutoDespawn != null) {
                    if (petType.ToLower() == "healing") {
                        UIPetsAutoDespawn.Checked = AutoDespawnHealingPet.Value;
                    } else if (petType.ToLower() == "stamina") {
                        UIPetsAutoDespawn.Checked = AutoDespawnStaminaPet.Value;
                    }
                }
                
                // Update pet detection range (shared across all types)
                if (UIPetsPetRange != null) {
                    UIPetsPetRange.Text = PetDetectionRange.Value.ToString();
                }
                
                // Show/hide settings rows based on type
                if (UIPetsSettingsRow1 != null) {
                    UIPetsSettingsRow1.Visible = (petType.ToLower() != "cosmetic");
                }
                if (UIPetsSettingsRow2 != null) {
                    UIPetsSettingsRow2.Visible = (petType.ToLower() != "cosmetic");
                }
                if (UIPetsSettingsRow3 != null) {
                    UIPetsSettingsRow3.Visible = (petType.ToLower() != "cosmetic");
                }
                if (UIPetsAutoDespawn != null) {
                    UIPetsAutoDespawn.Visible = (petType.ToLower() != "cosmetic");
                }
                if (UIPetsDespawnButton != null) {
                    UIPetsDespawnButton.Visible = (petType.ToLower() == "cosmetic");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void RemoveSelectedPet() {
            try {
                if (UIPetsPetSelector == null || UIPetsTypeSelector == null) return;
                
                if (UIPetsPetSelector.Current < 0) {
                    Logger.WriteToChat("No pet selected to remove.");
                    return;
                }
                
                string petType = "healing";
                if (UIPetsTypeSelector.Current >= 0) {
                    var selectedType = UIPetsTypeSelector[UIPetsTypeSelector.Current] as HudStaticText;
                    if (selectedType != null) {
                        petType = selectedType.Text.ToLower();
                    }
                }
                
                int indexToRemove = UIPetsPetSelector.Current;
                RemovePet(petType, indexToRemove);
                
                Logger.WriteToChat($"Pet removed from {petType} list.");
                UpdatePetSelector();
                UpdateUI();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat("Error removing pet.");
            }
        }

        private void UpdateUI() {
            try {
                if (UB.Plugin.Debug) {
                    Logger.Debug($"UpdateUI called - Enabled: {Enabled.Value}, Cooldown: {HealCooldownSeconds.Value}, Health: {HealthThresholdPercent.Value}, AutoDespawn: {GetAutoDespawnSetting()}");
                }

                // Update pet selector dropdown
                UpdatePetSelector();
                
                // Update UI based on current pet type (default to "healing" if not set)
                string petType = "healing";
                if (UIPetsTypeSelector != null && UIPetsTypeSelector.Current >= 0) {
                    var selectedType = UIPetsTypeSelector[UIPetsTypeSelector.Current] as HudStaticText;
                    if (selectedType != null) {
                        petType = selectedType.Text.ToLower();
                    }
                }
                UpdateUIForPetType(petType);
                
                // Update status
                UpdateStatusText();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateStatusText(string customText = null) {
            try {
                if (UIPetsStatus != null) {
                    if (!string.IsNullOrEmpty(customText)) {
                        UIPetsStatus.Text = customText;
                    } else {
                        // Update status based on active pet type
                        string activeType = ActivePetType.Value;
                        
                        if (string.IsNullOrEmpty(activeType)) {
                            UIPetsStatus.Text = "Status: Disabled";
                        } else if (IsPetTypeEnabled(activeType)) {
                            var (weenieId, name) = GetActivePet(activeType);
                            
                            if (weenieId != 0) {
                                UIPetsStatus.Text = $"Status: {activeType} pet active ({name})";
                            } else {
                                UIPetsStatus.Text = $"Status: {activeType} enabled (no pet selected)";
                            }
                        } else {
                            UIPetsStatus.Text = "Status: Disabled";
                        }
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        #region Commands
        private void ShowStatus() {
            WriteToChat($"=== Healing Buddy Status ===");
            WriteToChat($"Tool Enabled: {Enabled.Value}");
            if (PetWeenieId.Value != 0) {
                WriteToChat($"Registered Pet: {PetName.Value} (Weenie ID: {PetWeenieId.Value})");
            } else {
                WriteToChat($"Registered Pet: [None] - Use 'Add Selected Pet' button to register");
                if (!string.IsNullOrEmpty(PetType.Value)) {
                    WriteToChat($"Pet Type (legacy): {PetType.Value}");
                }
            }
            WriteToChat($"Health Threshold: {HealthThresholdPercent.Value}%");
            WriteToChat($"Heal Cooldown: {HealCooldownSeconds.Value}s");
            WriteToChat($"Auto Despawn: {GetAutoDespawnSetting()}");
            WriteToChat($"Pet Timeout: {GetPetTimeoutSetting()}s");
            WriteToChat($"Pet Detection Range: {PetDetectionRange.Value}");
            WriteToChat($"Last Heal: {(lastHealTime == DateTime.MinValue ? "Never" : $"{(DateTime.Now - lastHealTime).TotalSeconds:F0}s ago")}");
            WriteToChat($"Pet Is Out: {petIsOut}");
            WriteToChat($"Heal In Progress: {healInProgress}");
            WriteToChat($"Heal Attempt Count: {healAttemptCount}");
            if (spawnedPetId.HasValue) {
                WriteToChat($"Tracked Spawned Pet ID: {spawnedPetId.Value}");
            }
            
            // Check current health
            var currentHealth = GetCurrentHealthRaw();
            var maxHealth = GetMaxHealthRaw();
            var healthPercent = maxHealth > 0 ? (currentHealth * 100.0 / maxHealth) : 0;
            WriteToChat($"Current Health: {currentHealth}/{maxHealth} ({healthPercent:F1}%)");
            
            // Check if character is busy
            var isBusy = IsCharacterBusy();
            WriteToChat($"Character Busy: {isBusy}");
            Logger.Debug($"Combat Mode: {UB.Core.Actions.CombatMode}, Busy State: {UB.Core.Actions.BusyState}");
            
            // Check for healing pet
            var healingPet = FindHealingPet();
            var petDisplayName = PetWeenieId.Value != 0 ? PetName.Value : (string.IsNullOrEmpty(PetType.Value) ? "Pet" : PetType.Value);
            WriteToChat($"{petDisplayName} Found: {(healingPet != null ? $"Yes (ID: {healingPet.Id})" : "No")}");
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
                    if (UB?.Core?.WorldFilter != null) {
                        UB.Core.WorldFilter.CreateObject -= WorldFilter_CreateObject;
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