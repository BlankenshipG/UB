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
            public const int TIGER_EYE_MATERIAL_ID = 42;     // PLACEHOLDER - USE /ub info TO GET REAL ID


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
            { ObjectClass.MissileWeapon, new List<string> { "Mahogany", "Brass", "Gold", "Moonstone", "Linen", "Pine", "Tiger Eye" } },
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
        private int initialJobCount = 0; // Track total jobs at start for progress reporting
        
        // Object class exclusion settings
        private bool excludeMissileWeapons = false;
        private bool excludeWandWeapons = false;
        private bool excludeMeleeWeapons = false;
        #endregion

        #region Events
        public delegate void MyCustomEvent(int itemID, int tinkeredCount, int salvageID, double successChance);
        public event MyCustomEvent TinkerListChanged;
        public event EventHandler TinkerListFinished;
        public event MyCustomEvent AutoImbueListChanged;
        public event EventHandler AutoImbueListFinished;

        public delegate void TinkerJobChangedEvent(string itemName, int salvageID, bool succeeded, int itemID);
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

        public void SetObjectClassExclusions(bool excludeMissile, bool excludeWand, bool excludeMelee) {
            excludeMissileWeapons = excludeMissile;
            excludeWandWeapons = excludeWand;
            excludeMeleeWeapons = excludeMelee;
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
            initialJobCount = jobs.Count; // Track total for progress reporting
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
        
        public void CleanupHotReload() {
            TinkerJob.CleanupAllInstances();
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
            List<string> salvageList;

            if (UsableSalvageByObjectClass.TryGetValue(targetItemWO.ObjectClass, out salvageList)) {
                // Create a copy of the list
                List<string> result = new List<string>(salvageList);

                // Conditionally add Tiger Eye for missile weapons
                if (ServerConfiguration.IsLeaftideServer &&
                    targetItemWO.ObjectClass == ObjectClass.MissileWeapon &&
                    !result.Contains("Tiger Eye")) {
                    result.Add("Tiger Eye");
                }

                // Conditionally add jewelry tinkers for jewelry items
                if (ServerConfiguration.IsLeaftideServer &&
                    targetItemWO.ObjectClass == ObjectClass.Jewelry) {
                    if (!result.Contains("Amethyst")) result.Add("Amethyst");
                    if (!result.Contains("Hematite")) result.Add("Hematite");
                    if (!result.Contains("Serpentine")) result.Add("Serpentine");
                }

                return result;
            }

            // If not found, return an empty list instead of null
            return new List<string>();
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
            // Sort by item ID to ensure consistent UI and processing order
            var sortedItems = TinkerableItemDict.OrderBy(kvp => kvp.Key).ToList();
            
            foreach (var item in sortedItems) {

                var worldObject = CoreManager.Current.WorldFilter[item.Key];
                
                // Check exclusions
                bool isExcluded = false;
                if (worldObject.ObjectClass == ObjectClass.MissileWeapon && excludeMissileWeapons) {
                    isExcluded = true;
                } else if (worldObject.ObjectClass == ObjectClass.WandStaffOrb && excludeWandWeapons) {
                    isExcluded = true;
                } else if (worldObject.ObjectClass == ObjectClass.MeleeWeapon && excludeMeleeWeapons) {
                    isExcluded = true;
                }
                
                if (isExcluded) {
                    continue;
                }
                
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

            // Sort by item ID to ensure consistent UI and processing order
            var sortedItems = TinkerableItemDict.OrderBy(kvp => kvp.Key).ToList();

            foreach (var item in sortedItems) {
                itemsProcessed++;

                if (!CanBeImbued(item.Key, materialId)) {
                    continue;
                }
                itemsCanBeImbued++;

                var worldObject = CoreManager.Current.WorldFilter[item.Key];
                bool isObjectClassAllowed = allowedObjectClasses.Contains(worldObject.ObjectClass);

                // Check exclusions
                bool isExcluded = false;
                if (worldObject.ObjectClass == ObjectClass.MissileWeapon && excludeMissileWeapons) {
                    isExcluded = true;
                } else if (worldObject.ObjectClass == ObjectClass.WandStaffOrb && excludeWandWeapons) {
                    isExcluded = true;
                } else if (worldObject.ObjectClass == ObjectClass.MeleeWeapon && excludeMeleeWeapons) {
                    isExcluded = true;
                }

                if (isObjectClassAllowed && !isExcluded) {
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

            // Sort by item ID to ensure consistent UI and processing order
            var sortedItems = TinkerableItemDict.OrderBy(kvp => kvp.Key).ToList();

            foreach (var item in sortedItems) {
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

                // Check exclusions
                bool isExcluded = false;
                if (worldObject.ObjectClass == ObjectClass.MissileWeapon && excludeMissileWeapons) {
                    isExcluded = true;
                } else if (worldObject.ObjectClass == ObjectClass.WandStaffOrb && excludeWandWeapons) {
                    isExcluded = true;
                } else if (worldObject.ObjectClass == ObjectClass.MeleeWeapon && excludeMeleeWeapons) {
                    isExcluded = true;
                }

                if (isDamageTypeMatch && isObjectClassAllowed && !isExcluded) {
                    itemsMatched++;
                //    Logger.WriteToChat($"AutoTinker Debug: MATCH - {Util.GetObjectName(item.Key)} matches criteria");
                    BuildSalvageToBeApplied(worldObject, salType, "imbue", 1);
                    BuildTinkerList(worldObject, 0, "imbue", 1);
                }
                else {
                    //Logger.WriteToChat($"AutoTinker Debug: NO MATCH - {Util.GetObjectName(item.Key)} - DmgMatch: {isDamageTypeMatch}, ClassAllowed: {isObjectClassAllowed}, Excluded: {isExcluded}");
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
                
                // Check exclusions
                bool isExcluded = false;
                if (worldObject.ObjectClass == ObjectClass.MissileWeapon && excludeMissileWeapons) {
                    isExcluded = true;
                } else if (worldObject.ObjectClass == ObjectClass.WandStaffOrb && excludeWandWeapons) {
                    isExcluded = true;
                } else if (worldObject.ObjectClass == ObjectClass.MeleeWeapon && excludeMeleeWeapons) {
                    isExcluded = true;
                }
                
                if (isExcluded) {
                    continue;
                }
                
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
            TinkerJobChanged?.Invoke(e.ItemName, e.SalvageID, e.Success, e.ItemID);
        }

        private void TinkerJob_Finished(object sender, EventArgs e) {
            Logger.WriteToChat($"[TinkerJobManager] TinkerJob_Finished fired. Jobs count: {jobs.Count}");
            
            if (jobs.Count > 0) {
                var completedJob = jobs.First();
                var weaponName = CoreManager.Current.WorldFilter[completedJob.itemID]?.Name ?? "Unknown";
                Logger.WriteToChat($"[TinkerJobManager] Processing completed job for: {weaponName}");
                
                // Remove consumed salvage from SalvageUsedList (if it was used)
                // Check both salvageToBeApplied and salvageApplied lists
                foreach (var salvageId in completedJob.salvageApplied) {
                    if (SalvageUsedList.Contains(salvageId)) {
                        SalvageUsedList.Remove(salvageId);
                        Logger.Debug($"[TinkerJobManager] Removed consumed salvage {salvageId} from used list");
                    }
                }
                // Also check if salvage was consumed but not in salvageApplied (edge case)
                if (completedJob.salvageToBeApplied.Count == 0 && completedJob.salvageApplied.Count > 0) {
                    // Salvage was consumed, remove from used list
                    var consumedSalvage = completedJob.salvageApplied.Last();
                    if (SalvageUsedList.Contains(consumedSalvage)) {
                        SalvageUsedList.Remove(consumedSalvage);
                        Logger.Debug($"[TinkerJobManager] Removed consumed salvage {consumedSalvage} from used list (from salvageApplied)");
                    }
                }
                
                // Check if the weapon was destroyed BEFORE removing the job
                var weapon = CoreManager.Current.WorldFilter[completedJob.itemID];
                if (weapon == null) {
                    Logger.WriteToChat($"WARNING: Weapon destroyed, skipping remaining imbues for this weapon...");
                    // Remove ALL jobs for this weapon (including the current one)
                    int removedCount = jobs.RemoveAll(j => j.itemID == completedJob.itemID);
                    Logger.WriteToChat($"Removed {removedCount} jobs for destroyed weapon.");
                }
                else {
                    // Weapon still exists, just remove this completed job
                    Logger.WriteToChat($"[TinkerJobManager] Weapon still exists, removing completed job");
                    jobs.RemoveAt(0);
                }
                
                int completedJobs = initialJobCount - jobs.Count;
                Logger.WriteToChat($"[Progress] {completedJobs}/{initialJobCount} imbues completed. {jobs.Count} remaining.");
            }
            else {
                Logger.WriteToChat($"[TinkerJobManager] No jobs in queue when TinkerJob_Finished fired!");
            }

            if (jobs.Count > 0) {
                Logger.WriteToChat($"[TinkerJobManager] Jobs remaining, calling StartNextJob...");
                StartNextJob();
            }
            else {
                Logger.WriteToChat($"Done! Completed {initialJobCount} imbues successfully.");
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

        private int FindWhiteQuartzSalvage() {
            const int WHITE_QUARTZ_MATERIAL_ID = 46;
            
            // Search all salvage in inventory for FULL bags of white quartz (imbues require 100 uses)
            // Exclude any salvage that's already been used (in SalvageUsedList) or has been consumed
            var inventory = CoreManager.Current.WorldFilter.GetInventory();
            var whiteQuartz = inventory
                .Where(item =>
                    item.ObjectClass == ObjectClass.Salvage &&
                    item.Values(LongValueKey.Material, 0) == WHITE_QUARTZ_MATERIAL_ID &&
                    item.Values(LongValueKey.UsesRemaining, 0) == Constants.MAX_SALVAGE_USES &&
                    !SalvageUsedList.Contains(item.Id)) // Exclude already-used salvage
                .OrderBy(item => item.Values(DoubleValueKey.SalvageWorkmanship, 0)) // Prefer lower workmanship for better success
                .FirstOrDefault();
            
            // Clean up SalvageUsedList - remove any IDs that no longer exist or have been consumed
            if (whiteQuartz == null) {
                // Only clean up if we couldn't find salvage (might be consumed bags in the list)
                var validSalvageIds = inventory
                    .Where(item => item.ObjectClass == ObjectClass.Salvage &&
                                   item.Values(LongValueKey.Material, 0) == WHITE_QUARTZ_MATERIAL_ID &&
                                   item.Values(LongValueKey.UsesRemaining, 0) == Constants.MAX_SALVAGE_USES)
                    .Select(item => item.Id)
                    .ToHashSet();
                
                // Remove any salvage from used list that no longer exists or has been consumed
                SalvageUsedList.RemoveAll(id => !validSalvageIds.Contains(id));
            }
            
            return whiteQuartz?.Id ?? 0;
        }

        private void StartNextJob() {
            Logger.WriteToChat($"[StartNextJob] Called. Jobs in queue: {jobs.Count}");
            
            if (jobs.Count > 0) {
                var nextJob = jobs.First();
                Logger.WriteToChat($"[StartNextJob] Next job for weapon ID: {nextJob.itemID}, salvages: {nextJob.salvageToBeApplied.Count}");
                
                // Validate weapon still exists before starting
                var weapon = CoreManager.Current.WorldFilter[nextJob.itemID];
                Logger.WriteToChat($"[StartNextJob] Weapon found: {(weapon != null ? weapon.Name : "NULL")}");
                
                if (weapon == null) {
                    Logger.WriteToChat($"WARNING: Weapon no longer exists, skipping remaining jobs...");
                    // Remove this job and all others for this weapon
                    int removedCount = jobs.RemoveAll(j => j.itemID == nextJob.itemID);
                    Logger.WriteToChat($"Skipped {removedCount} jobs for missing weapon.");
                    
                    // Try next job recursively
                    if (jobs.Count > 0) {
                        StartNextJob();
                    }
                    else {
                        Logger.WriteToChat("Done!");
                        Stop();
                        TinkerJobFinished?.Invoke(this, null);
                    }
                    return;
                }
                
                // Special handling for white quartz (split arrows) - find fresh salvage each time
                // Check if this is a white quartz job by checking for placeholder ID (-1) or material type
                bool isWhiteQuartzJob = false;
                int salvageId = nextJob.salvageToBeApplied[0];
                
                if (salvageId == -1) {
                    // Placeholder ID indicates white quartz job
                    isWhiteQuartzJob = true;
                }
                else {
                    // Check material type as fallback
                    var firstSalvage = CoreManager.Current.WorldFilter[salvageId];
                    if (firstSalvage != null && firstSalvage.Values(LongValueKey.Material, 0) == 46) {
                        isWhiteQuartzJob = true;
                    }
                }
                
                if (isWhiteQuartzJob) {
                    // For split arrow jobs, dynamically find fresh white quartz
                    var replacementSalvage = FindWhiteQuartzSalvage();
                    if (replacementSalvage == 0) {
                        int completedJobs = initialJobCount - jobs.Count;
                        Logger.WriteToChat($"[STOPPED] Ran out of white quartz salvage!");
                        Logger.WriteToChat($"Completed {completedJobs} of {initialJobCount} imbues. {jobs.Count} jobs remaining.");
                        Logger.WriteToChat($"Get more white quartz and scan/start again.");
                        Stop();
                        TinkerJobFinished?.Invoke(this, null);
                        return;
                    }
                    
                    // Validate the salvage bag still exists and has uses
                    var salvageBag = CoreManager.Current.WorldFilter[replacementSalvage];
                    if (salvageBag == null || salvageBag.Values(LongValueKey.UsesRemaining, 0) < Constants.MAX_SALVAGE_USES) {
                        Logger.WriteToChat($"[WARNING] White quartz salvage bag {replacementSalvage} is invalid or consumed, finding another...");
                        // Remove this bad salvage from used list if it's there
                        SalvageUsedList.Remove(replacementSalvage);
                        replacementSalvage = FindWhiteQuartzSalvage();
                        if (replacementSalvage == 0) {
                            int completedJobs = initialJobCount - jobs.Count;
                            Logger.WriteToChat($"[STOPPED] Ran out of white quartz salvage!");
                            Logger.WriteToChat($"Completed {completedJobs} of {initialJobCount} imbues. {jobs.Count} jobs remaining.");
                            Stop();
                            TinkerJobFinished?.Invoke(this, null);
                            return;
                        }
                    }
                    
                    // Update the job with current white quartz ID
                    nextJob.salvageToBeApplied[0] = replacementSalvage;
                    // Add to used list to prevent reusing this bag
                    if (!SalvageUsedList.Contains(replacementSalvage)) {
                        SalvageUsedList.Add(replacementSalvage);
                    }
                }
                else {
                    // For all other salvage types, validate the salvage exists and has uses
                    var salvageBag = CoreManager.Current.WorldFilter[salvageId];
                    if (salvageBag == null) {
                        Logger.WriteToChat($"[WARNING] Salvage bag {salvageId} no longer exists, skipping job...");
                        jobs.RemoveAt(0);
                        if (jobs.Count > 0) {
                            StartNextJob();
                        }
                        else {
                            Logger.WriteToChat("Done!");
                            Stop();
                            TinkerJobFinished?.Invoke(this, null);
                        }
                        return;
                    }
                    
                    // Check if salvage has uses remaining
                    if (salvageBag.Values(LongValueKey.UsesRemaining, 0) <= 0) {
                        Logger.WriteToChat($"[WARNING] Salvage bag {salvageId} has no uses remaining, skipping job...");
                        jobs.RemoveAt(0);
                        if (jobs.Count > 0) {
                            StartNextJob();
                        }
                        else {
                            Logger.WriteToChat("Done!");
                            Stop();
                            TinkerJobFinished?.Invoke(this, null);
                        }
                        return;
                    }
                }
                
                tinkerJob.StartTinkering(nextJob);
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

        public void CreateSplitArrowImbueList(Dictionary<int, int> weaponIds, Dictionary<int, double> tinkerableItemDict) {
            try {
                const int WHITE_QUARTZ_MATERIAL_ID = 46;
                const int SPLIT_ARROW_PROPERTY = 9031;

                // Clear state
                SalvageUsedList.Clear();
                jobs.Clear();

                // Scan inventory directly for ALL white quartz (not just from FullSalvageDict)
                var inventory = CoreManager.Current.WorldFilter.GetInventory();
                var whiteQuartzSalvage = inventory
                    .Where(item => item.ObjectClass == ObjectClass.Salvage &&
                                   item.Values(LongValueKey.Material, 0) == WHITE_QUARTZ_MATERIAL_ID &&
                                   item.Values(LongValueKey.UsesRemaining, 0) == Constants.MAX_SALVAGE_USES)
                    .Select(item => new { Id = item.Id, Workmanship = item.Values(DoubleValueKey.SalvageWorkmanship, 0) })
                    .OrderBy(s => s.Workmanship) // Sort by workmanship (lowest first for best success chance)
                    .ToList();

                if (!whiteQuartzSalvage.Any()) {
                    Logger.WriteToChat("[ERROR] No white quartz salvage found in inventory!");
                    Logger.WriteToChat("You need full bags (100 uses) of white quartz salvage to add split arrows.");
                    return;
                }
                
                // Count total available white quartz
                int totalWhiteQuartz = whiteQuartzSalvage.Count;
                Logger.WriteToChat($"Found {totalWhiteQuartz} white quartz salvage bag(s) in inventory");

                int totalImbuesToQueue = 0;
                int weaponsQueued = 0;

                // Find all missile weapons that need split arrow imbues
                foreach (var weaponKv in weaponIds) {
                    var wo = CoreManager.Current.WorldFilter[weaponKv.Key];
                    if (wo == null) continue;

                    // Only missile weapons
                    if (wo.ObjectClass != ObjectClass.MissileWeapon) continue;

                    // Get current split arrow level using property 9031
                    int currentSplits = wo.Values((LongValueKey)SPLIT_ARROW_PROPERTY, 0);
                    int targetSplits = weaponKv.Value;

                    // Skip if already at or above target
                    if (currentSplits >= targetSplits) {
                        Logger.Debug($"[TinkerJobManager] {wo.Name} already has {currentSplits} splits (target: {targetSplits}), skipping");
                        continue;
                    }

                    // Check if weapon has room for more tinks
                    int currentTinkCount = wo.Values(LongValueKey.NumberTimesTinkered, 0);
                    int imbuesToAdd = targetSplits - currentSplits;

                    if (currentTinkCount + imbuesToAdd > Constants.MAX_TINKS) {
                        int maxPossible = Constants.MAX_TINKS - currentTinkCount;
                        if (maxPossible <= 0) {
                            Logger.Debug($"[TinkerJobManager] {wo.Name} already at max tinks ({currentTinkCount}/10), cannot add splits");
                            continue;
                        }
                        Logger.WriteToChat($"[TinkerJobManager] {wo.Name} can only add {maxPossible} more splits (tinker limit)");
                        imbuesToAdd = maxPossible;
                    }

                    // Queue imbues (each white quartz adds +1 split)
                    // Create SEPARATE jobs for each salvage application
                    // Use placeholder ID (-1) for white quartz jobs - will find fresh salvage at execution time
                    var tinkerCalc = new TinkerCalc();
                    
                    // Use first available salvage for success chance calculation (for UI display)
                    var sampleSalvage = whiteQuartzSalvage.FirstOrDefault();
                    if (sampleSalvage == null || sampleSalvage.Id == 0) {
                        Logger.WriteToChat("Ran out of white quartz salvage!");
                        break;
                    }
                    
                    for (int i = 0; i < imbuesToAdd; i++) {
                        int tinkCountAfterThisImbue = currentTinkCount + i;
                        
                        // Calculate success chance using sample salvage (for UI display only)
                        double successChance = tinkerCalc.DoCalc(sampleSalvage.Id, wo, tinkCountAfterThisImbue);
                        
                        // Add to UI display list (use sample salvage ID for display purposes)
                        AddAutoImbueList(wo.Id, tinkCountAfterThisImbue, sampleSalvage.Id, successChance);
                        
                        // Create individual job with placeholder ID (-1) for white quartz
                        // Actual salvage will be found dynamically in StartNextJob()
                        jobs.Add(new TinkerJob() {
                            itemID = wo.Id,
                            salvageToBeApplied = new List<int> { -1 } // Placeholder - will be replaced with actual salvage ID
                        });
                        
                        // Don't add to SalvageUsedList - we'll find fresh salvage at execution time
                        totalImbuesToQueue++;
                        
                        Logger.Debug($"[TinkerJobManager] Added job #{jobs.Count} for {wo.Name} - imbue {i+1}/{imbuesToAdd}");
                    }

                    weaponsQueued++;
                    Logger.Debug($"[TinkerJobManager] Queued {wo.Name}: {currentSplits} -> {currentSplits + imbuesToAdd} splits");
                }

                if (weaponsQueued > 0) {
                    Logger.WriteToChat($"Queued {totalImbuesToQueue} imbues across {weaponsQueued} weapons ({jobs.Count} jobs)");
                    
                    // Warn if we don't have enough salvage
                    if (totalImbuesToQueue > totalWhiteQuartz) {
                        Logger.WriteToChat($"WARNING: Need {totalImbuesToQueue} white quartz but only have {totalWhiteQuartz}!");
                        Logger.WriteToChat($"Will complete {totalWhiteQuartz} imbues, then stop.");
                    }
                }
                else {
                    Logger.WriteToChat("No missile weapons found that need split arrow imbues");
                }

                AutoImbueListFinished?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error creating split arrow imbue list: {ex.Message}");
            }
        }
        #endregion
    }

    public static class LeaftideImbueHelper {
        public const int WHITE_QUARTZ_MATERIAL_ID = 46;  // White Quartz = Cleaving
        public const int YELLOW_GARNET_MATERIAL_ID = 48; // Yellow Garnet = Biting Strike (crit frequency)
        public const int TURQUOISE_MATERIAL_ID = 44;     // Turquoise = Crushing Blow (crit multiplier)
        
        // Jewelry stackable imbue material IDs
        public const int COPPER_MATERIAL_ID = 59;        // +1 Damage
        public const int SILVER_MATERIAL_ID = 63;        // +1 Critical Damage
        public const int GREEN_JADE_MATERIAL_ID = 24;    // +1 DR
        public const int TOURMALINE_MATERIAL_ID = 43;    // +1 CDR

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
                case COPPER_MATERIAL_ID: // +1 Damage (property 370)
                    return wo.Values((LongValueKey)370, 0) == 2;
                case SILVER_MATERIAL_ID: // +1 Critical Damage (property 374)
                    return wo.Values((LongValueKey)374, 0) == 2;
                case GREEN_JADE_MATERIAL_ID: // +1 DR (property 371)
                    return wo.Values((LongValueKey)371, 0) == 2;
                case TOURMALINE_MATERIAL_ID: // +1 CDR (property 375)
                    return wo.Values((LongValueKey)375, 0) == 2;
                default:
                    return wo.Values((LongValueKey)21, 0) >= 1;
            }
        }
    }
}