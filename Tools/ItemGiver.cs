using System;
using System.Collections.Generic;
using System.IO;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System.Text.RegularExpressions;
using System.Linq;
using UtilityBelt.Constants;

namespace UtilityBelt.Tools {
    class ItemGiver : IDisposable {


        List<WorldObject> inventoryItems = new List<WorldObject>();
        List<WorldObject> giveObjects = new List<WorldObject>();
        List<WorldObject> givenItems = new List<WorldObject>();
        List<WorldObject> idItems = new List<WorldObject>();
        List<WorldObject> buggedItems = new List<WorldObject>();
        List<WorldObject> droppedItems = new List<WorldObject>();
        List<int> blacklistedItems = new List<int>();

        private WorldObject currentItem = null;

        private DateTime lastThought = DateTime.MinValue;
        private DateTime lastScanUpdate = DateTime.MinValue;
        private DateTime lastDrop = DateTime.MinValue;
        private DateTime stopGive;
        private DateTime startGive;

        private bool isRunning = false;
        private bool disposed = false;
        private bool needsGiving = false;
        private bool gaveItem = false;
        private bool droppedItem = false;
        private bool isDroppingBuggedItems = false;

        private int retryCount;
        private int destinationId;
        private int giveSpeed = 300;
        private int failedItems = 0;
        private int currentContainer;
        private int newContainer;

        private object lootProfile;

        private double playerDistance;

        private string targetPlayer = "";
        private string utlProfile = "";


        public ItemGiver() {
            try {

                Directory.CreateDirectory(Path.Combine(Util.GetPluginDirectory(), "itemgiver"));

                Globals.Core.CommandLineText += Current_CommandLineText;
                Globals.Core.ChatBoxMessage += Current_ChatBoxMessage;
                Globals.Core.WorldFilter.ChangeObject += Current_TargetObjectChange;
                lastThought = DateTime.Now;
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private Dictionary<string, int> givenItemsCount = new Dictionary<string, int>();

        public void Think() {
            try {
                //if itemgiver is running, and nav block has less than a second remaining, refresh it
                if (needsGiving && VTankControl.navBlockedUntil < DateTime.UtcNow + TimeSpan.FromSeconds(1)) {
                    VTankControl.Nav_Block(30000, false);
                }

                if (idItems.Count > 0 && DateTime.Now - lastScanUpdate > TimeSpan.FromSeconds(10)) {
                    lastScanUpdate = DateTime.Now;
                    Util.WriteToChat("Items remaining to ID: " + idItems.Count());
                }

                if (isDroppingBuggedItems && DateTime.Now - lastDrop > TimeSpan.FromMilliseconds(2000)) {
                    currentContainer = 0;
                    newContainer = 0;
                    lastDrop = DateTime.Now;

                    buggedItems = GetDropItems();

                    foreach (WorldObject item in buggedItems) {
                        currentItem = item;
                        currentContainer = item.Values(LongValueKey.Container);
                        Util.WriteToChat("Dropping items: " + Util.GetObjectName(item.Id) + " ------- Container: " + currentContainer.ToString() + " ------- ID: " + item.Id);

                        if (!string.IsNullOrEmpty(item.Name) && Globals.Core.Actions.BusyState == 0 && !droppedItem && item.Values(LongValueKey.Container) != 0) {
                            Globals.Core.Actions.DropItem(item.Id);
                        }
                        return;
                    }
                    if (buggedItems.Count == 0 && idItems.Count == 0) {
                        Stop();
                        return;
                    }
                    if (buggedItems.Count > 0) {
                        return;
                    }
                }

                if (isRunning && needsGiving && !isDroppingBuggedItems && DateTime.Now - lastThought > TimeSpan.FromMilliseconds(giveSpeed)) {
                    lastThought = DateTime.Now;

                    giveObjects = GetGiveItems();
                    playerDistance = Globals.Core.WorldFilter.Distance(Globals.Core.CharacterFilter.Id, destinationId) * 240;

                    foreach (WorldObject item in giveObjects) {
                        currentItem = item;
                        if (playerDistance > 5 || !needsGiving) {
                            Stop();
                            Util.WriteToChat("player is too far away");
                            return;
                        }

                        if (!string.IsNullOrEmpty(item.Name) && !gaveItem) {
                            retryCount++;
                            Globals.Core.Actions.GiveItem(item.Id, destinationId);
                            if (retryCount > 10) {
                                giveObjects.Remove(item);
                                Util.WriteToChat("unable to give " + Util.GetObjectName(item.Id));
                                failedItems++;
                                retryCount = 0;
                            }

                            if (failedItems > 3) Stop();

                            return;
                        }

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
                if (wo.Name.Equals(name,StringComparison.OrdinalIgnoreCase) || (partial && wo.Name.ToLower().Contains(name))) {
                    return wo.Id;
                }
            }
            return -1;
        }

        private static readonly Regex giveRegex = new Regex(@"^\/ub ig(?<partial>p)? (?<giveSpeed>\d+)? ?(?<utlProfile>.*) to (?<targetPlayer>.*)");
        private void Current_CommandLineText(object sender, ChatParserInterceptEventArgs e) {
            try {
                if (e.Text.StartsWith("/ub ig abort") || e.Text.StartsWith("/ub ig stop")) {
                    e.Eat = true;
                    Stop();
                    return;
                }
                Match giveMatch = giveRegex.Match(e.Text);
                if (giveMatch.Success) {
                    e.Eat = true;
                    if (isRunning) {
                        Util.WriteToChat("ItemGiver is already running.  Please wait until it completes or use /ub ig stop to quit previous session");
                        return;
                    }
                    VTankControl.Nav_Block(1000, false); // quick block to keep vtank from truckin' off before the profile loads, but short enough to not matter if it errors out and doesn't unlock
                    utlProfile = giveMatch.Groups["utlProfile"].Value.Trim();
                    targetPlayer = giveMatch.Groups["targetPlayer"].Value.Trim();
                    destinationId = FindPlayerID(targetPlayer, (giveMatch.Groups["partial"].Value.Equals("p")?true:false));
                    if (destinationId == Globals.Core.CharacterFilter.Id) {
                        Util.WriteToChat("You can't give to yourself");
                        return;
                    }
                    if (destinationId == -1) {
                        Util.WriteToChat($"Target {targetPlayer} not found");
                        return;
                    }

                    playerDistance = Globals.Core.WorldFilter.Distance(Globals.Core.CharacterFilter.Id, destinationId) * 240;
                    
                    string giveSpeedStr = giveMatch.Groups["giveSpeed"].Value.Trim();

                    if (Int32.TryParse(giveSpeedStr, out int result) && !(string.IsNullOrEmpty(giveSpeedStr))) {
                        giveSpeed = int.Parse(giveSpeedStr);
                    }

                    var profilePath = Path.Combine(Path.Combine(Util.GetPluginDirectory(), @"itemgiver"), utlProfile);

                    if (!File.Exists(profilePath)) {
                        if (File.Exists(profilePath + ".utl")) {
                            profilePath += ".utl";
                        } else {
                            Util.WriteToChat("Profile does not exist: " + profilePath);
                            return;
                        }
                    }

                    var hasLootCore = false;
                    if (lootProfile == null) {
                        try {
                            lootProfile = new VTClassic.LootCore();
                            hasLootCore = true;
                        }
                        catch (Exception ex) { Logger.LogException(ex); }

                        if (!hasLootCore) {
                            Util.WriteToChat("Unable to load VTClassic, something went wrong.");
                            return;
                        }
                    }

                    ((VTClassic.LootCore)lootProfile).LoadProfile(profilePath, false);

                    Start();
                }


            }
            catch (Exception ex) { Logger.LogException(ex); }
        }


        public void Current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                if (e.Text.StartsWith("You give ") && needsGiving && !gaveItem) {
                    gaveItem = true;
                    givenItems.Add(currentItem);
                    giveObjects.Remove(currentItem);
                    idItems.Remove(currentItem);
                    gaveItem = false;
                    retryCount = 0;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        void Current_TargetObjectChange(object sender, ChangeObjectEventArgs e) {
            try {
                WorldObject wo = e.Changed;
                //Util.WriteToChat("TargetChange: " + e.Changed.Id);
                //Util.WriteToChat("TargetItem: " + currentItem.Id);
                newContainer = wo.Values(LongValueKey.Container);
                if (wo != null && currentItem != null && wo.Id == currentItem.Id) {
                    if (currentItem.Values(LongValueKey.Container) == 0 && isDroppingBuggedItems) {
                        droppedItem = true;
                        buggedItems.Remove(currentItem);
                        droppedItems.Add(currentItem);
                        if (idItems.Contains(currentItem)) {
                            //Util.WriteToChat("GATHERED INFO FOR " + item.Name);
                            idItems.Remove(currentItem);
                        }
                        Util.WriteToChat("dropped " + Util.GetObjectName(currentItem.Id) + " successfully" + " ------- Container: " + newContainer.ToString());
                        droppedItem = false;
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void Start() {
            try {
                VTankControl.Nav_Block(30000, false); //need global debug
                VTankControl.Item_Block(30000, false); // stop autocram from making me too busy
                startGive = DateTime.Now;
                if (!isDroppingBuggedItems) {
                    isRunning = true;
                    giveObjects = GetGiveItems();
                    needsGiving = true;
                }
                else if (isDroppingBuggedItems) {
                    lastDrop = DateTime.Now;
                    buggedItems = GetDropItems();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
            //WriteItemsToChat(giveObjects);
        }


        private void Stop() {
            try {
                if (isRunning) {
                    Util.Think("ItemGiver finished: " + utlProfile + " to " + targetPlayer);
                }
                else if (isDroppingBuggedItems) {
                    Util.Think("UtilityBelt: Dropped bugged items complete");
                }
                else {
                    Util.WriteToChat("ItemGiver complete.");
                }

                stopGive = DateTime.Now;
                TimeSpan duration = stopGive - startGive;
                //Util.WriteToChat(stopGive.ToString());
                //Util.WriteToChat(startGive.ToString());
                Util.WriteToChat("ItemGiver took " + Util.GetFriendlyTimeDifference(duration) + " to complete");
                VTankControl.Nav_UnBlock();
                VTankControl.Item_UnBlock();
                Reset();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }


        public void Reset() {
            try {
                lastThought = DateTime.MinValue;
                lastScanUpdate = DateTime.MinValue;
                lastDrop = DateTime.MinValue;
                stopGive = DateTime.MinValue;
                startGive = DateTime.MinValue;

                needsGiving = false;
                isRunning = false;
                isDroppingBuggedItems = false;
                gaveItem = false;
                droppedItem = false;

                currentItem = null;
                lootProfile = null;

                currentContainer = 0;
                newContainer = 0;
                targetPlayer = "";
                playerDistance = 0;
                utlProfile = "";
                destinationId = 0;
                retryCount = 0;
                failedItems = 0;
                giveSpeed = 300;

                inventoryItems.Clear();
                giveObjects.Clear();
                givenItems.Clear();
                idItems.Clear();
                buggedItems.Clear();
                droppedItems.Clear();
                givenItemsCount.Clear();
                blacklistedItems.Clear();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private List<WorldObject> GetDropItems() {
            try {
                foreach (WorldObject item in Globals.Core.WorldFilter.GetInventory()) {
                    // If the item is equipped or wielded, don't process it.
                    if (item.Values(LongValueKey.EquippedSlots, 0) > 0 || item.Values(LongValueKey.Slot, -1) == -1)
                        continue;

                    if (!uTank2.PluginCore.PC.FLootPluginQueryNeedsID(item.Id) && idItems.Contains(item)) {
                        //Util.WriteToChat("GATHERED INFO FOR " + item.Name);
                        idItems.Remove(item);
                    }

                    if (uTank2.PluginCore.PC.FLootPluginQueryNeedsID(item.Id)) {
                        Globals.Core.Actions.RequestId(item.Id);
                        //Util.WriteToChat("VTANK - gathering info for " + item.Name);
                        if (!idItems.Contains(item)) {
                            //Util.WriteToChat(item.Name.ToString());
                            idItems.Add(item);
                        }
                        continue;
                    }

                    // If the item is attuned, don't process it.
                    if (item.Values(LongValueKey.Attuned) > 0)
                        continue;

                    //If this items is bugged up on ACE skip that shit.
                    if (buggedItems.Contains(item))
                        continue;

                    if (droppedItems.Contains(item))
                        continue;

                    if (item.Values(LongValueKey.Container) == 0)
                        continue;

                    if ((item.Values(LongValueKey.Burden, 0) == 0 && item.Values(LongValueKey.Value, 0) <= 0) || (item.Name.StartsWith("Salvaged ") &&
                        item.Values(LongValueKey.Burden, 0) == 100 && item.Values(LongValueKey.Value, 0) == 10)) {

                        Util.WriteToChat("Bugged Item: " + Util.GetObjectName(item.Id));
                        buggedItems.Add(item);
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
            return buggedItems;
        }

        private List<WorldObject> GetGiveItems() {
            try {
                foreach (WorldObject item in Globals.Core.WorldFilter.GetInventory()) {
                    // If the item is equipped or wielded, don't process it.
                    if (item.Values(LongValueKey.EquippedSlots, 0) > 0 || item.Values(LongValueKey.Slot, -1) == -1)
                        continue;

                    uTank2.LootPlugins.GameItemInfo itemInfo = uTank2.PluginCore.PC.FWorldTracker_GetWithID(item.Id);

                    if (itemInfo == null) {
                        // This happens all the time for aetheria that has been converted
                        continue;
                    }

                    if (givenItems.Contains(item))
                        continue;

                    if (giveObjects.Contains(item))
                        continue;

                    if (!((VTClassic.LootCore)lootProfile).DoesPotentialItemNeedID(itemInfo) && idItems.Contains(item)) {
                        idItems.Remove(item);
                    }

                    if (((VTClassic.LootCore)lootProfile).DoesPotentialItemNeedID(itemInfo)) {
                        Globals.Core.Actions.RequestId(item.Id);
                        if (!idItems.Contains(item)) {
                            idItems.Add(item);
                        }
                        continue;
                    }

                    uTank2.LootPlugins.LootAction result = ((VTClassic.LootCore)lootProfile).GetLootDecision(itemInfo);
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

                    giveObjects.Add(item);
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
            return giveObjects;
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
                        Globals.Core.ChatBoxMessage -= Current_ChatBoxMessage;
                        Globals.Core.WorldFilter.ChangeObject -= Current_TargetObjectChange;
                        if (currentItem != null)
                            currentItem.Dispose();
                    }
                    catch (Exception ex) { Logger.LogException(ex); }
                }
                disposed = true;
            }
        }
    }
}