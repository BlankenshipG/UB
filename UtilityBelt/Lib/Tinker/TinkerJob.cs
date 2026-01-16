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
        public string ItemName { get; set; }
        public int SalvageID { get; set; }
        public bool Success { get; set; }
        public int ItemID { get; set; }
        public MyEventArgs(string itemName, int salvageID, bool success, int itemID = 0) {
            ItemName = itemName;
            SalvageID = salvageID;
            Success = success;
            ItemID = itemID;
        }
    }

    internal class TinkerJob {
        #region Static Instance Tracking (Hot Reload Safety)
        private static readonly List<TinkerJob> AllInstances = new List<TinkerJob>();
        
        internal static void CleanupAllInstances() {
            foreach (var instance in AllInstances.ToList()) {
                try {
                    instance.Stop();
                }
                catch { }
            }
            AllInstances.Clear();
        }
        #endregion
        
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
        
        // Retry logic
        private double lastTinkerAttemptTime = 0;
        private int tinkerRetryCount = 0;
        private const int MAX_RETRY_ATTEMPTS = 3;
        private const double RETRY_TIMEOUT_SECONDS = 3.0;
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
            
            // Track this instance for hot reload cleanup
            if (!AllInstances.Contains(this)) {
                AllInstances.Add(this);
            }

            Logger.Debug("Autotinker: " + Util.GetObjectName(activeJob.itemID));
            Logger.Debug("Autotinker: " + activeJob.salvageToBeApplied.Count.ToString());

            DoNextTink();
        }

        public void DoNextTink() {
            try {
                Logger.WriteToChat($"[TinkerJob] DoNextTink CALLED at {DateTime.Now:HH:mm:ss.fff}. Salvages remaining: {activeJob?.salvageToBeApplied?.Count ?? 0}, isRunning: {isRunning}");
                Logger.Debug($"[TinkerJob] DoNextTink called. Salvages remaining: {activeJob?.salvageToBeApplied?.Count ?? 0}, isRunning: {isRunning}");
                tinking = false;

                if (activeJob.salvageToBeApplied.Count == 0 && !tinking) {
                    Logger.Debug("done tinkering item");
                    // Stop() already calls CleanupState() and UnsubscribeFromEvents()
                    Stop();
                    TinkerJobFinished?.Invoke(this, EventArgs.Empty);
                    return;
                }

                if (!PrepareNextTinker()) {
                    Logger.Debug($"[TinkerJob] PrepareNextTinker failed for job itemID={activeJob.itemID}");
                    // Clean up state and unsubscribe to prevent timeout from firing
                    CleanupState();
                    UnsubscribeFromEvents();
                    TinkerJobFinished?.Invoke(this, EventArgs.Empty);
                    return;
                }

                if (!ValidateSkillRequirements()) {
                    Logger.Debug($"[TinkerJob] ValidateSkillRequirements failed");
                    // Clean up state and unsubscribe to prevent timeout from firing
                    CleanupState();
                    UnsubscribeFromEvents();
                    TinkerJobFinished?.Invoke(this, EventArgs.Empty);
                    return;
                }

                SetupTinkeringNames();

                // Subscribe to confirmation event BEFORE executing tinker
                // This ensures we can auto-click "yes" when the confirmation dialog appears
                // (The dialog appears immediately when ApplyItem is called in ExecuteTinker)
                UBHelper.ConfirmationRequest.ConfirmationRequestEvent += UBHelper_ConfirmationRequest;

                Logger.WriteToChat($"[TinkerJob] About to ExecuteTinker at {DateTime.Now:HH:mm:ss.fff} for: {tinkeringItemName}");
                Logger.Debug($"[TinkerJob] About to execute tinker for: {tinkeringItemName}");
                tinkerRetryCount = 0; // Reset retry counter
                if (ExecuteTinker()) {
                    Logger.WriteToChat($"[TinkerJob] ExecuteTinker SUCCEEDED at {DateTime.Now:HH:mm:ss.fff}, subscribing to events");
                    Logger.Debug($"[TinkerJob] ExecuteTinker succeeded, subscribing to events");
                    lastTinkerAttemptTime = UBHelper.Core.Uptime;
                    // Subscribe to other events (ChatBoxMessage, RenderFrame)
                    // ConfirmationRequest is already subscribed above
                    CoreManager.Current.ChatBoxMessage += Current_ChatBoxMessage;
                    CoreManager.Current.RenderFrame += Core_RenderFrame;
                }
                else {
                    Logger.WriteToChat($"[TinkerJob] ExecuteTinker FAILED at {DateTime.Now:HH:mm:ss.fff}! Job stuck.");
                    Logger.Debug($"[TinkerJob] ExecuteTinker FAILED! Job stuck.");
                    // Unsubscribe if we failed
                    UBHelper.ConfirmationRequest.ConfirmationRequestEvent -= UBHelper_ConfirmationRequest;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        public void Stop() {
            CleanupState();
            UnsubscribeFromEvents();
            
            // Remove from tracking list
            AllInstances.Remove(this);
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
            Logger.WriteToChat($"[TinkerJob] ExecuteTinker: Selecting salvage {nextSalvage} at {DateTime.Now:HH:mm:ss.fff}");
            CoreManager.Current.Actions.SelectItem(nextSalvage);
            
            // Small delay to allow SelectItem to register
            // Use a brief synchronous wait - SelectItem should be fast
            System.Threading.Thread.Sleep(50);
            Logger.WriteToChat($"[TinkerJob] ExecuteTinker: After 50ms sleep, CurrentSelection={CoreManager.Current.Actions.CurrentSelection}, Expected={nextSalvage}, isRunning={isRunning} at {DateTime.Now:HH:mm:ss.fff}");

            if (CoreManager.Current.Actions.CurrentSelection == nextSalvage && isRunning) {
                activeJob.salvageToBeApplied.RemoveAt(0); // More efficient than Remove(First())
                activeJob.salvageApplied.Add(nextSalvage);
                tinking = true;
                Logger.WriteToChat($"[TinkerJob] ExecuteTinker: Calling ApplyItem at {DateTime.Now:HH:mm:ss.fff}");
                CoreManager.Current.Actions.ApplyItem(nextSalvage, activeJob.itemID);
                Logger.WriteToChat($"[TinkerJob] ExecuteTinker: ApplyItem completed at {DateTime.Now:HH:mm:ss.fff}");
                return true;
            }
            else {
                tinking = false;
                Logger.WriteToChat($"[TinkerJob] ExecuteTinker FAILED - selection mismatch. Expected: {nextSalvage}, Got: {CoreManager.Current.Actions.CurrentSelection}, isRunning: {isRunning} at {DateTime.Now:HH:mm:ss.fff}");
                Logger.Debug($"[TinkerJob] ExecuteTinker failed - selection mismatch. Expected: {nextSalvage}, Got: {CoreManager.Current.Actions.CurrentSelection}, isRunning: {isRunning}");
                return false;
            }
        }

        private void ContinueToNextTink(object sender, EventArgs e) {
            try {
                CoreManager.Current.RenderFrame -= ContinueToNextTink;
                if (isRunning && activeJob != null && activeJob.salvageToBeApplied.Count > 0) {
                    Logger.Debug($"[TinkerJob] ContinueToNextTink: Executing next tink. Remaining salvages: {activeJob.salvageToBeApplied.Count}");
                    DoNextTink();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void SubscribeToEvents() {
            // ConfirmationRequest is subscribed earlier in DoNextTink() before ExecuteTinker()
            // to ensure it's active when the confirmation dialog appears
            // Only subscribe to ChatBoxMessage and RenderFrame here
            CoreManager.Current.ChatBoxMessage += Current_ChatBoxMessage;
            CoreManager.Current.RenderFrame += Core_RenderFrame;
        }

        private void UnsubscribeFromEvents() {
            CoreManager.Current.ChatBoxMessage -= Current_ChatBoxMessage;
            UBHelper.ConfirmationRequest.ConfirmationRequestEvent -= UBHelper_ConfirmationRequest;
            CoreManager.Current.RenderFrame -= Core_RenderFrame;
            CoreManager.Current.RenderFrame -= ContinueToNextTink; // Unsubscribe from continuation handler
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
            // Clear retry state to prevent timeout from firing after stop
            tinkerRetryCount = 0;
            lastTinkerAttemptTime = 0;
        }

        private void SendTinkerJobEvent(int salvageID, bool succeeded) {
            int itemID = tinkeringItem != null ? tinkeringItem.Id : (activeJob != null ? activeJob.itemID : 0);
            TinkerJobChanged?.Invoke(this, new MyEventArgs(tinkeringItemName, salvageID, succeeded, itemID));
        }
        #endregion

        #region Event Handlers
        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                if (!tinking || !isRunning) {
                    return;
                }

                double currentTime = UBHelper.Core.Uptime;
                double timeSinceLastAttempt = currentTime - lastTinkerAttemptTime;

                // Check if we've been waiting too long for a response
                if (timeSinceLastAttempt >= RETRY_TIMEOUT_SECONDS) {
                    tinkerRetryCount++;
                    
                    if (tinkerRetryCount <= MAX_RETRY_ATTEMPTS) {
                        Logger.Debug($"[TinkerJob] No response after {RETRY_TIMEOUT_SECONDS}s, retrying... (attempt {tinkerRetryCount}/{MAX_RETRY_ATTEMPTS})");
                        
                        // Retry the tinker action
                        if (ExecuteTinker()) {
                            lastTinkerAttemptTime = currentTime;
                        }
                        else {
                            Logger.Debug($"[TinkerJob] Retry ExecuteTinker failed!");
                            UnsubscribeFromEvents();
                            TinkerJobFinished?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    else {
                        // Max retries exceeded, give up and move to next job
                        Logger.Debug($"[TinkerJob] WARNING: Gave up on {tinkeringItemName} after {MAX_RETRY_ATTEMPTS} attempts with no response.");
                        UnsubscribeFromEvents();
                        TinkerJobFinished?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        public void Current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                if (!tinking || !isRunning) {
                    return;
                }

                string messageText = e.Text.Trim();

                if (ProcessCraftSuccess(messageText) ||
                    ProcessFoolproofSuccess(messageText) ||
                    ProcessCraftFailure(messageText) ||
                    ProcessAlreadyImbued(messageText) ||
                    ProcessCannotBeUsed(messageText)) {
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
                // Check if weapon was destroyed or if it's a salvage issue
                var weapon = CoreManager.Current.WorldFilter[activeJob.itemID];
                bool weaponDestroyed = (weapon == null);
                
                if (weaponDestroyed) {
                    Logger.Debug($"WARNING: Weapon destroyed during tinkering - stopping all jobs for this weapon");
                }
                else {
                    // Weapon still exists - could be salvage issue or other failure
                    // Check if salvage bag still exists and has uses
                    var salvageBag = CoreManager.Current.WorldFilter[tinkeringSalvageId];
                    if (salvageBag == null || salvageBag.Values(LongValueKey.UsesRemaining, 0) <= 0) {
                        Logger.WriteToChat($"[WARNING] Salvage bag {tinkeringSalvageId} was consumed or invalid - this may cause sync issues");
                    }
                }
                
                SendTinkerJobEvent(tinkeringSalvageId, false);
                tinkerRetryCount = 0; // Reset retry counter on failure
                UnsubscribeFromEvents(); // Unsubscribe from all events including RenderFrame
                TinkerJobFinished?.Invoke(this, EventArgs.Empty);
                return true;
            }
            else {
                LogMismatch("failure", chatWorkmanship, chatItem, chatSalvage);
                return false;
            }
        }

        private bool ProcessAlreadyImbued(string messageText) {
            // Handle "The target item has been imbued already!" message
            // This happens when trying to apply Copper/Silver/Green Jade/Tourmaline that's already applied
            if (messageText.Contains("target item has been imbued already", StringComparison.OrdinalIgnoreCase) ||
                messageText.Contains("has been imbued already", StringComparison.OrdinalIgnoreCase)) {
                // Check if this is for our current tinkering item
                if (tinking && tinkeringItem != null) {
                    var currentItem = CoreManager.Current.WorldFilter[tinkeringItem.Id];
                    if (currentItem != null && string.Equals(currentItem.Name, tinkeringItemName, StringComparison.OrdinalIgnoreCase)) {
                        Logger.Debug($"Item {tinkeringItemName} already has this imbue - treating as success (item already has the desired state)");
                        // Treat as success since the item already has the imbue (which is what we want)
                        HandleSuccessfulTinker();
                        return true;
                    }
                }
            }
            return false;
        }

        private bool ProcessCannotBeUsed(string messageText) {
            // Handle "The {Salvage} cannot be used on the {Item}" message
            // This happens when trying to apply Copper/Silver/Green Jade/Tourmaline that's already applied
            // or when the item type doesn't support the salvage
            if (messageText.Contains("cannot be used on", StringComparison.OrdinalIgnoreCase) ||
                messageText.Contains("cannot be used", StringComparison.OrdinalIgnoreCase)) {
                Logger.Debug($"[TinkerJob] ProcessCannotBeUsed: message='{messageText}', tinking={tinking}, tinkeringItem={tinkeringItem?.Id}, tinkeringItemName={tinkeringItemName}");
                
                // Check if this is for our current tinkering item
                if (tinking && tinkeringItem != null) {
                    var currentItem = CoreManager.Current.WorldFilter[tinkeringItem.Id];
                    if (currentItem != null) {
                        bool nameMatches = messageText.Contains(currentItem.Name, StringComparison.OrdinalIgnoreCase);
                        Logger.Debug($"[TinkerJob] ProcessCannotBeUsed: currentItem.Name={currentItem.Name}, nameMatches={nameMatches}");
                        
                        if (nameMatches) {
                            Logger.Debug($"[TinkerJob] Item {tinkeringItemName} cannot use this salvage - skipping (item may already have this imbue or doesn't support it)");
                            // Treat as skip - the item either already has this imbue or doesn't support it
                            // The salvage has already been removed from salvageToBeApplied in ExecuteTinker()
                            SendTinkerJobEvent(tinkeringSalvageId, false);
                            tinkerRetryCount = 0; // Reset retry counter
                            tinking = false;
                            
                            // Continue to next salvage if available (similar to HandleSuccessfulTinker)
                            UnsubscribeFromEvents(); // Unsubscribe from current events
                            if (activeJob.salvageToBeApplied.Count > 0) {
                                DoNextTink(); // Continue to next salvage
                            }
                            else {
                                // No more salvages, finish the job
                                TinkerJobFinished?.Invoke(this, EventArgs.Empty);
                            }
                            return true;
                        }
                    }
                    else {
                        Logger.Debug($"[TinkerJob] ProcessCannotBeUsed: currentItem is null for tinkeringItem.Id={tinkeringItem.Id}");
                    }
                }
                else {
                    Logger.Debug($"[TinkerJob] ProcessCannotBeUsed: Not tinking or tinkeringItem is null");
                }
            }
            return false;
        }

        private bool IsMatchingTinkerOperation(string chatCharacter, string chatSalvage, string chatWorkmanship, string chatItem) {
            return string.Equals(chatCharacter, characterName, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(tinkeringItemName, chatItem, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(tinkeringSalvageWorkmanship.ToString(Constants.WORKMANSHIP_FORMAT), chatWorkmanship, StringComparison.OrdinalIgnoreCase) &&
                   string.Equals(chatSalvage.Trim(), tinkeringSalvageName.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        private void HandleSuccessfulTinker() {
            // Send event FIRST before unsubscribing to ensure it's processed
            Logger.WriteToChat($"[TinkerJob] SUCCESS detected at {DateTime.Now:HH:mm:ss.fff}. Remaining salvages: {activeJob?.salvageToBeApplied?.Count ?? 0}");
            SendTinkerJobEvent(tinkeringSalvageId, true);
            
            CoreManager.Current.ChatBoxMessage -= Current_ChatBoxMessage;
            CoreManager.Current.RenderFrame -= Core_RenderFrame; // Stop timeout checking
            tinking = false;
            tinkerRetryCount = 0; // Reset retry counter on success

            if (activeJob.salvageToBeApplied.Count > 0) {
                // UI updates immediately now, so proceed directly to next tink
                // Call DoNextTink directly - chat handlers should be safe for this
                Logger.WriteToChat($"[TinkerJob] HandleSuccessfulTinker: Proceeding to next tink immediately. Remaining salvages: {activeJob.salvageToBeApplied.Count}");
                Logger.Debug($"[TinkerJob] HandleSuccessfulTinker: Proceeding to next tink immediately. Remaining salvages: {activeJob.salvageToBeApplied.Count}");
                DoNextTink();
            }
            else {
                // Final tink - finish immediately, UI updates are handled by the queue system
                Logger.WriteToChat($"[TinkerJob] Final tink completed, finishing job immediately at {DateTime.Now:HH:mm:ss.fff}");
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
                    e.ClickYes = true;
                    // Silent auto-click - no logging needed
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        #endregion
    }
}