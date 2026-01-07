using System;
using Decal.Adapter;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using VirindiViewService.Controls;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using UtilityBelt.Lib.Quests;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Settings;
using UtilityBelt.Service.Lib.Settings;
using LiteDB;

namespace UtilityBelt.Tools {
    [Name("QuestTracker")]
    [Summary("UI / commands for checking your quest flag timers.")]
    [FullDescription(@"
    TODO
    ")]
    public class QuestTracker : ToolBase {
        DateTime lastHeartbeat = DateTime.MinValue;

        public bool ShouldEat { get; private set; }

        HudStaticText UIQuestsListName;
        HudStaticText UIQuestsListRepeatTime;
        HudStaticText UIQuestsListSolveCount;
        HudStaticText UIQuestsListKTName;
        HudStaticText UIQuestsListKTProgress;
        HudStaticText UIQuestsListKTRequired;

        HudTextBox UIQuestsListFilter;
        HudTabView UIQuestListNotebook;
        HudButton UIQuestListRefresh;
        HudCheckBox UIShowFavoritesOnly;
        HudTextBox UIQuestRefreshCooldown;

        HudList UITimedQuestList;
        HudList UIKillTaskQuestList;
        HudList UIOnceQuestList;

        Timer questRedrawTimer = new Timer();
        Dictionary<string, QuestFlag> questFlags = new Dictionary<string, QuestFlag>();
        private QuestFlag.QuestSortType sortType = QuestFlag.QuestSortType.NameAscending;
        
        // Quest favorites tracking
        private HashSet<string> favoriteQuestKeys = new HashSet<string>();
        private bool showFavoritesOnly = false;
        
        private void SyncFavoritesFromSetting() {
            favoriteQuestKeys.Clear();
            if (FavoriteQuestKeys.Value != null) {
                foreach (var key in FavoriteQuestKeys.Value) {
                    favoriteQuestKeys.Add(key);
                }
            }
        }
        
        private void SyncFavoritesToSetting() {
            FavoriteQuestKeys.Value = favoriteQuestKeys.ToList();
        }

        #region Config
        [Summary("Loads Quests from server on login")]
        public readonly Setting<bool> AutoRequest = new Setting<bool>(true);
        
        [Summary("List of favorited quest keys")]
        public readonly Setting<List<string>> FavoriteQuestKeys = new Setting<List<string>>(new List<string>());
        
        [Summary("Cooldown in seconds between /myquests command calls")]
        public readonly Setting<int> QuestRefreshCooldownSeconds = new Setting<int>(60);
        #endregion

        #region Commands
        #region /ub quests
        [Summary("Checks quest flags, and thinks to yourself with the status.  To find a quest flag, open quest tracker and click on something to print the name to the chatbox. Note: If you recently completed a quest, you need to run `/myquests` first.")]
        [Usage("/ub quests check <questFlag>")]
        [Example("/ub quests check blankaug", "Think to yourself with the status of all quest flags matching blankaug")]
        [CommandPattern("quests", @"^ *(?<Verb>(check|parse)) +(?<QuestFlag>.+)$")]
        public void DoQuestsFlagCheck(string command, Match args) {
            var verb = args.Groups["Verb"].Value.Trim().ToLower();
            var text = args.Groups["QuestFlag"].Value.Trim().ToLower();

            switch (verb) {
                case "check":
                    var searchRe = new Regex(text, RegexOptions.IgnoreCase);
                    var thoughts = 0;

                    var keys = new List<string>(questFlags.Keys);
                    keys.AddRange(new List<string>(QuestFlag.FriendlyNamesLookup.Keys));
                    keys = new List<string>(keys.Distinct());
                    var foundExact = false;
                    foreach (var key in keys) {
                        if (searchRe.IsMatch(key)) {
                            ThinkQuestFlag(key);
                            thoughts++;

                            if (key.ToLower().Equals(text))
                                foundExact = true;

                            if (thoughts >= 5) {
                                Logger.WriteToChat("Quests output has been truncated to the first 5 matching quest flags.");
                                break;
                            }
                        }
                    }

                    if (thoughts == 0 || !foundExact) {
                        Util.Think($"Quest: {text} has not been completed");
                    }
                    break;

                case "parse":
                    if (QuestFlag.MyQuestRegex.IsMatch(text)) {
                        var questFlag = QuestFlag.FromMyQuestsLine(text);

                        if (questFlag != null) {
                            UpdateQuestFlag(questFlag);
                        }

                        Logger.WriteToChat($"Quest {questFlag.Name} repeat:{questFlag.RepeatTime} available:{questFlag.NextAvailable()} solves:{questFlag.Solves}/{questFlag.MaxSolves}");
                    }
                    else {
                        LogError($"Could not parse MyQuestLine");
                    }
                    break;
            }
        }
        #endregion
        #region /ub quests favorites
        [Summary("Toggles showing only favorited quests in the quest tracker")]
        [Usage("/ub quests favorites")]
        [Example("/ub quests favorites", "Toggles the favorites-only filter")]
        [CommandPattern("quests", @"^ *favorites *$")]
        public void DoQuestsFavorites(string command, Match args) {
            showFavoritesOnly = !showFavoritesOnly;
            // Update checkbox if it exists
            if (UIShowFavoritesOnly != null) {
                UIShowFavoritesOnly.Checked = showFavoritesOnly;
            }
            Logger.WriteToChat($"Show favorites only: {(showFavoritesOnly ? "ON" : "OFF")}");
            DrawQuestLists();
        }
        #endregion
        #region /ub myquests
        [Summary("Refreshes your quest flags with /myquests, and hides the output.")]
        [Usage("/ub myquests")]
        [Example("/ub myquests", "Refreshes your quest flags with /myquests, and hides the output")]
        [CommandPattern("myquests", @"")]
        public void DoMyQuests(string command, Match args) {
            WriteToChat($"Refreshing quests");
            GetMyQuestsList(1, true, true);
        }
        #endregion
        //regaliamaskuber - 1 solves (1522807913)"Player has collected the mask from a Virinidi Profatrix." -1 72000
        #endregion

        #region Expressions
        #region testquestflag[string questflag]
        [ExpressionMethod("testquestflag")]
        [ExpressionParameter(0, typeof(string), "questflag", "quest flag to check")]
        [ExpressionReturn(typeof(double), "Returns 1 if you have ever completed this quest flag, 0 otherwise")]
        [Summary("Checks if a quest flag has ever been completed. You must manually refresh `/myquests` after completing a quest, for these values to be up to date.  UB will call `/myquests` once on login automatically.")]
        [Example("testquestflag[spokenbobo]", "Checks if your character is flagged for bobo")]
        public object Testquestflag(string questflag) {
            return questFlags.ContainsKey(questflag.ToLower());
        }
        #endregion //testquestflag[string questflag]
        #region getqueststatus[string questflag]
        [ExpressionMethod("getqueststatus")]
        [ExpressionParameter(0, typeof(string), "questflag", "quest flag to check")]
        [ExpressionReturn(typeof(double), "Returns status of a quest flag. 0 = Not Ready, 1 = Ready")]
        [Summary("Checks if a quest flag has a timer on it. If there is a timer it returns 0, if it's ready it returns 0. You must manually refresh `/myquests` after completing a quest, for these values to be up to date.  UB will call `/myquests` once on login automatically.")]
        [Example("getqueststatus[blankaug]", "Checks if your character is ready to run the blankaug quest again.")]
        public object Getqueststatus(string questflag) {
            questflag = questflag.ToLower();
            if (questFlags.ContainsKey(questflag)) {
                return questFlags[questflag].IsReady();
            }

            // quests with no flag stored are ready
            return true;
        }
        #endregion //getqueststatus[string questflag]
        #region getquestktprogress[string questflag]
        [ExpressionMethod("getquestktprogress")]
        [ExpressionParameter(0, typeof(string), "questflag", "quest flag to check")]
        [ExpressionReturn(typeof(double), "Returns a progress count")]
        [Summary("Checks progress of a killtask quest. You must manually refresh `/myquests` after completing a quest, for these values to be up to date.  UB will call `/myquests` once on login automatically.")]
        [Example("getquestktprogress[totalgolemmagmaexarchdead]", "Checks how many exarch kills you currently have")]
        public object Getquestktprogress(string questflag) {
            questflag = questflag.ToLower();
            if (questFlags.ContainsKey(questflag)) {
                return questFlags[questflag].Solves;
            }

            return 0;
        }
        #endregion //getquestktprogress[string questflag]
        #region getquestktrequired[string questflag]
        [ExpressionMethod("getquestktrequired")]
        [ExpressionParameter(0, typeof(string), "questflag", "quest flag to check")]
        [ExpressionReturn(typeof(double), "Returns a required count")]
        [Summary("Checks total required solves of a killtask quest.  If you have not started the killtask, this will return 0. You must manually refresh `/myquests` after completing a quest, for these values to be up to date.  UB will call `/myquests` once on login automatically.")]
        [Example("getquestktrequired[totalgolemmagmaexarchdead]", "Checks required total exarch kills for this kill task")]
        public object Getquestktrequired(string questflag) {
            questflag = questflag.ToLower();
            if (questFlags.ContainsKey(questflag)) {
                return questFlags[questflag].MaxSolves;
            }

            return 0;
        }
        #endregion //getquestktrequired[string questflag]
        #region isrefreshingquests[]
        [ExpressionMethod("isrefreshingquests")]
        [ExpressionReturn(typeof(double), "Returns 1 if quests are currently being fetched and processed, 0 otherwise")]
        [Summary("Checks if quests are currently being fetched or processed")]
        [Example("isrefreshingquests[]", "Returns 1 if quests are currently being fetched and processed")]
        public object Isrefreshingquests() {
            return GettingQuests;
        }
        #endregion //isrefreshingquests[]
        #region canrefreshquests[]
        [ExpressionMethod("canrefreshquests")]
        [ExpressionReturn(typeof(double), "Returns 1 if quest refresh can be run (cooldown has passed), 0 otherwise")]
        [Summary("Checks if quest refresh can be run (cooldown has passed)")]
        [Example("canrefreshquests[]", "Returns 1 if quest refresh can be run")]
        public object Canrefreshquests() {
            if (!lastMyQuestsRun.HasValue) {
                return 1.0; // Never run, so can refresh
            }
            TimeSpan timeSinceLastRun = DateTime.UtcNow - lastMyQuestsRun.Value;
            return (timeSinceLastRun.TotalSeconds >= QuestRefreshCooldownSeconds.Value) ? 1.0 : 0.0;
        }
        #endregion //canrefreshquests[]
        #endregion

        public QuestTracker(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            base.Init();

            // Load favorites from setting
            LoadFavorites();

            if (UB.WorldName == "InfiniteLeaftide" || UB.Plugin.ForceLeaftideFeatures.Value) {
                // For new ILT users that do not have a setting set, default to false.  This was causing some issues.
                if (AutoRequest.IsDefault) {
                    AutoRequest.Value = false;
                }
            }

            UIQuestsListFilter = (HudTextBox)UB.MainView.view["QuestsListFilter"];
            UIQuestListNotebook = (HudTabView)UB.MainView.view["QuestListNotebook"];
            UIQuestListRefresh = (HudButton)UB.MainView.view["QuestListRefresh"];

            UITimedQuestList = (HudList)UB.MainView.view["TimedQuestList"];
            UIKillTaskQuestList = (HudList)UB.MainView.view["KillTaskQuestList"];
            UIOnceQuestList = (HudList)UB.MainView.view["OnceQuestList"];

            UIQuestsListName = (HudStaticText)UB.MainView.view["QuestsListName"];
            UIQuestsListRepeatTime = (HudStaticText)UB.MainView.view["QuestsListRepeatTime"];
            UIQuestsListSolveCount = (HudStaticText)UB.MainView.view["QuestsListSolveCount"];
            UIQuestsListKTName = (HudStaticText)UB.MainView.view["QuestsListKTName"];
            UIQuestsListKTProgress = (HudStaticText)UB.MainView.view["QuestsListKTProgress"];
            UIQuestsListKTRequired = (HudStaticText)UB.MainView.view["QuestsListKTRequired"];

            // Try to get the "Show Favorites Only" checkbox (may not exist in UI, so use try/catch)
            try {
                UIShowFavoritesOnly = (HudCheckBox)UB.MainView.view["ShowFavoritesOnly"];
                if (UIShowFavoritesOnly != null) {
                    UIShowFavoritesOnly.Checked = showFavoritesOnly;
                    UIShowFavoritesOnly.Change += (s, e) => {
                        showFavoritesOnly = UIShowFavoritesOnly.Checked;
                        DrawQuestLists();
                    };
                }
            }
            catch {
                UIShowFavoritesOnly = null; // Control doesn't exist in UI, that's okay
            }

            // Try to get the "Quest Refresh Cooldown" text box (may not exist in UI, so use try/catch)
            try {
                UIQuestRefreshCooldown = (HudTextBox)UB.MainView.view["QuestRefreshCooldown"];
                if (UIQuestRefreshCooldown != null) {
                    UIQuestRefreshCooldown.Text = QuestRefreshCooldownSeconds.Value.ToString();
                    UIQuestRefreshCooldown.LostFocus += (s, e) => {
                        if (int.TryParse(UIQuestRefreshCooldown.Text, out int cooldown)) {
                            QuestRefreshCooldownSeconds.Value = Math.Max(1, cooldown); // Minimum 1 second
                            UIQuestRefreshCooldown.Text = QuestRefreshCooldownSeconds.Value.ToString();
                        }
                        else {
                            UIQuestRefreshCooldown.Text = QuestRefreshCooldownSeconds.Value.ToString();
                        }
                    };
                }
            }
            catch {
                UIQuestRefreshCooldown = null; // Control doesn't exist in UI, that's okay
            }

            UIQuestsListName.Hit += UIQuestsListLabel_Hit;
            UIQuestsListRepeatTime.Hit += UIQuestsListLabel_Hit;
            UIQuestsListSolveCount.Hit += UIQuestsListLabel_Hit;
            UIQuestsListKTName.Hit += UIQuestsListLabel_Hit;
            UIQuestsListKTProgress.Hit += UIQuestsListLabel_Hit;
            UIQuestsListKTRequired.Hit += UIQuestsListLabel_Hit;

            UIQuestsListFilter.Change += (s, e) => { DrawQuestLists(); };

            UIQuestListRefresh.Hit += (s, e) => {
                UITimedQuestList.ClearRows();
                UIKillTaskQuestList.ClearRows();
                UIOnceQuestList.ClearRows();
                GetMyQuestsList(1);
            };

            UITimedQuestList.Click += (s, r, c) => { HandleRowClicked(UITimedQuestList, r, c); };
            UIKillTaskQuestList.Click += (s, r, c) => { HandleRowClicked(UIKillTaskQuestList, r, c); };
            UIOnceQuestList.Click += (s, r, c) => { HandleRowClicked(UIOnceQuestList, r, c); };

            UB.MainView.view.VisibleChanged += MainView_VisibleChanged;
            questRedrawTimer.Tick += QuestRedrawTimer_Tick;
            questRedrawTimer.Interval = 1000;

            UB.Core.CommandLineText += Core_CommandLineText;
            UB.Core.ChatBoxMessage += Current_ChatBoxMessage;
            if (AutoRequest) {
                if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                    UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
                else
                    GetMyQuestsList(3);
            } else UIQuestListRefresh.Text = "Load";
        }

        private void UIQuestsListLabel_Hit(object sender, EventArgs e) {
            if (!(sender is HudStaticText label))
                return;
            if (label == UIQuestsListName || label == UIQuestsListKTName) {
                if (sortType == QuestFlag.QuestSortType.NameAscending)
                    sortType = QuestFlag.QuestSortType.NameDescending;
                else
                    sortType = QuestFlag.QuestSortType.NameAscending;
            }
            else if (label == UIQuestsListRepeatTime) {
                if (sortType == QuestFlag.QuestSortType.CompletedOnAscending)
                    sortType = QuestFlag.QuestSortType.CompletedOnDescending;
                else
                    sortType = QuestFlag.QuestSortType.CompletedOnAscending;
            }
            else if (label == UIQuestsListSolveCount || label == UIQuestsListKTProgress) {
                if (sortType == QuestFlag.QuestSortType.SolvesDescending)
                    sortType = QuestFlag.QuestSortType.SolvesAscending;
                else
                    sortType = QuestFlag.QuestSortType.SolvesDescending;
            }
            else if (label == UIQuestsListKTRequired) {
                if (sortType == QuestFlag.QuestSortType.MaxSolvesDescending)
                    sortType = QuestFlag.QuestSortType.MaxSolvesAscending;
                else
                    sortType = QuestFlag.QuestSortType.MaxSolvesDescending;
            }
            else
                return;
            DrawQuestLists();
        }

        private void Core_CommandLineText(object sender, ChatParserInterceptEventArgs e) {
            try {
                if (e.Text == "/myquests" || e.Text == "@myquests") {
                    GetMyQuestsList(1, false, false);
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            try {
                UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
                LoadFavorites(); // Reload favorites for the new character
                GetMyQuestsList(3);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        private bool GettingQuests = false;
        private bool GotFirstQuest = false;
        private sbyte GetQuestTries = 0;
        private DateTime? lastMyQuestsRun = null;
        private Dictionary<string, QuestFlag> questFlagsBackup = null;

        private void GetMyQuestsList(sbyte tries = 1, bool doCommand=true, bool shouldEat=true) {
            if (GettingQuests) {
                if (doCommand) LogError("GetMyQuestsList called while it was already running");
                return;
            }
            
            // Check rate limit: if last run was less than cooldown seconds ago, abort early
            if (doCommand && lastMyQuestsRun.HasValue) {
                TimeSpan timeSinceLastRun = DateTime.UtcNow - lastMyQuestsRun.Value;
                if (timeSinceLastRun.TotalSeconds < QuestRefreshCooldownSeconds.Value) {
                    double secondsRemaining = QuestRefreshCooldownSeconds.Value - timeSinceLastRun.TotalSeconds;
                    Logger.WriteToChat($"[MyQuests] Rate limit: This command may only be run once every {QuestRefreshCooldownSeconds.Value} seconds. Please wait {secondsRemaining:F1} more second(s).");
                    return;
                }
            }
            
            // Backup questFlags before clearing (safety net in case rate limit error still occurs)
            questFlagsBackup = new Dictionary<string, QuestFlag>(questFlags);
            
            questFlags.Clear();
            GetQuestTries = tries;
            GettingQuests = true;
            GotFirstQuest = false;
            ShouldEat = shouldEat;
            UB.Core.RenderFrame += Core_RenderFrame;
            lastHeartbeat = DateTime.UtcNow;
            UIQuestListRefresh.Text = "Refresh";
            UIQuestListRefresh.Visible = false;
            if (doCommand) RealGetMyQuestList();
        }
        private void RealGetMyQuestList() {
            if (GetQuestTries < 1) {
                LogError("GetMyQuestList failed too many times, retiring");
                
                // Restore from backup if we never got any quests
                if (questFlagsBackup != null && questFlags.Count == 0) {
                    foreach (var kvp in questFlagsBackup) {
                        questFlags[kvp.Key] = kvp.Value;
                    }
                    questFlagsBackup = null;
                    Logger.WriteToChat("[MyQuests] Restored previous quest data after failure.");
                }
                
                GettingQuests = false;
                UB.Core.RenderFrame -= Core_RenderFrame;
                UIQuestListRefresh.Visible = true;
                ShouldEat = false;
                DrawQuestLists(); // Refresh the UI even on failure
                return;
            }
            try {
                UB.Core.Actions.InvokeChatParser("/myquests");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void Current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                // Detect rate limit error message
                if (GettingQuests && e.Text.Contains("This command may only be run once every")) {
                    // Restore from backup to prevent data loss
                    if (questFlagsBackup != null) {
                        questFlags.Clear();
                        foreach (var kvp in questFlagsBackup) {
                            questFlags[kvp.Key] = kvp.Value;
                        }
                        questFlagsBackup = null;
                        Logger.WriteToChat("[MyQuests] Rate limit detected. Restored previous quest data to prevent data loss.");
                    }
                    
                    GettingQuests = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    UIQuestListRefresh.Visible = true;
                    ShouldEat = false;
                    DrawQuestLists(); // Refresh the UI with restored data
                    return;
                }
                
                if (e.Text.Equals("Quest list is empty.\n") || e.Text.Equals("The command \"myquests\" is not currently enabled on this server.\n")) {
                    // Clear backup on empty list (this is a valid response, not an error)
                    questFlagsBackup = null;
                    GettingQuests = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    UIQuestListRefresh.Visible = true;
                    ShouldEat = false;
                    DrawQuestLists(); // Refresh the UI even when quest list is empty
                    return;
                }

                if (QuestFlag.MyQuestRegex.IsMatch(e.Text)) {
                    e.Eat = ShouldEat;
                    GotFirstQuest = true;
                    var questFlag = QuestFlag.FromMyQuestsLine(e.Text);

                    if (questFlag != null) {
                        UpdateQuestFlag(questFlag);
                    }
                    lastHeartbeat = DateTime.UtcNow;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            if (!GettingQuests) {
                UB.Core.RenderFrame -= Core_RenderFrame;
                return;
            }
            if (GotFirstQuest) {
                if (DateTime.UtcNow - lastHeartbeat > TimeSpan.FromSeconds(1)) {
                    GettingQuests = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    UIQuestListRefresh.Visible = true;
                    ShouldEat = false;
                    Logger.WriteToChat($"Quest data updated.");
                    
                    // Update last run time on successful completion
                    lastMyQuestsRun = DateTime.UtcNow;
                    // Clear backup since we successfully got new data
                    questFlagsBackup = null;

                    UpdateQuestDB();
                    DrawQuestLists(); // Refresh the UI after quest data is loaded
                }
            } else {
                if (DateTime.UtcNow - lastHeartbeat > TimeSpan.FromSeconds(15)) {
                    LogError("Timeout (15s) getting quests");
                    GetQuestTries--;
                    
                    // If we're out of tries and never got any quests, restore from backup
                    if (GetQuestTries < 1 && questFlagsBackup != null && questFlags.Count == 0) {
                        foreach (var kvp in questFlagsBackup) {
                            questFlags[kvp.Key] = kvp.Value;
                        }
                        questFlagsBackup = null;
                        Logger.WriteToChat("[MyQuests] Restored previous quest data after timeout.");
                        GettingQuests = false;
                        UB.Core.RenderFrame -= Core_RenderFrame;
                        UIQuestListRefresh.Visible = true;
                        ShouldEat = false;
                        DrawQuestLists();
                        return;
                    }
                    
                    lastHeartbeat = DateTime.UtcNow;
                    RealGetMyQuestList();
                }
            }
        }

        private void UpdateQuestDB() {
            var flags = new List<Lib.Models.QuestFlag>();
            foreach (var kv in this.questFlags) {
                var questFlag = kv.Value;
                var qf = new Lib.Models.QuestFlag() {
                    Key = questFlag.Key,
                    MaxSolves = questFlag.MaxSolves,
                    CompletedOn = questFlag.CompletedOn,
                    Description = questFlag.Description,
                    RepeatTime = (int)questFlag.RepeatTime.TotalSeconds,
                    Solves = questFlag.Solves,
                    Character = UB.Core.CharacterFilter.Name,
                    Server = UB.Core.CharacterFilter.Server
                };
                flags.Add(qf);
            }

            UB.Database.QuestFlags.Delete(
                LiteDB.Query.And(
                    LiteDB.Query.EQ("Character", UB.Core.CharacterFilter.Name),
                    LiteDB.Query.EQ("Server", UB.Core.CharacterFilter.Server)
                )
            );

            UB.Database.QuestFlags.InsertBulk(flags);
        }

        private void QuestRedrawTimer_Tick(object sender, EventArgs e) {
            try {
                if (UB.MainView.view.Visible) {
                    DrawQuestLists();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void MainView_VisibleChanged(object sender, EventArgs e) {
            try {
                if (UB.MainView.view.Visible) {
                    questRedrawTimer.Start();
                }
                else {
                    questRedrawTimer.Stop();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void HandleRowClicked(HudList uiList, int row, int col) {
            try {
                var key = ((HudStaticText)uiList[row][0]).Text;
                if (!questFlags.ContainsKey(key))
                    return;
                
                // If clicking column 1 (favorite indicator), toggle favorite
                if (col == 1) {
                    bool isFavorite = favoriteQuestKeys.Contains(key);
                    SaveFavorite(key, !isFavorite);
                    DrawQuestLists(); // Refresh to show updated favorite indicator
                    Logger.WriteToChat($"Quest '{key}' {(isFavorite ? "removed from" : "added to")} favorites");
                    return;
                }
                
                // Otherwise, show quest info (existing behavior)
                Logger.WriteToChat($"Quest: {questFlags[key].ToString()}");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void ThinkQuestFlag(string key) {
            if (!questFlags.ContainsKey(key)) {
                Util.Think($"Quest: {key} has not been completed");
                return;
            }

            var questFlag = questFlags[key];

            switch (questFlag.FlagType) {
                case QuestFlagType.Once:
                    Util.Think($"Quest: {questFlag.Key} is completed");
                    return;

                case QuestFlagType.KillTask:
                    if (questFlag.Solves >= questFlag.MaxSolves) {
                        Util.Think($"Quest: {questFlag.Key} is completed");
                    }
                    else {
                        Util.Think($"Quest: {questFlag.Key} is at {questFlag.Solves} of {questFlag.MaxSolves}");
                    }
                    return;

                case QuestFlagType.Timed:
                    if (questFlag.IsReady()) {
                        Util.Think($"Quest: {questFlag.Key} is ready");
                    }
                    else {
                        Util.Think($"Quest: {questFlag.Key} is not ready ({questFlag.NextAvailable()})");
                    }
                    return;
            }
        }

        private void DrawQuestLists() {
            // Don't draw if we're currently fetching quest data
            if (GettingQuests) {
                return;
            }

            var flags = questFlags.Values.ToList();

            // it would be nice to just update in place
            var timedScrollPosition = UITimedQuestList.ScrollPosition;
            var killTakScrollPosition = UIKillTaskQuestList.ScrollPosition;
            var onceScrollPosition = UIOnceQuestList.ScrollPosition;

            UITimedQuestList.ClearRows();
            UIKillTaskQuestList.ClearRows();
            UIOnceQuestList.ClearRows();

            flags.Sort((p1, p2) => p1.CompareTo(p2, sortType));

            foreach (var questFlag in flags) {
                UpdateQuestFlag(questFlag);
            }

            UITimedQuestList.ScrollPosition = timedScrollPosition;
            UIKillTaskQuestList.ScrollPosition = killTakScrollPosition;
            UIOnceQuestList.ScrollPosition = onceScrollPosition;
        }

        private void UpdateQuestFlag(QuestFlag questFlag) {
            try {
                HudList UIList = GetUIListForFlagType(questFlag.FlagType);
                Regex filter = GetFilter();

                if (questFlags.ContainsKey(questFlag.Key)) {
                    questFlags[questFlag.Key] = questFlag;
                }
                else {
                    questFlags.Add(questFlag.Key, questFlag);
                }

                // Check if quest matches filter (text filter AND favorites filter if enabled)
                bool matchesTextFilter = filter.IsMatch(questFlag.Key) || filter.IsMatch(questFlag.Name);
                bool matchesFavoritesFilter = !showFavoritesOnly || favoriteQuestKeys.Contains(questFlag.Key);

                if (matchesTextFilter && matchesFavoritesFilter) {
                    InsertQuestFlagRow(UIList, questFlag);
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private Regex GetFilter() {
            Regex filter = null;

            try {
                if (!string.IsNullOrEmpty(UIQuestsListFilter.Text)) {
                    filter = new Regex(UIQuestsListFilter.Text, RegexOptions.IgnoreCase);
                }
            }
            finally {
                if (filter == null) {
                    filter = new Regex(".*");
                }
            }

            return filter;
        }

        private void InsertQuestFlagRow(HudList UIList, QuestFlag questFlag) {
            HudList.HudListRowAccessor row = UIList.AddRow();

            bool isFavorite = favoriteQuestKeys.Contains(questFlag.Key);

            ((HudStaticText)row[0]).Text = questFlag.Key; // QuestKey (hidden)
            ((HudStaticText)row[1]).Text = isFavorite ? "*" : ""; // Favorite indicator
            ((HudStaticText)row[2]).Text = questFlag.Name; // QuestName

            if (questFlag.FlagType == QuestFlagType.Timed) {
                ((HudStaticText)row[3]).TextAlignment = VirindiViewService.WriteTextFormats.Right;
                ((HudStaticText)row[4]).TextAlignment = VirindiViewService.WriteTextFormats.Right;
                ((HudStaticText)row[3]).Text = questFlag.NextAvailable();
                ((HudStaticText)row[4]).Text = questFlag.Solves.ToString();
            }
            else if (questFlag.FlagType == QuestFlagType.KillTask) {
                ((HudStaticText)row[3]).TextAlignment = VirindiViewService.WriteTextFormats.Right;
                ((HudStaticText)row[4]).TextAlignment = VirindiViewService.WriteTextFormats.Right;
                ((HudStaticText)row[3]).Text = questFlag.Solves.ToString();
                ((HudStaticText)row[4]).Text = questFlag.MaxSolves.ToString();
            }
        }

        private HudList GetUIListForFlagType(QuestFlagType flagType) {
            switch (flagType) {
                case QuestFlagType.Timed:
                    return UITimedQuestList;
                case QuestFlagType.Once:
                    return UIOnceQuestList;
                case QuestFlagType.KillTask:
                    return UIKillTaskQuestList;
            }

            return null;
        }

        #region Quest Favorites
        private void LoadFavorites() {
            try {
                SyncFavoritesFromSetting();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Error loading quest favorites: {ex.Message}");
            }
        }

        private void SaveFavorite(string questKey, bool isFavorite) {
            try {
                if (isFavorite) {
                    favoriteQuestKeys.Add(questKey);
                }
                else {
                    favoriteQuestKeys.Remove(questKey);
                }
                SyncFavoritesToSetting();
                Logger.Debug($"Saved favorite: {questKey} = {isFavorite} (total: {favoriteQuestKeys.Count})");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug($"Error saving quest favorite: {ex.Message}");
            }
        }
        #endregion

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
                    UB.Core.ChatBoxMessage -= Current_ChatBoxMessage;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    UB.Core.CommandLineText -= Core_CommandLineText;
                    if (questRedrawTimer != null) {
                        questRedrawTimer.Stop();
                        questRedrawTimer.Dispose();
                    }

                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}
