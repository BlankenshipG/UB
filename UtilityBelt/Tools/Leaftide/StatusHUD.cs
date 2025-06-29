using System;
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
        [CommandPattern("statushud", @"^ *(?<Action>(toggle|reset|status))$")]
        public void DoStatusHUD(string command, Match args) {
            var action = args.Groups["Action"].Value.Trim().ToLower();

            switch (action) {
                case "toggle":
                    Enabled.Value = !Enabled.Value;

                    if (Enabled.Value) {
                        StartTracking();
                        WriteToChat("UtilityBelt stat tracking enabled in StatusHUD");
                    }
                    else {
                        StopTracking();
                        WriteToChat("UtilityBelt stat tracking disabled in StatusHUD");
                    }
                    break;

                case "reset":
                    if (Enabled.Value) {
                        ResetSession();
                        WriteToChat("Stat tracking session reset");
                    }
                    else {
                        WriteToChat("Stat tracking is not enabled");
                    }
                    break;

                case "status":
                    if (Enabled.Value) {
                        var elapsed = DateTime.Now - sessionStartTime;
                        WriteToChat($"Tracking for {elapsed.Hours}h {elapsed.Minutes}m {elapsed.Seconds}s");
                        ShowCurrentStats();
                    }
                    else {
                        WriteToChat("Stat tracking is disabled");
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

            // Initialize stats update timer
            statsUpdateTimer.Tick += StatsUpdateTimer_Tick;
            statsUpdateTimer.Interval = UpdateInterval.Value;

            // Initialize bank refresh timer
            bankRefreshTimer.Tick += BankRefreshTimer_Tick;
            bankRefreshTimer.Interval = BankRefreshInterval.Value * 60 * 1000; // Convert minutes to milliseconds

            Enabled.Changed += (s, e) => {
                if (Enabled.Value) {
                    StartTracking();
                }
                else {
                    StopTracking();
                }
            };

            UpdateInterval.Changed += (s, e) => {
                statsUpdateTimer.Interval = UpdateInterval.Value;
            };

            BankRefreshInterval.Changed += (s, e) => {
                bankRefreshTimer.Interval = BankRefreshInterval.Value * 60 * 1000;
            };

            AutoRefreshBank.Changed += (s, e) => {
                if (AutoRefreshBank.Value && Enabled.Value) {
                    bankRefreshTimer.Start();
                }
                else {
                    bankRefreshTimer.Stop();
                }
            };

            ShowXPPerHour.Changed += (s, e) => UpdateStatusHUDEntries();
            ShowLumPerHour.Changed += (s, e) => UpdateStatusHUDEntries();
            ShowCoinsPerHour.Changed += (s, e) => UpdateStatusHUDEntries();
            ShowBankPyrealsPerHour.Changed += (s, e) => UpdateStatusHUDEntries();
            ShowBankLumPerHour.Changed += (s, e) => UpdateStatusHUDEntries();
            ShowBankCoinsPerHour.Changed += (s, e) => UpdateStatusHUDEntries();
            ShowElapsedTime.Changed += (s, e) => UpdateStatusHUDEntries();
        }

        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            try {
                if (Enabled.Value) {
                    // Small delay to ensure character data is loaded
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
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void Core_PluginInitComplete(object sender, EventArgs e) {
            try {
                if (Enabled.Value) {
                    StartTracking();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void StatsUpdateTimer_Tick(object sender, EventArgs e) {
            try {
                UpdateStatusHUDEntries();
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
                    WriteToChat($"Auto-refreshed bank data at {DateTime.Now:HH:mm:ss}");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void StartTracking() {
            try {
                ResetSession();
                statsUpdateTimer.Start();
                UpdateStatusHUDEntries();

                // Debug output
                if (UB.BankBalances != null) {
                    var bankData = UB.BankBalances.GetBankData();
                    WriteToChat($"Started tracking - Bank: P={bankData.Pyreals:N0}, L={bankData.Luminance:N0}, C={bankData.EnlightenedCoins}");
                }
                else {
                    WriteToChat("Started tracking - BankBalances tool not available");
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
                hasSetBankBaseline = false; // Reset the flag

                if (UB.Core.CharacterFilter != null) {
                    startingXP = UB.Core.CharacterFilter.TotalXP;
                }

                // Set bank baseline immediately to current values (this becomes our "zero" point)
                if (UB.BankBalances != null) {
                    var bankData = UB.BankBalances.GetBankData();
                    baselineBankPyreals = bankData.Pyreals;
                    baselineBankLuminance = bankData.Luminance;
                    baselineBankEnlightenedCoins = bankData.EnlightenedCoins;
                    hasSetBankBaseline = true;

                    WriteToChat($"Tracking started from baseline: P={baselineBankPyreals:N0}, L={baselineBankLuminance:N0}, C={baselineBankEnlightenedCoins}");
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

                var elapsed = DateTime.Now - sessionStartTime;
                if (elapsed.TotalSeconds < 1) return; // Avoid division by zero

                var hoursElapsed = elapsed.TotalHours;

                if (UB.Core.CharacterFilter != null) {
                    // Show elapsed time
                    if (ShowElapsedTime.Value) {
                        var elapsedText = FormatElapsedTime(elapsed);
                        UpdateEntry("Session Time", elapsedText);
                    }

                    // Calculate XP per hour
                    if (ShowXPPerHour.Value) {
                        var currentXP = UB.Core.CharacterFilter.TotalXP;
                        var xpGained = currentXP - startingXP;
                        var xpPerHour = xpGained / hoursElapsed;

                        var xpText = xpPerHour > 0 ? FormatNumber(xpPerHour) + "/h" : "";
                        UpdateEntry("XP Per Hour", xpText);
                    }

                    // Calculate Luminance per hour (from bank data)
                    if (ShowLumPerHour.Value) {
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            var currentLum = bankData.Luminance;
                            var lumGained = currentLum - baselineBankLuminance;
                            var lumPerHour = lumGained / hoursElapsed;

                            var lumText = lumPerHour > 0 ? FormatNumber(lumPerHour) + "/h" : "";
                            UpdateEntry("Lum Per Hour", lumText);
                        }
                    }

                    // Calculate Enlightenment coins per hour (from bank data)
                    if (ShowCoinsPerHour.Value) {
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            var currentCoins = bankData.EnlightenedCoins;
                            var coinsGained = currentCoins - baselineBankEnlightenedCoins;
                            var coinsPerHour = coinsGained / hoursElapsed;

                            var coinsText = coinsPerHour > 0 ? FormatNumber(coinsPerHour) + "/h" : "";
                            UpdateEntry("Coins Per Hour", coinsText);
                        }
                    }

                    // Calculate Bank Pyreals per hour
                    if (ShowBankPyrealsPerHour.Value) {
                        if (UB.BankBalances != null) {
                            try {
                                var bankData = UB.BankBalances.GetBankData();

                                // Debug: Check the bankData object
                                WriteToChat($"Debug BankData: Type={bankData.GetType().Name}, Pyreals={bankData.Pyreals}, Luminance={bankData.Luminance}");

                                var currentBankPyreals = bankData.Pyreals;
                                var pyrealGained = currentBankPyreals - baselineBankPyreals;
                                var pyrealPerHour = pyrealGained / hoursElapsed;

                                WriteToChat($"Debug Pyreals DETAILED - Current: {currentBankPyreals}, Starting: {baselineBankPyreals}, Gained: {pyrealGained}, Hours: {hoursElapsed:F2}, Rate: {pyrealPerHour:F0}");

                                string pyrealText = "";
                                if (Math.Abs(pyrealGained) > 0) {
                                    pyrealText = FormatNumber(pyrealPerHour) + "/h";
                                }
                                else {
                                    pyrealText = "0/h";
                                }

                                WriteToChat($"Debug Pyreals FINAL - Text being set: '{pyrealText}'");
                                UpdateEntry("Bank Pyreals/h", pyrealText);
                            }
                            catch (Exception ex) {
                                WriteToChat($"Error in pyreals calculation: {ex.Message}");
                                UpdateEntry("Bank Pyreals/h", "Error");
                            }
                        }
                        else {
                            UpdateEntry("Bank Pyreals/h", "No Bank Tool");
                        }
                    }

                    // Calculate Bank Luminance per hour
                    if (ShowBankLumPerHour.Value) {
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            var currentBankLum = bankData.Luminance;
                            var bankLumGained = currentBankLum - baselineBankLuminance;
                            var bankLumPerHour = bankLumGained / hoursElapsed;

                            var bankLumText = bankLumGained != 0 ? FormatNumber(bankLumPerHour) + "/h" : "";
                            UpdateEntry("Bank Lum/h", bankLumText);
                        }
                        else {
                            UpdateEntry("Bank Lum/h", "No Bank Data");
                        }
                    }

                    // Calculate Bank Enlightened Coins per hour
                    if (ShowBankCoinsPerHour.Value) {
                        if (UB.BankBalances != null) {
                            try {
                                var bankData = UB.BankBalances.GetBankData();
                                var currentBankCoins = bankData.EnlightenedCoins;
                                var bankCoinsGained = currentBankCoins - baselineBankEnlightenedCoins;
                                var bankCoinsPerHour = bankCoinsGained / hoursElapsed;

                                // Debug output
                                WriteToChat($"Debug Bank Coins - Current: {currentBankCoins}, Starting: {baselineBankEnlightenedCoins}, Gained: {bankCoinsGained}, Rate: {bankCoinsPerHour:F1}/h");

                                var bankCoinsText = bankCoinsGained != 0 ? FormatNumber(bankCoinsPerHour) + "/h" : "0/h";
                                UpdateEntry("Bank Coins/h", bankCoinsText);
                            }
                            catch (Exception ex) {
                                WriteToChat($"Error in bank coins calculation: {ex.Message}");
                                UpdateEntry("Bank Coins/h", "Error");
                            }
                        }
                        else {
                            UpdateEntry("Bank Coins/h", "No Bank Tool");
                        }
                    }
                }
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
            else {
                return $"{elapsed.Minutes}m {elapsed.Seconds}s";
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

                    WriteToChat($"XP: {FormatNumber(xpGained)} gained ({FormatNumber(xpPerHour)}/h)");

                    // Show bank stats
                    if (hasSetBankBaseline && UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();

                        var lumGained = bankData.Luminance - baselineBankLuminance;
                        var lumPerHour = lumGained / hoursElapsed;

                        var pyrealGained = bankData.Pyreals - baselineBankPyreals;
                        var pyrealPerHour = pyrealGained / hoursElapsed;

                        var coinsGained = bankData.EnlightenedCoins - baselineBankEnlightenedCoins;
                        var coinsPerHour = coinsGained / hoursElapsed;

                        WriteToChat($"Bank Luminance: {FormatNumber(lumGained)} gained ({FormatNumber(lumPerHour)}/h)");
                        WriteToChat($"Bank Pyreals: {FormatNumber(pyrealGained)} gained ({FormatNumber(pyrealPerHour)}/h)");
                        WriteToChat($"Bank Coins: {coinsGained} gained ({FormatNumber(coinsPerHour)}/h)");
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
}

private void UpdateEntry(string entryName, string value) {
    try {
        var virindiHUDsType = Type.GetType("VirindiHUDs.UIs.StatusModel, VirindiHUDs");
        if (virindiHUDsType != null) {
            var updateEntryMethod = virindiHUDsType.GetMethod("UpdateEntry",
                System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static,
                null,
                new Type[] { typeof(string), typeof(string), typeof(string) },
                null);
            if (updateEntryMethod != null) {
                updateEntryMethod.Invoke(null, new object[] { "UtilityBelt", entryName, value });
            }
        }
    }
    catch (Exception ex) {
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
        WriteToChat("Test entry added to StatusHUD");
    }
    catch (Exception ex) {
        Logger.LogException(ex);
        WriteToChat($"Error adding StatusHUD entry: {ex.Message}");
    }
}

private void RemoveTestEntry() {
    try {
        UpdateEntry("Test Entry", "");
        WriteToChat("Test entry removed from StatusHUD");
    }
    catch (Exception ex) {
        Logger.LogException(ex);
        WriteToChat($"Error removing StatusHUD entry: {ex.Message}");
    }
}

protected override void Dispose(bool disposing) {
    if (!disposedValue) {
        if (disposing) {
            StopTracking();

            if (statsUpdateTimer != null) {
                statsUpdateTimer.Stop();
                statsUpdateTimer.Dispose();
            }

            UB.Core.PluginInitComplete -= Core_PluginInitComplete;
            UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;

            base.Dispose(disposing);
        }
        disposedValue = true;
    }
}
    }
}