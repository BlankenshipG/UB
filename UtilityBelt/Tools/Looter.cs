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


        private List<int> itemsToId = new List<int>();
        private List<int> scannedItems = new List<int>();
        bool readyToScan = false;
        bool scanning = false;
        bool chestOpen = false;
        bool movingItem = false;
        bool running = false;
        bool looting = false;
        int targetItem = 0;
        private List<int> lootItems = new List<int>();
        private VTClassic.LootCore lootProfile;
        private int itemsInContainer = 0;
        DateTime lastLootScan;
        private bool EnableCorpses = false;


        [Summary("EnableChests")]
        [DefaultValue(false)]
        public bool EnableChests {
            get { return (bool)GetSetting("EnableChests"); }
            set { UpdateSetting("EnableChests", value); }
        }

        //[Summary("EnableCorpses")]
        //[DefaultValue(false)]
        //public bool EnableCorpses {
        //    get { return (bool)GetSetting("EnableCorpses"); }
        //    set { UpdateSetting("EnableCorpses", value); }
        //}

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
            base.Init();
            UB.Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;
            CoreManager.Current.WorldFilter.ChangeObject += new EventHandler<ChangeObjectEventArgs>(WorldFilter_ChangeObject);
        }


        private void EchoFilter_ServerDispatch(object sender, Decal.Adapter.NetworkMessageEventArgs e) {
            try {
                //Logger.WriteToChat(e.Message.Type.ToString());
                switch (e.Message.Type) {
                    case 0xF7B0:
                        switch (e.Message.Value<int>("event")) {
                            case 0x0196:
                                if (!EnableChests && !EnableCorpses && !EnableMyCorpse) break;
                                if (!chestOpen) {
                                    Logger.Debug("opened chest");
                                    itemsToId.Clear();
                                    itemsInContainer = e.Message.Value<int>("itemCount");
                                    Logger.Debug("Items in Chest: " + itemsInContainer.ToString());
                                    int containerID = e.Message.Value<int>("container");
                                    //Logger.WriteToChat(containerID.ToString());
                                    WorldObject containerWO = UB.Core.WorldFilter[containerID];
                                    //Logger.WriteToChat(containerWO.Name.ToString());
                                    //Logger.WriteToChat("Corpse of " + UB.Core.CharacterFilter.Name);
                                    if (EnableChests && containerWO.ObjectClass == ObjectClass.Container) {
                                        Logger.Debug("chest");
                                        if (containerWO.Values(LongValueKey.HookType, 0) >= 1) {
                                            Logger.WriteToChat("has a hook");
                                            break;
                                        }
                                    }

                                    if (!EnableMyCorpse && containerWO.Name == string.Concat("Corpse of ",UB.Core.CharacterFilter.Name)) {
                                        break;
                                    }
                                    if (EnableMyCorpse && containerWO.Name == string.Concat("Corpse of ", UB.Core.CharacterFilter.Name)) {
                                        Logger.Debug("Opened My Corpse");
                                    }
                                    //GetContainerItems(e.Message.Value<int>("container"));
                                    chestOpen = true;
                                    running = true;
                                }
                                break;
                            case 0x0052:
                                if (chestOpen) {
                                    Logger.Debug("closed chest");
                                    itemsToId.Clear();
                                    lootItems.Clear();
                                    itemsInContainer = 0;
                                    chestOpen = false;
                                    readyToScan = false;
                                    scanning = false;
                                    movingItem = false;
                                    running = false;
                                    targetItem = 0;
                                }
                                break;
                        }
                        break;

                    case 0xF745:
                        if (chestOpen) {
                            //Logger.WriteToChat("add item to be scanned");
                            itemsToId.Add(e.Message.Value<int>("object"));
                            //Logger.WriteToChat("items to id: " + itemsToId.Count().ToString());
                            //Logger.WriteToChat(CoreManager.Current.WorldFilter[e.Message.Value<int>("object")].Name.ToString());
                        }
                        break;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void WorldFilter_ChangeObject(object sender, ChangeObjectEventArgs e) {
            try {
                if (movingItem) {
                    //Logger.WriteToChat(e.Changed.Id.ToString());
                    //Logger.WriteToChat(e.Changed.Name.ToString());
                    if (e.Changed.Id == targetItem && e.Changed.Container == CoreManager.Current.CharacterFilter.Id) {
                        //Logger.WriteToChat("looted the item successfully");
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }


        private void GetContainerItems(int containerId) {
            itemsToId.Clear();
            Logger.Debug("count: " + itemsToId.Count());
            if (CoreManager.Current.WorldFilter[containerId].ObjectClass == ObjectClass.Container &&
                CoreManager.Current.WorldFilter[containerId].Values(LongValueKey.Slot) < 0) {
                using (var inv = CoreManager.Current.WorldFilter.GetByContainer(containerId)) {
                    foreach (WorldObject wo in inv) {
                        //itemsToId.Add(wo.Id);
                        //Logger.WriteToChat(wo.Name);
                    }
                    readyToScan = true;
                }
            }
        }

        private List<int> GetLootItems() {
            //if (!EnableLooting) {
            //    return null;
            //}
            lootItems.Clear();
            looting = true;
            //Logger.WriteToChat("scanned item count:" + scannedItems.Count());
            foreach (int item in scannedItems) {
                //Logger.WriteToChat("scanned item: " + item.ToString());
                //uTank2.LootPlugins.GameItemInfo itemInfo = uTank2.PluginCore.PC.fwordl(item);
                //uTank2.LootPlugins.GameItemInfo itemInfo = uTank2.PluginCore.PC.FWorldTracker_GetWithVendorObjectTemplateID(item.Id);

                var result = uTank2.PluginCore.PC.FLootPluginClassifyImmediate(item);
                //Logger.WriteToChat(result.SimpleAction.ToString());

                if (!result.IsKeep) {
                    continue;
                }

                Logger.Debug("looting: " + item.ToString());
                lootItems.Add(item);
                //Logger.WriteToChat(CoreManager.Current.WorldFilter[item].ToString());
                //Logger.WriteToChat("looting " + CoreManager.Current.WorldFilter[item].Name);
            }
            return lootItems;
        }



        private void Core_RenderFrame(object sender, EventArgs e) {
            //Logger.WriteToChat(chestOpen.ToString());
            if (chestOpen && itemsToId.Count() == itemsInContainer) {
                //Logger.WriteToChat("equal");
                readyToScan = true;
            }

            if (readyToScan && !scanning) {
                scannedItems.Clear();
                foreach (var item in itemsToId) {
                    //Logger.WriteToChat(CoreManager.Current.WorldFilter[item].Name.ToString());
                }
                //Logger.WriteToChat("scanning");
                scanning = true;
                new Assessor.Job(UB.Assessor, ref itemsToId, (_) => { }, () => {
                    //itemsToId.Remove(itemsToId.First());
                    foreach (var item in itemsToId) {
                        scannedItems.Add(item);
                    }
                    itemsToId.Clear();
                    readyToScan = false;
                    scanning = false;
                    GetLootItems();
                });
            }

            if (lootItems.Count() >= 1 && !movingItem && chestOpen) {
                targetItem = lootItems.First();
                movingItem = true;
                Logger.Debug("Moving " + targetItem + " to " + CoreManager.Current.CharacterFilter.Id);
                UB.Core.WorldFilter.ChangeObject += new EventHandler<ChangeObjectEventArgs>(WorldFilter_ChangeObject);
                CoreManager.Current.Actions.MoveItem(targetItem, CoreManager.Current.CharacterFilter.Id);
            }

            if (!scanning && movingItem && targetItem != 0 && lootItems.Count() > 0 &&
                lastLootScan - DateTime.Now >= TimeSpan.FromMilliseconds(250)) {
                lastLootScan = DateTime.Now;
                //vendorTimestamp = DateTime.UtcNow - TimeSpan.FromMilliseconds(UB.AutoVendor.TriesTime - 250);
                scanning = true;
                new Assessor.Job(UB.Assessor, ref lootItems, (_) => { }, () => {
                    targetItem = lootItems.First();
                    scanning = false;
                });
            }

            if (running && targetItem != 0 && UB.Core.WorldFilter[targetItem].Values(LongValueKey.Container) == UB.Core.CharacterFilter.Id) {
                Logger.Debug("item is now in my inventory");
                movingItem = false;
                lootItems.Remove(targetItem);
            }


            if (running && looting && lootItems.Count() <= 0 && chestOpen && itemsToId.Count() <= 0 ) {
                Logger.WriteToChat("Looter: Done Looting");
                running = false;
                looting = false;
            }
        }



        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {

                    UB.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
                    UB.Core.WorldFilter.ChangeObject -= WorldFilter_ChangeObject;
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}
