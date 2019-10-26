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
        private static readonly List<int> giveObjects = new List<int>(), idItems = new List<int>();
        private static DateTime lastIdSpam = DateTime.MinValue, startGive;
        private static bool isRunning = false, disposed = false, idComplete, givePartialItem, isRegex = false;
        private static int currentItem, retryCount, destinationId, failedItems, totalFailures, maxGive, itemsGiven;
        private LootCore lootProfile = null;
        private static string targetPlayer = "", utlProfile = "", profilePath = "";
        private static readonly Dictionary<string, int> givenItemsCount = new Dictionary<string, int>();
        public static readonly Dictionary<int, string> Materials = new Dictionary<int, string> {{1,"Ceramic"},{2,"Porcelain"},{4,"Linen"},{5,"Satin"},{6,"Silk"},{7,"Velvet"},{8,"Wool"},
            {10,"Agate"},{11,"Amber"},{12,"Amethyst"},{13,"Aquamarine"},{14,"Azurite"},{15,"Black Garnet"},{16,"Black Opal"},{17,"Bloodstone"},{18,"Carnelian"},{19,"Citrine"},
            {20,"Diamond"},{21,"Emerald"},{22,"Fire Opal"},{23,"Green Garnet"},{24,"Green Jade"},{25,"Hematite"},{26,"Imperial Topaz"},{27,"Jet"},{28,"Lapis Lazuli"},
            {29,"Lavender Jade"},{30,"Malachite"},{31,"Moonstone"},{32,"Onyx"},{33,"Opal"},{34,"Peridot"},{35,"Red Garnet"},{36,"Red Jade"},{37,"Rose Quartz"},{38,"Ruby"},
            {39,"Sapphire"},{40,"Smokey Quartz"},{41,"Sunstone"},{42,"Tiger Eye"},{43,"Tourmaline"},{44,"Turquoise"},{45,"White Jade"},{46,"White Quartz"},
            {47,"White Sapphire"},{48,"Yellow Garnet"},{49,"Yellow Topaz"},{50,"Zircon"},{51,"Ivory"},{52,"Leather"},{53,"Armoredillo Hide"},{54,"Gromnie Hide"},
            {55,"Reed Shark Hide"},{57,"Brass"},{58,"Bronze"},{59,"Copper"},{60,"Gold"},{61,"Iron"},{62,"Pyreal"},{63,"Silver"},{64,"Steel"},{66,"Alabaster"},{67,"Granite"},
            {68,"Marble"},{69,"Obsidian"},{70,"Sandstone"},{71,"Serpentine"},{73,"Ebony"},{74,"Mahogany"},{75,"Oak"},{76,"Pine"},{77,"Teak"}};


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
                if (VTankControl.navBlockedUntil < DateTime.UtcNow + TimeSpan.FromSeconds(1)) { //if itemgiver is running, and nav block has less than a second remaining, refresh it
                    VTankControl.Nav_Block(30000, Globals.Settings.Plugin.Debug);
                    VTankControl.Item_Block(30000, false);
                }

                if (idItems.Count > 0 && DateTime.Now - lastIdSpam > TimeSpan.FromSeconds(10)) {
                    lastIdSpam = DateTime.Now;
                    Util.WriteToChat("Items remaining to ID: " + idItems.Count());
                }

                if (CoreManager.Current.Actions.BusyState == 0) {
                    if (Globals.Core.WorldFilter[destinationId] == null) {
                        Logger.Debug($"ItemGiver {targetPlayer} vanished!");
                        Stop();
                        return;
                    }
                    if (!idComplete)
                        GetIGItems();
                    foreach (int item in giveObjects) {
                        if (Globals.Core.WorldFilter[item] == null) {
                            itemsGiven++;
                            giveObjects.Remove(item);
                            continue;
                        }
                        if (item != currentItem)
                            retryCount = 0;
                        if (Globals.Core.WorldFilter[item].Container == -1) {
                            itemsGiven++;
                            giveObjects.Remove(item);
                            continue;
                        }
                        currentItem = item;

                        retryCount++;
                        totalFailures++;
                        Globals.Core.Actions.GiveItem(item, destinationId);
                        if (retryCount > Globals.Settings.Plugin.IGBusyCount) {
                            giveObjects.Remove(item);
                            Util.WriteToChat($"unable to give {Util.GetObjectName(item)}");
                            failedItems++;
                        }

                        if (failedItems > Globals.Settings.Plugin.IGFailure) Stop();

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
            foreach (WorldObject wo in Globals.Core.WorldFilter.GetLandscape()) {
                if (
                    (wo.ObjectClass == Decal.Adapter.Wrappers.ObjectClass.Player &&
                    wo.Name.Equals(name,StringComparison.OrdinalIgnoreCase)) || (
                    partial && wo.Name.ToLower().Contains(name)
                )) {
                    return wo.Id;
                }
            }
            if (name.Equals("selected") &&
                Globals.Core.Actions.CurrentSelection > 0 &&
                Globals.Core.WorldFilter[Globals.Core.Actions.CurrentSelection] != null &&
                Globals.Core.WorldFilter[Globals.Core.Actions.CurrentSelection].ObjectClass == Decal.Adapter.Wrappers.ObjectClass.Player
            ) {
                return Globals.Core.Actions.CurrentSelection;
            }
            return -1;
        }

        private static readonly Regex giveRegex = new Regex(@"^\/ub give(?<flags>[pPr]*) ?(?<giveCount>\d+)? (?<itemName>.+) to (?<targetPlayer>.+)");
        private static readonly Regex igRegex = new Regex(@"^\/ub ig(?<partial>p)? ?(?<utlProfile>.+) to (?<targetPlayer>.+)");
        private void Current_CommandLineText(object sender, ChatParserInterceptEventArgs e) {
            try {
                if (!e.Text.StartsWith("/ub ig") && !e.Text.StartsWith("/ub give"))
                    return;
                e.Eat = true;
                Match giveMatch = giveRegex.Match(e.Text);
                Match igMatch = igRegex.Match(e.Text);
                
                if (giveMatch.Success) {
                    StartGive(giveMatch);
                } else if (igMatch.Success) {
                    StartIG(igMatch);
                } else if (e.Text.EndsWith(" stop") || e.Text.EndsWith(" abort") || e.Text.EndsWith(" quit")) {
                    Stop();
                    return;
                } else if (e.Text.StartsWith("/ub ig")) {
                    Util.WriteToChat("Usage: /ub ig stop\n" +
                                     "       /ub ig[p] <profile[.utl]> to <character|selected>\n" +
                                     "       p: use partial name match for character");
                } else if (e.Text.StartsWith("/ub give")) {
                    Util.WriteToChat("Usage: /ub give stop\n" +
                                     "       /ub give[[Pr]p] [count] <itemName> to <character|selected>\n" +
                                     "       P: use partial name match for itemName\n" +
                                     "       r: use regex inplace of itemName\n" +
                                     "       p: use partial name match for character\n" +
                                     "       count: if omitted, or less than 1, gives all items that match");
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void StartGive(Match giveMatch) {
            if (isRunning) {
                Util.WriteToChat("ItemGiver is already running.  Please wait until it completes or use /ub give stop to quit previous session");
                return;
            }
            VTankControl.Nav_Block(1000, false); // quick block to keep vtank from truckin' off before the profile loads, but short enough to not matter if it errors out and doesn't unlock
            targetPlayer = giveMatch.Groups["targetPlayer"].Value;
            destinationId = FindPlayerID(targetPlayer, (giveMatch.Groups["flags"].Value.Contains("p") ? true : false));

            if (destinationId == Globals.Core.CharacterFilter.Id) {
                Util.WriteToChat("ItemGiver: You can't give to yourself");
                return;
            }
            if (destinationId == -1) {
                Util.WriteToChat($"ItemGiver: player {targetPlayer} not found");
                return;
            }

            var playerDistance = Globals.Core.WorldFilter.Distance(Globals.Core.CharacterFilter.Id, destinationId) * 240;
            if (playerDistance > 5d) {
                Util.WriteToChat($"ItemGiver: {targetPlayer} is {playerDistance:n2} meters away");
                return;
            }
            isRegex = (giveMatch.Groups["flags"].Value.Contains("r") ? true : false);
            givePartialItem = (giveMatch.Groups["flags"].Value.Contains("P") ? true : false);
            int.TryParse(giveMatch.Groups["giveCount"].Value, out maxGive);
            if (maxGive < 1)
                maxGive = int.MaxValue;

            if (isRegex)
                utlProfile = giveMatch.Groups["itemName"].Value; //NOT a profile name. just re-purposing this.
            else
                utlProfile = giveMatch.Groups["itemName"].Value.ToLower(); //NOT a profile name. just re-purposing this.


            Util.WriteToChat($"ItemGiver GIVE {(maxGive == int.MaxValue ? "∞" : maxGive.ToString())} {(givePartialItem?"(partial)":"")}{utlProfile} to {Globals.Core.WorldFilter[destinationId].Name}");
            VTankControl.Nav_Block(30000, Globals.Settings.Plugin.Debug);
            VTankControl.Item_Block(30000, false);
            idComplete = true;
            GetGiveItems();


            startGive = DateTime.Now;
            isRunning = true;


        }
        private void StartIG(Match igMatch) {
            if (isRunning) {
                Util.WriteToChat("ItemGiver is already running.  Please wait until it completes or use /ub ig stop to quit previous session");
                return;
            }
            VTankControl.Nav_Block(1000, false); // quick block to keep vtank from truckin' off before the profile loads, but short enough to not matter if it errors out and doesn't unlock
            targetPlayer = igMatch.Groups["targetPlayer"].Value;
            destinationId = FindPlayerID(targetPlayer, (igMatch.Groups["partial"].Value.Equals("p") ? true : false));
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

            utlProfile = igMatch.Groups["utlProfile"].Value;

            if (!File.Exists(Path.Combine(profilePath, utlProfile))) {
                if (File.Exists(Path.Combine(profilePath, utlProfile + ".utl"))) {
                    utlProfile += ".utl";
                } else {
                    Util.WriteToChat($"Profile does not exist: {utlProfile} ({profilePath})");
                    return;
                }
            }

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
            idComplete = false;
            GetIGItems();

            startGive = DateTime.Now;
            isRunning = true;
        }

        private void Stop() {
            if (!isRunning) {
                Util.WriteToChat("ItemGiver is not running.");
                return;
            }

            Util.ThinkOrWrite($"ItemGiver finished: {utlProfile} to {targetPlayer}. took {Util.GetFriendlyTimeDifference(DateTime.Now - startGive)} to give {itemsGiven} item(s). {totalFailures-itemsGiven}", Globals.Settings.Plugin.IGThink);
            VTankControl.Nav_UnBlock();
            VTankControl.Item_UnBlock();

            itemsGiven = totalFailures = failedItems = 0;
            isRunning = isRegex = false;
            lootProfile = null;
            givenItemsCount.Clear();
            giveObjects.Clear();
        }


        private void GetGiveItems() {
            try {
                Regex itemre = new Regex(utlProfile);
                foreach (WorldObject item in Globals.Core.WorldFilter.GetInventory()) {

                    if (giveObjects.Count >= maxGive)
                        break;

                    // Util.WriteToChat($"Processing 0x{item.Id:X8} {item.Name}");

                    if (item.Values(LongValueKey.EquippedSlots, 0) > 0 || item.Values(LongValueKey.Slot, -1) == -1) // If the item is equipped or wielded, don't process it.
                        continue;

                    if (item.Container == -1) // Silly GDLE.... sigh.
                        continue;
                    if (isRegex) {
                        if (!itemre.IsMatch(WOName(item)))
                            continue;
                    } else if (givePartialItem) {
                        if (!WOName(item).ToLower().Contains(utlProfile))
                            continue;
                    } else if (!WOName(item).ToLower().Equals(utlProfile))
                        continue;

                    // Util.WriteToChat($"       Adding {item.Name}");
                    giveObjects.Add(item.Id);
                }
            } catch (Exception ex) { Logger.LogException(ex); }
        }
        private void GetIGItems() {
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
                        } else if (givenItemsCount[result.RuleName] > 0 && givenItemsCount[result.RuleName] < result.Data1) {
                            givenItemsCount[result.RuleName]++;
                        } else {
                            continue;
                        }
                    }

                    giveObjects.Add(item.Id);
                }
                if (idItems.Count == 0)
                    idComplete = true;
            } catch (Exception ex) { Logger.LogException(ex); }
        }

        public string WOName(WorldObject item) {
            if (Materials.ContainsKey(item.Values(LongValueKey.Material, 0))) {
                if (Materials[item.Values(LongValueKey.Material, 0)].Equals(item.Name)) // handle gemstones
                    return item.Name;
                return Materials[item.Values(LongValueKey.Material, 0)] + " " + item.Name; // handle material-based items
            }
            return item.Name; // handle non-material-based items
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