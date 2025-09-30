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
using System.Text.Json;

namespace UtilityBelt.Tools {
    [Name("BankBalances")]
    [Summary("UI for tracking and displaying current bank balances.")]
    [FullDescription(@"
    Tracks current bank balances from /bank command output. Displays current balances for all currencies including pyreals, luminance, keys, and enlightened coins.
    ")]
    public class BankBalances : ToolBase {
        // Add this method to the BankBalances class  
        public BankData GetBankData() {
            return currentBankData;
        }

        DateTime lastHeartbeat = DateTime.MinValue;

        // UI Controls
        HudButton UIBankListRefresh;
        HudStaticText UIBankListRefreshLoading;
        HudTextBox UIBankDataInput;
        HudButton UIParseBankDataButton;

        // Balance display controls
        HudStaticText UIBankPyrealValue;
        HudStaticText UIBankLuminanceValue;
        HudStaticText UIBankLegendaryKeysValue;
        HudStaticText UIBankMythicalKeysValue;
        HudStaticText UIBankEnlightenedCoinsValue;
        HudStaticText UIBankWeaklyEnlightenedCoinsValue;
        HudStaticText UIBankLastUpdated;


        // UI Controls - Transactions Tab(ADD THESE)
        HudList UITransactionsList;

        // Copy buttons
        HudButton UICopyDiscordButton;
        HudButton UICopyIngameButton;
        HudTextBox UITransactionSearch;
        HudButton UITransactionSearchButton;
        HudButton UIRefreshTransactionsButton;
        HudButton UIClearTransactionLog;
        HudButton UIExportTransactionLog;
        HudCombo UITransactionTypeFilter;
        HudCombo UITransactionCurrencyFilter;
        HudStaticText UITransactionCount;

        // UI Controls - Bank Transfer
        private HudTextBox UIBankTransferAmount;
        private HudCombo UIBankTransferItem;
        private HudTextBox UIBankTransferTarget;
        private HudButton UIBankTransferButton;
        private HudStaticText UIBankTransferStatus;



        List<BankTransaction> transactionHistory = new List<BankTransaction>(); // ADD THIS
        List<BankTransaction> filteredTransactions = new List<BankTransaction>(); // ADD THIS

        Timer bankRedrawTimer = new Timer();
        BankData currentBankData = new BankData();

        #region Config
        [Summary("Enabled")]
        public Setting<bool> Enabled = new Setting<bool>(false);

        [Summary("AutoRequest")]
        public Setting<bool> AutoRequest = new Setting<bool>(false);
        #endregion

        #region Bank Data Class
        public class BankData {
            public long Pyreals { get; set; } = 0;
            public long Luminance { get; set; } = 0;
            public int LegendaryKeys { get; set; } = 0;
            public int MythicalKeys { get; set; } = 0;
            public int EnlightenedCoins { get; set; } = 0;
            public int WeaklyEnlightenedCoins { get; set; } = 0;
            public DateTime LastUpdated { get; set; } = DateTime.MinValue;

            public override string ToString() {
                return $"Pyreals: {Pyreals:N0}, Luminance: {Luminance:N0}, E-Coins: {EnlightenedCoins}, WE-Coins: {WeaklyEnlightenedCoins}";
            }
        }
        #endregion

        public enum BankTransferItem {
            Pyreals,
            Luminance,
            LegendaryKeys,
            MythicalKeys,
            EnlightenedCoins,
            WeaklyEnlightenedCoins
        }


        #region Bank Transaction Class
        public class BankTransaction {
            public DateTime Timestamp { get; set; }
            public string Type { get; set; } // "Sent" or "Received"
            public string Currency { get; set; }
            public long Amount { get; set; }
            public string OtherPlayer { get; set; }
            public string Description { get; set; }

            public override string ToString() {
                var timeStr = Timestamp.ToString("MM/dd HH:mm");
                var amountStr = Amount.ToString("N0");
                return $"{timeStr} | {Type} | {amountStr} {Currency} | {OtherPlayer}";
            }
        }
        #endregion

        #region Commands
        #region /ub bank
        [Summary("Refreshes your bank balances with /bank command.")]
        [Usage("/ub bank")]
        [Example("/ub bank", "Refreshes your bank balances and updates the UI")]
        [CommandPattern("bank", @"")]
        public void DoBank(string command, Match args) {
            WriteToChat($"Refreshing bank balances");
            GetBankBalances();
        }
        #endregion

        #region /ub bankparse
        [Summary("Parses bank output text manually.")]
        [Usage("/ub bankparse <bank output text>")]
        [Example("/ub bankparse [BANK] Your balances are: [BANK] Pyreals: 8,880,268,796", "Parses the provided bank output")]
        [CommandPattern("bankparse", @"^(?<BankOutput>.+)$")]
        public void DoBankParse(string command, Match args) {
            var bankOutput = args.Groups["BankOutput"].Value;
            ParseBankOutput(bankOutput);
            WriteToChat("Bank data parsed and updated");
        }
        #endregion
        #endregion

        public BankBalances(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            if (UB.WorldName != "InfiniteLeaftide" && !UB.Plugin.ForceLeaftideFeatures.Value) return;
            base.Init();

            try {
                // Create bank data directory following your pattern
                Directory.CreateDirectory(Path.Combine(Util.GetCharacterDirectory(), "bankdata"));

                Logger.Debug("BankBalances tool initializing...");

                // Wait for LeaftideView to be ready
                if (UB.LeaftideView?.view == null) {
                    Logger.Debug("LeaftideView not ready, waiting...");
                    var initTimer = new Timer();
                    initTimer.Interval = 1000;
                    initTimer.Tick += (s, e) => {
                        if (UB.LeaftideView?.view != null) {
                            initTimer.Stop();
                            initTimer.Dispose();
                            if (!isUIInitialized) {
                                InitializeUI();
                            }
                        }
                    };
                    initTimer.Start();
                    return;
                }
                //InitializeAttributeData();
                if (!isUIInitialized) {
                    InitializeUI();
                }
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR: BankBalances Init failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }


        private void BankRefreshButton_Hit(object sender, EventArgs e) {
            try {
                Logger.Debug("Bank refresh button clicked!");
                GetBankBalances();
            }
            catch (Exception ex) {
                Logger.Debug($"Bank refresh error: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void ParseBankDataButton_Hit(object sender, EventArgs e) {
            try {
                var input = UIBankDataInput?.Text;
                if (!string.IsNullOrWhiteSpace(input)) {
                    ParseBankOutput(input);
                    UIBankDataInput.Text = "";
                    WriteToChat("Bank data parsed successfully");
                }
            }
            catch (Exception ex) {
                Logger.Debug($"Parse bank data error: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void CopyDiscordFormat_Hit(object sender, EventArgs e) {
            try {
                var discordFormat = FormatBankDataForDiscord();
                CopyToClipboard(discordFormat);
                WriteToChat("Bank data copied to clipboard (Discord format)");
            }
            catch (Exception ex) {
                Logger.Debug($"Copy Discord format error: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void CopyIngameFormat_Hit(object sender, EventArgs e) {
            try {
                var ingameFormat = FormatBankDataForIngame();
                CopyToClipboard(ingameFormat);
                WriteToChat("Bank data copied to clipboard (In-game format)");
            }
            catch (Exception ex) {
                Logger.Debug($"Copy In-game format error: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private string FormatBankDataForDiscord() {
            var lastUpdatedStr = currentBankData.LastUpdated == DateTime.MinValue ? "Never" : currentBankData.LastUpdated.ToString("MM/dd/yyyy HH:mm");

            return $"```\n" +
                   $"💰 Bank Balances - {UB.Core.CharacterFilter.Name}\n" +
                   $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                   $"Pyreals:              {currentBankData.Pyreals:N0}\n" +
                   $"Luminance:            {currentBankData.Luminance:N0}\n" +
                   $"Legendary Keys:       {currentBankData.LegendaryKeys:N0}\n" +
                   $"Mythical Keys:        {currentBankData.MythicalKeys:N0}\n" +
                   $"Enlightened Coins:    {currentBankData.EnlightenedCoins:N0}\n" +
                   $"Weakly Enl. Coins:    {currentBankData.WeaklyEnlightenedCoins:N0}\n" +
                   $"━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━\n" +
                   $"Last Updated: {lastUpdatedStr}\n" +
                   $"```";
        }

        private string FormatBankDataForIngame() {
            var lastUpdatedStr = currentBankData.LastUpdated == DateTime.MinValue ? "Never" : currentBankData.LastUpdated.ToString("MM/dd HH:mm");

            return $"Bank Balances - {UB.Core.CharacterFilter.Name} | " +
                   $"P: {currentBankData.Pyreals:N0} | " +
                   $"L: {currentBankData.Luminance:N0} | " +
                   $"LK: {currentBankData.LegendaryKeys} | " +
                   $"MK: {currentBankData.MythicalKeys} | " +
                   $"Coins: {currentBankData.EnlightenedCoins} | " +
                   $"W Coins: {currentBankData.WeaklyEnlightenedCoins} | " +
                   $"Updated: {lastUpdatedStr}";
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

        private void InitializeBankTransferUI() {
            try {
                // Debug: Check if controls are found
                Logger.Debug($"Bank Transfer Debug: Amount={UIBankTransferAmount != null}, Item={UIBankTransferItem != null}, Target={UIBankTransferTarget != null}, Button={UIBankTransferButton != null}, Status={UIBankTransferStatus != null}");

                // Populate the item dropdown
                if (UIBankTransferItem != null) {
                    try {
                        UIBankTransferItem.Clear();
                        UIBankTransferItem.AddItem("Pyreals", null);
                        UIBankTransferItem.AddItem("Luminance", null);
                        UIBankTransferItem.AddItem("Legendary Keys", null);
                        UIBankTransferItem.AddItem("Mythical Keys", null);
                        UIBankTransferItem.AddItem("Enlightened Coins", null);
                        UIBankTransferItem.AddItem("Weakly Enlightened Coins", null);

                        // Try setting some properties that might help
                        UIBankTransferItem.Current = 0; // Default to Pyreals

                        Logger.Debug($"Bank Transfer: Successfully populated dropdown with {UIBankTransferItem.Count} items");
                    }
                    catch (Exception dropdownEx) {
                        Logger.Debug($"ERROR: Failed to populate dropdown: {dropdownEx.Message}");
                        Logger.LogException(dropdownEx);
                    }
                }
                else {
                    Logger.Debug("ERROR: UIBankTransferItem is null - control not found in XML");
                }

                // Set up bank transfer button handler
                if (UIBankTransferButton != null) {
                    //UIBankTransferButton.Hit += (s, e) => ExecuteBankTransfer();
                    Logger.Debug("Bank Transfer: Button handler set up");
                }
                else {
                    Logger.Debug("ERROR: UIBankTransferButton is null");
                }

                // Set initial status
                if (UIBankTransferStatus != null) {
                    UIBankTransferStatus.Text = "Ready to transfer";
                }
                else {
                    Logger.Debug("ERROR: UIBankTransferStatus is null");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"ERROR: InitializeBankTransferUI failed: {ex.Message}");
            }
        }

        private void ExecuteBankTransfer() {
            try {
                // Validate inputs
                if (UIBankTransferAmount == null || UIBankTransferItem == null || UIBankTransferTarget == null) {
                    UpdateBankTransferStatus("Error: UI controls not initialized", true);
                    return;
                }

                var amountText = UIBankTransferAmount.Text?.Trim();
                var targetText = UIBankTransferTarget.Text?.Trim();

                if (string.IsNullOrEmpty(amountText)) {
                    UpdateBankTransferStatus("Error: Please enter an amount", true);
                    return;
                }

                if (string.IsNullOrEmpty(targetText)) {
                    UpdateBankTransferStatus("Error: Please enter a target character name", true);
                    return;
                }

                long amount = ParseBankAmount(amountText);
                if (amount <= 0) {
                    UpdateBankTransferStatus("Error: Please enter a valid positive number (supports k/m/b/t)", true);
                    return;
                }

                // Get selected item by index since we're using null values
                var selectedIndex = UIBankTransferItem.Current;
                var selectedItem = (BankTransferItem)selectedIndex;

                // Build the command
                string command = BuildBankTransferCommand(selectedItem, amount, targetText);

                if (string.IsNullOrEmpty(command)) {
                    UpdateBankTransferStatus("Error: Invalid transfer type", true);
                    return;
                }

                // Execute the command
                UB.Core.Actions.InvokeChatParser(command);

                // Update status
                string itemName = GetItemDisplayName(selectedItem);
                UpdateBankTransferStatus($"Sent {amount:N0} {itemName} to {targetText}", false);

                // Clear the amount field for next transfer
                UIBankTransferAmount.Text = "";

                Logger.Debug($"Bank Transfer: {amount:N0} {itemName} to {targetText}");

            }
            catch (Exception ex) {
                Logger.LogException(ex);
                UpdateBankTransferStatus($"Error: {ex.Message}", true);
            }
        }

        private string BuildBankTransferCommand(BankTransferItem item, long amount, string targetName) {
            string command = "/b t ";

            switch (item) {
                case BankTransferItem.Pyreals:
                    command += "p";
                    break;
                case BankTransferItem.Luminance:
                    command += "l";
                    break;
                case BankTransferItem.LegendaryKeys:
                    command += "k";
                    break;
                case BankTransferItem.MythicalKeys:
                    command += "mk";
                    break;
                case BankTransferItem.EnlightenedCoins:
                    command += "e";
                    break;
                case BankTransferItem.WeaklyEnlightenedCoins:
                    command += "we";
                    break;
                default:
                    return null;
            }

            command += $" {amount} \"{targetName}\"";
            return command;
        }

        private string GetItemDisplayName(BankTransferItem item) {
            switch (item) {
                case BankTransferItem.Pyreals: return "Pyreals";
                case BankTransferItem.Luminance: return "Luminance";
                case BankTransferItem.LegendaryKeys: return "Legendary Keys";
                case BankTransferItem.MythicalKeys: return "Mythical Keys";
                case BankTransferItem.EnlightenedCoins: return "Enlightened Coins";
                case BankTransferItem.WeaklyEnlightenedCoins: return "Weakly Enlightened Coins";
                default: return "Unknown";
            }
        }

        private void UpdateBankTransferStatus(string message, bool isError) {
            try {
                if (UIBankTransferStatus != null) {
                    UIBankTransferStatus.Text = message;
                }

                if (isError) {
                    WriteToChat($"Bank Transfer Error: {message}");
                }

                // Clear status after a few seconds
                System.Threading.Timer clearTimer = null;
                clearTimer = new System.Threading.Timer(_ => {
                    try {
                        if (UIBankTransferStatus != null) {
                            UIBankTransferStatus.Text = "Ready to transfer";
                        }
                        clearTimer?.Dispose();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                }, null, 5000, System.Threading.Timeout.Infinite);

            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void InitializeUI() {
            try {
                // Prevent multiple initializations
                if (isUIInitialized) {
                    Logger.Debug("BankBalances UI already initialized, skipping");
                    return;
                }

                var leaftideView = UB.LeaftideView?.view;
                if (leaftideView == null) {
                    Logger.Debug("ERROR: LeaftideView not available for BankBalances UI initialization");
                    return;
                }

                Logger.Debug("Initializing BankBalances UI controls...");

                // Try to get Bank controls with error handling for each one
                try { UIBankListRefresh = (HudButton)leaftideView["BankListRefresh"]; } catch { }
                try { UIBankListRefreshLoading = (HudStaticText)leaftideView["BankListRefreshLoading"]; } catch { }
                try { UIBankDataInput = (HudTextBox)leaftideView["BankDataInput"]; } catch { }
                try { UIParseBankDataButton = (HudButton)leaftideView["ParseBankDataButton"]; } catch { }

                // Balance display controls
                // Balance display controls
                try { UIBankPyrealValue = (HudStaticText)leaftideView["BankPyrealValue"]; } catch { }
                try { UIBankLuminanceValue = (HudStaticText)leaftideView["BankLuminanceValue"]; } catch { }
                try { UIBankLegendaryKeysValue = (HudStaticText)leaftideView["BankLegendaryKeysValue"]; } catch { }
                try { UIBankMythicalKeysValue = (HudStaticText)leaftideView["BankMythicalKeysValue"]; } catch { }
                try { UIBankEnlightenedCoinsValue = (HudStaticText)leaftideView["BankEnlightenedCoinsValue"]; } catch { }
                try { UIBankWeaklyEnlightenedCoinsValue = (HudStaticText)leaftideView["BankWeaklyEnlightenedCoinsValue"]; } catch { }
                try { UIBankLastUpdated = (HudStaticText)leaftideView["BankLastUpdated"]; } catch { }

                // Copy buttons
                try { UICopyDiscordButton = (HudButton)leaftideView["CopyDiscordButton"]; } catch { }
                try { UICopyIngameButton = (HudButton)leaftideView["CopyIngameButton"]; } catch { }

                // Transaction Tab Controls (with error handling)
                try { UITransactionsList = (HudList)leaftideView["TransactionsList"]; } catch { }
                try { UITransactionSearch = (HudTextBox)leaftideView["TransactionSearch"]; } catch { }
                try { UITransactionSearchButton = (HudButton)leaftideView["TransactionSearchButton"]; } catch { }
                try { UIRefreshTransactionsButton = (HudButton)leaftideView["RefreshTransactionsButton"]; } catch { }
                try { UIClearTransactionLog = (HudButton)leaftideView["ClearTransactionLog"]; } catch { }
                try { UIExportTransactionLog = (HudButton)leaftideView["ExportTransactionLog"]; } catch { }
                try { UITransactionTypeFilter = (HudCombo)leaftideView["TransactionTypeFilter"]; } catch { }
                try { UITransactionCurrencyFilter = (HudCombo)leaftideView["TransactionCurrencyFilter"]; } catch { }
                try { UITransactionCount = (HudStaticText)leaftideView["TransactionCount"]; } catch { }

                // Bank Transfer UI controls
                try { UIBankTransferAmount = (HudTextBox)leaftideView["BankTransferAmount"]; } catch { }
                try { UIBankTransferItem = (HudCombo)leaftideView["BankTransferItem"]; } catch { }
                try { UIBankTransferTarget = (HudTextBox)leaftideView["BankTransferTarget"]; } catch { }
                try { UIBankTransferButton = (HudButton)leaftideView["BankTransferButton"]; } catch { }
                try { UIBankTransferStatus = (HudStaticText)leaftideView["BankTransferStatus"]; } catch { }

                Logger.Debug($"Bank controls found: Refresh={UIBankListRefresh != null}, Parse={UIParseBankDataButton != null}");
                Logger.Debug($"Transaction controls found: List={UITransactionsList != null}, Search={UITransactionSearch != null}");

                // Set up Bank tab event handlers with null checks
                if (UIBankListRefresh != null) {
                    try {
                        UIBankListRefresh.Hit += BankRefreshButton_Hit;
                        Logger.Debug("BankListRefresh event handler attached");
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Failed to attach BankListRefresh handler: {ex.Message}");
                    }
                }
                else {
                    Logger.Debug("ERROR: UIBankListRefresh is null");
                }

                if (UIParseBankDataButton != null) {
                    try {
                        UIParseBankDataButton.Hit += ParseBankDataButton_Hit;
                        Logger.Debug("ParseBankDataButton event handler attached");
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Failed to attach ParseBankDataButton handler: {ex.Message}");
                    }
                }
                else {
                    Logger.Debug("ERROR: UIParseBankDataButton is null");
                }

                // Set up Transaction tab event handlers with null checks
                if (UITransactionSearchButton != null) {
                    UITransactionSearchButton.Hit += (s, e) => FilterTransactions();
                }

                if (UIRefreshTransactionsButton != null) {
                    UIRefreshTransactionsButton.Hit += (s, e) => {
                        LoadTransactionHistory();
                        FilterTransactions();
                        WriteToChat("Transaction history refreshed from disk");
                    };
                    Logger.Debug("RefreshTransactionsButton event handler attached");
                }
                else {
                    Logger.Debug("ERROR: UIRefreshTransactionsButton is null - button not found in XML");
                }

                if (UIClearTransactionLog != null) {
                    UIClearTransactionLog.Hit += (s, e) => {
                        ClearTransactionHistory();
                        FilterTransactions();
                        WriteToChat("Transaction history cleared");
                    };
                }

                if (UITransactionCurrencyFilter != null) {
                    UITransactionCurrencyFilter.Change += (s, e) => FilterTransactions();
                }

                // Set up copy button event handlers
                if (UICopyDiscordButton != null) {
                    UICopyDiscordButton.Hit += CopyDiscordFormat_Hit;
                }

                if (UICopyIngameButton != null) {
                    UICopyIngameButton.Hit += CopyIngameFormat_Hit;
                }

                if (UIExportTransactionLog != null) {
                    UIExportTransactionLog.Hit += (s, e) => ExportTransactionHistory();
                }

                if (UITransactionTypeFilter != null) {
                    UITransactionTypeFilter.Change += (s, e) => FilterTransactions();
                }

                if (UITransactionCurrencyFilter != null) {
                    UITransactionCurrencyFilter.Change += (s, e) => FilterTransactions();
                }

                // Initialize filter dropdowns
                InitializeFilterDropdowns();

                // Set up view change handlers
                if (UB.LeaftideView?.view != null) {
                    UB.LeaftideView.view.VisibleChanged += LeaftideView_VisibleChanged;
                }

                bankRedrawTimer.Tick += BankRedrawTimer_Tick;
                bankRedrawTimer.Interval = 1000;

                //UB.Core.CommandLineText += Core_CommandLineText;
                // Only subscribe to ChatBoxMessage once to prevent duplicate transaction logging
                if (!isChatBoxMessageSubscribed) {
                    UB.Core.ChatBoxMessage += Current_ChatBoxMessage;
                    isChatBoxMessageSubscribed = true;
                    Logger.Debug("BankBalances: Subscribed to ChatBoxMessage for transaction logging");
                }

                Logger.Debug("BankBalances UI initialized successfully!");

                // Load saved data and display
                LoadBankData();
                LoadTransactionHistory();
                UpdateBankDisplay();
                FilterTransactions();
                // Initialize bank transfer UI
                Logger.Debug("XP Calculator: About to initialize bank transfer UI...");
                InitializeBankTransferUI();
                Logger.Debug("XP Calculator: Bank transfer UI initialization complete");

                // Mark as initialized to prevent duplicate initializations
                isUIInitialized = true;
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR: BankBalances UI Init failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void UpdateBankDisplay() {
            try {
                //Logger.Debug($"UpdateBankDisplay called - UI visible: {UB.LeaftideView?.view?.Visible}");
                //Logger.Debug($"Current bank data: P={currentBankData.Pyreals:N0}, L={currentBankData.Luminance:N0}, Updated={currentBankData.LastUpdated}");

                // Check if all UI controls are available
                if (UIBankPyrealValue == null) {
                    Logger.Debug("UIBankPyrealValue is null, skipping display update");
                    return;
                }
                if (UIBankLuminanceValue == null) {
                    Logger.Debug("UIBankLuminanceValue is null, skipping display update");
                    return;
                }
                if (UIBankLegendaryKeysValue == null) {
                    Logger.Debug("UIBankLegendaryKeysValue is null, skipping display update");
                    return;
                }
                if (UIBankMythicalKeysValue == null) {
                    Logger.Debug("UIBankMythicalKeysValue is null, skipping display update");
                    return;
                }
                if (UIBankEnlightenedCoinsValue == null) {
                    Logger.Debug("UIBankEnlightenedCoinsValue is null, skipping display update");
                    return;
                }
                if (UIBankWeaklyEnlightenedCoinsValue == null) {
                    Logger.Debug("UIBankWeaklyEnlightenedCoinsValue is null, skipping display update");
                    return;
                }
                if (UIBankLastUpdated == null) {
                    Logger.Debug("UIBankLastUpdated is null, skipping display update");
                    return;
                }

                //Logger.Debug("All UI controls available, updating display...");

                UIBankPyrealValue.Text = currentBankData.Pyreals.ToString("N0");
                UIBankLuminanceValue.Text = currentBankData.Luminance.ToString("N0");
                UIBankLegendaryKeysValue.Text = currentBankData.LegendaryKeys.ToString("N0");
                UIBankMythicalKeysValue.Text = currentBankData.MythicalKeys.ToString("N0");
                UIBankEnlightenedCoinsValue.Text = currentBankData.EnlightenedCoins.ToString("N0");
                UIBankWeaklyEnlightenedCoinsValue.Text = currentBankData.WeaklyEnlightenedCoins.ToString("N0");
                UIBankLastUpdated.Text = $"Last Updated: {currentBankData.LastUpdated:MM/dd/yyyy HH:mm}";

                //Logger.Debug("Bank display updated successfully");
                //Logger.Debug($"UI now shows: P={UIBankPyrealValue.Text}, L={UIBankLuminanceValue.Text}");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"ERROR updating bank display: {ex.Message}");
            }
        }

        private void ParseBankLine(string line) {
            try {
                //Logger.Debug($"Parsing bank line: {line}");

                if (line.Contains("Weakly Enlightened Coins:")) {
                    currentBankData.WeaklyEnlightenedCoins = (int)ParseCurrencyValue(line, "Weakly Enlightened Coins:");
                    //Logger.Debug($"Updated Weakly Enlightened Coins: {currentBankData.WeaklyEnlightenedCoins}");
                }
                else if (line.Contains("Enlightened Coins:")) {
                    currentBankData.EnlightenedCoins = (int)ParseCurrencyValue(line, "Enlightened Coins:");
                    //Logger.Debug($"Updated Enlightened Coins: {currentBankData.EnlightenedCoins}");
                }
                else if (line.Contains("Mythical Keys:")) {
                    currentBankData.MythicalKeys = (int)ParseCurrencyValue(line, "Mythical Keys:");
                    //Logger.Debug($"Updated Mythical Keys: {currentBankData.MythicalKeys}");
                }
                else if (line.Contains("Legendary Keys:")) {
                    currentBankData.LegendaryKeys = (int)ParseCurrencyValue(line, "Legendary Keys:");
                    //Logger.Debug($"Updated Legendary Keys: {currentBankData.LegendaryKeys}");
                }
                else if (line.Contains("Luminance:")) {
                    currentBankData.Luminance = ParseCurrencyValue(line, "Luminance:");
                    //Logger.Debug($"Updated Luminance: {currentBankData.Luminance:N0}");
                }
                else if (line.Contains("Pyreals:")) {
                    currentBankData.Pyreals = ParseCurrencyValue(line, "Pyreals:");
                    //Logger.Debug($"Updated Pyreals: {currentBankData.Pyreals:N0}");
                }

                // Update UI immediately after each parse if UI is available
                if (UB.LeaftideView?.view?.Visible == true) {
                    UpdateBankDisplay();
                }

            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"ERROR parsing bank line: {ex.Message}");
            }
        }

        private void ParseBankOutput(string bankOutput) {
            try {
                var lines = bankOutput.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var line in lines) {
                    var cleanLine = line.Trim();
                    if (IsBankBalanceLine(cleanLine)) {
                        ParseBankLine(cleanLine);
                    }
                }

                currentBankData.LastUpdated = DateTime.Now;
                SaveBankData();
                UpdateBankDisplay();

                Logger.Debug($"Bank data updated: {currentBankData.ToString()}");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"ERROR parsing bank output: {ex.Message}");
            }
        }

        private long ParseCurrencyValue(string line, string currencyName) {
            try {
                // Find the currency name and extract the value after it
                var index = line.IndexOf(currencyName);
                if (index == -1) return 0;

                var valueStr = line.Substring(index + currencyName.Length).Trim();

                // Remove commas and extract just the number
                valueStr = valueStr.Replace(",", "");

                // Use regex to extract the number (handles any trailing text)
                var match = Regex.Match(valueStr, @"^(\d+)");
                if (match.Success) {
                    return long.TryParse(match.Groups[1].Value, out var value) ? value : 0;
                }

                Logger.Debug($"Could not parse value from: '{valueStr}' in line: '{line}'");
                return 0;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return 0;
            }
        }

        // Helper to parse bank amount with suffixes (k, m, b, t)
        public static long ParseBankAmount(string input) {
            if (string.IsNullOrWhiteSpace(input)) return 0;
            input = input.Trim().ToLower();
            var match = Regex.Match(input, @"^([\d,.]+)([kmbt]?)$");
            if (!match.Success) return 0;
            string numberPart = match.Groups[1].Value.Replace(",", "");
            string suffix = match.Groups[2].Value;
            if (!double.TryParse(numberPart, out double value)) return 0;
            switch (suffix) {
                case "k": value *= 1_000; break;
                case "m": value *= 1_000_000; break;
                case "b": value *= 1_000_000_000; break;
                case "t": value *= 1_000_000_000_000; break;
            }
            return (long)value;
        }

        //private void Core_CommandLineText(object sender, ChatParserInterceptEventArgs e) {
        //    try {
        //        // Intercept /b t <type> <amount> <target> (optionally quoted target)
        //        var match = Regex.Match(e.Text, @"^/b +t +([a-z]+) +([\d,.]+[kmbt]?) +(.+)$", RegexOptions.IgnoreCase);
        //        if (match.Success) {
        //            string type = match.Groups[1].Value;
        //            string amountRaw = match.Groups[2].Value;
        //            string target = match.Groups[3].Value;
        //            long amount = ParseBankAmount(amountRaw);
        //            if (amount > 0) {
        //                string newCmd = $"/b t {type} {amount} {target}";
        //                UB.Core.Actions.InvokeChatParser(newCmd);
        //                e.Eat = true;
        //                Logger.Debug($"Rewrote and invoked bank transfer command: {newCmd}");
        //            }
        //        }
        //    }
        //    catch (Exception ex) { Logger.LogException(ex); }
        //}

        // In CharacterFilter_LoginComplete or early init methods
        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            try {
                UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;

                // Add random stagger to prevent login spikes (2-8 second range)
                int baseDelay = 2000; // 2 second base delay
                int randomStagger = new Random().Next(0, 6001); // 0-6 seconds additional
                int totalDelay = baseDelay + randomStagger;
                
                System.Threading.Timer delayTimer = null;
                delayTimer = new System.Threading.Timer(_ => {
                    try {
                        GetBankBalances();
                        delayTimer?.Dispose();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                }, null, totalDelay, System.Threading.Timeout.Infinite);
            }
            catch (Exception ex) {
                // Don't log here - might cause the same issue
            }
        }

        private bool GettingBankData = false;
        private bool GotFirstBankLine = false;

        public void GetBankBalances() {
            Logger.Debug("GetBankBalances called");

            if (GettingBankData) {
                LogError("GetBankBalances called while it was already running");
                return;
            }

            GettingBankData = true;
            GotFirstBankLine = false;
            UB.Core.RenderFrame += Core_RenderFrame;
            lastHeartbeat = DateTime.UtcNow;

            if (UIBankListRefresh != null && UIBankListRefreshLoading != null) {
                UIBankListRefresh.Visible = false;
                UIBankListRefreshLoading.Visible = true;
            }

            try {
                //Logger.Debug("Calling /bank command");
                UB.Core.Actions.InvokeChatParser("/b");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"ERROR calling /b: {ex.Message}");
            }
        }

        public void Current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                if (e.Text.Contains("[BANK] Your balances are:")) {
                    GotFirstBankLine = true;
                    lastHeartbeat = DateTime.UtcNow;
                    //Logger.Debug("Found bank header");
                    if (GettingBankData) {
                        e.Eat = true;
                    }
                    return;
                }

                // Parse individual bank balance lines
                if (IsBankBalanceLine(e.Text)) {
                    if (GettingBankData) {
                        ParseBankLine(e.Text.Trim());
                        lastHeartbeat = DateTime.UtcNow;
                        e.Eat = true;
                    }
                    return;
                }

                // Check for bank transactions - but don't eat the message
                if (IsTransactionLine(e.Text)) {
                    ParseTransactionLine(e.Text.Trim());
                    // Don't eat transaction messages - let them display normally
                    // e.Eat = true;  // <-- Removed this line
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private bool IsBankBalanceLine(string text) {
            var trimmed = text.Trim();
            if (string.IsNullOrWhiteSpace(trimmed)) return false;

            // Match lines that contain bank currency information
            return trimmed.Contains("[BANK]") &&
                   (trimmed.Contains("Pyreals:") ||
                    trimmed.Contains("Luminance:") ||
                    trimmed.Contains("Legendary Keys:") ||
                    trimmed.Contains("Mythical Keys:") ||
                    trimmed.Contains("Enlightened Coins:") ||
                    trimmed.Contains("Weakly Enlightened Coins:"));
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            if (!GettingBankData) {
                UB.Core.RenderFrame -= Core_RenderFrame;
                return;
            }

            if (GotFirstBankLine) {
                if (DateTime.UtcNow - lastHeartbeat > TimeSpan.FromSeconds(2)) {
                    GettingBankData = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;

                    if (UIBankListRefresh != null && UIBankListRefreshLoading != null) {
                        UIBankListRefresh.Visible = true;
                        UIBankListRefreshLoading.Visible = false;
                    }

                    // Update timestamp and save data
                    currentBankData.LastUpdated = DateTime.Now;
                    SaveBankData();
                    UpdateBankDisplay();

                    Logger.Debug($"Bank data updated: {currentBankData.ToString()}");
                }
            }
            else {
                if (DateTime.UtcNow - lastHeartbeat > TimeSpan.FromSeconds(15)) {
                    LogError("Timeout (15s) getting bank data");
                    GettingBankData = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;

                    if (UIBankListRefresh != null && UIBankListRefreshLoading != null) {
                        UIBankListRefresh.Visible = true;
                        UIBankListRefreshLoading.Visible = false;
                    }
                }
            }
        }

        private void BankRedrawTimer_Tick(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView?.view?.Visible == true) {
                    UpdateBankDisplay();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private bool isSubscribedToEvents = false;
        private bool isChatBoxMessageSubscribed = false;
        private bool isUIInitialized = false;

        private void LeaftideView_VisibleChanged(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView.view.Visible) {
                    //Logger.Debug("BankBalances UI opened - refreshing data");

                    // Chat events are always subscribed, just mark UI as active
                    isSubscribedToEvents = true;
                    //Logger.Debug("UI opened - chat events active");

                    LoadTransactionHistory();

                    // If we don't have current bank data or it's old, refresh it
                    if (currentBankData.LastUpdated == DateTime.MinValue ||
                        currentBankData.Pyreals == 0 ||
                        currentBankData.LastUpdated < DateTime.Now.AddMinutes(-1)) {
                        //Logger.Debug("No current bank data or data is stale - auto-refreshing");
                        GetBankBalances();
                    }
                    else {
                        //Logger.Debug($"Using current bank data from {currentBankData.LastUpdated}");
                        UpdateBankDisplay();
                    }

                    FilterTransactions();

                    // Start timer for periodic bank updates
                    bankRedrawTimer.Start();
                }
                else {
                    Logger.Debug("BankBalances UI closed");

                    // Keep chat events subscribed for transactions, just mark UI as inactive
                    isSubscribedToEvents = false;
                    Logger.Debug("UI closed - chat events remain active for transactions");

                    bankRedrawTimer.Stop();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Error in LeaftideView_VisibleChanged: {ex.Message}");
            }
        }

        #region Data Persistence
        private string GetDataPath() {
            try {
                var directory = Path.Combine(Util.GetCharacterDirectory(), "bankdata");
                if (!Directory.Exists(directory)) {
                    Directory.CreateDirectory(directory);
                }
                return Path.Combine(directory, "bankbalances.json");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return Path.Combine(Util.GetCharacterDirectory(), "bankbalances.json");
            }
        }

        private void SaveBankData() {
            try {
                var json = JsonConvert.SerializeObject(currentBankData, Formatting.Indented);
                File.WriteAllText(GetDataPath(), json);
                Logger.Debug("Bank data saved to disk");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"SaveBankData error: {ex.Message} - data not saved");
            }
        }

        private void LoadBankData() {
            try {
                var dataPath = GetDataPath();
                if (File.Exists(dataPath)) {
                    var json = File.ReadAllText(dataPath);

                    // Try to deserialize, but don't crash if it fails
                    try {
                        currentBankData = JsonConvert.DeserializeObject<BankData>(json) ?? new BankData();
                        Logger.Debug("Bank data loaded from disk successfully");
                    }
                    catch (Exception jsonEx) {
                        Logger.Debug($"JSON deserialization failed: {jsonEx.Message}");
                        Logger.Debug("Using default bank data instead");
                        currentBankData = new BankData();
                    }
                }
                else {
                    Logger.Debug("No saved bank data found, using defaults");
                    currentBankData = new BankData();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"LoadBankData error: {ex.Message}");
                currentBankData = new BankData();
            }
        }
        #endregion


        private bool IsTransactionLine(string text) {
            var trimmed = text.Trim();
            if (string.IsNullOrWhiteSpace(trimmed)) return false;
            return trimmed.Contains("Transferred ") || trimmed.Contains("Received ");
        }

        private bool ParseTransactionLine(string line) {
            try {
                // Only parse direct transaction messages, not tells or other chat
                if (line.Contains("<Tell:") || line.Contains("[Allegiance]") || line.Contains("[Fellowship]") || line.Contains("[General]")) {
                    return false;
                }

                // Pattern: "Transferred X Y to Z" or "Received X Y from Z" - must start with these words
                var transferPattern = @"^Transferred (\d{1,3}(?:,\d{3})*) ([^']+?) to ([^-]+?)(?:\s*---.*)?$";
                var receivePattern = @"^Received (\d{1,3}(?:,\d{3})*) ([^']+?) from ([^-]+?)(?:\s*---.*)?$";

                var transferMatch = Regex.Match(line.Trim(), transferPattern);
                var receiveMatch = Regex.Match(line.Trim(), receivePattern);

                BankTransaction transaction = null;

                if (transferMatch.Success) {
                    transaction = new BankTransaction {
                        Timestamp = DateTime.Now,
                        Type = "Sent",
                        Amount = long.Parse(transferMatch.Groups[1].Value.Replace(",", "")),
                        Currency = transferMatch.Groups[2].Value.Trim(),
                        OtherPlayer = transferMatch.Groups[3].Value.Trim(),
                        Description = line
                    };
                }
                else if (receiveMatch.Success) {
                    transaction = new BankTransaction {
                        Timestamp = DateTime.Now,
                        Type = "Received",
                        Amount = long.Parse(receiveMatch.Groups[1].Value.Replace(",", "")),
                        Currency = receiveMatch.Groups[2].Value.Trim(),
                        OtherPlayer = receiveMatch.Groups[3].Value.Trim(),
                        Description = line
                    };
                }

                if (transaction != null) {
                    transactionHistory.Add(transaction);

                    // Maintain max history size (1000)
                    if (transactionHistory.Count > 1000) {
                        transactionHistory.RemoveAt(0);
                    }

                    SaveTransactionHistory();

                    // Force UI update
                    try {
                        FilterTransactions();
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Error updating UI after transaction: {ex.Message}");
                    }

                    Logger.Debug($"Bank transaction logged: {transaction.Type} {transaction.Amount} {transaction.Currency} {(transaction.Type == "Sent" ? "to" : "from")} {transaction.OtherPlayer}");
                    return true;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }

            return false;
        }

        private void ClearTransactionHistory() {
            try {
                transactionHistory.Clear();
                SaveTransactionHistory();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private string GetTransactionLogPath() {
            try {
                var directory = Path.Combine(Util.GetCharacterDirectory(), "bankdata");
                if (!Directory.Exists(directory)) {
                    Directory.CreateDirectory(directory);
                }
                return Path.Combine(directory, "transactions.json");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return Path.Combine(Util.GetCharacterDirectory(), "transactions.json");
            }
        }

        private void SaveTransactionHistory() {
            try {
                var logPath = GetTransactionLogPath();
                var json = JsonConvert.SerializeObject(transactionHistory, Formatting.Indented);
                File.WriteAllText(logPath, json);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private string FormatLargeNumber(long number) {
            if (number >= 1000000000000) // Trillion
                return $"{number / 1000000000000.0:F1}T";
            else if (number >= 1000000000) // Billion
                return $"{number / 1000000000.0:F1}B";
            else if (number >= 1000000) // Million
                return $"{number / 1000000.0:F1}M";
            else if (number >= 1000) // Thousand
                return $"{number / 1000.0:F1}K";
            else
                return number.ToString();
        }

        private void LoadTransactionHistory() {
            try {
                var logPath = GetTransactionLogPath();
                transactionHistory.Clear();

                if (!File.Exists(logPath)) return;

                // Try loading as JSON first
                try {
                    var json = File.ReadAllText(logPath);
                    if (json.TrimStart().StartsWith("[")) {
                        // It's JSON format
                        transactionHistory = JsonConvert.DeserializeObject<List<BankTransaction>>(json) ?? new List<BankTransaction>();
                    }
                    else {
                        // It's old pipe-delimited format, convert it
                        LoadLegacyTransactionFormat(logPath);
                        // Save in new JSON format
                        SaveTransactionHistory();
                    }
                }
                catch (Newtonsoft.Json.JsonException) {
                    // If JSON fails, try loading as legacy format
                    LoadLegacyTransactionFormat(logPath);
                    // Save in new JSON format
                    SaveTransactionHistory();
                }

                // Maintain max history size
                if (transactionHistory.Count > 1000) {
                    transactionHistory = transactionHistory.OrderBy(t => t.Timestamp).Skip(transactionHistory.Count - 1000).ToList();
                    SaveTransactionHistory(); // Save the trimmed list
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                transactionHistory = new List<BankTransaction>();
            }
        }

        private void LoadLegacyTransactionFormat(string logPath) {
            try {
                var lines = File.ReadAllLines(logPath);
                foreach (var line in lines) {
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;

                    var parts = line.Split('|');
                    if (parts.Length >= 6) {
                        var transaction = new BankTransaction {
                            Timestamp = DateTime.TryParse(parts[0], out var timestamp) ? timestamp : DateTime.Now,
                            Type = parts[1],
                            Amount = long.TryParse(parts[2], out var amount) ? amount : 0,
                            Currency = parts[3],
                            OtherPlayer = parts[4].Trim(),
                            Description = parts[5]
                        };
                        transactionHistory.Add(transaction);
                    }
                }
                
                // Update display after loading transactions
                FilterTransactions();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void InitializeFilterDropdowns() {
            try {
                if (UITransactionTypeFilter != null) {
                    UITransactionTypeFilter.Clear();
                    UITransactionTypeFilter.AddItem("All", "All");
                    UITransactionTypeFilter.AddItem("Sent", "Sent");
                    UITransactionTypeFilter.AddItem("Received", "Received");
                    UITransactionTypeFilter.Current = 0;
                    Logger.Debug($"Type filter initialized with {UITransactionTypeFilter.Count} items");
                }

                if (UITransactionCurrencyFilter != null) {
                    UITransactionCurrencyFilter.Clear();
                    UITransactionCurrencyFilter.AddItem("All", "All");
                    UITransactionCurrencyFilter.AddItem("Pyreals", "Pyreals");
                    UITransactionCurrencyFilter.AddItem("Luminance", "Luminance");
                    UITransactionCurrencyFilter.AddItem("Enlightened Coins", "Enlightened Coins");
                    UITransactionCurrencyFilter.AddItem("Legendary Keys", "Legendary Keys");
                    UITransactionCurrencyFilter.AddItem("Mythical Keys", "Mythical Keys");
                    UITransactionCurrencyFilter.Current = 0;
                    Logger.Debug($"Currency filter initialized with {UITransactionCurrencyFilter.Count} items");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }


        private static readonly string[] TypeFilterOptions = { "All", "Sent", "Received" };
        private static readonly string[] CurrencyFilterOptions = { "All", "Pyreal", "Luminance", "Enlightened Coin", "Legendary Key", "Mythical Key" };

        private bool CurrencyMatches(string transactionCurrency, string filterCurrency) {
            if (string.IsNullOrEmpty(transactionCurrency) || string.IsNullOrEmpty(filterCurrency)) {
                return false;
            }

            // Exact match first (case-insensitive)
            if (string.Equals(transactionCurrency, filterCurrency, StringComparison.OrdinalIgnoreCase)) {
                return true;
            }

            // Handle common plural/singular variations
            var txCurrency = transactionCurrency.ToLower().Trim();
            var filterCurr = filterCurrency.ToLower().Trim();

            // Remove trailing 's' for plural matching
            var txSingular = txCurrency.EndsWith("s") ? txCurrency.Substring(0, txCurrency.Length - 1) : txCurrency;
            var filterSingular = filterCurr.EndsWith("s") ? filterCurr.Substring(0, filterCurr.Length - 1) : filterCurr;

            // Check if base words match
            if (txSingular == filterSingular) {
                return true;
            }

            // Handle specific known variations
            var currencyMappings = new Dictionary<string, string[]> {
                { "pyreals", new[] { "pyreal", "pyreals" } },
                { "luminance", new[] { "luminance" } },
                { "enlightened coins", new[] { "enlightened coin", "enlightened coins", "e-coin", "e-coins" } },
                { "weakly enlightened coins", new[] { "weakly enlightened coin", "weakly enlightened coins", "we-coin", "we-coins" } },
                { "legendary keys", new[] { "legendary key", "legendary keys", "l-key", "l-keys" } },
                { "mythical keys", new[] { "mythical key", "mythical keys", "m-key", "m-keys" } }
            };

            // Check if the filter currency has known variations that match the transaction currency
            if (currencyMappings.ContainsKey(filterCurr)) {
                return currencyMappings[filterCurr].Any(variation =>
                    string.Equals(variation, txCurrency, StringComparison.OrdinalIgnoreCase));
            }

            // Check reverse - if transaction currency has variations that match filter
            foreach (var mapping in currencyMappings) {
                if (mapping.Value.Any(variation => string.Equals(variation, txCurrency, StringComparison.OrdinalIgnoreCase))) {
                    return mapping.Value.Any(variation => string.Equals(variation, filterCurr, StringComparison.OrdinalIgnoreCase));
                }
            }

            return false;
        }

        private void FilterTransactions() {
            try {
                Logger.Debug($"FilterTransactions called. Transaction count: {transactionHistory.Count}");

                var searchText = UITransactionSearch?.Text?.ToLower() ?? "";
                var typeFilter = "All";
                var currencyFilter = "All";

                if (UITransactionTypeFilter != null && UITransactionTypeFilter.Current >= 0 && UITransactionTypeFilter.Current < TypeFilterOptions.Length) {
                    typeFilter = TypeFilterOptions[UITransactionTypeFilter.Current];
                }

                if (UITransactionCurrencyFilter != null && UITransactionCurrencyFilter.Current >= 0 && UITransactionCurrencyFilter.Current < CurrencyFilterOptions.Length) {
                    currencyFilter = CurrencyFilterOptions[UITransactionCurrencyFilter.Current];
                }

                filteredTransactions = transactionHistory.Where(t => {
                    // Search filter
                    if (!string.IsNullOrEmpty(searchText)) {
                        if (!t.OtherPlayer.ToLower().Contains(searchText) &&
                            !t.Currency.ToLower().Contains(searchText) &&
                            !t.Type.ToLower().Contains(searchText)) {
                            return false;
                        }
                    }

                    // Type filter - only filter if not "All"
                    if (typeFilter != "All" && !string.Equals(t.Type, typeFilter, StringComparison.OrdinalIgnoreCase)) {
                        return false;
                    }

                    // Currency filter - only filter if not "All" (case-insensitive, handles plurals)
                    if (currencyFilter != "All" && !CurrencyMatches(t.Currency, currencyFilter)) {
                        return false;
                    }

                    return true;
                }).ToList();

                Logger.Debug($"After filtering: {filteredTransactions.Count} transactions match criteria");
                Logger.Debug($"Filtered transactions: {filteredTransactions.Count}");
                UpdateTransactionDisplay();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"FilterTransactions error: {ex.Message}");
            }
        }

        private void UpdateTransactionDisplay() {
            try {
                if (UITransactionsList == null) {
                    Logger.Debug("UITransactionsList is null, cannot update display");
                    return;
                }

                UITransactionsList.ClearRows();

                foreach (var transaction in filteredTransactions.OrderByDescending(t => t.Timestamp).Take(500)) {
                    try {
                        var row = UITransactionsList.AddRow();

                        // Date/Time column
                        ((HudStaticText)row[0]).Text = transaction.Timestamp.ToString("MM/dd HH:mm");

                        // Type column  
                        ((HudStaticText)row[1]).Text = transaction.Type;

                        // Amount column (formatted)
                        ((HudStaticText)row[2]).Text = transaction.Amount.ToString("N0");

                        // Currency column
                        ((HudStaticText)row[3]).Text = transaction.Currency;

                        // Player column
                        ((HudStaticText)row[4]).Text = transaction.OtherPlayer;
                    }
                    catch (Exception rowEx) {
                        Logger.Debug($"Error adding transaction row: {rowEx.Message}");
                    }
                }

                if (UITransactionCount != null) {
                    UITransactionCount.Text = $"Showing {Math.Min(filteredTransactions.Count, 500)} of {filteredTransactions.Count} transactions";
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"UpdateTransactionDisplay error: {ex.Message}");
            }
        }



        private void ExportTransactionHistory() {
            try {
                var exportPath = Path.Combine(Util.GetCharacterDirectory(), "bankdata", $"transactions_export_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

                using (var writer = new StreamWriter(exportPath)) {
                    writer.WriteLine($"Bank Transaction Export for {UB.Core.CharacterFilter.Name}");
                    writer.WriteLine($"Exported: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    writer.WriteLine($"Total Transactions: {transactionHistory.Count}");
                    writer.WriteLine("");
                    writer.WriteLine("Timestamp\t\tType\t\tAmount\t\tCurrency\t\tPlayer");
                    writer.WriteLine(new string('-', 80));

                    foreach (var transaction in transactionHistory.OrderBy(t => t.Timestamp)) {
                        writer.WriteLine($"{transaction.Timestamp:yyyy-MM-dd HH:mm:ss}\t{transaction.Type}\t\t{transaction.Amount:N0}\t\t{transaction.Currency}\t\t{transaction.OtherPlayer}");
                    }
                }

                WriteToChat($"Transaction history exported to: {exportPath}");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"ERROR exporting transaction history: {ex.Message}");
            }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
                    UB.Core.RenderFrame -= Core_RenderFrame;

                    // Safe cleanup of dynamic subscriptions
                    if (isChatBoxMessageSubscribed) {
                        UB.Core.ChatBoxMessage -= Current_ChatBoxMessage;
                        isChatBoxMessageSubscribed = false;
                        Logger.Debug("BankBalances: Unsubscribed from ChatBoxMessage");
                    }
                    //UB.Core.CommandLineText -= Core_CommandLineText;

                    // Remove LeaftideView event handler
                    if (UB.LeaftideView?.view != null) {
                        UB.LeaftideView.view.VisibleChanged -= LeaftideView_VisibleChanged;
                    }

                    if (bankRedrawTimer != null) {
                        bankRedrawTimer.Stop();
                        bankRedrawTimer.Dispose();
                    }



                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}