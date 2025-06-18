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

        HudButton UIAugListRefresh;
        HudStaticText UIAugListRefreshLoading;
        HudButton UIAugResetButton;

        // Individual controls for each aug type
        Dictionary<string, HudStaticText> UIAugCurrentControls = new Dictionary<string, HudStaticText>();
        Dictionary<string, HudTextBox> UIAugTargetControls = new Dictionary<string, HudTextBox>();
        Dictionary<string, HudStaticText> UIAugIncreaseControls = new Dictionary<string, HudStaticText>();
        Dictionary<string, HudStaticText> UIAugLumCostControls = new Dictionary<string, HudStaticText>();
        Dictionary<string, HudStaticText> UIAugCoinCostControls = new Dictionary<string, HudStaticText>();

        HudStaticText UIAugTotalCurrent;
        HudStaticText UIAugTotalTarget;
        HudStaticText UIAugTotalIncrease;
        HudStaticText UIAugTotalLumCost;
        HudStaticText UIAugTotalCoinCost;

        // Copy buttons
        HudButton UIAugCopyDiscordButton;
        HudButton UIAugCopyIngameButton;

        Timer augRedrawTimer = new Timer();
        Dictionary<string, AugmentationData> augmentations = new Dictionary<string, AugmentationData>();

        #region Config


        [Summary("Enabled")]
        public Setting<bool> Enabled = new Setting<bool>(false);


        [Summary("AutoRequest")]
        public Setting<bool> AutoRequest = new Setting<bool>(false);

        #endregion

        #region Augmentation Data Class
        public class AugmentationData {
            public string Name { get; set; }
            public int Current { get; set; }
            public int Target { get; set; }
            public long BaseCost { get; set; }
            public double PercentIncrease { get; set; }
            public int CoinCostPerAug { get; set; }
            public DateTime LastUpdated { get; set; }

            public AugmentationData(string name, int current = 0, int target = 0) {
                Name = name;
                Current = current;
                Target = target;
                LastUpdated = DateTime.Now;

                // Set base costs and percentages based on aug type
                switch (name.ToLower()) {
                    case "creature":
                        BaseCost = 750000;
                        PercentIncrease = 0.30000001192092896;
                        CoinCostPerAug = 3;
                        break;
                    case "life":
                        BaseCost = 975000;
                        PercentIncrease = 0.949999988079071;
                        CoinCostPerAug = 12;
                        break;
                    case "item":
                        BaseCost = 1000000;
                        PercentIncrease = 0.6499999761581421;
                        CoinCostPerAug = 18;
                        break;
                    case "war":
                        BaseCost = 750000;
                        PercentIncrease = 0.4000000059604645;
                        CoinCostPerAug = 5;
                        break;
                    case "void":
                        BaseCost = 800000;
                        PercentIncrease = 0.6000000238418579;
                        CoinCostPerAug = 5;
                        break;
                    case "duration":
                        BaseCost = 400000;
                        PercentIncrease = 0.20000000298023224;
                        CoinCostPerAug = 5;
                        break;
                    case "melee":
                        BaseCost = 750000;
                        PercentIncrease = 0.4000000059604645;
                        CoinCostPerAug = 5;
                        break;
                    case "missile":
                        BaseCost = 750000;
                        PercentIncrease = 0.4000000059604645;
                        CoinCostPerAug = 5;
                        break;
                    case "specialization":
                        BaseCost = 750000;
                        PercentIncrease = 0.4000000059604645;
                        CoinCostPerAug = 5;
                        break;
                    case "summon":
                        BaseCost = 750000;
                        PercentIncrease = 0.4000000059604645;
                        CoinCostPerAug = 5;
                        break;
                    default:
                        BaseCost = 750000;
                        PercentIncrease = 0.4;
                        CoinCostPerAug = 5;
                        break;
                }
            }

            public int Increase => Math.Max(0, Target - Current);

            public long CalculateLuminanceCost() {
                if (Target <= Current) return 0;

                int augCount = Target - Current;
                double baseCost = (double)BaseCost;
                double totalCost = 0;

                // Calculate cumulative cost for the specified number of augmentations
                for (int i = 0; i < augCount; i++) {
                    totalCost += baseCost + ((Current + i) * (baseCost * (1 + PercentIncrease)));
                }

                // Apply cost multipliers based on the current augmentation level
                double additionalMultiplier = 1.0;
                if (Current >= 4000) {
                    additionalMultiplier = 8;
                }
                else if (Current >= 2750) {
                    additionalMultiplier = 4;
                }

                totalCost *= additionalMultiplier;
                return (long)totalCost;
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

                UIAugListRefresh = (HudButton)leaftideView["AugListRefresh"];
                UIAugListRefreshLoading = (HudStaticText)leaftideView["AugListRefreshLoading"];
                UIAugResetButton = (HudButton)leaftideView["AugResetButton"];

                if (UIAugListRefresh == null) {
                    Logger.Debug("ERROR: AugListRefresh button not found!");
                    return;
                }

                // Initialize individual controls for each aug type
                string[] augTypes = { "Creature", "Item", "Life", "War", "Void", "Duration", "Specialization", "Summon", "Melee", "Missile" };

                foreach (string augType in augTypes) {
                    try {
                        UIAugCurrentControls[augType] = (HudStaticText)leaftideView[$"Aug{augType}Current"];
                        UIAugTargetControls[augType] = (HudTextBox)leaftideView[$"Aug{augType}Target"];
                        UIAugIncreaseControls[augType] = (HudStaticText)leaftideView[$"Aug{augType}Increase"];
                        UIAugLumCostControls[augType] = (HudStaticText)leaftideView[$"Aug{augType}LumCost"];
                        UIAugCoinCostControls[augType] = (HudStaticText)leaftideView[$"Aug{augType}CoinCost"];

                        if (UIAugTargetControls[augType] == null) {
                            Logger.Debug($"ERROR: Aug{augType}Target control not found!");
                        }

                        // Set up change handlers for target textboxes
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

                UIAugListRefresh.Hit += (s, e) => {
                    Logger.Debug("Refresh button clicked!");
                    GetAugmentationList();
                };

                if (UIAugResetButton != null) {
                    UIAugResetButton.Hit += (s, e) => {
                        Logger.Debug("Reset button clicked!");
                        ResetTargetsToCurrentValues();
                    };
                }
                else {
                    Logger.Debug("ERROR: AugResetButton not found!");
                }

                // Set up copy button event handlers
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

                augRedrawTimer.Tick += AugRedrawTimer_Tick;
                augRedrawTimer.Interval = 1000;

                //UB.Core.CommandLineText += Core_CommandLineText;
                //UB.Core.ChatBoxMessage += Current_ChatBoxMessage;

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
                Logger.Debug("Resetting all targets to current values...");

                string[] augTypes = { "Creature", "Item", "Life", "War", "Void", "Duration", "Specialization", "Summon", "Melee", "Missile" };

                foreach (string augType in augTypes) {
                    var key = augType.ToLower();
                    if (augmentations.ContainsKey(key)) {
                        var aug = augmentations[key];
                        aug.Target = aug.Current;

                        // Update the UI target textbox
                        if (UIAugTargetControls.ContainsKey(augType) && UIAugTargetControls[augType] != null) {
                            UIAugTargetControls[augType].Text = aug.Current.ToString();
                        }

                        // Update the display for this aug type
                        UpdateAugDisplay(augType);
                    }
                }

                // Update totals
                UpdateTotals();

                WriteToChat("All targets reset to current values.");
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
                var key = augType.ToLower();
                if (!augmentations.ContainsKey(key) || !UIAugCurrentControls.ContainsKey(augType)) {
                    Logger.Debug($"Cannot update display for {augType} - missing data or controls");
                    return;
                }

                var aug = augmentations[key];

                // Check if controls exist before updating
                if (UIAugCurrentControls[augType] != null) {
                    UIAugCurrentControls[augType].Text = aug.Current.ToString();
                }
                if (UIAugTargetControls[augType] != null) {
                    UIAugTargetControls[augType].Text = aug.Target.ToString();
                }
                if (UIAugIncreaseControls[augType] != null) {
                    UIAugIncreaseControls[augType].Text = aug.Increase.ToString();
                }
                if (UIAugLumCostControls[augType] != null) {
                    UIAugLumCostControls[augType].Text = FormatNumber(aug.CalculateLuminanceCost());
                }
                if (UIAugCoinCostControls[augType] != null) {
                    UIAugCoinCostControls[augType].Text = aug.CalculateCoinCost().ToString("N0");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"ERROR updating {augType}: {ex.Message}");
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

        // In CharacterFilter_LoginComplete or early init methods
        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            try {
                UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;

                // Add a small delay to ensure UBLoader is ready
                System.Threading.Timer delayTimer = null;
                delayTimer = new System.Threading.Timer(_ => {
                    try {
                        GetAugmentationList();
                        delayTimer?.Dispose();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                }, null, 2000, System.Threading.Timeout.Infinite); // 2 second delay
            }
            catch (Exception ex) {
                // Don't log here - might cause the same issue
            }
        }


        private bool GettingAugmentations = false;
        private bool GotFirstAugmentation = false;

        public void GetAugmentationList() {
            Logger.Debug("GetAugmentationList called");

            if (GettingAugmentations) {
                LogError("GetAugmentationList called while it was already running");
                return;
            }

            GettingAugmentations = true;
            GotFirstAugmentation = false;
            UB.Core.RenderFrame += Core_RenderFrame;
            lastHeartbeat = DateTime.UtcNow;

            if (UIAugListRefresh != null && UIAugListRefreshLoading != null) {
                UIAugListRefresh.Visible = false;
                UIAugListRefreshLoading.Visible = true;
            }

            try {
                Logger.Debug("Calling /aug command");
                UB.Core.Actions.InvokeChatParser("/aug");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Error($"ERROR calling /aug: {ex.Message}");
            }
        }

        public void Current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                // Eat the dashes line that appears before augmentation output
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

                // Parse augmentation level lines - only eat if we're actively getting augmentations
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

            // Match pattern: "AugType: Level" with possible spaces
            return Regex.IsMatch(trimmed, @"^(\w+):\s*([\d,]+)$");
        }

        private void UpdateAugmentationLevel(string augType, int level) {
            try {
                string key = augType.ToLower();

                if (augmentations.ContainsKey(key)) {
                    var aug = augmentations[key];
                    aug.Current = level;
                    aug.LastUpdated = DateTime.Now;

                    // If target is less than current, update target to current
                    if (aug.Target < aug.Current) {
                        aug.Target = aug.Current;
                    }

                    Logger.Debug($"Updated {augType}: Current={level}, Target={aug.Target}");
                }
                else {
                    augmentations[key] = new AugmentationData(augType, level, level);
                    Logger.Debug($"Created new aug {augType}: Current={level}, Target={level}");
                }

                // Update UI immediately if window is visible
                if (UB.LeaftideView?.view?.Visible == true) {
                    string displayName = char.ToUpper(augType[0]) + augType.Substring(1).ToLower();
                    UpdateAugDisplay(displayName);
                    UpdateTotals();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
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

                    if (UIAugListRefresh != null && UIAugListRefreshLoading != null) {
                        UIAugListRefresh.Visible = true;
                        UIAugListRefreshLoading.Visible = false;
                    }

                    Logger.Debug($"Augmentation data updated.");
                    DrawAugmentationList();
                }
            }
            else {
                if (DateTime.UtcNow - lastHeartbeat > TimeSpan.FromSeconds(15)) {
                    LogError("Timeout (15s) getting augmentation levels");
                    GettingAugmentations = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;

                    if (UIAugListRefresh != null && UIAugListRefreshLoading != null) {
                        UIAugListRefresh.Visible = true;
                        UIAugListRefreshLoading.Visible = false;
                    }
                }
            }
        }

        private void AugRedrawTimer_Tick(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView?.view?.Visible == true) {
                    DrawAugmentationList();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private bool isSubscribedToEvents = false;

        private void LeaftideView_VisibleChanged(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView.view.Visible) {
                    Logger.Debug("Augs UI opened - refreshing data");

                    // Subscribe to events temporarily to get fresh data
                    if (!isSubscribedToEvents) {
                        UB.Core.ChatBoxMessage += Current_ChatBoxMessage;
                        UB.Core.CommandLineText += Core_CommandLineText;
                        isSubscribedToEvents = true;
                        Logger.Debug("Subscribed to chat events");
                    }

                    // Check if we need to refresh augmentation data
                    // Always refresh when view opens to get current data
                    GetAugmentationList();

                    // Start timer for periodic updates
                    augRedrawTimer.Start();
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

                    augRedrawTimer.Stop();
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

                    if (augRedrawTimer != null) {
                        augRedrawTimer.Stop();
                        augRedrawTimer.Dispose();
                    }

                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}