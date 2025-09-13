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

namespace UtilityBelt.Tools {
    [Name("QuestBonus")]
    [Summary("UI / commands for checking your quest bonus flags.")]
    [FullDescription(@"
    Tracks quest bonus flags from /qb list command output. Provides a searchable UI to view and manage quest bonus completion status.
    ")]
    public class QuestBonus : ToolBase {
        // Add these methods to the QuestBonus class
        public Dictionary<string, QuestBonusFlag> GetQuestBonusFlags() {
            return questBonusFlags;
        }

        public DateTime GetLastUpdateTime() {
            return questBonusFlags.Values.Any() ?
                   questBonusFlags.Values.Max(q => q.LastUpdated) :
                   DateTime.MinValue;
        }
        DateTime lastHeartbeat = DateTime.MinValue;

        public bool ShouldEat { get; private set; }

        HudStaticText UIQuestBonusListName;
        HudStaticText UIQuestBonusListCount;
        HudTextBox UIQuestBonusListFilter;
        HudButton UIQuestBonusListRefresh;
        HudStaticText UIQuestBonusListRefreshLoading;
        HudList UIQuestBonusList;
        HudButton UIQuestBonusListExport;

        Timer questBonusRedrawTimer = new Timer();
        Dictionary<string, QuestBonusFlag> questBonusFlags = new Dictionary<string, QuestBonusFlag>();
        private QuestBonusFlag.QuestBonusSortType sortType = QuestBonusFlag.QuestBonusSortType.NameAscending;

        #region Config
        [Summary("Loads Quest Bonuses from server on login")]
        public readonly Setting<bool> AutoRequest = new Setting<bool>(true);
        #endregion

        #region Quest Bonus Flag Class
        public class QuestBonusFlag {
            public string Name { get; set; }
            public DateTime LastUpdated { get; set; }

            public enum QuestBonusSortType {
                NameAscending,
                NameDescending
            }

            public QuestBonusFlag(string name) {
                Name = name;
                LastUpdated = DateTime.Now;
            }

            public int CompareTo(QuestBonusFlag other, QuestBonusSortType sortType) {
                switch (sortType) {
                    case QuestBonusSortType.NameAscending:
                        return string.Compare(this.Name, other.Name, StringComparison.OrdinalIgnoreCase);
                    case QuestBonusSortType.NameDescending:
                        return string.Compare(other.Name, this.Name, StringComparison.OrdinalIgnoreCase);
                    default:
                        return 0;
                }
            }

            public override string ToString() {
                return $"{Name}";
            }
        }
        #endregion

        #region Commands
        #region /ub questbonus
        [Summary("Checks quest bonus flags, and thinks to yourself with the status.")]
        [Usage("/ub questbonus check <questBonusFlag>")]
        [Example("/ub questbonus check EFH30", "Think to yourself with the status of all quest bonus flags matching EFH30")]
        [CommandPattern("questbonus", @"^ *(?<Verb>(check|parse)) +(?<QuestBonusFlag>.+)$")]
        public void DoQuestBonusFlagCheck(string command, Match args) {
            var verb = args.Groups["Verb"].Value.Trim().ToLower();
            var text = args.Groups["QuestBonusFlag"].Value.Trim().ToLower();

            switch (verb) {
                case "check":
                    var searchRe = new Regex(text, RegexOptions.IgnoreCase);
                    var thoughts = 0;

                    var keys = new List<string>(questBonusFlags.Keys);
                    var foundExact = false;
                    foreach (var key in keys) {
                        if (searchRe.IsMatch(key)) {
                            ThinkQuestBonusFlag(key);
                            thoughts++;

                            if (key.ToLower().Equals(text))
                                foundExact = true;

                            if (thoughts >= 5) {
                                Logger.WriteToChat("Quest bonus output has been truncated to the first 5 matching quest bonus flags.");
                                break;
                            }
                        }
                    }

                    if (thoughts == 0 || !foundExact) {
                        Util.Think($"Quest Bonus: {text} has not been completed");
                    }
                    break;

                case "parse":
                    // Parse individual quest bonus flag line
                    if (!string.IsNullOrWhiteSpace(text)) {
                        var questBonusFlag = new QuestBonusFlag(text.Trim());
                        UpdateQuestBonusFlag(questBonusFlag);
                        Logger.WriteToChat($"Quest Bonus {questBonusFlag.Name} added to tracker");
                    }
                    else {
                        LogError($"Could not parse Quest Bonus line");
                    }
                    break;
            }
        }
        #endregion

        #region /ub qblist
        [Summary("Refreshes your quest bonus flags with /qb list, and hides the output.")]
        [Usage("/ub qblist")]
        [Example("/ub qblist", "Refreshes your quest bonus flags with /qb list, and hides the output")]
        [CommandPattern("qblist", @"")]
        public void DoQBList(string command, Match args) {
            WriteToChat($"Refreshing quest bonuses");
            GetQuestBonusList(1, true, true);
        }
        #endregion
        #endregion

        #region Expressions
        #region testquestbonus[string questbonusflag]
        [ExpressionMethod("testquestbonus")]
        [ExpressionParameter(0, typeof(string), "questbonusflag", "quest bonus flag to check")]
        [ExpressionReturn(typeof(double), "Returns 1 if you have ever completed this quest bonus flag, 0 otherwise")]
        [Summary("Checks if a quest bonus flag has ever been completed. You must manually refresh `/qb list` after completing a quest, for these values to be up to date.  UB will call `/qb list` once on login automatically.")]
        [Example("testquestbonus[EFH30-3portal_flag]", "Checks if your character has completed this quest bonus")]
        public object Testquestbonus(string questbonusflag) {
            return questBonusFlags.ContainsKey(questbonusflag.ToLower());
        }
        #endregion

        /// <summary>
        /// Public method to refresh quest bonus data for other tools
        /// </summary>
        public void RefreshQuestBonusData() {
            try {
                // Call the internal method to refresh quest bonus data
                GetQuestBonusList(1, true, true);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat("Failed to refresh quest bonus data");
            }
        }

        #region isrefreshingquestbonuses[]
        [ExpressionMethod("isrefreshingquestbonuses")]
        [ExpressionReturn(typeof(double), "Returns 1 if quest bonuses are currently being fetched and processed, 0 otherwise")]
        [Summary("Checks if quest bonuses are currently being fetched or processed")]
        [Example("isrefreshingquestbonuses[]", "Returns 1 if quest bonuses are currently being fetched and processed")]
        public object Isrefreshingquestbonuses() {
            return GettingQuestBonuses;
        }
        #endregion
        #endregion

        public QuestBonus(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            if (UB.WorldName != "InfiniteLeaftide" && !UB.Settings.ForceLeaftideFeatures.Value) return;
            base.Init();

                if (UB.WorldName == "InfiniteLeaftide" || UB.Settings.ForceLeaftideFeatures.Value) {
                    // For new ILT users that do not have a setting set, default to false.  This was causing some issues.
                    if (AutoRequest.IsDefault) {
                        AutoRequest.Value = false;
                    }
                }

            UIQuestBonusListFilter = (HudTextBox)UB.LeaftideView.view["QuestBonusListFilter"];
            UIQuestBonusListRefresh = (HudButton)UB.LeaftideView.view["QuestBonusListRefresh"];
            UIQuestBonusListRefreshLoading = (HudStaticText)UB.LeaftideView.view["QuestBonusListRefreshLoading"];
            UIQuestBonusList = (HudList)UB.LeaftideView.view["QuestBonusList"];
            UIQuestBonusListName = (HudStaticText)UB.LeaftideView.view["QuestBonusListName"];
            try { UIQuestBonusListCount = (HudStaticText)UB.LeaftideView.view["QuestBonusListCount"]; } catch { }
            try { UIQuestBonusListExport = (HudButton)UB.LeaftideView.view["QuestBonusListExport"]; } catch { }

            UIQuestBonusListName.Hit += UIQuestBonusListLabel_Hit;
            UIQuestBonusListCount.Hit += UIQuestBonusListLabel_Hit;
            UIQuestBonusListFilter.Change += (s, e) => { DrawQuestBonusList(); };

            UIQuestBonusListRefresh.Hit += (s, e) => {
                UIQuestBonusList.ClearRows();
                GetQuestBonusList(1);
            };

            if (UIQuestBonusListExport != null) {
                UIQuestBonusListExport.Hit += (s, e) => ExportQuestBonuses();
            }

            UIQuestBonusList.Click += (s, r, c) => { HandleRowClicked(UIQuestBonusList, r, c); };

            UB.LeaftideView.view.VisibleChanged += LeaftideView_VisibleChanged;
            questBonusRedrawTimer.Tick += QuestBonusRedrawTimer_Tick;
            questBonusRedrawTimer.Interval = 1000;

            UB.Core.CommandLineText += Core_CommandLineText;
            UB.Core.ChatBoxMessage += Current_ChatBoxMessage;

            UIQuestBonusListRefresh.Text = "Load";
        }

        private void UIQuestBonusListLabel_Hit(object sender, EventArgs e) {
            if (!(sender is HudStaticText label))
                return;

            if (label == UIQuestBonusListName) {
                if (sortType == QuestBonusFlag.QuestBonusSortType.NameAscending)
                    sortType = QuestBonusFlag.QuestBonusSortType.NameDescending;
                else
                    sortType = QuestBonusFlag.QuestBonusSortType.NameAscending;
            }
            else
                return;

            DrawQuestBonusList();
        }

        private void Core_CommandLineText(object sender, ChatParserInterceptEventArgs e) {
            try {
                if (e.Text == "/qb list" || e.Text == "@qb list") {
                    GetQuestBonusList(1, false, false);
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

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
                        GetQuestBonusList(3);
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

        private bool GettingQuestBonuses = false;
        private bool GotFirstQuestBonus = false;
        private sbyte GetQuestBonusTries = 0;

        private void GetQuestBonusList(sbyte tries = 1, bool doCommand = true, bool shouldEat = true) {
            if (GettingQuestBonuses) {
                if (doCommand) LogError("GetQuestBonusList called while it was already running");
                return;
            }
            questBonusFlags.Clear();
            GetQuestBonusTries = tries;
            GettingQuestBonuses = true;
            GotFirstQuestBonus = false;
            ShouldEat = shouldEat;
            UB.Core.RenderFrame += Core_RenderFrame;
            lastHeartbeat = DateTime.UtcNow;
            UIQuestBonusListRefresh.Text = "Refresh";
            UIQuestBonusListRefresh.Visible = false;
            UIQuestBonusListRefreshLoading.Visible = true;
            if (doCommand) RealGetQuestBonusList();
        }

        public void ExportQuestBonuses() {
            try {
                var exportPath = Path.Combine(Util.GetCharacterDirectory(), $"questbonuses_export_{DateTime.Now:yyyyMMdd_HHmmss}.txt");

                using (var writer = new System.IO.StreamWriter(exportPath)) {
                    writer.WriteLine($"Quest Bonus Export for {UB.Core.CharacterFilter.Name}");
                    writer.WriteLine($"Exported: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    writer.WriteLine($"Total Quest Bonuses: {questBonusFlags.Count}");
                    writer.WriteLine("");
                    writer.WriteLine("Quest Bonus Flags:");
                    writer.WriteLine(new string('-', 50));

                    foreach (var questBonus in questBonusFlags.Values.OrderBy(q => q.Name)) {
                        writer.WriteLine($"{questBonus.Name}");
                    }
                }

                WriteToChat($"Quest bonuses exported to: {exportPath}");
                Logger.WriteToChat($"Quest bonuses exported successfully to {exportPath}");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                WriteToChat($"ERROR exporting quest bonuses: {ex.Message}");
            }
        }

        private void RealGetQuestBonusList() {
            if (GetQuestBonusTries < 1) {
                LogError("GetQuestBonusList failed too many times, retiring");
                GettingQuestBonuses = false;
                UB.Core.RenderFrame -= Core_RenderFrame;
                UIQuestBonusListRefresh.Visible = true;
                UIQuestBonusListRefreshLoading.Visible = false;
                ShouldEat = false;
                return;
            }
            try {
                UB.Core.Actions.InvokeChatParser("/qb list");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void Current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                if (e.Text.Equals("Quest bonus list is empty.\n") || e.Text.Equals("The command \"qb\" is not currently enabled on this server.\n")) {
                    GettingQuestBonuses = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    UIQuestBonusListRefresh.Visible = true;
                    UIQuestBonusListRefreshLoading.Visible = false;
                    ShouldEat = false;
                    return;
                }

                if (GettingQuestBonuses && ShouldEat &&
                    (e.Text.Trim().Equals("Your completed quest bonus list:") ||
                     e.Text.Trim().Equals("Your incomplete quest bonus list:"))) {
                            e.Eat = true;
                            return;
                        }

                // Check if this is a quest bonus flag line from /qb list output
                if (GettingQuestBonuses && IsQuestBonusFlagLine(e.Text)) {
                    e.Eat = ShouldEat;
                    GotFirstQuestBonus = true;

                    var questBonusFlag = new QuestBonusFlag(e.Text.Trim());
                    UpdateQuestBonusFlag(questBonusFlag);
                    lastHeartbeat = DateTime.UtcNow;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private bool IsQuestBonusFlagLine(string text) {
            // Quest bonus flags are simple strings, typically containing letters, numbers, and underscores
            // They don't contain spaces and are not empty
            var trimmed = text.Trim();

            if (string.IsNullOrWhiteSpace(trimmed))
                return false;

            // Skip common AC system messages that might appear
            if (trimmed.Contains("You have") ||
                trimmed.Contains("command") ||
                trimmed.Contains("enabled") ||
                trimmed.Contains("list") ||
                trimmed.StartsWith("You ") ||
                trimmed.StartsWith("The "))
                return false;

            // Skip "Quest Bonus Flag" header and dashes
            if (trimmed.Equals("Quest Bonus Flag", StringComparison.OrdinalIgnoreCase) ||
                trimmed.All(c => c == '-'))
                return false;

            // Allow @, ?, (, ) in quest bonus flag lines
            return Regex.IsMatch(trimmed, @"^[a-zA-Z0-9_\-!@\(\)?]+$");
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            if (!GettingQuestBonuses) {
                UB.Core.RenderFrame -= Core_RenderFrame;
                return;
            }
            if (GotFirstQuestBonus) {
                if (DateTime.UtcNow - lastHeartbeat > TimeSpan.FromSeconds(5)) {
                    GettingQuestBonuses = false;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    UIQuestBonusListRefresh.Visible = true;
                    UIQuestBonusListRefreshLoading.Visible = false;
                    ShouldEat = false;
                    Logger.WriteToChat($"Quest bonus data updated. Found {questBonusFlags.Count} quest bonus flags.");
                    DrawQuestBonusList();
                }
            }
            else {
                if (DateTime.UtcNow - lastHeartbeat > TimeSpan.FromSeconds(15)) {
                    LogError("Timeout (15s) getting quest bonuses");
                    GetQuestBonusTries--;
                    lastHeartbeat = DateTime.UtcNow;
                    RealGetQuestBonusList();
                }
            }
        }

        private void QuestBonusRedrawTimer_Tick(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView.view.Visible) {
                    DrawQuestBonusList();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void LeaftideView_VisibleChanged(object sender, EventArgs e) {
            try {
                if (UB.LeaftideView.view.Visible) {
                    questBonusRedrawTimer.Start();

                    // Don't auto-refresh when the window opens - let users click the refresh button
                    // This prevents unnecessary /qb list commands from running
                }
                else {
                    questBonusRedrawTimer.Stop();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void HandleRowClicked(HudList uiList, int row, int col) {
            try {
                var key = ((HudStaticText)uiList[row][0]).Text;
                if (!questBonusFlags.ContainsKey(key))
                    return;
                Logger.WriteToChat($"Quest Bonus: {questBonusFlags[key].ToString()}");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void ThinkQuestBonusFlag(string key) {
            if (!questBonusFlags.ContainsKey(key)) {
                Util.Think($"Quest Bonus: {key} has not been completed");
                return;
            }

            var questBonusFlag = questBonusFlags[key];
            Util.Think($"Quest Bonus: {questBonusFlag.Name} is completed");
        }

        private void DrawQuestBonusList() {
            var flags = questBonusFlags.Values.ToList();

            // Store scroll position to maintain user's view
            var scrollPosition = UIQuestBonusList.ScrollPosition;
            UIQuestBonusList.ClearRows();

            // Apply filter
            Regex filter = GetFilter();
            var filteredFlags = flags.Where(f => filter.IsMatch(f.Name)).ToList();

            filteredFlags.Sort((p1, p2) => p1.CompareTo(p2, sortType));

            // Update count display
            UIQuestBonusListCount.Text = $"{filteredFlags.Count}/{questBonusFlags.Count}";

            foreach (var questBonusFlag in filteredFlags) {
                InsertQuestBonusFlagRow(UIQuestBonusList, questBonusFlag);
            }

            UIQuestBonusList.ScrollPosition = scrollPosition;
        }

        private void UpdateQuestBonusFlag(QuestBonusFlag questBonusFlag) {
            try {
                Regex filter = GetFilter();

                if (questBonusFlags.ContainsKey(questBonusFlag.Name)) {
                    questBonusFlags[questBonusFlag.Name] = questBonusFlag;
                }
                else {
                    questBonusFlags.Add(questBonusFlag.Name, questBonusFlag);
                }

                if (filter.IsMatch(questBonusFlag.Name)) {
                    InsertQuestBonusFlagRow(UIQuestBonusList, questBonusFlag);
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private Regex GetFilter() {
            Regex filter = null;

            try {
                if (!string.IsNullOrEmpty(UIQuestBonusListFilter.Text)) {
                    filter = new Regex(UIQuestBonusListFilter.Text, RegexOptions.IgnoreCase);
                }
            }
            finally {
                if (filter == null) {
                    filter = new Regex(".*");
                }
            }

            return filter;
        }

        private void InsertQuestBonusFlagRow(HudList UIList, QuestBonusFlag questBonusFlag) {
            HudList.HudListRowAccessor row = UIList.AddRow();
            ((HudStaticText)row[0]).Text = questBonusFlag.Name;
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
                    UB.Core.ChatBoxMessage -= Current_ChatBoxMessage;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    UB.Core.CommandLineText -= Core_CommandLineText;
                    if (questBonusRedrawTimer != null) {
                        questBonusRedrawTimer.Stop();
                        questBonusRedrawTimer.Dispose();
                    }

                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}