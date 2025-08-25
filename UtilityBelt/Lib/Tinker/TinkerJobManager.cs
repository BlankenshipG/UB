using System;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using UtilityBelt.Lib.Salvage;
using System.Collections.Generic;
using System.Linq;
using UtilityBelt.Lib.Constants;
using static UtilityBelt.Tools.AutoTinker;

namespace UtilityBelt.Lib.Tinker {
    class TinkerJobManager {

        #region Constants
        private static class Constants {
            public const int MAX_SALVAGE_USES = 100;
            public const int MAX_TINKS = 10;
            public const double MIN_SUCCESS_CHANCE = 0.30;
            public const double GRANITE_VARIANCE_MULTIPLIER = 0.8;
            public const double CRIT_CHANCE = 0.1;
            public const double NORMAL_HIT_CHANCE = 0.9;
            public const double CRIT_DAMAGE_MULTIPLIER = 2.0;
            public const int BASE_DAMAGE_BONUS = 24;
            public const int GRANITE_MATERIAL_ID = 67;
            public const int IRON_MATERIAL_ID = 61;

            public const int WHITE_QUARTZ_MATERIAL_ID = 46;  // White Quartz = Cleaving
            public const int YELLOW_GARNET_MATERIAL_ID = 48; // Yellow Garnet = Biting Strike (crit frequency)
            public const int TURQUOISE_MATERIAL_ID = 44;     // Turquoise = Crushing Blow (crit multiplier)


            // Blood thirst spell IDs and damage bonuses
            public const int MINOR_BLOOD_THIRST_SPELL = 2598;
            public const int MINOR_BLOOD_THIRST_DAMAGE = 2;
            public const int MAJOR_BLOOD_THIRST_SPELL = 2586;
            public const int MAJOR_BLOOD_THIRST_DAMAGE = 4;
            public const int EPIC_BLOOD_THIRST_SPELL = 4661;
            public const int EPIC_BLOOD_THIRST_DAMAGE = 7;
            public const int LEGENDARY_BLOOD_THIRST_SPELL = 6089;
            public const int LEGENDARY_BLOOD_THIRST_DAMAGE = 10;

            // Damage type constants
            public const int NORMAL_DAMAGE_TYPE = 0;
            public const int SLASH_DAMAGE_TYPE = 1;
            public const int PIERCE_DAMAGE_TYPE = 2;
            public const int SLASH_PIERCE_DAMAGE_TYPE = 3;
            public const int BLUDGE_DAMAGE_TYPE = 4;
            public const int COLD_DAMAGE_TYPE = 8;
            public const int FIRE_DAMAGE_TYPE = 16;
            public const int ACID_DAMAGE_TYPE = 32;
            public const int ELECTRIC_DAMAGE_TYPE = 64;
            public const int NETHER_DAMAGE_TYPE = 1024;
        }
        #endregion

        #region Static Data
        // Blood thirst lookup table
        private static readonly Dictionary<int, int> BloodThirstBonuses = new Dictionary<int, int> {
            { Constants.MINOR_BLOOD_THIRST_SPELL, Constants.MINOR_BLOOD_THIRST_DAMAGE },
            { Constants.MAJOR_BLOOD_THIRST_SPELL, Constants.MAJOR_BLOOD_THIRST_DAMAGE },
            { Constants.EPIC_BLOOD_THIRST_SPELL, Constants.EPIC_BLOOD_THIRST_DAMAGE },
            { Constants.LEGENDARY_BLOOD_THIRST_SPELL, Constants.LEGENDARY_BLOOD_THIRST_DAMAGE }
        };

        // Default imbue salvage lookup
        private static readonly Dictionary<int, int> DefaultSalvageByDamageType = new Dictionary<int, int> {
            { Constants.NORMAL_DAMAGE_TYPE, 16 },
            { Constants.SLASH_DAMAGE_TYPE, 26 },
            { Constants.PIERCE_DAMAGE_TYPE, 15 },
            { Constants.SLASH_PIERCE_DAMAGE_TYPE, 26 },
            { Constants.BLUDGE_DAMAGE_TYPE, 47 },
            { Constants.COLD_DAMAGE_TYPE, 13 },
            { Constants.FIRE_DAMAGE_TYPE, 35 },
            { Constants.ACID_DAMAGE_TYPE, 21 },
            { Constants.ELECTRIC_DAMAGE_TYPE, 27 },
            { Constants.NETHER_DAMAGE_TYPE, 16 }
        };

        private static readonly List<ObjectClass> ValidTinkeringObjectClasses = new List<ObjectClass>() {
            ObjectClass.Armor,
            ObjectClass.Clothing,
            ObjectClass.Jewelry,
            ObjectClass.MeleeWeapon,
            ObjectClass.MissileWeapon,
            ObjectClass.WandStaffOrb
        };

        private static readonly List<int> ValidClothTinkeringEquipableSlots = new List<int>() {
            1,   // Head
            32,  // Hands
            256, // Feet
        };

        // Usable salvage by object class
        private static readonly Dictionary<ObjectClass, List<string>> UsableSalvageByObjectClass = new Dictionary<ObjectClass, List<string>> {
            { ObjectClass.MissileWeapon, new List<string> { "Mahogany", "Brass", "Gold", "Moonstone", "Linen", "Pine" } },
            { ObjectClass.MeleeWeapon, new List<string> { "Granite/Iron", "Brass", "Granite", "Iron", "Gold", "Moonstone", "Linen", "Pine" } },
            { ObjectClass.WandStaffOrb, new List<string> { "Brass", "Green Garnet", "Gold", "Moonstone", "Linen", "Pine", "Opal" } },
            { ObjectClass.Armor, new List<string> { "Steel", "Moonstone", "Linen", "Pine", "Gold" } },
            { ObjectClass.Clothing, new List<string> { "Steel", "Moonstone", "Linen", "Pine", "Gold" } },
            { ObjectClass.Jewelry, new List<string> { "Gold", "Moonstone", "Linen", "Pine" } }
        };
        #endregion

        #region Fields
        public List<TinkerJob> jobs = new List<TinkerJob>();
        private TinkerJob tinkerJob = new TinkerJob();

        private List<int> itemsToId = new List<int>();
        private readonly List<int> salvageToBeApplied = new List<int>();
        private readonly List<int> PossibleMaterialList = new List<int>();
        private readonly List<int> SalvageUsedList = new List<int>();
        private Dictionary<int, double> FullSalvageDict = new Dictionary<int, double>();
        private Dictionary<int, double> TinkerableItemDict = new Dictionary<int, double>();
        readonly Dictionary<string, int> DefaultImbueList = new Dictionary<string, int>();
        private double fakeMaxDamage;
        private double fakeVariance;
        private int imbueCount;
        #endregion

        #region Events
        public delegate void MyCustomEvent(int itemID, int tinkeredCount, int salvageID, double successChance);
        public event MyCustomEvent TinkerListChanged;
        public event EventHandler TinkerListFinished;
        public event MyCustomEvent AutoImbueListChanged;
        public event EventHandler AutoImbueListFinished;

        public delegate void TinkerJobChangedEvent(int salvageID, bool succeeded);
        public event TinkerJobChangedEvent TinkerJobChanged;
        public event EventHandler TinkerJobFinished;
        #endregion

        #region Public Methods
        public bool CanBeTinkered(WorldObject wo) {
            if (!ValidTinkeringObjectClasses.Contains(wo.ObjectClass))
                return false;

            if (wo.Values(DoubleValueKey.SalvageWorkmanship, 0) <= 0)
                return false;

            if (wo.Values(LongValueKey.NumberTimesTinkered, 0) >= Constants.MAX_TINKS)
                return false;

            if (wo.ObjectClass.Equals(ObjectClass.Clothing)
                && (!ValidClothTinkeringEquipableSlots.Contains(wo.Values(LongValueKey.EquipableSlots, 0))
                || wo.Values(LongValueKey.ArmorLevel, 0) == 0)) {
                return false;
            }

            return true;
        }

        // Debug method to see what damage types are actually in inventory
        public void DebugDamageTypes() {
            Logger.WriteToChat("AutoTinker Debug: Damage types found in inventory:");
            var damageTypeCounts = new Dictionary<long, int>();
            var damageTypeItems = new Dictionary<long, List<string>>();

            foreach (var item in TinkerableItemDict) {
                var wo = CoreManager.Current.WorldFilter[item.Key];
                long dmgType = wo.Values(LongValueKey.DamageType);
                long wandDmgType = wo.Values(LongValueKey.WandElemDmgType);

                if (dmgType > 0) {
                    if (!damageTypeCounts.ContainsKey(dmgType)) {
                        damageTypeCounts[dmgType] = 0;
                        damageTypeItems[dmgType] = new List<string>();
                    }
                    damageTypeCounts[dmgType]++;
                    damageTypeItems[dmgType].Add($"{Util.GetObjectName(item.Key)} ({wo.ObjectClass})");
                }

                if (wandDmgType > 0 && wandDmgType != dmgType) {
                    if (!damageTypeCounts.ContainsKey(wandDmgType)) {
                        damageTypeCounts[wandDmgType] = 0;
                        damageTypeItems[wandDmgType] = new List<string>();
                    }
                    damageTypeCounts[wandDmgType]++;
                    damageTypeItems[wandDmgType].Add($"{Util.GetObjectName(item.Key)} (Wand:{wo.ObjectClass})");
                }
            }

            foreach (var kvp in damageTypeCounts.OrderBy(x => x.Key)) {
                //Logger.WriteToChat($"  Damage Type {kvp.Key}: {kvp.Value} items");
                foreach (var itemName in damageTypeItems[kvp.Key].Take(3)) {
                //    Logger.WriteToChat($"    - {itemName}");
                }
                if (damageTypeItems[kvp.Key].Count > 3) {
                //    Logger.WriteToChat($"    - ... and {damageTypeItems[kvp.Key].Count - 3} more");
                }
            }
        }

        public Dictionary<string, int> BuildDefaultImbueList() {
            DefaultImbueList.Clear();
            DefaultImbueList.Add("Acid", 21);
            DefaultImbueList.Add("Bludgeoning", 47);
            DefaultImbueList.Add("Cold", 13);
            DefaultImbueList.Add("Electric", 27);
            DefaultImbueList.Add("Fire", 35);
            DefaultImbueList.Add("Nether", 16);
            DefaultImbueList.Add("Piercing", 15);
            DefaultImbueList.Add("Slashing", 26);
            DefaultImbueList.Add("SlashPierce", 26);
            DefaultImbueList.Add("Normal", 16);
            return DefaultImbueList;
        }

        public void CreateTinkerableItemsList(Dictionary<int, double> dict, string dmgType = "", string salType = "", bool multi = false) {
            jobs.Clear();
            imbueCount = 0;
            TinkerableItemDict = dict;

            //Logger.WriteToChat($"AutoTinker Debug: CreateTinkerableItemsList called with {dict.Count} items, multi={multi}");
            if (!multi) {
            //    Logger.WriteToChat($"AutoTinker Debug: Single mode - dmgType='{dmgType}', salType='{salType}'");
            }

            if (multi) {
                ProcessMultipleItems();
            }
            else {
                ProcessSpecificDamageType(dmgType, salType);
            }

            //Logger.WriteToChat($"AutoTinker Debug: Finished processing, created {jobs.Count} jobs");
            AutoImbueListFinished?.Invoke(this, EventArgs.Empty);
        }

        public void CreatePossibleMaterialList(List<string> salvageList = null, bool multi = false) {
            PossibleMaterialList.Clear();

            if (multi) {
                // Add all materials for multi-processing
                for (int i = 1; i < Util.FileService.MaterialTable.Length; i++) {
                    PossibleMaterialList.Add(Util.FileService.MaterialTable.GetById(i).Id);
                }
            }
            else {
                ProcessSalvageList(salvageList);
            }
        }

        public void BuildTinkerList(WorldObject targetItem, double minPercent, string runType = "single", int maxTinks = 1) {
            switch (runType) {
                case "single":
                    ProcessSingleTinkerList(targetItem, minPercent, maxTinks);
                    break;
                case "bulkImbue":
                case "imbue":
                    ProcessImbueTinkerList(targetItem);
                    break;
            }

            TinkerListFinished?.Invoke(this, EventArgs.Empty);
        }

        public void Start() {
            tinkerJob.TinkerJobChanged += TinkerJob_Changed;
            tinkerJob.TinkerJobFinished += TinkerJob_Finished;
            StartNextJob();
        }

        public void Stop() {
            jobs.Clear();
            ClearAll();
            tinkerJob.Stop();
            tinkerJob.TinkerJobChanged -= TinkerJob_Changed;
            tinkerJob.TinkerJobFinished -= TinkerJob_Finished;
        }

        public void ClearAll() {
            imbueCount = 0;
            salvageToBeApplied.Clear();
            PossibleMaterialList.Clear();
            SalvageUsedList.Clear();
        }

        public void BuildSalvageToBeApplied(WorldObject targetItem, string currentSalvageChoice, string runType, int maxTinks = 1) {
            switch (runType) {
                case "single":
                    ProcessSingleSalvage(targetItem, currentSalvageChoice, maxTinks);
                    break;
                case "imbue":
                case "bulkImbue":
                    ProcessImbueSalvage(currentSalvageChoice);
                    break;
                default:
                    ProcessDefaultSalvage(targetItem, maxTinks);
                    break;
            }
        }

        public void WriteSalvageToBeApplied() {
            foreach (var sal in salvageToBeApplied) {
            //    Logger.WriteToChat(sal.ToString());
            }
        }

        public void ScanInventory() {
            FullSalvageDict.Clear();
            TinkerableItemDict.Clear();

            using (var inv = CoreManager.Current.WorldFilter.GetInventory()) {
                foreach (WorldObject wo in inv) {
                    var woId = wo.Id;

                    // Check salvage items
                    if (wo.ObjectClass == ObjectClass.Salvage &&
                        wo.Values(LongValueKey.UsesRemaining) == Constants.MAX_SALVAGE_USES &&
                        !FullSalvageDict.ContainsKey(woId)) {
                        FullSalvageDict.Add(woId, wo.Values(DoubleValueKey.SalvageWorkmanship));
                    }

                    // Check tinkerable items
                    if (CanBeTinkered(wo) && !TinkerableItemDict.ContainsKey(woId)) {
                        TinkerableItemDict.Add(woId, wo.Values(DoubleValueKey.SalvageWorkmanship));
                        itemsToId.Add(woId);
                    }
                }
            }
        }

        public List<string> GetUsableSalvage(int targetItem) {
            WorldObject targetItemWO = CoreManager.Current.WorldFilter[targetItem];

            if (UsableSalvageByObjectClass.TryGetValue(targetItemWO.ObjectClass, out List<string> salvageList)) {
                return new List<string>(salvageList); // Return a copy
            }

            return new List<string>(); // Return empty list for unknown object class
        }

        public void AddNewJob(int inputItemID, int tinkCount, int inputSalvageID, double inputSuccessChance) {
            TinkerListChanged?.Invoke(inputItemID, tinkCount, inputSalvageID, inputSuccessChance);
        }

        public void AddAutoImbueList(int inputItemID, int tinkCount, int inputSalvageID, double inputSuccessChance) {
            AutoImbueListChanged?.Invoke(inputItemID, imbueCount, inputSalvageID, inputSuccessChance);
            imbueCount++;
        }

        public int GetJobs() {
            int jobId = 0;
            foreach (TinkerJob job in jobs) {
                jobId = job.itemID;
                Logger.WriteToChat("Target item: " + Util.GetObjectName(job.itemID));
                foreach (int s in job.salvageToBeApplied) {
                    Logger.WriteToChat("salvage: " + Util.GetObjectName(s) + " " + s.ToString());
                }
            }
            return jobId;
        }

        public double GetDPS(double maxDamage, double variance) {
            double minDamage = maxDamage * (1 - variance);
            double critDamage = maxDamage * Constants.CRIT_DAMAGE_MULTIPLIER;
            double avgDamage = (maxDamage + minDamage) * 0.5;

            return Constants.NORMAL_HIT_CHANCE * avgDamage + Constants.CRIT_CHANCE * critDamage;
        }

        public int GetGraniteIron(double maxDamage, double variance) {
            double ironDPS = GetDPS(maxDamage + 1, variance);
            double graniteDPS = GetDPS(maxDamage, variance * Constants.GRANITE_VARIANCE_MULTIPLIER);

            if (ironDPS >= graniteDPS) {
                fakeMaxDamage = maxDamage + 1;
                return Constants.IRON_MATERIAL_ID;
            }
            else if (graniteDPS > ironDPS) {
                fakeVariance = variance * Constants.GRANITE_VARIANCE_MULTIPLIER;
                return Constants.GRANITE_MATERIAL_ID;
            }

            return -1;
        }

        public double GetMaxDamage(WorldObject targetItem) {
            double maxDamage = targetItem.Values(LongValueKey.MaxDamage);
            int spellCount = targetItem.SpellCount;

            for (int s = 0; s < spellCount; s++) {
                int spellId = Util.FileService.SpellTable.GetById(targetItem.Spell(s)).Id;
                if (BloodThirstBonuses.TryGetValue(spellId, out int bonus)) {
                    maxDamage += bonus;
                }
            }

            return maxDamage + Constants.BASE_DAMAGE_BONUS;
        }

        public void WritePossibleMaterialList() {
            foreach (var m in PossibleMaterialList) {
                // Logger.WriteToChat(m.ToString());
            }
        }
        #endregion

        #region Private Methods
        private void ProcessMultipleItems() {
            foreach (var item in TinkerableItemDict) {

                var worldObject = CoreManager.Current.WorldFilter[item.Key];
                int dmgTypeInt = GetDamageType(worldObject);

                if (dmgTypeInt == -1) {
                    continue;
                }

                int salID = GetDefaultSalvage(dmgTypeInt);

                if (!CanBeImbued(item.Key, salID)) {
                    continue;
                }

                if (salID == -1) {
                    continue;
                }

                int salBag = GetNextSalvageBag(salID);
                if (salBag == 0) {
                    continue;
                }

                var tinkerCalc = new TinkerCalc();
                double successChance = tinkerCalc.DoCalc(salBag, worldObject, worldObject.Values(LongValueKey.NumberTimesTinkered));

                if (successChance < Constants.MIN_SUCCESS_CHANCE) {
                    continue;
                }

                SalvageUsedList.Add(salBag);
                jobs.Add(new TinkerJob() {
                    itemID = item.Key,
                    salvageToBeApplied = new List<int> { salBag }
                });

                AddAutoImbueList(item.Key, imbueCount + 1, salBag, successChance);
            }
        }

        private void ProcessAllDamageTypes(string salType) {
            //Logger.WriteToChat($"AutoTinker Debug: Processing all damage types with salvage '{salType}'");

            // Get the material ID for the selected salvage type
            int materialId = -1;
            try {
                materialId = Util.FileService.MaterialTable.GetByName(salType).Id;
            }
            catch (Exception ex) {
            //    Logger.WriteToChat($"AutoTinker Debug: Failed to get material ID for '{salType}': {ex.Message}");
                return;
            }

            List<ObjectClass> allowedObjectClasses;
            try {
                allowedObjectClasses = TinkerType.IsImbuePossible(materialId);
            //    Logger.WriteToChat($"AutoTinker Debug: Allowed object classes for {salType}: {string.Join(", ", allowedObjectClasses)}");
            }
            catch (Exception ex) {
            //    Logger.WriteToChat($"AutoTinker Debug: Failed to get allowed classes for '{salType}': {ex.Message}");
                return;
            }

            int itemsProcessed = 0;
            int itemsMatched = 0;
            int itemsCanBeImbued = 0;

            foreach (var item in TinkerableItemDict) {
                itemsProcessed++;

                if (!CanBeImbued(item.Key, materialId)) {
                    continue;
                }
                itemsCanBeImbued++;

                var worldObject = CoreManager.Current.WorldFilter[item.Key];
                bool isObjectClassAllowed = allowedObjectClasses.Contains(worldObject.ObjectClass);

                if (isObjectClassAllowed) {
                    itemsMatched++;
                //    Logger.WriteToChat($"AutoTinker Debug: MATCH - {Util.GetObjectName(item.Key)} matches criteria");
                    BuildSalvageToBeApplied(worldObject, salType, "imbue", 1);
                    BuildTinkerList(worldObject, 0, "imbue", 1);
                }
            }

            //Logger.WriteToChat($"AutoTinker Debug: Summary - Processed: {itemsProcessed}, CanBeImbued: {itemsCanBeImbued}, Matched: {itemsMatched}");
        }

        private void ProcessSpecificDamageType(string dmgType, string salType) {
            //Logger.WriteToChat($"AutoTinker Debug: Processing dmgType='{dmgType}', salType='{salType}'");

            // Show what damage types are actually in inventory
            DebugDamageTypes();

            // Handle "All" damage types
            if (dmgType.Equals("All", StringComparison.OrdinalIgnoreCase)) {
                ProcessAllDamageTypes(salType);
                return;
            }

            uint dmgTypeID;
            try {
                dmgTypeID = (uint)Enum.Parse(typeof(DamageTypes), dmgType.Trim());
            //    Logger.WriteToChat($"AutoTinker Debug: Parsed damage type ID = {dmgTypeID}");
            }
            catch (Exception ex) {
            //    Logger.WriteToChat($"AutoTinker Debug: Failed to parse damage type '{dmgType}': {ex.Message}");
                return;
            }

            // Get the material ID for the selected salvage type
            int salvageMaterialId = -1;
            try {
                salvageMaterialId = Util.FileService.MaterialTable.GetByName(salType).Id;
            }
            catch (Exception ex) {
            //    Logger.WriteToChat($"AutoTinker Debug: Failed to get material ID for '{salType}': {ex.Message}");
                return;
            }

            List<ObjectClass> allowedObjectClasses;
            try {
                allowedObjectClasses = TinkerType.IsImbuePossible(salvageMaterialId);
            //    Logger.WriteToChat($"AutoTinker Debug: Allowed object classes for {salType}: {string.Join(", ", allowedObjectClasses)}");
            }
            catch (Exception ex) {
            //    Logger.WriteToChat($"AutoTinker Debug: Failed to get allowed classes for '{salType}': {ex.Message}");
                return;
            }

            int itemsProcessed = 0;
            int itemsMatched = 0;
            int itemsCanBeImbued = 0;

            int materialId = -1;
            try {
                materialId = Util.FileService.MaterialTable.GetByName(salType).Id;
            }
            catch (Exception ex) {
            //    Logger.WriteToChat($"AutoTinker Debug: Failed to get material ID for '{salType}': {ex.Message}");
                return;
            }


            foreach (var item in TinkerableItemDict) {
                itemsProcessed++;

                // Get the material ID for the selected salvage type
                try {
                    salvageMaterialId = Util.FileService.MaterialTable.GetByName(salType).Id;
                }
                catch (Exception ex) {
                //    Logger.WriteToChat($"AutoTinker Debug: Failed to get material ID for '{salType}': {ex.Message}");
                    continue;
                }

                if (!CanBeImbued(item.Key, salvageMaterialId)) {  // <-- Now passing the salvage type!
                    continue;
                }
                itemsCanBeImbued++;

                var worldObject = CoreManager.Current.WorldFilter[item.Key];
                long itemDamageType = worldObject.Values(LongValueKey.DamageType);
                long itemWandDamageType = worldObject.Values(LongValueKey.WandElemDmgType);

                //Logger.WriteToChat($"AutoTinker Debug: Item {Util.GetObjectName(item.Key)} - Class: {worldObject.ObjectClass}, DmgType: {itemDamageType}, WandDmgType: {itemWandDamageType}");

                bool isDamageTypeMatch = itemDamageType == dmgTypeID || itemWandDamageType == dmgTypeID;
                bool isObjectClassAllowed = allowedObjectClasses.Contains(worldObject.ObjectClass);

                if (isDamageTypeMatch && isObjectClassAllowed) {
                    itemsMatched++;
                //    Logger.WriteToChat($"AutoTinker Debug: MATCH - {Util.GetObjectName(item.Key)} matches criteria");
                    BuildSalvageToBeApplied(worldObject, salType, "imbue", 1);
                    BuildTinkerList(worldObject, 0, "imbue", 1);
                }
                else {
                    //Logger.WriteToChat($"AutoTinker Debug: NO MATCH - {Util.GetObjectName(item.Key)} - DmgMatch: {isDamageTypeMatch}, ClassAllowed: {isObjectClassAllowed}");
                }
            }

            //Logger.WriteToChat($"AutoTinker Debug: Summary - Processed: {itemsProcessed}, CanBeImbued: {itemsCanBeImbued}, Matched: {itemsMatched}");
        }

        private void ProcessAllSalvageTypes(string dmgType) {
            Logger.WriteToChat($"AutoTinker Debug: Processing all salvage types for damage type '{dmgType}'");

            uint dmgTypeID;
            try {
                dmgTypeID = (uint)Enum.Parse(typeof(DamageTypes), dmgType.Trim());
            }
            catch (Exception ex) {
                Logger.WriteToChat($"AutoTinker Debug: Failed to parse damage type '{dmgType}': {ex.Message}");
                return;
            }

            foreach (var item in TinkerableItemDict) {
                var worldObject = CoreManager.Current.WorldFilter[item.Key];
                long itemDamageType = worldObject.Values(LongValueKey.DamageType);
                long itemWandDamageType = worldObject.Values(LongValueKey.WandElemDmgType);

                bool isDamageTypeMatch = itemDamageType == dmgTypeID || itemWandDamageType == dmgTypeID;

                if (isDamageTypeMatch && CanBeImbued(item.Key)) {
                    // Use default salvage for this damage type
                    int defaultSalvageId = GetDefaultSalvage((int)dmgTypeID);
                    if (defaultSalvageId != -1) {
                        Logger.WriteToChat($"AutoTinker Debug: MATCH - {Util.GetObjectName(item.Key)} matches criteria (using default salvage)");
                        BuildSalvageToBeApplied(worldObject, "", "imbue", 1);
                        BuildTinkerList(worldObject, 0, "imbue", 1);
                    }
                }
            }
        }

        private void ProcessSalvageList(List<string> salvageList) {
            var salvages = new List<string>();

            // Process salvage list and handle combinations
            foreach (string salvage in salvageList) {
                if (salvage.Contains("/")) {
                    string[] multipleSalvages = salvage.Split('/');
                    salvages.AddRange(multipleSalvages);
                }
                else if (!salvages.Contains(salvage)) {
                    salvages.Add(salvage);
                }
            }

            // Add materials to possible list
            foreach (string salvage in salvages) {
                var material = Util.FileService.MaterialTable.GetByName(salvage);
                if (!string.IsNullOrEmpty(material.Name)) {
                    PossibleMaterialList.Add(material.Id);
                }
            }
        }

        private void ProcessSingleTinkerList(WorldObject targetItem, double minPercent, int maxTinks) {
            SalvageUsedList.Clear();
            int tinkCount = targetItem.Values(LongValueKey.NumberTimesTinkered);
            int tinksRemaining = maxTinks - tinkCount;

            for (int i = 1; i <= tinksRemaining; i++) {
                int salvBagID = GetSalvageToBeApplied(targetItem, tinkCount, minPercent);
                if (salvBagID == 0) {
                    continue;
                }

                SalvageUsedList.Add(salvBagID);
                tinkCount++;
            }

            jobs.Add(new TinkerJob() {
                itemID = targetItem.Id,
                salvageToBeApplied = new List<int>(SalvageUsedList)
            });
        }

        private void ProcessImbueTinkerList(WorldObject targetItem) {
            int salvBagID = GetSalvageToBeApplied(targetItem, 0);
            if (salvBagID == 0) {
                return;
            }

            SalvageUsedList.Add(salvBagID);
            jobs.Add(new TinkerJob() {
                itemID = targetItem.Id,
                salvageToBeApplied = new List<int> { salvBagID }
            });
        }

        private void ProcessSingleSalvage(WorldObject targetItem, string currentSalvageChoice, int maxTinks) {
            salvageToBeApplied.Clear();
            fakeMaxDamage = GetMaxDamage(targetItem);
            fakeVariance = targetItem.Values(DoubleValueKey.Variance);
            int tinksRemaining = maxTinks - targetItem.Values(LongValueKey.NumberTimesTinkered);

            for (int i = 1; i <= tinksRemaining; i++) {
                int nextSal = currentSalvageChoice == "Granite/Iron"
                    ? GetGraniteIron(fakeMaxDamage, fakeVariance)
                    : Util.FileService.MaterialTable.GetByName(currentSalvageChoice).Id;

                salvageToBeApplied.Add(nextSal);
            }
        }

        private void ProcessImbueSalvage(string salType = "") {
            int materialId = -1;

            // If specific salvage type is provided, get its material ID
            if (!string.IsNullOrEmpty(salType)) {
                try {
                    materialId = Util.FileService.MaterialTable.GetByName(salType).Id;
                }
                catch (Exception ex) {
                //    Logger.WriteToChat($"AutoTinker Debug: Failed to get material ID for '{salType}': {ex.Message}");
                }
            }

            int nextSal = GetNextSalvageBag(materialId > 0 ? materialId : 0);
            if (nextSal == 0) {
                //Logger.WriteToChat("no salvage matches... quitting");
                return;
            }
            salvageToBeApplied.Add(CoreManager.Current.WorldFilter[nextSal].Values(LongValueKey.Material));
        }

        private void ProcessDefaultSalvage(WorldObject targetItem, int maxTinks) {
            fakeMaxDamage = GetMaxDamage(targetItem);
            fakeVariance = targetItem.Values(DoubleValueKey.Variance);
            int tinksRemaining = maxTinks - targetItem.Values(LongValueKey.NumberTimesTinkered);

            for (int i = 1; i <= tinksRemaining; i++) {
                int nextSal;
                if (targetItem.ObjectClass == ObjectClass.MeleeWeapon) {
                    nextSal = GetGraniteIron(fakeMaxDamage, fakeVariance);
                    salvageToBeApplied.Add(nextSal);
                }
                else {
                    nextSal = GetNextSalvageBag();
                    if (nextSal == 0) {
                    //    Logger.WriteToChat("no salvage matches... quitting");
                        break;
                    }
                    salvageToBeApplied.Add(CoreManager.Current.WorldFilter[nextSal].Values(LongValueKey.Material));
                }
            }
        }

        private int GetDamageType(WorldObject worldObject) {
            if (worldObject.ObjectClass == ObjectClass.WandStaffOrb) {
                return worldObject.Values(LongValueKey.WandElemDmgType);
            }

            if (worldObject.ObjectClass == ObjectClass.MeleeWeapon ||
                worldObject.ObjectClass == ObjectClass.MissileWeapon) {
                return worldObject.Values(LongValueKey.DamageType);
            }

            return -1;
        }

        private int GetDefaultSalvage(int damageType) {
            return DefaultSalvageByDamageType.TryGetValue(damageType, out int salvageId) ? salvageId : -1;
        }

        private void TinkerJob_Changed(object sender, MyEventArgs e) {
            TinkerJobChanged?.Invoke(e.SalvageID, e.Success);
        }

        private void TinkerJob_Finished(object sender, EventArgs e) {
            if (jobs.Count > 0) {
                jobs.RemoveAt(0); // More efficient than Remove(jobs.First())
            }

            if (jobs.Count > 0) {
                StartNextJob();
            }
            else {
                Logger.WriteToChat("Done tinkering");
                Stop();
                FullSalvageDict.Clear();
                TinkerableItemDict.Clear();
                tinkerJob.TinkerJobChanged -= TinkerJob_Changed;
                tinkerJob.TinkerJobFinished -= TinkerJob_Finished;
                TinkerJobFinished?.Invoke(this, null);
            }
        }

        private bool CanBeImbued(int itemID, int salvageType = -1) {
            WorldObject wo = CoreManager.Current.WorldFilter[itemID];

            bool hasWorkmanship = wo.Values(LongValueKey.Workmanship) > 0;
            bool notMaxTinkered = wo.Values(LongValueKey.NumberTimesTinkered) < Constants.MAX_TINKS;

            bool notAlreadyImbued = false;
            if (ServerConfiguration.IsLeaftideServer) {
                // On InfiniteLeaftide, check if this specific salvage type is already applied
                if (salvageType != -1) {
                    bool hasSpecificImbue = LeaftideImbueHelper.HasSpecificLeaftideImbue(wo, salvageType);
                    notAlreadyImbued = !hasSpecificImbue;
                //    Logger.WriteToChat($"AutoTinker Debug: {Util.GetObjectName(wo.Id)} - SalvageType: {salvageType}, HasSpecificImbue: {hasSpecificImbue}, NotAlreadyImbued: {notAlreadyImbued}");
                }
                else {
                //    Logger.WriteToChat($"AutoTinker Debug: {Util.GetObjectName(wo.Id)} - SalvageType is -1, allowing imbue");
                    // Allow imbues in general on Leaftide as long as not max tinkered
                    notAlreadyImbued = true;
                }
            }

            bool canBeImbued = hasWorkmanship && notAlreadyImbued && notMaxTinkered;

            if (!canBeImbued) {
                Logger.WriteToChat($"AutoTinker Debug: {Util.GetObjectName(wo.Id)} cannot be imbued - " +
                                 $"Workmanship: {wo.Values(LongValueKey.Workmanship)} (need >0), " +
                                 $"Imbued: {wo.Values(LongValueKey.Imbued)} (Leaftide: {ServerConfiguration.IsLeaftideServer}), " +
                                 $"TimesTinkered: {wo.Values(LongValueKey.NumberTimesTinkered)} (need <{Constants.MAX_TINKS})");
            }

            return canBeImbued;
        }

        private double GetBaseCritMultiplier(WorldObject wo) {
            // This would need to return the base crit multiplier for this weapon type
            // You might need to look this up in weapon data tables
            return 2.0; // Most weapons have 2.0 base, but this needs verification
        }

        private double GetBaseCritFrequency(WorldObject wo) {
            // This would need to return the base crit frequency for this weapon type  
            // You might need to look this up in weapon data tables
            return 0.1; // Most weapons have 0.1 base, but this needs verification
        }

        private void StartNextJob() {
            if (jobs.Count > 0) {
                tinkerJob.StartTinkering(jobs.First());
            }
            else {
                Logger.WriteToChat("i'm out of jobs");
            }
        }

        private int GetSalvageToBeApplied(WorldObject targetItem, int tinkCount, double minPercent = 0) {
            var tinkerCalc = new TinkerCalc();

            foreach (var item in FullSalvageDict.OrderBy(i => i.Value)) {
                var salvWO = CoreManager.Current.WorldFilter[item.Key];
                var materialType = salvWO.Values(LongValueKey.Material);

                if (salvageToBeApplied.Contains(materialType) && !SalvageUsedList.Contains(salvWO.Id)) {
                    double successChance = tinkerCalc.DoCalc(salvWO.Id, targetItem, tinkCount);
                    if (successChance <= minPercent / 100) {
                        continue;
                    }

                    salvageToBeApplied.Remove(materialType);
                    AddNewJob(targetItem.Id, tinkCount, item.Key, successChance);
                    AddAutoImbueList(targetItem.Id, imbueCount, item.Key, successChance);
                    return item.Key;
                }
            }
            return 0;
        }

        private int GetNextSalvageBag(int salType = 0) {
            foreach (var item in FullSalvageDict.OrderBy(i => i.Value)) {
                var salvWO = CoreManager.Current.WorldFilter[item.Key];
                var materialType = salvWO.Values(LongValueKey.Material);

                if (PossibleMaterialList.Contains(materialType) && !SalvageUsedList.Contains(salvWO.Id)) {
                    if (salType == 0 || materialType == salType) {
                        return item.Key;
                    }
                }
            }
            return 0;
        }

        public void GetTinkerableItems(string runType) {
            // Implementation placeholder - method appears unused in original
        }
        #endregion
    }

    public static class LeaftideImbueHelper {
        public const int WHITE_QUARTZ_MATERIAL_ID = 46;  // White Quartz = Cleaving
        public const int YELLOW_GARNET_MATERIAL_ID = 48; // Yellow Garnet = Biting Strike (crit frequency)
        public const int TURQUOISE_MATERIAL_ID = 44;     // Turquoise = Crushing Blow (crit multiplier)

        public static bool HasSpecificLeaftideImbue(WorldObject wo, int salvageType) {
            switch (salvageType) {
                case WHITE_QUARTZ_MATERIAL_ID: // White Quartz = Cleaving
                    bool isTwoHandedCleaving = wo.Values(LongValueKey.WieldReqAttribute, 0) == (int)Skills.TwoHandedCombat && wo.Values((LongValueKey)47, 0) != 2;
                    int cleaving = (int)wo.Values((LongValueKey)292, 0);
                    if (isTwoHandedCleaving) {
                        return !(isTwoHandedCleaving && cleaving < 4);
                    }
                    return !(cleaving < 2);
                case TURQUOISE_MATERIAL_ID: // Turquoise = Crushing Blow (crit multiplier)
                    return wo.Values((DoubleValueKey)136, 0) > 2.0;
                case YELLOW_GARNET_MATERIAL_ID: // Yellow Garnet = Biting Strike (crit frequency)
                    return wo.Values((DoubleValueKey)147, 0) > 0.1;
                default:
                    return wo.Values((LongValueKey)21, 0) >= 1;
            }
        }
    }
}