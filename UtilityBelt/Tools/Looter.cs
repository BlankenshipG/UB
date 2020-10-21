using System;
using Decal.Adapter;
using Decal.Filters;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using VirindiViewService.Controls;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using UtilityBelt.Lib.Quests;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Chat;
using uTank2;
using Decal.Adapter.Wrappers;

namespace UtilityBelt.Tools {
    [Name("Looter")]
    public class Looter : ToolBase {


        private List<int> itemsInContainer = new List<int>();
        DateTime lastOpenAttempt = DateTime.UtcNow;
        DateTime lastCloseAttempt = DateTime.UtcNow;
        bool containerOpen;
        bool scanning = false;
        bool movingItem = false;
        bool running = false;
        bool lootAll = false;
        int containerType = 0;
        int lastState = 0;
        bool nearMyCorpse = false;
        bool doneLootingMyCorpse = false;
        int targetItem = 0;
        int myCorpse = 0;
        bool looting = false;
        bool readyToLoot = false;
        private List<int> containerItems = new List<int>();
        private List<int> lootItems = new List<int>();
        private int itemsInContainerCount = 0;
        int containerID;
        //private bool EnableCorpses = false;


        #region /ub looter
        [Summary("select an item and run this command to see best iron/granite combination")]
        [Usage("/ub looter")]
        [CommandPattern("looter", @"^ *(?<nothing>.*)$")]
        public void ListLooter(string cmd, Match args) {
            try {
                Logger.WriteToChat("running: " + running.ToString());
                Logger.WriteToChat("containerOpen: " + containerOpen.ToString());
                Logger.WriteToChat("containerItems: " + containerItems.Count().ToString());
                Logger.WriteToChat("vtankBusy: " + VtankBusy().ToString());
                Logger.WriteToChat("looting: " + looting.ToString());
                Logger.WriteToChat("doneLootingMyCorpse: " + doneLootingMyCorpse.ToString());
                Logger.WriteToChat("myCorpse: " + myCorpse.ToString());
                Logger.WriteToChat("UB.Core.Actions.BusyState: " + UB.Core.Actions.BusyState.ToString());
                Logger.WriteToChat("TargetItem: " + targetItem);
                Logger.WriteToChat("TargetItemName: " + UB.Core.WorldFilter[targetItem].Name.ToString());


                //TinkerJobManager.GetGraniteIron(double maxDamage, double variance) {


                //tinkerJobManager.ScanInventory();


                //int diff = tinkerCalc.GetDifficulty(.99, 67);
                //int count = 0;
                //
                //foreach (int m in salvageToBeApplied) {
                //    tinkCount++;
                //    //Logger.WriteToChat("tink #: " + tinkCount);
                //    tinkerCalc.GetRequiredSalvage(diff, m, storedTargetItem, tinkCount);
                //}
            }
            catch (Exception ex) {
                Logger.WriteToChat(ex.Message);
            }
        }
        #endregion

        [Summary("EnableChests")]
        [DefaultValue(false)]
        public bool EnableChests {
            get { return (bool)GetSetting("EnableChests"); }
            set { UpdateSetting("EnableChests", value); }
        }

        [Summary("EnableCorpses")]
        [DefaultValue(false)]
        public bool EnableCorpses {
            get { return (bool)GetSetting("EnableCorpses"); }
            set { UpdateSetting("EnableCorpses", value); }
        }

        [Summary("EnableMyCorpse")]
        [DefaultValue(false)]
        public bool EnableMyCorpse {
            get { return (bool)GetSetting("EnableMyCorpse"); }
            set { UpdateSetting("EnableMyCorpse", value); }
        }

        public Looter(UtilityBeltPlugin ub, string name) : base(ub, name) {
            UB.Core.RenderFrame += Core_RenderFrame;
        }


        public override void Init() {
            try {
                base.Init();
                UB.Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;
                //CoreManager.Current.WorldFilter.ChangeObject += new EventHandler<ChangeObjectEventArgs>(WorldFilter_ChangeObject);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }


        private void EchoFilter_ServerDispatch(object sender, Decal.Adapter.NetworkMessageEventArgs e) {
            try {
                //Logger.WriteToChat(e.Message.Type.ToString());
                switch (e.Message.Type) {
                    case 0xF7B0: //containerOpened
                        switch (e.Message.Value<int>("event")) {
                            case 0x0196:
                                //do nothing if not enabled
                                if (!EnableChests && !EnableCorpses && !EnableMyCorpse) {
                                    break;
                                }

                                //if container is open, start checking things
                                if (!containerOpen) {
                                    Logger.Debug("opened container");
                                    containerID = e.Message.Value<int>("container");
                                    if (containerID == UB.Core.CharacterFilter.Id) {
                                        break;
                                    }

                                    //store container things
                                    itemsInContainerCount = e.Message.Value<int>("itemCount");
                                    Logger.WriteToChat("Items in Chest: " + itemsInContainerCount.ToString());

                                    var items = e.Message.Struct("items");
                                    for (int i = 0; i < itemsInContainerCount; i++){
                                        Logger.WriteToChat(items.Struct(i).Value<int>("item").ToString());
                                        containerItems.Add(items.Struct(i).Value<int>("item"));
                                    }
                                    Logger.WriteToChat("containerItems: " + containerItems.Count().ToString());
                                    Logger.WriteToChat("itemsInContainerCount: " + itemsInContainerCount.ToString());
                                    WorldObject containerWO = UB.Core.WorldFilter[containerID];

                                    //determine type of object I'm opening
                                    int containerType = GetContainerType();

                                    if (EnableChests && containerType == 1) {
                                        Logger.WriteToChat("ContainerType: Chest");
                                    }
                                    else if (EnableMyCorpse && containerType == 2) {
                                        Logger.WriteToChat("ContainerType: myCorpse");
                                        lootAll = true;
                                    }
                                    else if (EnableCorpses && containerType == 3) {
                                        Logger.WriteToChat("ContainerType: Corpse");
                                    }
                                    else {
                                        break;
                                    }

                                    Logger.WriteToChat("doing things");
                                    running = true;
                                    containerOpen = true;
                                    looting = true;
                                }
                                break;
                            case 0x0052: //container closed
                                int closedObj = e.Message.Value<int>("object");
                                if (containerOpen) {
                                    Logger.WriteToChat("container closed");
                                    DoneLooting();
                                    if (closedObj == myCorpse) {
                                        UnLockThings();
                                        //UBHelper.vTank.Instance.Decision_UnLock(ActionLockType.ItemUse);
                                        //UBHelper.vTank.Instance.Decision_UnLock(ActionLockType.Navigation);
                                    }
                                }
                                break;
                            case 0x0022: //object moved
                                int objectInContainer = 0;
                                objectInContainer = e.Message.Value<int>("item");
                                if (running && movingItem && objectInContainer == targetItem) {
                                    Logger.WriteToChat("Moved Item: " + objectInContainer);
                                    movingItem = false;
                                    containerItems.Remove(targetItem);
                                }
                                break;
                        }
                        break;

                    case 0xF747: //object deleted
                        int delObj = e.Message.Value<int>("object");
                        if (delObj == myCorpse) {
                            Logger.WriteToChat("corpse deleted");
                            doneLootingMyCorpse = false;
                            myCorpse = 0;
                        }
                        break;
                    case 0xF745: //items on corpse
                        //if (running && containerOpen) {
                        //    Logger.WriteToChat("found " + e.Message.Value<int>("object").ToString() + " on corpse");
                        //    containerItems.Add(e.Message.Value<int>("object"));
                        //}
                        break;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void WorldFilter_ChangeObject(object sender, ChangeObjectEventArgs e) {
            try {
                if (running && movingItem && e.Changed.Id == targetItem) {
                    Logger.Debug("item is now in my inventory");
                    movingItem = false;
                    containerItems.Remove(targetItem);
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void LockThings(int ms) {
            UBHelper.vTank.Instance.Decision_Lock(ActionLockType.BuffCastRecast, TimeSpan.FromMilliseconds(ms));
            UBHelper.vTank.Instance.Decision_Lock(ActionLockType.CastDrainRing, TimeSpan.FromMilliseconds(ms));
            UBHelper.vTank.Instance.Decision_Lock(ActionLockType.CorpseOpenAttempt, TimeSpan.FromMilliseconds(ms));
            UBHelper.vTank.Instance.Decision_Lock(ActionLockType.MeleeAttackShot, TimeSpan.FromMilliseconds(ms));
            UBHelper.vTank.Instance.Decision_Lock(ActionLockType.Navigation, TimeSpan.FromMilliseconds(ms));
            UBHelper.vTank.Instance.Decision_Lock(ActionLockType.WarSpellLockedOut, TimeSpan.FromMilliseconds(ms));
        }

        private void UnLockThings() {
            if (UBHelper.vTank.Instance.Decision_IsLocked(ActionLockType.BuffCastRecast)){
                UBHelper.vTank.Instance.Decision_UnLock(ActionLockType.BuffCastRecast);
            }
            if (UBHelper.vTank.Instance.Decision_IsLocked(ActionLockType.CastDrainRing)){
                UBHelper.vTank.Instance.Decision_UnLock(ActionLockType.CastDrainRing);
            }
            if (UBHelper.vTank.Instance.Decision_IsLocked(ActionLockType.CorpseOpenAttempt)){
                UBHelper.vTank.Instance.Decision_UnLock(ActionLockType.CorpseOpenAttempt);
            }
            if (UBHelper.vTank.Instance.Decision_IsLocked(ActionLockType.MeleeAttackShot)){
                UBHelper.vTank.Instance.Decision_UnLock(ActionLockType.MeleeAttackShot);
            }
            if (UBHelper.vTank.Instance.Decision_IsLocked(ActionLockType.Navigation)){
                UBHelper.vTank.Instance.Decision_UnLock(ActionLockType.Navigation);
            }
            if (UBHelper.vTank.Instance.Decision_IsLocked(ActionLockType.WarSpellLockedOut)){
                UBHelper.vTank.Instance.Decision_UnLock(ActionLockType.WarSpellLockedOut);
            }
        }

        private int GetContainerType() {
            containerType = 0;
            WorldObject containerWO = UB.Core.WorldFilter[containerID];
            switch (containerWO.ObjectClass) {
                case ObjectClass.Container:
                    containerType = 1;
                    break;
                case ObjectClass.Corpse:
                    if (containerWO.Name == string.Concat("Corpse of ", UB.Core.CharacterFilter.Name)) {
                        containerType = 2;
                    }
                    else {
                        if (containerWO.Values(LongValueKey.HookType, 0) >= 1) {
                            Logger.WriteToChat("has a hook");
                            break;
                        }
                        containerType = 3;
                    }
                    break;
            }
            return containerType;
        }

        private void DoneLooting() {
            itemsInContainer.Clear();
            containerItems.Clear();
            itemsInContainerCount = 0;
            containerOpen = false;
            scanning = false;
            movingItem = false;
            running = false;
            lootAll = false;
            nearMyCorpse = false;
            looting = false;
            readyToLoot = false;
            containerType = 0;
            lastState = 0;
            targetItem = 0;
            myCorpse = 0;
            containerID = 0;
            lastOpenAttempt = DateTime.UtcNow;
            lastCloseAttempt = DateTime.UtcNow;
        }

        private List<int> GetLootItems() {
            try {
                Logger.WriteToChat("getting loot items");
                foreach (int item in containerItems) {
                    if (lootAll) {
                        // do nothing
                        Logger.WriteToChat("looting all");
                        readyToLoot = true;
                        return containerItems;
                    }
                    else {
                        Logger.WriteToChat("test");
                        var result = uTank2.PluginCore.PC.FLootPluginClassifyImmediate(item);
                        Logger.WriteToChat(result.SimpleAction.ToString());
                        if (!result.IsKeep && !result.IsKeepUpTo) {
                            continue;
                        }
                    }
                    Logger.Debug("want to loot: " + item.ToString());
                    lootItems.Add(item);
                    Logger.WriteToChat("made it past stuff");
                }
                //Logger.WriteToChat("I want to loot: " + containerItems.Count().ToString());

                readyToLoot = true;
                return lootItems;
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                return null;
            }
        }

        public bool CorpseIsNear() {
            using (var landscape = CoreManager.Current.WorldFilter.GetLandscape()) {
                foreach (WorldObject wo in landscape) {
                    if (wo.ObjectClass == ObjectClass.Corpse &&
                        wo.Name == string.Concat("Corpse of ", UB.Core.CharacterFilter.Name)) {
                        if (!nearMyCorpse && Util.GetDistance(wo.Coordinates(), UB.Core.WorldFilter[UB.Core.CharacterFilter.Id].Coordinates()) <= 4) {
                            myCorpse = wo.Id;
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool VtankBusy() {
            int result = 0;
            int.TryParse(UBHelper.vTank.Instance.CurrentRulePriority.ToString(), out result);
            if (result == 5 || result == 3) {
                //result == 34 || attacking
                return true;
            }
            return false;
        }

        private int GetNextItem() {
            if (containerItems.Count > 0) {
                return containerItems.First();
            }
            return 0;
        }

        private void lootItem(int item) {
             movingItem = true;
             Logger.Debug("Moving " + item + " to " + CoreManager.Current.CharacterFilter.Id);
             CoreManager.Current.Actions.MoveItem(item, CoreManager.Current.CharacterFilter.Id);
        }


        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                //unlock vtank actions if need to recharge/attack
                if (EnableMyCorpse && CorpseIsNear() && VtankBusy()) {
                    Logger.WriteToChat("vtank busy");
                    UnLockThings();
                    return;
                }

                // if near my corpse, lock nav
                if (EnableMyCorpse && !containerOpen && CorpseIsNear() && !doneLootingMyCorpse) {
                    if (!UBHelper.vTank.Instance.Decision_IsLocked(ActionLockType.Navigation)) {
                        Logger.WriteToChat("locking nav");
                        UBHelper.vTank.Instance.Decision_Lock(ActionLockType.Navigation, TimeSpan.FromMilliseconds(500));
                    }

                    //only open corse if the container is not already open and vtank is not busy
                    if (!containerOpen && !VtankBusy() && UB.Core.Actions.BusyState == 0) {
                        //Logger.WriteToChat("opening corpse");
                        //Logger.WriteToChat("lastOpenAttempt - DateTime.UtcNow: " + (lastOpenAttempt - DateTime.UtcNow).Milliseconds.ToString());
                        Logger.WriteToChat("DateTime.UtcNow - lastOpenAttempt: " + (DateTime.UtcNow - lastOpenAttempt).Milliseconds.ToString());
                        //Logger.WriteToChat((lastOpenAttempt - DateTime.UtcNow).TotalMilliseconds.ToString());
                        if (DateTime.UtcNow - lastOpenAttempt > TimeSpan.FromMilliseconds(250)) {
                            Logger.WriteToChat("resetting lastopenattempt");
                            Logger.WriteToChat("opening the corpse");
                            Logger.WriteToChat("myCorpse: " + myCorpse.ToString());
                            //Logger.WriteToChat("locking itemuse");
                            LockThings(1000);
                            //UBHelper.vTank.Instance.Decision_Lock(ActionLockType.ItemUse, TimeSpan.FromSeconds(1));
                            UB.Core.Actions.UseItem(myCorpse, 0);
                            lastOpenAttempt = DateTime.UtcNow;
                        }
                    }
                }


                    //scan items on corpse
                if (running && containerOpen && containerItems.Count() > 0 && UB.Core.Actions.BusyState == 0 && !VtankBusy()) {
                    //Logger.WriteToChat("scanner: 1");

                    if (!readyToLoot && containerItems.Count() == itemsInContainerCount) {
                        Logger.WriteToChat("scanner: 2");
                        if (!scanning) {
                            scanning = true;
                            Logger.WriteToChat("scanner: 3");
                            Logger.WriteToChat("scanning items");
                            new Assessor.Job(UB.Assessor, ref containerItems, (_) => { }, () => {
                                //itemsToId.Remove(itemsToId.First());
                                scanning = false;
                                GetLootItems();
                            });
                        }
                        Logger.WriteToChat("done scanning");
                    }
                    if (EnableMyCorpse && containerOpen && readyToLoot && !VtankBusy()) {
                        targetItem = GetNextItem();
                        if (targetItem != 0 && !movingItem) {
                            Logger.WriteToChat("looting items");
                            lootItem(targetItem);
                        }
                    }
                }
                else if (running && containerOpen && !VtankBusy() && !doneLootingMyCorpse && containerItems.Count() <= 0 && UB.Core.Actions.BusyState == 0) {
                    Logger.WriteToChat("Looter: Done Looting");
                    if (!doneLootingMyCorpse) {
                        if (containerType == 2) {
                            if (DateTime.UtcNow - lastCloseAttempt > TimeSpan.FromMilliseconds(1000)) {
                                lastCloseAttempt = DateTime.UtcNow;
                                Logger.WriteToChat("closing corpse");
                                UB.Core.Actions.UseItem(myCorpse, 0);
                                doneLootingMyCorpse = true;
                            }
                        UnLockThings();
                        }
                    }
                }
                if (EnableChests && containerOpen && readyToLoot && !VtankBusy()) {
                    if (lootItems.Count() > 0) {
                        targetItem = GetNextItem();
                        if (targetItem != 0 && !movingItem) {
                            Logger.WriteToChat("looting items");
                            lootItem(targetItem);
                        }
                    }
                    else {
                        Logger.WriteToChat("nothing to loot");
                        DoneLooting();
                    }
                }
                                             
                if (EnableMyCorpse) {
                    if (lastState != UBHelper.vTank.Instance.CurrentRulePriority) {
                        Logger.WriteToChat("vtank state changed from " + lastState + " to " + UBHelper.vTank.Instance.CurrentRulePriority);
                        lastState = UBHelper.vTank.Instance.CurrentRulePriority;
                    }
                }


                //if (DateTime.UtcNow - lastOpenAttempt > TimeSpan.FromMilliseconds(1000)) {
                //    Logger.WriteToChat("lastOpenAttempt - DateTime.UtcNow: " + (lastOpenAttempt - DateTime.UtcNow).ToString());
                //    Logger.WriteToChat("timeSpan: " + TimeSpan.FromMilliseconds(1000).ToString());
                //    lastOpenAttempt = DateTime.UtcNow;
                //    Logger.WriteToChat(TimeSpan.FromMilliseconds(1000).ToString());
                //    Logger.WriteToChat("been 1000 seconds, retrying");
                //}
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }



        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {

                    UB.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}
