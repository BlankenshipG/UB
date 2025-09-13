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
using System.Configuration;
using static UtilityBelt.Common.Messages.Types.PlayerModule.OptionProperty.Window;
using Decal.Adapter.Wrappers;
using Decal.Filters;

namespace UtilityBelt.Tools {
    [Name("Enlightenment")]
    [Summary("Calculator for enlightenment progression and auto-enlightenment functionality.")]
    [FullDescription(@"
    Calculates material requirements for enlightenment progression based on current and target levels.
    Shows exactly how many tokens, medallions, and other materials are needed.
    Can automatically attempt enlightenment when requirements are met.
    ")]
    public class Enlightenment : ToolBase {


        // Simplified List-based UI Controls
        #region UI Controls
        // Input controls
        HudTextBox UICurrentLevel;
        HudTextBox UITargetLevel;
        HudButton UICalculateButton;
        HudStaticText UILevelsInfo;

        // Main enlightenment requirements list
        HudList UIEnlightenmentList;

        // Status and Helper
        HudStaticText UIStatusBadge;
        HudStaticText UIHelper;
        // Add a field for the refresh button
        HudButton UIEnlightenRefreshButton;
        #endregion


        Timer calculatorRedrawTimer = new Timer();

        // Auto-enlighten functionality
        private Timer autoEnlightenTimer = new Timer();
        private DateTime lastEnlightenAttempt = DateTime.MinValue;
        private bool isAttemptingEnlighten = false;
        private const int ENLIGHTEN_COOLDOWN_SECONDS = 60;
        private bool isManualCalculation = false;

        #region Config
        [Summary("Automatically recalculate when values change")]
        public readonly Setting<bool> AutoCalculate = new Setting<bool>(true);

        // Auto-enlighten settings
        [Summary("Enable automatic enlightenment when requirements are met")]
        public readonly Setting<bool> AutoEnlightenEnabled = new Setting<bool>(false);

        [Summary("Minimum level required before attempting auto-enlightenment")]
        public readonly Setting<int> MinimumLevel = new Setting<int>(160);

        [Summary("Only attempt enlightenment when character is stationary")]
        public readonly Setting<bool> RequireStationary = new Setting<bool>(true);

        [Summary("Only attempt enlightenment when character is outside")]
        public readonly Setting<bool> RequireOutside = new Setting<bool>(true);

        [Summary("Check enlightenment requirements every X seconds")]
        public readonly Setting<int> CheckIntervalSeconds = new Setting<int>(30);

        [Summary("Enable debug messages for auto-enlighten")]
        public readonly Setting<bool> DebugMode = new Setting<bool>(false);

        [Summary("Automatically stop monitoring after successful enlightenment")]
        public readonly Setting<bool> AutoStopAfterSuccess = new Setting<bool>(false);

        [Summary("Test mode - show what would happen without actually enlightening")]
        public readonly Setting<bool> TestMode = new Setting<bool>(false);

        [Summary("Show test mode output every X checks (1 = every check, 5 = every 5th check)")]
        public readonly Setting<int> TestModeFrequency = new Setting<int>(5);

        // Counter for test mode output frequency
        private int testModeCheckCounter = 0;
        #endregion

        public Enlightenment(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            if (UB.WorldName != "InfiniteLeaftide" && !UB.Settings.ForceLeaftideFeatures.Value) return;
            base.Init();

            try {
                //Logger.Debug("Enlightenment tool initializing...");

                // Check if we're on a compatible server
                if (!IsCompatibleServer()) {
                    Logger.WriteToChat("Enlightenment: Auto-enlighten not available on this server");
                    // Still allow calculator functionality
                }

                // Hook up auto-enlighten settings
                AutoEnlightenEnabled.Changed += AutoEnlightenEnabled_Changed;

                // Set up auto-enlighten timer
                autoEnlightenTimer.Tick += AutoEnlightenTimer_Tick;
                autoEnlightenTimer.Interval = CheckIntervalSeconds.Value * 1000;

                // Hook into game events for auto-enlighten
                UB.Core.CharacterFilter.StatusMessage += CharacterFilter_StatusMessage;

                // Wait for LeaftideView to be ready
                if (UB.LeaftideView?.view == null) {
                    Logger.Debug("LeaftideView not ready, waiting...");
                    var initTimer = new Timer();
                    initTimer.Interval = 1000;
                    initTimer.Tick += (s, e) => {
                        if (UB.LeaftideView?.view != null) {
                            initTimer.Stop();
                            initTimer.Dispose();
                            InitializeUI();
                        }
                    };
                    initTimer.Start();
                    return;
                }

                InitializeUI();
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR: Enlightenment Init failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private bool IsCompatibleServer() {
            try {
                return UB.WorldName == "InfiniteLeaftide" || UB.Settings.ForceLeaftideFeatures.Value;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return false;
            }
        }

        private void AutoEnlightenEnabled_Changed(object sender, SettingChangedEventArgs e) {
            Logger.WriteToChat($"[DEBUG] AutoEnlightenEnabled_Changed fired. New value: {AutoEnlightenEnabled.Value}");
            
            if (!AutoEnlightenEnabled.Value) {
                // Reset all flags when disabling
                isAttemptingEnlighten = false;
                lastEnlightenAttempt = DateTime.MinValue;
                Logger.WriteToChat("[DEBUG] Reset enlightenment flags (disabled)");
            }
            else {
                // Reset flags when enabling to ensure fresh start
                isAttemptingEnlighten = false;
                lastEnlightenAttempt = DateTime.MinValue;
                Logger.WriteToChat("[DEBUG] Reset enlightenment flags (enabled)");
            }

            if (AutoEnlightenEnabled.Value && IsCompatibleServer()) {
                autoEnlightenTimer.Start();
                Logger.WriteToChat("Enlightenment: Auto-enlighten monitoring enabled");
            }
            else {
                autoEnlightenTimer.Stop();
                Logger.WriteToChat("Enlightenment: Auto-enlighten monitoring disabled");
            }
            // Update button text if UI is available
            try {
                if (UB.LeaftideView?.view != null) {
                    HudButton autoEnlightenButton = null;
                    try { autoEnlightenButton = (HudButton)UB.LeaftideView.view["AutoEnlightenEnabled"]; } catch { Logger.Debug("AutoEnlightenEnabled control missing"); }
                    if (autoEnlightenButton != null) {
                        UpdateAutoEnlightenButtonText(autoEnlightenButton);
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateAutoEnlightenButtonText(HudButton button) {
            try {
                if (button != null) {
                    if (!IsCompatibleServer()) {
                        button.Text = "Auto-Enlighten (N/A)";
                        // Can't disable HudButton, so we'll just change the text and handle it in the click event
                    }
                    else {
                        button.Text = AutoEnlightenEnabled.Value ? "Auto-Enlighten (ON)" : "Auto-Enlighten (OFF)";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void AutoEnlightenTimer_Tick(object sender, EventArgs e) {
            Logger.WriteToChat("[DEBUG] AutoEnlightenTimer_Tick fired");
            Logger.WriteToChat($"[DEBUG] AutoEnlightenEnabled: {AutoEnlightenEnabled.Value}, isAttemptingEnlighten: {isAttemptingEnlighten}, IsCompatibleServer: {IsCompatibleServer()}");
            if (!AutoEnlightenEnabled.Value || isAttemptingEnlighten || !IsCompatibleServer()) {
                Logger.WriteToChat("[DEBUG] AutoEnlightenTimer_Tick: Not enabled, already attempting, or not compatible server");
                return;
            }

            Logger.WriteToChat("[DEBUG] AutoEnlightenTimer_Tick after first check");
            try {
                // Update timer interval if it changed
                if (autoEnlightenTimer.Interval != CheckIntervalSeconds.Value * 1000) {
                    Logger.WriteToChat($"[DEBUG] AutoEnlightenTimer_Tick: Interval changed to {CheckIntervalSeconds.Value}s");
                    autoEnlightenTimer.Interval = CheckIntervalSeconds.Value * 1000;
                }

                Logger.WriteToChat("[DEBUG] AutoEnlightenTimer_Tick after second check");
                // Only show the debug message if we're actually in debug mode (not test mode)
                if (DebugMode.Value && !TestMode.Value) {
                    Logger.WriteToChat("[DEBUG] Checking auto-enlighten eligibility...");
                }

                // Add more logging in requirements check
                var currentLevel = UB.Core.CharacterFilter.Level;
                var enlightenmentCount = GetEnlightenmentCount();
                int requiredLevel = 275 + enlightenmentCount;
                if (currentLevel < requiredLevel) {
                    Logger.WriteToChat($"[DEBUG] AutoEnlightenTimer_Tick: Level {currentLevel} below required enlightenment level {requiredLevel} (enlightenment count: {enlightenmentCount})");
                    return;
                }

                CheckAutoEnlightenRequirements();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CharacterFilter_StatusMessage(object sender, StatusMessageEventArgs e) {
            try {
                var message = e.Text.ToLower();

                // Debug logging for all status messages during enlightenment attempts
                if (isAttemptingEnlighten) {
                    Logger.WriteToChat($"[DEBUG] Status message during enlightenment: {e.Text}");
                }
                
                // Check for enlightenment success
                if (message.Contains("you have been enlightened") ||
                    message.Contains("enlightenment successful") ||
                    message.Contains("you have risen to a higher tier of enlightenment")) {

                    Logger.WriteToChat("Enlightenment successful!");

                    if (AutoStopAfterSuccess.Value) {
                        AutoEnlightenEnabled.Value = false;
                        Logger.WriteToChat("Auto-enlighten disabled after successful enlightenment");
                    }

                    CleanupEnlightenmentAttempt();

                    // Refresh the calculator with new level
                    SetDefaultValues();
                    PerformCalculation();
                }
                // Check for enlightenment failure messages
                else if (message.Contains("you must be outside") ||
                         message.Contains("you must not be moving") ||
                         message.Contains("you do not meet the requirements") ||
                         message.Contains("you must be level 275 plus 1 per previous enlightenment")) {

                    Logger.WriteToChat($"[DEBUG] Enlightenment failed: {e.Text}");
                    CleanupEnlightenmentAttempt();
                }
                // Check for confirmation dialog messages
                else if (message.Contains("are you sure") ||
                         message.Contains("confirm") ||
                         message.Contains("proceed")) {
                    
                    Logger.WriteToChat($"[DEBUG] Confirmation dialog detected: {e.Text}");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        // Updated InitializeUI method
        private void InitializeUI() {
            try {
                var leaftideView = UB.LeaftideView?.view;
                if (leaftideView == null) {
                    Logger.Debug("ERROR: LeaftideView not available for Enlightenment UI initialization");
                    return;
                }

                Logger.Debug("Initializing Compact Smart Enlightenment UI...");

                // Input controls
                try { UICurrentLevel = (HudTextBox)leaftideView["EnlightCurrentLevel"]; } catch { UICurrentLevel = null; Logger.Debug("EnlightCurrentLevel control missing"); }
                try { UITargetLevel = (HudTextBox)leaftideView["EnlightTargetLevel"]; } catch { UITargetLevel = null; Logger.Debug("EnlightTargetLevel control missing"); }
                try { UICalculateButton = (HudButton)leaftideView["EnlightCalculateButton"]; } catch { UICalculateButton = null; Logger.Debug("EnlightCalculateButton control missing"); }
                try { UILevelsInfo = (HudStaticText)leaftideView["EnlightLevelsInfo"]; } catch { UILevelsInfo = null; Logger.Debug("EnlightLevelsInfo control missing"); }

                // Main enlightenment list
                try { UIEnlightenmentList = (HudList)leaftideView["EnlightList"]; } catch { UIEnlightenmentList = null; Logger.Debug("EnlightList control missing"); }
                if (UIEnlightenmentList != null)
                    UIEnlightenmentList.Click += UIEnlightenmentList_Click;

                // Status and Helper
                try { UIStatusBadge = (HudStaticText)leaftideView["EnlightStatusBadge"]; } catch { UIStatusBadge = null; Logger.Debug("EnlightStatusBadge control missing"); }
                try { UIHelper = (HudStaticText)leaftideView["EnlightHelper"]; } catch { UIHelper = null; Logger.Debug("EnlightHelper control missing"); }

                // Add a field for the refresh button
                try { UIEnlightenRefreshButton = (HudButton)leaftideView["UIEnlightenRefreshButton"]; } catch { UIEnlightenRefreshButton = null; Logger.Debug("UIEnlightenRefreshButton control missing"); }
                if (UIEnlightenRefreshButton != null) {
                    UIEnlightenRefreshButton.Hit += (s, e) => {
                        SetDefaultValues();
                        Logger.WriteToChat("Enlightenment levels refreshed from character data.");
                    };
                }

                // Set default values
                SetDefaultValues();

                // Set up event handlers
                if (UICalculateButton != null) {
                    UICalculateButton.Hit += (s, e) => {
                        Logger.Debug("Calculate button clicked!");
                        PerformCalculation(true);
                    };
                }

                // Wire up Auto-Enlighten button (existing code)
                HudButton autoEnlightenButton = null;
                try { autoEnlightenButton = (HudButton)leaftideView["AutoEnlightenEnable"]; } catch { Logger.Debug("AutoEnlightenEnable control missing"); }
                if (autoEnlightenButton != null) {
                    autoEnlightenButton.Hit += (s, e) => {
                        Logger.WriteToChat("[DEBUG] AutoEnlighten button clicked. Current value: " + AutoEnlightenEnabled.Value);
                        AutoEnlightenEnabled.Value = !AutoEnlightenEnabled.Value;
                        // Do NOT call UpdateAutoEnlightenButtonText here; let the Changed event handle it
                    };
                    UpdateAutoEnlightenButtonText(autoEnlightenButton);
                }

                // Set up auto-calculate (always enable for better UX)
                // SetupAutoCalculate(); // Removed as per instructions

                // Set up event handlers (existing code)
                if (UB.LeaftideView?.view != null) {
                    UB.LeaftideView.view.VisibleChanged += LeaftideView_VisibleChanged;
                }

                // calculatorRedrawTimer.Tick += CalculatorRedrawTimer_Tick; // Removed as per instructions
                // calculatorRedrawTimer.Interval = 1000; // Removed as per instructions

                Logger.Debug("Compact Smart Enlightenment UI initialized successfully!");

                // Initial calculation
                PerformCalculation();
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR: Enlightenment UI Init failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private int GetCharacterEnlightenmentLevel() {
            WorldObject wo;
            try {
                // Get character's current enlightenment level using WorldObjects
                wo = UB.Core.WorldFilter[UB.Core.CharacterFilter.Id];

                if (wo != null) {
                    var enlValue = wo.Values((LongValueKey)390, 0);

                    // Convert long to int (enlightenment levels shouldn't exceed int range)
                    int enlightenmentLevel = (int)enlValue;
                    return enlightenmentLevel;
                }
                else {
                    Logger.Debug("Could not access character WorldObject");
                    return 150;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Error getting character enlightenment level: {ex.Message}");
                return 150; // Safe fallback
            }
        }

        // Helper to get enlightenment count (number of times enlightened)
        private int GetEnlightenmentCount() {
            // This should match how the code determines enlightenment level elsewhere
            // For InfiniteLeaftide, enlightenment level is stored as a value on the character
            // Example: GetCharacterEnlightenmentLevel() returns the enlightenment count
            return GetCharacterEnlightenmentLevel();
        }

        private void SetDefaultValues() {
            try {
                // Get character's current enlightenment level
                int currentEnlightenmentLevel = GetCharacterEnlightenmentLevel();
                if (currentEnlightenmentLevel <= 0) currentEnlightenmentLevel = 0;
                if (UICurrentLevel != null) UICurrentLevel.Text = currentEnlightenmentLevel.ToString();
                if (UITargetLevel != null) UITargetLevel.Text = (currentEnlightenmentLevel + 5).ToString(); // Default to +5 levels
                Logger.Debug($"Set default enlightenment levels: Current={currentEnlightenmentLevel}, Target={currentEnlightenmentLevel + 5}");
            } catch (Exception ex) { Logger.LogException(ex); }
        }

        private void SetupAutoCalculate() {
            try {
                // Add change handlers to input fields for auto-calculate
                if (UICurrentLevel != null) {
                    UICurrentLevel.Change += (s, e) => {
                        Logger.Debug("Current level changed, recalculating...");
                        PerformCalculation();
                    };
                }

                if (UITargetLevel != null) {
                    UITargetLevel.Change += (s, e) => {
                        Logger.Debug("Target level changed, recalculating...");
                        PerformCalculation();
                    };
                }

                Logger.Debug("Auto-calculate event handlers set up");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }


        private void PerformCalculation(bool manual = false) {
            isManualCalculation = manual;
            try {
                // Parse input values
                int currentLevel = 0;
                int targetLevel = 0;
                if (!int.TryParse(UICurrentLevel?.Text, out currentLevel) || currentLevel < 0) currentLevel = 0;
                if (!int.TryParse(UITargetLevel?.Text, out targetLevel) || targetLevel < 0) targetLevel = 0;

                // Calculate levels to gain
                int levelsToGain = Math.Max(0, targetLevel - currentLevel);

                // Update levels info
                if (UILevelsInfo != null) {
                    UILevelsInfo.Text = $"({levelsToGain} levels)";
                }

                // Get material requirements and availability
                var userRequirements = CalculateMaterialsNeeded(currentLevel, targetLevel);
                var materialsAvailable = GetAvailableMaterials();

                // Define colors
                var greenColor = System.Drawing.Color.LimeGreen;
                var redColor = System.Drawing.Color.Red;
                var defaultColor = System.Drawing.Color.LightGray;

                // Populate the enlightenment requirements list
                PopulateEnlightenmentList(currentLevel, targetLevel, materialsAvailable, greenColor, redColor);

                // Build and display a summary of the total cost
                if (UIHelper != null) {
                    if (levelsToGain > 0) {
                        var summary = $"Summary for {currentLevel} → {targetLevel} ({levelsToGain} levels): ";
                        var parts = new List<string>();
                        if (userRequirements.TokensNeeded > 0) parts.Add($"{userRequirements.TokensNeeded} Tokens");
                        if (userRequirements.MedallionsNeeded > 0) parts.Add($"{userRequirements.MedallionsNeeded} Medallions");
                        if (userRequirements.VoDTrophiesNeeded > 0) parts.Add($"{userRequirements.VoDTrophiesNeeded} Trophies");
                        if (userRequirements.YellowPowdersNeeded > 0) parts.Add($"{userRequirements.YellowPowdersNeeded} Powders");
                        if (userRequirements.LuminanceNeeded > 0) parts.Add($"{FormatLargeNumber(userRequirements.LuminanceNeeded)} Luminance");
                        UIHelper.Text = summary + string.Join(", ", parts);
                    } else {
                        UIHelper.Text = "💡 Enter different levels to see requirements";
                    }
                }

                Logger.Debug($"=== Enlightenment List Calculation Complete ===");
                Logger.Debug($"Range: {currentLevel}→{targetLevel}, Levels: {levelsToGain}");
            } catch (Exception ex) {
                Logger.Debug($"ERROR in PerformCalculation: {ex.Message}");
                Logger.LogException(ex);
            } finally {
                isManualCalculation = false;
            }
        }

        private void PopulateEnlightenmentList(int currentLevel, int targetLevel, MaterialRequirements available,
                                       System.Drawing.Color green, System.Drawing.Color red) {
            try {
                if (UIEnlightenmentList == null) return;

                // Clear existing list
                UIEnlightenmentList.ClearRows();

                // If no levels to gain, show message
                if (targetLevel <= currentLevel) {
                    var noReqRow = UIEnlightenmentList.AddRow();
                    ((HudStaticText)noReqRow[0]).Text = "No levels to calculate";
                    ((HudStaticText)noReqRow[1]).Text = "";
                    ((HudStaticText)noReqRow[2]).Text = "";
                    ((HudStaticText)noReqRow[3]).Text = "";
                    return;
                }

                bool allLevelsReady = true;

                // Track remaining materials as we consume them for each level
                var remainingMaterials = new MaterialRequirements {
                    TokensAvailable = available.TokensAvailable,
                    MedallionsAvailable = available.MedallionsAvailable,
                    VoDTrophiesAvailable = available.VoDTrophiesAvailable,
                    YellowPowdersAvailable = available.YellowPowdersAvailable,
                    LuminanceAvailable = available.LuminanceAvailable,
                    CoinsAvailable = available.CoinsAvailable
                };

                // Add a row for each level from current+1 to target
                for (int level = currentLevel + 1; level <= targetLevel; level++) {
                    var levelRequirements = CalculateMaterialsForLevel(level);
                    var row = UIEnlightenmentList.AddRow();

                    // Column 0: Level
                    ((HudStaticText)row[0]).Text = level.ToString();

                    // Column 1: Tokens required
                    ((HudStaticText)row[1]).Text = levelRequirements.TokensNeeded.ToString();

                    // Column 2: Medallions required
                    ((HudStaticText)row[2]).Text = levelRequirements.MedallionsNeeded.ToString();

                    // Column 3: Luminance required
                    ((HudStaticText)row[3]).Text = FormatLargeNumber(levelRequirements.LuminanceNeeded);

                    // Can we afford this level?
                    bool hasRequirements =
                        remainingMaterials.TokensAvailable >= levelRequirements.TokensNeeded &&
                        remainingMaterials.MedallionsAvailable >= levelRequirements.MedallionsNeeded &&
                        remainingMaterials.LuminanceAvailable >= levelRequirements.LuminanceNeeded;

                    // Set row color
                    var rowColor = hasRequirements ? green : red;
                    for (int col = 0; col < 4; col++) {
                        ((HudStaticText)row[col]).TextColor = rowColor;
                    }

                    if (!hasRequirements) allLevelsReady = false;

                    // Consume materials for this level if we can do it
                    if (hasRequirements) {
                        remainingMaterials.TokensAvailable -= levelRequirements.TokensNeeded;
                        remainingMaterials.MedallionsAvailable -= levelRequirements.MedallionsNeeded;
                        remainingMaterials.LuminanceAvailable -= levelRequirements.LuminanceNeeded;
                    }
                }

                // Update status badge
                UpdateStatusBadge(allLevelsReady, "All levels ready!", "Missing materials", green, red);

                // Update helper with remaining materials after all levels
                UpdateHelperWithRemaining(available, remainingMaterials, currentLevel, targetLevel);

                Logger.Debug($"Enlightenment list populated: {currentLevel}→{targetLevel}");

            }
            catch (Exception ex) {
                Logger.Debug($"ERROR in PopulateEnlightenmentList: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void ConsumeMaterialsForLevel(MaterialRequirements remaining, MaterialRequirements needed) {
            // Consume direct materials
            remaining.TokensAvailable -= needed.TokensNeeded;
            remaining.MedallionsAvailable -= needed.MedallionsNeeded;
            remaining.LuminanceAvailable -= needed.LuminanceNeeded;

            // For levels 151+, also consume crafting components for medallions
            if (needed.MedallionsNeeded > 0) {
                remaining.TokensAvailable -= needed.MedallionsNeeded; // 1 token per medallion
                remaining.VoDTrophiesAvailable -= needed.VoDTrophiesNeeded;
                remaining.YellowPowdersAvailable -= needed.YellowPowdersNeeded;
            }
        }

        private void UpdateHelperWithRemaining(MaterialRequirements original, MaterialRequirements remaining,
                                      int currentLevel, int targetLevel) {
            try {
                if (UIHelper == null) return;

                Logger.Debug($"UpdateHelperWithRemaining called: current={currentLevel}, target={targetLevel}");
                Logger.Debug($"Original tokens: {original.TokensAvailable}, Remaining: {remaining.TokensAvailable}");
                Logger.Debug($"Original luminance: {FormatLargeNumber(original.LuminanceAvailable)}, Remaining: {FormatLargeNumber(remaining.LuminanceAvailable)}");

                // Calculate what was consumed
                int tokensConsumed = original.TokensAvailable - remaining.TokensAvailable;
                long luminanceConsumed = original.LuminanceAvailable - remaining.LuminanceAvailable;

                if (tokensConsumed == 0 && luminanceConsumed == 0) {
                    UIHelper.Text = "💡 No materials needed for this range";
                    Logger.Debug("No materials needed");
                    return;
                }

                // Check if we have enough for all levels (remaining should not be negative)
                bool canDoAll = remaining.TokensAvailable >= 0 && remaining.LuminanceAvailable >= 0 &&
                               remaining.MedallionsAvailable >= 0 && remaining.VoDTrophiesAvailable >= 0 &&
                               remaining.YellowPowdersAvailable >= 0;

                if (canDoAll) {
                    string helperText = $"💡 After {targetLevel - currentLevel} levels: {remaining.TokensAvailable} tokens";
                    if (remaining.LuminanceAvailable > 0) {
                        helperText += $", {FormatLargeNumber(remaining.LuminanceAvailable)} luminance";
                    }
                    helperText += " remaining";
                    UIHelper.Text = helperText;
                    Logger.Debug($"Can do all levels: {helperText}");
                }
                else {
                    // Find where we run out
                    int levelsToShortfall = FindLevelsUntilShortfall(currentLevel, targetLevel, original);
                    if (levelsToShortfall > 0) {
                        UIHelper.Text = $"💡 Can complete {levelsToShortfall} of {targetLevel - currentLevel} levels, then need more materials";
                        Logger.Debug($"Can complete {levelsToShortfall} levels");
                    }
                    else {
                        UIHelper.Text = $"💡 Need more materials to start enlightening";
                        Logger.Debug("Cannot start enlightening");
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                if (UIHelper != null) {
                    UIHelper.Text = "💡 Error calculating remaining materials";
                }
            }
        }

        private int FindLevelsUntilShortfall(int currentLevel, int targetLevel, MaterialRequirements available) {
            var testRemaining = new MaterialRequirements {
                TokensAvailable = available.TokensAvailable,
                MedallionsAvailable = available.MedallionsAvailable,
                VoDTrophiesAvailable = available.VoDTrophiesAvailable,
                YellowPowdersAvailable = available.YellowPowdersAvailable,
                LuminanceAvailable = available.LuminanceAvailable,
                CoinsAvailable = available.CoinsAvailable
            };

            int completableLevels = 0;

            for (int level = currentLevel + 1; level <= targetLevel; level++) {
                var levelRequirements = CalculateMaterialsForLevel(level);

                if (CheckMaterialRequirements(levelRequirements, testRemaining)) {
                    ConsumeMaterialsForLevel(testRemaining, levelRequirements);
                    completableLevels++;
                }
                else {
                    break;
                }
            }

            return completableLevels;
        }

        private string BuildRequirementsText(int level, MaterialRequirements req) {
            var parts = new List<string>();

            if (req.TokensNeeded > 0) parts.Add($"{req.TokensNeeded}T");
            if (req.MedallionsNeeded > 0) parts.Add($"{req.MedallionsNeeded}M");
            if (req.LuminanceNeeded > 0) parts.Add($"{FormatLargeNumber(req.LuminanceNeeded)}L");

            return string.Join(", ", parts);
        }

        private string BuildAvailableText(MaterialRequirements req, MaterialRequirements avail) {
            var parts = new List<string>();

            if (req.TokensNeeded > 0 || req.MedallionsNeeded > 0) {
                int totalTokensNeeded = req.TokensNeeded + req.MedallionsNeeded; // Medallions also need tokens
                parts.Add($"{avail.TokensAvailable}/{totalTokensNeeded}T");
            }
            if (req.MedallionsNeeded > 0) parts.Add($"{avail.MedallionsAvailable}/{req.MedallionsNeeded}M");
            if (req.LuminanceNeeded > 0) parts.Add($"{FormatLargeNumber(avail.LuminanceAvailable)}/{FormatLargeNumber(req.LuminanceNeeded)}L");

            // Show additional components for 151+ levels
            if (req.MedallionsNeeded > 0) {
                parts.Add($"({avail.VoDTrophiesAvailable}/{req.VoDTrophiesNeeded}Tr, {avail.YellowPowdersAvailable}/{req.YellowPowdersNeeded}P)");
            }

            return string.Join(", ", parts);
        }

        private void UIEnlightenmentList_Click(object sender, int row, int col) {
            try {
                if (UIEnlightenmentList == null || row < 0 || row >= UIEnlightenmentList.RowCount) return;

                var listRow = UIEnlightenmentList[row];
                var levelText = ((HudStaticText)listRow[0]).Text;

                if (int.TryParse(levelText, out int clickedLevel)) {
                    // Set the target level to the clicked level
                    if (UITargetLevel != null) {
                        UITargetLevel.Text = clickedLevel.ToString();
                        PerformCalculation(); // Recalculate with new target
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateHelper(MaterialRequirements requirements, MaterialRequirements available, string rangeType) {
            try {
                if (UIHelper == null) return;

                var tokensNeeded = requirements.TokensNeeded + requirements.MedallionsNeeded; // Total tokens needed
                var tokensAvailable = available.TokensAvailable;
                var coinsAvailable = available.CoinsAvailable;
                var tokensFromCoins = coinsAvailable / 20;

                if (tokensNeeded == 0) {
                    UIHelper.Text = "💡 No materials needed for this range";
                    return;
                }

                if (tokensAvailable >= tokensNeeded) {
                    UIHelper.Text = "💡 You have enough materials!";
                    return;
                }

                var tokensShort = tokensNeeded - tokensAvailable;

                if (coinsAvailable >= 20) {
                    if (tokensFromCoins >= tokensShort) {
                        UIHelper.Text = $"💡 Convert {tokensShort * 20:N0} coins = {tokensShort} tokens, then you're ready!";
                    }
                    else {
                        var stillNeed = tokensShort - tokensFromCoins;
                        UIHelper.Text = $"💡 Convert {coinsAvailable:N0} coins = {tokensFromCoins} tokens, still need {stillNeed} more";
                    }
                }
                else {
                    UIHelper.Text = $"💡 You need {tokensShort} more tokens";
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void UpdateStatusBadge(bool isReady, string readyText, string notReadyText,
                              System.Drawing.Color green, System.Drawing.Color red) {
            try {
                if (UIStatusBadge != null) {
                    UIStatusBadge.Text = isReady ? readyText : notReadyText;
                    UIStatusBadge.TextColor = isReady ? green : red;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }


        private void CheckAutoEnlightenRequirements() {
            try {
                Logger.WriteToChat("CheckAutoEnlightenRequirements");
                var currentLevel = UB.Core.CharacterFilter.Level;

                var enlightenmentCount = GetEnlightenmentCount();
                int requiredLevel = 275 + enlightenmentCount;
                if (currentLevel < requiredLevel) {
                    if (DebugMode.Value) {
                        Logger.WriteToChat($"[DEBUG] Level {currentLevel} below required enlightenment level {requiredLevel} (enlightenment count: {enlightenmentCount})");
                    }
                    return;
                }


                Logger.WriteToChat("after level check");
                // Check if we have materials for the next level
                var nextLevel = enlightenmentCount + 1;
                var materialsNeeded = CalculateMaterialsForLevel(nextLevel);
                var materialsAvailable = GetAvailableMaterials();

                bool hasRequirements = CheckMaterialRequirements(materialsNeeded, materialsAvailable);

                Logger.WriteToChat("has requirements: " + hasRequirements.ToString());

                if (hasRequirements) {
                    // Check cooldown
                    var timeSinceLastAttempt = (DateTime.Now - lastEnlightenAttempt).TotalSeconds;
                    if (timeSinceLastAttempt < ENLIGHTEN_COOLDOWN_SECONDS) {
                        if (DebugMode.Value) {
                            Logger.WriteToChat($"[DEBUG] Enlightenment on cooldown: {ENLIGHTEN_COOLDOWN_SECONDS - timeSinceLastAttempt:F0}s remaining");
                        }
                        return;
                    }

                    AttemptEnlightenment(false);
                }
                else if (DebugMode.Value && !TestMode.Value) {
                    Logger.WriteToChat($"[DEBUG] Insufficient materials for level {nextLevel} enlightenment");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private MaterialRequirements CalculateMaterialsForLevel(int level) {
            var materials = new MaterialRequirements();

            if (level >= 151) {
                int materialCost = level - 5;
                materials.TokensNeeded = materialCost;
                materials.MedallionsNeeded = materialCost;
                materials.VoDTrophiesNeeded = materialCost;
                materials.YellowPowdersNeeded = materialCost;
                materials.CoinsNeeded = 0;  // Coins are never actually needed
                materials.LuminanceNeeded = (long)level * 1000000000L; // level * 1 billion
            }
            else if (level >= 6) {
                materials.TokensNeeded = level - 5;
                materials.MedallionsNeeded = 0; // Medallions only needed for levels 151+
                materials.VoDTrophiesNeeded = 0; // Trophies only needed for levels 151+
                materials.YellowPowdersNeeded = 0; // Powders only needed for levels 151+
                materials.CoinsNeeded = 0; // Coins are never actually needed

                if (level >= 50) {
                    materials.LuminanceNeeded = 5000000000L + ((long)(level - 50) * 100000000L);
                }
            }

            return materials;
        }

        private MaterialRequirements GetAvailableMaterials() {
            var materials = new MaterialRequirements();

            try {
                // Get luminance from bank data (includes character + bank)
                materials.LuminanceAvailable = UB.BankBalances.GetBankData().Luminance;

                // Use Util helper to count specific items by name
                materials.TokensAvailable = Util.GetItemCountInInventoryByName("Enlightenment Token");
                materials.MedallionsAvailable = Util.GetItemCountInInventoryByName("medallion");
                materials.VoDTrophiesAvailable = Util.GetItemCountInInventoryByName("void trophy") +
                                               Util.GetItemCountInInventoryByName("vod trophy");
                materials.YellowPowdersAvailable = Util.GetItemCountInInventoryByName("yellow powder");
                materials.CoinsAvailable = Util.GetItemCountInInventoryByName("enlightened coin");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }

            return materials;
        }

        private bool CheckMaterialRequirements(MaterialRequirements needed, MaterialRequirements available) {
            bool result =
                available.TokensAvailable >= needed.TokensNeeded &&
                available.MedallionsAvailable >= needed.MedallionsNeeded &&
                available.VoDTrophiesAvailable >= needed.VoDTrophiesNeeded &&
                available.YellowPowdersAvailable >= needed.YellowPowdersNeeded &&
                available.LuminanceAvailable >= needed.LuminanceNeeded &&
                available.CoinsAvailable >= needed.CoinsNeeded;
            if (isManualCalculation) {
                Logger.Debug($"[DEBUG] CheckMaterialRequirements:");
                Logger.Debug($"  Tokens: needed={needed.TokensNeeded}, available={available.TokensAvailable}");
                Logger.Debug($"  Medallions: needed={needed.MedallionsNeeded}, available={available.MedallionsAvailable}");
                Logger.Debug($"  VoD Trophies: needed={needed.VoDTrophiesNeeded}, available={available.VoDTrophiesAvailable}");
                Logger.Debug($"  Yellow Powders: needed={needed.YellowPowdersNeeded}, available={available.YellowPowdersAvailable}");
                Logger.Debug($"  Luminance: needed={needed.LuminanceNeeded}, available={available.LuminanceAvailable}");
                Logger.Debug($"  Coins: needed={needed.CoinsNeeded}, available={available.CoinsAvailable}");
                Logger.Debug($"[DEBUG] CheckMaterialRequirements result: {result}");
            }
            return result;
        }

        // Helper to auto-spend XP before enlightenment
        private async System.Threading.Tasks.Task AutoSpendXPBeforeEnlightenAsync()
        {
            var preferredOrder = new[] { "stamina", "health", "mana", "strength", "endurance", "coordination", "quickness", "focus", "self" };
            var attrAbbrevs = new Dictionary<string, string> {
                {"strength", "str"}, {"endurance", "end"}, {"coordination", "coo"}, {"quickness", "qui"}, {"focus", "foc"}, {"self", "sel"},
                {"health", "hea"}, {"stamina", "sta"}, {"mana", "man"}
            };
            long unassignedXP = UB.Core.CharacterFilter.UnassignedXP;
            int maxTries = 100;
            while (unassignedXP > 0 && maxTries-- > 0) {
                bool spent = false;
                foreach (var attr in preferredOrder) {
                    var abbrev = attrAbbrevs[attr];
                    UB.Core.Actions.InvokeChatParser($"/attr {abbrev} 1");
                    await System.Threading.Tasks.Task.Delay(300);
                    long newXP = UB.Core.CharacterFilter.UnassignedXP;
                    if (newXP < unassignedXP) {
                        unassignedXP = newXP;
                        spent = true;
                        break;
                    }
                }
                if (!spent) break;
            }
        }

        private async void AttemptEnlightenment(bool manual)
        {
            try
            {
                Logger.WriteToChat("attemptingEnlighten");
                
                // Get current enlightenment level before attempt
                var levelBeforeAttempt = GetCharacterEnlightenmentLevel();
                Logger.WriteToChat($"[DEBUG] Current enlightenment level before attempt: {levelBeforeAttempt}");
                
                // Auto-spend XP before enlightenment
                await AutoSpendXPBeforeEnlightenAsync();

                // Jump to ensure we're outside before enlightenment
                Logger.WriteToChat("[DEBUG] Jumping to ensure we're outside...");
                UB.Jumper.SimpleJump(10);
                
                // Wait a moment for jump to complete
                await System.Threading.Tasks.Task.Delay(2000);

                // Set up direct confirmation request handling for enlightenment
                Logger.WriteToChat("[DEBUG] Setting up direct confirmation request handling for enlightenment...");
                UBHelper.ConfirmationRequest.ConfirmationRequestEvent += EnlightenmentConfirmationRequest;

                if (RequireStationary.Value && IsCharacterMoving())
                {
                    if (manual || DebugMode.Value)
                    {
                        Logger.WriteToChat("Cannot enlighten: Character must not be moving");
                    }
                    return;
                }

                if (RequireOutside.Value && !IsCharacterOutside())
                {
                    if (manual || DebugMode.Value)
                    {
                        Logger.WriteToChat("Cannot enlighten: Character must be outside");
                    }
                    return;
                }

                if (!manual && (DateTime.Now - lastEnlightenAttempt).TotalSeconds < ENLIGHTEN_COOLDOWN_SECONDS)
                {
                    return;
                }

                isAttemptingEnlighten = true;
                lastEnlightenAttempt = DateTime.Now;

                // Send the enlightenment command
                Logger.WriteToChat("[DEBUG] Sending /enl command...");
                UB.Core.Actions.InvokeChatParser("/enl");

                Logger.WriteToChat($"Attempting enlightenment from level {levelBeforeAttempt}...");

                if (DebugMode.Value)
                {
                    Logger.WriteToChat($"[DEBUG] Enlightenment command sent at {DateTime.Now:HH:mm:ss}");
                }

                // Start monitoring for enlightenment level change
                Logger.WriteToChat("[DEBUG] About to start enlightenment level monitoring...");
                StartEnlightenmentMonitoring(levelBeforeAttempt);
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                isAttemptingEnlighten = false;
            }
        }

        private void StartEnlightenmentMonitoring(int levelBeforeAttempt)
        {
            var targetLevel = levelBeforeAttempt + 1;
            Logger.WriteToChat($"[DEBUG] Monitoring for enlightenment level change: {levelBeforeAttempt} -> {targetLevel}");
            
            // Create a timer to check for level change
            Timer levelCheckTimer = new Timer();
            levelCheckTimer.Interval = 1000; // Check every second
            levelCheckTimer.Tick += (s, e) =>
            {
                try
                {
                    Logger.WriteToChat("[DEBUG] Level check timer fired");
                    var currentLevel = GetCharacterEnlightenmentLevel();
                    var timeSinceAttempt = (DateTime.Now - lastEnlightenAttempt).TotalSeconds;
                    Logger.WriteToChat($"[DEBUG] Current enlightenment level: {currentLevel}, waiting for: {targetLevel}, time since attempt: {timeSinceAttempt:F1}s");
                    
                    if (currentLevel >= targetLevel)
                    {
                        Logger.WriteToChat($"[DEBUG] Enlightenment successful! Level changed from {levelBeforeAttempt} to {currentLevel}");
                        levelCheckTimer.Stop();
                        levelCheckTimer.Dispose();
                        CleanupEnlightenmentAttempt();
                    }
                    else if (timeSinceAttempt > 30) // 30 second timeout
                    {
                        Logger.WriteToChat($"[DEBUG] Enlightenment monitoring timeout (30s), resetting flags. Final level: {currentLevel}");
                        levelCheckTimer.Stop();
                        levelCheckTimer.Dispose();
                        CleanupEnlightenmentAttempt();
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogException(ex);
                    levelCheckTimer.Stop();
                    levelCheckTimer.Dispose();
                    CleanupEnlightenmentAttempt();
                }
            };
            levelCheckTimer.Start();
            Logger.WriteToChat("[DEBUG] Started enlightenment level monitoring");
        }

        private void EnlightenmentConfirmationRequest(object sender, UBHelper.ConfirmationRequest.ConfirmationRequestEventArgs e)
        {
            try
            {
                Logger.WriteToChat($"[DEBUG] Confirmation request received: {e.Confirm} - {e.Text}");
                
                // Check if this is an enlightenment confirmation dialog
                if (e.Text.Contains("enlighten") || e.Text.Contains("Enlighten") || e.Text.Contains("confirm"))
                {
                    Logger.WriteToChat("[DEBUG] Enlightenment confirmation dialog detected, clicking Yes");
                    e.ClickYes = true;
                    CleanupEnlightenmentAttempt();
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
                CleanupEnlightenmentAttempt();
            }
        }

        private void CleanupEnlightenmentAttempt()
        {
            // Remove the confirmation request handler
            UBHelper.ConfirmationRequest.ConfirmationRequestEvent -= EnlightenmentConfirmationRequest;
            isAttemptingEnlighten = false;
            Logger.WriteToChat("[DEBUG] Enlightenment attempt cleanup completed");
        }

        private bool IsCharacterMoving() {
            try {
                // Placeholder - implement actual movement detection
                return false;
            }
            catch {
                return false;
            }
        }

        private bool IsCharacterOutside() {
            try {
                // Placeholder - implement actual outside detection
                return true;
            }
            catch {
                return true;
            }
        }

        private MaterialRequirements CalculateMaterialsNeeded(int currentLevel, int targetLevel) {
            var requirements = new MaterialRequirements();

            if (targetLevel <= currentLevel) {
                return requirements; // All zeros
            }

            // Calculate materials for each level in the range
            for (int level = currentLevel + 1; level <= targetLevel; level++) {
                var levelCosts = GetLevelCosts(level);

                requirements.TokensNeeded += levelCosts.Tokens;
                requirements.MedallionsNeeded += levelCosts.Medallions;
                requirements.VoDTrophiesNeeded += levelCosts.Trophies;
                requirements.YellowPowdersNeeded += levelCosts.YellowPowders;
                requirements.LuminanceNeeded += levelCosts.Luminance;
                // Removed: requirements.CoinsNeeded += levelCosts.Coins; since coins are never needed
                requirements.CoinsNeeded = 0;  // Always 0 since coins are not actually required
            }

            return requirements;
        }

        private LevelCosts GetLevelCosts(int level) {
            var costs = new LevelCosts();

            if (level >= 151) {
                int materialCost = level - 5;
                costs.Tokens = materialCost;  // Raw tokens needed for medallion crafting
                costs.Medallions = materialCost;  // Final medallions needed
                costs.Trophies = materialCost;  // Raw trophies needed for medallion crafting  
                costs.YellowPowders = materialCost;  // Raw powders needed for medallion crafting
                costs.Coins = 0;  // Coins are never actually needed - they help convert to tokens

                // Luminance: 1 billion × level for 151-299, 2 billion × level for 300+
                if (level >= 301) {
                    costs.Luminance = (long)level * 2000000000L;  // 2B × level
                }
                else {
                    costs.Luminance = (long)level * 1000000000L;  // 1B × level
                }
            }
            else if (level >= 6) {
                costs.Tokens = level - 5;  // Direct token usage for levels 6-150
                costs.Medallions = 0;  // No medallions needed until 151+
                costs.Trophies = 0;    // No trophies needed until 151+
                costs.YellowPowders = 0;  // No powders needed until 151+
                costs.Coins = 0;       // No coins needed at any level

                // Luminance for levels 50-150: 100M × level, levels under 50: 0
                if (level >= 50) {
                    costs.Luminance = (long)level * 100000000L;  // 100M × level
                }
                else {
                    costs.Luminance = 0L;
                }
            }

            return costs;
        }

        private class LevelCosts {
            public int Tokens { get; set; } = 0;
            public int Medallions { get; set; } = 0;
            public int Trophies { get; set; } = 0;
            public int YellowPowders { get; set; } = 0;
            public int Coins { get; set; } = 0;
            public long Luminance { get; set; } = 0;
        }

        private string FormatLargeNumber(long value) {
            if (value >= 1000000000000000) {
                return Math.Round(value / 1000000000000000.0, 5) + " Q";
            }
            else if (value >= 1000000000000) {
                return Math.Round(value / 1000000000000.0, 5) + " T";
            }
            else if (value >= 1000000000) {
                return Math.Round(value / 1000000000.0, 5) + " B";
            }
            else if (value >= 1000000) {
                return Math.Round(value / 1000000.0, 5) + " M";
            }
            else if (value >= 1000) {
                return Math.Round(value / 1000.0, 1) + "K";
            }
            else {
                return value.ToString("N0");
            }
        }

        private class CumulativeCosts {
            public int CumulativeTokens { get; set; } = 0;
            public int CumulativePowders { get; set; } = 0;
            public long CumulativeLuminance { get; set; } = 0;
        }

        private class MaterialRequirements {
            // What you need for enlightenment
            public int TokensNeeded { get; set; } = 0;
            public int MedallionsNeeded { get; set; } = 0;
            public int VoDTrophiesNeeded { get; set; } = 0;
            public int YellowPowdersNeeded { get; set; } = 0;
            public long LuminanceNeeded { get; set; } = 0;
            public int CoinsNeeded { get; set; } = 0;

            // What you currently have available
            public int TokensAvailable { get; set; } = 0;
            public int MedallionsAvailable { get; set; } = 0;
            public int VoDTrophiesAvailable { get; set; } = 0;
            public int YellowPowdersAvailable { get; set; } = 0;
            public long LuminanceAvailable { get; set; } = 0;
            public int CoinsAvailable { get; set; } = 0;
        }

        private void CalculatorRedrawTimer_Tick(object sender, EventArgs e) {
            try {
                // if (UB.LeaftideView?.view?.Visible == true && AutoCalculate.Value) { // Removed as per instructions
                //     PerformCalculation();
                // }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void LeaftideView_VisibleChanged(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView.view.Visible) {
                    // calculatorRedrawTimer.Start(); // Removed as per instructions
                    // PerformCalculation(); // Refresh when window becomes visible
                }
                else {
                    // calculatorRedrawTimer.Stop(); // Removed as per instructions
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        #region Commands
        #region /ub enlightenment
        [Summary("Opens the enlightenment calculator or performs calculations.")]
        [Usage("/ub enlightenment [current] [target]")]
        [Example("/ub enlightenment", "Opens the enlightenment calculator window")]
        [Example("/ub enlightenment 160 165", "Shows materials needed from level 160 to 165")]
        [CommandPattern("enlightenment", @"^(?:\s*(?<current>\d+)\s+(?<target>\d+))?")]
        public void DoEnlightenment(string command, Match args) {
            try {
                var currentGroup = args.Groups["current"];
                var targetGroup = args.Groups["target"];

                if (currentGroup.Success && targetGroup.Success) {
                    // Calculate and display specific levels
                    int currentLevel = int.Parse(currentGroup.Value);
                    int targetLevel = int.Parse(targetGroup.Value);

                    var materials = CalculateMaterialsNeeded(currentLevel, targetLevel);
                    int levelsToGain = Math.Max(0, targetLevel - currentLevel);

                    Logger.WriteToChat($"Enlightenment {currentLevel} → {targetLevel} ({levelsToGain} levels):");
                    Logger.WriteToChat($"  Tokens: {materials.TokensNeeded:N0}");
                    Logger.WriteToChat($"  Medallions: {materials.MedallionsNeeded:N0}");
                    Logger.WriteToChat($"  VoD Trophies: {materials.VoDTrophiesNeeded:N0}");
                    Logger.WriteToChat($"  Yellow Powders: {materials.YellowPowdersNeeded:N0}");
                    //Logger.WriteToChat($"  Coins: {materials.CoinsNeeded:N0}");
                    Logger.WriteToChat($"  Luminance: {materials.LuminanceNeeded:N0}");// ({FormatLargeNumber(materials.LuminanceNeeded)})");
                }
                else {
                    // Open the calculator window
                    if (UB.LeaftideView != null) {
                        UB.LeaftideView.Show();
                        Logger.WriteToChat("Opening enlightenment calculator");
                    }
                    else {
                        Logger.WriteToChat("Enlightenment calculator window not available");
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error in enlightenment command: {ex.Message}");
            }
        }

        [CommandPattern("enlighten", @"^ *(?<Action>(now|status|toggle|enable|disable|check|test|reset))$")]
        public void DoEnlightenCommand(string command, Match args) {
            if (!IsCompatibleServer()) {
                Logger.WriteToChat("Auto-Enlighten functionality is only available on InfiniteLeaftide server or when ForceLeaftideFeatures is enabled");
                return;
            }

            var action = args.Groups["Action"].Value.Trim().ToLower();

            switch (action) {
                case "now":
                    AttemptEnlightenment(true);
                    break;
                case "status":
                    ShowAutoEnlightenStatus();
                    break;
                case "toggle":
                    AutoEnlightenEnabled.Value = !AutoEnlightenEnabled.Value;
                    Logger.WriteToChat($"Auto-enlighten {(AutoEnlightenEnabled.Value ? "enabled" : "disabled")}");
                    break;
                case "enable":
                    AutoEnlightenEnabled.Value = true;
                    Logger.WriteToChat("Auto-enlighten enabled");
                    break;
                case "disable":
                    AutoEnlightenEnabled.Value = false;
                    Logger.WriteToChat("Auto-enlighten disabled");
                    break;
                case "check":
                    CheckEnlightenmentRequirementsManual();
                    break;
                case "test":
                    TestMode.Value = !TestMode.Value;
                    Logger.WriteToChat($"Test mode {(TestMode.Value ? "enabled" : "disabled")} - {(TestMode.Value ? "will show what would happen without actually enlightening" : "will actually attempt enlightenment")}");
                    break;
                case "reset":
                    isAttemptingEnlighten = false;
                    lastEnlightenAttempt = DateTime.MinValue;
                    Logger.WriteToChat("Enlightenment flags reset manually");
                    break;
            }
        }

        private void ShowAutoEnlightenStatus() {
            var currentLevel = GetCharacterEnlightenmentLevel();
            var nextLevel = currentLevel + 1;
            var materialsNeeded = CalculateMaterialsForLevel(nextLevel);
            var materialsAvailable = GetAvailableMaterials();
            var hasRequirements = CheckMaterialRequirements(materialsNeeded, materialsAvailable);

            Logger.WriteToChat($"=== Auto-Enlighten Status ===");
            Logger.WriteToChat($"Auto-Enlighten: {AutoEnlightenEnabled.Value}");
            Logger.WriteToChat($"Current Level: {currentLevel}");
            Logger.WriteToChat($"Next Level: {nextLevel}");
            Logger.WriteToChat($"Requirements Met: {(hasRequirements ? "YES" : "NO")}");
            Logger.WriteToChat($"Check Interval: {CheckIntervalSeconds.Value}s");
            Logger.WriteToChat($"Minimum Level: {MinimumLevel.Value}");
            Logger.WriteToChat($"Last Attempt: {(lastEnlightenAttempt == DateTime.MinValue ? "Never" : $"{(DateTime.Now - lastEnlightenAttempt).TotalSeconds:F0}s ago")}");
        }

        private void CheckEnlightenmentRequirementsManual() {
            try {
                var currentLevel = GetCharacterEnlightenmentLevel();
                var nextLevel = currentLevel + 1;
                var materialsNeeded = CalculateMaterialsForLevel(nextLevel);
                var materialsAvailable = GetAvailableMaterials();
                bool hasRequirements = CheckMaterialRequirements(materialsNeeded, materialsAvailable);

                Logger.WriteToChat($"=== Enlightenment Check (Level {currentLevel} → {nextLevel}) ===");
                Logger.WriteToChat($"Tokens needed: {materialsNeeded.TokensNeeded} (have: {materialsAvailable.TokensAvailable})");
                Logger.WriteToChat($"Medallions needed: {materialsNeeded.MedallionsNeeded} (have: {materialsAvailable.MedallionsAvailable})");

                if (nextLevel >= 151) {
                    Logger.WriteToChat($"VoD Trophies needed: {materialsNeeded.VoDTrophiesNeeded} (have: {materialsAvailable.VoDTrophiesAvailable})");
                    Logger.WriteToChat($"Yellow Powders needed: {materialsNeeded.YellowPowdersNeeded} (have: {materialsAvailable.YellowPowdersAvailable})");
                    // Removed coins line - they're not actually needed, just helpful for conversion
                }

                Logger.WriteToChat($"Luminance needed: {FormatLargeNumber(materialsNeeded.LuminanceNeeded)} (have: {FormatLargeNumber(materialsAvailable.LuminanceAvailable)})");
                Logger.WriteToChat($"Requirements met: {(hasRequirements ? "YES" : "NO")}");

                if (!hasRequirements) {
                    Logger.WriteToChat("Missing materials:");
                    if (materialsAvailable.TokensAvailable < materialsNeeded.TokensNeeded) {
                        int tokensShort = materialsNeeded.TokensNeeded - materialsAvailable.TokensAvailable;
                        Logger.WriteToChat($"  - {tokensShort} more Enlightenment Tokens");

                        // Add token conversion helper
                        int coinsAvailable = materialsAvailable.CoinsAvailable;
                        int tokensFromCoins = coinsAvailable / 20;
                        if (coinsAvailable >= 20) {
                            Logger.WriteToChat($"    (You have {coinsAvailable:N0} coins = {tokensFromCoins} tokens available for conversion)");
                        }
                    }
                    if (materialsAvailable.MedallionsAvailable < materialsNeeded.MedallionsNeeded)
                        Logger.WriteToChat($"  - {materialsNeeded.MedallionsNeeded - materialsAvailable.MedallionsAvailable} more Medallions");
                    if (materialsAvailable.VoDTrophiesAvailable < materialsNeeded.VoDTrophiesNeeded)
                        Logger.WriteToChat($"  - {materialsNeeded.VoDTrophiesNeeded - materialsAvailable.VoDTrophiesAvailable} more VoD Trophies");
                    if (materialsAvailable.YellowPowdersAvailable < materialsNeeded.YellowPowdersNeeded)
                        Logger.WriteToChat($"  - {materialsNeeded.YellowPowdersNeeded - materialsAvailable.YellowPowdersAvailable} more Yellow Powders");
                    // Removed coins missing line since they're not actually required
                    if (materialsAvailable.LuminanceAvailable < materialsNeeded.LuminanceNeeded)
                        Logger.WriteToChat($"  - {FormatLargeNumber(materialsNeeded.LuminanceNeeded - materialsAvailable.LuminanceAvailable)} more Luminance");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error checking requirements: {ex.Message}");
            }
        }
        #endregion
        #endregion

        #region Expressions
        #region enlightenmentmaterials[int current, int target]
        [ExpressionMethod("enlightenmentmaterials")]
        [ExpressionParameter(0, typeof(double), "current", "current enlightenment level")]
        [ExpressionParameter(1, typeof(double), "target", "target enlightenment level")]
        [ExpressionReturn(typeof(double), "Returns total tokens needed for enlightenment progression")]
        [Summary("Calculates token requirements for enlightenment progression")]
        [Example("enlightenmentmaterials[160,165]", "Returns tokens needed to go from level 160 to 165")]
        public object EnlightenmentMaterials(double current, double target) {
            var materials = CalculateMaterialsNeeded((int)current, (int)target);
            return (double)materials.TokensNeeded;
        }
        #endregion
        #endregion

        // Public methods for external access
        public void SetCalculatorValues(int currentLevel, int targetLevel) {
            try {
                if (UICurrentLevel != null) UICurrentLevel.Text = currentLevel.ToString();
                if (UITargetLevel != null) UITargetLevel.Text = targetLevel.ToString();
                PerformCalculation();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    // Remove LeaftideView event handler
                    if (UB.LeaftideView?.view != null) {
                        UB.LeaftideView.view.VisibleChanged -= LeaftideView_VisibleChanged;
                    }

                    if (calculatorRedrawTimer != null) {
                        calculatorRedrawTimer.Stop();
                        calculatorRedrawTimer.Dispose();
                    }

                    // Dispose auto-enlighten timer
                    if (autoEnlightenTimer != null) {
                        autoEnlightenTimer.Stop();
                        autoEnlightenTimer.Dispose();
                    }

                    // Remove game event handlers
                    if (UB?.Core?.CharacterFilter != null) {
                        UB.Core.CharacterFilter.StatusMessage -= CharacterFilter_StatusMessage;
                    }

                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}