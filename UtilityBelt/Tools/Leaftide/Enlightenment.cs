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

        // UI Controls
        HudTextBox UICurrentLevel;
        HudTextBox UITargetLevel;

        // Result displays
        HudStaticText UILevelsToGain;
        HudStaticText UITokensNeeded;
        HudStaticText UIMedallionsNeeded;
        HudStaticText UIVoDTrophiesNeeded;
        HudStaticText UIYellowPowdersNeeded;
        HudStaticText UILuminanceNeeded;
        HudStaticText UILuminanceFormatted;
        HudStaticText UICoinsNeeded;

        HudButton UICalculateButton;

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

        private void InitializeUI() {
            try {
                var leaftideView = UB.LeaftideView?.view;
                if (leaftideView == null) {
                    Logger.Debug("ERROR: LeaftideView not available for Enlightenment UI initialization");
                    return;
                }

                //Logger.Debug("Initializing Enlightenment UI controls...");

                // Input controls
                UICurrentLevel = (HudTextBox)leaftideView["EnlightCurrentLevel"];
                UITargetLevel = (HudTextBox)leaftideView["EnlightTargetLevel"];

                // Result displays
                UILevelsToGain = (HudStaticText)leaftideView["EnlightLevelsToGain"];
                UITokensNeeded = (HudStaticText)leaftideView["EnlightTokensNeeded"];
                UIMedallionsNeeded = (HudStaticText)leaftideView["EnlightMedallionsNeeded"];
                UIVoDTrophiesNeeded = (HudStaticText)leaftideView["EnlightVoDTrophiesNeeded"];
                UIYellowPowdersNeeded = (HudStaticText)leaftideView["EnlightYellowPowdersNeeded"];
                //UILuminanceNeeded = (HudStaticText)leaftideView["EnlightLuminanceNeeded"];
                UILuminanceFormatted = (HudStaticText)leaftideView["EnlightLuminanceFormatted"];
                UICoinsNeeded = (HudStaticText)leaftideView["EnlightCoinsNeeded"];

                UICalculateButton = (HudButton)leaftideView["EnlightCalculateButton"];

                // Debug: Check if controls were found
                //Logger.Debug($"EnlightCurrentLevel found: {UICurrentLevel != null}");
                //Logger.Debug($"EnlightTargetLevel found: {UITargetLevel != null}");
                //Logger.Debug($"EnlightCalculateButton found: {UICalculateButton != null}");

                // Set default values
                SetDefaultValues();

                // Set up event handlers
                if (UICalculateButton != null) {
                    //Logger.Debug("Setting up Calculate button event handler");
                    UICalculateButton.Hit += (s, e) => {
                        Logger.Debug("Calculate button clicked!");
                        PerformCalculation();
                    };
                }
                else {
                    Logger.Debug("ERROR: Calculate button not found!");
                }

                // Wire up Auto-Enlighten button from Main tab
                var autoEnlightenButton = (HudButton)leaftideView["AutoEnlightenEnable"];
                if (autoEnlightenButton != null) {
                    //Logger.Debug("Setting up Auto-Enlighten button event handler");
                    autoEnlightenButton.Hit += (s, e) => {
                        // Check if server is compatible before allowing toggle
                        if (!IsCompatibleServer()) {
                            WriteToChat("Auto-enlighten is not available on this server");
                            return;
                        }

                        AutoEnlightenEnabled.Value = !AutoEnlightenEnabled.Value;
                        UpdateAutoEnlightenButtonText(autoEnlightenButton);
                        Logger.Debug($"Auto-Enlighten button clicked! New state: {AutoEnlightenEnabled.Value}");
                    };

                    // Set initial button text
                    UpdateAutoEnlightenButtonText(autoEnlightenButton);
                }

                // Set up auto-calculate if enabled
                if (AutoCalculate.Value) {
                    SetupAutoCalculate();
                }

                // Set up event handlers
                if (UB.LeaftideView?.view != null) {
                    UB.LeaftideView.view.VisibleChanged += LeaftideView_VisibleChanged;
                }

                calculatorRedrawTimer.Tick += CalculatorRedrawTimer_Tick;
                calculatorRedrawTimer.Interval = 1000;

                //Logger.Debug("Enlightenment UI initialized successfully!");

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
                var inputControls = new[] { UICurrentLevel, UITargetLevel };

                foreach (var control in inputControls) {
                    if (control != null) {
                        control.Change += (s, e) => {
                            if (AutoCalculate.Value) PerformCalculation();
                        };
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void PerformCalculation() {
            try {
                //Logger.Debug("PerformCalculation() called");

                // Parse input values
                if (!int.TryParse(UICurrentLevel?.Text ?? "0", out int currentLevel)) currentLevel = 0;
                if (!int.TryParse(UITargetLevel?.Text ?? "0", out int targetLevel)) targetLevel = 0;

                //Logger.Debug($"Calculating: {currentLevel} → {targetLevel}");

                // Calculate levels to gain
                int levelsToGain = Math.Max(0, targetLevel - currentLevel);

                // Calculate material requirements based on enlightenment progression
                var materials = CalculateMaterialsNeeded(currentLevel, targetLevel);

                //Logger.Debug($"Materials calculated: Tokens={materials.TokensNeeded}, Medallions={materials.MedallionsNeeded}");

                // Update result displays
                if (UILevelsToGain != null) UILevelsToGain.Text = levelsToGain.ToString();
                if (UITokensNeeded != null) UITokensNeeded.Text = materials.TokensNeeded.ToString("N0");
                if (UIMedallionsNeeded != null) UIMedallionsNeeded.Text = materials.MedallionsNeeded.ToString("N0");
                if (UIVoDTrophiesNeeded != null) UIVoDTrophiesNeeded.Text = materials.VoDTrophiesNeeded.ToString("N0");
                if (UIYellowPowdersNeeded != null) UIYellowPowdersNeeded.Text = materials.YellowPowdersNeeded.ToString("N0");
                //if (UILuminanceNeeded != null) UILuminanceNeeded.Text = materials.LuminanceNeeded.ToString("N0");
                if (UILuminanceFormatted != null) UILuminanceFormatted.Text = FormatLargeNumber(materials.LuminanceNeeded);
                if (UICoinsNeeded != null) UICoinsNeeded.Text = materials.CoinsNeeded.ToString("N0");

                //Logger.Debug("PerformCalculation() completed successfully");

            }
            catch (Exception ex) {
                Logger.Debug($"ERROR in PerformCalculation: {ex.Message}");
                Logger.LogException(ex);
            }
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
                materials.CoinsNeeded = materialCost * 20;
                materials.LuminanceNeeded = (long)level * 1000000000L; // level * 1 billion
            }
            else if (level >= 6) {
                materials.TokensNeeded = level - 5;
                materials.MedallionsNeeded = materials.TokensNeeded; // For levels > 150, medallions = tokens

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
                materials.TokensAvailable = Util.GetItemCountInInventoryByName("enlighten token");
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
                   available.CoinsAvailable >= needed.CoinsNeeded &&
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
                requirements.VoDTrophiesNeeded += levelCosts.Trophies;
                requirements.YellowPowdersNeeded += levelCosts.YellowPowders;
                requirements.LuminanceNeeded += levelCosts.Luminance;
                requirements.CoinsNeeded += levelCosts.Coins;
            }

            // Medallions = total tokens needed IF target level > 150, otherwise 0
            if (targetLevel > 150) {
                requirements.MedallionsNeeded = requirements.TokensNeeded;
            }

            return requirements;
        }

        private LevelCosts GetLevelCosts(int level) {
            var costs = new LevelCosts();

            // For levels 151+, trophies and yellow powders cost (level - 5)
            if (level >= 151) {
                int materialCost = level - 5;
                costs.Tokens = materialCost;
                costs.Trophies = materialCost;
                costs.YellowPowders = materialCost;
                costs.Coins = materialCost * 20; // 20 coins per material
                costs.Luminance = (long)level * 1000000000L; // level * 1 billion
                                                             // Note: Medallions are calculated separately based on total tokens
            }
            // For levels 6-150
            else if (level >= 6) {
                costs.Tokens = level - 5;
                // Trophies and powders are 0 until level 151
                costs.Trophies = 0;
                costs.YellowPowders = 0;
                costs.Coins = 0;

                // Luminance for levels 50-150
                if (level >= 50) {
                    costs.Luminance = 5000000000L + ((long)(level - 50) * 100000000L); // 5B + (level-50)*100M
                }
            }
            // Levels 1-5: all costs are 0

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
                return Math.Round(value / 1000000000000000.0, 5) + " Quadrillion";
            }
            else if (value >= 1000000000000) {
                return Math.Round(value / 1000000000000.0, 5) + " Trillion";
            }
            else if (value >= 1000000000) {
                return Math.Round(value / 1000000000.0, 5) + " Billion";
            }
            else if (value >= 1000000) {
                return Math.Round(value / 1000000.0, 5) + " Million";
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
                    WriteToChat($"  Coins: {materials.CoinsNeeded:N0}");
                    WriteToChat($"  Luminance: {materials.LuminanceNeeded:N0} ({FormatLargeNumber(materials.LuminanceNeeded)})");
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
                    WriteToChat($"Coins needed: {materialsNeeded.CoinsNeeded} (have: {materialsAvailable.CoinsAvailable})");
                }

                WriteToChat($"Luminance needed: {FormatLargeNumber(materialsNeeded.LuminanceNeeded)} (have: {FormatLargeNumber(materialsAvailable.LuminanceAvailable)})");
                WriteToChat($"Requirements met: {(hasRequirements ? "YES" : "NO")}");

                if (!hasRequirements) {
                    WriteToChat("Missing materials:");
                    if (materialsAvailable.TokensAvailable < materialsNeeded.TokensNeeded)
                        WriteToChat($"  - {materialsNeeded.TokensNeeded - materialsAvailable.TokensAvailable} more Enlighten Tokens");
                    if (materialsAvailable.MedallionsAvailable < materialsNeeded.MedallionsNeeded)
                        WriteToChat($"  - {materialsNeeded.MedallionsNeeded - materialsAvailable.MedallionsAvailable} more Medallions");
                    if (materialsAvailable.VoDTrophiesAvailable < materialsNeeded.VoDTrophiesNeeded)
                        WriteToChat($"  - {materialsNeeded.VoDTrophiesNeeded - materialsAvailable.VoDTrophiesAvailable} more VoD Trophies");
                    if (materialsAvailable.YellowPowdersAvailable < materialsNeeded.YellowPowdersNeeded)
                        WriteToChat($"  - {materialsNeeded.YellowPowdersNeeded - materialsAvailable.YellowPowdersAvailable} more Yellow Powders");
                    if (materialsAvailable.CoinsAvailable < materialsNeeded.CoinsNeeded)
                        WriteToChat($"  - {materialsNeeded.CoinsNeeded - materialsAvailable.CoinsAvailable} more Enlightened Coins");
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