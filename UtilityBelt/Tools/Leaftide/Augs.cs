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
using Microsoft.Extensions.Logging;

namespace UtilityBelt.Tools {
    [Name("Augs")]
    [Summary("UI for tracking and calculating augmentation costs.")]
    [FullDescription(@"
    Tracks current augmentation levels from /aug command output. Provides a calculator for luminance and coin costs based on target levels.
    ")]
    public class Augs : ToolBase {

        // Add this method to the Augs class
        public Dictionary<string, AugmentationData> GetAugmentations() {
            return augmentations;
        }

        DateTime lastHeartbeat = DateTime.MinValue;

        HudButton UIAugListRefreshCurrent;
        HudStaticText UIAugListRefreshCurrentLoading;
        HudButton UIAugListResetTarget;

        // Controls for UI
        Dictionary<string, HudTextBox> UIAugCurrentControls = new Dictionary<string, HudTextBox>();
        Dictionary<string, HudTextBox> UIAugTargetControls = new Dictionary<string, HudTextBox>();
        Dictionary<string, HudStaticText> UIAugIncreaseControls = new Dictionary<string, HudStaticText>();
        Dictionary<string, HudStaticText> UIAugLumCostControls = new Dictionary<string, HudStaticText>();
        Dictionary<string, HudStaticText> UIAugCoinCostControls = new Dictionary<string, HudStaticText>();

        HudStaticText UIAugTotalCurrent;
        HudStaticText UIAugTotalTarget;
        HudStaticText UIAugTotalIncrease;
        HudStaticText UIAugTotalLumCost;
        HudStaticText UIAugTotalCoinCost;

        HudButton UIAugCopyDiscordButton;
        HudButton UIAugCopyIngameButton;

        // Remove augRedrawTimer and all related logic
        Dictionary<string, AugmentationData> augmentations = new Dictionary<string, AugmentationData>();
        private bool isSubscribedToEvents = false;

        #region Config


        [Summary("Enabled")]
        public Setting<bool> Enabled = new Setting<bool>(false);


        [Summary("AutoRequest")]
        public Setting<bool> AutoRequest = new Setting<bool>(false);

        #endregion

        #region Cost Model Classes
        public class AugmentCostModel {
            public long BaseCost { get; set; }
            public double LinearPercent { get; set; }
        }

        private static readonly Dictionary<string, AugmentCostModel> CostModels = new Dictionary<string, AugmentCostModel>(StringComparer.OrdinalIgnoreCase) {
            { "Creature", new AugmentCostModel { BaseCost = 750_000, LinearPercent = 130 } },
            { "Item",     new AugmentCostModel { BaseCost = 1_000_000, LinearPercent = 165 } },
            { "Life",     new AugmentCostModel { BaseCost = 975_000, LinearPercent = 195 } },
            { "War",      new AugmentCostModel { BaseCost = 750_000, LinearPercent = 140 } },
            { "Void",     new AugmentCostModel { BaseCost = 800_000, LinearPercent = 160 } },
            { "Duration", new AugmentCostModel { BaseCost = 400_000, LinearPercent = 120 } },
            { "Melee",    new AugmentCostModel { BaseCost = 750_000, LinearPercent = 140 } },
            { "Missile",  new AugmentCostModel { BaseCost = 750_000, LinearPercent = 140 } },
            { "Specialization", new AugmentCostModel { BaseCost = 3_000_000, LinearPercent = 200 } },
            { "Summon",   new AugmentCostModel { BaseCost = 500_000, LinearPercent = 125 } },
        };
        #endregion

        #region Augmentation Data Class
        public class AugmentationData {
            public string Name { get; set; }
            public int Current { get; set; }
            public int Target { get; set; }
            public int RetrievedLevel { get; set; }
            public long BaseCost { get; set; }
            public double LinearPercent { get; set; }
            public int CoinCostPerAug { get; set; }
            public DateTime LastUpdated { get; set; }

            public AugmentationData(string name, int current = 0, int target = 0) {
                Name = name;
                Current = current;
                Target = target;
                LastUpdated = DateTime.Now;

                // Get cost model for this augmentation type
                if (CostModels.TryGetValue(name, out var costModel)) {
                    BaseCost = costModel.BaseCost;
                    LinearPercent = costModel.LinearPercent;
                }
                else {
                    // Default values if not found
                    BaseCost = 750_000;
                    LinearPercent = 0.40;
                }

                // Set coin costs based on aug type
                switch (name.ToLower()) {
                    case "creature":
                        CoinCostPerAug = 3;
                        break;
                    case "life":
                        CoinCostPerAug = 12;
                        break;
                    case "item":
                        CoinCostPerAug = 18;
                        break;
                    case "war":
                    case "void":
                    case "duration":
                    case "melee":
                    case "missile":
                    case "specialization":
                    case "summon":
                    default:
                        CoinCostPerAug = 5;
                        break;
                }
            }

            public int Increase => Math.Max(0, Target - Current);

            public long CalculateLuminanceCost() {
                if (Target <= Current) {
                    Logger.Debug($"[CalculateLuminanceCost] No increase for {Name}: Current={Current}, Target={Target}");
                    return 0;
                }

                long targetCumulativeCost = GetCumulativeCost(Target);
                long currentCumulativeCost = GetCumulativeCost(Current);
                long result = targetCumulativeCost - currentCumulativeCost;

                //Logger.WriteToChat($"[CalculateLuminanceCost] {Name}: Target={Target}, Current={Current}, TargetCost={targetCumulativeCost:N0}, CurrentCost={currentCumulativeCost:N0}, Result={result:N0}");

                return result;
            }

            private long GetCumulativeCost(int augLevel) {
                if (augLevel <= 0) return 0;

                double totalCost = 0;
                int softCap = GetSoftCap();
                int secondSoftCap = GetSecondSoftCap();
                int thirdSoftCap = GetThirdSoftCap();
                int fourthSoftCap = GetFourthSoftCap();
                double incrementCost = BaseCost * (LinearPercent / 100.0);

                for (int i = 1; i <= augLevel; i++) {
                    double individualLevelCost;
                    double baseLevelCost = BaseCost + (i - 1) * incrementCost;

                    if (i < softCap) {
                        // Tier 1: 1x multiplier (normal cost)
                        individualLevelCost = baseLevelCost;
                    }
                    else if (i < secondSoftCap) {
                        // Tier 2: 4x multiplier
                        individualLevelCost = 4.0 * baseLevelCost;
                    }
                    else if (i < thirdSoftCap) {
                        // Tier 3: 8x multiplier (x8 Base Multiplier)
                        individualLevelCost = 8.0 * baseLevelCost;
                    }
                    else if (i < fourthSoftCap) {
                        // Tier 4: 16x multiplier (x16 Base Multiplier)
                        individualLevelCost = 16.0 * baseLevelCost;
                    }
                    else {
                        // Beyond Tier 4: continue with 24x multiplier
                        individualLevelCost = 24.0 * baseLevelCost;
                    }

                    totalCost += individualLevelCost;
                }

                if (totalCost < 0 || double.IsNaN(totalCost) || double.IsInfinity(totalCost)) {
                    return 0;
                }

                return totalCost > long.MaxValue ? long.MaxValue : (long)totalCost;
            }

            private int GetSoftCap() {
                switch (Name.ToLower()) {
                    case "creature":
                        return 2750;
                    case "item":
                        return 1250;
                    case "war":
                    case "missile":
                    case "void":
                    case "melee":
                        return 1750;
                    case "duration":
                    case "life":
                        return 1000;
                    case "specialization":
                    case "summon":
                    default:
                        return 1750; // Default soft cap
                }
            }

            private int GetSecondSoftCap() {
                switch (Name.ToLower()) {
                    case "creature":
                        return 4000;
                    case "item":
                        return 2000;
                    case "war":
                    case "missile":
                    case "void":
                    case "melee":
                        return 2500;
                    case "duration":
                    case "life":
                        return 2000;
                    case "specialization":
                    case "summon":
                    default:
                        return 2500; // Default soft cap
                }
            }

            private int GetThirdSoftCap() {
                switch (Name.ToLower()) {
                    case "creature":
                        return 4750;
                    case "item":
                        return 3000;
                    case "war":
                    case "missile":
                    case "void":
                    case "melee":
                    case "life":
                        return 3000;
                    case "duration":
                        return 2500;
                    case "specialization":
                    case "summon":
                    default:
                        return 3000; // Default third soft cap
                }
            }

            private int GetFourthSoftCap() {
                switch (Name.ToLower()) {
                    case "creature":
                        return 5250;
                    case "item":
                        return 3500;
                    case "duration":
                        return 3000;
                    case "war":
                    case "missile":
                    case "void":
                    case "melee":
                    case "life":
                        return 3750;
                    case "specialization":
                    case "summon":
                    default:
                        return 3750; // Default fourth soft cap
                }
            }

            public int CalculateCoinCost() {
                return Increase * CoinCostPerAug;
            }

            public override string ToString() {
                return $"{Name}: {Current} → {Target} (+{Increase})";
            }
        }
        #endregion

        #region Commands
        #region /ub augs
        [Summary("Refreshes your augmentation levels with /aug command.")]
        [Usage("/ub augs")]
        [Example("/ub augs", "Refreshes your augmentation levels and updates the UI")]
        [CommandPattern("augs", @"")]
        public void DoAugs(string command, Match args) {
            WriteToChat($"Refreshing augmentation levels");
            GetAugmentationList();
        }
        #endregion
        #endregion

        public Augs(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            if (UB.WorldName != "InfiniteLeaftide" && !UB.Plugin.ForceLeaftideFeatures.Value) return;
            base.Init();

            try {
                Logger.Debug("Augs tool initializing...");

                // Initialize default augmentation data first
                InitializeDefaultAugmentations();

                // Wait for LeaftideView to be ready
                if (UB.LeaftideView?.view == null) {
                    Logger.Debug("LeaftideView not ready, waiting...");
                    // Set up a timer to retry initialization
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
                Logger.Debug($"ERROR: Augs Init failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void InitializeUI() {
            try {
                var leaftideView = UB.LeaftideView?.view;
                if (leaftideView == null) {
                    Logger.Debug("ERROR: LeaftideView not available for UI initialization");
                    return;
                }

                Logger.Debug("Initializing Augs UI controls...");

                UIAugListRefreshCurrent = (HudButton)leaftideView["AugListRefreshCurrent"];
                UIAugListRefreshCurrentLoading = (HudStaticText)leaftideView["AugListRefreshCurrentLoading"];
                UIAugListResetTarget = (HudButton)leaftideView["AugListResetTarget"];

                if (UIAugListRefreshCurrent == null) {
                    Logger.Debug("ERROR: AugListRefreshCurrent button not found!");
                    return;
                }

                // Initialize individual controls for each aug type
                string[] augTypes = { "Creature", "Item", "Life", "War", "Void", "Duration", "Specialization", "Summon", "Melee", "Missile" };

                foreach (string augType in augTypes) {
                    try {
                        UIAugCurrentControls[augType] = (HudTextBox)leaftideView[$"Aug{augType}Current"];
                        UIAugTargetControls[augType] = (HudTextBox)leaftideView[$"Aug{augType}Target"];
                        UIAugIncreaseControls[augType] = (HudStaticText)leaftideView[$"Aug{augType}Increase"];
                        UIAugLumCostControls[augType] = (HudStaticText)leaftideView[$"Aug{augType}LumCost"];
                        UIAugCoinCostControls[augType] = (HudStaticText)leaftideView[$"Aug{augType}CoinCost"];

                        if (UIAugTargetControls[augType] == null) {
                            Logger.Debug($"ERROR: Aug{augType}Target control not found!");
                        }

                        // Set up change handlers for current and target textboxes
                        if (UIAugCurrentControls[augType] != null) {
                            string capturedAugType = augType; // Capture for lambda
                            UIAugCurrentControls[augType].Change += (s, e) => { OnCurrentChanged(capturedAugType); };
                        }
                        if (UIAugTargetControls[augType] != null) {
                            string capturedAugType = augType; // Capture for lambda
                            UIAugTargetControls[augType].Change += (s, e) => { OnTargetChanged(capturedAugType); };
                        }
                    }
                    catch (Exception ex) {
                        Logger.Debug($"ERROR: Failed to initialize {augType} controls: {ex.Message}");
                    }
                }

                UIAugTotalCurrent = (HudStaticText)leaftideView["AugTotalCurrent"];
                UIAugTotalTarget = (HudStaticText)leaftideView["AugTotalTarget"];
                UIAugTotalIncrease = (HudStaticText)leaftideView["AugTotalIncrease"];
                UIAugTotalLumCost = (HudStaticText)leaftideView["AugTotalLumCost"];
                UIAugTotalCoinCost = (HudStaticText)leaftideView["AugTotalCoinCost"];

                // Copy buttons
                try {
                    UIAugCopyDiscordButton = (HudButton)leaftideView["AugCopyDiscordButton"];
                    if (UIAugCopyDiscordButton == null) {
                        Logger.Debug("ERROR: AugCopyDiscordButton not found in view!");
                    }
                }
                catch (Exception ex) {
                    Logger.Debug($"ERROR getting AugCopyDiscordButton: {ex.Message}");
                }

                try {
                    UIAugCopyIngameButton = (HudButton)leaftideView["AugCopyIngameButton"];
                    if (UIAugCopyIngameButton == null) {
                        Logger.Debug("ERROR: AugCopyIngameButton not found in view!");
                    }
                }
                catch (Exception ex) {
                    Logger.Debug($"ERROR getting AugCopyIngameButton: {ex.Message}");
                }

                UIAugListRefreshCurrent.Hit += (s, e) => {
                    Logger.Debug("Refresh button clicked!");
                    GetAugmentationList();
                    ResetTargetsToCurrentValues();
                };

                if (UIAugListResetTarget != null) {
                    UIAugListResetTarget.Hit += (s, e) => {
                        Logger.Debug("Reset Target button clicked!");
                        ResetTargetsToCurrentValues();
                    };
                    Logger.Debug("Reset Target button event handler attached");
                }
                else {
                    Logger.Debug("ERROR: Cannot attach Reset Target button - control is null");
                }

                if (UIAugCopyDiscordButton != null) {
                    UIAugCopyDiscordButton.Hit += AugCopyDiscordFormat_Hit;
                    Logger.Debug("Discord copy button event handler attached");
                }
                else {
                    Logger.Debug("ERROR: Cannot attach Discord copy button - control is null");
                }

                if (UIAugCopyIngameButton != null) {
                    UIAugCopyIngameButton.Hit += AugIngameDiscordFormat_Hit;
                    Logger.Debug("In-game copy button event handler attached");
                }
                else {
                    Logger.Debug("ERROR: Cannot attach In-game copy button - control is null");
                }

                // Set up event handlers
                if (UB.LeaftideView?.view != null) {
                    UB.LeaftideView.view.VisibleChanged += LeaftideView_VisibleChanged;
                }

                Logger.Debug("Augs UI initialized successfully!");

                // Initial display update
                DrawAugmentationList();
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR: Augs UI Init failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private string FormatNumber(long value) {
            if (value >= 1000000000) {
                return (value / 1000000000.0).ToString("0.#") + "B";
            }
            else if (value >= 1000000) {
                return (value / 1000000.0).ToString("0.#") + "M";
            }
            else if (value >= 1000) {
                return (value / 1000.0).ToString("0.#") + "K";
            }
            else {
                return value.ToString();
            }
        }

        private void OnTargetChanged(string augType) {
            try {
                var key = augType.ToLower();
                if (augmentations.ContainsKey(key)) {
                    var targetText = UIAugTargetControls[augType].Text;
                    if (int.TryParse(targetText, out int newTarget)) {
                        Logger.Debug($"[OnTargetChanged] {augType} target changed to {newTarget}");
                        augmentations[key].Target = Math.Max(0, newTarget);
                        UpdateAugDisplay(augType);
                        UpdateTotals();
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }


        private void ResetTargetsToCurrentValues() {
            try {
                Logger.Debug("Resetting current values to retrieved levels and targets to current values...");

                string[] augTypes = { "Creature", "Item", "Life", "War", "Void", "Duration", "Specialization", "Summon", "Melee", "Missile" };

                foreach (string augType in augTypes) {
                    var key = augType.ToLower();
                    if (augmentations.ContainsKey(key)) {
                        var aug = augmentations[key];

                        Logger.Debug($"Processing {augType}: Retrieved={aug.RetrievedLevel}, Current={aug.Current}");

                        // Use retrieved level if available, otherwise keep current
                        if (aug.RetrievedLevel > 0) {
                            aug.Current = aug.RetrievedLevel;
                            Logger.Debug($"Updated {augType} Current from {aug.Current} to {aug.RetrievedLevel}");
                        }
                        else {
                            Logger.Debug($"No retrieved level for {augType}, keeping Current={aug.Current}");
                        }

                        // Set target to match current (always reset, not just when 0)
                        aug.Target = aug.Current;
                        Logger.Debug($"Reset {augType} Target to Current: {aug.Target}");

                        // Update the UI textboxes with explicit logging
                        if (UIAugCurrentControls.ContainsKey(augType) && UIAugCurrentControls[augType] != null) {
                            Logger.Debug($"Setting {augType} Current textbox to: {aug.Current}");
                            UIAugCurrentControls[augType].Text = aug.Current.ToString();
                        }
                        else {
                            Logger.Debug($"ERROR: Current control for {augType} not found!");
                        }

                        if (UIAugTargetControls.ContainsKey(augType) && UIAugTargetControls[augType] != null) {
                            Logger.Debug($"Setting {augType} Target textbox to: {aug.Current}");
                            UIAugTargetControls[augType].Text = aug.Current.ToString();
                        }
                        else {
                            Logger.Debug($"ERROR: Target control for {augType} not found!");
                        }

                        // Update the display for this aug type
                        UpdateAugDisplay(augType);
                    }
                    else {
                        Logger.Debug($"Augmentation data for {augType} not found!");
                    }
                }

                // Update totals
                UpdateTotals();

                WriteToChat("Current values updated from server data and targets reset to current values.");
                Logger.Debug("Reset operation completed");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"ERROR in ResetTargetsToCurrentValues: {ex.Message}");
            }
        }

        private void AugCopyDiscordFormat_Hit(object sender, EventArgs e) {
            try {
                Logger.Debug("Discord copy button clicked!");
                var discordFormat = FormatAugDataForDiscord();
                CopyToClipboard(discordFormat);
                WriteToChat("Augmentation data copied to clipboard (Discord format)");
            }
            catch (Exception ex) {
                Logger.Debug($"Copy Discord format error: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void OnCurrentChanged(string augType) {
            try {
                var key = augType.ToLower();
                if (augmentations.ContainsKey(key)) {
                    var currentText = UIAugCurrentControls[augType].Text;
                    if (int.TryParse(currentText, out int newCurrent)) {
                        augmentations[key].Current = Math.Max(0, newCurrent);
                        UpdateAugDisplay(augType);
                        UpdateTotals();
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void AugIngameDiscordFormat_Hit(object sender, EventArgs e) {
            try {
                Logger.Debug("In-game copy button clicked!");
                var ingameFormat = FormatAugDataForIngame();
                CopyToClipboard(ingameFormat);
                WriteToChat("Augmentation data copied to clipboard (In-game format)");
            }
            catch (Exception ex) {
                Logger.Debug($"Copy In-game format error: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private string FormatAugDataForDiscord() {
            //Logger.WriteToChat("FormatAugDataForDiscord");
            var totalCurrent = augmentations.Values.Sum(a => a.Current);
            var totalTarget = augmentations.Values.Sum(a => a.Target);
            var totalIncrease = augmentations.Values.Sum(a => a.Increase);
            var totalLumCost = augmentations.Values.Sum(a => a.CalculateLuminanceCost());
            var totalCoinCost = augmentations.Values.Sum(a => a.CalculateCoinCost());

            var result = $"```\n" +
                         $"⚔️ Augmentations - {UB.Core.CharacterFilter.Name}\n" +
                         $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                         $"{"Type",-13} {"Current",-8} {"Target",-8} {"Inc",-5} {"Lum Cost",-10} {"Coins",-6}\n" +
                         $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";

            string[] augTypes = { "Creature", "Item", "Life", "War", "Void", "Duration", "Specialization", "Summon", "Melee", "Missile" };

            foreach (string augType in augTypes) {
                var key = augType.ToLower();
                if (augmentations.ContainsKey(key)) {
                    var aug = augmentations[key];
                    if (aug.Current > 0 || aug.Target > 0) {
                        var lumCostFormatted = FormatNumber(aug.CalculateLuminanceCost());
                        result += $"{augType,-13} {aug.Current,-8} {aug.Target,-8} {aug.Increase,-5} {lumCostFormatted,-10} {aug.CalculateCoinCost(),-6}\n";
                    }
                }
            }

            result += $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n";
            result += $"{"TOTALS:",-13} {totalCurrent,-8} {totalTarget,-8} {totalIncrease,-5} {FormatNumber(totalLumCost),-10} {totalCoinCost,-6}\n";
            result += $"```";

            return result;
        }

        private string FormatAugDataForIngame() {
            var totalCurrent = augmentations.Values.Sum(a => a.Current);

            // Short names for augmentations to keep the format compact
            var shortNames = new Dictionary<string, string> {
        { "creature", "Crit" },
        { "item", "Item" },
        { "life", "Life" },
        { "war", "War" },
        { "void", "Void" },
        { "duration", "Dur" },
        { "specialization", "Spec" },
        { "summon", "Sum" },
        { "melee", "Mel" },
        { "missile", "Mis" }
    };

            var augParts = new List<string>();
            string[] augTypes = { "Creature", "Item", "Life", "War", "Void", "Duration", "Specialization", "Summon", "Melee", "Missile" };

            foreach (string augType in augTypes) {
                var key = augType.ToLower();
                if (augmentations.ContainsKey(key)) {
                    var aug = augmentations[key];
                    if (aug.Current > 0) {
                        // Show current values only: CR: 2500
                        augParts.Add($"{shortNames[key]}: {aug.Current:N0}");
                    }
                }
            }

            // Build result in bank format
            var result = $"Augmentation Levels - {UB.Core.CharacterFilter.Name}";

            if (augParts.Count > 0) {
                result += " | " + string.Join(" | ", augParts);
            }

            // Add total current augs
            result += $" | Total: {totalCurrent:N0}";

            // Add timestamp
            result += $" | Updated: {DateTime.Now:h:mm tt}";

            return result;
        }

        private void CopyToClipboard(string text) {
            try {
                System.Windows.Forms.Clipboard.SetText(text);
            }
            catch (Exception ex) {
                Logger.Debug($"Failed to copy to clipboard: {ex.Message}");
                // Fallback: write to chat so user can manually copy
                WriteToChat("Copy failed - here's the text to copy manually:");
                WriteToChat(text);
            }
        }

        private void UpdateAugDisplay(string augType) {
            try {
                //Logger.WriteToChat("UpdateAugDisplay");
                var key = augType.ToLower();
                if (!augmentations.ContainsKey(key) || !UIAugCurrentControls.ContainsKey(augType)) {
                    Logger.Debug($"[UpdateAugDisplay] Cannot update display for '{augType}' – missing data or controls.");
                    return;
                }

                var aug = augmentations[key];

                Logger.Debug($"[UpdateAugDisplay] Updating '{augType}' → Current={aug.Current}, Target={aug.Target}, Increase={aug.Increase}");

                long lumCost = aug.CalculateLuminanceCost();
                int coinCost = aug.CalculateCoinCost();

                Logger.Debug($"[UpdateAugDisplay] {augType} LumCost={lumCost:N0}, CoinCost={coinCost}");

                if (UIAugCurrentControls[augType] != null)
                    UIAugCurrentControls[augType].Text = aug.Current.ToString();

                if (UIAugTargetControls[augType] != null)
                    UIAugTargetControls[augType].Text = aug.Target.ToString();

                if (UIAugIncreaseControls[augType] != null)
                    UIAugIncreaseControls[augType].Text = aug.Increase.ToString();

                if (UIAugLumCostControls[augType] != null) {
                    Logger.Debug($"[UpdateAugDisplay] Setting UIAugLumCostControls[{augType}] = {FormatNumber(lumCost)}");
                    UIAugLumCostControls[augType].Text = FormatNumber(lumCost);
                }

                if (UIAugCoinCostControls[augType] != null) {
                    Logger.Debug($"[UpdateAugDisplay] Setting UIAugCoinCostControls[{augType}] = {coinCost}");
                    UIAugCoinCostControls[augType].Text = coinCost.ToString("N0");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"[UpdateAugDisplay] ERROR updating '{augType}': {ex.Message}");
            }
        }


        private void DrawAugmentationList() {
            try {
                if (UIAugTotalCurrent == null) {
                    Logger.Debug("UI controls not ready, skipping draw");
                    return;
                }

                Logger.Debug("Drawing augmentation list...");

                string[] augTypes = { "Creature", "Item", "Life", "War", "Void", "Duration", "Specialization", "Summon", "Melee", "Missile" };

                foreach (string augType in augTypes) {
                    var key = augType.ToLower();
                    if (augmentations.ContainsKey(key)) {
                        UpdateAugDisplay(augType);
                    }
                }

                UpdateTotals();
                Logger.Debug("Augmentation list drawn successfully");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"ERROR in DrawAugmentationList: {ex.Message}");
            }
        }

        private void UpdateTotals() {
            try {
                //Logger.WriteToChat("Update Totals");
                if (UIAugTotalCurrent == null) return; // Controls not initialized yet

                long totalLumCost = 0;
                int totalCoinCost = 0;
                int totalCurrent = 0;
                int totalIncrease = 0;
                int totalTarget = 0;

                string[] augTypes = { "Creature", "Item", "Life", "War", "Void", "Duration", "Specialization", "Summon", "Melee", "Missile" };

                foreach (string augType in augTypes) {
                    var key = augType.ToLower();
                    if (augmentations.ContainsKey(key)) {
                        var aug = augmentations[key];
                        totalCurrent += aug.Current;
                        totalIncrease += aug.Increase;
                        totalTarget += aug.Target;
                        totalLumCost += aug.CalculateLuminanceCost();
                        totalCoinCost += aug.CalculateCoinCost();
                    }
                }

                UIAugTotalCurrent.Text = totalCurrent.ToString("N0");
                UIAugTotalIncrease.Text = totalIncrease.ToString("N0");
                UIAugTotalTarget.Text = totalTarget.ToString("N0");
                UIAugTotalLumCost.Text = FormatNumber(totalLumCost);
                UIAugTotalCoinCost.Text = totalCoinCost.ToString("N0");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void InitializeDefaultAugmentations() {
            string[] augTypes = { "Creature", "Item", "Life", "War", "Void", "Duration", "Specialization", "Summon", "Melee", "Missile" };

            foreach (string augType in augTypes) {
                if (!augmentations.ContainsKey(augType.ToLower())) {
                    augmentations[augType.ToLower()] = new AugmentationData(augType);
                }
            }
        }

        private void Core_CommandLineText(object sender, ChatParserInterceptEventArgs e) {
            try {
                if (e.Text == "/aug" || e.Text == "@aug") {
                    GetAugmentationList();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            try {
                UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
            }
            catch (Exception ex) {
                // Loggiing too early was causing issues. Just not logging here.
            }
        }


        private bool GettingAugmentations = false;
        private bool GotFirstAugmentation = false;

        public void GetAugmentationList() {
            Logger.Debug("GetAugmentationList called");

            // If already running, check if it's been stuck for too long (30 seconds)
            if (GettingAugmentations) {
                if (DateTime.UtcNow - lastHeartbeat > TimeSpan.FromSeconds(30)) {
                    Logger.Debug("Previous GetAugmentationList call appears stuck, resetting...");
                    GettingAugmentations = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    
                    if (UIAugListRefreshCurrent != null && UIAugListRefreshCurrentLoading != null) {
                        UIAugListRefreshCurrent.Visible = true;
                        UIAugListRefreshCurrentLoading.Visible = false;
                    }
                }
                else {
                    LogError("GetAugmentationList called while it was already running");
                    return;
                }
            }

            GettingAugmentations = true;
            GotFirstAugmentation = false;
            UB.Core.RenderFrame += Core_RenderFrame;
            lastHeartbeat = DateTime.UtcNow;

            if (UIAugListRefreshCurrent != null && UIAugListRefreshCurrentLoading != null) {
                UIAugListRefreshCurrent.Visible = false;
                UIAugListRefreshCurrentLoading.Visible = true;
            }

            try {
                Logger.Debug("Calling /aug command");
                UB.Core.Actions.InvokeChatParser("/aug");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Error($"ERROR calling /aug: {ex.Message}");
                // Reset flag on error so it can be retried
                GettingAugmentations = false;
                UB.Core.RenderFrame -= Core_RenderFrame;
                
                if (UIAugListRefreshCurrent != null && UIAugListRefreshCurrentLoading != null) {
                    UIAugListRefreshCurrent.Visible = true;
                    UIAugListRefreshCurrentLoading.Visible = false;
                }
            }
        }

        public void Current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                // Eat the ("---")) line that appears before augmentation output
                if (GettingAugmentations && e.Text.Trim().StartsWith("---")) {
                    e.Eat = true;
                    return;
                }

                if (GettingAugmentations && e.Text.Contains("Advanced Augmentation Levels:")) {
                    GotFirstAugmentation = true;
                    lastHeartbeat = DateTime.UtcNow;
                    Logger.Debug("Found augmentation header");
                    e.Eat = true;
                    return;
                }

                // Read augmentation level lines
                if (GettingAugmentations && IsAugmentationLine(e.Text)) {
                    var match = Regex.Match(e.Text.Trim(), @"^(\w+):\s*([\d,]+)$");
                    if (match.Success) {
                        string augType = match.Groups[1].Value;
                        int level = int.Parse(match.Groups[2].Value.Replace(",", ""));  // remove commas

                        UpdateAugmentationLevel(augType, level);
                        lastHeartbeat = DateTime.UtcNow;
                        e.Eat = true;
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private bool IsAugmentationLine(string text) {
            var trimmed = text.Trim();
            if (string.IsNullOrWhiteSpace(trimmed)) return false;

            return Regex.IsMatch(trimmed, @"^(\w+):\s*([\d,]+)$");
        }

        private void UpdateAugmentationLevel(string augType, int level) {
            try {
                string key = augType.ToLower();

                if (augmentations.ContainsKey(key)) {
                    var aug = augmentations[key];
                    // Store the retrieved level AND update Current automatically
                    aug.RetrievedLevel = level;
                    aug.Current = level;  // Add this line
                    aug.LastUpdated = DateTime.Now;

                    Logger.Debug($"Retrieved {augType}: Level={level}, Current={aug.Current}, RetrievedLevel={aug.RetrievedLevel}");
                }
                else {
                    var newAug = new AugmentationData(augType, 0, 0);
                    newAug.RetrievedLevel = level;
                    augmentations[key] = newAug;
                    Logger.Debug($"Created new aug {augType}: Retrieved={level}, Current=0, RetrievedLevel={newAug.RetrievedLevel}");
                }

                if (UB.LeaftideView?.view?.Visible == true) {
                    UpdateTotals();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"ERROR in UpdateAugmentationLevel for {augType}: {ex.Message}");
            }
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            if (!GettingAugmentations) {
                UB.Core.RenderFrame -= Core_RenderFrame;
                return;
            }

            if (GotFirstAugmentation) {
                if (DateTime.UtcNow - lastHeartbeat > TimeSpan.FromSeconds(2)) {
                    GettingAugmentations = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;

                    if (UIAugListRefreshCurrent != null && UIAugListRefreshCurrentLoading != null) {
                        UIAugListRefreshCurrent.Visible = true;
                        UIAugListRefreshCurrentLoading.Visible = false;
                    }

                    Logger.Debug($"Augmentation data updated.");

                    // Auto-apply retrieved data to Current values and set targets if they're 0
                    ApplyRetrievedDataAndSetTargets();

                    DrawAugmentationList();
                }
            }
            else {
                if (DateTime.UtcNow - lastHeartbeat > TimeSpan.FromSeconds(15)) {
                    LogError("Timeout (15s) getting augmentation levels");
                    GettingAugmentations = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;

                    if (UIAugListRefreshCurrent != null && UIAugListRefreshCurrentLoading != null) {
                        UIAugListRefreshCurrent.Visible = true;
                        UIAugListRefreshCurrentLoading.Visible = false;
                    }
                }
            }
        }

        private void ApplyRetrievedDataAndSetTargets() {
            try {
                Logger.Debug("Applying retrieved data and setting targets for zero values...");

                string[] augTypes = { "Creature", "Item", "Life", "War", "Void", "Duration", "Specialization", "Summon", "Melee", "Missile" };

                foreach (string augType in augTypes) {
                    var key = augType.ToLower();
                    if (augmentations.ContainsKey(key)) {
                        var aug = augmentations[key];

                        // Use retrieved level if available
                        if (aug.RetrievedLevel > 0) {
                            aug.Current = aug.RetrievedLevel;
                        }

                        // Set target to current only if target is currently 0
                        if (aug.Target == 0) {
                            aug.Target = aug.Current;
                        }

                        // Update UI controls
                        if (UIAugCurrentControls.ContainsKey(augType) && UIAugCurrentControls[augType] != null) {
                            UIAugCurrentControls[augType].Text = aug.Current.ToString();
                        }
                        if (UIAugTargetControls.ContainsKey(augType) && UIAugTargetControls[augType] != null) {
                            UIAugTargetControls[augType].Text = aug.Target.ToString();
                        }

                        UpdateAugDisplay(augType);
                    }
                }

                UpdateTotals();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void LeaftideView_VisibleChanged(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView.view.Visible) {
                    Logger.Debug("Augs UI opened - refreshing data");

                    if (!isSubscribedToEvents) {
                        UB.Core.ChatBoxMessage += Current_ChatBoxMessage;
                        UB.Core.CommandLineText += Core_CommandLineText;
                        isSubscribedToEvents = true;
                        Logger.Debug("Subscribed to chat events");
                    }

                    GetAugmentationList();

                    // Start timer for periodic updates
                    // augRedrawTimer.Start(); // Removed
                }
                else {
                    Logger.Debug("Augs UI closed");

                    // Unsubscribe from events when UI is closed
                    if (isSubscribedToEvents) {
                        UB.Core.ChatBoxMessage -= Current_ChatBoxMessage;
                        UB.Core.CommandLineText -= Core_CommandLineText;
                        isSubscribedToEvents = false;
                        Logger.Debug("Unsubscribed from chat events");
                    }

                    // augRedrawTimer.Stop(); // Removed
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Error in LeaftideView_VisibleChanged: {ex.Message}");
            }
        }

        public void UpdateAugmentationTarget(string augType, int newTarget) {
            try {
                var key = augType.ToLower();
                if (augmentations.ContainsKey(key)) {
                    augmentations[key].Target = Math.Max(0, newTarget);
                    UpdateAugDisplay(augType);
                    UpdateTotals();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
                    UB.Core.RenderFrame -= Core_RenderFrame;

                    // Clean up dynamic subscriptions
                    if (isSubscribedToEvents) {
                        UB.Core.ChatBoxMessage -= Current_ChatBoxMessage;
                        UB.Core.CommandLineText -= Core_CommandLineText;
                        isSubscribedToEvents = false;
                    }

                    // Remove LeaftideView event handler
                    if (UB.LeaftideView?.view != null) {
                        UB.LeaftideView.view.VisibleChanged -= LeaftideView_VisibleChanged;
                    }

                    // augRedrawTimer.Stop(); // Removed
                    // augRedrawTimer.Dispose(); // Removed

                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}