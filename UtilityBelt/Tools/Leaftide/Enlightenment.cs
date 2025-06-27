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
    [Summary("Calculator for enlightenment progression and material requirements.")]
    [FullDescription(@"
    Calculates material requirements for enlightenment progression based on current and target levels.
    Shows exactly how many tokens, medallions, and other materials are needed.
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

        #region Config
        [Summary("Automatically recalculate when values change")]
        public readonly Setting<bool> AutoCalculate = new Setting<bool>(true);
        #endregion

        public Enlightenment(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            base.Init();

            try {
                //Logger.Debug("Enlightenment tool initializing...");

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
            public int TokensNeeded { get; set; } = 0;
            public int MedallionsNeeded { get; set; } = 0;
            public int VoDTrophiesNeeded { get; set; } = 0;
            public int YellowPowdersNeeded { get; set; } = 0;
            public long LuminanceNeeded { get; set; } = 0;
            public int CoinsNeeded { get; set; } = 0;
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

                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}