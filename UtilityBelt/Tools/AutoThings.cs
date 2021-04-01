using System;
using Decal.Adapter;
using Decal.Filters;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Chat;
using System.Reflection;
using UtilityBelt.Lib.Settings.Chat;
using UBLoader.Lib.Settings;
using UBHelper;
using System.Runtime;
using Decal.Adapter.Wrappers;
using System.Linq;
using System.Security.Policy;

namespace UtilityBelt.Tools {
    [Name("AutoThings")]
    [Summary("Automatically performs misc tasks")]
    [FullDescription(@"
Perform misc tasks to save on pack space and improve quality of life.
    ")]
    public class AutoThings : ToolBase {

        public AutoThings(UtilityBeltPlugin ub, string name) : base(ub, name) {
            UB.Core.RenderFrame += Core_RenderFrame_Test;
        }

        public List<PropertyInfo[]> options = new List<PropertyInfo[]>();
        private Dictionary<string, ISetting> filterSettingsCache = new Dictionary<string, ISetting>();
        private int lastState;
        private DateTime thingsTimestamp = DateTime.MinValue;
        private string itemName = "";
        private UseType useType = 0;
        private CombatState combatState;
        bool running;


        public override void Init() {
            base.Init();

            foreach (var setting in GetChildren()) {
                foreach (var cSetting in setting.GetChildren()) {
                    filterSettingsCache.Add(cSetting.Name, cSetting);
                }
            }
        }


        #region Config

        [Summary("Enabled")]
        public Setting<bool> Enabled = new Setting<bool>(false);

        [Summary("Combine")]
        public readonly Combine Combine = new Combine(false, false, false);

        #endregion

        #region Commands

        [Summary("Filter or unfilter all chat messages")]
        [Usage("/ub chatfilter (recharge|otherscast|youcast|misc|attackonyou|attackontarget|all|test) (true|false)")]
        [Example("/ub chatfilter recharge true", "filters all recharge group chat messages")]
        [CommandPattern("dothings", @"^ *(?<option>(golempoop)) (?<toggle>(true|false))$", true)]
        public void FilterAllCommand(string command, Match args) {
            var option = args.Groups["option"].Value.ToLower();
            var toggle = args.Groups["toggle"].Value.ToLower();
            bool.TryParse(toggle, out bool toggleBool);

            if (option == "all") {
                foreach (var setting in GetChildren()) {
                    if (setting.HasChildren())
                        UpdateFieldSettings(setting.GetChildren(), toggleBool);
                }
            }
            else {
                var setting = Settings.GetSetting($"ChatFilter.{option}");
                UpdateFieldSettings(setting.GetChildren(), toggleBool);
            }
        }

        #endregion

        private void ChatHandler_ChatBoxMessage(object sender, MyBaseEventArgs e) {
            try {
                if (filterSettingsCache.ContainsKey(e.ChatMessageType.ToString()) && (bool)filterSettingsCache[e.ChatMessageType.ToString()].GetValue() == true)
                    e.DecalChatEvent.Eat = true;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        private void EchoFilter_ServerDispatch(object sender, NetworkMessageEventArgs e) {
            try {
                if (e.Message.Type == 0xF7B0 && (int)e.Message["event"] == 0x01C7) {  // Use_Done
                    Logger.WriteToChat("Use item");
                    DoneDoingThings();
                }

            }
            catch (Exception ex) { Logger.Debug(ex.ToString()); }
        }

        public void UpdateFieldSettings(IEnumerable<ISetting> settings, bool filter) {
            foreach (ISetting setting in settings) {
                setting.SetValue(filter);
            }
        }

        public bool IsBusy() {
            // 0 Idle
            // 3 RechargeSelf
            // 5 BuffSelf
            // 18 OpenDoor
            // 33 Attack
            // 47 open corpse
            // 49 CorpseWait
            // 61 Navigate
            //
            if (vTank.Instance.MacroEnabled && vTank.Instance.CurrentRulePriority == 0 | vTank.Instance.CurrentRulePriority == 55) {
                return false;
            }
            else if (!vTank.Instance.MacroEnabled && UB.Core.Actions.BusyState == 0) {
                return false;
            }
            return true;
        }

        public bool CheckCanDoThings() {
            itemName = "";
            //
            foreach(var item in filterSettingsCache.Where(x => (bool)x.Value.GetValue() == true)) {
                Logger.WriteToChat("CanDoThings: foreach... " + item.Key.ToString());
                if (item.Value.GetName().Contains("Combine") && Util.GetItemCountInInventoryByName(Regex.Replace(item.Key, "(\\B[A-Z])", " $1")) >= 2) {
                    itemName = Regex.Replace(item.Key, "(\\B[A-Z])", " $1");
                    useType = UseType.Combine;
                    Logger.WriteToChat("Have enough to combine " + item.Key);
                    return true;
                }
            }
            return false;
        }

        private void DoneDoingThings() {

            UB.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
            itemName = "";
            useType = 0;

            if (Enabled && CheckCanDoThings() && !string.IsNullOrEmpty(itemName)) {
                DoThings(itemName, useType);
            }
            else {
                UB.Core.Actions.SetCombatMode(combatState);
                running = false;
            }
        }

        private void DoThings(string item, UseType useT) {
            running = true;
            UB.Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;
            switch (useT) {
                case UseType.Combine:
                    UB.Plugin.UB_UseItem(item, Util.WOSearchFlags.Inventory, false, item);
                    break;
            }
        }

        private enum UseType { Combine = 0x0001, AutoRing = 0x0002, AutoCarve = 0x0004}

        public void Core_RenderFrame_Test(object sender, EventArgs e) {
            if (Enabled && !running) {
                if (DateTime.UtcNow - thingsTimestamp > TimeSpan.FromMilliseconds(3000)) {
                    if (!IsBusy() && CheckCanDoThings() && !string.IsNullOrEmpty(itemName)) {
                        Logger.WriteToChat("should be running");
                        combatState = UB.Core.Actions.CombatMode;
                        Logger.WriteToChat("after combat");
                        vTank.Instance.Decision_Lock(uTank2.ActionLockType.Navigation, TimeSpan.FromMilliseconds(5000));
                        Logger.WriteToChat("after nav lock");
                        UB.Core.Actions.SetCombatMode(CombatState.Peace);
                        Logger.WriteToChat("combining " + itemName);
                        DoThings(itemName, useType);
                    }
                    thingsTimestamp = DateTime.UtcNow;
                }
            }

            //    int currentState = vTank.Instance.CurrentRulePriority;
            //if (vTank.Instance.MacroEnabled && lastState != currentState) {
            //    if (!IsBusy()) {
            //        Logger.WriteToChat(vTank.Instance.CurrentRulePriority.ToString());
            //    }
            //    else {
            //        Logger.WriteToChat("last state: " + lastState.ToString());
            //        Logger.WriteToChat("current state: " + vTank.Instance.CurrentRulePriority.ToString());
            //        Logger.WriteToChat("current friendly name: " + vTank.Instance.LogicObject.LastExecutedRule.FriendlyName);
            //    }
            //    lastState = currentState;
            //}
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UB.Core.RenderFrame -= Core_RenderFrame_Test;
                    UB.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }

    }
}
