using System;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using UtilityBelt.Lib.Salvage;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Decal.Filters;
using System.Text;

namespace UtilityBelt.Lib.Tinker {
    public class MyEventArgs : EventArgs {
        public int SalvageID { get; set; }
        public bool Success { get; set; }
        public MyEventArgs(int salvageID, bool success) {
            SalvageID = salvageID;
            Success = success;
        }
    }

    class TinkerJob {
        #region Constants
        private static class Constants {
            public const string SALVAGED_PREFIX = "Salvaged ";
            public const string SALVAGE_SUFFIX = "Salvage";
            public const string SALVAGE_SUFFIX_WITH_SPACE = "Salvage ";
            public const string USES_SUFFIX = "(100)";
            public const string FOOLPROOF_KEYWORD = "foolproof";
            public const string SUCCESS_RESULT = "success";
            public const string FAILURE_RESULT = "failure";
            public const string FOOLPROOF_SUCCESS_RESULT = "foolproof success";
            public const string WORKMANSHIP_FORMAT = "0.00";
        }
        #endregion

        #region Static Regex Patterns (Compiled Once)
        private static readonly Regex CraftSuccessRegex;
        private static readonly Regex CraftFailureRegex;
        private static readonly Regex FoolproofMessageRegex;

        static TinkerJob() {
            // Compile regex patterns once for better performance
            var options = RegexOptions.Compiled | RegexOptions.IgnoreCase;

            CraftSuccessRegex = new Regex(
                @"^(?<character>[\w\s]+) successfully applies the (?<salvage>[\w\s\-]+?)(\sSalvage.*)(\s?\(100\))?\s\(workmanship (?<workmanship>\d+\.\d+)\) to the (?<item>[\w\s\'\-]+)\.$",
                options);

            CraftFailureRegex = new Regex(
                @"^(?<character>[\w\s]+) fails to apply the (?<salvage>[\w\s\-]+?)(\sSalvage.*)(\s?\(100\))?\s\(workmanship (?<workmanship>\d+\.\d+)\) to the (?<item>[\w\s\'\-]+)\..*$",
                options);

            FoolproofMessageRegex = new Regex(
                @"^You apply the (?<salvage>.*)\.$",
                options);
        }
        #endregion

        #region Fields
        public int itemID { get; set; }
        public List<int> salvageToBeApplied = new List<int>();
        public List<int> salvageApplied = new List<int>();
        public float minPercent;

        private readonly TinkerCalc tinkerCalc = new TinkerCalc();
        private readonly StringBuilder stringBuilder = new StringBuilder(256);

        private bool isRunning = false;
        private bool tinking = false;
        private WorldObject tinkeringItem;
        private string tinkeringItemName;
        private WorldObject tinkeringSalvage;
        private string tinkeringSalvageName;
        private double tinkeringSalvageWorkmanship;
        private int tinkeringSalvageId = 0;
        private int tinkerCount = -1;
        private TinkerJob activeJob;
        private int lastSkill = 0;
        private int lastTinkType = 0;
        private string characterName;
        #endregion

        #region Events
        public event EventHandler<MyEventArgs> TinkerJobChanged;
        public event EventHandler TinkerJobFinished;
        #endregion

        #region Public Methods
        public void StartTinkering(TinkerJob job) {
            isRunning = true;
            activeJob = job;
            characterName = CoreManager.Current.CharacterFilter.Name; // Cache character name

            Logger.Debug("Autotinker: " + Util.GetObjectName(activeJob.itemID));
            Logger.Debug("Autotinker: " + activeJob.salvageToBeApplied.Count.ToString());

            DoNextTink();
        }

        public void DoNextTink() {
            try {
                tinking = false;

                if (activeJob.salvageToBeApplied.Count == 0 && !tinking) {
                    Logger.Debug("done tinkering item");
                    Stop();
                    TinkerJobFinished?.Invoke(this, EventArgs.Empty);
                    return;
                }

                if (!PrepareNextTinker()) {
                    return;
                }

                if (!ValidateSkillRequirements()) {
                    return;
                }

                SetupTinkeringNames();

                if (ExecuteTinker()) {
                    SubscribeToEvents();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        public void Stop() {
            CleanupState();
            UnsubscribeFromEvents();
        }
        #endregion

        #region Private Methods
        private bool PrepareNextTinker() {
            tinkeringItem = CoreManager.Current.WorldFilter[activeJob.itemID];

            if (tinkerCount == -1) {
                tinkerCount = tinkeringItem.Values(LongValueKey.NumberTimesTinkered);
            }
            else {
                tinkerCount++;
            }

            if (activeJob.salvageToBeApplied.Count == 0) {
                return false;
            }

            return true;
        }

        private bool ValidateSkillRequirements() {
            int nextSalvage = activeJob.salvageToBeApplied[0]; // More efficient than First()
            var tinkerType = new TinkerType();
            int currentTinkType = TinkerType.GetTinkerType(CoreManager.Current.WorldFilter[nextSalvage].Values(LongValueKey.Material));
            int currentSkill = tinkerType.GetRequiredTinkSkill(currentTinkType);

            if (currentSkill < lastSkill && currentTinkType == lastTinkType) {
                Logger.WriteToChat("tinkering skill decreased... stopping tinkering.");
                Stop();
                TinkerJobFinished?.Invoke(this, EventArgs.Empty);
                return false;
            }

            lastTinkType = currentTinkType;
            lastSkill = currentSkill;
            return true;
        }

        private void SetupTinkeringNames() {
            int nextSalvage = activeJob.salvageToBeApplied[0];

            // Setup item name
            tinkeringItemName = BuildTinkeringItemName();

            // Setup salvage info
            tinkeringSalvage = CoreManager.Current.WorldFilter[nextSalvage];
            tinkeringSalvageId = tinkeringSalvage.Id;
            tinkeringSalvageName = BuildTinkeringSalvageName();
            tinkeringSalvageWorkmanship = tinkeringSalvage.Values(DoubleValueKey.SalvageWorkmanship);
        }

        private string BuildTinkeringItemName() {
            var service = CoreManager.Current.Filter<FileService>();
            var material = service.MaterialTable.GetById(tinkeringItem.Values(LongValueKey.Material, 0));

            string itemName = tinkeringItem.Name.Contains(material.Name)
                ? tinkeringItem.Name.Replace(material.Name, "")
                : tinkeringItem.Name;

            return $"{material.Name.Trim()} {itemName}";
        }

        private string BuildTinkeringSalvageName() {
            string objectName = Util.GetObjectName(tinkeringSalvageId);

            // Use StringBuilder for efficient string operations
            stringBuilder.Clear();
            stringBuilder.Append(objectName);

            // Chain replacements efficiently
            string result = stringBuilder.ToString()
                .Replace(Constants.SALVAGED_PREFIX, "")
                .Replace(Constants.SALVAGE_SUFFIX_WITH_SPACE, "")
                .Replace(Constants.SALVAGE_SUFFIX, "")
                .Replace(Constants.USES_SUFFIX, "")
                .Trim();

            return result;
        }

        private bool ExecuteTinker() {
            int nextSalvage = activeJob.salvageToBeApplied[0];
            CoreManager.Current.Actions.SelectItem(nextSalvage);

            if (CoreManager.Current.Actions.CurrentSelection == nextSalvage && isRunning) {
                activeJob.salvageToBeApplied.RemoveAt(0); // More efficient than Remove(First())
                activeJob.salvageApplied.Add(nextSalvage);
                tinking = true;
                CoreManager.Current.Actions.ApplyItem(nextSalvage, activeJob.itemID);
                return true;
            }
            else {
                tinking = false;
                Logger.WriteToChat("not sure how I got here");
                return false;
            }
        }

        private void SubscribeToEvents() {
            UBHelper.ConfirmationRequest.ConfirmationRequestEvent += UBHelper_ConfirmationRequest;
            CoreManager.Current.ChatBoxMessage += Current_ChatBoxMessage;
        }

        private void UnsubscribeFromEvents() {
            CoreManager.Current.ChatBoxMessage -= Current_ChatBoxMessage;
            UBHelper.ConfirmationRequest.ConfirmationRequestEvent -= UBHelper_ConfirmationRequest;
        }

        private void CleanupState() {
            tinkeringItem = null;
            tinkeringSalvage = null;
            tinkeringSalvageName = "";
            tinkeringSalvageWorkmanship = 0;
            tinkeringSalvageId = 0;
            salvageToBeApplied.Clear();
            salvageApplied.Clear();
            itemID = 0;
            isRunning = false;
            activeJob = null;
            lastSkill = 0;
            lastTinkType = 0;
            tinking = false;
            tinkerCount = -1;
        }

        private void SendTinkerJobEvent(int salvageID, bool succeeded) {
            TinkerJobChanged?.Invoke(this, new MyEventArgs(salvageID, succeeded));
        }
        #endregion

        #region Event Handlers
        public void Current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                if (!tinking || !isRunning) {
                    return;
                }

                string messageText = e.Text.Trim();

                if (ProcessCraftSuccess(messageText) ||
                    ProcessFoolproofSuccess(messageText) ||
                    ProcessCraftFailure(messageText)) {
                    return;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private bool ProcessCraftSuccess(string messageText) {
            var match = CraftSuccessRegex.Match(messageText);
            if (!match.Success) {
                return false;
            }

            string chatCharacter = match.Groups["character"].Value;
            string chatSalvage = match.Groups["salvage"].Value;
            string chatWorkmanship = match.Groups["workmanship"].Value;
            string chatItem = match.Groups["item"].Value;

            if (IsMatchingTinkerOperation(chatCharacter, chatSalvage, chatWorkmanship, chatItem)) {
                Logger.Debug($"{Constants.SUCCESS_RESULT}: {chatSalvage} {chatWorkmanship} on {chatItem}");
                Logger.Debug("sending tinkerjob changed event " + tinkeringSalvageId);

                HandleSuccessfulTinker();
                return true;
            }
            else {
                LogMismatch("success", chatWorkmanship, chatItem, chatSalvage);
                return false;
            }
        }

        private bool ProcessFoolproofSuccess(string messageText) {
            var match = FoolproofMessageRegex.Match(messageText);
            if (!match.Success) {
                return false;
            }

            string chatSalvage = match.Groups["salvage"].Value;
            string normalizedChatSalvage = chatSalvage.ToLowerInvariant()
                .Replace(Constants.FOOLPROOF_KEYWORD, "").Trim();
            string normalizedTinkerSalvage = tinkeringSalvageName.ToLowerInvariant()
                .Replace(Constants.FOOLPROOF_KEYWORD, "").Trim();

            if (string.Equals(normalizedChatSalvage, normalizedTinkerSalvage, StringComparison.OrdinalIgnoreCase)) {
                Logger.Debug($"{Constants.FOOLPROOF_SUCCESS_RESULT}: {chatSalvage} on {tinkeringItemName}");
                Logger.Debug("sending tinkerjob changed event " + tinkeringSalvageId);

                HandleSuccessfulTinker();
                return true;
            }
            else {
                Logger.Debug($"AutoTinker: did not match success... real item name: {tinkeringItemName.ToLowerInvariant()} --- chat salv name: {normalizedChatSalvage} == real salv name: {normalizedTinkerSalvage}");
                return false;
            }
        }

        private bool ProcessCraftFailure(string messageText) {
            var match = CraftFailureRegex.Match(messageText);
            if (!match.Success) {
                return false;
            }

            string chatCharacter = match.Groups["character"].Value;
            string chatSalvage = match.Groups["salvage"].Value.Replace(" Salvage", "");
            string chatWorkmanship = match.Groups["workmanship"].Value;
            string chatItem = match.Groups["item"].Value;

            if (IsMatchingTinkerOperation(chatCharacter, chatSalvage, chatWorkmanship, chatItem)) {
                SendTinkerJobEvent(tinkeringSalvageId, false);
                Logger.Debug("done tinkering item");
                TinkerJobFinished?.Invoke(this, EventArgs.Empty);
                return true;
            }
            else {
                LogMismatch("failure", chatWorkmanship, chatItem, chatSalvage);
                return false;
            }
        }

        private bool IsMatchingTinkerOperation(string chatCharacter, string chatSalvage, string chatWorkmanship, string chatItem) {
            return string.Equals(chatCharacter, characterName, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(tinkeringItemName, chatItem, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(tinkeringSalvageWorkmanship.ToString(Constants.WORKMANSHIP_FORMAT), chatWorkmanship, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(chatSalvage.Trim(), tinkeringSalvageName.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private void HandleSuccessfulTinker() {
            CoreManager.Current.ChatBoxMessage -= Current_ChatBoxMessage;
            SendTinkerJobEvent(tinkeringSalvageId, true);
            tinking = false;

            if (activeJob.salvageToBeApplied.Count > 0) {
                DoNextTink();
            }
            else {
                TinkerJobFinished?.Invoke(this, EventArgs.Empty);
            }
        }

        private void LogMismatch(string operationType, string chatWorkmanship, string chatItem, string chatSalvage) {
            stringBuilder.Clear();
            stringBuilder.Append($"AutoTinker: did not match {operationType} ");
            stringBuilder.Append($"chat salvageWK: {chatWorkmanship} ");
            stringBuilder.Append($"real salvageWK: {tinkeringSalvageWorkmanship.ToString(Constants.WORKMANSHIP_FORMAT)} ");
            stringBuilder.Append($"chat item name: {chatItem} ");
            stringBuilder.Append($"real item name: {tinkeringItemName} ");
            stringBuilder.Append($"chat salv name: {chatSalvage} ");
            stringBuilder.Append($"real salv name: {tinkeringSalvageName.Trim()}");

            Logger.Debug(stringBuilder.ToString());
        }

        private void UBHelper_ConfirmationRequest(object sender, UBHelper.ConfirmationRequest.ConfirmationRequestEventArgs e) {
            try {
                if (e.Confirm == UBHelper.ConfirmationType.CRAFT_INTERACTION) {
                    Logger.WriteToChat($"AutoTinker: Clicking Yes on {e.Text}");
                    e.ClickYes = true;
                    UBHelper.ConfirmationRequest.ConfirmationRequestEvent -= UBHelper_ConfirmationRequest;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        #endregion
    }
}