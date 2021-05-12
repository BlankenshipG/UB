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
using Decal.Interop.Input;
using Antlr4.Runtime.Dfa;

namespace UtilityBelt.Tools {
    [Name("AutoThings")]
    [Summary("Automatically performs misc tasks")]
    [FullDescription(@"
Perform misc tasks to save on pack space and improve quality of life.
    ")]
    public class AutoThings : ToolBase {

        public AutoThings(UtilityBeltPlugin ub, string name) : base(ub, name) {
            //UB.Core.RenderFrame += Core_RenderFrame_Test;
        }

        public List<PropertyInfo[]> options = new List<PropertyInfo[]>();
        private Dictionary<string, ISetting> filterSettingsCache = new Dictionary<string, ISetting>();
        private string itemName = "";
        private UseType useType = 0;
        private CombatState combatState = 0;
        private AutoThingsState state;
        private TimerClass doThingsTimer_State;
        private TimerClass doThingsTimer_vTank;
        private int lastState;
        private bool vTankSameState;


        public override void Init() {
            base.Init();

            foreach (var setting in GetChildren()) {
                foreach (var cSetting in setting.GetChildren()) {
                    filterSettingsCache.Add(cSetting.Name, cSetting);
                }
            }


            UB.Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;

            doThingsTimer_vTank = new TimerClass();
            doThingsTimer_vTank.Timeout += doThingsTimer_vTankTimeout;
            doThingsTimer_vTank.Start(3000); // 15 fps max
        }


        #region Config

        [Summary("Enabled")]
        public Setting<bool> Enabled = new Setting<bool>(false);

        [Summary("TestEnabled")]
        public Setting<bool> TestEnabled = new Setting<bool>(false);

        [Summary("Combine")]
        public readonly Combine Combine = new Combine(false, false, false, false, false, false, false, false, false);

        [Summary("Combine")]
        public readonly CarveHearts CarveHearts = new CarveHearts(false, false);

        [Summary("RingKeys")]
        public readonly RingKeys RingKeys = new RingKeys(false);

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
                if (state == AutoThingsState.Running && e.Message.Type == 0xF7B0 && (int)e.Message["event"] == 0x01C7) {  // Use_Done
                    Logger.WriteToChat("Done using item");
                    DoneDoingThings();
                }
                else if (TestEnabled && state != AutoThingsState.HasItems && e.Message.Type == 0xF7B0 && (int)e.Message["event"] == 0x0022) {  // Use_Done
                    WorldObject itemWO = UB.Core.WorldFilter[(int)e.Message["item"]];
                    if (IsItemInList(itemWO.Name)) {
                        Logger.WriteToChat("found item in list");
                        if (CanDoThings()) {
                            state = AutoThingsState.HasItems;
                            Logger.WriteToChat("can do things");
                            doThingsTimer_State = new TimerClass();
                            doThingsTimer_State.Timeout += doThingsTimer_StateTimeout;
                            doThingsTimer_State.Start(1000 / 1); // 15 fps max
                            //GetKeyringWoByName(GetKeyringByKeyName(item));

                        }
                    }

                    else {
                        Logger.WriteToChat("did not find item in list");
                    }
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
            if (vTank.Instance.MacroEnabled && vTank.Instance.CurrentRulePriority == 0 | vTank.Instance.CurrentRulePriority == 61) {
                return false;
            }
            else if (!vTank.Instance.MacroEnabled && UB.Core.Actions.BusyState == 0) {
                return false;
            }
            return true;
        }

        private bool IsItemInList(string item) {

            foreach (var f in filterSettingsCache.Where(x => (bool)x.Value.GetValue() == true)) {
                //Logger.WriteToChat("CanDoThings: foreach... " + item.Key.ToString());
                if (Regex.Replace(f.Key, "(\\B[A-Z])", " $1") == item) {
                    return true;
                }
            }
            return false;
        }

        private void GetNextItem() {
            itemName = "";
            useType = 0;
            foreach (var f in filterSettingsCache.Where(x => (bool)x.Value.GetValue() == true)) {
                string item = Regex.Replace(f.Key, "(\\B[A-Z])", " $1");
                //Logger.WriteToChat("itemloop: " + itemName.ToString());

                if (f.Value.GetName().Contains("Combine") && Util.GetItemCountInInventoryByName(item) >= 2) {
                    Logger.WriteToChat("inside of combine");
                    itemName = item;
                    useType = UseType.Combine;
                }
                else if (f.Value.GetName().Contains("RingKeys") && Util.GetItemCountInInventoryByName(item) >= 1 &&
                    Util.GetItemCountInInventoryByName(GetKeyringByKeyName(item)) >= 1) {
                    Logger.WriteToChat("inside of RingKeys");
                    itemName = item;
                    useType = UseType.AutoRing;
                }
                else if (f.Value.GetName().Contains("CarveHeart") && Util.GetItemCountInInventoryByName(item) >= 1 &&
                    Util.GetItemCountInInventoryByName("Intricate Carving Tool") >= 1) {
                    Logger.WriteToChat("inside of CarveHeart");
                    itemName = item;
                    useType = UseType.AutoCarveHeart;
                }
            }
        }

        private bool CanDoThings() {
            foreach (var f in filterSettingsCache.Where(x => (bool)x.Value.GetValue() == true)) {
                string item = Regex.Replace(f.Key, "(\\B[A-Z])", " $1");
                //Logger.WriteToChat("itemloop: " + itemName.ToString());
                if (f.Value.GetName().Contains("Combine") && Util.GetItemCountInInventoryByName(item) >= 2) {
                    return true;
                }
                else if (f.Value.GetName().Contains("RingKeys") && Util.GetItemCountInInventoryByName(item) >= 1 &&
                    Util.GetItemCountInInventoryByName(GetKeyringByKeyName(item)) >= 1) {
                    return true;
                }
                else if (f.Value.GetName().Contains("CarveHeart") && Util.GetItemCountInInventoryByName(item) >= 1 &&
                    Util.GetItemCountInInventoryByName("Intricate Carving Tool") >= 1) {
                    return true;
                }
            }
            return false;
        }

        private string GetKeyringByKeyName(string key) {
            switch (key) {
                case "Aged Legendary Key":
                    return "Burning Sands Keyring";
                case "Mana Forge Key":
                    return "Black Coral Keyring";
            }
            return null;
        }
        private WorldObject GetKeyringByName(string item) {
            WorldObject returnWO = null;
            foreach (var invItem in UB.Core.WorldFilter.GetInventory()) {
                if (invItem.Name == item && CanHoldKeys(invItem)) {
                    returnWO = invItem;
                }
                else {
                    continue;
                }
            }
            UB.Core.WorldFilter.GetInventory().Dispose();
            return returnWO;
        }

        private bool CanHoldKeys(WorldObject keyring) {
            if (keyring.Values(LongValueKey.KeysHeld) >= 24) return false;
            if (keyring.Values(LongValueKey.UsesRemaining) <= 0) return false;
            return true;
        }

        private bool CanRemoveKeys(WorldObject keyring) {
            if (keyring.Values(LongValueKey.KeysHeld) >= 1) return true;
            return false;
        }


        private void DoneDoingThings() {
            if (TestEnabled) {
                Logger.WriteToChat("done doing things: test enabled");
                if (state == AutoThingsState.Running) {
                    Logger.WriteToChat("done doing things running");
                    GetNextItem();
                    if (CanDoThings()) {
                        state = AutoThingsState.CheckItems;
                        //GetNextItem();
                        //DoThings(itemName, useType);    
                    }
                    else {
                        itemName = "";
                        useType = 0;
                        state = AutoThingsState.Idle;
                        Logger.WriteToChat("done doing things");
                        Logger.WriteToChat("setting combatstate to " + combatState.ToString());
                        UB.Core.Actions.SetCombatMode(combatState);
                        combatState = 0;
                        vTank.Instance.Decision_UnLock(uTank2.ActionLockType.Navigation);
                        Logger.WriteToChat("UNSUBSCRIBING TO TIMEOUT");
                        doThingsTimer_State.Timeout -= doThingsTimer_StateTimeout;
                    }
                }
                else {
                    itemName = "";
                    useType = 0;
                    state = AutoThingsState.Idle;
                    Logger.WriteToChat("done doing things");
                    Logger.WriteToChat("setting combatstate to " + combatState.ToString());
                    UB.Core.Actions.SetCombatMode(combatState);
                    combatState = 0;
                    vTank.Instance.Decision_UnLock(uTank2.ActionLockType.Navigation);
                    doThingsTimer_State.Timeout -= doThingsTimer_StateTimeout;
                }
            }
        }

        private WorldObject GetObjectByNameAndMinKeysRemaining(string name, int minKeysRemaining) {
            WorldObject returnWO = null;
            foreach (var invItem in UB.Core.WorldFilter.GetInventory()) {
                if (invItem.Name == name && invItem.Values(LongValueKey.KeysHeld) >= minKeysRemaining) {
                    returnWO = invItem;
                }
                else {
                    continue;
                }
            }
            UB.Core.WorldFilter.GetInventory().Dispose();
            return returnWO;
        }

        private void DoThings(string item, UseType useT) {
            state = AutoThingsState.Running;
            switch (useT) {
                case UseType.Combine:
                    UB.Plugin.UB_UseItem(item, Util.WOSearchFlags.Inventory, false, item);
                    break;
                case UseType.AutoRing:
                    Logger.WriteToChat("itemINT: " + Util.FindObjectByName(item, Util.WOSearchFlags.Inventory, false, null).Id.ToString());
                    Logger.WriteToChat("keyringINT: " + GetKeyringByName(GetKeyringByKeyName(item)).Id.ToString());
                    UB.Core.Actions.ApplyItem(GetKeyringByName(GetKeyringByKeyName(item)).Id, Util.FindObjectByName(item, Util.WOSearchFlags.Inventory, false, null).Id);
                    break;
                case UseType.AutoCarveHeart:
                    Logger.WriteToChat("itemINT: " + Util.FindObjectByName(item, Util.WOSearchFlags.Inventory, false, null).Id.ToString());
                    Logger.WriteToChat("keyringINT: " + GetKeyringByName(GetKeyringByKeyName(item)).Id.ToString());
                    UB.Core.Actions.ApplyItem(Util.FindObjectByName("Intricate Carving Tool", Util.WOSearchFlags.Inventory, false, null).Id, Util.FindObjectByName(item, Util.WOSearchFlags.Inventory, false, null).Id);
                    break;
            }
        }

        private enum UseType { Combine = 0x0001, AutoRing = 0x0002, AutoCarveHeart = 0x0004}


        private enum AutoThingsState { Idle = 0x0001, CheckItems = 0x0002, HasItems = 0x0004, GoToPeace = 0x0008, Ready = 0x00016, Running = 0x0032}



        private void doThingsTimer_vTankTimeout(Timer Source) {
            if (TestEnabled) {
                int currentstate = vTank.Instance.CurrentRulePriority;
                if (lastState != currentstate) {
                    Logger.WriteToChat("changed states");
                    lastState = currentstate;
                    vTankSameState = false;
                }
                else {
                    vTankSameState = true;
                }
            }
        }

        private void doThingsTimer_StateTimeout(Timer Source) {
            if (TestEnabled) {
                 Logger.WriteToChat(state.ToString());
                 switch (state) {
                     case AutoThingsState.Idle:
                         break;
                    case AutoThingsState.CheckItems:
                        if (CanDoThings()) {
                            state = AutoThingsState.HasItems;
                        }
                        else {
                            state = AutoThingsState.Idle;
                        }
                        break;
                    case AutoThingsState.HasItems:
                         GetNextItem();
                         if (!string.IsNullOrEmpty(itemName) && !IsBusy() && vTankSameState) {
                             vTank.Instance.Decision_Lock(uTank2.ActionLockType.Navigation, TimeSpan.FromMilliseconds(10000));
                             state = AutoThingsState.GoToPeace;
                         }
                         break;
                     case AutoThingsState.GoToPeace:
                         if (UB.Core.Actions.CombatMode == CombatState.Peace) {
                             state = AutoThingsState.Ready;
                         }
                        else {
                            if (combatState == 0) {
                                combatState = UB.Core.Actions.CombatMode;
                            }
                            UB.Core.Actions.SetCombatMode(CombatState.Peace);
                        }
                         break;
                     case AutoThingsState.Ready:
                         Logger.WriteToChat("Item Name: " + itemName + " useType: " + useType);
                         DoThings(itemName, useType);
                         break;
                     case AutoThingsState.Running:
                         break;
                 }
             }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    if(doThingsTimer_State != null) {
                        doThingsTimer_State.Stop();
                        doThingsTimer_State = null;
                    }
                    if (doThingsTimer_vTank != null) {
                        doThingsTimer_vTank.Stop();
                        doThingsTimer_vTank = null;
                    }

                    UB.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }

    }
}
