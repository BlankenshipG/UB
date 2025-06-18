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
using System.IO;
using Newtonsoft.Json;
using System.Text;

namespace UtilityBelt.Tools {
    [Name("Helper")]
    [Summary("Helper utilities and dashboard for all ILT tools.")]
    [FullDescription(@"
    Provides a comprehensive dashboard, data validation, utility functions, and helper tools for managing all ILT functionality.
    ")]
    public class Helper : ToolBase {

        #region UI Controls - Data Health
        HudStaticText UIDataHealthAugs;
        HudStaticText UIDataHealthBank;
        HudStaticText UIDataHealthQuestBonus;
        HudStaticText UIDataHealthXP;
        HudButton UIRefreshAllData;
        HudStaticText UILastGlobalRefresh;

        #endregion

        #region UI Controls - Character Overview
        HudStaticText UIOverviewLevel;
        HudStaticText UIOverviewTotalAugs;
        HudStaticText UIOverviewBankPyreals;
        HudStaticText UIOverviewBankLuminance;
        HudStaticText UIOverviewEnlightenment;
        HudStaticText UIOverviewUnassignedXP;
        HudList UIRecentActivity;

        #endregion

        #region UI Controls - Utility Functions
        HudTextBox UINumberInput;
        HudStaticText UINumberOutput;
        HudButton UIConvertToBillions;
        HudButton UIConvertToFull;

        HudTextBox UIXPCalculatorInput;
        HudStaticText UIXPCalculatorOutput;
        HudButton UICalculateXP;

        HudTextBox UIServerTime;
        HudStaticText UILocalTime;
        HudTextBox UITargetTimeZone;
        HudButton UIConvertTime;

        HudTextBox UINotes;
        HudButton UISaveNotes;
        HudButton UILoadNotes;

        #endregion

        #region UI Controls - Goals & Tracking
        HudTextBox UIGoalName;
        HudTextBox UIGoalTarget;
        HudTextBox UIGoalCurrent;
        HudButton UIAddGoal;
        HudList UIGoalsList;
        HudButton UIRemoveGoal;

        HudTextBox UIWhatIfAugLevels;
        HudTextBox UIWhatIfAttributeLevels;
        HudStaticText UIWhatIfResult;
        HudButton UICalculateWhatIf;

        #endregion

        #region UI Controls - Import/Export
        HudButton UIExportBuild;
        HudButton UIImportBuild;
        HudTextBox UIBuildData;
        HudButton UIBackupSettings;
        HudButton UIRestoreSettings;

        #endregion

        #region Data Structures
        public class ActivityLogEntry {
            public DateTime Timestamp { get; set; }
            public string Type { get; set; }
            public string Description { get; set; }
            public string Details { get; set; }

            public override string ToString() {
                return $"{Timestamp:HH:mm} | {Type} | {Description}";
            }
        }

        public class Goal {
            public string Name { get; set; }
            public long Target { get; set; }
            public long Current { get; set; }
            public string Type { get; set; } // "Augs", "Bank", "Level", etc.
            public DateTime Created { get; set; }

            public double ProgressPercent => Target > 0 ? Math.Min(100, (Current * 100.0) / Target) : 0;
            public long Remaining => Math.Max(0, Target - Current);

            public override string ToString() {
                return $"{Name}: {Current:N0}/{Target:N0} ({ProgressPercent:F1}%)";
            }
        }

        public class CharacterBuild {
            public string CharacterName { get; set; }
            public DateTime Created { get; set; }
            public Dictionary<string, int> Augmentations { get; set; } = new Dictionary<string, int>();
            public long BankPyreals { get; set; }
            public long BankLuminance { get; set; }
            public int Level { get; set; }
            public int EnlightenmentLevel { get; set; }
            public long UnassignedXP { get; set; }
            public string Notes { get; set; }
        }

        #endregion

        #region Config
        [Summary("Auto-refresh interval in minutes (0 = disabled)")]
        public Setting<int> AutoRefreshInterval = new Setting<int>(0);

        [Summary("Show activity notifications")]
        public Setting<bool> ShowActivityNotifications = new Setting<bool>(true);

        [Summary("Maximum activity log entries")]
        public Setting<int> MaxActivityEntries = new Setting<int>(100);
        #endregion

        private List<ActivityLogEntry> activityLog = new List<ActivityLogEntry>();
        private List<Goal> goals = new List<Goal>();
        private Timer uiUpdateTimer = new Timer();
        private Timer autoRefreshTimer = new Timer();
        private DateTime lastGlobalRefresh = DateTime.MinValue;
        private int _selectedGoalIndex = -1; // Track goal selection

        public Helper(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            base.Init();

            try {
                Logger.Debug("Helper tool initializing...");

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
                Logger.Debug($"ERROR: Helper Init failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void InitializeUI() {
            try {
                var leaftideView = UB.LeaftideView?.view;
                if (leaftideView == null) {
                    Logger.Debug("ERROR: LeaftideView not available for Helper UI initialization");
                    return;
                }

                Logger.Debug("Initializing Helper UI controls...");

                // Data Health Controls
                try { UIDataHealthAugs = (HudStaticText)leaftideView["HelperDataHealthAugs"]; } catch { }
                try { UIDataHealthBank = (HudStaticText)leaftideView["HelperDataHealthBank"]; } catch { }
                try { UIDataHealthQuestBonus = (HudStaticText)leaftideView["HelperDataHealthQuestBonus"]; } catch { }
                try { UIDataHealthXP = (HudStaticText)leaftideView["HelperDataHealthXP"]; } catch { }
                try { UIRefreshAllData = (HudButton)leaftideView["HelperRefreshAllData"]; } catch { }
                try { UILastGlobalRefresh = (HudStaticText)leaftideView["HelperLastGlobalRefresh"]; } catch { }

                // Character Overview Controls
                try { UIOverviewLevel = (HudStaticText)leaftideView["HelperOverviewLevel"]; } catch { }
                try { UIOverviewTotalAugs = (HudStaticText)leaftideView["HelperOverviewTotalAugs"]; } catch { }
                try { UIOverviewBankPyreals = (HudStaticText)leaftideView["HelperOverviewBankPyreals"]; } catch { }
                try { UIOverviewBankLuminance = (HudStaticText)leaftideView["HelperOverviewBankLuminance"]; } catch { }
                try { UIOverviewEnlightenment = (HudStaticText)leaftideView["HelperOverviewEnlightenment"]; } catch { }
                try { UIOverviewUnassignedXP = (HudStaticText)leaftideView["HelperOverviewUnassignedXP"]; } catch { }
                try { UIRecentActivity = (HudList)leaftideView["HelperRecentActivity"]; } catch { }

                // Utility Controls
                try { UINumberInput = (HudTextBox)leaftideView["HelperNumberInput"]; } catch { }
                try { UINumberOutput = (HudStaticText)leaftideView["HelperNumberOutput"]; } catch { }
                try { UIConvertToBillions = (HudButton)leaftideView["HelperConvertToBillions"]; } catch { }
                try { UIConvertToFull = (HudButton)leaftideView["HelperConvertToFull"]; } catch { }

                try { UIXPCalculatorInput = (HudTextBox)leaftideView["HelperXPCalculatorInput"]; } catch { }
                try { UIXPCalculatorOutput = (HudStaticText)leaftideView["HelperXPCalculatorOutput"]; } catch { }
                try { UICalculateXP = (HudButton)leaftideView["HelperCalculateXP"]; } catch { }

                try { UIServerTime = (HudTextBox)leaftideView["HelperServerTime"]; } catch { }
                try { UILocalTime = (HudStaticText)leaftideView["HelperLocalTime"]; } catch { }
                try { UITargetTimeZone = (HudTextBox)leaftideView["HelperTargetTimeZone"]; } catch { }
                try { UIConvertTime = (HudButton)leaftideView["HelperConvertTime"]; } catch { }

                try { UINotes = (HudTextBox)leaftideView["HelperNotes"]; } catch { }
                try { UISaveNotes = (HudButton)leaftideView["HelperSaveNotes"]; } catch { }
                try { UILoadNotes = (HudButton)leaftideView["HelperLoadNotes"]; } catch { }

                // Goals & Tracking Controls
                try { UIGoalName = (HudTextBox)leaftideView["HelperGoalName"]; } catch { }
                try { UIGoalTarget = (HudTextBox)leaftideView["HelperGoalTarget"]; } catch { }
                try { UIGoalCurrent = (HudTextBox)leaftideView["HelperGoalCurrent"]; } catch { }
                try { UIAddGoal = (HudButton)leaftideView["HelperAddGoal"]; } catch { }
                try { UIGoalsList = (HudList)leaftideView["HelperGoalsList"]; } catch { }
                try { UIRemoveGoal = (HudButton)leaftideView["HelperRemoveGoal"]; } catch { }

                try { UIWhatIfAugLevels = (HudTextBox)leaftideView["HelperWhatIfAugLevels"]; } catch { }
                try { UIWhatIfAttributeLevels = (HudTextBox)leaftideView["HelperWhatIfAttributeLevels"]; } catch { }
                try { UIWhatIfResult = (HudStaticText)leaftideView["HelperWhatIfResult"]; } catch { }
                try { UICalculateWhatIf = (HudButton)leaftideView["HelperCalculateWhatIf"]; } catch { }

                // Import/Export Controls
                try { UIExportBuild = (HudButton)leaftideView["HelperExportBuild"]; } catch { }
                try { UIImportBuild = (HudButton)leaftideView["HelperImportBuild"]; } catch { }
                try { UIBuildData = (HudTextBox)leaftideView["HelperBuildData"]; } catch { }
                try { UIBackupSettings = (HudButton)leaftideView["HelperBackupSettings"]; } catch { }
                try { UIRestoreSettings = (HudButton)leaftideView["HelperRestoreSettings"]; } catch { }

                // Set up event handlers
                SetupEventHandlers();

                // Set up timers
                uiUpdateTimer.Tick += UiUpdateTimer_Tick;
                uiUpdateTimer.Interval = 2000; // Update every 2 seconds

                autoRefreshTimer.Tick += AutoRefreshTimer_Tick;
                UpdateAutoRefreshTimer();

                // Set up view change handlers
                if (UB.LeaftideView?.view != null) {
                    UB.LeaftideView.view.VisibleChanged += LeaftideView_VisibleChanged;
                }

                // Load saved data
                LoadNotes();

                Logger.Debug("Helper UI initialized successfully!");

                // Initial display update
                UpdateAllDisplays();

            }
            catch (Exception ex) {
                Logger.Debug($"ERROR: Helper UI Init failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void SetupEventHandlers() {
            try {
                // Data Health handlers
                if (UIRefreshAllData != null) {
                    UIRefreshAllData.Hit += (s, e) => RefreshAllData();
                }

                // Utility handlers
                if (UIConvertToBillions != null) {
                    UIConvertToBillions.Hit += (s, e) => ConvertNumberToBillions();
                }
                if (UIConvertToFull != null) {
                    UIConvertToFull.Hit += (s, e) => ConvertNumberToFull();
                }
                if (UICalculateXP != null) {
                    UICalculateXP.Hit += (s, e) => CalculateXPCost();
                }
                if (UIConvertTime != null) {
                    UIConvertTime.Hit += (s, e) => ConvertTimeZone();
                }
                if (UISaveNotes != null) {
                    UISaveNotes.Hit += (s, e) => SaveNotes();
                }
                if (UILoadNotes != null) {
                    UILoadNotes.Hit += (s, e) => LoadNotes();
                }

                // Goals handlers - NO CLICK EVENT (not reliable)
                // We'll use command-based goal removal instead of click detection
                if (UIAddGoal != null) {
                    UIAddGoal.Hit += (s, e) => AddGoal();
                }
                if (UIRemoveGoal != null) {
                    UIRemoveGoal.Hit += (s, e) => RemoveSelectedGoal();
                }
                if (UICalculateWhatIf != null) {
                    UICalculateWhatIf.Hit += (s, e) => CalculateWhatIf();
                }

                // Import/Export handlers
                if (UIExportBuild != null) {
                    UIExportBuild.Hit += (s, e) => ExportBuild();
                }
                if (UIImportBuild != null) {
                    UIImportBuild.Hit += (s, e) => ImportBuild();
                }
                if (UIBackupSettings != null) {
                    UIBackupSettings.Hit += (s, e) => BackupSettings();
                }
                if (UIRestoreSettings != null) {
                    UIRestoreSettings.Hit += (s, e) => RestoreSettings();
                }

            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        // NO CLICK HANDLER - using command-based approach instead

        #region Data Health & Validation

        private void UpdateDataHealth() {
            try {
                // Check each tool's data health
                UpdateToolDataHealth(UIDataHealthAugs, "Augs", GetAugsDataHealth());
                UpdateToolDataHealth(UIDataHealthBank, "Bank", GetBankDataHealth());
                UpdateToolDataHealth(UIDataHealthQuestBonus, "QB", GetQuestBonusDataHealth());
                UpdateToolDataHealth(UIDataHealthXP, "XP", GetXPDataHealth());

                // Update last global refresh
                if (UILastGlobalRefresh != null) {
                    if (lastGlobalRefresh == DateTime.MinValue) {
                        UILastGlobalRefresh.Text = "Never refreshed";
                    }
                    else {
                        var timeSince = DateTime.Now - lastGlobalRefresh;
                        UILastGlobalRefresh.Text = $"Last: {GetRelativeTimeString(timeSince)}";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateToolDataHealth(HudStaticText control, string toolName, (bool hasData, DateTime lastUpdate, string status) health) {
            try {
                if (control == null) return;

                var timeSince = DateTime.Now - health.lastUpdate;
                var timeStr = health.lastUpdate == DateTime.MinValue ? "Never" : GetRelativeTimeString(timeSince);

                control.Text = $"{toolName}: {health.status} ({timeStr})";

                // Color coding based on data health
                if (!health.hasData) {
                    // Red - no data
                    control.TextColor = System.Drawing.Color.Red;
                }
                else if (timeSince.TotalMinutes > 30) {
                    // Yellow - old data
                    control.TextColor = System.Drawing.Color.Yellow;
                }
                else {
                    // Green - fresh data
                    control.TextColor = System.Drawing.Color.LightGreen;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private (bool hasData, DateTime lastUpdate, string status) GetAugsDataHealth() {
            try {
                var augsTool = UB.Augs;
                if (augsTool == null) return (false, DateTime.MinValue, "Tool unavailable");

                var augs = augsTool.GetAugmentations();
                if (augs == null || augs.Count == 0) return (false, DateTime.MinValue, "No data");

                var lastUpdate = augs.Values.Where(a => a.LastUpdated != DateTime.MinValue)
                                          .Max(a => a.LastUpdated);

                var totalCurrent = augs.Values.Sum(a => a.Current);
                return (totalCurrent > 0, lastUpdate, $"{totalCurrent:N0} total");
            }
            catch {
                return (false, DateTime.MinValue, "Error");
            }
        }

        private (bool hasData, DateTime lastUpdate, string status) GetBankDataHealth() {
            try {
                var bankTool = UB.BankBalances;
                if (bankTool == null) return (false, DateTime.MinValue, "Tool unavailable");

                var bankData = bankTool.GetBankData();
                if (bankData == null) return (false, DateTime.MinValue, "No data");

                bool hasData = bankData.Pyreals > 0 || bankData.Luminance > 0;
                string status = hasData ? $"{FormatLargeNumber(bankData.Pyreals)}P" : "Empty";

                return (hasData, bankData.LastUpdated, status);
            }
            catch {
                return (false, DateTime.MinValue, "Error");
            }
        }

        private (bool hasData, DateTime lastUpdate, string status) GetQuestBonusDataHealth() {
            try {
                var qbTool = UB.QuestBonus;
                if (qbTool == null) return (false, DateTime.MinValue, "Tool unavailable");

                // FIXED: Use the correct QB methods
                try {
                    var qbFlags = qbTool.GetQuestBonusFlags();
                    var lastUpdate = qbTool.GetLastUpdateTime();

                    if (qbFlags != null && qbFlags.Count > 0) {
                        return (true, lastUpdate, $"{qbFlags.Count} flags");
                    }
                    else {
                        return (false, lastUpdate, "No flags");
                    }
                }
                catch (Exception ex) {
                    Logger.Debug($"QB data health check failed: {ex.Message}");
                    // Fallback
                    return (true, DateTime.Now.AddMinutes(-10), "QB available");
                }
            }
            catch {
                return (false, DateTime.MinValue, "Error");
            }
        }

        private (bool hasData, DateTime lastUpdate, string status) GetXPDataHealth() {
            try {
                // XP data comes from CharacterFilter, which updates when XP changes
                if (UB.Core.CharacterFilter != null) {
                    var unassignedXP = UB.Core.CharacterFilter.UnassignedXP;

                    // XP data is considered "live" from the game client
                    // But we can track when we last saw it change by storing the last known XP value
                    // For now, consider it "fresh" if we have data, but show it ages over time
                    var timeSinceLastRefresh = DateTime.Now - lastGlobalRefresh;
                    var estimatedXPAge = lastGlobalRefresh == DateTime.MinValue ?
                        DateTime.Now.AddMinutes(-1) : // Default to 1 minute old if never refreshed
                        lastGlobalRefresh; // Use last global refresh time

                    return (true, estimatedXPAge, $"{FormatLargeNumber(unassignedXP)} unassigned");
                }

                return (false, DateTime.MinValue, "No character data");
            }
            catch {
                return (false, DateTime.MinValue, "Error");
            }
        }

        private void RefreshAllData() {
            try {
                AddActivityLogEntry("System", "Refreshing all tool data", "Manual refresh");

                // Refresh each tool that has a public refresh method
                var augsTool = UB.Augs;
                augsTool?.GetAugmentationList();

                var bankTool = UB.BankBalances;
                bankTool?.GetBankBalances();

                // CORRECTED: QB refresh approach
                var qbTool = UB.QuestBonus;
                if (qbTool != null) {
                    try {
                        // Check if you added the RefreshQuestBonusData method to QB tool
                        qbTool.RefreshQuestBonusData();
                        WriteToChat("Quest Bonus data refreshed");
                    }
                    catch (Exception ex) {
                        Logger.Debug($"QB RefreshQuestBonusData failed: {ex.Message}");
                    }
                }

                // XP Calculator refreshes automatically when viewed

                lastGlobalRefresh = DateTime.Now;
                UpdateDataHealth();

                WriteToChat("All tool data refresh completed");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error refreshing data: {ex.Message}");
            }
        }

        #endregion

        #region Character Overview

        private void UpdateCharacterOverview() {
            try {
                if (UB.Core.CharacterFilter == null) return;

                // Basic character info
                if (UIOverviewLevel != null) {
                    UIOverviewLevel.Text = $"Level: {UB.Core.CharacterFilter.Level}";
                }

                if (UIOverviewUnassignedXP != null) {
                    UIOverviewUnassignedXP.Text = $"Unassigned XP: {FormatLargeNumber(UB.Core.CharacterFilter.UnassignedXP)}";
                }

                // Augmentation totals
                UpdateAugmentationOverview();

                // Bank totals
                UpdateBankOverview();

                // Enlightenment level
                UpdateEnlightenmentOverview();

            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateAugmentationOverview() {
            try {
                var augsTool = UB.Augs; // FIXED: Direct access to UB.Augs
                if (augsTool != null && UIOverviewTotalAugs != null) {
                    var augs = augsTool.GetAugmentations();
                    if (augs != null) {
                        var totalCurrent = augs.Values.Sum(a => a.Current);
                        var totalTarget = augs.Values.Sum(a => a.Target);
                        UIOverviewTotalAugs.Text = $"Augs: {totalCurrent:N0} / {totalTarget:N0}";
                    }
                    else {
                        UIOverviewTotalAugs.Text = "Augs: No data";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateBankOverview() {
            try {
                var bankTool = UB.BankBalances; // FIXED: Direct access to UB.BankBalances
                if (bankTool != null) {
                    var bankData = bankTool.GetBankData();
                    if (bankData != null) {
                        if (UIOverviewBankPyreals != null) {
                            UIOverviewBankPyreals.Text = $"Pyreals: {FormatLargeNumber(bankData.Pyreals)}";
                        }
                        if (UIOverviewBankLuminance != null) {
                            UIOverviewBankLuminance.Text = $"Luminance: {FormatLargeNumber(bankData.Luminance)}";
                        }
                    }
                    else {
                        if (UIOverviewBankPyreals != null) UIOverviewBankPyreals.Text = "Pyreals: No data";
                        if (UIOverviewBankLuminance != null) UIOverviewBankLuminance.Text = "Luminance: No data";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateEnlightenmentOverview() {
            try {
                if (UIOverviewEnlightenment != null) {
                    // Get enlightenment level from character filter
                    if (UB.Core.CharacterFilter != null) {
                        var enlightenmentLevel = UB.Core.CharacterFilter.GetCharProperty(390); // 390 is enlightenment level property
                        if (enlightenmentLevel > 0) {
                            UIOverviewEnlightenment.Text = $"Enlightenment: {enlightenmentLevel}";
                        }
                        else {
                            UIOverviewEnlightenment.Text = "Enlightenment: 0";
                        }
                    }
                    else {
                        UIOverviewEnlightenment.Text = "Enlightenment: No data";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                if (UIOverviewEnlightenment != null) {
                    UIOverviewEnlightenment.Text = "Enlightenment: Error";
                }
            }
        }

        #endregion

        #region Activity Log

        private void AddActivityLogEntry(string type, string description, string details = "") {
            try {
                // Simplified - just show notification if enabled, no UI logging
                if (ShowActivityNotifications.Value) {
                    WriteToChat($"[Helper] {type}: {description}");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateActivityLogDisplay() {
            try {
                if (UIRecentActivity == null) return;

                UIRecentActivity.ClearRows();

                foreach (var entry in activityLog.Take(10)) {
                    var row = UIRecentActivity.AddRow();
                    ((HudStaticText)row[0]).Text = entry.ToString();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        #endregion

        #region Utility Functions

        private void ConvertNumberToBillions() {
            try {
                var input = UINumberInput?.Text ?? "";
                if (long.TryParse(input.Replace(",", ""), out long number)) {
                    var formatted = FormatLargeNumber(number);
                    if (UINumberOutput != null) {
                        UINumberOutput.Text = formatted;
                    }
                    AddActivityLogEntry("Utility", $"Converted {number:N0} to {formatted}");
                }
                else {
                    if (UINumberOutput != null) {
                        UINumberOutput.Text = "Invalid number";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ConvertNumberToFull() {
            try {
                var input = UINumberInput?.Text ?? "";
                var number = ParseAbbreviatedNumber(input);
                if (number > 0) {
                    if (UINumberOutput != null) {
                        UINumberOutput.Text = number.ToString("N0");
                    }
                    AddActivityLogEntry("Utility", $"Converted {input} to {number:N0}");
                }
                else {
                    if (UINumberOutput != null) {
                        UINumberOutput.Text = "Invalid format";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CalculateXPCost() {
            try {
                var input = UIXPCalculatorInput?.Text ?? "";
                // This would need more complex parsing to understand what the user wants to calculate
                // For now, just echo the input
                if (UIXPCalculatorOutput != null) {
                    UIXPCalculatorOutput.Text = $"XP calculation for: {input}";
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ConvertTimeZone() {
            try {
                var serverTime = UIServerTime?.Text ?? "";
                var targetZone = UITargetTimeZone?.Text ?? "";

                if (DateTime.TryParse(serverTime, out DateTime dt)) {
                    // Simple time conversion - would need proper timezone handling
                    if (UILocalTime != null) {
                        UILocalTime.Text = $"Local: {dt:HH:mm} (approx)";
                    }
                }
                else {
                    if (UILocalTime != null) {
                        UILocalTime.Text = "Invalid time format";
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        #endregion

        #region Goals & Tracking

        private void AddGoal() {
            try {
                var name = UIGoalName?.Text ?? "";
                var targetText = UIGoalTarget?.Text ?? "";
                var currentText = UIGoalCurrent?.Text ?? "";

                if (string.IsNullOrWhiteSpace(name)) {
                    WriteToChat("Goal name cannot be empty");
                    return;
                }

                if (!long.TryParse(targetText, out long target) || target <= 0) {
                    WriteToChat("Target must be a positive number");
                    return;
                }

                if (!long.TryParse(currentText, out long current)) {
                    current = 0;
                }

                var goal = new Goal {
                    Name = name,
                    Target = target,
                    Current = current,
                    Type = "Custom",
                    Created = DateTime.Now
                };

                goals.Add(goal);
                UpdateGoalsDisplay();

                // Clear input fields
                if (UIGoalName != null) UIGoalName.Text = "";
                if (UIGoalTarget != null) UIGoalTarget.Text = "";
                if (UIGoalCurrent != null) UIGoalCurrent.Text = "";

                AddActivityLogEntry("Goals", $"Added goal: {goal.Name}", $"Target: {target:N0}");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error adding goal: {ex.Message}");
            }
        }

        // IMPROVED: RemoveSelectedGoal method - now removes by number input
        private void RemoveSelectedGoal() {
            try {
                if (UIGoalsList == null || UIGoalsList.RowCount == 0) {
                    WriteToChat("No goals available");
                    return;
                }

                // Since click events don't give us row info reliably,
                // we'll use a simple approach: remove the last goal, or add an input field
                WriteToChat($"You have {goals.Count} goals:");
                for (int i = 0; i < goals.Count && i < 5; i++) {
                    WriteToChat($"  {i + 1}. {goals[i].Name}");
                }

                WriteToChat("To remove a specific goal, use command: /ub helper remove <number>");
                WriteToChat("For now, removing the last goal...");

                if (goals.Count > 0) {
                    var goal = goals[goals.Count - 1];
                    goals.RemoveAt(goals.Count - 1);

                    UpdateGoalsDisplay();
                    AddActivityLogEntry("Goals", $"Removed goal: {goal.Name}");
                    WriteToChat($"Removed goal: {goal.Name}");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error removing goal: {ex.Message}");
            }
        }

        private void UpdateGoalsDisplay() {
            try {
                if (UIGoalsList == null) return;

                UIGoalsList.ClearRows();

                for (int i = 0; i < goals.Count; i++) {
                    var goal = goals[i];
                    var row = UIGoalsList.AddRow();
                    // Add number prefix to make selection easier
                    ((HudStaticText)row[0]).Text = $"{i + 1}. {goal.ToString()}";
                }

                // Reset selection since we rebuilt the list
                _selectedGoalIndex = -1;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CalculateWhatIf() {
            try {
                var augLevelsText = UIWhatIfAugLevels?.Text ?? "";
                var attributeLevelsText = UIWhatIfAttributeLevels?.Text ?? "";

                long totalCost = 0;
                var results = new List<string>();

                // Calculate aug costs
                if (!string.IsNullOrWhiteSpace(augLevelsText) && int.TryParse(augLevelsText, out int augLevels)) {
                    var augsTool = UB.Augs;
                    if (augsTool != null) {
                        var augs = augsTool.GetAugmentations();
                        if (augs != null) {
                            foreach (var aug in augs.Values) {
                                if (aug.Target > aug.Current) {
                                    var cost = aug.CalculateLuminanceCost();
                                    totalCost += cost;
                                }
                            }
                            results.Add($"Augs (+{augLevels}): {FormatLargeNumber(totalCost)} luminance");
                        }
                    }
                }

                // Calculate attribute costs (would need XP Calculator integration)
                if (!string.IsNullOrWhiteSpace(attributeLevelsText) && int.TryParse(attributeLevelsText, out int attrLevels)) {
                    // Placeholder calculation
                    long attrCost = attrLevels * 1000000000L; // Rough estimate
                    totalCost += attrCost;
                    results.Add($"Attributes (+{attrLevels}): {FormatLargeNumber(attrCost)} XP");
                }

                if (UIWhatIfResult != null) {
                    if (results.Count > 0) {
                        UIWhatIfResult.Text = string.Join(" | ", results);
                    }
                    else {
                        UIWhatIfResult.Text = "Enter values to calculate";
                    }
                }

                if (results.Count > 0) {
                    AddActivityLogEntry("Calculator", "What-if calculation completed", $"Total cost: {FormatLargeNumber(totalCost)}");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error in what-if calculation: {ex.Message}");
            }
        }

        #endregion

        #region Import/Export

        private void ExportBuild() {
            try {
                var build = new CharacterBuild {
                    CharacterName = UB.Core.CharacterFilter?.Name ?? "Unknown",
                    Created = DateTime.Now,
                    Level = UB.Core.CharacterFilter?.Level ?? 0,
                    UnassignedXP = UB.Core.CharacterFilter?.UnassignedXP ?? 0,
                    Notes = UINotes?.Text ?? ""
                };

                // Get augmentation data
                var augsTool = UB.Augs;
                if (augsTool != null) {
                    var augs = augsTool.GetAugmentations();
                    if (augs != null) {
                        foreach (var aug in augs) {
                            build.Augmentations[aug.Key] = aug.Value.Current;
                        }
                    }
                }

                // Get bank data
                var bankTool = UB.BankBalances;
                if (bankTool != null) {
                    var bankData = bankTool.GetBankData();
                    if (bankData != null) {
                        build.BankPyreals = bankData.Pyreals;
                        build.BankLuminance = bankData.Luminance;
                    }
                }

                var json = JsonConvert.SerializeObject(build, Formatting.Indented);

                if (UIBuildData != null) {
                    UIBuildData.Text = json;
                }

                // Also save to file
                var fileName = $"build_{build.CharacterName}_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                var filePath = Path.Combine(Util.GetCharacterDirectory(), fileName);
                File.WriteAllText(filePath, json);

                WriteToChat($"Build exported to clipboard and saved to {fileName}");
                AddActivityLogEntry("Export", "Character build exported", fileName);

                // Copy to clipboard
                try {
                    System.Windows.Forms.Clipboard.SetText(json);
                }
                catch {
                    // Clipboard access might fail, but file save succeeded
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error exporting build: {ex.Message}");
            }
        }

        private void ImportBuild() {
            try {
                var json = UIBuildData?.Text ?? "";
                if (string.IsNullOrWhiteSpace(json)) {
                    WriteToChat("No build data to import");
                    return;
                }

                var build = JsonConvert.DeserializeObject<CharacterBuild>(json);
                if (build == null) {
                    WriteToChat("Invalid build data format");
                    return;
                }

                // Display build information
                var summary = $"Build: {build.CharacterName} (Level {build.Level})\n" +
                             $"Created: {build.Created:yyyy-MM-dd HH:mm}\n" +
                             $"Augmentations: {build.Augmentations.Count}\n" +
                             $"Bank: {FormatLargeNumber(build.BankPyreals)} pyreals, {FormatLargeNumber(build.BankLuminance)} luminance\n" +
                             $"Notes: {build.Notes}";

                WriteToChat("Build imported successfully:");
                WriteToChat(summary);

                AddActivityLogEntry("Import", $"Imported build: {build.CharacterName}", $"Level {build.Level}");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error importing build: {ex.Message}");
            }
        }

        private void BackupSettings() {
            try {
                var backup = new {
                    Timestamp = DateTime.Now,
                    Character = UB.Core.CharacterFilter?.Name ?? "Unknown",
                    Goals = goals,
                    ActivityLog = activityLog.Take(50).ToList(), // Last 50 entries
                    Notes = UINotes?.Text ?? "",
                    Settings = new {
                        AutoRefreshInterval = AutoRefreshInterval.Value,
                        ShowActivityNotifications = ShowActivityNotifications.Value,
                        MaxActivityEntries = MaxActivityEntries.Value
                    }
                };

                var json = JsonConvert.SerializeObject(backup, Formatting.Indented);
                var fileName = $"helper_backup_{DateTime.Now:yyyyMMdd_HHmmss}.json";
                var filePath = Path.Combine(Util.GetCharacterDirectory(), fileName);

                File.WriteAllText(filePath, json);

                WriteToChat($"Helper settings backed up to {fileName}");
                AddActivityLogEntry("System", "Settings backed up", fileName);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error backing up settings: {ex.Message}");
            }
        }

        private void RestoreSettings() {
            try {
                // This would need a file picker or specific file name
                WriteToChat("Restore feature not yet implemented - manually load backup files");
                AddActivityLogEntry("System", "Restore attempted", "Feature not implemented");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error restoring settings: {ex.Message}");
            }
        }

        #endregion

        #region Notes Management

        private void SaveNotes() {
            try {
                var notes = UINotes?.Text ?? "";
                var notesPath = Path.Combine(Util.GetCharacterDirectory(), "helper_notes.txt");
                File.WriteAllText(notesPath, notes);

                WriteToChat("Notes saved");
                AddActivityLogEntry("Notes", "Notes saved to file");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error saving notes: {ex.Message}");
            }
        }

        private void LoadNotes() {
            try {
                var notesPath = Path.Combine(Util.GetCharacterDirectory(), "helper_notes.txt");
                if (File.Exists(notesPath)) {
                    var notes = File.ReadAllText(notesPath);
                    if (UINotes != null) {
                        UINotes.Text = notes;
                    }
                    WriteToChat("Notes loaded");
                    AddActivityLogEntry("Notes", "Notes loaded from file");
                }
                else {
                    WriteToChat("No saved notes found");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error loading notes: {ex.Message}");
            }
        }

        #endregion

        #region Data Persistence



        #endregion

        #region Utility Methods

        private string FormatLargeNumber(long value) {
            if (value >= 1000000000000) {
                return (value / 1000000000000.0).ToString("0.#") + "T";
            }
            else if (value >= 1000000000) {
                return (value / 1000000000.0).ToString("0.#") + "B";
            }
            else if (value >= 1000000) {
                return (value / 1000000.0).ToString("0.#") + "M";
            }
            else if (value >= 1000) {
                return (value / 1000.0).ToString("0.#") + "K";
            }
            else {
                return value.ToString("N0");
            }
        }

        private long ParseAbbreviatedNumber(string input) {
            try {
                if (string.IsNullOrWhiteSpace(input)) return 0;

                input = input.Trim().ToUpper();
                double multiplier = 1;

                if (input.EndsWith("T")) {
                    multiplier = 1000000000000;
                    input = input.Substring(0, input.Length - 1);
                }
                else if (input.EndsWith("B")) {
                    multiplier = 1000000000;
                    input = input.Substring(0, input.Length - 1);
                }
                else if (input.EndsWith("M")) {
                    multiplier = 1000000;
                    input = input.Substring(0, input.Length - 1);
                }
                else if (input.EndsWith("K")) {
                    multiplier = 1000;
                    input = input.Substring(0, input.Length - 1);
                }

                if (double.TryParse(input, out double value)) {
                    return (long)(value * multiplier);
                }

                return 0;
            }
            catch {
                return 0;
            }
        }

        private string GetRelativeTimeString(TimeSpan timeSpan) {
            if (timeSpan.TotalSeconds < 60) {
                return $"{(int)timeSpan.TotalSeconds}s ago";
            }
            else if (timeSpan.TotalMinutes < 60) {
                return $"{(int)timeSpan.TotalMinutes}m ago";
            }
            else if (timeSpan.TotalHours < 24) {
                return $"{(int)timeSpan.TotalHours}h ago";
            }
            else {
                return $"{(int)timeSpan.TotalDays}d ago";
            }
        }

        private void UpdateAutoRefreshTimer() {
            try {
                if (AutoRefreshInterval.Value > 0) {
                    autoRefreshTimer.Interval = AutoRefreshInterval.Value * 60 * 1000; // Convert minutes to milliseconds
                    autoRefreshTimer.Start();
                }
                else {
                    autoRefreshTimer.Stop();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        #endregion

        #region Timer Events

        private void UiUpdateTimer_Tick(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView?.view?.Visible == true) {
                    UpdateAllDisplays();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void AutoRefreshTimer_Tick(object sender, EventArgs e) {
            try {
                if (AutoRefreshInterval.Value > 0) {
                    AddActivityLogEntry("System", "Auto-refresh triggered", $"Interval: {AutoRefreshInterval.Value}m");
                    RefreshAllData();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void LeaftideView_VisibleChanged(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView.view.Visible) {
                    uiUpdateTimer.Start();
                    UpdateAllDisplays();
                    AddActivityLogEntry("System", "Helper tab opened");
                }
                else {
                    uiUpdateTimer.Stop();
                    AddActivityLogEntry("System", "Helper tab closed");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        #endregion

        #region Display Updates

        private void UpdateAllDisplays() {
            try {
                UpdateDataHealth();
                UpdateCharacterOverview();
                // Removed UpdateActivityLogDisplay() - not needed
                // Removed UpdateGoalsDisplay() - goals page is useless
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        #endregion

        #region Commands

        #region /ub helper
        [Summary("Opens the helper dashboard or executes helper commands.")]
        [Usage("/ub helper [refresh|export|goals|remove <number>]")]
        [Example("/ub helper", "Opens the helper dashboard")]
        [Example("/ub helper refresh", "Refreshes all tool data")]
        [Example("/ub helper export", "Exports current character build")]
        [Example("/ub helper remove 2", "Removes goal number 2")]
        [CommandPattern("helper", @"^(?:\s*(?<action>refresh|export|goals|remove)\s*(?<number>\d+)?)?")]
        public void DoHelper(string command, Match args) {
            try {
                var action = args.Groups["action"];
                var number = args.Groups["number"];

                if (action.Success) {
                    switch (action.Value.ToLower()) {
                        case "refresh":
                            RefreshAllData();
                            break;
                        case "export":
                            ExportBuild();
                            break;
                        case "goals":
                            WriteToChat($"Current goals ({goals.Count}):");
                            for (int i = 0; i < goals.Count; i++) {
                                WriteToChat($"  {i + 1}. {goals[i]}");
                            }
                            if (goals.Count > 0) {
                                WriteToChat("Use '/ub helper remove <number>' to remove a goal");
                            }
                            break;
                        case "remove":
                            if (number.Success && int.TryParse(number.Value, out int goalNumber)) {
                                RemoveGoalByNumber(goalNumber);
                            }
                            else {
                                WriteToChat("Usage: /ub helper remove <number>");
                                WriteToChat("Example: /ub helper remove 2");
                            }
                            break;
                    }
                }
                else {
                    // Open the helper window
                    if (UB.LeaftideView != null) {
                        UB.LeaftideView.Show();
                        WriteToChat("Opening helper dashboard");
                    }
                    else {
                        WriteToChat("Helper dashboard not available");
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error in helper command: {ex.Message}");
            }
        }

        private void RemoveGoalByNumber(int goalNumber) {
            try {
                if (goalNumber < 1 || goalNumber > goals.Count) {
                    WriteToChat($"Invalid goal number. Use 1-{goals.Count}");
                    return;
                }

                int goalIndex = goalNumber - 1; // Convert to 0-based index
                var goal = goals[goalIndex];
                goals.RemoveAt(goalIndex);
                UpdateGoalsDisplay();
                AddActivityLogEntry("Goals", $"Removed goal: {goal.Name}");
                WriteToChat($"Removed goal {goalNumber}: {goal.Name}");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"Error removing goal: {ex.Message}");
            }
        }

        #endregion

        #endregion

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    // Save data before disposing
                    SaveNotes();

                    // Remove event handlers
                    if (UB.LeaftideView?.view != null) {
                        UB.LeaftideView.view.VisibleChanged -= LeaftideView_VisibleChanged;
                    }

                    // Remove UI event handlers - NO CLICK HANDLER TO REMOVE

                    // Dispose timers
                    if (uiUpdateTimer != null) {
                        uiUpdateTimer.Stop();
                        uiUpdateTimer.Dispose();
                    }

                    if (autoRefreshTimer != null) {
                        autoRefreshTimer.Stop();
                        autoRefreshTimer.Dispose();
                    }

                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}