using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using UtilityBelt.Lib;
using UtilityBelt.Service.Lib.Settings;

namespace UtilityBelt.Tools {
    [Name("StatusHUD")]
    [Summary("Adds UtilityBelt stat tracking entries to VTank's StatusHUD.")]
    [FullDescription(@"
    Tracks useful statistics like XP/hour, Luminance/hour, and Enlightenment coins/hour and displays them in VTank's StatusHUD interface.
    ")]
    public class StatusHUD : ToolBase {

        // Stat tracking
        private DateTime sessionStartTime = DateTime.Now;
        private long startingXP;

        // Bank balance tracking - these represent the baseline when tracking started
        private long baselineBankPyreals;
        private long baselineBankLuminance;
        private int baselineBankEnlightenedCoins;
        private bool hasSetBankBaseline = false;
        private bool disposedValue = false;
        private DateTime lastStatusHUDUpdate = DateTime.MinValue;
        private bool isRenderFrameHooked = false;
        private bool statusHUDReady = false;
        private DateTime pluginStartTime = DateTime.MinValue;
        private const int STATUS_HUD_DELAY_MS = 5000; // 5 second delay
        private bool statusHUDAvailable = false;
        private DateTime lastStatusHUDCheck = DateTime.MinValue;

        private Timer statsUpdateTimer = new Timer();
        private Timer bankRefreshTimer = new Timer();
        private DateTime lastBankRefresh = DateTime.MinValue;

        #region Config
        [Summary("Enable UtilityBelt stat tracking in VTank StatusHUD")]
        public readonly Setting<bool> Enabled = new Setting<bool>(false);

        [Summary("Show XP per hour tracking")]
        public readonly Setting<bool> ShowXPPerHour = new Setting<bool>(true);

        [Summary("Show Luminance per hour tracking")]
        public readonly Setting<bool> ShowLumPerHour = new Setting<bool>(true);

        [Summary("Show Enlightenment coins per hour tracking (from bank)")]
        public readonly Setting<bool> ShowCoinsPerHour = new Setting<bool>(true);

        [Summary("Show Bank Pyreals per hour tracking")]
        public readonly Setting<bool> ShowBankPyrealsPerHour = new Setting<bool>(true);

        [Summary("Show Bank Luminance per hour tracking")]
        public readonly Setting<bool> ShowBankLumPerHour = new Setting<bool>(false);

        [Summary("Show Bank Enlightened Coins per hour tracking")]
        public readonly Setting<bool> ShowBankCoinsPerHour = new Setting<bool>(false);

        [Summary("Show session elapsed time")]
        public readonly Setting<bool> ShowElapsedTime = new Setting<bool>(true);

        [Summary("Auto-refresh bank data periodically")]
        public readonly Setting<bool> AutoRefreshBank = new Setting<bool>(true);

        [Summary("Bank refresh interval (minutes)")]
        public readonly Setting<int> BankRefreshInterval = new Setting<int>(5);

        [Summary("Update interval for stats (milliseconds)")]
        public readonly Setting<int> UpdateInterval = new Setting<int>(5000);
        #endregion

        #region Commands
        #region /ub statushud
        [Summary("Control UtilityBelt stat tracking in VTank StatusHUD.")]
        [Usage("/ub statushud <action>")]
        [Example("/ub statushud toggle", "Toggle UtilityBelt stat tracking in StatusHUD")]
        [Example("/ub statushud reset", "Reset stat tracking session")]
        [Example("/ub statushud status", "Show current tracking status")]
        [CommandPattern("statushud", @"^ *(?<Action>(toggle|reset|status|debug|update|setbaseline))$")]
        public void DoStatusHUD(string command, Match args) {
            var action = args.Groups["Action"].Value.Trim().ToLower();

            switch (action) {
                case "setbaseline":
                    try {
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            baselineBankPyreals = bankData.Pyreals;
                            baselineBankLuminance = bankData.Luminance;
                            baselineBankEnlightenedCoins = bankData.EnlightenedCoins;
                            hasSetBankBaseline = true;

                            Logger.WriteToChat($"Baseline manually set - P={baselineBankPyreals:N0}, L={baselineBankLuminance:N0}, C={baselineBankEnlightenedCoins}");
                        }
                        else {
                            Logger.WriteToChat("Cannot set baseline - BankBalances not available");
                        }
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"Error setting baseline: {ex.Message}");
                    }
                    break;
                case "debug":
                    if (Enabled.Value) {
                        DebugBankCalculations();
                    }
                    else {
                        Logger.WriteToChat("Stat tracking is not enabled");
                    }
                    break;
                case "update":
                    if (Enabled.Value) {
                        if (CheckStatusHUDAvailability()) {
                            InitializeAllEntries();
                            UpdateStatusHUDEntries();
                            Logger.WriteToChat("StatusHUD manually updated");
                        }
                        else {
                            Logger.WriteToChat("StatusHUD not available");
                        }
                    }
                    break;
                case "toggle":
                    Enabled.Value = !Enabled.Value;

                    if (Enabled.Value) {
                        StartTracking();
                        Logger.WriteToChat("UtilityBelt stat tracking enabled in StatusHUD");
                    }
                    else {
                        StopTracking();
                        Logger.WriteToChat("UtilityBelt stat tracking disabled in StatusHUD");
                    }
                    break;

                case "reset":
                    if (Enabled.Value) {
                        ResetSession();
                        Logger.WriteToChat("Stat tracking session reset");
                    }
                    else {
                        Logger.WriteToChat("Stat tracking is not enabled");
                    }
                    break;

                case "status":
                    Logger.WriteToChat($"StatusHUD Available: {IsStatusHUDAvailable()}");
                    if (Enabled.Value) {
                        var elapsed = DateTime.Now - sessionStartTime;
                        Logger.WriteToChat($"Tracking for {elapsed.Hours}h {elapsed.Minutes}m {elapsed.Seconds}s");
                        ShowCurrentStats();
                    }
                    else {
                        Logger.WriteToChat("Stat tracking is disabled");
                    }
                    break;
            }
        }
        #endregion
        #endregion

        public StatusHUD(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            base.Init();

            UB.Core.PluginInitComplete += Core_PluginInitComplete;
            UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
            // Wait for StatusHUD to be ready before starting
            UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete_StatusHUD;


            // Initialize bank refresh timer
            bankRefreshTimer.Tick += BankRefreshTimer_Tick;
            bankRefreshTimer.Interval = BankRefreshInterval.Value * 60 * 1000; // Convert minutes to milliseconds

            UpdateInterval.Changed += (s, e) => {
                // With RenderFrame, just force next update to be immediate
                if (Enabled.Value) {
                    lastStatusHUDUpdate = DateTime.MinValue;
                }
            };

            Enabled.Changed += (s, e) => {
                if (Enabled.Value) {
                    // Check if we need to start immediately (already logged in)
                    if (UB.Core.CharacterFilter != null && UB.Core.CharacterFilter.LoginStatus == 0) {
                        Logger.WriteToChat("Enabled changed - character logged in, starting immediately");
                        System.Threading.Timer delayTimer = null;
                        delayTimer = new System.Threading.Timer(_ => {
                            try {
                                StartTracking();
                                delayTimer?.Dispose();
                            }
                            catch (Exception ex) {
                                Logger.LogException(ex);
                            }
                        }, null, 1000, System.Threading.Timeout.Infinite);
                    }
                    else {
                        Logger.WriteToChat("Enabled changed - waiting for login");
                    }
                }
                else {
                    StopTracking();
                }
            };

            BankRefreshInterval.Changed += (s, e) => {
                bankRefreshTimer.Stop();
                bankRefreshTimer.Interval = BankRefreshInterval.Value * 60 * 1000;
                if (Enabled.Value && AutoRefreshBank.Value) {
                    bankRefreshTimer.Start();
                }
            };

            AutoRefreshBank.Changed += (s, e) => {
                if (AutoRefreshBank.Value && Enabled.Value) {
                    bankRefreshTimer.Start();
                }
                else {
                    bankRefreshTimer.Stop();
                }
            };

            ShowXPPerHour.Changed += (s, e) => {
                if (Enabled.Value) {
                    InitializeAllEntries();
                    UpdateStatusHUDEntries();
                }
            };
            ShowLumPerHour.Changed += (s, e) => {
                if (Enabled.Value) {
                    InitializeAllEntries();
                    UpdateStatusHUDEntries();
                }
            };
            ShowCoinsPerHour.Changed += (s, e) => {
                if (Enabled.Value) {
                    InitializeAllEntries();
                    UpdateStatusHUDEntries();
                }
            };
            ShowBankPyrealsPerHour.Changed += (s, e) => {
                if (Enabled.Value) {
                    InitializeAllEntries();
                    UpdateStatusHUDEntries();
                }
            };
            ShowBankLumPerHour.Changed += (s, e) => {
                if (Enabled.Value) {
                    InitializeAllEntries();
                    UpdateStatusHUDEntries();
                }
            };
            ShowBankCoinsPerHour.Changed += (s, e) => {
                if (Enabled.Value) {
                    InitializeAllEntries();
                    UpdateStatusHUDEntries();
                }
            };
            ShowElapsedTime.Changed += (s, e) => {
                if (Enabled.Value) {
                    InitializeAllEntries();
                    UpdateStatusHUDEntries();
                }
            };
        }

        private bool CheckStatusHUDAvailability() {
            try {
                // Try to access the StatusModel type
                var assembly = System.AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name.Contains("VirindiHUD") || a.GetName().Name.Contains("Virindi"));

                if (assembly == null) return false;

                var statusModelType = assembly.GetType("VirindiHUDs.UIs.StatusModel");
                if (statusModelType == null) return false;

                var updateMethod = statusModelType.GetMethod("UpdateEntry",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);

                return updateMethod != null;
            }
            catch {
                return false;
            }
        }

        private void CharacterFilter_LoginComplete_StatusHUD(object sender, EventArgs e) {
            try {
                // Don't do anything here - let the main login handler manage everything
                // This prevents timing conflicts
                Logger.WriteToChat("StatusHUD login event received - delegating to main handler");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            try {
                if (Enabled.Value) {
                    Logger.WriteToChat("Login complete - starting StatusHUD tracking");

                    // Only start if not already running (prevents double-start from PluginInitComplete)
                    if (!isRenderFrameHooked) {
                        System.Threading.Timer delayTimer = null;
                        delayTimer = new System.Threading.Timer(_ => {
                            try {
                                StartTracking();
                                delayTimer?.Dispose();
                            }
                            catch (Exception ex) {
                                Logger.LogException(ex);
                            }
                        }, null, 6000, System.Threading.Timeout.Infinite);
                    }
                    else {
                        Logger.WriteToChat("StatusHUD tracking already running");
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void Core_PluginInitComplete(object sender, EventArgs e) {
            Logger.WriteToChat("Core_PluginInitComplete");
            try {
                if (Enabled.Value) {
                    // Check if character is already logged in (script restart scenario)
                    if (UB.Core.CharacterFilter != null && UB.Core.CharacterFilter.LoginStatus == 0) {
                        Logger.WriteToChat("Character already logged in - starting StatusHUD tracking");

                        // Use a delay to ensure StatusHUD is ready
                        System.Threading.Timer delayTimer = null;
                        delayTimer = new System.Threading.Timer(_ => {
                            try {
                                StartTracking();
                                delayTimer?.Dispose();
                            }
                            catch (Exception ex) {
                                Logger.LogException(ex);
                            }
                        }, null, 2000, System.Threading.Timeout.Infinite);
                    }
                    else {
                        Logger.WriteToChat("Character not logged in - waiting for login event");
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }


        private void BankRefreshTimer_Tick(object sender, EventArgs e) {
            try {
                if (AutoRefreshBank.Value && UB.BankBalances != null) {
                    // Call the bank refresh method
                    UB.BankBalances.GetBankBalances();
                    lastBankRefresh = DateTime.Now;
                    Logger.WriteToChat($"Auto-refreshed bank data at {DateTime.Now:HH:mm:ss}");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void StartTracking() {
            try {
                // Always reset state when starting tracking
                ResetSession();
                pluginStartTime = DateTime.Now;
                statusHUDAvailable = false;
                lastStatusHUDCheck = DateTime.MinValue;
                statusHUDReady = true; // Mark as ready since we're past login delays

                bankRefreshTimer.Stop();

                // Unhook first to prevent double-hooking
                if (isRenderFrameHooked) {
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    isRenderFrameHooked = false;
                }

                // Now hook the render frame
                UB.Core.RenderFrame += Core_RenderFrame;
                isRenderFrameHooked = true;
                lastStatusHUDUpdate = DateTime.MinValue;

                bankRefreshTimer.Interval = BankRefreshInterval.Value * 60 * 1000;
                if (AutoRefreshBank.Value) {
                    bankRefreshTimer.Start();
                }

                Logger.WriteToChat("StatusHUD tracking started - initializing...");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void InitializeAllEntries() {
            try {
                // Initialize ALL possible entries with empty strings like MagTools
                // This registers them with StatusHUD immediately

                if (ShowElapsedTime.Value) {
                    UpdateEntry("Session Time", "");
                }

                if (ShowXPPerHour.Value) {
                    UpdateEntry("XP Per Hour", "");
                }

                if (ShowLumPerHour.Value) {
                    UpdateEntry("Lum Per Hour", "");
                }

                if (ShowCoinsPerHour.Value) {
                    UpdateEntry("Coins Per Hour", "");
                }

                if (ShowBankPyrealsPerHour.Value) {
                    UpdateEntry("Bank Pyreals/h", "");
                }

                if (ShowBankLumPerHour.Value) {
                    UpdateEntry("Bank Lum/h", "");
                }

                if (ShowBankCoinsPerHour.Value) {
                    UpdateEntry("Bank Coins/h", "");
                }

            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void StopTracking() {
            try {
                statsUpdateTimer.Stop();
                bankRefreshTimer.Stop();
                RemoveAllEntries();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ResetSession() {
            try {
                sessionStartTime = DateTime.Now;
                Logger.WriteToChat($"Session reset - New start time: {sessionStartTime:HH:mm:ss}");

                // Reset XP baseline
                if (UB.Core.CharacterFilter != null) {
                    startingXP = UB.Core.CharacterFilter.TotalXP;
                    Logger.WriteToChat($"XP baseline set to: {startingXP:N0}");
                }

                // Reset bank baselines
                if (UB.BankBalances != null) {
                    var bankData = UB.BankBalances.GetBankData();
                    baselineBankPyreals = bankData.Pyreals;
                    baselineBankLuminance = bankData.Luminance;
                    baselineBankEnlightenedCoins = bankData.EnlightenedCoins;
                    hasSetBankBaseline = true;

                    Logger.WriteToChat($"Bank baselines set - P={baselineBankPyreals:N0}, L={baselineBankLuminance:N0}, C={baselineBankEnlightenedCoins}");
                }
                else {
                    hasSetBankBaseline = false;
                    Logger.WriteToChat("Bank baselines not set - BankBalances unavailable");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private int GetEnlightenmentCoinsCount() {
            try {
                // Get enlightenment coins from bank, not inventory
                if (UB.BankBalances != null) {
                    var bankData = UB.BankBalances.GetBankData();
                    return bankData.EnlightenedCoins;
                }
                return 0;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return 0;
            }
        }

        private void UpdateStatusHUDEntries() {
            try {
                if (!Enabled.Value) return;

                // Force re-initialize entries every update to ensure they're registered
                // Remove this once we figure out the proper initialization timing
                //InitializeAllEntries();
                

                var currentTime = DateTime.Now;
                var elapsed = currentTime - sessionStartTime;

                // Debug session time calculation (remove this line once working)
                Logger.WriteToChat($"Session Time Debug - Start: {sessionStartTime:HH:mm:ss}, Current: {currentTime:HH:mm:ss}, Elapsed: {elapsed.TotalSeconds:F1}s");

                // Always show elapsed time
                if (ShowElapsedTime.Value) {
                    var elapsedText = FormatElapsedTime(elapsed).ToString();
                    UpdateEntry("Session Time", elapsedText);
                }

                // Only do rate calculations if we have enough elapsed time
                if (elapsed.TotalSeconds >= 1 && UB.Core.CharacterFilter != null) {
                    var hoursElapsed = elapsed.TotalHours;

                    // Calculate XP per hour
                    if (ShowXPPerHour.Value) {
                        var currentXP = UB.Core.CharacterFilter.TotalXP;
                        var xpGained = currentXP - startingXP;
                        var xpPerHour = xpGained / hoursElapsed;

                        var xpText = xpPerHour > 0 ? FormatNumber(xpPerHour) + "/h" : "";
                        UpdateEntry("XP Per Hour", xpText.ToString());
                    }

                    // Calculate Luminance per hour (from bank data)
                    if (ShowLumPerHour.Value) {
                        if (UB.BankBalances != null && hasSetBankBaseline) {
                            var bankData = UB.BankBalances.GetBankData();
                            var currentLum = bankData.Luminance;
                            var lumGained = currentLum - baselineBankLuminance;
                            var lumPerHour = lumGained / hoursElapsed;

                            var lumText = lumPerHour > 0 ? FormatNumber(lumPerHour) + "/h" : "";
                            UpdateEntry("Lum Per Hour", lumText.ToString());
                        }
                        else {
                            UpdateEntry("Lum Per Hour", "");
                        }
                    }

                    // Calculate Enlightenment coins per hour (from bank data)
                    if (ShowCoinsPerHour.Value) {
                        if (UB.BankBalances != null && hasSetBankBaseline) {
                            var bankData = UB.BankBalances.GetBankData();
                            var currentCoins = bankData.EnlightenedCoins;
                            var coinsGained = currentCoins - baselineBankEnlightenedCoins;
                            var coinsPerHour = coinsGained / hoursElapsed;

                            var coinsText = coinsPerHour > 0 ? FormatNumber(coinsPerHour) + "/h" : "";
                            UpdateEntry("Coins Per Hour", coinsText.ToString());
                        }
                        else {
                            UpdateEntry("Coins Per Hour", "");
                        }
                    }

                    // Calculate Bank Pyreals per hour
                    if (ShowBankPyrealsPerHour.Value) {
                        if (UB.BankBalances != null && hasSetBankBaseline) {
                            var bankData = UB.BankBalances.GetBankData();
                            var currentBankPyreals = bankData.Pyreals;
                            var pyrealGained = currentBankPyreals - baselineBankPyreals;
                            var pyrealPerHour = pyrealGained / hoursElapsed;

                            var pyrealText = Math.Abs(pyrealGained) > 0 ? FormatNumber(pyrealPerHour) + "/h" : "";
                            UpdateEntry("Bank Pyreals/h", pyrealText.ToString());
                        }
                        else {
                            UpdateEntry("Bank Pyreals/h", "");
                        }
                    }

                    // Calculate Bank Luminance per hour
                    if (ShowBankLumPerHour.Value) {
                        if (UB.BankBalances != null && hasSetBankBaseline) {
                            var bankData = UB.BankBalances.GetBankData();
                            var currentBankLum = bankData.Luminance;
                            var bankLumGained = currentBankLum - baselineBankLuminance;
                            var bankLumPerHour = bankLumGained / hoursElapsed;

                            var bankLumText = bankLumGained != 0 ? FormatNumber(bankLumPerHour) + "/h" : "";
                            UpdateEntry("Bank Lum/h", bankLumText.ToString());
                        }
                        else {
                            UpdateEntry("Bank Lum/h", "");
                        }
                    }

                    // Calculate Bank Enlightened Coins per hour
                    if (ShowBankCoinsPerHour.Value) {
                        if (UB.BankBalances != null && hasSetBankBaseline) {
                            var bankData = UB.BankBalances.GetBankData();
                            var currentBankCoins = bankData.EnlightenedCoins;
                            var bankCoinsGained = currentBankCoins - baselineBankEnlightenedCoins;
                            var bankCoinsPerHour = bankCoinsGained / hoursElapsed;

                            var bankCoinsText = bankCoinsGained != 0 ? FormatNumber(bankCoinsPerHour) + "/h" : "";
                            UpdateEntry("Bank Coins/h", bankCoinsText.ToString());
                        }
                        else {
                            UpdateEntry("Bank Coins/h", "");
                        }
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void DebugBankCalculations() {
            try {
                Logger.WriteToChat("=== BANK CALCULATIONS DEBUG ===");

                // Check all bank-related settings
                Logger.WriteToChat($"ShowLumPerHour.Value: {ShowLumPerHour.Value}");
                Logger.WriteToChat($"ShowCoinsPerHour.Value: {ShowCoinsPerHour.Value}");
                Logger.WriteToChat($"ShowBankPyrealsPerHour.Value: {ShowBankPyrealsPerHour.Value}");
                Logger.WriteToChat($"ShowBankLumPerHour.Value: {ShowBankLumPerHour.Value}");
                Logger.WriteToChat($"ShowBankCoinsPerHour.Value: {ShowBankCoinsPerHour.Value}");

                // Check BankBalances availability
                Logger.WriteToChat($"UB.BankBalances != null: {UB.BankBalances != null}");

                // Check baseline flag
                Logger.WriteToChat($"hasSetBankBaseline: {hasSetBankBaseline}");

                // Check elapsed time
                var elapsed = DateTime.Now - sessionStartTime;
                var hoursElapsed = elapsed.TotalHours;
                Logger.WriteToChat($"Session started: {sessionStartTime:HH:mm:ss}");
                Logger.WriteToChat($"Current time: {DateTime.Now:HH:mm:ss}");
                Logger.WriteToChat($"Hours elapsed: {hoursElapsed:F4}");
                Logger.WriteToChat($"Elapsed >= 1 second: {elapsed.TotalSeconds >= 1}");

                if (UB.BankBalances != null) {
                    try {
                        var bankData = UB.BankBalances.GetBankData();
                        Logger.WriteToChat($"Bank data retrieved successfully");
                        Logger.WriteToChat($"Current bank luminance: {bankData.Luminance:N0}");
                        Logger.WriteToChat($"Current bank coins: {bankData.EnlightenedCoins}");
                        Logger.WriteToChat($"Current bank pyreals: {bankData.Pyreals:N0}");

                        Logger.WriteToChat($"Baseline bank luminance: {baselineBankLuminance:N0}");
                        Logger.WriteToChat($"Baseline bank coins: {baselineBankEnlightenedCoins}");
                        Logger.WriteToChat($"Baseline bank pyreals: {baselineBankPyreals:N0}");

                        // Calculate gains
                        var lumGained = bankData.Luminance - baselineBankLuminance;
                        var coinsGained = bankData.EnlightenedCoins - baselineBankEnlightenedCoins;
                        var pyrealsGained = bankData.Pyreals - baselineBankPyreals;

                        Logger.WriteToChat($"Luminance gained: {lumGained:N0}");
                        Logger.WriteToChat($"Coins gained: {coinsGained}");
                        Logger.WriteToChat($"Pyreals gained: {pyrealsGained:N0}");

                        if (hoursElapsed > 0) {
                            var lumPerHour = lumGained / hoursElapsed;
                            var coinsPerHour = coinsGained / hoursElapsed;
                            var pyrealsPerHour = pyrealsGained / hoursElapsed;

                            Logger.WriteToChat($"Luminance per hour: {lumPerHour:F2}");
                            Logger.WriteToChat($"Coins per hour: {coinsPerHour:F2}");
                            Logger.WriteToChat($"Pyreals per hour: {pyrealsPerHour:F2}");

                            Logger.WriteToChat($"lumPerHour > 0: {lumPerHour > 0}");
                            Logger.WriteToChat($"coinsPerHour > 0: {coinsPerHour > 0}");
                            Logger.WriteToChat($"pyrealsPerHour > 0: {pyrealsPerHour > 0}");

                            var lumText = lumPerHour > 0 ? FormatNumber(lumPerHour) + "/h" : "";
                            var coinsText = coinsPerHour > 0 ? FormatNumber(coinsPerHour) + "/h" : "";
                            var pyrealsText = Math.Abs(pyrealsGained) > 0 ? FormatNumber(pyrealsPerHour) + "/h" : "";

                            Logger.WriteToChat($"Final lum text: '{lumText}'");
                            Logger.WriteToChat($"Final coins text: '{coinsText}'");
                            Logger.WriteToChat($"Final pyreals text: '{pyrealsText}'");
                        }
                        else {
                            Logger.WriteToChat("Hours elapsed is 0 - cannot calculate rates");
                        }
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"Error getting bank data: {ex.Message}");
                    }
                }
                else {
                    Logger.WriteToChat("BankBalances is null - cannot get bank data");
                }

                Logger.WriteToChat("=== END BANK DEBUG ===");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private string FormatElapsedTime(TimeSpan elapsed) {
            if (elapsed.TotalDays >= 1) {
                return $"{elapsed.Days}d {elapsed.Hours}h {elapsed.Minutes}m";
            }
            else if (elapsed.TotalHours >= 1) {
                return $"{elapsed.Hours}h {elapsed.Minutes}m";
            }
            else if (elapsed.TotalMinutes >= 1) {
                return $"{elapsed.Minutes}m {elapsed.Seconds}s";
            }
            else {
                return $"{elapsed.Seconds}s";
            }
        }

        private string FormatNumber(double number) {
            if (number >= 1000000) {
                return (number / 1000000).ToString("N1") + "M";
            }
            else if (number >= 1000) {
                return (number / 1000).ToString("N1") + "K";
            }
            else {
                return number.ToString("N0");
            }
        }

        private void ShowCurrentStats() {
            try {
                var elapsed = DateTime.Now - sessionStartTime;
                var hoursElapsed = elapsed.TotalHours;

                if (UB.Core.CharacterFilter != null && hoursElapsed > 0) {
                    var currentXP = UB.Core.CharacterFilter.TotalXP;
                    var xpGained = currentXP - startingXP;
                    var xpPerHour = xpGained / hoursElapsed;

                    Logger.WriteToChat($"XP: {FormatNumber(xpGained)} gained ({FormatNumber(xpPerHour)}/h)");

                    // Show bank stats
                    if (hasSetBankBaseline && UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();

                        var lumGained = bankData.Luminance - baselineBankLuminance;
                        var lumPerHour = lumGained / hoursElapsed;

                        var pyrealGained = bankData.Pyreals - baselineBankPyreals;
                        var pyrealPerHour = pyrealGained / hoursElapsed;

                        var coinsGained = bankData.EnlightenedCoins - baselineBankEnlightenedCoins;
                        var coinsPerHour = coinsGained / hoursElapsed;

                        Logger.WriteToChat($"Bank Luminance: {FormatNumber(lumGained)} gained ({FormatNumber(lumPerHour)}/h)");
                        Logger.WriteToChat($"Bank Pyreals: {FormatNumber(pyrealGained)} gained ({FormatNumber(pyrealPerHour)}/h)");
                        Logger.WriteToChat($"Bank Coins: {coinsGained} gained ({FormatNumber(coinsPerHour)}/h)");
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private bool IsStatusHUDAvailable() {
            try {
                var assembly = System.AppDomain.CurrentDomain.GetAssemblies()
                    .FirstOrDefault(a => a.GetName().Name == "VirindiHUDs");
                return assembly != null;
            }
            catch {
                return false;
            }
        }

        private void UpdateEntry(string entryName, string value) {
            try {
                if (!statusHUDAvailable) {
                    return; // Silently fail if StatusHUD not ready
                }

                VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", entryName, value);
            }
            catch (Exception ex) {
                // If we get an exception, mark StatusHUD as unavailable
                statusHUDAvailable = false;
                Logger.LogException(ex);
            }
        }

        private void RemoveAllEntries() {
            try {
                UpdateEntry("Session Time", "");
                UpdateEntry("XP Per Hour", "");
                UpdateEntry("Lum Per Hour", "");
                UpdateEntry("Coins Per Hour", "");
                UpdateEntry("Bank Pyreals/h", "");
                UpdateEntry("Bank Lum/h", "");
                UpdateEntry("Bank Coins/h", "");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void AddTestEntry() {
            try {
                UpdateEntry("Test Entry", "Hello from UB!");
                Logger.WriteToChat("Test entry added to StatusHUD");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error adding StatusHUD entry: {ex.Message}");
            }
        }

        private void RemoveTestEntry() {
            try {
                UpdateEntry("Test Entry", "");
                Logger.WriteToChat("Test entry removed from StatusHUD");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error removing StatusHUD entry: {ex.Message}");
            }
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                if (!Enabled.Value) {
                    if (isRenderFrameHooked) {
                        UB.Core.RenderFrame -= Core_RenderFrame;
                        isRenderFrameHooked = false;
                        statusHUDAvailable = false;
                    }
                    return;
                }

                var now = DateTime.Now;

                // Try to initialize until it works (test by calling a dummy entry)
                if (!statusHUDAvailable && (now - lastStatusHUDCheck).TotalMilliseconds >= 3000) {
                    lastStatusHUDCheck = now;

                    try {
                        // Test if StatusHUD is ready by trying to set a test entry
                        VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Test", "");

                        // If that worked, StatusHUD is ready - do full initialization
                        Logger.WriteToChat("StatusHUD ready detected - initializing all entries");
                        InitializeAllEntries();
                        UpdateStatusHUDEntries();
                        statusHUDAvailable = true;

                        // Clean up test entry
                        VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Test", "");
                    }
                    catch (Exception ex) {
                        // StatusHUD not ready yet - will try again in 3 seconds
                        Logger.WriteToChat($"StatusHUD not ready yet, retrying in 3s: {ex.Message}");
                    }
                    return;
                }

                // Once initialized, do normal updates
                if (statusHUDAvailable) {
                    var timeSinceLastUpdate = now - lastStatusHUDUpdate;
                    if (timeSinceLastUpdate.TotalMilliseconds >= UpdateInterval.Value) {
                        lastStatusHUDUpdate = now;
                        UpdateStatusHUDEntries();
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    StopTracking();

                    // Clean up bank refresh timer
                    if (bankRefreshTimer != null) {
                        bankRefreshTimer.Stop();
                        bankRefreshTimer.Dispose();
                    }

                    // Ensure RenderFrame is unhooked
                    if (isRenderFrameHooked) {
                        UB.Core.RenderFrame -= Core_RenderFrame;
                        isRenderFrameHooked = false;
                    }

                    UB.Core.PluginInitComplete -= Core_PluginInitComplete;
                    UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
                    UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete_StatusHUD;

                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}