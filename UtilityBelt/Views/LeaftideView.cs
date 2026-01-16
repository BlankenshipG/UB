using System;
using VirindiViewService.Controls;
using UtilityBelt.Lib;
using VirindiViewService;
using System.Collections.Generic;
using System.Drawing;
using UtilityBelt.Service.Lib.Settings;
using System.Linq; // Added for FirstOrDefault
using ObjectClass = Decal.Adapter.Wrappers.ObjectClass;
using WorldObject = Decal.Adapter.Wrappers.WorldObject;
using LongValueKey = Decal.Adapter.Wrappers.LongValueKey;
using Decal.Adapter.Wrappers;
using UtilityBelt.Lib.Expressions; // For ExpressionWorldObject
using System.Threading; // Added for Timer
using System.Collections.Concurrent; // Added for ConcurrentQueue
using Decal.Interop.Filters;
using UtilityBelt.Tools; // For Assessor
using UtilityBelt.Tools.Leaftide; // For eAttributeID

namespace UtilityBelt.Views {
    public class LeaftideView : BaseView {
        // Dictionary for button mappings - only buttons that should show status icons
        private readonly Dictionary<string, string> statusButtons = new Dictionary<string, string>() {
            { "AutoDispelEnable", "DispelTool.Enabled" },
            { "AutoDuleHealerEnable", "Pets.HealingEnabled" },
            { "AutoEnlightenEnabled", "Enlightenment.AutoEnlightenEnabled" },
            { "AutoChunkButton", "Leaftide.AutoChunkAetheria" },
            { "SurgingStrengthEnabled", "SurgingStrength.Enabled" },
            { "AutoChunkCorruptedButton", "Leaftide.AutoChunkCorrupted" },
            { "AutoClapButton", "Leaftide.AutoClapEnabled" }
        };
        
        // Track selected row for removal in tracking tab
        private int selectedConversionRow = -1;
        
        // Tracking page controls
        private VirindiViewService.Controls.HudButton statusHUDTrackButton;

        // Split Arrow page controls
        private HudTextBox splitArrowTargetInput;
        private HudButton splitArrowScanButton;
        private HudButton splitArrowStartButton;
        private HudButton splitArrowStopButton;
        private HudButton splitArrowRemoveButton;
        private HudCombo splitArrowDmgTypeCombo;
        private HudCheckBox splitArrowIgnoreImbuedCheck;
        private HudList splitArrowWeaponList;
        private HudStaticText splitArrowStatus;
        private bool isSplitArrowRunning = false;
        private List<int> splitArrowItemsToId = new List<int>();
        private int selectedSplitArrowRow = -1;

        // Jewelry page controls
        private HudCheckBox jewelryCopperCheck;
        private HudCheckBox jewelrySilverCheck;
        private HudCheckBox jewelryGreenJadeCheck;
        private HudCheckBox jewelryTourmalineCheck;
        private HudButton jewelryScanButton;
        private HudButton jewelryStartButton;
        private HudButton jewelryStopButton;
        private HudList jewelryItemList;
        private HudStaticText jewelryStatus;
        private bool isJewelryRunning = false;
        private Dictionary<int, List<int>> jewelryJobs = new Dictionary<int, List<int>>(); // itemId -> list of material IDs to apply
        private int selectedJewelryRow = -1;
        private List<int> jewelryItemsToId = new List<int>();
        
        // Track progress for each item
        private class ItemProgress {
            public int ItemId { get; set; }
            public List<int> OriginalMaterials { get; set; } = new List<int>();
            public List<int> AppliedMaterials { get; set; } = new List<int>();
            public List<int> FailedMaterials { get; set; } = new List<int>();
            public string Status { get; set; } = "Ready";
        }
        private Dictionary<int, ItemProgress> jewelryProgress = new Dictionary<int, ItemProgress>(); // itemId -> progress
        private ConcurrentQueue<Action> uiUpdateQueue = new ConcurrentQueue<Action>(); // Queue for UI updates on RenderFrame thread

        // Remove local Setting fields for AutoChunkAetheria and AetheriaChunkIntervalMs
        // Use UB.Leaftide.AutoChunkAetheria and UB.Leaftide.AetheriaChunkIntervalMs instead
        // Remove autoChunkTimer
        private HudButton aetheriaChunkButton;
        private bool autoChunkImmediateMode = false;
        private bool waitingForChunkResult = false;
        // Removed chunkTimeoutTimer; use RenderFrame for timeout logic
        private double lastChunkTime = 0;
        private string lastCombatMode = "peace";
        private double waitingSince = 0; // Track when waitingForChunkResult was set
        private const double WaitingFailsafeMs = 15000; // 15 seconds
        private bool chunkInterruptedByCombat = false; // Track if chunk was interrupted by combat
        private string lastSkipReason = null;
        private double lastSkipLogTime = 0;
        private bool renderFrameSubscribed = false;
        private double lastChunkCheckTime = 0;
        private const int ChunkCheckIntervalMs = 500;
        // Add a field to track last busy state
        private int lastBusyState = 0;
        private HudButton autoClapButton;

        public LeaftideView(UtilityBeltPlugin ub) : base(ub) {
            try {
                Logger.Debug("Creating LeaftideView from XML...");
                CreateFromXMLResource("UtilityBelt.Views.LeaftideView.xml");
                Logger.Debug("LeaftideView XML loaded successfully");
            }
            catch (Exception ex) {
                Logger.Debug($"FAILED to load LeaftideView.xml: {ex.Message}");
                Logger.LogException(ex);
                throw;
            }
        }

        public void Init() {
            try {
                Logger.Debug("LeaftideView.Init() starting...");

                if (view == null) {
                    Logger.Debug("ERROR: LeaftideView.view is null!");
                    return;
                }

                Logger.Debug("Setting properties...");
                view.UserResizeable = false;
                view.Visible = false;

                // Start with ShowInBar = false - only show when tool is enabled
                view.ShowInBar = false;

                // Try to set an icon - if this fails, XML icon will be used
                try {
                    view.Icon = GetIcon();
                    Logger.Debug("Icon set from resources");
                }
                catch (Exception ex) {
                    Logger.Debug($"Icon loading failed: {ex.Message} - Using default icon from XML");
                    Logger.LogException(ex);
                }

                // Set up toggle buttons (similar to MainView)
                SetupToggleButtons();

                // Setup XP Calculator functionality
                SetupXPCalculator();

                // Subscribe/unsubscribe to RenderFrame for auto-chunk logic based on setting
                UB.Leaftide.AutoChunkAetheria.Changed += (s, e) => {
                    // UpdateRenderFrameSubscription(); // Removed
                };
                // UpdateRenderFrameSubscription(); // Removed

                Logger.Debug("LeaftideView.Init() completed successfully");
            }
            catch (Exception ex) {
                Logger.Debug($"LeaftideView.Init() FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void SetupToggleButtons() {
            try {
                Logger.Debug("Setting up LeaftideView toggle buttons...");

                foreach (var kv in statusButtons) {
                    try {
                        var hudButton = (HudButton)view[kv.Key];
                        if (hudButton == null) {
                            Logger.Debug($"Button {kv.Key} not found in view - skipping");
                            continue;
                        }

                        var setting = GetSettingPropFromText(kv.Value);
                        if (setting == null) {
                            Logger.Debug($"Setting {kv.Value} not found - skipping");
                            continue;
                        }

                        Logger.Debug($"Setting up button: {kv.Key} -> {kv.Value}");
                        UpdateButton(kv);

                        // Capture variables properly for closures
                        var buttonKey = kv.Key;
                        var settingValue = kv.Value;
                        var capturedSetting = setting;

                        capturedSetting.Setting.Changed += (s, e) => {
                            try {
                                UpdateButton(new KeyValuePair<string, string>(buttonKey, settingValue));
                            }
                            catch (Exception ex) { Logger.LogException(ex); }
                        };

                        hudButton.Hit += (s, e) => {
                            try {
                                capturedSetting.Setting.SetValue(!(bool)capturedSetting.Setting.GetValue());
                                if (!UB.Plugin.Debug) {
                                    Logger.WriteToChat(capturedSetting.Setting.FullDisplayValue());
                                }
                            }
                            catch (Exception ex) { Logger.LogException(ex); }
                        };
                    }
                    catch (Exception ex) {
                        Logger.Debug($"ERROR processing button {kv.Key}: {ex.Message}");
                        Logger.LogException(ex);
                    }
                }

                // Add custom button handlers
                SetupCustomButtons();

                Logger.Debug("LeaftideView toggle buttons setup complete");
            }
            catch (Exception ex) {
                Logger.Debug($"SetupToggleButtons FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void SetupCustomButtons() {
            Logger.Debug("called SetupCustomButtons");

            try {
                // StatusHUD Reset Button - no status icons, just functionality
                var statusHUDResetButton = (HudButton)view["StatusHUDReset"];
                if (statusHUDResetButton != null) {
                    // Clear any existing images/icons to ensure it's a plain button
                    //statusHUDResetButton.Image = 0;
                    //statusHUDResetButton.OverlayImage = 0;
                    
                    statusHUDResetButton.Hit += (s, e) => {
                        try {
                            // Call the StatusHUD reset function directly
                            if (UB.StatusHUD != null) {
                                UB.StatusHUD.ResetSession();
                                Logger.Debug("StatusHUD session reset via button");
                            }
                            else {
                                Logger.WriteToChat("StatusHUD tool not found");
                            }
                        }
                        catch (Exception ex) {
                            Logger.WriteToChat($"StatusHUD reset failed: {ex.Message}");
                        }
                    };
                    Logger.Debug("StatusHUD reset button handler attached");
                }
                else {
                    Logger.Debug("StatusHUD reset button not found in view");
                }

                // StatusHUD Track Button - switch to tracking tab
                statusHUDTrackButton = (HudButton)view["StatusHUDTrack"];
                if (statusHUDTrackButton != null) {
                    statusHUDTrackButton.Hit += (s, e) => {
                        try {
                            // Switch to Tracking tab
                            var notebook = (VirindiViewService.Controls.HudTabView)view["ILTNotebook"];
                            if (notebook != null) {
                                notebook.CurrentTab = 8; // Tracking tab (after Main, QB, Bank, Trans, XP Calc, Augs, Enl, Pets)
                                Logger.WriteToChat("Opened StatusHUD tracking tab");
                            }
                        }
                        catch (Exception ex) {
                            Logger.WriteToChat($"Failed to open tracking tab: {ex.Message}");
                        }
                    };
                    Logger.Debug("StatusHUD track button handler attached");
                }
                else {
                    Logger.Debug("StatusHUD track button not found in view");
                }

                // Setup Tracking page controls
                SetupTrackingPage();

                // Setup Split Arrow page controls
                SetupSplitArrowPage();

                // Setup Jewelry page controls
                SetupJewelryPage();

                // Remove all code related to aetheriaChunkButton and autoClapButton setup here (now handled by SetupToggleButtons)
            }
            catch (Exception ex) {
                Logger.Debug($"SetupCustomButtons FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }



        private void SetupXPCalculator() {
            try {
                Logger.Debug("Setting up XP Calculator...");
                
                // Get XP Calculator controls
                var xpRefreshButton = (HudButton)view["XPRefreshButton"];
                
                // Get attribute display controls
                var xpStrengthDisplay = (HudStaticText)view["XPStrengthDisplay"];
                var xpEnduranceDisplay = (HudStaticText)view["XPEnduranceDisplay"];
                var xpCoordinationDisplay = (HudStaticText)view["XPCoordinationDisplay"];
                var xpQuicknessDisplay = (HudStaticText)view["XPQuicknessDisplay"];
                var xpFocusDisplay = (HudStaticText)view["XPFocusDisplay"];
                var xpSelfDisplay = (HudStaticText)view["XPSelfDisplay"];
                
                // Get vital display controls
                var xpHealthDisplay = (HudStaticText)view["XPHealthDisplay"];
                var xpStaminaDisplay = (HudStaticText)view["XPStaminaDisplay"];
                var xpManaDisplay = (HudStaticText)view["XPManaDisplay"];
                
                // Get other XP display controls
                var xpCurrentLevel = (HudStaticText)view["XPCurrentLevel"];
                var xpCurrentXPDisplay = (HudStaticText)view["XPCurrentXPDisplay"];
                var xpUnassigned = (HudStaticText)view["XPUnassigned"];
                var xpLastUpdated = (HudStaticText)view["XPLastUpdated"];
                
                // Get Auto-Upgrade controls
                var xpAutoUpgradeEnabled = (HudCheckBox)view["XPAutoUpgradeEnabled"];
                var xpAutoUpgradeIntervalInput = (HudTextBox)view["XPAutoUpgradeIntervalInput"];
                var xpAutoUpgradePriorityList = (HudList)view["XPAutoUpgradePriorityList"];
                
                // Get per-attribute auto-upgrade checkboxes
                var xpStrengthAuto = (HudCheckBox)view["XPStrengthAuto"];
                var xpEnduranceAuto = (HudCheckBox)view["XPEnduranceAuto"];
                var xpCoordinationAuto = (HudCheckBox)view["XPCoordinationAuto"];
                var xpQuicknessAuto = (HudCheckBox)view["XPQuicknessAuto"];
                var xpFocusAuto = (HudCheckBox)view["XPFocusAuto"];
                var xpSelfAuto = (HudCheckBox)view["XPSelfAuto"];
                var xpHealthAuto = (HudCheckBox)view["XPHealthAuto"];
                var xpStaminaAuto = (HudCheckBox)view["XPStaminaAuto"];
                var xpManaAuto = (HudCheckBox)view["XPManaAuto"];
                
                // Setup XP Refresh Button
                if (xpRefreshButton != null) {
                    xpRefreshButton.Hit += (s, e) => {
                        try {
                            RefreshXPCalculator();
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                // Setup Auto-Upgrade controls
                if (xpAutoUpgradeEnabled != null && UB.XPCalculator != null) {
                    xpAutoUpgradeEnabled.Checked = UB.XPCalculator.AutoUpgradeEnabled.Value;
                    xpAutoUpgradeEnabled.Change += (s, e) => {
                        try {
                            if (UB.XPCalculator != null) {
                                UB.XPCalculator.AutoUpgradeEnabled.Value = xpAutoUpgradeEnabled.Checked;
                                // RenderFrame subscription is automatically updated via setting change event
                            }
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                if (xpAutoUpgradeIntervalInput != null && UB.XPCalculator != null) {
                    xpAutoUpgradeIntervalInput.Text = UB.XPCalculator.AutoUpgradeInterval.Value.ToString();
                    xpAutoUpgradeIntervalInput.LostFocus += (s, e) => {
                        try {
                            if (UB.XPCalculator != null && int.TryParse(xpAutoUpgradeIntervalInput.Text, out int interval) && interval > 0) {
                                UB.XPCalculator.AutoUpgradeInterval.Value = interval;
                                // Interval change doesn't require restart - next RenderFrame check will use new interval
                            }
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                // Setup priority list with icon columns
                if (xpAutoUpgradePriorityList != null && UB.XPCalculator != null) {
                    xpAutoUpgradePriorityList.Click += XPAutoUpgradePriorityList_Click;
                    RefreshPriorityList();
                }
                
                // Setup per-attribute auto-upgrade checkboxes
                SetupAttributeAutoCheckbox(xpStrengthAuto, () => UB.XPCalculator?.AutoUpgradeStrength, (val) => { if (UB.XPCalculator != null) UB.XPCalculator.AutoUpgradeStrength.Value = val; });
                SetupAttributeAutoCheckbox(xpEnduranceAuto, () => UB.XPCalculator?.AutoUpgradeEndurance, (val) => { if (UB.XPCalculator != null) UB.XPCalculator.AutoUpgradeEndurance.Value = val; });
                SetupAttributeAutoCheckbox(xpCoordinationAuto, () => UB.XPCalculator?.AutoUpgradeCoordination, (val) => { if (UB.XPCalculator != null) UB.XPCalculator.AutoUpgradeCoordination.Value = val; });
                SetupAttributeAutoCheckbox(xpQuicknessAuto, () => UB.XPCalculator?.AutoUpgradeQuickness, (val) => { if (UB.XPCalculator != null) UB.XPCalculator.AutoUpgradeQuickness.Value = val; });
                SetupAttributeAutoCheckbox(xpFocusAuto, () => UB.XPCalculator?.AutoUpgradeFocus, (val) => { if (UB.XPCalculator != null) UB.XPCalculator.AutoUpgradeFocus.Value = val; });
                SetupAttributeAutoCheckbox(xpSelfAuto, () => UB.XPCalculator?.AutoUpgradeSelf, (val) => { if (UB.XPCalculator != null) UB.XPCalculator.AutoUpgradeSelf.Value = val; });
                SetupAttributeAutoCheckbox(xpHealthAuto, () => UB.XPCalculator?.AutoUpgradeHealth, (val) => { if (UB.XPCalculator != null) UB.XPCalculator.AutoUpgradeHealth.Value = val; });
                SetupAttributeAutoCheckbox(xpStaminaAuto, () => UB.XPCalculator?.AutoUpgradeStamina, (val) => { if (UB.XPCalculator != null) UB.XPCalculator.AutoUpgradeStamina.Value = val; });
                SetupAttributeAutoCheckbox(xpManaAuto, () => UB.XPCalculator?.AutoUpgradeMana, (val) => { if (UB.XPCalculator != null) UB.XPCalculator.AutoUpgradeMana.Value = val; });
                
                // Setup attribute +1/+10 buttons
                SetupAttributeButtons();
                
                // Initial XP refresh
                RefreshXPCalculator();
                
                // RenderFrame subscription is automatically managed by XPCalculator based on AutoUpgradeEnabled setting
                
                Logger.Debug("XP Calculator setup completed");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error setting up XP Calculator: {ex.Message}");
            }
        }
        
        private void SetupAttributeAutoCheckbox(HudCheckBox checkbox, Func<Setting<bool>?> getSetting, Action<bool> setSetting) {
            try {
                if (checkbox != null && getSetting != null && setSetting != null) {
                    var setting = getSetting();
                    if (setting != null) {
                        checkbox.Checked = setting.Value;
                        checkbox.Change += (s, e) => {
                            try {
                                setSetting(checkbox.Checked);
                            }
                            catch (Exception ex) {
                                Logger.LogException(ex);
                            }
                        };
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void SetupAttributeButtons() {
            try {
                // Setup Strength buttons
                var xpStrengthPlus1 = (HudButton)view["XPStrengthPlus1"];
                var xpStrengthPlus10 = (HudButton)view["XPStrengthPlus10"];
                
                if (xpStrengthPlus1 != null) {
                    xpStrengthPlus1.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Strength", 1);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                if (xpStrengthPlus10 != null) {
                    xpStrengthPlus10.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Strength", 10);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                // Setup Endurance buttons
                var xpEndurancePlus1 = (HudButton)view["XPEndurancePlus1"];
                var xpEndurancePlus10 = (HudButton)view["XPEndurancePlus10"];
                
                if (xpEndurancePlus1 != null) {
                    xpEndurancePlus1.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Endurance", 1);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                if (xpEndurancePlus10 != null) {
                    xpEndurancePlus10.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Endurance", 10);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                // Setup Coordination buttons
                var xpCoordinationPlus1 = (HudButton)view["XPCoordinationPlus1"];
                var xpCoordinationPlus10 = (HudButton)view["XPCoordinationPlus10"];
                
                if (xpCoordinationPlus1 != null) {
                    xpCoordinationPlus1.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Coordination", 1);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                if (xpCoordinationPlus10 != null) {
                    xpCoordinationPlus10.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Coordination", 10);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                // Setup Quickness buttons
                var xpQuicknessPlus1 = (HudButton)view["XPQuicknessPlus1"];
                var xpQuicknessPlus10 = (HudButton)view["XPQuicknessPlus10"];
                
                if (xpQuicknessPlus1 != null) {
                    xpQuicknessPlus1.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Quickness", 1);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                if (xpQuicknessPlus10 != null) {
                    xpQuicknessPlus10.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Quickness", 10);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                // Setup Focus buttons
                var xpFocusPlus1 = (HudButton)view["XPFocusPlus1"];
                var xpFocusPlus10 = (HudButton)view["XPFocusPlus10"];
                
                if (xpFocusPlus1 != null) {
                    xpFocusPlus1.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Focus", 1);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                if (xpFocusPlus10 != null) {
                    xpFocusPlus10.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Focus", 10);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                // Setup Self buttons
                var xpSelfPlus1 = (HudButton)view["XPSelfPlus1"];
                var xpSelfPlus10 = (HudButton)view["XPSelfPlus10"];
                
                if (xpSelfPlus1 != null) {
                    xpSelfPlus1.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Self", 1);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                if (xpSelfPlus10 != null) {
                    xpSelfPlus10.Hit += (s, e) => {
                        try {
                            UseXPOnAttribute("Self", 10);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                // Setup Vital buttons
                var xpHealthPlus1 = (HudButton)view["XPHealthPlus1"];
                var xpHealthPlus10 = (HudButton)view["XPHealthPlus10"];
                
                if (xpHealthPlus1 != null) {
                    xpHealthPlus1.Hit += (s, e) => {
                        try {
                            UseXPOnVital("MaxHealth", 1);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                if (xpHealthPlus10 != null) {
                    xpHealthPlus10.Hit += (s, e) => {
                        try {
                            UseXPOnVital("MaxHealth", 10);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                var xpStaminaPlus1 = (HudButton)view["XPStaminaPlus1"];
                var xpStaminaPlus10 = (HudButton)view["XPStaminaPlus10"];
                
                if (xpStaminaPlus1 != null) {
                    xpStaminaPlus1.Hit += (s, e) => {
                        try {
                            UseXPOnVital("MaxStamina", 1);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                if (xpStaminaPlus10 != null) {
                    xpStaminaPlus10.Hit += (s, e) => {
                        try {
                            UseXPOnVital("MaxStamina", 10);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                var xpManaPlus1 = (HudButton)view["XPManaPlus1"];
                var xpManaPlus10 = (HudButton)view["XPManaPlus10"];
                
                if (xpManaPlus1 != null) {
                    xpManaPlus1.Hit += (s, e) => {
                        try {
                            UseXPOnVital("MaxMana", 1);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                if (xpManaPlus10 != null) {
                    xpManaPlus10.Hit += (s, e) => {
                        try {
                            UseXPOnVital("MaxMana", 10);
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    };
                }
                
                Logger.Debug("Attribute buttons setup completed");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error setting up attribute buttons: {ex.Message}");
            }
        }

        private DateTime lastXPRefresh = DateTime.MinValue;
        private readonly TimeSpan XP_REFRESH_COOLDOWN = TimeSpan.FromSeconds(2);

        private void RefreshXPCalculator() {
            try {
                // Prevent too frequent refreshes
                if (DateTime.Now - lastXPRefresh < XP_REFRESH_COOLDOWN) {
                    Logger.Debug($"XP Calculator refresh skipped - too soon since last refresh");
                    return;
                }
                
                Logger.Debug("Refreshing XP Calculator...");
                lastXPRefresh = DateTime.Now;
                
                // Get character data
                var character = UB.Core.CharacterFilter;
                if (character == null) {
                    Logger.WriteToChat("Character data not available");
                    return;
                }
                
                // Check if character data is fully loaded
                if (character.LoginStatus < 3) {
                    Logger.Debug($"Character not fully logged in. LoginStatus: {character.LoginStatus}");
                    return;
                }
                
                Logger.Debug($"Character data: Name={character.Name}, Level={character.Level}, TotalXP={character.TotalXP}");
                
                // Check if character data is valid
                if (character.Level <= 0 || character.TotalXP <= 0) {
                    Logger.Debug($"Character data appears invalid - Level: {character.Level}, TotalXP: {character.TotalXP}");
                    
                    // Schedule a retry if this is the first attempt
                    if (DateTime.Now - lastXPRefresh < TimeSpan.FromSeconds(5)) {
                        Logger.Debug("Scheduling retry in 2 seconds...");
                        System.Threading.Timer timer = null;
                        timer = new System.Threading.Timer((_) => {
                            try {
                                RefreshXPCalculator();
                                timer?.Dispose();
                            }
                            catch (Exception ex) {
                                Logger.LogException(ex);
                            }
                        }, null, 2000, Timeout.Infinite);
                    }
                    return;
                }
                
                // Show loading state first
                ShowXPLoadingState();
                
                // Refresh XP data from XPCalculator
                if (UB.XPCalculator != null) {
                    UB.XPCalculator.RefreshXPData();
                    
                    // Wait for XP data to be collected, then update displays
                    System.Threading.Timer updateTimer = null;
                    updateTimer = new System.Threading.Timer((_) => {
                        try {
                            UpdateXPDisplaysAfterDataCollection();
                            updateTimer?.Dispose();
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    }, null, 3000, Timeout.Infinite); // Wait 3 seconds for XP data collection
                } else {
                    // Fallback if XPCalculator not available
                    UpdateXPDisplaysAfterDataCollection();
                }
                
                Logger.Debug("XP Calculator refresh initiated - waiting for data collection...");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error refreshing XP Calculator: {ex.Message}");
            }
        }

        private void UpdateXPBasicInfo(CharacterFilter character) {
            try {
                // Current Level
                var xpCurrentLevel = (HudStaticText)view["XPCurrentLevel"];
                if (xpCurrentLevel != null) {
                    xpCurrentLevel.Text = $"Current Level: {character.Level}";
                }
                
                // Total XP
                var xpCurrentXPDisplay = (HudStaticText)view["XPCurrentXPDisplay"];
                if (xpCurrentXPDisplay != null) {
                    xpCurrentXPDisplay.Text = $"Total XP: {character.TotalXP:N0}";
                }
                
                // Unassigned XP - get from XPCalculator if available
                var xpUnassigned = (HudStaticText)view["XPUnassigned"];
                if (xpUnassigned != null) {
                    if (UB.XPCalculator != null) {
                        var (level, totalXP, unassignedXP) = UB.XPCalculator.GetCurrentXPData();
                        if (unassignedXP > 0) {
                            xpUnassigned.Text = $"Unassigned XP: {XPCalculator.FormatXPInBillions(unassignedXP)}";
                        } else {
                            xpUnassigned.Text = $"Total XP: {character.TotalXP:N0}";
                        }
                    } else {
                        xpUnassigned.Text = $"Total XP: {character.TotalXP:N0}";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateAttributeDisplays(CharacterFilter character) {
            try {
                Logger.Debug($"UpdateAttributeDisplays called with character: {character?.Name}, Level: {character?.Level}, TotalXP: {character?.TotalXP}");
                
                // Strength
                var xpStrengthDisplay = (HudStaticText)view["XPStrengthDisplay"];
                if (xpStrengthDisplay != null) {
                    try {
                        // Try EffectiveAttribute first, fallback to Underlying.Attribute
                        int strength;
                        try {
                            strength = character.EffectiveAttribute[CharFilterAttributeType.Strength];
                        }
                        catch {
                            // Fallback to underlying attribute
                            strength = (int)character.Underlying.Attribute[Decal.Interop.Filters.eAttributeID.eAttrStrength].Base;
                        }
                        Logger.Debug($"Strength value: {strength}");
                        xpStrengthDisplay.Text = $"Strength ({strength})";
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Error getting Strength: {ex.Message}");
                        xpStrengthDisplay.Text = "Strength (Error)";
                    }
                }
                
                // Endurance
                var xpEnduranceDisplay = (HudStaticText)view["XPEnduranceDisplay"];
                if (xpEnduranceDisplay != null) {
                    try {
                        var endurance = character.EffectiveAttribute[CharFilterAttributeType.Endurance];
                        Logger.Debug($"Endurance value: {endurance}");
                        xpEnduranceDisplay.Text = $"Endurance ({endurance})";
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Error getting Endurance: {ex.Message}");
                        xpEnduranceDisplay.Text = "Endurance (Error)";
                    }
                }
                
                // Coordination
                var xpCoordinationDisplay = (HudStaticText)view["XPCoordinationDisplay"];
                if (xpCoordinationDisplay != null) {
                    var coordination = character.EffectiveAttribute[CharFilterAttributeType.Coordination];
                    xpCoordinationDisplay.Text = $"Coordination ({coordination})";
                }
                
                // Quickness
                var xpQuicknessDisplay = (HudStaticText)view["XPQuicknessDisplay"];
                if (xpQuicknessDisplay != null) {
                    var quickness = character.EffectiveAttribute[CharFilterAttributeType.Quickness];
                    xpQuicknessDisplay.Text = $"Quickness ({quickness})";
                }
                
                // Focus
                var xpFocusDisplay = (HudStaticText)view["XPFocusDisplay"];
                if (xpFocusDisplay != null) {
                    var focus = character.EffectiveAttribute[CharFilterAttributeType.Focus];
                    xpFocusDisplay.Text = $"Focus ({focus})";
                }
                
                // Self
                var xpSelfDisplay = (HudStaticText)view["XPSelfDisplay"];
                if (xpSelfDisplay != null) {
                    var self = character.EffectiveAttribute[CharFilterAttributeType.Self];
                    xpSelfDisplay.Text = $"Self ({self})";
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateVitalDisplays(CharacterFilter character) {
            try {
                // Max Health
                var xpHealthDisplay = (HudStaticText)view["XPHealthDisplay"];
                if (xpHealthDisplay != null) {
                    var maxHealth = character.Vitals[CharFilterVitalType.Health].Base;
                    xpHealthDisplay.Text = $"MaxHealth ({maxHealth})";
                }
                
                // Max Stamina
                var xpStaminaDisplay = (HudStaticText)view["XPStaminaDisplay"];
                if (xpStaminaDisplay != null) {
                    var maxStamina = character.Vitals[CharFilterVitalType.Stamina].Base;
                    xpStaminaDisplay.Text = $"MaxStamina ({maxStamina})";
                }
                
                // Max Mana
                var xpManaDisplay = (HudStaticText)view["XPManaDisplay"];
                if (xpManaDisplay != null) {
                    var maxMana = character.Vitals[CharFilterVitalType.Mana].Base;
                    xpManaDisplay.Text = $"MaxMana ({maxMana})";
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        /// <summary>
        /// Update attribute displays with XP costs from XPCalculator
        /// </summary>
        private void UpdateAttributeDisplaysWithXPCosts() {
            try {
                if (UB.XPCalculator?.AttributeData == null) {
                    Logger.Debug("XPCalculator data not available");
                    ShowNoXPDataMessage();
                    return;
                }

                var xpData = UB.XPCalculator.AttributeData;
                var (level, totalXP, unassignedXP) = UB.XPCalculator.GetCurrentXPData();

                // Check if we have any XP cost data
                bool hasXPData = xpData.Values.Any(data => data.NextLevelCost > 0);
                if (!hasXPData) {
                    Logger.Debug("No XP cost data available yet");
                    ShowNoXPDataMessage();
                    return;
                }

                // Update Strength display and button
                UpdateAttributeDisplayWithCost("XPStrengthDisplay", "XPStrengthPlus1", "XPStrengthPlus10", 
                    XPCalculator.PropertyAttribute.Strength, xpData, unassignedXP);

                // Update Endurance display and button
                UpdateAttributeDisplayWithCost("XPEnduranceDisplay", "XPEndurancePlus1", "XPEndurancePlus10", 
                    XPCalculator.PropertyAttribute.Endurance, xpData, unassignedXP);

                // Update Coordination display and button
                UpdateAttributeDisplayWithCost("XPCoordinationDisplay", "XPCoordinationPlus1", "XPCoordinationPlus10", 
                    XPCalculator.PropertyAttribute.Coordination, xpData, unassignedXP);

                // Update Quickness display and button
                UpdateAttributeDisplayWithCost("XPQuicknessDisplay", "XPQuicknessPlus1", "XPQuicknessPlus10", 
                    XPCalculator.PropertyAttribute.Quickness, xpData, unassignedXP);

                // Update Focus display and button
                UpdateAttributeDisplayWithCost("XPFocusDisplay", "XPFocusPlus1", "XPFocusPlus10", 
                    XPCalculator.PropertyAttribute.Focus, xpData, unassignedXP);

                // Update Self display and button
                UpdateAttributeDisplayWithCost("XPSelfDisplay", "XPSelfPlus1", "XPSelfPlus10", 
                    XPCalculator.PropertyAttribute.Self, xpData, unassignedXP);

                Logger.Debug("Attribute displays with XP costs updated");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error updating attribute displays with XP costs: {ex.Message}");
            }
        }

        /// <summary>
        /// Update vital displays with XP costs from XPCalculator
        /// </summary>
        private void UpdateVitalDisplaysWithXPCosts() {
            try {
                if (UB.XPCalculator?.AttributeData == null) {
                    Logger.Debug("XPCalculator data not available");
                    return;
                }

                var xpData = UB.XPCalculator.AttributeData;
                var (level, totalXP, unassignedXP) = UB.XPCalculator.GetCurrentXPData();

                // Check if we have any XP cost data
                bool hasXPData = xpData.Values.Any(data => data.NextLevelCost > 0);
                if (!hasXPData) {
                    Logger.Debug("No XP cost data available yet");
                    return;
                }

                // Update Health display and button
                UpdateAttributeDisplayWithCost("XPHealthDisplay", "XPHealthPlus1", "XPHealthPlus10", 
                    XPCalculator.PropertyAttribute.Health, xpData, unassignedXP);

                // Update Stamina display and button
                UpdateAttributeDisplayWithCost("XPStaminaDisplay", "XPStaminaPlus1", "XPStaminaPlus10", 
                    XPCalculator.PropertyAttribute.Stamina, xpData, unassignedXP);

                // Update Mana display and button
                UpdateAttributeDisplayWithCost("XPManaDisplay", "XPManaPlus1", "XPManaPlus10", 
                    XPCalculator.PropertyAttribute.Mana, xpData, unassignedXP);

                Logger.Debug("Vital displays with XP costs updated");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error updating vital displays with XP costs: {ex.Message}");
            }
        }

        /// <summary>
        /// Helper method to update a single attribute display and its buttons with XP costs
        /// </summary>
        private void UpdateAttributeDisplayWithCost(string displayName, string plus1ButtonName, string plus10ButtonName, 
            XPCalculator.PropertyAttribute attribute, Dictionary<XPCalculator.PropertyAttribute, XPCalculator.AttributeXPData> xpData, long unassignedXP) {
            try {
                if (!xpData.ContainsKey(attribute)) return;

                var data = xpData[attribute];
                var character = UB.Core.CharacterFilter;
                
                // Get current attribute value from character data if XPCalculator data is missing
                int currentValue = data.CurrentValue;
                if (currentValue <= 0 && character != null) {
                    currentValue = GetCurrentAttributeValueFromCharacter(attribute, character);
                    // Update the XPCalculator data with the current value
                    if (currentValue > 0) {
                        data.CurrentValue = currentValue;
                    }
                }
                
                // Update the display text
                var display = (HudStaticText)view[displayName];
                if (display != null) {
                    display.Text = $"{data.Name} ({currentValue})";
                }

                // Update +1 button
                var plus1Button = (HudButton)view[plus1ButtonName];
                if (plus1Button != null) {
                    if (data.NextLevelCost > 0) {
                        plus1Button.Text = $" {XPCalculator.FormatXPInBillions(data.NextLevelCost)}";
                        
                        // Show red X if can't afford
                        if (data.NextLevelCost > unassignedXP) {
                            plus1Button.OverlayImage = 0x060011F8; // Red X overlay
                            plus1Button.OverlayImageRectangle = new Rectangle(1, 1, 20, 20); // Larger overlay icon
                        }
                    } else {
                        plus1Button.Text = "(?)";
                        //plus1Button.Image = 0; // Clear image for unknown cost
                    }
                }

                // Update +10 button
                var plus10Button = (HudButton)view[plus10ButtonName];
                if (plus10Button != null) {
                    if (data.NextLevelCost > 0) {
                        // Estimate cost for 10 levels (rough calculation)
                        long costFor10 = EstimateMultiLevelCost(data.NextLevelCost, 10);
                        plus10Button.Text = $" {XPCalculator.FormatXPInBillions(costFor10)}";
                        
                        // Show red X if can't afford
                        if (costFor10 > unassignedXP) {
                            plus10Button.OverlayImage = 0x060011F8; // Red X overlay
                            plus10Button.OverlayImageRectangle = new Rectangle(1, 1, 20, 20); // Larger overlay icon
                        }
                    } else {
                        plus10Button.Text = "(?)";
                        //plus10Button.Image = 0; // Clear image for unknown cost
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        /// <summary>
        /// Estimate cost for multiple levels based on single level cost
        /// </summary>
        private long EstimateMultiLevelCost(long singleLevelCost, int levels) {
            try {
                if (levels == 1) return singleLevelCost;
                
                // Rough estimation: each level costs about 7.7% more than the previous
                const double AttributeXpMod = 0.077;
                long totalCost = 0;
                long currentLevelCost = singleLevelCost;

                for (int i = 0; i < levels; i++) {
                    totalCost += currentLevelCost;
                    currentLevelCost = (long)(currentLevelCost * (1 + AttributeXpMod));
                }

                return totalCost;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                // Fallback to simple multiplication
                return singleLevelCost * levels;
            }
        }

        /// <summary>
        /// Convert attribute name to XPCalculator.PropertyAttribute enum
        /// </summary>
        private XPCalculator.PropertyAttribute GetAttributeFromName(string attributeName) {
            switch (attributeName.ToLower()) {
                case "strength": return XPCalculator.PropertyAttribute.Strength;
                case "endurance": return XPCalculator.PropertyAttribute.Endurance;
                case "coordination": return XPCalculator.PropertyAttribute.Coordination;
                case "quickness": return XPCalculator.PropertyAttribute.Quickness;
                case "focus": return XPCalculator.PropertyAttribute.Focus;
                case "self": return XPCalculator.PropertyAttribute.Self;
                case "maxhealth": return XPCalculator.PropertyAttribute.Health;
                case "maxstamina": return XPCalculator.PropertyAttribute.Stamina;
                case "maxmana": return XPCalculator.PropertyAttribute.Mana;
                default: return XPCalculator.PropertyAttribute.Undef;
            }
        }

        /// <summary>
        /// Show loading state for XP data collection
        /// </summary>
        private void ShowXPLoadingState() {
            try {
                // Show loading message
                var xpLastUpdated = (HudStaticText)view["XPLastUpdated"];
                if (xpLastUpdated != null) {
                    xpLastUpdated.Text = "Collecting XP data...";
                }

                // Show loading state on all buttons
                ShowLoadingStateOnButtons();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        /// <summary>
        /// Show loading state on all attribute buttons
        /// </summary>
        private void ShowLoadingStateOnButtons() {
            try {
                var buttonNames = new[] {
                    "XPStrengthPlus1", "XPStrengthPlus10",
                    "XPEndurancePlus1", "XPEndurancePlus10",
                    "XPCoordinationPlus1", "XPCoordinationPlus10",
                    "XPQuicknessPlus1", "XPQuicknessPlus10",
                    "XPFocusPlus1", "XPFocusPlus10",
                    "XPSelfPlus1", "XPSelfPlus10",
                    "XPHealthPlus1", "XPHealthPlus10",
                    "XPStaminaPlus1", "XPStaminaPlus10",
                    "XPManaPlus1", "XPManaPlus10"
                };

                foreach (var buttonName in buttonNames) {
                    var button = (HudButton)view[buttonName];
                    if (button != null) {
                        button.Text = "Loading...";
                        //button.Image = 0; // No image
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        /// <summary>
        /// Update XP displays after data collection is complete
        /// </summary>
        private void UpdateXPDisplaysAfterDataCollection() {
            try {
                Logger.Debug("Updating XP displays after data collection...");
                
                var character = UB.Core.CharacterFilter;
                if (character == null) {
                    Logger.WriteToChat("Character data not available");
                    return;
                }

                // Update basic XP info
                UpdateXPBasicInfo(character);
                
                // Update attribute displays with XP costs
                UpdateAttributeDisplaysWithXPCosts();
                
                // Update vital displays with XP costs
                UpdateVitalDisplaysWithXPCosts();
                
                // Update auto-upgrade checkbox states
                UpdateAutoUpgradeCheckboxStates();
                
                // Update last updated timestamp
                var xpLastUpdated = (HudStaticText)view["XPLastUpdated"];
                if (xpLastUpdated != null) {
                    xpLastUpdated.Text = $"Last Updated: {DateTime.Now:HH:mm:ss}";
                }
                
                Logger.Debug("XP displays updated after data collection");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error updating XP displays: {ex.Message}");
            }
        }

        /// <summary>
        /// Get current attribute value from character data
        /// </summary>
        private int GetCurrentAttributeValueFromCharacter(XPCalculator.PropertyAttribute attribute, CharacterFilter character) {
            try {
                // Handle vital attributes differently from regular attributes
                if (attribute == XPCalculator.PropertyAttribute.Health || attribute == XPCalculator.PropertyAttribute.Stamina || attribute == XPCalculator.PropertyAttribute.Mana) {
                    switch (attribute) {
                        case XPCalculator.PropertyAttribute.Health:
                            return (int)character.Vitals[CharFilterVitalType.Health].Base;
                        case XPCalculator.PropertyAttribute.Stamina:
                            return (int)character.Vitals[CharFilterVitalType.Stamina].Base;
                        case XPCalculator.PropertyAttribute.Mana:
                            return (int)character.Vitals[CharFilterVitalType.Mana].Base;
                    }
                }
                else {
                    // Handle regular attributes (Strength, Endurance, etc.)
                    var attributeId = (int)attribute;
                    var characterAttribute = character.Underlying.Attribute[(Decal.Interop.Filters.eAttributeID)attributeId];
                    return (int)characterAttribute.Base;
                }
                
                return 0;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return 0;
            }
        }

        /// <summary>
        /// Show message when no XP data is available
        /// </summary>
        private void ShowNoXPDataMessage() {
            try {
                // Show message in last updated field
                var xpLastUpdated = (HudStaticText)view["XPLastUpdated"];
                if (xpLastUpdated != null) {
                    xpLastUpdated.Text = "No XP data - click Refresh to collect";
                }

                // Show message on all buttons
                var buttonNames = new[] {
                    "XPStrengthPlus1", "XPStrengthPlus10",
                    "XPEndurancePlus1", "XPEndurancePlus10",
                    "XPCoordinationPlus1", "XPCoordinationPlus10",
                    "XPQuicknessPlus1", "XPQuicknessPlus10",
                    "XPFocusPlus1", "XPFocusPlus10",
                    "XPSelfPlus1", "XPSelfPlus10",
                    "XPHealthPlus1", "XPHealthPlus10",
                    "XPStaminaPlus1", "XPStaminaPlus10",
                    "XPManaPlus1", "XPManaPlus10"
                };

                foreach (var buttonName in buttonNames) {
                    var button = (HudButton)view[buttonName];
                    if (button != null) {
                        button.Text = "No Data";
                        //button.Image = 0; // No image
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UpdateAutoUpgradeCheckboxStates() {
            try {
                if (UB.XPCalculator == null) return;
                
                // Update checkboxes from settings
                UpdateCheckboxState("XPStrengthAuto", UB.XPCalculator.AutoUpgradeStrength.Value);
                UpdateCheckboxState("XPEnduranceAuto", UB.XPCalculator.AutoUpgradeEndurance.Value);
                UpdateCheckboxState("XPCoordinationAuto", UB.XPCalculator.AutoUpgradeCoordination.Value);
                UpdateCheckboxState("XPQuicknessAuto", UB.XPCalculator.AutoUpgradeQuickness.Value);
                UpdateCheckboxState("XPFocusAuto", UB.XPCalculator.AutoUpgradeFocus.Value);
                UpdateCheckboxState("XPSelfAuto", UB.XPCalculator.AutoUpgradeSelf.Value);
                UpdateCheckboxState("XPHealthAuto", UB.XPCalculator.AutoUpgradeHealth.Value);
                UpdateCheckboxState("XPStaminaAuto", UB.XPCalculator.AutoUpgradeStamina.Value);
                UpdateCheckboxState("XPManaAuto", UB.XPCalculator.AutoUpgradeMana.Value);
                
                // Update settings inputs
                UpdateTextBoxState("XPAutoUpgradeIntervalInput", UB.XPCalculator.AutoUpgradeInterval.Value.ToString());
                
                // Update enabled checkbox
                UpdateCheckboxState("XPAutoUpgradeEnabled", UB.XPCalculator.AutoUpgradeEnabled.Value);
                
                // Refresh priority list
                RefreshPriorityList();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void RefreshPriorityList() {
            try {
                var priorityList = (HudList)view["XPAutoUpgradePriorityList"];
                if (priorityList == null || UB.XPCalculator == null) return;
                
                priorityList.ClearRows();
                
                // Parse priority order from setting
                var priorityItems = UB.XPCalculator.AutoUpgradePriority.Value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .ToList();
                
                for (int i = 0; i < priorityItems.Count; i++) {
                    var row = priorityList.AddRow();
                    var item = priorityItems[i];
                    
                    // Column 0: Up arrow (only set if not first item)
                    var upIcon = ((HudPictureBox)row[0]);
                    if (i > 0) {
                        upIcon.Image = 0x28FC; // Green up arrow
                    }
                    // Don't set Image at all for first item to avoid pink square
                    
                    // Column 1: Down arrow (only set if not last item)
                    var downIcon = ((HudPictureBox)row[1]);
                    if (i < priorityItems.Count - 1) {
                        downIcon.Image = 0x28FD; // Red down arrow
                    }
                    // Don't set Image at all for last item to avoid pink square
                    
                    // Column 2: Attribute name
                    ((HudStaticText)row[2]).Text = item;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void XPAutoUpgradePriorityList_Click(object sender, int row, int col) {
            try {
                if (UB.XPCalculator == null || row < 0) return;
                
                var priorityItems = UB.XPCalculator.AutoUpgradePriority.Value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .ToList();
                
                if (row >= priorityItems.Count) return;
                
                if (col == 0) {
                    // Up arrow clicked
                    if (row > 0) {
                        var item = priorityItems[row];
                        priorityItems.RemoveAt(row);
                        priorityItems.Insert(row - 1, item);
                        UB.XPCalculator.AutoUpgradePriority.Value = string.Join(",", priorityItems);
                        RefreshPriorityList();
                    }
                } else if (col == 1) {
                    // Down arrow clicked
                    if (row < priorityItems.Count - 1) {
                        var item = priorityItems[row];
                        priorityItems.RemoveAt(row);
                        priorityItems.Insert(row + 1, item);
                        UB.XPCalculator.AutoUpgradePriority.Value = string.Join(",", priorityItems);
                        RefreshPriorityList();
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UpdateCheckboxState(string controlName, bool value) {
            try {
                var checkbox = (HudCheckBox)view[controlName];
                if (checkbox != null && checkbox.Checked != value) {
                    checkbox.Checked = value;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UpdateTextBoxState(string controlName, string value) {
            try {
                var textBox = (HudTextBox)view[controlName];
                if (textBox != null && textBox.Text != value) {
                    textBox.Text = value;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UseXPOnAttribute(string attributeName, int levels) {
            try {
                var character = UB.Core.CharacterFilter;
                if (character == null) {
                    Logger.WriteToChat("Character data not available");
                    return;
                }
                
                // Get real XP cost from XPCalculator
                long xpCost = 0;
                if (UB.XPCalculator?.AttributeData != null) {
                    var attribute = GetAttributeFromName(attributeName);
                    if (attribute != XPCalculator.PropertyAttribute.Undef && UB.XPCalculator.AttributeData.ContainsKey(attribute)) {
                        var data = UB.XPCalculator.AttributeData[attribute];
                        if (levels == 1) {
                            xpCost = data.NextLevelCost;
                        } else {
                            xpCost = EstimateMultiLevelCost(data.NextLevelCost, levels);
                        }
                    }
                }
                
                // Fallback to estimated cost if XPCalculator data not available
                if (xpCost <= 0) {
                    xpCost = CalculateAttributeXPCost(levels);
                }
                
                // Check if we have enough unassigned XP
                var (level, totalXP, unassignedXP) = UB.XPCalculator?.GetCurrentXPData() ?? (0, 0, 0);
                if (unassignedXP > 0 && xpCost > unassignedXP) {
                    Logger.WriteToChat($"Not enough unassigned XP. Need {XPCalculator.FormatXPInBillions(xpCost)}, have {XPCalculator.FormatXPInBillions(unassignedXP)}");
                    return;
                }
                
                // Use the XP command with correct server abbreviations
                string command;
                switch (attributeName.ToLower()) {
                    case "strength":
                        command = $"/attr str {levels}";
                        break;
                    case "endurance":
                        command = $"/attr end {levels}";
                        break;
                    case "coordination":
                        command = $"/attr coo {levels}";
                        break;
                    case "quickness":
                        command = $"/attr qui {levels}";
                        break;
                    case "focus":
                        command = $"/attr foc {levels}";
                        break;
                    case "self":
                        command = $"/attr sel {levels}";
                        break;
                    case "maxhealth":
                        command = $"/attr hea {levels}";
                        break;
                    case "maxstamina":
                        command = $"/attr sta {levels}";
                        break;
                    case "maxmana":
                        command = $"/attr man {levels}";
                        break;
                    default:
                        Logger.WriteToChat($"Unknown attribute: {attributeName}");
                        return;
                }
                
                UB.Core.Actions.InvokeChatParser(command);
                
                Logger.WriteToChat($"Using {XPCalculator.FormatXPInBillions(xpCost)} XP on {attributeName} +{levels}");
                
                // Refresh display after a short delay
                System.Threading.Timer timer = null;
                timer = new System.Threading.Timer((_) => {
                    try {
                        RefreshXPCalculator();
                        timer?.Dispose();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                }, null, 1000, Timeout.Infinite);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error using XP on {attributeName}: {ex.Message}");
            }
        }

        private void UseXPOnVital(string vitalName, int levels) {
            try {
                var character = UB.Core.CharacterFilter;
                if (character == null) {
                    Logger.WriteToChat("Character data not available");
                    return;
                }
                
                // Get real XP cost from XPCalculator
                long xpCost = 0;
                if (UB.XPCalculator?.AttributeData != null) {
                    var attribute = GetAttributeFromName(vitalName);
                    if (attribute != XPCalculator.PropertyAttribute.Undef && UB.XPCalculator.AttributeData.ContainsKey(attribute)) {
                        var data = UB.XPCalculator.AttributeData[attribute];
                        if (levels == 1) {
                            xpCost = data.NextLevelCost;
                        } else {
                            xpCost = EstimateMultiLevelCost(data.NextLevelCost, levels);
                        }
                    }
                }
                
                // Fallback to estimated cost if XPCalculator data not available
                if (xpCost <= 0) {
                    xpCost = CalculateVitalXPCost(levels);
                }
                
                // Check if we have enough unassigned XP
                var (level, totalXP, unassignedXP) = UB.XPCalculator?.GetCurrentXPData() ?? (0, 0, 0);
                if (unassignedXP > 0 && xpCost > unassignedXP) {
                    Logger.WriteToChat($"Not enough unassigned XP. Need {XPCalculator.FormatXPInBillions(xpCost)}, have {XPCalculator.FormatXPInBillions(unassignedXP)}");
                    return;
                }
                
                // Use the XP command with correct server abbreviations
                string command;
                switch (vitalName.ToLower()) {
                    case "maxhealth":
                        command = $"/attr hea {levels}";
                        break;
                    case "maxstamina":
                        command = $"/attr sta {levels}";
                        break;
                    case "maxmana":
                        command = $"/attr man {levels}";
                        break;
                    default:
                        Logger.WriteToChat($"Unknown vital: {vitalName}");
                        return;
                }
                
                UB.Core.Actions.InvokeChatParser(command);
                
                Logger.WriteToChat($"Using {XPCalculator.FormatXPInBillions(xpCost)} XP on {vitalName} +{levels}");
                
                // Refresh display after a short delay
                System.Threading.Timer timer = null;
                timer = new System.Threading.Timer((_) => {
                    try {
                        RefreshXPCalculator();
                        timer?.Dispose();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                }, null, 1000, Timeout.Infinite);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error using XP on {vitalName}: {ex.Message}");
            }
        }

        private long CalculateAttributeXPCost(int levels) {
            // Simple XP cost calculation for attributes
            return levels * 1000000; // 1M XP per level
        }

        private long CalculateVitalXPCost(int levels) {
            // Simple XP cost calculation for vitals
            return levels * 500000; // 500K XP per level
        }


        private void UpdateConversionRatesList() {
            try {
                var conversionRatesList = (VirindiViewService.Controls.HudList)view["ConversionRatesList"];
                if (conversionRatesList != null && UB.StatusHUD != null) {
                    // Store current selection before clearing
                    int currentSelectedRow = selectedConversionRow;
                    string selectedItemName = "";
                    
                    if (currentSelectedRow >= 0 && currentSelectedRow < conversionRatesList.RowCount) {
                        var selectedRow = conversionRatesList[currentSelectedRow];
                        selectedItemName = ((VirindiViewService.Controls.HudStaticText)selectedRow[0]).Text;
                    }
                    
                    conversionRatesList.ClearRows();
                    var conversions = UB.StatusHUD.GetItemConversions();
                    
                    int newSelectedRow = -1;
                    int rowIndex = 0;
                    
                    foreach (var conversion in conversions) {
                        var row = conversionRatesList.AddRow();
                        ((VirindiViewService.Controls.HudStaticText)row[0]).Text = conversion.Key;
                        ((VirindiViewService.Controls.HudStaticText)row[1]).Text = $"{conversion.Value.ItemsPerConversion} -> {conversion.Value.CoinsPerConversion} coins";
                        ((VirindiViewService.Controls.HudStaticText)row[2]).Text = $"{conversion.Value.CoinsPerItem:F2} coins/item";
                        
                        // Restore highlighting if this was the previously selected item
                        if (conversion.Key == selectedItemName) {
                            ((VirindiViewService.Controls.HudStaticText)row[0]).TextColor = System.Drawing.Color.Yellow;
                            ((VirindiViewService.Controls.HudStaticText)row[1]).TextColor = System.Drawing.Color.Yellow;
                            ((VirindiViewService.Controls.HudStaticText)row[2]).TextColor = System.Drawing.Color.Yellow;
                            newSelectedRow = rowIndex;
                        }
                        
                        rowIndex++;
                    }
                    
                    // Update the selected row index
                    selectedConversionRow = newSelectedRow;
                }
            }
            catch (Exception ex) {
                Logger.Debug($"Error updating conversion rates list: {ex.Message}");
            }
        }

        private void UpdateTrackingSummary() {
            try {
                var sessionSummary = (VirindiViewService.Controls.HudStaticText)view["SessionSummary"];
                if (sessionSummary != null && UB.StatusHUD != null) {
                    var summary = UB.StatusHUD.GetTrackingSummary();
                    sessionSummary.Text = summary;
                }
            }
            catch (Exception ex) {
                Logger.Debug($"UpdateTrackingSummary FAILED: {ex.Message}");
            }
        }

        private void SetupTrackingPage() {
            Logger.Debug("SetupTrackingPage called");
            try {
                // Get UI controls for adding conversions
                var itemNameInput = (VirindiViewService.Controls.HudTextBox)view["ItemNameInput"];
                var conversionItemsInput = (VirindiViewService.Controls.HudTextBox)view["ConversionItemsInput"];
                var conversionCoinsInput = (VirindiViewService.Controls.HudTextBox)view["ConversionCoinsInput"];
                var addConversionButton = (VirindiViewService.Controls.HudButton)view["AddConversionButton"];

                // Get UI controls for display
                var autoTrackingInfo = (VirindiViewService.Controls.HudStaticText)view["AutoTrackingInfo"];

                // Get display controls
                var conversionRatesList = (VirindiViewService.Controls.HudList)view["ConversionRatesList"];
                var removeConversionButton = (VirindiViewService.Controls.HudButton)view["RemoveConversionButton"];
                var sessionSummary = (VirindiViewService.Controls.HudStaticText)view["SessionSummary"];

                if (itemNameInput == null || conversionItemsInput == null || conversionCoinsInput == null || addConversionButton == null ||
                    conversionRatesList == null || removeConversionButton == null || sessionSummary == null) {
                    Logger.Debug("Some tracking UI controls not found in SetupTrackingPage");
                    Logger.Debug($"Controls found: ItemNameInput={itemNameInput != null}, ItemsInput={conversionItemsInput != null}, CoinsInput={conversionCoinsInput != null}, AddButton={addConversionButton != null}, List={conversionRatesList != null}, RemoveButton={removeConversionButton != null}, Summary={sessionSummary != null}");
                    return;
                }

                // Add conversion button handler
                Logger.Debug("Setting up Add Conversion button handler");
                addConversionButton.Hit += (s, e) => {
                    try {
                        Logger.WriteToChat("Add conversion button clicked");
                        var itemName = itemNameInput.Text.Trim();
                        if (int.TryParse(conversionItemsInput.Text, out int items) && 
                            int.TryParse(conversionCoinsInput.Text, out int coins) && 
                            !string.IsNullOrEmpty(itemName) && items > 0 && coins > 0) {
                            
                            if (UB.StatusHUD != null) {
                                UB.StatusHUD.AddItemConversion(itemName, items, coins);
                                Logger.WriteToChat($"Added conversion: {items} {itemName} = {coins} coins");

                                // Clear inputs
                                itemNameInput.Text = "";
                                conversionItemsInput.Text = "100";
                                conversionCoinsInput.Text = "10";

                                // Refresh displays
                                UpdateConversionRatesList();
                            }
                            else {
                                Logger.WriteToChat("StatusHUD is not available");
                            }
                        }
                        else {
                            Logger.WriteToChat("Please enter valid positive numbers for items and coins");
                        }
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"Failed to add conversion: {ex.Message}");
                        Logger.Debug($"Exception details: {ex}");
                    }
                };

                // Remove conversion button handler
                removeConversionButton.Hit += (s, e) => {
                    try {
                        Logger.Debug("Remove conversion button clicked");
                        if (selectedConversionRow >= 0 && selectedConversionRow < conversionRatesList.RowCount) {
                            var selectedRow = conversionRatesList[selectedConversionRow];
                            var itemName = ((VirindiViewService.Controls.HudStaticText)selectedRow[0]).Text;

                            if (UB.StatusHUD != null) {
                                UB.StatusHUD.RemoveItemConversion(itemName);
                                Logger.WriteToChat($"Removed conversion for: {itemName}");

                                // Reset selection and refresh displays
                                selectedConversionRow = -1;
                                UpdateConversionRatesList();
                            }
                        }
                        else {
                            Logger.WriteToChat("Please select an item from the list to remove");
                        }
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"Failed to remove conversion: {ex.Message}");
                        Logger.Debug($"Exception details: {ex}");
                    }
                };

                // Add click handler to track selection and highlight
                conversionRatesList.Click += (s, row, col) => {
                    try {
                        // Clear previous selection highlight
                        if (selectedConversionRow >= 0 && selectedConversionRow < conversionRatesList.RowCount) {
                            var previousRow = conversionRatesList[selectedConversionRow];
                            ((VirindiViewService.Controls.HudStaticText)previousRow[0]).TextColor = System.Drawing.Color.White;
                            ((VirindiViewService.Controls.HudStaticText)previousRow[1]).TextColor = System.Drawing.Color.White;
                            ((VirindiViewService.Controls.HudStaticText)previousRow[2]).TextColor = System.Drawing.Color.White;
                        }

                        // Highlight selected row
                        var selectedRow = conversionRatesList[row];
                        ((VirindiViewService.Controls.HudStaticText)selectedRow[0]).TextColor = System.Drawing.Color.Yellow;
                        ((VirindiViewService.Controls.HudStaticText)selectedRow[1]).TextColor = System.Drawing.Color.Yellow;
                        ((VirindiViewService.Controls.HudStaticText)selectedRow[2]).TextColor = System.Drawing.Color.Yellow;

                        selectedConversionRow = row;
                        Logger.Debug($"Selected conversion row: {row}");
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Error handling list click: {ex.Message}");
                    }
                };

                // Initial population and updates
                UpdateConversionRatesList();
                UpdateTrackingSummary();
                Logger.Debug("Tracking page setup completed");
            }
            catch (Exception ex) {
                Logger.Debug($"SetupTrackingPage FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void SetupSplitArrowPage() {
            try {
                Logger.Debug("SetupSplitArrowPage called");

                // Get UI controls
                splitArrowTargetInput = (HudTextBox)view["SplitArrowTargetInput"];
                splitArrowScanButton = (HudButton)view["SplitArrowScanButton"];
                splitArrowStartButton = (HudButton)view["SplitArrowStartButton"];
                splitArrowStopButton = (HudButton)view["SplitArrowStopButton"];
                splitArrowRemoveButton = (HudButton)view["SplitArrowRemoveButton"];
                splitArrowDmgTypeCombo = (HudCombo)view["SplitArrowDmgTypeCombo"];
                splitArrowIgnoreImbuedCheck = (HudCheckBox)view["SplitArrowIgnoreImbuedCheck"];
                splitArrowWeaponList = (HudList)view["SplitArrowWeaponList"];
                splitArrowStatus = (HudStaticText)view["SplitArrowStatus"];

                if (splitArrowTargetInput == null || splitArrowScanButton == null || 
                    splitArrowStartButton == null || splitArrowStopButton == null ||
                    splitArrowRemoveButton == null || splitArrowDmgTypeCombo == null ||
                    splitArrowIgnoreImbuedCheck == null ||
                    splitArrowWeaponList == null || splitArrowStatus == null) {
                    Logger.Debug("Some split arrow UI controls not found");
                    return;
                }

                // Populate damage type combo
                PopulateSplitArrowDmgTypeCombo();

                // Load saved target split value
                splitArrowTargetInput.Text = UB.Leaftide.SplitArrowTarget.Value.ToString();

                // Save target split value when changed
                splitArrowTargetInput.LostFocus += (s, e) => {
                    try {
                        if (int.TryParse(splitArrowTargetInput.Text, out int targetSplits)) {
                            if (targetSplits >= 0 && targetSplits <= 10) {
                                UB.Leaftide.SplitArrowTarget.Value = targetSplits;
                                Logger.Debug($"[SplitArrow] Saved target split value: {targetSplits}");
                            }
                        }
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                };

                // Load saved ignore imbued setting
                splitArrowIgnoreImbuedCheck.Checked = UB.Leaftide.SplitArrowIgnoreImbued.Value;

                // Save ignore imbued setting when changed
                splitArrowIgnoreImbuedCheck.Change += (s, e) => {
                    try {
                        UB.Leaftide.SplitArrowIgnoreImbued.Value = splitArrowIgnoreImbuedCheck.Checked;
                        Logger.Debug($"[SplitArrow] Ignore imbued set to: {splitArrowIgnoreImbuedCheck.Checked}");
                        // Auto-rescan when this changes
                        if (splitArrowWeaponList.RowCount > 0) {
                            ScanForSplitArrowWeapons();
                        }
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                };

                // Scan button handler
                splitArrowScanButton.Hit += (s, e) => {
                    try {
                        ScanForSplitArrowWeapons();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                        UpdateSplitArrowStatus($"Error: {ex.Message}", Color.Red);
                    }
                };

                // Start button handler
                splitArrowStartButton.Hit += (s, e) => {
                    try {
                        StartSplitArrowImbuing();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                        UpdateSplitArrowStatus($"Error: {ex.Message}", Color.Red);
                    }
                };

                // Stop button handler
                splitArrowStopButton.Hit += (s, e) => {
                    try {
                        StopSplitArrowImbuing();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                };

                // Remove button handler
                splitArrowRemoveButton.Hit += (s, e) => {
                    try {
                        RemoveSelectedSplitArrowWeapon();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                        UpdateSplitArrowStatus($"Error removing weapon: {ex.Message}", Color.Red);
                    }
                };

                // List click handler (for selecting items)
                splitArrowWeaponList.Click += (sender, row, col) => {
                    try {
                        if (row >= 0 && row < splitArrowWeaponList.RowCount) {
                            selectedSplitArrowRow = row;
                            var rowData = splitArrowWeaponList[row];
                            var weaponIdText = ((HudStaticText)rowData[6]).Text;
                            if (int.TryParse(weaponIdText, out int weaponId)) {
                                UB.Core.Actions.SelectItem(weaponId);
                            }
                            Logger.Debug($"Selected split arrow weapon row: {row}");
                        }
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Error handling weapon list click: {ex.Message}");
                    }
                };

                Logger.Debug("Split arrow page setup completed");
            }
            catch (Exception ex) {
                Logger.Debug($"SetupSplitArrowPage FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void SetupJewelryPage() {
            try {

                // Get UI controls
                jewelryCopperCheck = (HudCheckBox)view["JewelryCopperCheck"];
                jewelrySilverCheck = (HudCheckBox)view["JewelrySilverCheck"];
                jewelryGreenJadeCheck = (HudCheckBox)view["JewelryGreenJadeCheck"];
                jewelryTourmalineCheck = (HudCheckBox)view["JewelryTourmalineCheck"];
                jewelryScanButton = (HudButton)view["JewelryScanButton"];
                jewelryStartButton = (HudButton)view["JewelryStartButton"];
                jewelryStopButton = (HudButton)view["JewelryStopButton"];
                jewelryItemList = (HudList)view["JewelryItemList"];
                jewelryStatus = (HudStaticText)view["JewelryStatus"];

                if (jewelryCopperCheck == null || jewelrySilverCheck == null || 
                    jewelryGreenJadeCheck == null || jewelryTourmalineCheck == null ||
                    jewelryScanButton == null || jewelryStartButton == null || 
                    jewelryStopButton == null || jewelryItemList == null || 
                    jewelryStatus == null) {
                    Logger.Debug("Some jewelry UI controls not found");
                    return;
                }

                // Load saved checkbox selections
                jewelryCopperCheck.Checked = UB.Leaftide.JewelryCopperSelected.Value;
                jewelrySilverCheck.Checked = UB.Leaftide.JewelrySilverSelected.Value;
                jewelryGreenJadeCheck.Checked = UB.Leaftide.JewelryGreenJadeSelected.Value;
                jewelryTourmalineCheck.Checked = UB.Leaftide.JewelryTourmalineSelected.Value;

                // Save checkbox selections when changed
                jewelryCopperCheck.Change += (s, e) => {
                    UB.Leaftide.JewelryCopperSelected.Value = jewelryCopperCheck.Checked;
                };
                jewelrySilverCheck.Change += (s, e) => {
                    UB.Leaftide.JewelrySilverSelected.Value = jewelrySilverCheck.Checked;
                };
                jewelryGreenJadeCheck.Change += (s, e) => {
                    UB.Leaftide.JewelryGreenJadeSelected.Value = jewelryGreenJadeCheck.Checked;
                };
                jewelryTourmalineCheck.Change += (s, e) => {
                    UB.Leaftide.JewelryTourmalineSelected.Value = jewelryTourmalineCheck.Checked;
                };

                // Scan button handler
                jewelryScanButton.Hit += (s, e) => {
                    try {
                        ScanForJewelry();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                        UpdateJewelryStatus($"Error: {ex.Message}", Color.Red);
                    }
                };

                // Start button handler
                jewelryStartButton.Hit += (s, e) => {
                    try {
                        StartJewelryImbuing();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                        UpdateJewelryStatus($"Error: {ex.Message}", Color.Red);
                    }
                };

                // Stop button handler
                jewelryStopButton.Hit += (s, e) => {
                    try {
                        StopJewelryImbuing();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                };

                // List click handler (for selecting items or deleting)
                jewelryItemList.Click += (sender, row, col) => {
                    try {
                        if (row >= 0 && row < jewelryItemList.RowCount) {
                            var rowData = jewelryItemList[row];
                            var itemIdText = ((HudStaticText)rowData[7]).Text; // ItemID is now column 7
                            if (!int.TryParse(itemIdText, out int itemId)) return;
                            
                            if (col == 0) {
                                // Delete icon clicked - remove item from list
                                RemoveJewelryItem(itemId, row);
                            } else if (col == 1) {
                                // Item name clicked - select item in game
                                UB.Core.Actions.SelectItem(itemId);
                                selectedJewelryRow = row;
                                Logger.Debug($"Selected jewelry row: {row}, item: {itemId}");
                            }
                        }
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Error handling jewelry list click: {ex.Message}");
                    }
                };
            }
            catch (Exception ex) {
                Logger.Debug($"SetupJewelryPage FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void ScanForJewelry() {
            try {
                // Check if at least one material is selected
                if (!jewelryCopperCheck.Checked && !jewelrySilverCheck.Checked && 
                    !jewelryGreenJadeCheck.Checked && !jewelryTourmalineCheck.Checked) {
                    UpdateJewelryStatus("Please select at least one material to apply.", Color.Red);
                    return;
                }

                // Check if jewelry is running
                if (isJewelryRunning) {
                    // Check for active jewelry jobs in queue
                    if (UB.AutoTinker.HasActiveJewelryJobs()) {
                        UpdateJewelryStatus("Jewelry imbuing is in progress. Stop it first.", Color.Orange);
                        return; // Block scanning
                    }
                    else {
                        // Jobs finished but flag wasn't reset - fix it
                        isJewelryRunning = false;
                        UnsubscribeFromJewelryTinkerEvents();
                    }
                }

                // Check if split arrow is running
                if (isSplitArrowRunning) {
                    UpdateJewelryStatus("Split arrow imbuing is running. Stop it first.", Color.Orange);
                    return; // Block scanning
                }

                UpdateJewelryStatus("Scanning inventory for jewelry...", Color.Yellow);
                jewelryItemList.ClearRows();
                jewelryItemsToId.Clear();
                jewelryJobs.Clear();
                jewelryProgress.Clear(); // Reset progress tracking

                // Get all jewelry items from inventory
                var inventory = UB.Core.WorldFilter.GetInventory();
                var jewelryItems = inventory.Where(item => item.ObjectClass == ObjectClass.Jewelry).ToList();

                if (!jewelryItems.Any()) {
                    UpdateJewelryStatus("No jewelry items found in inventory.", Color.Orange);
                    return;
                }

                // Add items that need ID to the list
                foreach (var item in jewelryItems) {
                    if (!item.HasIdData) {
                        jewelryItemsToId.Add(item.Id);
                    }
                }

                // If we need to ID items, do that first
                if (jewelryItemsToId.Any()) {
                    UpdateJewelryStatus($"Identifying {jewelryItemsToId.Count} jewelry items...", Color.Yellow);
                    new Assessor.Job(UB.Assessor, ref jewelryItemsToId, (_) => { }, () => {
                        PopulateJewelryList(jewelryItems);
                    });
                }
                else {
                    PopulateJewelryList(jewelryItems);
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateJewelryStatus($"Error scanning: {ex.Message}", Color.Red);
            }
        }

        private void PopulateJewelryList(List<WorldObject> jewelryItems) {
            try {
                UpdateJewelryStatus("Analyzing jewelry items...", Color.Yellow);
                jewelryItemList.ClearRows();
                jewelryJobs.Clear();
                jewelryProgress.Clear(); // Reset progress tracking

                // Get selected materials
                var selectedMaterials = new List<int>();
                if (jewelryCopperCheck.Checked) selectedMaterials.Add(UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID);
                if (jewelrySilverCheck.Checked) selectedMaterials.Add(UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID);
                if (jewelryGreenJadeCheck.Checked) selectedMaterials.Add(UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID);
                if (jewelryTourmalineCheck.Checked) selectedMaterials.Add(UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID);

                if (!selectedMaterials.Any()) {
                    UpdateJewelryStatus("No materials selected.", Color.Red);
                    return;
                }

                // Count available salvage for selected materials (full bags only - 100 uses)
                const int MAX_SALVAGE_USES = 100;
                var inventory = UB.Core.WorldFilter.GetInventory();
                var salvageCounts = new Dictionary<int, int>();
                foreach (var materialId in selectedMaterials) {
                    int count = inventory.Count(item =>
                        item.ObjectClass == ObjectClass.Salvage &&
                        item.Values(LongValueKey.Material, 0) == materialId &&
                        item.Values(LongValueKey.UsesRemaining, 0) == MAX_SALVAGE_USES);
                    salvageCounts[materialId] = count;
                }

                int itemsNeedingImbues = 0;
                int itemsWithAllImbues = 0;
                var totalImbuesNeeded = new Dictionary<int, int>(); // materialId -> count needed

                // Only check properties on items that are fully identified
                // Exclude trinkets (compass, goggles, scarab, watch) as they cannot have these imbues applied
                // Only include items with workmanship (loot-gen items)
                var identifiedItems = jewelryItems
                    .Where(item => item.HasIdData)
                    .Where(item => {
                        // Check workmanship first (loot-gen items only)
                        long workmanship = item.Values(LongValueKey.Workmanship, 0);
                        if (workmanship <= 0) {
                            Logger.Debug($"[JewelryScan] Excluding {Util.GetObjectName(item.Id)} - no workmanship (not loot-gen)");
                            return false;
                        }
                        
                        // Check if trinket
                        string itemName = Util.GetObjectName(item.Id).ToLowerInvariant();
                        bool isTrinket = itemName.Contains("compass") || 
                                        itemName.Contains("goggles") || 
                                        itemName.Contains("scarab") ||
                                        itemName.Contains("watch") ||
                                        (itemName.Contains("top") && !itemName.Contains("topaz")) || // Exclude "top" but not "topaz"
                                        itemName.Contains("puzzle box");
                        if (isTrinket) {
                            Logger.Debug($"[JewelryScan] Excluding trinket: {Util.GetObjectName(item.Id)}");
                        }
                        return !isTrinket;
                    })
                    .ToList();
                Logger.Debug($"[JewelryScan] Checking {identifiedItems.Count} identified items with workmanship out of {jewelryItems.Count} total items (excluded trinkets and non-loot-gen)");
                
                foreach (var item in identifiedItems) {
                    // Skip equipped items - they cannot be imbued
                    if (item.Values(LongValueKey.EquippedSlots, 0) > 0) {
                        Logger.Debug($"[JewelryScan] Excluding equipped item: {Util.GetObjectName(item.Id)}");
                        continue;
                    }
                    
                    var needsList = new List<string>();
                    var hasList = new List<string>();
                    var materialsToApply = new List<int>();

                    foreach (var materialId in selectedMaterials) {
                        string materialName = GetMaterialName(materialId);
                        bool needsThisMaterial = false;
                        
                        // Check property values directly:
                        // Copper = Damage Rating (property 370) - needs if != 2
                        // Silver = Critical Damage Rating (property 374) - needs if != 2
                        // Green Jade = Damage Reduction (property 371) - needs if != 2
                        // Tourmaline = Critical Damage Reduction (property 375) - needs if != 2
                        switch (materialId) {
                            case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID:
                                // Damage Rating - check property 370
                                long damageRating = item.Values((LongValueKey)370, 0);
                                needsThisMaterial = (damageRating != 2);
                                Logger.Debug($"[JewelryScan] {Util.GetObjectName(item.Id)}: property 370 (Damage Rating) = {damageRating}, needs Copper = {needsThisMaterial}");
                                break;
                            case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID:
                                // Critical Damage Rating - check property 374
                                long critDamageRating = item.Values((LongValueKey)374, 0);
                                needsThisMaterial = (critDamageRating != 2);
                                Logger.Debug($"[JewelryScan] {Util.GetObjectName(item.Id)}: property 374 (Crit Damage Rating) = {critDamageRating}, needs Silver = {needsThisMaterial}");
                                break;
                            case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID:
                                // Damage Reduction - check property 371
                                long damageReduction = item.Values((LongValueKey)371, 0);
                                needsThisMaterial = (damageReduction != 2);
                                Logger.Debug($"[JewelryScan] {Util.GetObjectName(item.Id)}: property 371 (Damage Reduction) = {damageReduction}, needs Green Jade = {needsThisMaterial}");
                                break;
                            case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID:
                                // Critical Damage Reduction - check property 375
                                long critDamageReduction = item.Values((LongValueKey)375, 0);
                                needsThisMaterial = (critDamageReduction != 2);
                                Logger.Debug($"[JewelryScan] {Util.GetObjectName(item.Id)}: property 375 (Crit Damage Reduction) = {critDamageReduction}, needs Tourmaline = {needsThisMaterial}");
                                if (UB.Plugin.Debug) {
                                    Logger.Debug($"Tourmaline check for {Util.GetObjectName(item.Id)}: property 375 (Crit Damage Reduction) = {critDamageReduction}, needs = {needsThisMaterial}");
                                }
                                break;
                            default:
                                // For other materials (Amethyst, Hematite, Serpentine), use the existing check
                                needsThisMaterial = !UtilityBelt.Lib.Tinker.LeaftideImbueHelper.HasSpecificLeaftideImbue(item, materialId);
                                break;
                        }
                        
                        if (needsThisMaterial) {
                            // Item doesn't have this material - add to needs list
                            needsList.Add(materialName);
                            materialsToApply.Add(materialId);
                        }
                        else {
                            // Item already has this material
                            hasList.Add(materialName);
                        }
                    }

                    // Only add item to list if it needs at least one material
                    if (materialsToApply.Any()) {
                        // Sort materials by priority: Silver (1st), Copper (2nd), Green Jade (3rd), Tourmaline (4th)
                        materialsToApply = materialsToApply.OrderBy(mid => GetMaterialPriority(mid)).ToList();
                        
                        // Check if salvage is available for any of the required materials
                        bool hasAnySalvage = false;
                        var inventoryForCheck = UB.Core.WorldFilter.GetInventory();
                        foreach (var materialId in materialsToApply) {
                            bool hasSalvage = inventoryForCheck.Any(wo =>
                                wo.ObjectClass == ObjectClass.Salvage &&
                                wo.Values(LongValueKey.Material, 0) == materialId &&
                                wo.Values(LongValueKey.UsesRemaining, 0) == MAX_SALVAGE_USES);
                            if (hasSalvage) {
                                hasAnySalvage = true;
                                break;
                            }
                        }
                        
                        // Count imbues needed per material
                        foreach (var materialId in materialsToApply) {
                            if (!totalImbuesNeeded.ContainsKey(materialId)) {
                                totalImbuesNeeded[materialId] = 0;
                            }
                            totalImbuesNeeded[materialId]++;
                        }
                        
                        var row = jewelryItemList.AddRow();
                        
                        // Column 0: Delete icon
                        ((HudPictureBox)row[0]).Image = 0x060011F8; // Red X delete icon
                        
                        // Column 1: Item name
                        ((HudStaticText)row[1]).Text = Util.GetObjectName(item.Id);
                        
                        // Columns 2-5: Material columns (Copper, Silver, GreenJade, Tourmaline)
                        // White = not attempted, Green = applied, Red = failed
                        var copperCol = ((HudStaticText)row[2]);
                        var silverCol = ((HudStaticText)row[3]);
                        var greenJadeCol = ((HudStaticText)row[4]);
                        var tourmalineCol = ((HudStaticText)row[5]);
                        
                        // Set initial values based on what's needed
                        copperCol.Text = materialsToApply.Contains(UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID) ? "Cop" : "";
                        copperCol.TextColor = System.Drawing.Color.White;
                        silverCol.Text = materialsToApply.Contains(UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID) ? "Sil" : "";
                        silverCol.TextColor = System.Drawing.Color.White;
                        greenJadeCol.Text = materialsToApply.Contains(UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID) ? "GJ" : "";
                        greenJadeCol.TextColor = System.Drawing.Color.White;
                        tourmalineCol.Text = materialsToApply.Contains(UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID) ? "Tour" : "";
                        tourmalineCol.TextColor = System.Drawing.Color.White;
                        
                        // Column 6: Status
                        var statusText = ((HudStaticText)row[6]);
                        if (!hasAnySalvage) {
                            statusText.Text = "No Salv";
                            statusText.TextColor = System.Drawing.Color.Orange;
                        } else {
                            statusText.Text = "Ready";
                            statusText.TextColor = System.Drawing.Color.White;
                        }
                        
                        // Column 7: ItemID (hidden)
                        ((HudStaticText)row[7]).Text = item.Id.ToString();
                        
                        jewelryJobs[item.Id] = materialsToApply;
                        
                        // Initialize progress tracking for this item
                        jewelryProgress[item.Id] = new ItemProgress {
                            ItemId = item.Id,
                            OriginalMaterials = new List<int>(materialsToApply),
                            Status = hasAnySalvage ? "Ready" : "No Salv"
                        };
                        
                        itemsNeedingImbues++;
                    }
                    else {
                        // Item already has all selected materials - don't show in list
                        itemsWithAllImbues++;
                    }
                }

                // Build status message similar to split arrow
                if (itemsNeedingImbues == 0) {
                    UpdateJewelryStatus($"All {itemsWithAllImbues} jewelry item(s) already have the selected materials applied.", Color.LimeGreen);
                }
                else {
                    // Calculate total imbues needed
                    int totalImbuesNeededCount = totalImbuesNeeded.Values.Sum();
                    
                    // Build material list in priority order (only show materials that are needed)
                    var materialStatusList = new List<string>();
                    bool hasEnough = true;
                    bool hasAny = false;
                    
                    foreach (var materialId in selectedMaterials.OrderBy(mid => GetMaterialPriority(mid))) {
                        int needed = totalImbuesNeeded.ContainsKey(materialId) ? totalImbuesNeeded[materialId] : 0;
                        if (needed > 0) {
                            hasAny = true;
                            int have = salvageCounts.ContainsKey(materialId) ? salvageCounts[materialId] : 0;
                            string materialName = GetMaterialName(materialId);
                            string status = $"{materialName}: {have} bags";
                            
                            if (have < needed) {
                                status += $" (need {needed - have} more!)";
                                hasEnough = false;
                            }
                            materialStatusList.Add(status);
                        }
                    }
                    
                    string statusMsg = $"Found {itemsNeedingImbues} item(s) needing {totalImbuesNeededCount} imbues. ";
                    statusMsg += string.Join(", ", materialStatusList);
                    
                    // Determine color and add suffix
                    if (!hasAny) {
                        statusMsg += " (NONE - cannot start!)";
                        UpdateJewelryStatus(statusMsg, Color.Red);
                    }
                    else if (hasEnough) {
                        statusMsg += " (enough)";
                        UpdateJewelryStatus(statusMsg, Color.LimeGreen);
                    }
                    else {
                        UpdateJewelryStatus(statusMsg, Color.Orange);
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateJewelryStatus($"Error populating list: {ex.Message}", Color.Red);
            }
        }

        private int GetMaterialPriority(int materialId) {
            // Priority order: Silver (1st), Copper (2nd), Green Jade (3rd), Tourmaline (4th)
            // Lower number = higher priority
            switch (materialId) {
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID:
                    return 1;
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID:
                    return 2;
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID:
                    return 3;
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID:
                    return 4;
                default:
                    return 99; // Other materials go last
            }
        }

        private string GetMaterialName(int materialId) {
            switch (materialId) {
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID:
                    return "Cop";
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID:
                    return "Sil";
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID:
                    return "GJ";
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID:
                    return "Tour";
                default:
                    return "Unk";
            }
        }

        private void StartJewelryImbuing() {
            try {
                if (jewelryJobs.Count == 0) {
                    UpdateJewelryStatus("No jewelry items to process. Click 'Scan Jewelry' first.", Color.Red);
                    return;
                }

                if (isJewelryRunning) {
                    UpdateJewelryStatus("Jewelry imbuing is already running.", Color.Orange);
                    return;
                }

                if (isSplitArrowRunning) {
                    UpdateJewelryStatus("Split arrow imbuing is running. Stop it first.", Color.Orange);
                    return;
                }

                // Build jobs for AutoTinker
                var tinkerJobs = new List<Tuple<int, int>>(); // itemId, materialId
                foreach (var kvp in jewelryJobs) {
                    foreach (var materialId in kvp.Value) {
                        tinkerJobs.Add(new Tuple<int, int>(kvp.Key, materialId));
                    }
                }

                if (!tinkerJobs.Any()) {
                    UpdateJewelryStatus("No jobs to process.", Color.Red);
                    return;
                }

                // Subscribe to tinker events for UI updates
                SubscribeToJewelryTinkerEvents();

                // Queue jobs through AutoTinker and auto-start them
                QueueJewelryImbues(tinkerJobs, autoStart: true);
                isJewelryRunning = true;
                UpdateJewelryStatus($"Started imbuing {jewelryJobs.Count} jewelry item(s)...", Color.LimeGreen);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateJewelryStatus($"Error starting: {ex.Message}", Color.Red);
            }
        }

        private void QueueJewelryImbues(List<Tuple<int, int>> jobs, bool autoStart = true) {
            try {
                Logger.Debug($"Jewelry: Queuing {jobs.Count} imbue job(s)...");
                var itemsBeingQueued = new HashSet<int>(jobs.Select(j => j.Item1));
                
                UB.AutoTinker.QueueJewelryImbues(jobs, autoStart);
                
                if (autoStart) {
                    // Small delay to let jobs be created
                    System.Threading.Thread.Sleep(50);
                    
                    // Check which items actually got jobs
                    var itemsWithJobs = UB.AutoTinker.GetQueuedJewelryItemIds();
                    
                    // Mark items that didn't get jobs as "Out of Salv"
                    foreach (var itemId in itemsBeingQueued) {
                        if (!itemsWithJobs.Contains(itemId) && jewelryProgress.ContainsKey(itemId)) {
                            var progress = jewelryProgress[itemId];
                            if (progress.Status == "Ready") {
                                progress.Status = "Out of Salv";
                                UpdateJewelryItemStatus(itemId);
                            }
                        }
                    }
                    
                    UpdateJewelryStatus($"Started processing {jobs.Count} job(s)...", Color.LimeGreen);
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateJewelryStatus($"Error queuing imbues: {ex.Message}", Color.Red);
                throw;
            }
        }

        private void StopJewelryImbuing() {
            try {
                if (!isJewelryRunning) {
                    UpdateJewelryStatus("Jewelry imbuing is not running.", Color.Orange);
                    return;
                }

                UB.AutoTinker.StopTinkering();
                UnsubscribeFromJewelryTinkerEvents();
                isJewelryRunning = false;
                UpdateJewelryStatus("Stopped jewelry imbuing.", Color.Yellow);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void RemoveJewelryItem(int itemId, int rowIndex) {
            try {
                // Remove from jobs dictionary
                if (jewelryJobs.ContainsKey(itemId)) {
                    jewelryJobs.Remove(itemId);
                }
                
                // Remove from progress tracking
                if (jewelryProgress.ContainsKey(itemId)) {
                    jewelryProgress.Remove(itemId);
                }
                
                // Remove from UI list
                if (jewelryItemList != null && rowIndex >= 0 && rowIndex < jewelryItemList.RowCount) {
                    jewelryItemList.RemoveRow(rowIndex);
                }
                
                Logger.Debug($"Removed jewelry item {itemId} from list");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat("Error removing jewelry item from list.");
            }
        }

        private void SubscribeToJewelryTinkerEvents() {
            try {
                Logger.Debug("[JewelryUI] Subscribing to jewelry tinker events");
                UB.Core.RenderFrame += UpdateJewelryProgress;
                UB.Core.RenderFrame += ProcessUIUpdateQueue;
                UB.AutoTinker.JewelryTinkerJobChanged += JewelryTinkerJob_Changed;
                UB.AutoTinker.JewelryTinkerJobFinished += JewelryTinkerJob_Finished;
                Logger.Debug("[JewelryUI] Successfully subscribed to jewelry tinker events");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"[JewelryUI] Error subscribing to events: {ex.Message}");
            }
        }

        private void UnsubscribeFromJewelryTinkerEvents() {
            try {
                UB.Core.RenderFrame -= UpdateJewelryProgress;
                UB.Core.RenderFrame -= ProcessUIUpdateQueue;
                UB.AutoTinker.JewelryTinkerJobChanged -= JewelryTinkerJob_Changed;
                UB.AutoTinker.JewelryTinkerJobFinished -= JewelryTinkerJob_Finished;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void JewelryTinkerJob_Changed(string itemName, int salvageID, bool succeeded, int itemID) {
            try {
                Logger.Debug($"[JewelryUI] TinkerJob_Changed: itemName={itemName}, salvageID={salvageID}, succeeded={succeeded}, itemID={itemID}, progressCount={jewelryProgress.Count}");
                
                // Find the item by ID first (most reliable), then fall back to name matching
                ItemProgress progressEntry = null;
                
                if (itemID != 0 && jewelryProgress.ContainsKey(itemID)) {
                    progressEntry = jewelryProgress[itemID];
                    Logger.Debug($"[JewelryUI] Found progress entry by itemID={itemID}");
                }
                else {
                    // Fall back to name matching
                    progressEntry = jewelryProgress.Values.FirstOrDefault(p => {
                        var item = UB.Core.WorldFilter[p.ItemId];
                        if (item == null) return false;
                        // Check if item name matches or if the event itemName contains the item name (or vice versa)
                        bool nameMatch = string.Equals(item.Name, itemName, StringComparison.OrdinalIgnoreCase) ||
                                        itemName.Contains(item.Name, StringComparison.OrdinalIgnoreCase) ||
                                        item.Name.Contains(itemName, StringComparison.OrdinalIgnoreCase);
                        return nameMatch;
                    });
                    
                    if (progressEntry != null) {
                        Logger.Debug($"[JewelryUI] Found progress entry by name matching: itemId={progressEntry.ItemId}");
                    }
                }
                
                if (progressEntry == null) {
                    Logger.Debug($"[JewelryUI] No progress entry found for itemName={itemName}, itemID={itemID}. Available items: {string.Join(", ", jewelryProgress.Keys.Select(id => $"{id}:{UB.Core.WorldFilter[id]?.Name ?? "null"}"))}");
                    return;
                }
                
                Logger.Debug($"[JewelryUI] Found progress entry for itemId={progressEntry.ItemId}, itemName={UB.Core.WorldFilter[progressEntry.ItemId]?.Name ?? "null"}");
                
                // Find which material this salvage corresponds to
                var salvage = UB.Core.WorldFilter[salvageID];
                if (salvage == null) {
                    Logger.Debug($"[JewelryUI] Salvage {salvageID} not found");
                    return;
                }
                
                int materialId = (int)salvage.Values(LongValueKey.Material, 0);
                Logger.Debug($"[JewelryUI] Material ID: {materialId}, succeeded: {succeeded}");
                
                if (succeeded) {
                    if (!progressEntry.AppliedMaterials.Contains(materialId)) {
                        progressEntry.AppliedMaterials.Add(materialId);
                    }
                    progressEntry.FailedMaterials.Remove(materialId);
                }
                else {
                    if (!progressEntry.FailedMaterials.Contains(materialId)) {
                        progressEntry.FailedMaterials.Add(materialId);
                    }
                    progressEntry.AppliedMaterials.Remove(materialId);
                }
                
                Logger.Debug($"[JewelryUI] Updating status for itemId={progressEntry.ItemId}, applied={progressEntry.AppliedMaterials.Count}, failed={progressEntry.FailedMaterials.Count}, original={progressEntry.OriginalMaterials.Count}");
                
                // Update UI immediately - the event is already on the correct thread (chat message handler)
                // Queue as backup but also process immediately to ensure responsiveness
                UpdateJewelryItemStatus(progressEntry.ItemId);
                
                // Also queue for RenderFrame processing as backup
                int itemIdToUpdate = progressEntry.ItemId;
                uiUpdateQueue.Enqueue(() => UpdateJewelryItemStatus(itemIdToUpdate));
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"[JewelryUI] Error in JewelryTinkerJob_Changed: {ex.Message}");
            }
        }
        
        private void JewelryTinkerJob_Finished(object sender, EventArgs e) {
            try {
                // Check if all jewelry jobs are done
                if (!UB.AutoTinker.HasActiveJewelryJobs() && isJewelryRunning) {
                    // All done! But first, update progress by checking actual properties
                    // This ensures the last item's properties are checked before we stop
                    foreach (var progress in jewelryProgress.Values) {
                        var item = UB.Core.WorldFilter[progress.ItemId];
                        if (item != null && item.HasIdData) {
                            // Check which materials have been applied by checking properties
                            var appliedMaterials = new List<int>();
                            
                            foreach (var materialId in progress.OriginalMaterials) {
                                bool isApplied = false;
                                
                                switch (materialId) {
                                    case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID:
                                        // Damage Rating (property 370) = 2 means applied
                                        isApplied = (item.Values((LongValueKey)370, 0) == 2);
                                        break;
                                    case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID:
                                        // Critical Damage Rating (property 374) = 2 means applied
                                        isApplied = (item.Values((LongValueKey)374, 0) == 2);
                                        break;
                                    case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID:
                                        // Damage Reduction (property 371) = 2 means applied
                                        isApplied = (item.Values((LongValueKey)371, 0) == 2);
                                        break;
                                    case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID:
                                        // Critical Damage Reduction (property 375) = 2 means applied
                                        isApplied = (item.Values((LongValueKey)375, 0) == 2);
                                        break;
                                }
                                
                                if (isApplied) {
                                    appliedMaterials.Add(materialId);
                                }
                            }
                            
                            // Update progress tracking with final state
                            progress.AppliedMaterials = appliedMaterials;
                        }
                    }
                    
                    // Now update the UI with the final state
                    foreach (var progress in jewelryProgress.Values) {
                        UpdateJewelryItemStatus(progress.ItemId);
                    }
                    
                    // Process any remaining queued UI updates before unsubscribing
                    // This ensures the final tink's UI update is processed
                    while (uiUpdateQueue.TryDequeue(out Action update)) {
                        try {
                            update?.Invoke();
                        }
                        catch (Exception ex) {
                            Logger.LogException(ex);
                        }
                    }
                    
                    // All done! Clear jobs from AutoTinker queue to prevent stale jobs
                    UB.AutoTinker.StopTinkering(); // This will clear jobs and stop any running tinker
                    isJewelryRunning = false;
                    UnsubscribeFromJewelryTinkerEvents();
                    UpdateJewelryStatus("All jewelry imbuing completed!", Color.LimeGreen);
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UpdateJewelryItemStatus(int itemId) {
            try {
                if (!jewelryProgress.ContainsKey(itemId)) {
                    return;
                }
                
                var progress = jewelryProgress[itemId];
                var item = UB.Core.WorldFilter[itemId];
                if (item == null) {
                    return;
                }
                if (jewelryItemList == null) {
                    return;
                }
                
                // Find the row for this item
                for (int row = 0; row < jewelryItemList.RowCount; row++) {
                    try {
                        var rowData = jewelryItemList[row];
                        if (rowData == null) continue;
                        
                        var rowItemIdText = ((HudStaticText)rowData[7]).Text; // ItemID is now column 7
                        if (int.TryParse(rowItemIdText, out int rowItemId) && rowItemId == itemId) {
                            // Update material columns (2-5: Copper, Silver, GreenJade, Tourmaline)
                            var copperCol = ((HudStaticText)rowData[2]);
                            var silverCol = ((HudStaticText)rowData[3]);
                            var greenJadeCol = ((HudStaticText)rowData[4]);
                            var tourmalineCol = ((HudStaticText)rowData[5]);
                            
                            // Update each material column with color coding
                            UpdateMaterialColumn(copperCol, UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID, progress);
                            UpdateMaterialColumn(silverCol, UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID, progress);
                            UpdateMaterialColumn(greenJadeCol, UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID, progress);
                            UpdateMaterialColumn(tourmalineCol, UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID, progress);
                            
                            // Update status column (now column 6)
                            var statusText = ((HudStaticText)rowData[6]);
                            
                            // Determine status
                            // First check if no salvage is available
                            if (progress.Status == "No Salv") {
                                // Re-check salvage availability in case user added salvage
                                var inventoryForCheck = UB.Core.WorldFilter.GetInventory();
                                const int MAX_SALVAGE_USES_CHECK = 100; // Full salvage uses
                                bool hasAnySalvage = false;
                                foreach (var materialId in progress.OriginalMaterials) {
                                    bool hasSalvage = inventoryForCheck.Any(wo =>
                                        wo.ObjectClass == ObjectClass.Salvage &&
                                        wo.Values(LongValueKey.Material, 0) == materialId &&
                                        wo.Values(LongValueKey.UsesRemaining, 0) == MAX_SALVAGE_USES_CHECK);
                                    if (hasSalvage) {
                                        hasAnySalvage = true;
                                        break;
                                    }
                                }
                                
                                if (!hasAnySalvage) {
                                    statusText.Text = "No Salv";
                                    statusText.TextColor = System.Drawing.Color.Orange;
                                    return; // Don't update further if still no salvage
                                } else {
                                    // Salvage now available, change to Ready
                                    progress.Status = "Ready";
                                }
                            }
                            
                            // Check for "Out of Salv" status
                            if (progress.Status == "Out of Salv") {
                                statusText.Text = "Out of Salv";
                                statusText.TextColor = System.Drawing.Color.Orange;
                                return; // Don't update further
                            }
                            
                            if (progress.AppliedMaterials.Count == progress.OriginalMaterials.Count) {
                                progress.Status = "Success";
                                statusText.Text = "Success";
                                statusText.TextColor = System.Drawing.Color.LimeGreen;
                            }
                            else if (progress.AppliedMaterials.Count > 0) {
                                progress.Status = "Partial";
                                statusText.Text = $"Partial ({progress.AppliedMaterials.Count}/{progress.OriginalMaterials.Count})";
                                statusText.TextColor = System.Drawing.Color.Yellow;
                            }
                            else if (progress.FailedMaterials.Count > 0 && progress.AppliedMaterials.Count == 0) {
                                progress.Status = "Failed";
                                statusText.Text = "Failed";
                                statusText.TextColor = System.Drawing.Color.Red;
                            }
                            else if (progress.Status == "Ready" || progress.Status == "Processing") {
                                // Only set to Processing if we're actually waiting for a result
                                // If we have no applied materials and no failed materials, we're still processing
                                if (progress.AppliedMaterials.Count == 0 && progress.FailedMaterials.Count == 0) {
                                    progress.Status = "Processing";
                                    statusText.Text = "Processing...";
                                    statusText.TextColor = System.Drawing.Color.Cyan;
                                }
                                else {
                                    // We have some results, so update status based on what we have
                                    if (progress.AppliedMaterials.Count > 0) {
                                        progress.Status = "Partial";
                                        statusText.Text = $"Partial ({progress.AppliedMaterials.Count}/{progress.OriginalMaterials.Count})";
                                        statusText.TextColor = System.Drawing.Color.Yellow;
                                    }
                                    else {
                                        progress.Status = "Ready";
                                        statusText.Text = "Ready";
                                        statusText.TextColor = System.Drawing.Color.White;
                                    }
                                }
                            }
                            else {
                                // Keep current status if it's something else
                                statusText.Text = progress.Status;
                                if (progress.Status == "No Salv" || progress.Status == "Out of Salv") {
                                    statusText.TextColor = System.Drawing.Color.Orange;
                                } else {
                                    statusText.TextColor = System.Drawing.Color.White;
                                }
                            }
                            
                            break;
                        }
                    }
                    catch {
                        // Row doesn't have enough columns or other error, skip it
                        continue;
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private DateTime lastJewelryUIUpdate = DateTime.MinValue;
        private void ProcessUIUpdateQueue(object sender, EventArgs e) {
            try {
                while (uiUpdateQueue.TryDequeue(out Action update)) {
                    try {
                        update?.Invoke();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateJewelryProgress(object sender, EventArgs e) {
            try {
                if (!isJewelryRunning) {
                    return;
                }

                // Only update every 200ms for responsive UI
                if ((DateTime.Now - lastJewelryUIUpdate).TotalMilliseconds < 200) return;
                lastJewelryUIUpdate = DateTime.Now;
                
                // Verify we have items to update
                if (jewelryItemList == null || jewelryItemList.RowCount == 0) return;

                // Update each item in the list by checking actual properties
                for (int row = 0; row < jewelryItemList.RowCount; row++) {
                    try {
                        var rowData = jewelryItemList[row];
                        if (rowData == null) continue;
                        
                        var rowItemIdText = ((HudStaticText)rowData[7]).Text; // ItemID is now column 7
                        if (!int.TryParse(rowItemIdText, out int itemId)) continue;
                        
                        if (!jewelryProgress.ContainsKey(itemId)) continue;
                        
                        var progress = jewelryProgress[itemId];
                        var item = UB.Core.WorldFilter[itemId];
                        
                        if (item == null) {
                            // Item destroyed - update material columns and status
                            var copperCol = ((HudStaticText)rowData[2]);
                            var silverCol = ((HudStaticText)rowData[3]);
                            var greenJadeCol = ((HudStaticText)rowData[4]);
                            var tourmalineCol = ((HudStaticText)rowData[5]);
                            
                            // Mark all remaining materials as failed
                            foreach (var materialId in progress.OriginalMaterials) {
                                if (!progress.AppliedMaterials.Contains(materialId)) {
                                    if (!progress.FailedMaterials.Contains(materialId)) {
                                        progress.FailedMaterials.Add(materialId);
                                    }
                                }
                            }
                            
                            // Update material columns
                            UpdateMaterialColumn(copperCol, UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID, progress);
                            UpdateMaterialColumn(silverCol, UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID, progress);
                            UpdateMaterialColumn(greenJadeCol, UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID, progress);
                            UpdateMaterialColumn(tourmalineCol, UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID, progress);
                            
                            // Update status
                            var statusText = ((HudStaticText)rowData[6]);
                            statusText.Text = "Failed";
                            statusText.TextColor = System.Drawing.Color.Red;
                            progress.Status = "Failed";
                            
                            continue;
                        }
                        
                        if (!item.HasIdData) continue; // Wait for ID
                        
                        // Check which materials have been applied by checking properties
                        var appliedMaterials = new List<int>();
                        
                        foreach (var materialId in progress.OriginalMaterials) {
                            bool isApplied = false;
                            
                            switch (materialId) {
                                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID:
                                    // Damage Rating (property 370) = 2 means applied
                                    isApplied = (item.Values((LongValueKey)370, 0) == 2);
                                    break;
                                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID:
                                    // Critical Damage Rating (property 374) = 2 means applied
                                    isApplied = (item.Values((LongValueKey)374, 0) == 2);
                                    break;
                                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID:
                                    // Damage Reduction (property 371) = 2 means applied
                                    isApplied = (item.Values((LongValueKey)371, 0) == 2);
                                    break;
                                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID:
                                    // Critical Damage Reduction (property 375) = 2 means applied
                                    isApplied = (item.Values((LongValueKey)375, 0) == 2);
                                    break;
                            }
                            
                            if (isApplied) {
                                appliedMaterials.Add(materialId);
                            }
                        }
                        
                        // Update progress tracking
                        // Trust chat events for AppliedMaterials - they're authoritative
                        // Only merge/add materials from property checks, don't overwrite event-based data
                        // Properties might lag behind chat messages, so event data takes precedence
                        foreach (var materialId in appliedMaterials) {
                            if (!progress.AppliedMaterials.Contains(materialId)) {
                                progress.AppliedMaterials.Add(materialId);
                            }
                        }
                        // Don't remove materials that came from chat events - chat is authoritative
                        // FailedMaterials should only contain materials that were attempted but failed
                        // We'll track this separately when jobs fail
                        
                        // Update UI
                        UpdateJewelryItemStatus(itemId);
                    }
                    catch (Exception rowEx) {
                        Logger.Debug($"[JewelryUI] Error updating row {row}: {rowEx.Message}");
                        continue;
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        
        private void UpdateMaterialColumn(HudStaticText column, int materialId, ItemProgress progress) {
            try {
                string materialName = GetMaterialName(materialId);
                bool isInOriginal = progress.OriginalMaterials.Contains(materialId);
                bool isApplied = progress.AppliedMaterials.Contains(materialId);
                bool isFailed = progress.FailedMaterials.Contains(materialId);
                
                if (!isInOriginal) {
                    // Not needed for this item - blank
                    column.Text = "";
                    column.TextColor = System.Drawing.Color.White;
                }
                else if (isApplied) {
                    // Applied successfully - green
                    column.Text = materialName;
                    column.TextColor = System.Drawing.Color.LimeGreen;
                }
                else if (isFailed) {
                    // Failed - red
                    column.Text = materialName;
                    column.TextColor = System.Drawing.Color.Red;
                }
                else {
                    // Not attempted yet - white
                    column.Text = materialName;
                    column.TextColor = System.Drawing.Color.White;
                }
            }
            catch (Exception ex) {
                Logger.Debug($"[JewelryUI] Error updating material column: {ex.Message}");
            }
        }
        
        private void UpdateJewelryStatus(string message, Color color) {
            try {
                if (jewelryStatus != null) {
                    jewelryStatus.Text = message;
                    jewelryStatus.TextColor = color;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ScanForSplitArrowWeapons() {
            try {
                if (!int.TryParse(splitArrowTargetInput.Text, out int targetSplits)) {
                    UpdateSplitArrowStatus("Invalid target value. Enter a number between 0-10.", Color.Red);
                    return;
                }

                if (targetSplits < 0 || targetSplits > 10) {
                    UpdateSplitArrowStatus("Target must be between 0 and 10.", Color.Red);
                    return;
                }

                // Check if split arrow is running
                if (isSplitArrowRunning) {
                    // Check for active split arrow jobs in queue
                    if (UB.AutoTinker.HasActiveSplitArrowJobs()) {
                        UpdateSplitArrowStatus("Split arrow imbuing is in progress. Stop it first.", Color.Orange);
                        return; // Block scanning
                    }
                    else {
                        // Jobs finished but flag wasn't reset - fix it
                        isSplitArrowRunning = false;
                        UnsubscribeFromTinkerEvents();
                    }
                }

                // Check if jewelry is running
                if (isJewelryRunning) {
                    UpdateSplitArrowStatus("Jewelry imbuing is running. Stop it first.", Color.Orange);
                    return; // Block scanning
                }

                UpdateSplitArrowStatus("Scanning inventory for missile weapons and white quartz...", Color.Yellow);
                splitArrowWeaponList.ClearRows();
                splitArrowItemsToId.Clear();

                // Get all missile weapons from inventory
                var inventory = UB.Core.WorldFilter.GetInventory();
                var missileWeapons = inventory.Where(item => item.ObjectClass == ObjectClass.MissileWeapon).ToList();

                if (!missileWeapons.Any()) {
                    UpdateSplitArrowStatus("No missile weapons found in inventory.", Color.Orange);
                    return;
                }

                // Count white quartz salvage (material 46, FULL bags only - imbues require 100 uses)
                const int WHITE_QUARTZ_MATERIAL_ID = 46;
                const int MAX_SALVAGE_USES = 100;
                int whiteQuartzCount = inventory.Count(item => 
                    item.ObjectClass == Decal.Adapter.Wrappers.ObjectClass.Salvage &&
                    item.Values(Decal.Adapter.Wrappers.LongValueKey.Material, 0) == WHITE_QUARTZ_MATERIAL_ID &&
                    item.Values(Decal.Adapter.Wrappers.LongValueKey.UsesRemaining, 0) == MAX_SALVAGE_USES);

                // Add weapons that need ID to the list
                foreach (var weapon in missileWeapons) {
                    if (!weapon.HasIdData) {
                        splitArrowItemsToId.Add(weapon.Id);
                    }
                }

                // If we need to ID items, do that first
                if (splitArrowItemsToId.Any()) {
                    UpdateSplitArrowStatus($"Identifying {splitArrowItemsToId.Count} weapons...", Color.Yellow);
                    new Assessor.Job(UB.Assessor, ref splitArrowItemsToId, (_) => { }, () => {
                        PopulateSplitArrowList(missileWeapons, targetSplits, whiteQuartzCount);
                    });
                }
                else {
                    PopulateSplitArrowList(missileWeapons, targetSplits, whiteQuartzCount);
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateSplitArrowStatus($"Error scanning weapons: {ex.Message}", Color.Red);
            }
        }

        private void PopulateSplitArrowList(List<WorldObject> missileWeapons, int targetSplits, int whiteQuartzCount) {
            try {
                splitArrowWeaponList.ClearRows();
                selectedSplitArrowRow = -1;
                int weaponsFound = 0;
                int totalImbuesToAdd = 0;
                const int SPLIT_ARROW_PROPERTY = 9031;
                const int MAX_TINKS = 10;

                // Get selected damage type filter
                string selectedDmgType = "All";
                if (splitArrowDmgTypeCombo != null && splitArrowDmgTypeCombo.Current >= 0) {
                    selectedDmgType = ((HudStaticText)splitArrowDmgTypeCombo[splitArrowDmgTypeCombo.Current]).Text;
                }

                foreach (var weapon in missileWeapons) {
                    if (!weapon.HasIdData) continue;

                    // Filter: Must be loot-gen (has workmanship)
                    double workmanship = weapon.Values(Decal.Adapter.Wrappers.DoubleValueKey.SalvageWorkmanship, 0);
                    if (workmanship <= 0) {
                        Logger.Debug($"[SplitArrow] Skipping {weapon.Name} - not loot-gen (no workmanship)");
                        continue;
                    }

                    // Filter: Ignore imbued items if checkbox is checked
                    if (UB.Leaftide.SplitArrowIgnoreImbued.Value) {
                        int imbued = weapon.Values(Decal.Adapter.Wrappers.LongValueKey.Imbued, 0);
                        if (imbued > 0) {
                            Logger.Debug($"[SplitArrow] Skipping {weapon.Name} - imbued weapon");
                            continue;
                        }
                    }

                    // Filter: Damage type
                    if (selectedDmgType != "All") {
                        int damageType = weapon.Values(Decal.Adapter.Wrappers.LongValueKey.DamageType, 0);
                        if (!MatchesDamageType(damageType, selectedDmgType)) {
                            continue;
                        }
                    }

                    int currentSplits = weapon.Values((LongValueKey)SPLIT_ARROW_PROPERTY, 0);
                    int currentTinks = weapon.Values(LongValueKey.NumberTimesTinkered, 0);

                    // Skip if already at or above target
                    if (currentSplits >= targetSplits) continue;

                    // Skip if no room for more tinks
                    if (currentTinks >= MAX_TINKS) continue;

                    int imbuesToAdd = targetSplits - currentSplits;
                    int maxPossible = MAX_TINKS - currentTinks;
                    if (imbuesToAdd > maxPossible) {
                        imbuesToAdd = maxPossible;
                    }

                    // Add to list
                    var row = splitArrowWeaponList.AddRow();
                    ((HudStaticText)row[0]).Text = weapon.Name;
                    ((HudStaticText)row[1]).Text = currentSplits.ToString();
                    ((HudStaticText)row[2]).Text = targetSplits.ToString();
                    ((HudStaticText)row[3]).Text = imbuesToAdd.ToString();
                    ((HudStaticText)row[4]).Text = $"{currentTinks}/{MAX_TINKS}";
                    ((HudStaticText)row[5]).Text = "Queued";
                    ((HudStaticText)row[6]).Text = weapon.Id.ToString();

                    weaponsFound++;
                    totalImbuesToAdd += imbuesToAdd;
                }

                if (weaponsFound > 0) {
                    // Build status message with salvage info
                    string statusMsg = $"Found {weaponsFound} weapon(s) needing {totalImbuesToAdd} imbues. ";
                    statusMsg += $"White Quartz: {whiteQuartzCount} bags";
                    
                    if (whiteQuartzCount >= totalImbuesToAdd) {
                        statusMsg += " (enough)";
                        UpdateSplitArrowStatus(statusMsg, Color.LimeGreen);
                    }
                    else if (whiteQuartzCount > 0) {
                        statusMsg += $" (need {totalImbuesToAdd - whiteQuartzCount} more!)";
                        UpdateSplitArrowStatus(statusMsg, Color.Orange);
                        Logger.WriteToChat($"[WARNING] Only have {whiteQuartzCount} white quartz, but need {totalImbuesToAdd} total!");
                        Logger.WriteToChat($"Will imbue {whiteQuartzCount} splits, then need to get more salvage.");
                    }
                    else {
                        statusMsg += " (NONE - cannot start!)";
                        UpdateSplitArrowStatus(statusMsg, Color.Red);
                        Logger.WriteToChat("[ERROR] No white quartz salvage! Get some before starting.");
                    }
                }
                else {
                    UpdateSplitArrowStatus("No loot-gen weapons need split arrow imbues (all at target or max tinks).", Color.Orange);
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateSplitArrowStatus($"Error populating list: {ex.Message}", Color.Red);
            }
        }

        private void StartSplitArrowImbuing() {
            try {
                if (isSplitArrowRunning) {
                    UpdateSplitArrowStatus("Already running!", Color.Orange);
                    return;
                }

                if (isJewelryRunning) {
                    UpdateSplitArrowStatus("Jewelry imbuing is running. Stop it first.", Color.Orange);
                    return;
                }

                if (splitArrowWeaponList.RowCount == 0) {
                    UpdateSplitArrowStatus("No weapons to imbue. Click 'Scan Weapons' first.", Color.Orange);
                    return;
                }

                // Check if we have AutoTinker available
                if (UB.AutoTinker == null) {
                    UpdateSplitArrowStatus("AutoTinker not available!", Color.Red);
                    return;
                }

                UpdateSplitArrowStatus("Starting split arrow imbuing...", Color.Yellow);
                
                // Build list of items to imbue
                var weaponIds = new Dictionary<int, int>(); // weaponId -> targetSplits
                for (int i = 0; i < splitArrowWeaponList.RowCount; i++) {
                    var row = splitArrowWeaponList[i];
                    var weaponIdText = ((HudStaticText)row[6]).Text; // Column 6 is weaponID
                    var targetSplitsText = ((HudStaticText)row[2]).Text;
                    
                    if (int.TryParse(weaponIdText, out int weaponId) && 
                        int.TryParse(targetSplitsText, out int targetSplits)) {
                        weaponIds[weaponId] = targetSplits;
                    }
                }

                if (!weaponIds.Any()) {
                    UpdateSplitArrowStatus("No valid weapons found!", Color.Red);
                    return;
                }

                // Subscribe to tinker events for UI updates
                SubscribeToTinkerEvents();

                // Queue up the imbues and start automatically
                QueueSplitArrowImbues(weaponIds);
                isSplitArrowRunning = true;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateSplitArrowStatus($"Error starting: {ex.Message}", Color.Red);
            }
        }

        private void QueueSplitArrowImbues(Dictionary<int, int> weaponIds) {
            try {
                // Call the AutoTinker method to queue and auto-start the imbues
                Logger.WriteToChat($"Split Arrow: Queuing and starting {weaponIds.Count} weapons for imbuing");
                UB.AutoTinker.QueueSplitArrowImbues(weaponIds, autoStart: true);
                UpdateSplitArrowStatus($"Started imbuing {weaponIds.Count} weapon(s). Applying white quartz...", Color.LimeGreen);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateSplitArrowStatus($"Error queuing imbues: {ex.Message}", Color.Red);
                throw;
            }
        }

        private void SubscribeToTinkerEvents() {
            try {
                // We'll use RenderFrame to poll for changes since we don't have direct access to events
                UB.Core.RenderFrame += UpdateSplitArrowProgress;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UnsubscribeFromTinkerEvents() {
            try {
                UB.Core.RenderFrame -= UpdateSplitArrowProgress;
                Logger.Debug("[SplitArrow] Unsubscribed from RenderFrame");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private DateTime lastSplitArrowUIUpdate = DateTime.MinValue;
        private void UpdateSplitArrowProgress(object sender, EventArgs e) {
            try {
                // Only run if split arrow imbuing is actually running
                if (!isSplitArrowRunning) {
                    // Make sure to unsubscribe if we're not running
                    UnsubscribeFromTinkerEvents();
                    return;
                }

                // Only update every 200ms for responsive UI
                if ((DateTime.Now - lastSplitArrowUIUpdate).TotalMilliseconds < 200) return;
                lastSplitArrowUIUpdate = DateTime.Now;

                const int SPLIT_ARROW_PROPERTY = 9031;
                int weaponsInProgress = 0;
                int weaponsCompleted = 0;
                int weaponsDestroyed = 0;

                // Update each weapon in the list with current split count
                for (int i = 0; i < splitArrowWeaponList.RowCount; i++) {
                    var row = splitArrowWeaponList[i];
                    var weaponIdText = ((HudStaticText)row[6]).Text;
                    var weaponName = ((HudStaticText)row[0]).Text;
                    var statusText = ((HudStaticText)row[5]).Text;
                    
                    // Skip if already marked as done/failed
                    if (statusText.Contains("Completed") || statusText.Contains("Failed")) {
                        if (statusText.Contains("Completed")) weaponsCompleted++;
                        if (statusText.Contains("Failed")) weaponsDestroyed++;
                        continue;
                    }
                    
                    if (int.TryParse(weaponIdText, out int weaponId)) {
                        var weapon = UB.Core.WorldFilter[weaponId];
                        
                        if (weapon == null) {
                            // Weapon destroyed or no longer exists
                            int targetSplits = int.Parse(((HudStaticText)row[2]).Text);
                            string currentSplitsText = ((HudStaticText)row[1]).Text;
                            
                            ((HudStaticText)row[5]).Text = $"Failed {currentSplitsText}/{targetSplits}";
                            SetRowColor(row, Color.Red);
                            weaponsDestroyed++;
                        }
                        else if (weapon.HasIdData) {
                            int currentSplits = weapon.Values((LongValueKey)SPLIT_ARROW_PROPERTY, 0);
                            int targetSplits = int.Parse(((HudStaticText)row[2]).Text);
                            int currentTinks = weapon.Values(LongValueKey.NumberTimesTinkered, 0);
                            
                            // Update current splits
                            ((HudStaticText)row[1]).Text = currentSplits.ToString();
                            
                            // Update tinks
                            ((HudStaticText)row[4]).Text = $"{currentTinks}/10";
                            
                            // Calculate how many more needed
                            int stillNeeded = Math.Max(0, targetSplits - currentSplits);
                            ((HudStaticText)row[3]).Text = stillNeeded.ToString();
                            
                            // Check if completed
                            if (currentSplits >= targetSplits) {
                                ((HudStaticText)row[5]).Text = $"Completed {currentSplits}/{targetSplits}";
                                SetRowColor(row, Color.LimeGreen);
                                weaponsCompleted++;
                                Logger.WriteToChat($"{weaponName} reached {targetSplits} splits!");
                            }
                            else {
                                ((HudStaticText)row[5]).Text = $"Imbuing {currentSplits}/{targetSplits}";
                                weaponsInProgress++;
                            }
                        }
                    }
                }

                // Update status with real-time info
                if (weaponsInProgress > 0) {
                    UpdateSplitArrowStatus($"Imbuing... {weaponsInProgress} in progress, {weaponsCompleted} done, {weaponsDestroyed} failed", Color.Yellow);
                }
                else if (weaponsCompleted + weaponsDestroyed == splitArrowWeaponList.RowCount) {
                    // All weapons processed
                    isSplitArrowRunning = false;
                    UnsubscribeFromTinkerEvents();
                    
                    if (weaponsDestroyed > 0) {
                        UpdateSplitArrowStatus($"Finished! {weaponsCompleted} completed, {weaponsDestroyed} failed/destroyed.", Color.Orange);
                    }
                    else {
                        UpdateSplitArrowStatus($"All {weaponsCompleted} weapons completed!", Color.LimeGreen);
                    }
                }
            }
            catch (Exception ex) {
                Logger.Debug($"Error updating split arrow progress: {ex.Message}");
            }
        }

        private void SetRowColor(HudList.HudListRowAccessor row, Color color) {
            try {
                // Color all visible columns (not the hidden weaponID column)
                for (int c = 0; c < 6; c++) {
                    ((HudStaticText)row[c]).TextColor = color;
                }
            }
            catch (Exception ex) {
                Logger.Debug($"Error setting row color: {ex.Message}");
            }
        }

        private void StopSplitArrowImbuing() {
            try {
                // Match AutoTinker's two-click behavior:
                // First click: stop tinkering but keep the list
                // Second click: clear the list
                if (!isSplitArrowRunning) {
                    // Second click - clear the list
                    splitArrowWeaponList.ClearRows();
                    selectedSplitArrowRow = -1;
                    UpdateSplitArrowStatus("Cleared weapon list.", Color.Yellow);
                }
                else {
                    // First click - just stop tinkering
                    isSplitArrowRunning = false;
                    UnsubscribeFromTinkerEvents();
                    UB.AutoTinker.StopTinkering();
                    UpdateSplitArrowStatus("Stopped imbuing.", Color.Yellow);
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateSplitArrowStatus($"Error stopping: {ex.Message}", Color.Red);
            }
        }

        /// <summary>
        /// Called by AutoTinker when regular (non-split-arrow) imbuing starts
        /// Ensures split arrow UI doesn't interfere
        /// </summary>
        public void OnRegularAutoTinkerStarting() {
            try {
                if (isSplitArrowRunning) {
                    Logger.Debug("[SplitArrow] Regular AutoTinker starting, stopping split arrow UI updates");
                    isSplitArrowRunning = false;
                    UnsubscribeFromTinkerEvents();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        /// <summary>
        /// Called by AutoTinker when it stops (for any reason)
        /// Cleans up split arrow state if needed
        /// </summary>
        public void OnAutoTinkerStopped() {
            try {
                if (isSplitArrowRunning) {
                    Logger.Debug("[SplitArrow] AutoTinker stopped, cleaning up split arrow state");
                    isSplitArrowRunning = false;
                    UnsubscribeFromTinkerEvents();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateSplitArrowStatus(string message, Color color) {
            try {
                if (splitArrowStatus != null) {
                    splitArrowStatus.Text = message;
                    // Note: HudStaticText color setting varies by version
                    // splitArrowStatus.TextColor = color; // May not be available in all versions
                }
                Logger.Debug($"[SplitArrow] {message}");
            }
            catch (Exception ex) {
                Logger.Debug($"Error updating split arrow status: {ex.Message}");
            }
        }

        private void PopulateSplitArrowDmgTypeCombo() {
            try {
                if (splitArrowDmgTypeCombo == null) return;

                splitArrowDmgTypeCombo.Clear();
                splitArrowDmgTypeCombo.AddItem("All", null);
                splitArrowDmgTypeCombo.AddItem("Slash", null);
                splitArrowDmgTypeCombo.AddItem("Pierce", null);
                splitArrowDmgTypeCombo.AddItem("Bludgeon", null);
                splitArrowDmgTypeCombo.AddItem("Cold", null);
                splitArrowDmgTypeCombo.AddItem("Fire", null);
                splitArrowDmgTypeCombo.AddItem("Acid", null);
                splitArrowDmgTypeCombo.AddItem("Electric", null);
                splitArrowDmgTypeCombo.AddItem("Nether", null);

                splitArrowDmgTypeCombo.Current = 0; // Default to "All"

                // Add change handler to rescan when damage type changes
                splitArrowDmgTypeCombo.Change += (s, e) => {
                    try {
                        ScanForSplitArrowWeapons();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                };
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private bool MatchesDamageType(int damageType, string filterType) {
            switch (filterType) {
                case "Slash":
                    return damageType == 1 || damageType == 3; // Slash or Slash/Pierce
                case "Pierce":
                    return damageType == 2 || damageType == 3; // Pierce or Slash/Pierce
                case "Bludgeon":
                    return damageType == 4;
                case "Cold":
                    return damageType == 8;
                case "Fire":
                    return damageType == 16;
                case "Acid":
                    return damageType == 32;
                case "Electric":
                    return damageType == 64;
                case "Nether":
                    return damageType == 1024;
                default:
                    return true; // "All" or unknown
            }
        }

        private void RemoveSelectedSplitArrowWeapon() {
            try {
                if (selectedSplitArrowRow < 0 || selectedSplitArrowRow >= splitArrowWeaponList.RowCount) {
                    UpdateSplitArrowStatus("No weapon selected. Click a weapon in the list first.", Color.Orange);
                    return;
                }

                var row = splitArrowWeaponList[selectedSplitArrowRow];
                var weaponName = ((HudStaticText)row[0]).Text;

                splitArrowWeaponList.RemoveRow(selectedSplitArrowRow);
                selectedSplitArrowRow = -1;

                UpdateSplitArrowStatus($"Removed {weaponName} from list.", Color.Yellow);
                Logger.Debug($"[SplitArrow] Removed weapon: {weaponName}");

                if (splitArrowWeaponList.RowCount == 0) {
                    UpdateSplitArrowStatus("No weapons in list. Click 'Scan Weapons' to find more.", Color.Orange);
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateSplitArrowStatus($"Error removing weapon: {ex.Message}", Color.Red);
            }
        }

        private void UpdateButton(KeyValuePair<string, string> kv) {
            try {
                var hudButton = (HudButton)view[kv.Key];
                if (hudButton == null) {
                    Logger.Debug($"UpdateButton: Button {kv.Key} not found in view");
                    return;
                }

                var setting = GetSettingPropFromText(kv.Value);
                if (setting == null) {
                    Logger.Debug($"UpdateButton: Setting {kv.Value} not found for button {kv.Key}");
                    return;
                }

                var settingValue = (bool)setting.Setting.GetValue();
                Logger.Debug($"UpdateButton: {kv.Key} -> {kv.Value} = {settingValue}");

                hudButton.OverlayImageRectangle = new Rectangle(3, 4, 16, 16);
                if (settingValue) {
                    hudButton.OverlayImage = 0x060069A1; // Green checkmark
                    Logger.Debug($"UpdateButton: Set {kv.Key} to green checkmark");
                }
                else {
                    hudButton.OverlayImage = 0x060011F8; // Red X
                    Logger.Debug($"UpdateButton: Set {kv.Key} to red X");
                }
            }
            catch (Exception ex) {
                Logger.Debug($"UpdateButton ERROR for {kv.Key}: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private OptionResult GetSettingPropFromText(string setting) {
            if (setting.StartsWith("Global."))
                return UBLoader.FilterCore.SettingsGlobal.Get(setting);
            else if (UB.Settings.Exists(setting))
                return UB.Settings.Get(setting);
            else
                return UB.State.Get(setting);
        }

        public event EventHandler ViewVisibleChanged;

        public void Show() {
            if (view != null) {
                view.Visible = true;
                UpdateConversionRatesList(); // Ensure conversions list is always up to date
                ViewVisibleChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Hide() {
            if (view != null) {
                view.Visible = false;
                ViewVisibleChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        

        public void ShowInBar() {
            try {
                if (view != null) {
                    Logger.Debug("LeaftideView.ShowInBar() called");
                    view.ShowInBar = true;
                    Logger.Debug($"ShowInBar set to: {view.ShowInBar}");
                }
                else {
                    Logger.Debug("ERROR: view is null in ShowInBar");
                }
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR in ShowInBar: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        public void HideFromBar() {
            try {
                if (view != null) {
                    Logger.Debug("LeaftideView.HideFromBar() called");
                    view.ShowInBar = false;
                    Logger.Debug($"ShowInBar set to: {view.ShowInBar}");
                }
                else {
                    Logger.Debug("ERROR: view is null in HideFromBar");
                }
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR in HideFromBar: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        public bool IsVisible => view?.Visible ?? false;

        public bool IsShownInBar => view?.ShowInBar ?? false;

        public void ToggleVisibility() {
            if (view != null) {
                if (view.Visible) {
                    Hide();
                }
                else {
                    Show();
                }
            }
        }

        // Add this method to show/hide the view based on any enabled tool
        public void UpdateToolVisibility() {
            try {
                // Show LeaftideView in bar if any tool is enabled or ForceLeaftideFeatures is enabled
                bool anyToolEnabled = false;

                // Check if ForceLeaftideFeatures is enabled - if so, always show the view
                if (UB.Plugin != null && UB.Plugin.ForceLeaftideFeatures.Value) {
                    anyToolEnabled = true;
                }
                else {
                    // Check if we're on InfiniteLeaftide server
                    if (UB.WorldName == "InfiniteLeaftide") {
                        // Check if any Leaftide tools are enabled
                        try {
                            if (UB.DispelTool != null && UB.DispelTool.Enabled.Value) anyToolEnabled = true;
                            if (UB.Pets != null && (UB.Pets.HealingEnabled.Value || UB.Pets.StaminaEnabled.Value || UB.Pets.CosmeticKeepOut.Value)) anyToolEnabled = true;
                            if (UB.SurgingStrength != null && UB.SurgingStrength.Enabled.Value) anyToolEnabled = true;
                            if (UB.Enlightenment != null && UB.Enlightenment.AutoEnlightenEnabled.Value) anyToolEnabled = true;
                            if (UB.StatusHUD != null && UB.StatusHUD.Enabled.Value) anyToolEnabled = true;
                            if (UB.Leaftide != null && (UB.Leaftide.AutoChunkAetheria.Value || UB.Leaftide.AutoClapEnabled.Value || UB.Leaftide.AutoChunkCorrupted.Value)) anyToolEnabled = true;
                        }
                        catch (Exception ex) {
                            Logger.Debug($"Error checking tool states: {ex.Message}");
                        }
                    }
                }

                if (anyToolEnabled) {
                    ShowInBar();
                }
                else {
                    HideFromBar();
                }
            }
            catch (Exception ex) {
                Logger.Debug($"UpdateToolVisibility FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        internal override ACImage GetIcon() {
            return GetIcon("UtilityBelt.Resources.icons.infiniteleaftide.png");
        }

        public new void Dispose() {
            try {
                // Unsubscribe from all event handlers
                if (view != null) {
                    // Note: ControlGroup doesn't support enumeration, so we can't iterate through controls
                    // The base class Dispose will handle view disposal properly
                    view.Dispose();
                    view = null;
                }
                // Unsubscribe from RenderFrame if needed
                // renderFrameSubscribed = false; // Removed
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
            finally {
                base.Dispose();
            }
        }

    }
}