using System;
using System.Collections.Generic;
using System.Linq;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib;
using System.Text.RegularExpressions;
using System.Text;
using System.IO;
using UtilityBelt.Lib.ScriptInterface;
using ACE.DatLoader.Entity;
using Decal.Filters;
using UBCommon.Enums;
using VirindiViewService.Controls;
using System.Collections.ObjectModel;
using RSG;

namespace UtilityBelt.Tools {

    [Name("Scripts")]
    [Summary("TODO Scripts")]
    [FullDescription(@"TODO Scripts  ")]
    public class Scripts : ToolBase {
        #region Settings
        [Summary("List of scripts to auto load for this character. Does not take effect until client is restarted.")]
        public readonly Global<ObservableCollection<string>> AutoLoadScripts = new Global<ObservableCollection<string>>(new ObservableCollection<string>());
        #endregion //Settings

        #region Commands

        #region /ub lexec
        [Summary("Run lua code in the global script context.")]
        [Usage("/ub lexec <script>")]
        [Example("/ub lexec 1+1", "returns 2")]
        [CommandPattern("lexec", @"^ *(?<script>.*)$")]
        public void Lexec(string command, Match args) {
            try {
                var watch = new System.Diagnostics.Stopwatch();
                Logger.WriteToChat($"Evaluating script (context `Global`): \"{args.Groups["script"].Value}\"", Logger.LogMessageType.Expression, true, false);
                watch.Start();
                var res = UBLoader.FilterCore.Scripts.GlobalScriptContext.RunText(args.Groups["script"].Value);
                watch.Stop();
                Logger.WriteToChat($"Result: [{(res == null ? "null" : res.GetType().ToString())}] {res} ({Math.Round(watch.ElapsedTicks / 10000.0, 3)}ms)");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion // /ub lexec

        #region /ub lexec
        [Summary("Run lua code in a specified script context.")]
        [Usage("/ub lexecs <name> <script>")]
        [Example("/ub lexecs test 1+1", "returns 2. Runs in the context of a loaded script called 'test'")]
        [CommandPattern("lexecs", @"^ *(?<name>\S+) +(?<script>.*)$")]
        public void Lexecs(string command, Match args) {
            try {
                var name = args.Groups["name"].Value;
                var script = UBLoader.FilterCore.Scripts.GetScript(name);
                if (script == null) {
                    var loadedScripts = string.Join(", ", UBLoader.FilterCore.Scripts.GetAll().Select(s => s.Name).ToArray());
                    Logger.Error($"Unable to find script named `{name}`. Loaded scripts: {loadedScripts}");
                    return;
                }

                var watch = new System.Diagnostics.Stopwatch();
                Logger.WriteToChat($"Evaluating script (context `{name}`): \"{args.Groups["script"].Value}\"", Logger.LogMessageType.Expression, true, false);
                watch.Start();
                var res = script.RunText(args.Groups["script"].Value);
                watch.Stop();
                Logger.WriteToChat($"Result: [{(res == null ? "null" : res.GetType().ToString())}] {res} ({Math.Round(watch.ElapsedTicks / 10000.0, 3)}ms)");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion // /ub lexec

        #region /ub script
        [Summary("Control running ub scripts. Scripts are stored in `Global.ScriptStorageDirectory`. Script names/directories must not contain any spaces.")]
        [Usage("/ub script {start <scriptname> | stop <scriptname>}")]
        [Example("/ub script start myscript", "Starts running the script: `Global.ScriptStorageDirectory` + `/myscript/index.lua` ")]
        [Example("/ub script stop myscript", "Stops running the script: `Global.ScriptStorageDirectory` + `/myscript/index.lua` ")]
        [CommandPattern("script", @"^ *(?<command>start|stop) +(?<scriptname>\S*)$")]
        public void ScriptCommand(string command, Match args) {
            var scriptname = args.Groups["scriptname"].Value;
            switch (args.Groups["command"].Value.ToLower()) {
                case "start":
                    UBLoader.FilterCore.Scripts.StartScript(scriptname);
                    break;
                case "stop":
                    UBLoader.FilterCore.Scripts.StopScript(scriptname);
                    break;
            }
        }
        #endregion // /ub script

        private Promise<string> _promise = new Promise<string>();

        #region /ub asdf
        [Summary("asdf")]
        [Usage("/ub asdf")]
        [Example("/ub asdf", "asdf")]
        [CommandPattern("asdf", @"^ *$")]
        public void asdf(string command, Match args) {
            Promise<string>.Resolved("some result").Then((s) => {
                Logger.WriteToChat($"Got resolved value: {s}");
                return Promise<string>.Resolved("another result");
            }).Then((s) => {
                Logger.WriteToChat($"Got another resolved value: {s}");
            }).Catch((e) => {
                Logger.WriteToChat($"Got Error: {e}");
            });

            _promise.Resolve("another result");
        }
        #endregion // /ub asdf

        #region /ub asdf2
        [Summary("asdf2")]
        [Usage("/ub asdf2")]
        [Example("/ub asdf2", "asdf")]
        [CommandPattern("asdf2", @"^ *$")]
        public void asdf2(string command, Match args) {
            _promise.Then((s) => {
                Logger.WriteToChat($"_promise resolved: {s}");

                return "s";
            }).Then((s) => {
                Logger.WriteToChat($"_promise[2] resolved: {s}");
            });
        }
        #endregion // /ub asdf2

        #endregion //Commands

        HudList UIScriptList;
        HudCombo UIAvailableScriptsCombo;
        HudButton UILoadSelectedScriptButton;

        public Scripts(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();

            UIScriptList = (HudList)UB.MainView.view["ScriptList"];
            UIAvailableScriptsCombo = (HudCombo)UB.MainView.view["AvailableScriptsCombo"];
            UILoadSelectedScriptButton = (HudButton)UB.MainView.view["LoadSelectedScriptButton"];

            if (!UBLoader.FilterCore.Global.EnableScripts)
                return;

            UBLoader.FilterCore.Scripts.OnScriptStarted += Scripts_OnScriptStarted;
            UBLoader.FilterCore.Scripts.OnScriptStopped += Scripts_OnScriptStopped;
            UBLoader.FilterCore.Scripts.OnScriptPaused += Scripts_OnScriptPaused;
            UBLoader.FilterCore.Scripts.OnScriptUnpaused += Scripts_OnScriptUnpaused;

            UB.MainView.view.VisibleChanged += View_VisibleChanged;
            UIScriptList.Click += UIScriptList_Click;
            UIAvailableScriptsCombo.GotFocus += UIAvailableScriptsCombo_GotFocus;
            UILoadSelectedScriptButton.Hit += UILoadSelectedScriptButton_Hit;

            LoadScripts();
        }

        private void UILoadSelectedScriptButton_Hit(object sender, EventArgs e) {
            try {
                if (UIAvailableScriptsCombo.Count == 0) {
                    return;
                }

                var selectedScript = ((HudStaticText)UIAvailableScriptsCombo[UIAvailableScriptsCombo.Current]).Text;
                UBLoader.FilterCore.Scripts.StartScript(selectedScript);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void UIAvailableScriptsCombo_GotFocus(object sender, EventArgs e) {
            try {
                PopulateAvailableScripts();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void PopulateAvailableScripts() {
            var availableScripts = UBLoader.FilterCore.Scripts.GetAvailable();
            var newCurrent = 0;
            var current = "";
            if (UIAvailableScriptsCombo.Count > 0)
                current = ((HudStaticText)UIAvailableScriptsCombo[UIAvailableScriptsCombo.Current]).Text;
            UIAvailableScriptsCombo.Clear();

            var _i = 0;
            foreach (var script in availableScripts) {
                if (script.Equals(current))
                    newCurrent = _i;
                UIAvailableScriptsCombo.AddItem(script, script);
                _i++;
            }

            UIAvailableScriptsCombo.Current = newCurrent;
        }

        private void UIScriptList_Click(object sender, int row, int col) {
            try {
                var scriptName = ((HudStaticText)UIScriptList[row][0]).Text;

                switch (col) {
                    case 0: // name
                        break;
                    case 1: // AutoLoad
                        break;
                    case 2: // status
                        break;
                    case 3: // stop
                        UBLoader.FilterCore.Scripts.StopScript(scriptName);
                        break;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void View_VisibleChanged(object sender, EventArgs e) {
            try {
                if (UB.MainView.view.Visible)
                    RefreshUI();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        #region Script Events
        private void Scripts_OnScriptUnpaused(object sender, UBScript.EventArgs.ScriptEventArgs e) {
            try {
                RefreshUI();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Scripts_OnScriptPaused(object sender, UBScript.EventArgs.ScriptEventArgs e) {
            try {
                RefreshUI();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Scripts_OnScriptStopped(object sender, UBScript.EventArgs.ScriptEventArgs e) {
            try {
                RefreshUI();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Scripts_OnScriptStarted(object sender, UBScript.EventArgs.ScriptEventArgs e) {
            try {
                RefreshUI();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion // Script Events

        private void RefreshUI() {
            UIScriptList.ClearRows();
            var allScripts = UBLoader.FilterCore.Scripts.GetAll();
            foreach (var script in allScripts) {
                var isGlobalAutoLoad = UBLoader.FilterCore.Global.AutoLoadScripts.Value.Contains(script.Name);
                var isAccountAutoLoad = UBLoader.FilterCore.Account.AutoLoadScripts.Value.Contains(script.Name);
                var isCharacterAutoLoad = AutoLoadScripts.Value.Contains(script.Name);

                var row = UIScriptList.AddRow();
                ((HudStaticText)row[0]).Text = script.Name;
                ((HudStaticText)row[1]).Text = (isGlobalAutoLoad ? "Global" : (isAccountAutoLoad ? "Account" : (isCharacterAutoLoad ? "Character" : "None")));
                ((HudStaticText)row[2]).Text = script.CurrentState.ToString();
                ((HudPictureBox)row[3]).Image = 0x060011F8; // stop
            }

            PopulateAvailableScripts();
        }

        private void LoadScripts() {
            foreach (var script in AutoLoadScripts.Value) {
                try {
                    UBLoader.FilterCore.Scripts.StartScript(script);
                }
                catch (Exception ex) { Logger.LogException(ex); }
            }
        }

        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
            UB.MainView.view.VisibleChanged -= View_VisibleChanged;
            UIScriptList.Click -= UIScriptList_Click;

            UBLoader.FilterCore.Scripts.OnScriptStarted -= Scripts_OnScriptStarted;
            UBLoader.FilterCore.Scripts.OnScriptStopped -= Scripts_OnScriptStopped;
            UBLoader.FilterCore.Scripts.OnScriptPaused -= Scripts_OnScriptPaused;
            UBLoader.FilterCore.Scripts.OnScriptUnpaused -= Scripts_OnScriptUnpaused;
        }
    }
}
