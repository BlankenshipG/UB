using System;
using System.Collections.Generic;
using System.IO;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System.Text.RegularExpressions;
using System.Linq;
using VTClassic;
using uTank2.LootPlugins;

namespace UtilityBelt.Tools {
    class ItemGiver : IDisposable {


        List<int> giveObjects = new List<int>();
        List<int> idItems = new List<int>();


        private DateTime lastScanUpdate = DateTime.MinValue;
        private DateTime startGive;

        private bool isRunning = false;
        private bool disposed = false;

        private int currentItem;
        private int retryCount;
        private int destinationId;
        private int failedItems;

        private LootCore lootProfile = null;

        private string targetPlayer = "";
        private string utlProfile = "";
        private string profilePath = "";

        private Dictionary<string, int> givenItemsCount = new Dictionary<string, int>();


        public ItemGiver() {
            try {
                profilePath = Path.Combine(Util.GetPluginDirectory(), "itemgiver");
                Directory.CreateDirectory(profilePath);
                Globals.Core.CommandLineText += Current_CommandLineText;
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void Think() {
            if (!isRunning)
                return;
            try {
                if (VTankControl.navBlockedUntil < DateTime.UtcNow + TimeSpan.FromSeconds(1)) //if itemgiver is running, and nav block has less than a second remaining, refresh it
                    VTankControl.Nav_Block(30000, false);

                if (idItems.Count > 0 && DateTime.Now - lastScanUpdate > TimeSpan.FromSeconds(10)) {
                    lastScanUpdate = DateTime.Now;
                    Util.WriteToChat("Items remaining to ID: " + idItems.Count());
                }

                if (CoreManager.Current.Actions.BusyState == 0) {
                    if (Globals.Core.WorldFilter[destinationId] == null) {
                        Logger.Debug($"ItemGiver {targetPlayer} vanished!");
                        Stop();
                        return;
                    }

                    GetGiveItems();
                    foreach (int item in giveObjects) {
                        if (Globals.Core.WorldFilter[item] == null)
                            continue;
                        if (item != currentItem)
                            retryCount = 0;
                        if (Globals.Core.WorldFilter[item].Container == -1) {
                            giveObjects.Remove(item);
                            continue;
                        }
                        currentItem = item;

                        retryCount++;
                        Globals.Core.Actions.GiveItem(item, destinationId);
                        if (retryCount > 3) {
                            giveObjects.Remove(item);
                            Util.WriteToChat($"unable to give {Util.GetObjectName(item)}");
                            failedItems++;
                        }

                        if (failedItems > 3) Stop();

                        return;
                    }

                    if (giveObjects.Count == 0 && idItems.Count == 0) {
                        Stop();
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        int FindPlayerID(string name, bool partial) {
            name = name.ToLower();
            foreach (WorldObject wo in Globals.Core.WorldFilter.GetAll()) { // WorldFilter.GetByObjectClass is useless on GDLE.
                if (wo.ObjectClass == Decal.Adapter.Wrappers.ObjectClass.Player && wo.Name.Equals(name,StringComparison.OrdinalIgnoreCase) || (partial && wo.Name.ToLower().Contains(name))) {
                    return wo.Id;
                }
            }
            return -1;
        }

        private static readonly Regex giveRegex = new Regex(@"^\/ub ig(?<partial>p)? ?(?<utlProfile>.+) to (?<targetPlayer>.+)");
        private void Current_CommandLineText(object sender, ChatParserInterceptEventArgs e) {
            try {
                Match giveMatch = giveRegex.Match(e.Text);
                if (e.Text.StartsWith("/ub ig abort") || e.Text.StartsWith("/ub ig stop")) {
                    e.Eat = true;
                    Stop();
                    return;
                } else if (giveMatch.Success) {
                    e.Eat = true;
                    if (isRunning) {
                        Util.WriteToChat("ItemGiver is already running.  Please wait until it completes or use /ub ig stop to quit previous session");
                        return;
                    }
                    VTankControl.Nav_Block(1000, false); // quick block to keep vtank from truckin' off before the profile loads, but short enough to not matter if it errors out and doesn't unlock
                    targetPlayer = giveMatch.Groups["targetPlayer"].Value;
                    destinationId = FindPlayerID(targetPlayer, (giveMatch.Groups["partial"].Value.Equals("p")?true:false));
                    if (destinationId == Globals.Core.CharacterFilter.Id) {
                        Util.WriteToChat("You can't give to yourself");
                        return;
                    }
                    if (destinationId == -1) {
                        Util.WriteToChat($"ItemGiver player {targetPlayer} not found");
                        return;
                    }

                    var playerDistance = Globals.Core.WorldFilter.Distance(Globals.Core.CharacterFilter.Id, destinationId) * 240;
                    if (5d < playerDistance) {
                        Util.WriteToChat($"ItemGiver {targetPlayer} is {playerDistance:n2} meters away");
                        return;
                    }

                    utlProfile = giveMatch.Groups["utlProfile"].Value;

                    if (!File.Exists(Path.Combine(profilePath, utlProfile))) {
                        if (File.Exists(Path.Combine(profilePath, utlProfile + ".utl"))) {
                            utlProfile += ".utl";
                        } else {
                            Util.WriteToChat($"Profile does not exist: {utlProfile}");
                            return;
                        }
                    }

                    Start();
                } else if (e.Text.StartsWith("/ub ig")) {
                    e.Eat = true;
                    Util.WriteToChat("Usage: /ub ig[p] [speed] <profile[.utl]> to <character>");
                }


            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void Start() {

            if (lootProfile == null) {
                var hasLootCore = false;
                try {
                    lootProfile = new LootCore();
                    hasLootCore = true;
                } catch (Exception ex) { Logger.LogException(ex); }

                if (!hasLootCore) {
                    Util.WriteToChat("Unable to load VTClassic, something went wrong.");
                    return;
                }
            }

            lootProfile.LoadProfile(Path.Combine(profilePath, utlProfile), false);

            VTankControl.Nav_Block(30000, Globals.Settings.Plugin.Debug);
            VTankControl.Item_Block(30000, false);

            GetGiveItems();

            startGive = DateTime.Now;
            isRunning = true;
        }


        private void Stop() {
            if (!isRunning)
                return;

            Util.Think("ItemGiver finished: " + utlProfile + " to " + targetPlayer);
            Util.WriteToChat("ItemGiver took " + Util.GetFriendlyTimeDifference(DateTime.Now - startGive) + " to complete");
            VTankControl.Nav_UnBlock();
            VTankControl.Item_UnBlock();

            lastScanUpdate = DateTime.MinValue;
            isRunning = false;

            lootProfile = null;

            targetPlayer = "";
            utlProfile = "";
            destinationId = 0;
            retryCount = 0;
            failedItems = 0;
            idItems.Clear();
            givenItemsCount.Clear();
        }


        private void GetGiveItems() {
            try {
                foreach (WorldObject item in Globals.Core.WorldFilter.GetInventory()) {
                    if (giveObjects.Contains(item.Id)) // already in the list
                        continue;

                    if (item.Values(LongValueKey.EquippedSlots, 0) > 0 || item.Values(LongValueKey.Slot, -1) == -1) // If the item is equipped or wielded, don't process it.
                        continue;

                    if (item.Container == -1) // Silly GDLE.... sigh.
                        continue;

                    GameItemInfo itemInfo = uTank2.PluginCore.PC.FWorldTracker_GetWithID(item.Id);
                    if (itemInfo == null) // This happens all the time for aetheria that has been converted
                        continue;

                    if (!item.HasIdData && lootProfile.DoesPotentialItemNeedID(itemInfo)) {
                        if (!idItems.Contains(item.Id)) {
                            Globals.Core.Actions.RequestId(item.Id);
                            idItems.Add(item.Id);
                        }
                        continue;
                    }

                    if (!item.HasIdData) {
                        if (lootProfile.DoesPotentialItemNeedID(itemInfo)) {
                            if (!idItems.Contains(item.Id)) {
                                Globals.Core.Actions.RequestId(item.Id);
                                idItems.Add(item.Id);
                            }
                            continue;
                        }
                    } else if (idItems.Contains(item.Id))
                        idItems.Remove(item.Id);


                    LootAction result = lootProfile.GetLootDecision(itemInfo);
                    if (!result.IsKeep && !result.IsKeepUpTo) {
                        continue;
                    }

                    if (result.IsKeepUpTo) {
                        if (!givenItemsCount.ContainsKey(result.RuleName)) {
                            givenItemsCount[result.RuleName] = 1;
                            // Util.WriteToChat("Rule: " + result.RuleName + " ----------- Keep Count: " + result.Data1);
                        }
                        else if (givenItemsCount[result.RuleName] > 0 && givenItemsCount[result.RuleName] < result.Data1) {
                            givenItemsCount[result.RuleName]++;
                        }
                        else {
                            continue;
                        }
                    }

                    giveObjects.Add(item.Id);
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }


        public void Dispose() {
            try {
                Dispose(true);
                GC.SuppressFinalize(this);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        protected virtual void Dispose(bool disposing) {
            if (!disposed) {
                if (disposing) {
                    try {
                        Globals.Core.CommandLineText -= Current_CommandLineText;
                    }
                    catch (Exception ex) { Logger.LogException(ex); }
                }
                disposed = true;
            }
        }
    }
}