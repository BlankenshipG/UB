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
        #endregion


        Timer calculatorRedrawTimer = new Timer();

        // Auto-enlighten functionality
        private Timer autoEnlightenTimer = new Timer();
        private DateTime lastEnlightenAttempt = DateTime.MinValue;
        private bool isAttemptingEnlighten = false;
        private const int ENLIGHTEN_COOLDOWN_SECONDS = 60;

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
        public readonly Setting<bool> AutoStopAfterSuccess = new Setting<bool>(true);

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
                return UB.WorldName == "InfiniteLeaftide";
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return false;
            }
        }

        private void AutoEnlightenEnabled_Changed(object sender, SettingChangedEventArgs e) {
            if (AutoEnlightenEnabled.Value && IsCompatibleServer()) {
                autoEnlightenTimer.Start();
                WriteToChat("Auto-enlighten monitoring enabled");
            }
            else {
                autoEnlightenTimer.Stop();
                WriteToChat("Auto-enlighten monitoring disabled");
            }

            // Update button text if UI is available
            try {
                if (UB.LeaftideView?.view != null) {
                    var autoEnlightenButton = (HudButton)UB.LeaftideView.view["AutoEnlightenEnable"];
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
            if (!AutoEnlightenEnabled.Value || isAttemptingEnlighten || !IsCompatibleServer()) return;

            try {
                // Update timer interval if it changed
                if (autoEnlightenTimer.Interval != CheckIntervalSeconds.Value * 1000) {
                    autoEnlightenTimer.Interval = CheckIntervalSeconds.Value * 1000;
                }

                // Only show the debug message if we're actually in debug mode (not test mode)
                if (DebugMode.Value && !TestMode.Value) {
                    WriteToChat($"[DEBUG] Checking auto-enlighten eligibility...");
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

                // Check for enlightenment success
                if (message.Contains("you have been enlightened") ||
                    message.Contains("enlightenment successful")) {

                    WriteToChat("Enlightenment successful!");

                    if (AutoStopAfterSuccess.Value) {
                        AutoEnlightenEnabled.Value = false;
                        WriteToChat("Auto-enlighten disabled after successful enlightenment");
                    }

                    isAttemptingEnlighten = false;

                    // Refresh the calculator with new level
                    SetDefaultValues();
                    PerformCalculation();
                }
                // Check for enlightenment failure messages
                else if (message.Contains("you must be outside") ||
                         message.Contains("you must not be moving") ||
                         message.Contains("you do not meet the requirements")) {

                    if (DebugMode.Value) {
                        WriteToChat($"[DEBUG] Enlightenment failed: {e.Text}");
                    }
                    isAttemptingEnlighten = false;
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
                UICurrentLevel = (HudTextBox)leaftideView["EnlightCurrentLevel"];
                UITargetLevel = (HudTextBox)leaftideView["EnlightTargetLevel"];
                UICalculateButton = (HudButton)leaftideView["EnlightCalculateButton"];
                UILevelsInfo = (HudStaticText)leaftideView["EnlightLevelsInfo"];

                // Main enlightenment list
                UIEnlightenmentList = (HudList)leaftideView["EnlightList"];
                UIEnlightenmentList.Click += UIEnlightenmentList_Click;

                // Status and Helper
                UIStatusBadge = (HudStaticText)leaftideView["EnlightStatusBadge"];
                UIHelper = (HudStaticText)leaftideView["EnlightHelper"]; ;

                // Set default values
                SetDefaultValues();

                // Set up event handlers
                if (UICalculateButton != null) {
                    UICalculateButton.Hit += (s, e) => {
                        Logger.Debug("Calculate button clicked!");
                        PerformCalculation();
                    };
                }

                // Wire up Auto-Enlighten button (existing code)
                var autoEnlightenButton = (HudButton)leaftideView["AutoEnlightenEnable"];
                if (autoEnlightenButton != null) {
                    autoEnlightenButton.Hit += (s, e) => {
                        if (!IsCompatibleServer()) {
                            WriteToChat("Auto-enlighten is not available on this server");
                            return;
                        }
                        AutoEnlightenEnabled.Value = !AutoEnlightenEnabled.Value;
                        UpdateAutoEnlightenButtonText(autoEnlightenButton);
                    };
                    UpdateAutoEnlightenButtonText(autoEnlightenButton);
                }

                // Set up auto-calculate (always enable for better UX)
                SetupAutoCalculate();

                // Set up event handlers (existing code)
                if (UB.LeaftideView?.view != null) {
                    UB.LeaftideView.view.VisibleChanged += LeaftideView_VisibleChanged;
                }

                calculatorRedrawTimer.Tick += CalculatorRedrawTimer_Tick;
                calculatorRedrawTimer.Interval = 1000;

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
                // Get character's current enlightenment level using WorldObject
                wo = UB.Core.WorldFilter[UB.Core.CharacterFilter.Id];

                if (wo != null) {
                    var enlValue = wo.Values((LongValueKey)390, 0);

                    // Convert long to int (enlightenment levels shouldn't exceed int range)
                    int enlightenmentLevel = (int)enlValue;

                    if (enlightenmentLevel > 0) {
                        Logger.Debug($"Character enlightenment level: {enlightenmentLevel}");
                        return enlightenmentLevel;
                    }
                    else {
                        Logger.Debug("Character enlightenment level is 0 or not found");
                        return 150; // Default for unenlightened or newly enlightened characters
                    }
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

        private void SetDefaultValues() {
            try {
                // Get character's current enlightenment level
                int currentEnlightenmentLevel = GetCharacterEnlightenmentLevel();

                if (UICurrentLevel != null) UICurrentLevel.Text = currentEnlightenmentLevel.ToString();
                if (UITargetLevel != null) UITargetLevel.Text = (currentEnlightenmentLevel + 5).ToString(); // Default to +5 levels

                Logger.Debug($"Set default enlightenment levels: Current={currentEnlightenmentLevel}, Target={currentEnlightenmentLevel + 5}");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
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


        private void PerformCalculation() {
            try {
                // Parse input values
                if (!int.TryParse(UICurrentLevel?.Text ?? "0", out int currentLevel)) currentLevel = 0;
                if (!int.TryParse(UITargetLevel?.Text ?? "0", out int targetLevel)) targetLevel = 0;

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

                Logger.Debug($"=== Enlightenment List Calculation Complete ===");
                Logger.Debug($"Range: {currentLevel}→{targetLevel}, Levels: {levelsToGain}");

                // Force helper update even if list is empty
                if (UIHelper != null && levelsToGain == 0) {
                    UIHelper.Text = "💡 Enter different levels to see requirements";
                }

            }
            catch (Exception ex) {
                Logger.Debug($"ERROR in PerformCalculation: {ex.Message}");
                Logger.LogException(ex);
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

                    // Column 1: Requirements summary
                    string reqText = BuildRequirementsText(level, levelRequirements);
                    ((HudStaticText)row[1]).Text = reqText;

                    // Column 2: Materials remaining vs needed (before this level)
                    string availText = BuildAvailableText(levelRequirements, remainingMaterials);
                    ((HudStaticText)row[2]).Text = availText;

                    // Column 3: Status - can we do this level with remaining materials?
                    bool hasRequirements = CheckMaterialRequirements(levelRequirements, remainingMaterials);
                    ((HudStaticText)row[3]).Text = hasRequirements ? "Yes" : "No";

                    // Set colors based on requirements
                    var rowColor = hasRequirements ? green : red;
                    for (int col = 0; col < 4; col++) {
                        ((HudStaticText)row[col]).TextColor = rowColor;
                    }

                    if (!hasRequirements) allLevelsReady = false;

                    // Consume materials for this level if we can do it
                    if (hasRequirements) {
                        ConsumeMaterialsForLevel(remainingMaterials, levelRequirements);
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
                var currentLevel = GetCharacterEnlightenmentLevel();

                if (currentLevel < MinimumLevel.Value) {
                    if (DebugMode.Value) {
                        WriteToChat($"[DEBUG] Level {currentLevel} below minimum threshold ({MinimumLevel.Value})");
                    }
                    return;
                }

                // Check if we have materials for the next level
                var nextLevel = currentLevel + 1;
                var materialsNeeded = CalculateMaterialsForLevel(nextLevel);
                var materialsAvailable = GetAvailableMaterials();

                bool hasRequirements = CheckMaterialRequirements(materialsNeeded, materialsAvailable);

                if (hasRequirements) {
                    // Check cooldown
                    var timeSinceLastAttempt = (DateTime.Now - lastEnlightenAttempt).TotalSeconds;
                    if (timeSinceLastAttempt < ENLIGHTEN_COOLDOWN_SECONDS) {
                        if (DebugMode.Value) {
                            WriteToChat($"[DEBUG] Enlightenment on cooldown: {ENLIGHTEN_COOLDOWN_SECONDS - timeSinceLastAttempt:F0}s remaining");
                        }
                        return;
                    }

                    AttemptEnlightenment(false);
                }
                else if (DebugMode.Value && !TestMode.Value) {
                    WriteToChat($"[DEBUG] Insufficient materials for level {nextLevel} enlightenment");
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
            return available.TokensAvailable >= needed.TokensNeeded &&
                   available.MedallionsAvailable >= needed.MedallionsNeeded &&
                   available.VoDTrophiesAvailable >= needed.VoDTrophiesNeeded &&
                   available.YellowPowdersAvailable >= needed.YellowPowdersNeeded &&
                   //available.CoinsAvailable >= needed.CoinsNeeded &&
                   available.LuminanceAvailable >= needed.LuminanceNeeded;
        }

        private void AttemptEnlightenment(bool manual) {
            try {
                // Check basic requirements first
                if (RequireStationary.Value && IsCharacterMoving()) {
                    if (manual || DebugMode.Value) {
                        WriteToChat("Cannot enlighten: Character is moving");
                    }
                    return;
                }

                if (RequireOutside.Value && !IsCharacterOutside()) {
                    if (manual || DebugMode.Value) {
                        WriteToChat("Cannot enlighten: Character must be outside");
                    }
                    return;
                }

                if (!manual && (DateTime.Now - lastEnlightenAttempt).TotalSeconds < ENLIGHTEN_COOLDOWN_SECONDS) {
                    return;
                }

                isAttemptingEnlighten = true;
                lastEnlightenAttempt = DateTime.Now;

                // Send the enlightenment command
                UB.Core.Actions.InvokeChatParser("/enl");

                var currentLevel = GetCharacterEnlightenmentLevel();
                WriteToChat($"Attempting enlightenment from level {currentLevel}...");

                if (DebugMode.Value) {
                    WriteToChat($"[DEBUG] Enlightenment command sent at {DateTime.Now:HH:mm:ss}");
                }

                // Set a timeout to reset the attempting flag
                Timer timeoutTimer = new Timer();
                timeoutTimer.Interval = 10000; // 10 seconds
                timeoutTimer.Tick += (s, e) => {
                    timeoutTimer.Stop();
                    timeoutTimer.Dispose();
                    isAttemptingEnlighten = false;
                };
                timeoutTimer.Start();

            }
            catch (Exception ex) {
                Logger.LogException(ex);
                isAttemptingEnlighten = false;
            }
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
                if (UB.LeaftideView?.view?.Visible == true && AutoCalculate.Value) {
                    PerformCalculation();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void LeaftideView_VisibleChanged(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView.view.Visible) {
                    calculatorRedrawTimer.Start();
                    PerformCalculation(); // Refresh when window becomes visible
                }
                else {
                    calculatorRedrawTimer.Stop();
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

                    WriteToChat($"Enlightenment {currentLevel} → {targetLevel} ({levelsToGain} levels):");
                    WriteToChat($"  Tokens: {materials.TokensNeeded:N0}");
                    WriteToChat($"  Medallions: {materials.MedallionsNeeded:N0}");
                    WriteToChat($"  VoD Trophies: {materials.VoDTrophiesNeeded:N0}");
                    WriteToChat($"  Yellow Powders: {materials.YellowPowdersNeeded:N0}");
                    //WriteToChat($"  Coins: {materials.CoinsNeeded:N0}");
                    WriteToChat($"  Luminance: {materials.LuminanceNeeded:N0}");// ({FormatLargeNumber(materials.LuminanceNeeded)})");
                }
                else {
                    // Open the calculator window
                    if (UB.LeaftideView != null) {
                        UB.LeaftideView.Show();
                        WriteToChat("Opening enlightenment calculator");
                    }
                    else {
                        WriteToChat("Enlightenment calculator window not available");
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error in enlightenment command: {ex.Message}");
            }
        }

        [CommandPattern("enlighten", @"^ *(?<Action>(now|status|toggle|enable|disable|check|test))$")]
        public void DoEnlightenCommand(string command, Match args) {
            if (!IsCompatibleServer()) {
                WriteToChat("Auto-Enlighten functionality is only available on InfiniteLeaftide server");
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
                    WriteToChat($"Auto-enlighten {(AutoEnlightenEnabled.Value ? "enabled" : "disabled")}");
                    break;
                case "enable":
                    AutoEnlightenEnabled.Value = true;
                    WriteToChat("Auto-enlighten enabled");
                    break;
                case "disable":
                    AutoEnlightenEnabled.Value = false;
                    WriteToChat("Auto-enlighten disabled");
                    break;
                case "check":
                    CheckEnlightenmentRequirementsManual();
                    break;
                case "test":
                    TestMode.Value = !TestMode.Value;
                    WriteToChat($"Test mode {(TestMode.Value ? "enabled" : "disabled")} - {(TestMode.Value ? "will show what would happen without actually enlightening" : "will actually attempt enlightenment")}");
                    break;
            }
        }

        private void ShowAutoEnlightenStatus() {
            var currentLevel = GetCharacterEnlightenmentLevel();
            var nextLevel = currentLevel + 1;
            var materialsNeeded = CalculateMaterialsForLevel(nextLevel);
            var materialsAvailable = GetAvailableMaterials();
            var hasRequirements = CheckMaterialRequirements(materialsNeeded, materialsAvailable);

            WriteToChat($"=== Auto-Enlighten Status ===");
            WriteToChat($"Auto-Enlighten: {AutoEnlightenEnabled.Value}");
            WriteToChat($"Current Level: {currentLevel}");
            WriteToChat($"Next Level: {nextLevel}");
            WriteToChat($"Requirements Met: {(hasRequirements ? "YES" : "NO")}");
            WriteToChat($"Check Interval: {CheckIntervalSeconds.Value}s");
            WriteToChat($"Minimum Level: {MinimumLevel.Value}");
            WriteToChat($"Last Attempt: {(lastEnlightenAttempt == DateTime.MinValue ? "Never" : $"{(DateTime.Now - lastEnlightenAttempt).TotalSeconds:F0}s ago")}");
        }

        private void CheckEnlightenmentRequirementsManual() {
            try {
                var currentLevel = GetCharacterEnlightenmentLevel();
                var nextLevel = currentLevel + 1;
                var materialsNeeded = CalculateMaterialsForLevel(nextLevel);
                var materialsAvailable = GetAvailableMaterials();
                bool hasRequirements = CheckMaterialRequirements(materialsNeeded, materialsAvailable);

                WriteToChat($"=== Enlightenment Check (Level {currentLevel} → {nextLevel}) ===");
                WriteToChat($"Tokens needed: {materialsNeeded.TokensNeeded} (have: {materialsAvailable.TokensAvailable})");
                WriteToChat($"Medallions needed: {materialsNeeded.MedallionsNeeded} (have: {materialsAvailable.MedallionsAvailable})");

                if (nextLevel >= 151) {
                    WriteToChat($"VoD Trophies needed: {materialsNeeded.VoDTrophiesNeeded} (have: {materialsAvailable.VoDTrophiesAvailable})");
                    WriteToChat($"Yellow Powders needed: {materialsNeeded.YellowPowdersNeeded} (have: {materialsAvailable.YellowPowdersAvailable})");
                    // Removed coins line - they're not actually needed, just helpful for conversion
                }

                WriteToChat($"Luminance needed: {FormatLargeNumber(materialsNeeded.LuminanceNeeded)} (have: {FormatLargeNumber(materialsAvailable.LuminanceAvailable)})");
                WriteToChat($"Requirements met: {(hasRequirements ? "YES" : "NO")}");

                if (!hasRequirements) {
                    WriteToChat("Missing materials:");
                    if (materialsAvailable.TokensAvailable < materialsNeeded.TokensNeeded) {
                        int tokensShort = materialsNeeded.TokensNeeded - materialsAvailable.TokensAvailable;
                        WriteToChat($"  - {tokensShort} more Enlightenment Tokens");

                        // Add token conversion helper
                        int coinsAvailable = materialsAvailable.CoinsAvailable;
                        int tokensFromCoins = coinsAvailable / 20;
                        if (coinsAvailable >= 20) {
                            WriteToChat($"    (You have {coinsAvailable:N0} coins = {tokensFromCoins} tokens available for conversion)");
                        }
                    }
                    if (materialsAvailable.MedallionsAvailable < materialsNeeded.MedallionsNeeded)
                        WriteToChat($"  - {materialsNeeded.MedallionsNeeded - materialsAvailable.MedallionsAvailable} more Medallions");
                    if (materialsAvailable.VoDTrophiesAvailable < materialsNeeded.VoDTrophiesNeeded)
                        WriteToChat($"  - {materialsNeeded.VoDTrophiesNeeded - materialsAvailable.VoDTrophiesAvailable} more VoD Trophies");
                    if (materialsAvailable.YellowPowdersAvailable < materialsNeeded.YellowPowdersNeeded)
                        WriteToChat($"  - {materialsNeeded.YellowPowdersNeeded - materialsAvailable.YellowPowdersAvailable} more Yellow Powders");
                    // Removed coins missing line since they're not actually required
                    if (materialsAvailable.LuminanceAvailable < materialsNeeded.LuminanceNeeded)
                        WriteToChat($"  - {FormatLargeNumber(materialsNeeded.LuminanceNeeded - materialsAvailable.LuminanceAvailable)} more Luminance");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error checking requirements: {ex.Message}");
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