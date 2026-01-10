using System;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using UtilityBelt.Lib.Salvage;
using VirindiViewService.Controls;
using System.Data;
using Decal.Filters;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Text.RegularExpressions;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Tinker;
using UBHelper;
using UtilityBelt.Service.Lib.Settings;
using System.Text;

namespace UtilityBelt.Tools {
    [Name("AutoTinker")]
    [Summary("Provides a UI for automatically applying salvage to weapons/armor.")]
    [FullDescription(@"
This tool provides a UI for automatically applying tinkering salvage and imbue salvage to weapons and armor. It will choose the best (lowest workmanship) salvage and it to the target item, that still gives a percentage over [AutoTinker.MinPercent](#autotinkerminpercentage).

#### Tinker Tab

This can apply specific salvage, or for melee weapons it can apply the best granite/iron option.  The math here follows endy's tinking calculator and selects highest max damage possible.

![AutoTinker Plugin Window Preview](../../images/screenshots/AutoTinker/autotinker.png)

1. Select an item in your inventory you want to tinker.
2. Set [AutoTinker.MinPercent](#autotinkerminpercentage) 
3. Choose a salvage type from the dropdown.
4. Click the populate button.
5. If it looks good, hit Start.

#### Imbue Tab

This is capable of bulk applying imbue salvage to items.

![AutoImbue Plugin Window Preview](../../images/screenshots/AutoTinker/autoimbue.png)

1. Select the appropriate damage and salvage combo
2. Select refresh
3. Hit Start
OR 
1. Hit the Rend All button
2. Hit Start

The Rend All button will automatically do the following:

* Apply black opal to nether and normal wands (including no wield wands)
* Apply imperial topaz to slash weapons and combo slash/pierce weapons
* Apply black garnet to pierce weapons
* Apply white sapphire to bludge weapons
* Apply jet to electric weapons
* Apply red garnet to fire weapons
* Apply emerald to acid weapons
* Apply aquamarine to cold weapons

    ")]
    public class AutoTinker : ToolBase {

        #region Constants
        private static class Constants {
            public const int MAX_SALVAGE_USES = 100;
            public const int MAX_TINKS = 10;
            public const int JACK_OF_ALL_TRADES_BONUS = 5;
            public const int JACK_OF_ALL_TRADES_PROPERTY = 326;
            public const double GRANITE_VARIANCE_MULTIPLIER = 0.8;
            public const double CRIT_CHANCE = 0.1;
            public const double NORMAL_HIT_CHANCE = 0.9;
            public const double CRIT_DAMAGE_MULTIPLIER = 2.0;
            public const int BASE_DAMAGE_BONUS = 24;
            public const uint CRAFT_SUCCESS_DIALOG_FLAG = 0x80000000;


            // Blood thirst spell IDs and damage bonuses
            public const int MINOR_BLOOD_THIRST_SPELL = 2598;
            public const int MINOR_BLOOD_THIRST_DAMAGE = 2;
            public const int MAJOR_BLOOD_THIRST_SPELL = 2586;
            public const int MAJOR_BLOOD_THIRST_DAMAGE = 4;
            public const int EPIC_BLOOD_THIRST_SPELL = 4661;
            public const int EPIC_BLOOD_THIRST_DAMAGE = 7;
            public const int LEGENDARY_BLOOD_THIRST_SPELL = 6089;
            public const int LEGENDARY_BLOOD_THIRST_DAMAGE = 10;

            // Leaftide-specific material IDs (NEED TO BE VERIFIED)
            public const int YELLOW_GARNET_MATERIAL_ID = 48; // PLACEHOLDER - USE /ub info TO GET REAL ID
            public const int WHITE_GARNET_MATERIAL_ID = 49;  // PLACEHOLDER - USE /ub info TO GET REAL ID
            public const int TURQUOISE_MATERIAL_ID = 50;     // PLACEHOLDER - USE /ub info TO GET REAL ID
            public const int TIGER_EYE_MATERIAL_ID = 42;     // PLACEHOLDER - USE /ub info TO GET REAL ID
            
            // Jewelry tinker material IDs
            public const int AMETHYST_MATERIAL_ID = 12;      // +5 HB
            public const int HEMATITE_MATERIAL_ID = 25;      // +5 Vit
            public const int SERPENTINE_MATERIAL_ID = 71;    // +1.0 Res Cleave
            
            // Jewelry stackable imbue material IDs
            public const int COPPER_MATERIAL_ID = 59;        // +1 Damage
            public const int SILVER_MATERIAL_ID = 63;        // +1 Critical Damage
            public const int GREEN_JADE_MATERIAL_ID = 24;    // +1 DR
            public const int TOURMALINE_MATERIAL_ID = 43;    // +1 CDR
        }
        #endregion

        #region Fields
        // UI Elements Cache
        private readonly Dictionary<string, object> _cachedUIElements = new Dictionary<string, object>();

        // String Builder for performance
        private static readonly StringBuilder _stringBuilder = new StringBuilder(256);

        // Blood thirst lookup table
        private static readonly Dictionary<int, int> BloodThirstBonuses = new Dictionary<int, int> {
            { Constants.MINOR_BLOOD_THIRST_SPELL, Constants.MINOR_BLOOD_THIRST_DAMAGE },
            { Constants.MAJOR_BLOOD_THIRST_SPELL, Constants.MAJOR_BLOOD_THIRST_DAMAGE },
            { Constants.EPIC_BLOOD_THIRST_SPELL, Constants.EPIC_BLOOD_THIRST_DAMAGE },
            { Constants.LEGENDARY_BLOOD_THIRST_SPELL, Constants.LEGENDARY_BLOOD_THIRST_DAMAGE }
        };

        // Skill tracking
        private struct TinkerSkills {
            public int WeaponTinkering;
            public int MagicItemTinkering;
            public int ArmorTinkering;
            public int ItemTinkering;
        }
        private TinkerSkills _currentSkills;

        //AutoTinker Buttons
        HudButton AutoTinkAddSelectedButton;
        HudList AutoTinkerList;
        HudButton AutoTinkStartButton;
        HudButton AutoTinkStopButton;
        HudButton PopulateListButton;
        HudStaticText AutoTinkItemNameLabel;
        HudCombo AutoTinkCombo;
        HudCombo AutoTinkMaxTinksCombo;
        HudTextBox AutoTinkMinPercentTextBox;

        //AutoImbue Stuff
        HudList AutoImbueList;
        HudButton AutoImbueStartButton;
        HudButton AutoImbueStopButton;
        HudCombo AutoImbueSalvageCombo;
        HudCombo AutoImbueDmgTypeCombo;
        HudButton AutoImbueRefreshListButton;
        HudButton AutoImbueAllButton;
        HudCheckBox AutoImbueExcludeMissile;
        HudCheckBox AutoImbueExcludeWand;
        HudCheckBox AutoImbueExcludeMelee;
        Dictionary<string, int> DefaultImbueList = new Dictionary<string, int>();

        internal DataTable tinkerDT = new DataTable();
        internal DataTable TinkerList = new DataTable();

        private List<int> itemsToId = new List<int>();
        private readonly List<int> salvageToBeApplied = new List<int>();
        private readonly List<int> PossibleMaterialList = new List<int>();
        private readonly List<int> SalvageUsedList = new List<int>();
        private List<int> RescanList = new List<int>();
        private readonly Dictionary<int, double> FullSalvageDict = new Dictionary<int, double>();
        private readonly Dictionary<int, double> TinkerableItemDict = new Dictionary<int, double>();
        readonly List<string> dmgList = new List<string>();
        string runType;
        private bool isSelecting = false;
        private bool isRunning = false;
        private bool isPopulating = false;
        WorldObject storedTargetItem;
        readonly TinkerCalc tinkerCalc = new TinkerCalc();
        private TinkerJobManager tinkerJobManager = new TinkerJobManager();
        private TinkerJob tinkerJob = new TinkerJob();
        readonly Dictionary<string, int> AutoTinkerSalvageList = new Dictionary<string, int>();
        readonly Dictionary<string, int> AutoImbueSalvageList = new Dictionary<string, int>();
        readonly Dictionary<int, double> PotentialSalvageList = new Dictionary<int, double>();
        readonly List<string> ComboBoxList = new List<string>();
        #endregion

        #region Config
        [Summary("Minimum percentage required to perform tinker")]
        public readonly Setting<float> MinPercentage = new Setting<float>(99.5f);

        [Summary("Max number of tinker attempts.")]
        public Setting<int> MaxTinks = new Setting<int>(10);

        [Summary("Enable Leaftide-specific tinkering features")]
        public readonly Setting<bool> UseLeaftideRules = new Setting<bool>(false);

        [Summary("Exclude missile weapons from bulk imbue")]
        public readonly Setting<bool> ExcludeMissileWeapons = new Setting<bool>(false);

        [Summary("Exclude wand/staff/orb weapons from bulk imbue")]
        public readonly Setting<bool> ExcludeWandWeapons = new Setting<bool>(false);

        [Summary("Exclude melee weapons from bulk imbue")]
        public readonly Setting<bool> ExcludeMeleeWeapons = new Setting<bool>(false);
        #endregion

        #region Server Configuration
        public static class ServerConfiguration {
            public enum ServerType { Normal, InfiniteLeaftide }
            public static ServerType CurrentServer { get; set; } = ServerType.Normal;
            public static bool IsLeaftideServer => CurrentServer == ServerType.InfiniteLeaftide;
        }
        #endregion

        #region Helper Methods
        private T GetCachedUIElement<T>(string elementName) where T : class {
            if (!_cachedUIElements.TryGetValue(elementName, out object element)) {
                element = UB.MainView.view[elementName];
                _cachedUIElements[elementName] = element;
            }
            return element as T;
        }

        private void BuildOptimizedString(params object[] parts) {
            _stringBuilder.Clear();
            foreach (var part in parts) {
                _stringBuilder.Append(part);
            }
        }
        #endregion

        #region Commands
        [Summary("run this command to see tinker jobs currently in queue")]
        [Usage("/ub getjob")]
        [CommandPattern("getjob", @"^ *(?<nothing>.*)$")]
        public void GetJob(string cmd, Match args) {
            try {
                tinkerJobManager.GetJobs();
            }
            catch (Exception ex) {
                Logger.WriteToChat(ex.Message);
            }
        }

        [Summary("select an item and run this command to see best iron/granite combination")]
        [Usage("/ub tinkcalc")]
        [CommandPattern("tinkcalc", @"^ *(?<nothing>.*)$")]
        public void GetDifficulty(string cmd, Match args) {
            try {
                List<int> scanItem = new List<int>();
                storedTargetItem = CoreManager.Current.WorldFilter[CoreManager.Current.Actions.CurrentSelection];
                Logger.Debug($"GetDifficulty: Selected item: {storedTargetItem.Name}");
                scanItem.Add(storedTargetItem.Id);

                new Assessor.Job(UB.Assessor, ref scanItem, (_) => { }, () => {
                    isSelecting = false;
                    storedTargetItem = CoreManager.Current.WorldFilter[CoreManager.Current.Actions.CurrentSelection];
                    CalculateBestDamage(storedTargetItem);
                });
            }
            catch (Exception ex) {
                Logger.WriteToChat(ex.Message);
            }
        }
        #endregion

        public AutoTinker(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();
            try {
                // Clean up ALL orphaned TinkerJob instances from previous hot reloads
                tinkerJobManager.CleanupHotReload();
                tinkerJobManager.Stop();
                
                // Detect server type first
                DetectOrSetServerType();

                InitializeUIElements();
                PopulateAutoTinkCombo();
                tinkerCalc.BuildDifficultyTable();
                PopulateAutoTinkMaxTinksCombo();
                PopulateAutoImbueSalvageCombo();
                PopulateAutoImbueDmgTypeCombo();
                DefaultImbueList = tinkerJobManager.BuildDefaultImbueList();

                HudStaticText c = (HudStaticText)(AutoImbueDmgTypeCombo[AutoImbueDmgTypeCombo.Current]);
                SelectDefaultSalvage(c.Text);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void DetectOrSetServerType() {
            try {
                string serverName = CoreManager.Current.CharacterFilter.Server ?? "";
                if (serverName.ToLowerInvariant().Contains("leaftide")) {
                    ServerConfiguration.CurrentServer = ServerConfiguration.ServerType.InfiniteLeaftide;
                    UseLeaftideRules.Value = true;
                    Logger.Debug("AutoTinker: Detected Leaftide server - enabling Leaftide rules");
                }

                if (UseLeaftideRules.Value) {
                    ServerConfiguration.CurrentServer = ServerConfiguration.ServerType.InfiniteLeaftide;
                }

                Logger.Debug($"AutoTinker: Using {ServerConfiguration.CurrentServer} server rules");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.Debug("AutoTinker: Using Normal server rules (detection failed)");
            }
        }

        private void InitializeUIElements() {
            AutoTinkerList = GetCachedUIElement<HudList>("AutoTinkerList");
            AutoTinkerList.Click += AutoTinkerList_Click;

            AutoTinkCombo = GetCachedUIElement<HudCombo>("AutoTinkCombo");

            AutoTinkMaxTinksCombo = GetCachedUIElement<HudCombo>("AutoTinkMaxTinksCombo");
            AutoTinkMaxTinksCombo.Change += AutoTinkMaxTinksCombo_Change;

            AutoTinkAddSelectedButton = GetCachedUIElement<HudButton>("AutoTinkAddSelectedButton");
            AutoTinkAddSelectedButton.Hit += AutoTinkAddSelectedButton_Hit;

            AutoTinkStartButton = GetCachedUIElement<HudButton>("AutoTinkStartButton");
            AutoTinkStartButton.Hit += AutoTinkStartButton_Hit;

            AutoTinkStopButton = GetCachedUIElement<HudButton>("AutoTinkStopButton");
            AutoTinkStopButton.Hit += AutoTinkStopButton_Hit;

            PopulateListButton = GetCachedUIElement<HudButton>("PopulateListButton");
            PopulateListButton.Hit += PopulateListButton_Hit;

            AutoTinkMinPercentTextBox = GetCachedUIElement<HudTextBox>("AutoTinkMinPercentTextBox");
            AutoTinkMinPercentTextBox.Change += AutoTinkMinPercentTextBox_Changed;
            AutoTinkMinPercentTextBox.Text = MinPercentage.ToString();

            AutoTinkItemNameLabel = GetCachedUIElement<HudStaticText>("AutoTinkItemNameLabel");

            AutoImbueList = GetCachedUIElement<HudList>("AutoImbueList");
            AutoImbueList.Click += AutoImbueList_Click;

            AutoImbueSalvageCombo = GetCachedUIElement<HudCombo>("AutoImbueSalvageCombo");
            AutoImbueSalvageCombo.Change += AutoImbueSalvageCombo_Change;

            AutoImbueDmgTypeCombo = GetCachedUIElement<HudCombo>("AutoImbueDmgTypeCombo");
            AutoImbueDmgTypeCombo.Change += AutoImbueDmgTypeCombo_Change;

            AutoImbueStartButton = GetCachedUIElement<HudButton>("AutoImbueStartButton");
            AutoImbueStartButton.Hit += AutoImbueStartButton_Hit;

            AutoImbueStopButton = GetCachedUIElement<HudButton>("AutoImbueStopButton");
            AutoImbueStopButton.Hit += AutoImbueStopButton_Hit;

            AutoImbueRefreshListButton = GetCachedUIElement<HudButton>("AutoImbueRefreshListButton");
            AutoImbueRefreshListButton.Hit += AutoImbueRefreshListButton_Hit;

            AutoImbueAllButton = GetCachedUIElement<HudButton>("AutoImbueAllButton");
            AutoImbueAllButton.Hit += AutoImbueAllButton_Hit;

            AutoImbueExcludeMissile = GetCachedUIElement<HudCheckBox>("AutoImbueExcludeMissile");
            if (AutoImbueExcludeMissile != null) {
                AutoImbueExcludeMissile.Checked = ExcludeMissileWeapons.Value;
                AutoImbueExcludeMissile.Change += AutoImbueExcludeMissile_Change;
            }

            AutoImbueExcludeWand = GetCachedUIElement<HudCheckBox>("AutoImbueExcludeWand");
            if (AutoImbueExcludeWand != null) {
                AutoImbueExcludeWand.Checked = ExcludeWandWeapons.Value;
                AutoImbueExcludeWand.Change += AutoImbueExcludeWand_Change;
            }

            AutoImbueExcludeMelee = GetCachedUIElement<HudCheckBox>("AutoImbueExcludeMelee");
            if (AutoImbueExcludeMelee != null) {
                AutoImbueExcludeMelee.Checked = ExcludeMeleeWeapons.Value;
                AutoImbueExcludeMelee.Change += AutoImbueExcludeMelee_Change;
            }
        }

        private void SelectDefaultSalvage(string dmgType) {
            FileService service = CoreManager.Current.Filter<FileService>();

            foreach (KeyValuePair<string, int> row in DefaultImbueList) {
                if (dmgType == row.Key) {
                    var selectSalvage = service.MaterialTable[row.Value];
                    for (int r = 0; r < AutoImbueSalvageCombo.Count; r++) {
                        HudStaticText sal = (HudStaticText)(AutoImbueSalvageCombo[r]);
                        if (sal.Text == selectSalvage.ToString()) {
                            AutoImbueSalvageCombo.Current = r;
                            break;
                        }
                    }
                    break;
                }
            }
        }

        public void CalculateBestDamage(WorldObject item) {
            double fakeMaxDamage = 0;
            double fakeVariance = 0;
            double finalMaxDamage = 0;
            int granite = 0;
            int iron = 0;
            int tinkCount = item.Values(LongValueKey.NumberTimesTinkered);

            if (item.ObjectClass == ObjectClass.MeleeWeapon) {
                double maxDamage = tinkerJobManager.GetMaxDamage(item);
                double variance = item.Values(DoubleValueKey.Variance);

                for (int i = tinkCount + 1; i <= Constants.MAX_TINKS; i++) {
                    if (fakeMaxDamage == 0) {
                        fakeMaxDamage = maxDamage;
                    }
                    if (fakeVariance == 0) {
                        fakeVariance = variance;
                    }

                    double ironDPS = GetDPS(fakeMaxDamage + 1, fakeVariance);
                    double graniteDPS = GetDPS(fakeMaxDamage, fakeVariance * Constants.GRANITE_VARIANCE_MULTIPLIER);

                    if (ironDPS >= graniteDPS) {
                        finalMaxDamage = ironDPS;
                        fakeMaxDamage = fakeMaxDamage + 1;
                        iron++;
                    }
                    else if (graniteDPS > ironDPS) {
                        finalMaxDamage = graniteDPS;
                        fakeVariance = fakeVariance * Constants.GRANITE_VARIANCE_MULTIPLIER;
                        granite++;
                    }
                }
                Logger.Debug($"{(new Weenie(item.Id)).GetName()}: Final max damage: {finalMaxDamage:N2}, {granite} granite, {iron} iron");
            }
            else {
                Logger.Error($"tinkcalc only currently works with melee weapons");
            }
        }

        public void AutoImbueSalvageCombo_Change(object sender, EventArgs e) {
            try {
                PopulateAutoImbue();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void AutoTinkMaxTinksCombo_Change(object sender, EventArgs e) {
            try {
                HudStaticText maxTinksString = (HudStaticText)(AutoTinkMaxTinksCombo[AutoTinkMaxTinksCombo.Current]);
                if (int.TryParse(maxTinksString.Text, out int maxTinks)) {
                    MaxTinks.Value = maxTinks;
                    Logger.WriteToChat("Updated max tink value to " + MaxTinks.Value);
                    Stop();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void AutoImbueDmgTypeCombo_Change(object sender, EventArgs e) {
            try {
                HudStaticText dmgType = (HudStaticText)(AutoImbueDmgTypeCombo[AutoImbueDmgTypeCombo.Current]);
                SelectDefaultSalvage(dmgType.Text);
                PopulateAutoImbue();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void AutoImbueExcludeMissile_Change(object sender, EventArgs e) {
            try {
                ExcludeMissileWeapons.Value = AutoImbueExcludeMissile.Checked;
                // Only refresh if not currently scanning or running imbues
                if (!isPopulating && !isRunning) {
                    PopulateAutoImbue();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void AutoImbueExcludeWand_Change(object sender, EventArgs e) {
            try {
                ExcludeWandWeapons.Value = AutoImbueExcludeWand.Checked;
                // Only refresh if not currently scanning or running imbues
                if (!isPopulating && !isRunning) {
                    PopulateAutoImbue();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void AutoImbueExcludeMelee_Change(object sender, EventArgs e) {
            try {
                ExcludeMeleeWeapons.Value = AutoImbueExcludeMelee.Checked;
                // Only refresh if not currently scanning or running imbues
                if (!isPopulating && !isRunning) {
                    PopulateAutoImbue();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void RefreshForServerChange() {
            try {
                Logger.WriteToChat("AutoTinker: Refreshing UI for server type change...");
                PopulateAutoTinkCombo();
                PopulateAutoImbueSalvageCombo();
                DefaultImbueList = tinkerJobManager.BuildDefaultImbueList();

                // Refresh the current damage type selection
                if (AutoImbueDmgTypeCombo.Current >= 0) {
                    HudStaticText c = (HudStaticText)(AutoImbueDmgTypeCombo[AutoImbueDmgTypeCombo.Current]);
                    SelectDefaultSalvage(c.Text);
                }

                Logger.WriteToChat($"AutoTinker: UI refreshed for {ServerConfiguration.CurrentServer} server");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat("AutoTinker: Error refreshing UI for server change");
            }
        }

        private void PopulateAutoImbue() {
            if (isPopulating) return;
            isPopulating = true;
            tinkerJobManager.ClearAll();
            AutoImbueList.ClearRows();
            List<string> salList = new List<string>();
            HudStaticText dmgType = (HudStaticText)(AutoImbueDmgTypeCombo[AutoImbueDmgTypeCombo.Current]);
            HudStaticText salType = (HudStaticText)(AutoImbueSalvageCombo[AutoImbueSalvageCombo.Current]);
            salList.Add(salType.Text);

            ClearAllTinks();
            ScanInventory();
            tinkerJobManager.ScanInventory();

            new Assessor.Job(UB.Assessor, ref itemsToId, (_) => { }, () => {
                // Unregister event handlers to prevent duplicates
                tinkerJobManager.AutoImbueListFinished -= AutoImbueList_Finished;
                tinkerJobManager.AutoImbueListChanged -= AutoImbueList_Changed;
                
                tinkerJobManager.AutoImbueListFinished += AutoImbueList_Finished;
                tinkerJobManager.AutoImbueListChanged += AutoImbueList_Changed;
                WriteToChat("done scanning");
                
                // Pass exclusion settings to TinkerJobManager
                tinkerJobManager.SetObjectClassExclusions(
                    ExcludeMissileWeapons.Value,
                    ExcludeWandWeapons.Value,
                    ExcludeMeleeWeapons.Value
                );
                
                tinkerJobManager.CreatePossibleMaterialList(salList, false);
                tinkerJobManager.CreateTinkerableItemsList(TinkerableItemDict, dmgType.Text, salType.Text);
                itemsToId.Clear();
                isPopulating = false;
            });
        }

        private void AutoImbueRefreshListButton_Hit(object sender, EventArgs e) {
            try {
                if (!isRunning) {
                    WriteToChat("Be patient... Already made your life easy enough");
                    SetTinkerSkills();
                    PopulateAutoImbue();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void AutoImbueList_Click(object sender, int row, int col) {
            try {
                HudList.HudListRowAccessor imbueListRow = AutoImbueList[row];
                HudStaticText itemID = (HudStaticText)imbueListRow[5];
                if (int.TryParse(itemID.Text, out int item)) {
                    CoreManager.Current.Actions.SelectItem(item);
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void AutoImbueStartButton_Hit(object sender, EventArgs e) {
            try {
                if (CheckTinkerSkillChange()) {
                    Start();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void AutoImbueAllButton_Hit(object sender, EventArgs e) {
            SetTinkerSkills();
            tinkerJobManager.ClearAll();
            AutoImbueList.ClearRows();
            ClearAllTinks();
            ScanInventory();
            tinkerJobManager.ScanInventory();

            new Assessor.Job(UB.Assessor, ref itemsToId, (_) => { }, () => {
                // Unregister event handlers to prevent duplicates
                tinkerJobManager.AutoImbueListFinished -= AutoImbueList_Finished;
                tinkerJobManager.AutoImbueListChanged -= AutoImbueList_Changed;
                
                tinkerJobManager.AutoImbueListFinished += AutoImbueList_Finished;
                tinkerJobManager.AutoImbueListChanged += AutoImbueList_Changed;
                
                // Pass exclusion settings to TinkerJobManager
                tinkerJobManager.SetObjectClassExclusions(
                    ExcludeMissileWeapons.Value,
                    ExcludeWandWeapons.Value,
                    ExcludeMeleeWeapons.Value
                );
                
                tinkerJobManager.CreatePossibleMaterialList(null, true);
                WriteToChat("done scanning");
                tinkerJobManager.CreateTinkerableItemsList(TinkerableItemDict, null, null, true);
                itemsToId.Clear();
            });
        }

        private void AutoImbueStopButton_Hit(object sender, EventArgs e) {
            try {
                Stop();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void ScanInventory() {
            itemsToId.Clear();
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
                    if (tinkerJobManager.CanBeTinkered(wo) && !TinkerableItemDict.ContainsKey(woId)) {
                        TinkerableItemDict.Add(woId, wo.Values(DoubleValueKey.SalvageWorkmanship));
                        itemsToId.Add(woId);
                    }
                }
            }
        }

        private void PopulateAutoImbueDmgTypeCombo() {
            var dmgTypes = Enum.GetValues(typeof(Lib.Constants.DamageTypes));
            foreach (var dmg in dmgTypes) {
                dmgList.Add(dmg.ToString());
            }


            // Add "All" option first
            AutoImbueDmgTypeCombo.AddItem("All", null);

            var sortedDmgList = dmgList.OrderBy(element => element);
            foreach (var dmg in sortedDmgList) {
                AutoImbueDmgTypeCombo.AddItem(dmg, null);
            }
        }

        private void PopulateAutoImbueSalvageCombo() {
            AutoImbueSalvageList.Clear();
            AutoImbueSalvageCombo.Clear();
            FileService service = CoreManager.Current.Filter<FileService>();


            // Add standard imbue salvages
            for (int i = 0; i < service.MaterialTable.Length; i++) {
                var material = service.MaterialTable[i];
                if (TinkerType.SalvageType(i) == 2 && !AutoImbueSalvageList.ContainsKey(material.Name)) {
                    AutoImbueSalvageList.Add(material.Name, i);
                }
            }

            // Add Leaftide-specific imbue salvages if on Leaftide server
            if (UseLeaftideRules.Value) {
                AddLeaftideImbueSalvages(service);
            }

            foreach (var item in AutoImbueSalvageList.OrderBy(i => i.Key)) {
                AutoImbueSalvageCombo.AddItem(item.Key, null);
            }
        }

        private void AddLeaftideImbueSalvages(FileService service) {
            // Add Leaftide-specific salvages manually
            var leaftideSalvages = new Dictionary<string, int> {
                { "Yellow Garnet", Constants.YELLOW_GARNET_MATERIAL_ID },
                { "White Garnet", Constants.WHITE_GARNET_MATERIAL_ID },
                { "Turquoise", Constants.TURQUOISE_MATERIAL_ID }
            };

            foreach (var salvage in leaftideSalvages) {
                if (!AutoImbueSalvageList.ContainsKey(salvage.Key)) {
                    // Verify the material exists in the table
                    try {
                        var material = service.MaterialTable.GetById(salvage.Value);
                        if (material != null && !string.IsNullOrEmpty(material.Name)) {
                            AutoImbueSalvageList.Add(salvage.Key, salvage.Value);
                            Logger.Debug($"Added Leaftide salvage: {salvage.Key} (ID: {salvage.Value})");
                        }
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Failed to add Leaftide salvage {salvage.Key}: {ex.Message}");
                        // Try adding by name lookup as fallback
                        try {
                            var materialByName = service.MaterialTable.GetByName(salvage.Key);
                            if (materialByName != null) {
                                AutoImbueSalvageList.Add(salvage.Key, materialByName.Id);
                                Logger.Debug($"Added Leaftide salvage by name: {salvage.Key}");
                            }
                        }
                        catch {
                            Logger.WriteToChat($"Warning: Could not find Leaftide salvage: {salvage.Key}");
                        }
                    }
                }
            }
        }

        private void AutoTinkerList_Click(object sender, int row, int col) {
            try {
                HudList.HudListRowAccessor imbueListRow = AutoTinkerList[row];
                HudStaticText itemID = (HudStaticText)imbueListRow[5];
                if (int.TryParse(itemID.Text, out int item)) {
                    CoreManager.Current.Actions.SelectItem(item);
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void AutoTinkStopButton_Hit(object sender, EventArgs e) {
            try {
                Stop();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Stop() {
            try {
                if (!isRunning && !isPopulating) {
                    AutoTinkerList.ClearRows();
                    AutoImbueList.ClearRows();
                    storedTargetItem = null;
                }
                AutoTinkItemNameLabel.Text = "[None]";

                // Unsubscribe from events
                tinkerJobManager.TinkerListChanged -= TinkerList_Changed;
                tinkerJobManager.TinkerListFinished -= TinkerList_Finished;
                tinkerJobManager.TinkerJobChanged -= TinkerJob_Changed;
                tinkerJobManager.TinkerJobFinished -= TinkerJob_Finished;
                tinkerJobManager.AutoImbueListChanged -= AutoImbueList_Changed;
                tinkerJobManager.AutoImbueListFinished -= AutoImbueList_Finished;

                tinkerJobManager.ClearAll();
                tinkerJobManager.Stop();
                isRunning = false;
                isPopulating = false;
                isSelecting = false;
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void ClearAllTinks() {
            AutoTinkerList.ClearRows();
            AutoImbueList.ClearRows();
            TinkerList.Clear();
            PotentialSalvageList.Clear();
            FullSalvageDict.Clear();
            SalvageUsedList.Clear();
            TinkerableItemDict.Clear();
            salvageToBeApplied.Clear();
        }

        private void AutoTinkMinPercentTextBox_Changed(object sender, EventArgs e) {
            try {
                float f = 0;
                if (!string.IsNullOrEmpty(AutoTinkMinPercentTextBox.Text)) {
                    f = float.Parse(AutoTinkMinPercentTextBox.Text, CultureInfo.InvariantCulture.NumberFormat);
                }
                MinPercentage.Value = f;
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void TinkerList_Changed(int itemID, int tinkeredCount, int salvageID, double successChance) {
            UpdateTinkList(tinkeredCount + 1, CoreManager.Current.WorldFilter[itemID], CoreManager.Current.WorldFilter[salvageID], tinkerCalc.DoCalc(salvageID, CoreManager.Current.WorldFilter[itemID], tinkeredCount));
        }

        private void AutoImbueList_Changed(int itemID, int tinkeredCount, int salvageID, double successChance) {
            UpdateAutoImbueList(tinkeredCount + 1, CoreManager.Current.WorldFilter[itemID], CoreManager.Current.WorldFilter[salvageID], successChance);
        }

        private void TinkerList_Finished(object sender, EventArgs e) {
            isPopulating = false;
            tinkerJobManager.TinkerListChanged -= TinkerList_Changed;
            tinkerJobManager.TinkerListFinished -= TinkerList_Finished;
        }

        private void AutoImbueList_Finished(object sender, EventArgs e) {
            isPopulating = false;
            tinkerJobManager.AutoImbueListChanged -= AutoImbueList_Changed;
            tinkerJobManager.AutoImbueListFinished -= AutoImbueList_Finished;
        }

        private void TinkerJob_Finished(object sender, EventArgs e) {
            Stop();
            tinkerJobManager.TinkerJobChanged -= TinkerJob_Changed;
            tinkerJobManager.TinkerJobFinished -= TinkerJob_Finished;
        }

        // Public event for jewelry imbuing UI updates
        public event Action<string, int, bool, int> JewelryTinkerJobChanged;
        public event EventHandler JewelryTinkerJobFinished;

        private void TinkerJob_Changed(string itemName, int salvageID, bool succeeded, int itemID) {
            Logger.Debug($"[AutoTinker] TinkerJob_Changed: itemName={itemName}, salvageID={salvageID}, succeeded={succeeded}, itemID={itemID}");
            UpdateUI(itemName, salvageID, succeeded);
            
            // Fire jewelry-specific event if subscribed - now includes itemID
            JewelryTinkerJobChanged?.Invoke(itemName, salvageID, succeeded, itemID);
        }

        private void PopulateListButton_Hit(object sender, EventArgs e) {
            try {
                if (storedTargetItem == null) {
                    WriteToChat("select an item first");
                    return;
                }

                runType = "single";
                SetTinkerSkills();

                if (isPopulating) {
                    WriteToChat("is populating is running");
                    return;
                }

                // Properly unregister event handlers to prevent duplicates
                tinkerJobManager.TinkerListChanged -= TinkerList_Changed;
                tinkerJobManager.TinkerListFinished -= TinkerList_Finished;
                
                tinkerJobManager.Stop();
                isPopulating = true;
                List<int> rescanItem = new List<int>();
                AutoTinkerList.ClearRows();
                tinkerJobManager.ScanInventory();

                string selectedItem = AutoTinkItemNameLabel.Text;

                List<string> usableSalvageOnItem = new List<string>();
                if (tinkerJobManager.CanBeTinkered(storedTargetItem)) {
                    UpdateNameLabel(storedTargetItem.Id);
                    usableSalvageOnItem = tinkerJobManager.GetUsableSalvage(storedTargetItem.Id);
                    FilterSalvageCombo(usableSalvageOnItem);
                    usableSalvageOnItem = usableSalvageOnItem.Distinct().ToList();

                    tinkerJobManager.CreatePossibleMaterialList(usableSalvageOnItem, false);

                    if (selectedItem == "[None]") {
                        WriteToChat("Select an item first");
                        return;
                    }
                }

                if (!float.TryParse(AutoTinkMinPercentTextBox.Text, out float minPercent)) {
                    minPercent = 0;
                }

                rescanItem.Add(storedTargetItem.Id);

                HudStaticText c = (HudStaticText)(AutoTinkCombo[AutoTinkCombo.Current]);
                string currentSalvageChoice = c.Text;
                HudStaticText maxTinksString = (HudStaticText)(AutoTinkMaxTinksCombo[AutoTinkMaxTinksCombo.Current]);
                if (!int.TryParse(maxTinksString.Text, out int maxTinks)) {
                    maxTinks = Constants.MAX_TINKS;
                }

                new Assessor.Job(UB.Assessor, ref rescanItem, (_) => { }, () => {
                    tinkerJobManager.TinkerListFinished += TinkerList_Finished;
                    tinkerJobManager.TinkerListChanged += TinkerList_Changed;
                    tinkerJobManager.BuildSalvageToBeApplied(storedTargetItem, currentSalvageChoice, runType, maxTinks);
                    tinkerJobManager.BuildTinkerList(storedTargetItem, minPercent, "single", maxTinks);
                    rescanItem.Clear();
                });
                tinkerJob.minPercent = minPercent;
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void UpdateNameLabel(int targetItem) {
            if (targetItem != 0) {
                AutoTinkItemNameLabel.Text = Util.GetObjectName(targetItem);
            }
            else {
                Logger.WriteToChat(Util.GetObjectName(targetItem) + " cannot be tinkered. Please select another item.");
                AutoTinkItemNameLabel.Text = "[None]";
                storedTargetItem = null;
            }
        }

        private void AutoTinkAddSelectedButton_Hit(object sender, EventArgs e) {
            try {
                ClearAllTinks();
                runType = "single";

                if (isSelecting) {
                    WriteToChat("still selecting");
                    return;
                }

                isSelecting = true;
                List<int> scanItem = new List<int>();
                List<string> usableSalvageOnItem = new List<string>();
                tinkerJobManager.ClearAll();
                AutoTinkerList.ClearRows();
                tinkerJobManager.ScanInventory();

                storedTargetItem = CoreManager.Current.WorldFilter[CoreManager.Current.Actions.CurrentSelection];
                Logger.Debug("Selected item " + Util.GetObjectName(storedTargetItem.Id) + storedTargetItem.Id);

                if (!tinkerJobManager.CanBeTinkered(storedTargetItem)) {
                    Logger.WriteToChat("Item cannot be tinkered");
                    isSelecting = false;
                    Stop();
                    return;
                }

                scanItem.Add(storedTargetItem.Id);
                new Assessor.Job(UB.Assessor, ref scanItem, (_) => { }, () => {
                    isSelecting = false;
                    storedTargetItem = CoreManager.Current.WorldFilter[CoreManager.Current.Actions.CurrentSelection];
                    if (tinkerJobManager.CanBeTinkered(storedTargetItem)) {
                        UpdateNameLabel(storedTargetItem.Id);
                        usableSalvageOnItem = tinkerJobManager.GetUsableSalvage(storedTargetItem.Id);
                        FilterSalvageCombo(usableSalvageOnItem);
                        usableSalvageOnItem = usableSalvageOnItem.Distinct().ToList();
                        tinkerJobManager.CreatePossibleMaterialList(usableSalvageOnItem, false);
                        scanItem.Clear();
                    }
                });
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private int GetSpellID(WorldObject targetItem, int i) {
            var spell = Util.FileService.SpellTable.GetById(targetItem.Spell(i));
            return spell.Id;
        }

        private double GetMaxDamage(WorldObject targetItem) {
            double maxDamage = targetItem.Values(LongValueKey.MaxDamage);
            int spellCount = targetItem.SpellCount;

            for (int s = 0; s < spellCount; s++) {
                int spellId = GetSpellID(targetItem, s);
                if (BloodThirstBonuses.TryGetValue(spellId, out int bonus)) {
                    maxDamage += bonus;
                }
            }

            return maxDamage + Constants.BASE_DAMAGE_BONUS;
        }

        private bool CheckSettings() {
            if ((UB.Core.CharacterFilter.CharacterOptions & Constants.CRAFT_SUCCESS_DIALOG_FLAG) == 0) {
                LogError("You must enable the UseCraftSuccessDialog setting!");
                return false;
            }
            return true;
        }

        private void Start() {
            try {
                if (!CheckSettings()) return;
                if (isRunning) {
                    WriteToChat("already running");
                    return;
                }
                
                tinkerJobManager.TinkerJobChanged += TinkerJob_Changed;
                tinkerJobManager.TinkerJobFinished += TinkerJob_Finished;
                tinkerJobManager.Start();
                isRunning = true;
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void WriteTinkerList() {
            foreach (DataRow row in TinkerList.Rows) {
                Logger.Debug(row["tinkeredCount"] + ": Applying ws " + CoreManager.Current.WorldFilter[int.Parse(row["targetSalvageID"].ToString())].Values(DoubleValueKey.SalvageWorkmanship) + " " + row["targetSalvage"] + " " + row["targetSalvageID"] + " to " + row["targetItem"] + " " + row["targetItemID"] + " with a successChance of " + row["successChance"]);
            }
        }

        private int GetTargetItem() {
            foreach (var tinkerableItemID in TinkerableItemDict.OrderBy(i => i.Value)) {
                WorldObject tinkerableItem = CoreManager.Current.WorldFilter[tinkerableItemID.Key];
                if (tinkerJobManager.CanBeTinkered(tinkerableItem)) {
                    Logger.Debug($"GetTargetItem: Selected {Util.GetObjectName(tinkerableItemID.Key)}");
                    return tinkerableItemID.Key;
                }
                else {
                    return 0;
                }
            }
            return 0;
        }

        private void FilterSalvageCombo(List<string> salvageArray) {
            HudStaticText c = (HudStaticText)(AutoTinkCombo[AutoTinkCombo.Current]);
            string currentSalvageChoice = c.Text;
            AutoTinkCombo.Clear();

            foreach (string s in salvageArray) {
                AutoTinkCombo.AddItem(s, null);
            }

            for (int i = 0; i < AutoTinkCombo.Count; i++) {
                HudStaticText s = (HudStaticText)(AutoTinkCombo[i]);
                if (currentSalvageChoice == s.Text) {
                    AutoTinkCombo.Current = i;
                    break;
                }
            }
        }

        private void AutoTinkStartButton_Hit(object sender, EventArgs e) {
            if (CheckTinkerSkillChange() && storedTargetItem != null) {
                Start();
            }
            else {
                Logger.WriteToChat("select an item first");
            }
        }

        private void UpdateTinkList(int tinkCount, WorldObject targetItem, WorldObject targetSalvage, double successChance) {
            try {
                // Check for existing row with same item and salvage combination
                for (int i = 0; i < AutoTinkerList.RowCount; i++) {
                    var existingRow = AutoTinkerList[i];
                    var existingItemIdText = ((HudStaticText)existingRow[5]).Text;
                    var existingSalvageIdText = ((HudStaticText)existingRow[4]).Text;
                    
                    if (int.TryParse(existingItemIdText, out int existingItemId) && 
                        int.TryParse(existingSalvageIdText, out int existingSalvageId)) {
                        if (existingItemId == targetItem.Id && existingSalvageId == targetSalvage.Id) {
                            // Row already exists, don't add duplicate
                            Logger.Debug($"Skipping duplicate row for item {targetItem.Id} and salvage {targetSalvage.Id}");
                            return;
                        }
                    }
                }

                HudList.HudListRowAccessor newTinkRow = AutoTinkerList.AddRow();
                ((HudStaticText)newTinkRow[0]).Text = tinkCount.ToString();
                ((HudStaticText)newTinkRow[1]).Text = Util.GetObjectName(targetItem.Id);

                // Optimized string building
                _stringBuilder.Clear();
                _stringBuilder.Append(Util.GetObjectName(targetSalvage.Id).Replace(" Salvage", ""));
                _stringBuilder.Append('(');
                _stringBuilder.Append(Math.Round(targetSalvage.Values(DoubleValueKey.SalvageWorkmanship), 2, MidpointRounding.AwayFromZero));
                _stringBuilder.Append(") ");

                ((HudStaticText)newTinkRow[2]).Text = _stringBuilder.ToString();
                ((HudStaticText)newTinkRow[3]).Text = successChance.ToString("P");
                ((HudStaticText)newTinkRow[4]).Text = targetSalvage.Id.ToString();
                ((HudStaticText)newTinkRow[5]).Text = targetItem.Id.ToString();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void UpdateAutoImbueList(int tinkCount, WorldObject targetItem, WorldObject targetSalvage, double successChance) {
            try {
                // Check for existing row with same item and salvage combination
                for (int i = 0; i < AutoImbueList.RowCount; i++) {
                    var existingRow = AutoImbueList[i];
                    var existingItemIdText = ((HudStaticText)existingRow[5]).Text;
                    var existingSalvageIdText = ((HudStaticText)existingRow[4]).Text;
                    
                    if (int.TryParse(existingItemIdText, out int existingItemId) && 
                        int.TryParse(existingSalvageIdText, out int existingSalvageId)) {
                        if (existingItemId == targetItem.Id && existingSalvageId == targetSalvage.Id) {
                            // Row already exists, don't add duplicate
                            Logger.Debug($"Skipping duplicate row for item {targetItem.Id} and salvage {targetSalvage.Id}");
                            return;
                        }
                    }
                }

                HudList.HudListRowAccessor newTinkRow = AutoImbueList.AddRow();
                ((HudStaticText)newTinkRow[0]).Text = tinkCount.ToString();
                ((HudStaticText)newTinkRow[1]).Text = Util.GetObjectName(targetItem.Id);

                // Optimized string building
                _stringBuilder.Clear();
                _stringBuilder.Append(Util.GetObjectName(targetSalvage.Id).Replace(" Salvage", ""));
                _stringBuilder.Append('(');
                _stringBuilder.Append(Math.Round(targetSalvage.Values(DoubleValueKey.SalvageWorkmanship), 2, MidpointRounding.AwayFromZero));
                _stringBuilder.Append(") ");

                ((HudStaticText)newTinkRow[2]).Text = _stringBuilder.ToString();
                ((HudStaticText)newTinkRow[3]).Text = successChance.ToString("P");
                ((HudStaticText)newTinkRow[4]).Text = targetSalvage.Id.ToString();
                ((HudStaticText)newTinkRow[5]).Text = targetItem.Id.ToString();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void UpdateUI(string inputItemName, int inputSalvageID, bool succeeded) {
            try {
                var targetColor = succeeded ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                UpdateListColors(AutoTinkerList, inputItemName, inputSalvageID, targetColor);
                UpdateListColors(AutoImbueList, inputItemName, inputSalvageID, targetColor);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void UpdateListColors(HudList targetList, string inputItemName, int inputSalvageID, System.Drawing.Color color) {
            if (targetList.RowCount == 0) return;

            bool foundMatch = false;
            for (int i = 0; i < targetList.RowCount; i++) {
                var listRow = targetList[i];
                // Column 1 contains the item name, Column 4 contains the salvage ID
                var itemNameText = ((HudStaticText)listRow[1]).Text;
                var salvageIdText = ((HudStaticText)listRow[4]).Text;

                if (int.TryParse(salvageIdText, out int salvageId)) {
                    // For AutoImbueList: Match by item name only (salvage IDs change as bags are consumed)
                    // For AutoTinkerList: Match by both item name and salvageID (same item, different salvages)
                    bool isMatch = false;
                    if (targetList == AutoImbueList) {
                        // Imbue mode: match by item name only (salvage bags are consumed/replaced)
                        isMatch = string.Equals(itemNameText, inputItemName, StringComparison.OrdinalIgnoreCase);
                    } else {
                        // Regular Tinker mode: same item with multiple salvages, must match both
                        isMatch = string.Equals(itemNameText, inputItemName, StringComparison.OrdinalIgnoreCase) && 
                                  (salvageId == inputSalvageID);
                    }
                    
                    if (isMatch) {
                        Logger.Debug($"[AutoTinker] UpdateListColors: MATCH found at row {i+1} ({itemNameText}), coloring {(color.Name == "Green" ? "green" : "red")}");
                        for (int c = 0; c < targetList.ColumnCount - 1; c++) {
                            ((HudStaticText)listRow[c]).TextColor = color;
                        }
                        foundMatch = true;
                        break;
                    }
                }
            }
            
            if (!foundMatch) {
                Logger.Debug($"[AutoTinker] UpdateListColors: NO MATCH for itemName='{inputItemName}', salvageID={inputSalvageID} in list {(targetList == AutoImbueList ? "Imbue" : "Tinker")}");
            }
        }

        private void SetTinkerSkills() {
            int jackOfAllTradesBonus = CoreManager.Current.CharacterFilter.GetCharProperty(Constants.JACK_OF_ALL_TRADES_PROPERTY) == 1
                ? Constants.JACK_OF_ALL_TRADES_BONUS
                : 0;

            var characterFilter = CoreManager.Current.CharacterFilter;
            _currentSkills = new TinkerSkills {
                WeaponTinkering = characterFilter.EffectiveSkill[CharFilterSkillType.WeaponTinkering] + jackOfAllTradesBonus,
                MagicItemTinkering = characterFilter.EffectiveSkill[CharFilterSkillType.MagicItemTinkering] + jackOfAllTradesBonus,
                ArmorTinkering = characterFilter.EffectiveSkill[CharFilterSkillType.ArmorTinkering] + jackOfAllTradesBonus,
                ItemTinkering = characterFilter.EffectiveSkill[CharFilterSkillType.ItemTinkering] + jackOfAllTradesBonus
            };
        }

        private bool CheckTinkerSkillChange() {
            int jackOfAllTradesBonus = CoreManager.Current.CharacterFilter.GetCharProperty(Constants.JACK_OF_ALL_TRADES_PROPERTY) == 1
                ? Constants.JACK_OF_ALL_TRADES_BONUS
                : 0;

            var characterFilter = CoreManager.Current.CharacterFilter;

            var currentSkills = new[] {
                characterFilter.EffectiveSkill[CharFilterSkillType.WeaponTinkering] + jackOfAllTradesBonus,
                characterFilter.EffectiveSkill[CharFilterSkillType.MagicItemTinkering] + jackOfAllTradesBonus,
                characterFilter.EffectiveSkill[CharFilterSkillType.ArmorTinkering] + jackOfAllTradesBonus,
                characterFilter.EffectiveSkill[CharFilterSkillType.ItemTinkering] + jackOfAllTradesBonus
            };

            var storedSkills = new[] {
                _currentSkills.WeaponTinkering,
                _currentSkills.MagicItemTinkering,
                _currentSkills.ArmorTinkering,
                _currentSkills.ItemTinkering
            };

            var skillNames = new[] { "weapon", "magic item", "armor", "item" };

            for (int i = 0; i < currentSkills.Length; i++) {
                if (currentSkills[i] < storedSkills[i]) {
                    WriteToChat($"{skillNames[i]} tinkering dropped... stopping tinkering");
                    return false;
                }
            }

            return true;
        }

        private void PopulateAutoTinkCombo() {
            AutoTinkCombo.Clear();
            FileService service = CoreManager.Current.Filter<FileService>();

            // Add standard materials
            for (int i = 0; i < service.MaterialTable.Length; i++) {
                var material = service.MaterialTable[i];
                if (!AutoTinkerSalvageList.ContainsKey(material.Name)) {
                    AutoTinkerSalvageList.Add(material.Name, i);
                }
            }

            // Add Leaftide-specific materials if on Leaftide server
            if (UseLeaftideRules.Value) {
                AddLeaftideTinkerSalvages(service);
            }

            foreach (var item in AutoTinkerSalvageList.OrderBy(i => i.Key)) {
                AutoTinkCombo.AddItem(item.Key, null);
            }
            AutoTinkCombo.AddItem("Granite/Iron", null);
        }

        private void AddLeaftideTinkerSalvages(FileService service) {
            // Add Leaftide-specific salvages for tinkering
            var leaftideSalvages = new Dictionary<string, int> {
                { "Tiger Eye", Constants.TIGER_EYE_MATERIAL_ID },
                // Jewelry tinkers
                { "Amethyst", Constants.AMETHYST_MATERIAL_ID },
                { "Hematite", Constants.HEMATITE_MATERIAL_ID },
                { "Serpentine", Constants.SERPENTINE_MATERIAL_ID }
            };

            foreach (var salvage in leaftideSalvages) {
                if (!AutoTinkerSalvageList.ContainsKey(salvage.Key)) {
                    try {
                        var material = service.MaterialTable.GetById(salvage.Value);
                        if (material != null && !string.IsNullOrEmpty(material.Name)) {
                            AutoTinkerSalvageList.Add(salvage.Key, salvage.Value);
                            Logger.Debug($"Added Leaftide tinker salvage: {salvage.Key} (ID: {salvage.Value})");
                        }
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Failed to add Leaftide tinker salvage {salvage.Key}: {ex.Message}");
                        // Try adding by name lookup as fallback
                        try {
                            var materialByName = service.MaterialTable.GetByName(salvage.Key);
                            if (materialByName != null) {
                                AutoTinkerSalvageList.Add(salvage.Key, materialByName.Id);
                                Logger.Debug($"Added Leaftide tinker salvage by name: {salvage.Key}");
                            }
                        }
                        catch {
                            Logger.WriteToChat($"Warning: Could not find Leaftide tinker salvage: {salvage.Key}");
                        }
                    }
                }
            }
        }

        public void PopulateAutoTinkMaxTinksCombo() {
            AutoTinkMaxTinksCombo.Clear();

            for (int i = 1; i <= Constants.MAX_TINKS; i++) {
                AutoTinkMaxTinksCombo.AddItem(i.ToString(), null);
            }

            if (MaxTinks.Value > 0 && MaxTinks.Value <= Constants.MAX_TINKS) {
                AutoTinkMaxTinksCombo.Current = MaxTinks.Value - 1;
                Logger.Debug("loaded max tink value: " + MaxTinks.Value);
            }
            else {
                AutoTinkMaxTinksCombo.Current = Constants.MAX_TINKS - 1;
            }
        }

        public double GetDPS(double maxDamage, double variance) {
            double minDamage = maxDamage * (1 - variance);
            double critDamage = maxDamage * Constants.CRIT_DAMAGE_MULTIPLIER;
            double avgDamage = (maxDamage + minDamage) * 0.5;

            return Constants.NORMAL_HIT_CHANCE * avgDamage + Constants.CRIT_CHANCE * critDamage;
        }

        /// <summary>
        /// Queue split arrow imbues for missile weapons
        /// </summary>
        /// <param name="weaponIds">Dictionary of weapon ID -> target split count</param>
        /// <param name="autoStart">If true, automatically start imbuing after queueing</param>
        public void QueueSplitArrowImbues(Dictionary<int, int> weaponIds, bool autoStart = false) {
            try {
                // Clear existing jobs
                tinkerJobManager.ClearAll();
                
                // Scan inventory for salvage
                ScanInventory();
                tinkerJobManager.ScanInventory();
                
                // Set up assessor to identify items if needed
                new Assessor.Job(UB.Assessor, ref itemsToId, (_) => { }, () => {
                    // Call the TinkerJobManager method to queue the imbues
                    tinkerJobManager.CreateSplitArrowImbueList(weaponIds, TinkerableItemDict);
                    itemsToId.Clear();
                    
                    // Auto-start if requested
                    if (autoStart) {
                        StartSplitArrowImbuing();
                    }
                });
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error queueing split arrow imbues: {ex.Message}");
            }
        }

        /// <summary>
        /// Start the tinker job for split arrow imbuing (or any queued imbues)
        /// </summary>
        public void StartSplitArrowImbuing() {
            try {
                // If already running, stop it first to reset state
                if (isRunning) {
                    Logger.Debug("AutoTinker already running, stopping first...");
                    Stop();
                }
                
                tinkerJobManager.TinkerJobChanged += TinkerJob_Changed;
                tinkerJobManager.TinkerJobFinished += TinkerJob_Finished;
                tinkerJobManager.Start();
                isRunning = true;
                Logger.WriteToChat("Split arrow imbuing started!");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error starting split arrow imbuing: {ex.Message}");
            }
        }

        /// <summary>
        /// Start the tinker job for jewelry imbuing
        /// </summary>
        public void StartJewelryImbuing() {
            try {
                // If already running, stop it first to reset state
                if (isRunning) {
                    Logger.Debug("AutoTinker already running, stopping first...");
                    Stop();
                }
                
                tinkerJobManager.TinkerJobChanged += TinkerJob_Changed;
                tinkerJobManager.TinkerJobFinished += TinkerJob_Finished_Jewelry;
                tinkerJobManager.Start();
                isRunning = true;
                Logger.WriteToChat("Jewelry imbuing started!");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error starting jewelry imbuing: {ex.Message}");
            }
        }
        
        private void TinkerJob_Finished_Jewelry(object sender, EventArgs e) {
            // Fire jewelry-specific event
            JewelryTinkerJobFinished?.Invoke(this, e);
        }

        /// <summary>
        /// Stop the tinker job
        /// </summary>
        public void StopTinkering() {
            try {
                if (!isRunning) {
                    Logger.WriteToChat("AutoTinker is not running");
                    return;
                }
                
                Stop();
                Logger.WriteToChat("Stopped");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        /// <summary>
        /// Checks if there are any active jewelry jobs in the queue
        /// </summary>
        public bool HasActiveJewelryJobs() {
            try {
                return tinkerJobManager.jobs.Any(job => {
                    var item = CoreManager.Current.WorldFilter[job.itemID];
                    return item != null && item.ObjectClass == ObjectClass.Jewelry;
                });
            }
            catch {
                return false;
            }
        }

        /// <summary>
        /// Checks if there are any active split arrow jobs (missile weapons) in the queue
        /// </summary>
        public bool HasActiveSplitArrowJobs() {
            try {
                return tinkerJobManager.jobs.Any(job => {
                    var item = CoreManager.Current.WorldFilter[job.itemID];
                    return item != null && item.ObjectClass == ObjectClass.MissileWeapon;
                });
            }
            catch {
                return false;
            }
        }
        
        public HashSet<int> GetQueuedJewelryItemIds() {
            var itemIds = new HashSet<int>();
            try {
                foreach (var job in tinkerJobManager.jobs) {
                    var item = CoreManager.Current.WorldFilter[job.itemID];
                    if (item != null && item.ObjectClass == ObjectClass.Jewelry) {
                        itemIds.Add(job.itemID);
                    }
                }
            }
            catch {
                // Ignore errors
            }
            return itemIds;
        }

        /// <summary>
        /// Queue jewelry imbues for jewelry items
        /// </summary>
        /// <param name="itemMaterialPairs">List of tuples: (itemId, materialId)</param>
        /// <param name="autoStart">If true, automatically start imbuing after queueing</param>
        public void QueueJewelryImbues(List<Tuple<int, int>> itemMaterialPairs, bool autoStart = false) {
            try {
                // Clear existing jobs
                tinkerJobManager.ClearAll();
                
                // Scan inventory for salvage
                ScanInventory();
                tinkerJobManager.ScanInventory();
                
                // Set up assessor to identify items if needed
                List<int> itemsToId = new List<int>();
                foreach (var pair in itemMaterialPairs) {
                    var item = CoreManager.Current.WorldFilter[pair.Item1];
                    if (item != null && !item.HasIdData) {
                        itemsToId.Add(pair.Item1);
                    }
                }

                new Assessor.Job(UB.Assessor, ref itemsToId, (_) => { }, () => {
                    // First, count how many of each material type are needed
                    var materialNeeds = new Dictionary<int, int>(); // materialId -> count needed
                    foreach (var pair in itemMaterialPairs) {
                        int materialId = pair.Item2;
                        if (!materialNeeds.ContainsKey(materialId)) {
                            materialNeeds[materialId] = 0;
                        }
                        materialNeeds[materialId]++;
                    }

                    // Count available salvage for each material type
                    var materialAvailable = new Dictionary<int, int>(); // materialId -> count available
                    var inventory = CoreManager.Current.WorldFilter.GetInventory();
                    foreach (var materialId in materialNeeds.Keys) {
                        int count = inventory.Count(item =>
                            item.ObjectClass == ObjectClass.Salvage &&
                            item.Values(LongValueKey.Material, 0) == materialId &&
                            item.Values(LongValueKey.UsesRemaining, 0) == Constants.MAX_SALVAGE_USES);
                        materialAvailable[materialId] = count;
                    }

                    // Report missing salvage
                    var missingMaterials = new List<string>();
                    foreach (var kvp in materialNeeds) {
                        int materialId = kvp.Key;
                        int needed = kvp.Value;
                        int available = materialAvailable.ContainsKey(materialId) ? materialAvailable[materialId] : 0;
                        
                        if (available < needed) {
                            string materialName = GetJewelryMaterialName(materialId);
                            int missing = needed - available;
                            missingMaterials.Add($"{materialName}: need {needed}, have {available} (missing {missing})");
                        }
                    }

                    if (missingMaterials.Any()) {
                        Logger.Debug("[WARNING] Not enough salvage for all jobs:");
                        foreach (var msg in missingMaterials) {
                            Logger.Debug($"  - {msg}");
                        }
                    }

                    // Group by itemId first, then create one job per item with all materials
                    var itemsToProcess = new Dictionary<int, List<int>>(); // itemId -> list of materialIds
                    foreach (var pair in itemMaterialPairs) {
                        int itemId = pair.Item1;
                        int materialId = pair.Item2;
                        
                        if (!itemsToProcess.ContainsKey(itemId)) {
                            itemsToProcess[itemId] = new List<int>();
                        }
                        itemsToProcess[itemId].Add(materialId);
                    }

                    // Track which salvages have been assigned to avoid reusing them
                    var assignedSalvageIds = new HashSet<int>();

                    // Create jobs - one per item with all salvages
                    int jobsCreated = 0;
                    int jobsSkipped = 0;
                    foreach (var kvp in itemsToProcess) {
                        int itemId = kvp.Key;
                        var materialIds = kvp.Value;
                        
                        var item = CoreManager.Current.WorldFilter[itemId];
                        if (item == null) continue;
                        
                        // Skip equipped items - they cannot be imbued
                        if (item.Values(LongValueKey.EquippedSlots, 0) > 0) {
                            Logger.Debug($"[AutoTinker] Skipping equipped item for jewelry imbuing: {Util.GetObjectName(itemId)}");
                            continue;
                        }

                        // Sort materials by priority: Silver (1st), Copper (2nd), Green Jade (3rd), Tourmaline (4th)
                        materialIds = materialIds.OrderBy(mid => GetJewelryMaterialPriority(mid)).ToList();

                        // Find salvage for each material (excluding already assigned salvages)
                        // Create job with only available materials - don't skip item if some are missing
                        var salvages = new List<int>();
                        var missingMaterialsForItem = new List<int>();
                        
                        foreach (var materialId in materialIds) {
                            var salvage = FullSalvageDict.Keys
                                .Select(id => CoreManager.Current.WorldFilter[id])
                                .FirstOrDefault(wo => 
                                    wo != null &&
                                    wo.ObjectClass == ObjectClass.Salvage &&
                                    wo.Values(LongValueKey.Material, 0) == materialId &&
                                    wo.Values(LongValueKey.UsesRemaining, 0) == Constants.MAX_SALVAGE_USES &&
                                    !assignedSalvageIds.Contains(wo.Id)); // Don't reuse already assigned salvage

                            if (salvage != null) {
                                salvages.Add(salvage.Id);
                                assignedSalvageIds.Add(salvage.Id); // Mark as assigned
                            }
                            else {
                                missingMaterialsForItem.Add(materialId);
                            }
                        }

                        // Create job if at least one salvage is available
                        if (salvages.Count > 0) {
                            // Add job directly to the jobs queue with available salvages for this item
                            tinkerJobManager.jobs.Add(new UtilityBelt.Lib.Tinker.TinkerJob() {
                                itemID = itemId,
                                salvageToBeApplied = salvages
                            });
                            jobsCreated++;
                            
                            if (missingMaterialsForItem.Count > 0) {
                                // Log which materials were skipped for this item
                                var missingNames = missingMaterialsForItem.Select(mid => GetJewelryMaterialName(mid));
                                Logger.Debug($"[INFO] Item {Util.GetObjectName(itemId)}: Skipping {string.Join(", ", missingNames)} (not available), applying {salvages.Count} material(s)");
                            }
                        }
                        else {
                            // No salvage available for this item at all
                            jobsSkipped++;
                            var missingNames = materialIds.Select(mid => GetJewelryMaterialName(mid));
                            Logger.Debug($"[WARNING] Item {Util.GetObjectName(itemId)}: Skipped - no salvage available for {string.Join(", ", missingNames)}");
                        }
                    }
                    
                    if (jobsSkipped > 0) {
                        Logger.Debug($"[WARNING] Skipped {jobsSkipped} job(s) due to missing salvage. Created {jobsCreated} job(s).");
                    }
                    else if (jobsCreated > 0) {
                        Logger.Debug($"Created {jobsCreated} jewelry imbue job(s).");
                    }
                    
                    itemsToId.Clear();
                    
                    // Auto-start if requested
                    if (autoStart) {
                        StartJewelryImbuing(); // This will call tinkerJobManager.Start()
                    }
                });
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"Error queueing jewelry imbues: {ex.Message}");
            }
        }

        private int GetJewelryMaterialPriority(int materialId) {
            // Priority order: Silver (1st), Copper (2nd), Green Jade (3rd), Tourmaline (4th)
            // Lower number = higher priority
            switch (materialId) {
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID:
                    return 1;
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID:
                    return 2;
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID:
                    return 3;
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID:
                    return 4;
                default:
                    return 99; // Other materials go last
            }
        }

        private string GetJewelryMaterialName(int materialId) {
            switch (materialId) {
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.COPPER_MATERIAL_ID:
                    return "Copper";
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.SILVER_MATERIAL_ID:
                    return "Silver";
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.GREEN_JADE_MATERIAL_ID:
                    return "Green Jade";
                case UtilityBelt.Lib.Tinker.LeaftideImbueHelper.TOURMALINE_MATERIAL_ID:
                    return "Tourmaline";
                default:
                    return $"Material {materialId}";
            }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}