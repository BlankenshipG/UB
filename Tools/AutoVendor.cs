using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using UtilityBelt.Lib.VendorCache;
using UtilityBelt.Views;
using VirindiViewService.Controls;

namespace UtilityBelt.Tools {
    public class AutoVendor : IDisposable {
        private const int MAX_VENDOR_BUY_COUNT = 5000;
        private const int PYREAL_STACK_SIZE = 25000;
        private DateTime lastThought = DateTime.MinValue;
        private DateTime lastEvent = DateTime.MinValue;
        private DateTime lastVendorAction = DateTime.MinValue;
        private DateTime vendorOpened = DateTime.MinValue;

        private bool disposed;
        private bool needsVendoring = false;
        private object lootProfile;
        private bool needsToBuy = false;
        private bool needsToSell = false;
        private int vendorId = 0;
        private string vendorName = "";
        private bool waitingForIds = false;
        private DateTime lastIdSpam = DateTime.MinValue;
        private readonly List<int> itemsToId = new List<int>();

        private int expectedPyreals = 0;
        private readonly Dictionary<int, int> myPyreals = new Dictionary<int, int>();
        private readonly Dictionary<int, int> pendingBuy = new Dictionary<int, int>();
        private readonly List<int> pendingSell = new List<int>();

        HudCheckBox UIAutoVendorEnable { get; set; }
        HudCheckBox UIAutoVendorTestMode { get; set; }
        HudCheckBox UIAutoVendorShowMerchantInfo { get; set; }
        HudCheckBox UIAutoVendorThink { get; set; }
        HudCheckBox UIAutoVendorOnlyFromMainPack { get; set; }
        HudHSlider UIAutoVendorSpeed { get; set; }
        HudStaticText UIAutoVendorSpeedText { get; set; }
        HudHSlider UIAutoVendorTries { get; set; }
        HudStaticText UIAutoVendorTriesText { get; set; }

        public AutoVendor() {
            try {
                Directory.CreateDirectory(Path.Combine(Util.GetPluginDirectory(), "autovendor"));
                Directory.CreateDirectory(Path.Combine(Util.GetCharacterDirectory(), "autovendor"));
                Directory.CreateDirectory(Path.Combine(Util.GetServerDirectory(), "autovendor"));

                UIAutoVendorSpeedText = Globals.MainView.view != null ? (HudStaticText)Globals.MainView.view["AutoVendorSpeedText"] : new HudStaticText();
                UIAutoVendorTriesText = Globals.MainView.view != null ? (HudStaticText)Globals.MainView.view["AutoVendorTriesText"] : new HudStaticText();

                UIAutoVendorEnable = Globals.MainView.view != null ? (HudCheckBox)Globals.MainView.view["AutoVendorEnabled"] : new HudCheckBox();
                UIAutoVendorEnable.Change += UIAutoVendorEnable_Change;

                UIAutoVendorTestMode = Globals.MainView.view != null ? (HudCheckBox)Globals.MainView.view["AutoVendorTestMode"] : new HudCheckBox();
                UIAutoVendorTestMode.Change += UIAutoVendorTestMode_Change;

                UIAutoVendorShowMerchantInfo = Globals.MainView.view != null ? (HudCheckBox)Globals.MainView.view["AutoVendorShowMerchantInfo"] : new HudCheckBox();
                UIAutoVendorShowMerchantInfo.Change += UIAutoVendorShowMerchantInfo_Change;

                UIAutoVendorThink = Globals.MainView.view != null ? (HudCheckBox)Globals.MainView.view["AutoVendorThink"] : new HudCheckBox();
                UIAutoVendorThink.Change += UIAutoVendorThink_Change;

                UIAutoVendorOnlyFromMainPack = Globals.MainView.view != null ? (HudCheckBox)Globals.MainView.view["AutoVendorOnlyFromMainPack"] : new HudCheckBox();
                UIAutoVendorOnlyFromMainPack.Change += UIAutoVendorOnlyFromMainPack_Change;

                UIAutoVendorSpeed = Globals.MainView.view != null ? (HudHSlider)Globals.MainView.view["AutoVendorSpeed"] : new HudHSlider();
                UIAutoVendorSpeed.Changed += UIAutoVendorSpeed_Changed;

                UIAutoVendorTries = Globals.MainView.view != null ? (HudHSlider)Globals.MainView.view["AutoVendorTries"] : new HudHSlider();
                UIAutoVendorTries.Changed += UIAutoVendorTries_Changed;

                Globals.Core.WorldFilter.ApproachVendor += WorldFilter_ApproachVendor;
                Globals.Core.CommandLineText += Current_CommandLineText;

                Globals.Settings.AutoSalvage.PropertyChanged += (s, e) => { UpdateUI(); };

                UpdateUI();
            } catch (Exception ex) { Logger.LogException(ex); }
        }

        private void UpdateUI() {
            UIAutoVendorEnable.Checked = Globals.Settings.AutoVendor.Enabled;
            UIAutoVendorSpeedText.Text = Globals.Settings.AutoVendor.Speed.ToString();
            UIAutoVendorTestMode.Checked = Globals.Settings.AutoVendor.TestMode;
            UIAutoVendorShowMerchantInfo.Checked = Globals.Settings.AutoVendor.ShowMerchantInfo;
            UIAutoVendorThink.Checked = Globals.Settings.AutoVendor.Think;
            UIAutoVendorOnlyFromMainPack.Checked = Globals.Settings.AutoVendor.OnlyFromMainPack;
            UIAutoVendorSpeed.Position = (Globals.Settings.AutoVendor.Speed / 100) - 3;
            UIAutoVendorTries.Position = Globals.Settings.AutoVendor.Tries - 1;
            UIAutoVendorTriesText.Text = Globals.Settings.AutoVendor.Tries.ToString();
        }

        private void UIAutoVendorEnable_Change(object sender, EventArgs e) {
            Globals.Settings.AutoVendor.Enabled = UIAutoVendorEnable.Checked;
        }

        private void UIAutoVendorTestMode_Change(object sender, EventArgs e) {
            Globals.Settings.AutoVendor.TestMode = UIAutoVendorTestMode.Checked;
        }

        private void UIAutoVendorShowMerchantInfo_Change(object sender, EventArgs e) {
            Globals.Settings.AutoVendor.ShowMerchantInfo = UIAutoVendorShowMerchantInfo.Checked;
        }

        private void UIAutoVendorThink_Change(object sender, EventArgs e) {
            Globals.Settings.AutoVendor.Think = UIAutoVendorThink.Checked;
        }

        private void UIAutoVendorOnlyFromMainPack_Change(object sender, EventArgs e) {
            Globals.Settings.AutoVendor.OnlyFromMainPack = UIAutoVendorOnlyFromMainPack.Checked;
        }

        private void UIAutoVendorSpeed_Changed(int min, int max, int pos) {
            var v = (pos * 100) + 300;
            if (v != Globals.Settings.AutoVendor.Speed) {
                Globals.Settings.AutoVendor.Speed = v;
                UIAutoVendorSpeedText.Text = v.ToString();
            }
        }
        private void UIAutoVendorTries_Changed(int min, int max, int pos) {
            pos++;
            if (pos != Globals.Settings.AutoVendor.Tries) {
                Globals.Settings.AutoVendor.Tries = pos;
                UIAutoVendorTriesText.Text = pos.ToString();
            }
        }

        private void Reset_pendingBuy() {
            if (pendingBuy.Count > 0) {
                Logger.Debug("ERR: pendingBuy reset while it still contained " + pendingBuy.Count + " items!");
                foreach (KeyValuePair<int, int> fff in pendingBuy) {
                    Logger.Debug(string.Format("    Type 0x{0:X8} x{1:n0}",fff.Key, fff.Value));
                }
            }
            pendingBuy.Clear();
        }
        private void Reset_pendingSell() {
            if (pendingSell.Count > 0) {
                Logger.Debug("ERR: pendingSell reset while it still contained " + pendingSell.Count + " items!");
                foreach (int i in pendingSell) {
                    Logger.Debug(string.Format("    Item 0x{0:X8}",i));
                }
            }
            pendingSell.Clear();
        }
        private void Reset_myPyreals() {
            myPyreals.Clear();
            foreach (WorldObject wo in Globals.Core.WorldFilter.GetInventory()) {
                if (wo.Type == 273) {
                    myPyreals.Add(wo.Id, wo.Values(LongValueKey.StackCount, 1));
                }
            }
        }
        private void CheckDone() {
            if (expectedPyreals == 0 && pendingSell.Count() == 0 && pendingBuy.Count() == 0)
                lastEvent = DateTime.MinValue;
            else
                lastEvent = DateTime.UtcNow;
        }
        private void EchoFilter_ClientDispatch(object sender, NetworkMessageEventArgs e) {
            if (!Globals.Settings.AutoVendor.Enabled || !needsVendoring) return;
            if (e.Message.Type == 0xF7B1 && (int)e.Message["action"] == 0x005F) {
                // Logger.Debug("Server has Buy");
                Reset_myPyreals();
                lastEvent = DateTime.UtcNow;
            }
            if (e.Message.Type == 0xF7B1 && (int)e.Message["action"] == 0x0060) {
                // Logger.Debug("Server has Sell");
                Reset_myPyreals();
                lastEvent = DateTime.UtcNow;
            }
        }
        private void EchoFilter_ServerDispatch(object sender, NetworkMessageEventArgs e) {
            try {
                if (!Globals.Settings.AutoVendor.Enabled || !needsVendoring) return;
                if (e.Message.Type == 0xF7B0 && (int)e.Message["event"] == 0x0022 && Globals.Core.WorldFilter[(int)e.Message["item"]] != null && (int)e.Message["container"] != Globals.Core.CharacterFilter.Id) {  // ACE Item Remove Handling
                    if (myPyreals.ContainsKey((int)e.Message["item"])) {
                        if (expectedPyreals != 0) {
                            expectedPyreals += myPyreals[(int)e.Message["item"]];
                        }
                    } else if (pendingSell.Contains((int)e.Message["item"])) {
                        pendingSell.Remove((int)e.Message["item"]);
                    }
                    CheckDone();
                }
                if (e.Message.Type == 0x0024) { // GDLE Item Remove Handling
                    if (myPyreals.ContainsKey((int)e.Message["object"])) {
                        if (expectedPyreals != 0) { //fix for GDLE taking out too many pyreals (MR #517)
                            expectedPyreals += myPyreals[(int)e.Message["object"]];
                        }
                    } else if (pendingSell.Contains((int)e.Message["object"])) {
                        pendingSell.Remove((int)e.Message["object"]);
                    }
                    CheckDone();
                }
                if (e.Message.Type == 0x0197 && Globals.Core.WorldFilter[(int)e.Message["item"]] != null && Globals.Core.WorldFilter[(int)e.Message["item"]].Type == 273) { // GDLE Stack Size Handling
                    var newStackSize = (int)e.Message["count"];
                    myPyreals.TryGetValue((int)e.Message["item"], out int oldStackSize);
                    var stackChange = newStackSize - oldStackSize;
                    if (expectedPyreals != 0) { //fix for GDLE taking out too many pyreals (MR #517)
                        expectedPyreals -= stackChange;
                    }
                    CheckDone();
                }
                if (e.Message.Type == 0x02DA && (int)e.Message["key"] == 2 && (int)e.Message["value"] == Globals.Core.CharacterFilter.Id && Globals.Core.WorldFilter[(int)e.Message["object"]] != null) { // GDLE Item Add Handling
                    var wo = Globals.Core.WorldFilter[(int)e.Message["object"]];
                    if (wo.Type == 273) { // Pyreal
                        var sc = wo.Values(LongValueKey.StackCount, 1);
                        expectedPyreals -= sc;
                    } else if (pendingBuy.TryGetValue(wo.Type, out int pbq)) {
                        pbq -= wo.Values(LongValueKey.StackCount, 1);
                        if (pbq <= 0) {
                            pendingBuy.Remove(wo.Type);
                        } else {
                            pendingBuy[wo.Type] = pbq;
                        }
                    }
                    CheckDone();
                }
                if (e.Message.Type == 0xF745 && Globals.Core.WorldFilter[(int)e.Message["object"]] != null && Globals.Core.WorldFilter[(int)e.Message["object"]].Container == Globals.Core.CharacterFilter.Id) { // ACE Item Add Handling
                    var wo = Globals.Core.WorldFilter[(int)e.Message["object"]];
                    if (wo.Type == 273) { // Pyreal
                        var sc = wo.Values(LongValueKey.StackCount, 1);
                        expectedPyreals -= sc;
                    } else if (pendingBuy.TryGetValue(wo.Type, out int pbq)) {
                        pbq -= wo.Values(LongValueKey.StackCount, 1);
                        if (pbq <= 0) {
                            pendingBuy.Remove(wo.Type);
                        } else {
                            pendingBuy[wo.Type] = pbq;
                        }
                    }
                    CheckDone();
                }
            } catch { }
        }
        private void WorldFilter_ApproachVendor(object sender, ApproachVendorEventArgs e) {
            try {
                if (needsVendoring) return; // return fasterer if we're already doin' our thing.

                VendorCache.AddVendor(e.Vendor);

                if (Globals.Core.WorldFilter[e.MerchantId] == null) {
                    Stop();
                    return;
                }

                if (vendorId != e.Vendor.MerchantId) {
                    vendorId = Globals.Core.WorldFilter[e.MerchantId].Id;
                    vendorName = Globals.Core.WorldFilter[e.MerchantId].Name;
                    vendorOpened = DateTime.UtcNow;
                    if (Globals.Settings.AutoVendor.ShowMerchantInfo) {
                        Util.WriteToChat(string.Format("{0}[0x{4:X8}]: BuyRate: {1}% SellRate: {2}% MaxValue: {3:n0}",
                            Globals.Core.WorldFilter[e.Vendor.MerchantId].Name, e.Vendor.BuyRate * 100, e.Vendor.SellRate * 100, e.Vendor.MaxValue, e.Vendor.MerchantId));
                    }
                }

                if (Globals.Settings.AutoVendor.Enabled == false)
                    return;

                if (!needsVendoring)
                    Start(e.Vendor.MerchantId);
            } catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Current_CommandLineText(object sender, ChatParserInterceptEventArgs e) {
            try {
                if (e.Text.StartsWith("/ub autovendor ")) {
                    string path = e.Text.Replace("/ub autovendor ", "").Trim();
                    e.Eat = true;

                    Start(0, path);

                    return;
                }
            } catch (Exception ex) { Logger.LogException(ex); }
        }

        private string GetProfilePath(string profileName) {
            var charPath = Path.Combine(Util.GetCharacterDirectory(), "autovendor");
            var mainPath = Path.Combine(Util.GetPluginDirectory(), "autovendor");
            var serverPath = Path.Combine(Util.GetServerDirectory(), "autovendor");

            if (File.Exists(Path.Combine(charPath, profileName))) {
                return Path.Combine(charPath, profileName);
            } else if (File.Exists(Path.Combine(serverPath, profileName))) {
                return Path.Combine(serverPath, profileName);
            } else if (File.Exists(Path.Combine(mainPath, profileName))) {
                return Path.Combine(mainPath, profileName);
            } else if (File.Exists(Path.Combine(charPath, "default.utl"))) {
                return Path.Combine(charPath, "default.utl");
            } else if (File.Exists(Path.Combine(serverPath, "default.utl"))) {
                return Path.Combine(serverPath, "default.utl");
            } else if (File.Exists(Path.Combine(mainPath, "default.utl"))) {
                return Path.Combine(mainPath, "default.utl");
            }

            return Path.Combine(mainPath, profileName);
        }

        public void Start(int merchantId = 0, string useProfilePath = "") {
            if (Util.GetFreeMainPackSpace() < 1) {
                Util.ThinkOrWrite("AutoVendor Fatal - insufficient pack space", Globals.Settings.AutoVendor.Think);
                Stop(false);
                return;
            }

            var hasLootCore = false;
            if (lootProfile == null) {
                try {
                    lootProfile = new VTClassic.LootCore();
                    hasLootCore = true;
                } catch (Exception ex) { Logger.LogException(ex); }

                if (!hasLootCore) {
                    Util.WriteToChat("Unable to load VTClassic, something went wrong. Disabling AutoVendor");
                    Globals.Settings.AutoVendor.Enabled = false;
                    return;
                }
            }

            if (merchantId == 0) {
                merchantId = Globals.Core.Actions.VendorId;
            }

            if (merchantId == 0 || Globals.Core.WorldFilter[merchantId] == null) {
                Util.ThinkOrWrite("AutoVendor Fatal - no vendor, cannot start", Globals.Settings.AutoVendor.Think);
                return;
            }

            if (needsVendoring) {
                Stop(true);
            }

            var merchant = Globals.Core.WorldFilter[merchantId];
            var profilePath = GetProfilePath(string.IsNullOrEmpty(useProfilePath) ? (merchant.Name + ".utl") : useProfilePath);

            if (!File.Exists(profilePath)) {
                Logger.Debug("No vendor profile exists: " + profilePath);
                Stop();
                return;
            }

            VTankControl.Nav_Block(1000, false); // quick block to keep vtank from truckin' off before the profile loads, but short enough to not matter if it errors out and doesn't unlock

            // Load our loot profile
            ((VTClassic.LootCore)lootProfile).LoadProfile(profilePath, false);

            itemsToId.Clear();
            var inventory = Globals.Core.WorldFilter.GetInventory();

            // filter inventory beforehand if we are only selling from the main pack
            if (Globals.Settings.AutoVendor.OnlyFromMainPack == true) {
                inventory.SetFilter(new ByContainerFilter(Globals.Core.CharacterFilter.Id));
            }

            // build a list of items to id from our inventory, attempting to be smart about it
            VendorInfo vendor = VendorCache.GetVendor(vendorId);
            foreach (var item in inventory) {
                // will the vendor buy this item?

                if (vendor != null && (vendor.Categories & item.Category) == 0) continue;

                itemsToId.Add(item.Id);
            }

            if (Globals.Assessor.NeedsInventoryData(itemsToId)) {
                Globals.Assessor.RequestAll(itemsToId);
                waitingForIds = true;
                lastIdSpam = DateTime.UtcNow;
            }

            Globals.InventoryManager.Pause();

            needsVendoring = true;
            needsToBuy = false;
            needsToSell = false;
            lastThought = DateTime.UtcNow;

            // ~~disable~~ block vtank autocram/stack because it interferes with vendoring.
            VTankControl.Item_Block(30000, false);
            VTankControl.Nav_Block(30000, Globals.Settings.Plugin.Debug);

            Globals.Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;
            Globals.Core.EchoFilter.ClientDispatch += EchoFilter_ClientDispatch;
        }

        public void Stop(bool silent = false) {
            // we delay for 2 seconds in case of server lag, so that we can properly
            // detect getting pyreals from the vendor transaction at the end of the process.
            if (DateTime.UtcNow - lastVendorAction < TimeSpan.FromSeconds(2)) return;


            if (!silent) {
                Util.ThinkOrWrite("AutoVendor finished: " + vendorName, Globals.Settings.AutoVendor.Think);
            }

            Globals.InventoryManager.Resume();

            needsVendoring = false;
            needsToBuy = false;
            needsToSell = false;
            vendorName = "";
            vendorId = 0;

            Globals.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
            Globals.Core.EchoFilter.ClientDispatch -= EchoFilter_ClientDispatch;

            if (lootProfile != null) ((VTClassic.LootCore)lootProfile).UnloadProfile();

            VTankControl.Nav_UnBlock();
            // restore cram/stack settings
            VTankControl.Item_UnBlock();
        }

        public void Think() {
            //if Merchant info is displayed, does not need vendoring, vendorId is set, and it's been over 5 minutes since the vendor was opened; reset vendorId.
            if (Globals.Settings.AutoVendor.ShowMerchantInfo && !needsVendoring && vendorId > 0 && DateTime.UtcNow - vendorOpened > TimeSpan.FromMinutes(5)) {
                vendorId = 0;
                vendorName = "";
                vendorOpened = DateTime.MinValue;
            }
            if (!Globals.Settings.AutoVendor.Enabled || !needsVendoring)
                return;

            try {
                var thinkInterval = TimeSpan.FromMilliseconds(Globals.Settings.AutoVendor.Speed);

                if (Globals.Settings.AutoVendor.Enabled && DateTime.UtcNow - lastThought >= thinkInterval) {
                    lastThought = DateTime.UtcNow;

                    //if autovendor is running, and nav block has less than a second plus thinkInterval remaining, refresh it
                    if (needsVendoring && VTankControl.navBlockedUntil < DateTime.UtcNow + TimeSpan.FromSeconds(1) + thinkInterval) {
                        VTankControl.Item_Block(30000, false);
                        VTankControl.Nav_Block(30000, Globals.Settings.Plugin.Debug);
                    }

                    if (needsVendoring && waitingForIds) {
                        if (Globals.Assessor.NeedsInventoryData(itemsToId)) {
                            if (DateTime.UtcNow - lastIdSpam > TimeSpan.FromSeconds(15)) {
                                lastIdSpam = DateTime.UtcNow;
                                Logger.Debug(string.Format("AutoVendor waiting to id {0} items, this will take approximately {0} seconds.", Globals.Assessor.GetNeededIdCount(itemsToId)));
                            }

                            // waiting
                            return;
                        } else {
                            waitingForIds = false;
                        }
                    }

                    if (needsVendoring && Globals.Settings.AutoVendor.TestMode == true) {
                        DoTestMode();
                        Stop();
                        return;
                    }

                    if (DateTime.UtcNow - lastEvent >= TimeSpan.FromMilliseconds(15000)) {
                        if (lastEvent != DateTime.MinValue) // minvalue was not set, so it expired naturally:
                            Logger.Debug(string.Format("Event Timeout. Pyreals: {0:n0}, Sell List: {1:n0}, Buy List: {2:n0}", expectedPyreals,pendingSell.Count(), pendingBuy.Count()));

                        if (needsVendoring == true && HasVendorOpen()) {
                            if (needsToBuy) {
                                needsToBuy = false;
                                Globals.Core.Actions.VendorBuyAll();
                                lastVendorAction = DateTime.UtcNow;
                            } else if (needsToSell) {
                                needsToSell = false;
                                Globals.Core.Actions.VendorSellAll();
                                lastVendorAction = DateTime.UtcNow;
                            } else {
                                DoVendoring();
                            }
                        }
                        // vendor closed?
                        else if (needsVendoring == true) {
                            Stop();
                        }
                    }
                }
            } catch (Exception ex) { Logger.LogException(ex); }
        }

        private void DoVendoring() {
            try {
                List<BuyItem> buyItems = GetBuyItems();
                List<WorldObject> sellItems = GetSellItems();

                if (!HasVendorOpen()) {
                    Logger.Debug("AutoVendor vendor was closed, stopping!");
                    Stop();
                    return;
                }

                Logger.Debug(string.Format("AutoVendor Wants Buy: {0}: ({1}, Sell: {2}: {3} ({4})",
                        buyItems.Count, buyItems.Count > 0 ? buyItems[0].Item.Name : "null",
                        sellItems.Count, sellItems.Count > 0 ? Util.GetObjectName(sellItems[0].Id) : "null",
                        (sellItems.Count > 0 ? sellItems[0].Values(LongValueKey.StackCount).ToString() : "0")));

                Globals.Core.Actions.VendorClearBuyList();
                Reset_pendingBuy();
                Globals.Core.Actions.VendorClearSellList();
                Reset_pendingSell();

                var totalBuyCount = 0;
                var totalBuyPyreals = 0;
                var totalBuySlots = 0;
                var freeSlots = Util.GetFreeMainPackSpace();
                var pyrealCount = Util.PyrealCount();
                StringBuilder buyAdded = new StringBuilder("Autovendor Buy List Added: ");
                foreach (var buyItem in buyItems.OrderBy(o => o.Item.Value).ToList()) {
                    var vendorPrice = GetVendorSellPrice(buyItem.Item);
                    if (vendorPrice == 0) {
                        Util.ThinkOrWrite(string.Format("AutoVendor Fatal - No vendor price found while adding {0:n}x {1}[0x{2:X8}] Value: {3:n}", buyItem.Amount, buyItem.Item.Name, buyItem.Item.Id, vendorPrice), Globals.Settings.AutoVendor.Think);
                        Stop(false);
                        return;
                    }

                    if ((totalBuyPyreals + vendorPrice) <= pyrealCount && (freeSlots - totalBuySlots) > 1) {
                        int buyCount = (int)((pyrealCount - totalBuyPyreals) / vendorPrice);
                        if (buyCount > buyItem.Amount)
                            buyCount = buyItem.Amount;
                        if (buyCount > MAX_VENDOR_BUY_COUNT)
                            buyCount = MAX_VENDOR_BUY_COUNT;
                        if (freeSlots < (int)Math.Ceiling((float)buyCount / buyItem.Item.StackMax) + totalBuySlots) {
                            buyCount = buyItem.Item.StackMax * ((freeSlots - 2) - totalBuySlots);
                            Logger.Debug(string.Format("AutoVendor Limiting buy of {0} to {1:n0} due to pack limited pack slots {2:n0}", buyItem.Item.Name, buyCount, (freeSlots - totalBuySlots)));
                        }
                        if (buyCount == 0)
                            break;

                        pendingBuy[buyItem.Item.Type] = buyCount;
                        Globals.Core.Actions.VendorAddBuyList(buyItem.Item.Id, buyCount);
                        totalBuySlots += (int)Math.Ceiling((float)buyCount / buyItem.Item.StackMax);
                        totalBuyPyreals += (int)Math.Round((vendorPrice * buyCount));
                        totalBuyCount++;

                        if (Globals.Settings.Plugin.Debug) {
                            if (totalBuyCount > 1)
                                buyAdded.Append(",");
                            buyAdded.Append(string.Format("{0} {1}", buyCount, buyItem.Item.Name));
                        }

                        if (buyItem.Amount > buyCount) {
                            break; // we want more than we can afford, or will fit in 1 transaction. break to queue another iteration.
                                   // No need to dec buyItem.Amount - the whole list is re-generated on every iteration.
                        }
                    } else if (totalBuyCount > 0) {
                        break;
                    }
                }

                if (totalBuyCount > 0) {
                    Logger.Debug(string.Format("{0} - {1}/{2}", buyAdded.ToString(), totalBuyPyreals, pyrealCount));
                    needsToBuy = true;
                    expectedPyreals = -totalBuyPyreals;
                    return;
                }

                VendorItem nextBuyItem = null;

                if (buyItems.Count > 0) {
                    nextBuyItem = buyItems[0].Item;
                }

                int totalSellValue = 0;
                int sellItemCount = 0;

                StringBuilder sellAdded = new StringBuilder("Autovendor Sell List Added: ");
                while (sellItemCount < sellItems.Count && sellItemCount < 99) { // GDLE limits transactions to 99 items. (less than 100)
                    var item = sellItems[sellItemCount];
                    var value = GetVendorBuyPrice(item);
                    var stackSize = item.Values(LongValueKey.StackCount, 1);
                    var stackCount = 0;

                    // dont sell notes if we are trying to buy notes...
                    if (((nextBuyItem != null && nextBuyItem.ObjectClass == ObjectClass.TradeNote) || nextBuyItem == null) && item.ObjectClass == ObjectClass.TradeNote) {
                        Logger.Debug(string.Format("AutoVendor bail: buyItem: {0} sellItem: {1}", nextBuyItem == null ? "null" : nextBuyItem.Name, Util.GetObjectName(item.Id)));
                        break;
                    }

                    // if we are selling notes to buy something, sell the minimum amount
                    if (nextBuyItem != null && item.ObjectClass == ObjectClass.TradeNote) {
                        if (!PyrealsWillFitInMainPack(GetVendorBuyPrice(item))) {
                            Util.ThinkOrWrite("AutoVendor Fatal - No inventory room to sell... " + Util.GetObjectName(item.Id), Globals.Settings.AutoVendor.Think);
                            Stop();
                            return;
                        }

                        // see if we already have a single stack of this item
                        foreach (var wo in Globals.Core.WorldFilter.GetInventory()) {
                            if (wo.Name == item.Name && wo.Values(LongValueKey.StackCount, 0) == 1) {
                                Logger.Debug("AutoVendor Selling single " + wo.Name + " so we can afford to buy: " + nextBuyItem.Name);

                                pendingSell.Add(wo.Id);
                                Globals.Core.Actions.VendorAddSellList(wo.Id);
                                needsToSell = true;
                                return;
                            }
                        }

                        Globals.Core.Actions.SelectItem(item.Id);
                        Globals.Core.Actions.SelectedStackCount = 1;
                        Globals.Core.Actions.MoveItem(item.Id, Globals.Core.CharacterFilter.Id, 0, false);

                        Logger.Debug(string.Format("AutoVendor Splitting {0}. old: {1} new: {2}", Util.GetObjectName(item.Id), item.Values(LongValueKey.StackCount), 1));

                        return;
                    }

                    // cant sell the whole stack? split it into what we can sell
                    if (stackSize > 1 && !PyrealsWillFitInMainPack(totalSellValue + (value * stackSize))) {
                        // if we already have items to sell, sell those first
                        if (sellItemCount > 0) break;

                        while (stackCount <= stackSize) {
                            // we include an extra PYREAL_STACK_SIZE because we know we are going to split this item
                            if (!PyrealsWillFitInMainPack(PYREAL_STACK_SIZE + totalSellValue + (value * (stackCount)))) {
                                Globals.Core.Actions.SelectItem(item.Id);
                                Globals.Core.Actions.SelectedStackCount = stackCount > 1 ? stackCount - 1 : 1;
                                Globals.Core.Actions.MoveItem(item.Id, Globals.Core.CharacterFilter.Id, 0, false);

                                Logger.Debug(string.Format("AutoVendor Splitting {0}. old: {1} new: {2}", Util.GetObjectName(item.Id), item.Values(LongValueKey.StackCount), stackCount));

                                return;
                            }

                            ++stackCount;
                        }
                    } else {
                        stackCount = item.Values(LongValueKey.StackCount, 1);
                    }

                    if (!PyrealsWillFitInMainPack(totalSellValue + (value * stackCount))) {
                        if (sellItemCount < 1) {
                            Util.ThinkOrWrite("AutoVendor Fatal - No inventory room to sell... " + Util.GetObjectName(item.Id), Globals.Settings.AutoVendor.Think);
                            Stop();
                            return;
                        }
                        break;
                    }

                    if (Globals.Settings.Plugin.Debug) {
                        if (sellItemCount > 0)
                            sellAdded.Append(", ");
                        sellAdded.Append(Util.GetObjectName(item.Id));
                    }

                    pendingSell.Add(item.Id);
                    Globals.Core.Actions.VendorAddSellList(item.Id);

                    totalSellValue += value * stackCount;
                    ++sellItemCount;
                }

                if (sellItemCount > 0) {
                    Logger.Debug(sellAdded.ToString() + " - " + totalSellValue);
                    expectedPyreals = totalSellValue;
                    needsToSell = true;
                    return;
                }
                Stop();
            } catch (Exception ex) { Logger.LogException(ex); }
        }

        private float GetVendorSellPrice(VendorItem item) {
            var price = (float)0;
            var vendor = VendorCache.GetVendor(Globals.Core.Actions.VendorId);

            try {
                if (vendorId == 0 || vendor == null) return 0;
                var eachItemValue = (int)(item.Value / item.StackCount);

                price = (float)(eachItemValue * (item.ObjectClass == ObjectClass.TradeNote ? 1.15 : (float)vendor.SellRate));
                // Logger.Debug(string.Format("Value of {0}[0x{1:X8}] is {2:n0} (original {3:n0}", item.Name, item.Id, price, eachItemValue));

            } catch (Exception ex) { Logger.LogException(ex); }

            return price;
        }

        private int GetVendorBuyPrice(WorldObject wo) {
            var price = 0;
            var vendor = VendorCache.GetVendor(Globals.Core.Actions.VendorId);

            try {
                if (vendorId == 0 || vendor == null) return 0;

                var eachItemValue = (int)wo.Values(LongValueKey.Value, 0) / wo.Values(LongValueKey.StackCount, 1);

                price = (int)Math.Round((eachItemValue * (wo.ObjectClass == ObjectClass.TradeNote ? 1 : (float)vendor.BuyRate)), 0);
                // Logger.Debug(string.Format("Value of {0}[0x{1:X8}] is {2:n0} (original {3:n0}", wo.Name, wo.Id, price, eachItemValue));
            } catch (Exception ex) { Logger.LogException(ex); }

            return price;
        }

        private bool PyrealsWillFitInMainPack(int amount) {
            var myPyreals = Util.PyrealCount();
            var mySlots = Util.GetFreeMainPackSpace();
            var myPartial = myPyreals % PYREAL_STACK_SIZE;
            // Logger.Debug(string.Format("PyrealsWillFitInMainPack({0:n0}): {1:n0} slots free, I have {2:n0} pyreals.", amount, mySlots, myPyreals));
            if (myPartial > 0) {
                amount -= (PYREAL_STACK_SIZE - myPartial);      // Free storage of these pyreals in the existing stack!
            }
            mySlots -= (amount / PYREAL_STACK_SIZE);            // take slots for bulk of pyreals
            if ((amount % PYREAL_STACK_SIZE) > 0) {
                mySlots--;                          // take slot for remaining partial
            }
            return (mySlots > 0); // ensures 1 pack slot always remains free.
        }

        private List<BuyItem> GetBuyItems() {
            VendorInfo vendor = VendorCache.GetVendor(Globals.Core.Actions.VendorId);
            List<BuyItem> buyItems = new List<BuyItem>();

            if (vendor == null) return buyItems;


            // keepUpTo rules first, just like mag-tools
            foreach (VendorItem item in vendor.Items.Values) {
                uTank2.LootPlugins.GameItemInfo itemInfo = uTank2.PluginCore.PC.FWorldTracker_GetWithVendorObjectTemplateID(item.Id);
                if (itemInfo == null)
                    continue;
                uTank2.LootPlugins.LootAction result = ((VTClassic.LootCore)lootProfile).GetLootDecision(itemInfo);
                if (!result.IsKeepUpTo)
                    continue;
                if (result.Data1 > Util.GetItemCountInInventoryByName(item.Name))
                    buyItems.Add(new BuyItem(item, result.Data1 - Util.GetItemCountInInventoryByName(item.Name)));
            }

            // keep rules next
            foreach (VendorItem item in vendor.Items.Values) {
                uTank2.LootPlugins.GameItemInfo itemInfo = uTank2.PluginCore.PC.FWorldTracker_GetWithVendorObjectTemplateID(item.Id);

                if (itemInfo == null) continue;

                uTank2.LootPlugins.LootAction result = ((VTClassic.LootCore)lootProfile).GetLootDecision(itemInfo);

                if (!result.IsKeep) continue;

                buyItems.Add(new BuyItem(item, int.MaxValue));
            }

            return buyItems;
        }

        private List<WorldObject> GetSellItems() {
            List<WorldObject> sellObjects = new List<WorldObject>();
            var vendor = VendorCache.GetVendor(Globals.Core.Actions.VendorId);

            if (vendor == null || lootProfile == null) return sellObjects;

            foreach (WorldObject wo in Globals.Core.WorldFilter.GetInventory()) {
                if (!ItemIsSafeToGetRidOf(wo)) continue;

                uTank2.LootPlugins.GameItemInfo itemInfo = uTank2.PluginCore.PC.FWorldTracker_GetWithID(wo.Id);

                if (itemInfo == null) continue;

                uTank2.LootPlugins.LootAction result = ((VTClassic.LootCore)lootProfile).GetLootDecision(itemInfo);

                if (!result.IsSell || !vendor.WillBuyItem(wo))
                    continue;

                sellObjects.Add(wo);
            }

            sellObjects.Sort(delegate (WorldObject wo1, WorldObject wo2) {
                // tradenotes last
                if (wo1.ObjectClass == ObjectClass.TradeNote && wo2.ObjectClass != ObjectClass.TradeNote) return 1;
                if (wo1.ObjectClass != ObjectClass.TradeNote && wo2.ObjectClass == ObjectClass.TradeNote) return -1;

                var buyPrice1 = GetVendorBuyPrice(wo1) * wo1.Values(LongValueKey.StackCount, 1);
                var buyPrice2 = GetVendorBuyPrice(wo2) * wo2.Values(LongValueKey.StackCount, 1);

                // cheapest first
                return buyPrice1.CompareTo(buyPrice2);
            });

            return sellObjects;
        }

        private bool ItemIsSafeToGetRidOf(WorldObject wo) {
            if (wo == null) return false;

            // skip 0 value
            if (wo.Values(LongValueKey.Value, 0) <= 0) return false;

            // sellable?
            if (wo.Values(BoolValueKey.CanBeSold, true) == false) return false;

            // bail if we are only selling from main pack and this isnt in there
            if (Globals.Settings.AutoVendor.OnlyFromMainPack == true && wo.Container != Globals.Core.CharacterFilter.Id) {
                return false;
            }

            return Util.IsItemSafeToGetRidOf(wo);
        }

        private void DoTestMode() {
            Util.WriteToChat("Buy Items:");

            foreach (BuyItem bi in GetBuyItems()) {
                uTank2.LootPlugins.GameItemInfo itemInfo = uTank2.PluginCore.PC.FWorldTracker_GetWithVendorObjectTemplateID(bi.Item.Id);

                if (itemInfo == null) continue;

                uTank2.LootPlugins.LootAction result = ((VTClassic.LootCore)lootProfile).GetLootDecision(itemInfo);

                if (result.IsKeepUpTo || result.IsKeep) {
                    Util.WriteToChat(string.Format("  {0} * {1} - {2}", bi.Item.Name, bi.Amount == 5000 ? "∞" : bi.Amount.ToString(), result.RuleName));
                }
            }

            Util.WriteToChat("Sell Items:");

            foreach (WorldObject wo in GetSellItems()) {
                uTank2.LootPlugins.GameItemInfo itemInfo = uTank2.PluginCore.PC.FWorldTracker_GetWithID(wo.Id);

                if (itemInfo == null) continue;

                uTank2.LootPlugins.LootAction result = ((VTClassic.LootCore)lootProfile).GetLootDecision(itemInfo);

                if (result.IsSell) {
                    Util.WriteToChat(string.Format("  {0} - {1}", Util.GetObjectName(wo.Id), result.RuleName));
                }
            }
        }

        public bool HasVendorOpen() {
            bool hasVendorOpen = false;

            try {
                if (Globals.Core.Actions.VendorId == 0) return false;

                hasVendorOpen = true;
            } catch (Exception ex) { Logger.LogException(ex); }

            return hasVendorOpen;
        }

        public void Dispose() {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing) {
            if (!disposed) {
                if (disposing) {
                    Globals.Core.WorldFilter.ApproachVendor -= WorldFilter_ApproachVendor;
                    Globals.Core.CommandLineText -= Current_CommandLineText;
                    Globals.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
                    Globals.Core.EchoFilter.ClientDispatch -= EchoFilter_ClientDispatch;
                }
                disposed = true;
            }
        }
    }
}
