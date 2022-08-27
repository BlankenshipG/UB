using System;
using System.Collections.Generic;
using System.Linq;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib;
using System.Text.RegularExpressions;
using System.Text;
using System.IO;
using UtilityBelt.Lib.ScriptInterface;
using ACE.DatLoader.Entity;
using Decal.Filters;
using UBCommon.Enums;
using VirindiViewService.Controls;
using System.Collections.ObjectModel;
using Decal.Interop.Inject;
using UBScript.Lib;
using UBScript.Interfaces;
using UtilityBelt.Lib.Expressions;
using ACE.Entity.Enum;
using UBHelper;
using Skill = UBScript.Interfaces.Skill;
using UBLoader.Lib.ScriptInterface;
using Decal.Interop.Filters;
using Harmony;
using EquipMask = UBCommon.Enums.EquipMask;
using System.Collections;

namespace UtilityBelt.Tools {

    [Name("Scripts")]
    [Summary("TODO Scripts")]
    [FullDescription(@"TODO Scripts  ")]
    public class Scripts : ToolBase {
        #region Settings
        [Summary("List of scripts to auto load for this character. Does not take effect until client is restarted.")]
        public readonly Global<ObservableCollection<string>> AutoLoadScripts = new Global<ObservableCollection<string>>(new ObservableCollection<string>());
        #endregion //Settings

        #region Commands

        #region /ub lexec
        [Summary("Run lua code in the global script context.")]
        [Usage("/ub lexec <script>")]
        [Example("/ub lexec 1+1", "returns 2")]
        [CommandPattern("lexec", @"^ *(?<script>.*)$")]
        public void Lexec(string command, Match args) {
            try {
                var watch = new System.Diagnostics.Stopwatch();
                Logger.WriteToChat($"Evaluating script (context `Global`): \"{args.Groups["script"].Value}\"", Logger.LogMessageType.Expression, true, false);
                watch.Start();
                var res = UBLoader.FilterCore.Scripts.GlobalScriptContext.RunText(args.Groups["script"].Value);
                watch.Stop();
                Logger.WriteToChat($"Result: {PrettyPrint(res)} ({Math.Round(watch.ElapsedTicks / 10000.0, 3)}ms)");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private string PrettyPrint(object res) {
            if (res is string)
                return res.ToString();
            if (res is IEnumerable enumer) {
                var results = new List<string>();
                foreach (var r in enumer) {
                    results.Add(PrettyPrint(r));
                }
                return $"[ {string.Join(", ", results.ToArray())} ]";
            }

            return res.ToString();
        }
        #endregion // /ub lexec

        #region /ub lexec
        [Summary("Run lua code in a specified script context.")]
        [Usage("/ub lexecs <name> <script>")]
        [Example("/ub lexecs test 1+1", "returns 2. Runs in the context of a loaded script called 'test'")]
        [CommandPattern("lexecs", @"^ *(?<name>\S+) +(?<script>.*)$")]
        public void Lexecs(string command, Match args) {
            try {
                var name = args.Groups["name"].Value;
                var script = UBLoader.FilterCore.Scripts.GetScript(name);
                if (script == null) {
                    var loadedScripts = string.Join(", ", UBLoader.FilterCore.Scripts.GetAll().Select(s => s.Name).ToArray());
                    Logger.Error($"Unable to find script named `{name}`. Loaded scripts: {loadedScripts}");
                    return;
                }

                var watch = new System.Diagnostics.Stopwatch();
                Logger.WriteToChat($"Evaluating script (context `{name}`): \"{args.Groups["script"].Value}\"", Logger.LogMessageType.Expression, true, false);
                watch.Start();
                var res = script.RunText(args.Groups["script"].Value);
                watch.Stop();
                Logger.WriteToChat($"Result: [{(res == null ? "null" : res.GetType().ToString())}] {res} ({Math.Round(watch.ElapsedTicks / 10000.0, 3)}ms)");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion // /ub lexec

        #region /ub script
        [Summary("Control running ub scripts. Scripts are stored in `Global.ScriptStorageDirectory`. Script names/directories must not contain any spaces.")]
        [Usage("/ub script {start <scriptname> | stop <scriptname>}")]
        [Example("/ub script start myscript", "Starts running the script: `Global.ScriptStorageDirectory` + `/myscript/index.lua` ")]
        [Example("/ub script stop myscript", "Stops running the script: `Global.ScriptStorageDirectory` + `/myscript/index.lua` ")]
        [CommandPattern("script", @"^ *(?<command>start|stop) +(?<scriptname>\S*)$")]
        public void ScriptCommand(string command, Match args) {
            var scriptname = args.Groups["scriptname"].Value;
            switch (args.Groups["command"].Value.ToLower()) {
                case "start":
                    UBLoader.FilterCore.Scripts.StartScript(scriptname);
                    break;
                case "stop":
                    UBLoader.FilterCore.Scripts.StopScript(scriptname);
                    break;
            }
        }
        #endregion // /ub script

        #region /ub asdf
        [Summary("asdf")]
        [Usage("/ub asdf")]
        [Example("/ub asdf", "asdf")]
        [CommandPattern("asdf", @"^ *$")]
        public void asdf(string command, Match args) {


            var watch = new System.Diagnostics.Stopwatch();
            //Logger.WriteToChat($"Evaluating expression: \"{expression}\"", Logger.LogMessageType.Expression, true, false);
            watch.Start();

            var gameState = UBLoader.FilterCore.Scripts.GameState;
            //Logger.WriteToChat($"GameState Hash: {gameState.GetHashCode()}");
            //Logger.WriteToChat($"Vitae is: {gameState.CharacterState.Vitae}%");

            Logger.WriteToChat($"Equipment Ids: {string.Join(", ", gameState.CharacterState.Weenie.EquipmentIds.Select(id => $"0x{id:X8}").ToArray())}");

            foreach (var equipmentId in gameState.CharacterState.Weenie.EquipmentIds) {
                if (gameState.WorldState.Weenies.TryGetValue(equipmentId, out UBScript.Lib.Weenie equipmentWeenie)) {
                    Logger.WriteToChat($"  Found Equipment: 0x{equipmentId:X8} {equipmentWeenie.Name} // {(EquipMask)equipmentWeenie.Value(IntPropertyID.CurrentWieldedLocation)}");
                }
                else {
                    Logger.WriteToChat($"  Couldn't Find Equipment Weenie: 0x{equipmentId:X8}");
                }
            }

            Logger.WriteToChat($"Inventory Ids: {string.Join(", ", gameState.CharacterState.Weenie.ItemIds.Select(id => $"0x{id:X8}").ToArray())}");

            foreach (var itemId in gameState.CharacterState.Weenie.ItemIds) {
                if (gameState.WorldState.Weenies.TryGetValue(itemId, out UBScript.Lib.Weenie itemWeenie)) {
                    Logger.WriteToChat($"  Found Item: 0x{itemWeenie.Id:X8} {itemWeenie.Name} // {itemWeenie._WeenieDesc.Location}");
                }
                else {
                    Logger.WriteToChat($"  Couldn't Find Item Weenie: 0x{itemId:X8}");
                }
            }

            foreach (var enchantment in gameState.CharacterState.AllEnchantments) {
                var spell = gameState.CharacterState.SpellBook[enchantment.SpellId];
                var statName = "";
                if ((enchantment.Flags & EnchantmentFlags.Skill) != 0) {
                    statName = ((SkillID)enchantment.StatKey).ToString();
                }
                else if ((enchantment.Flags & EnchantmentFlags.Attribute) != 0) {
                    statName = ((AttributeID)enchantment.StatKey).ToString();
                }
                else if ((enchantment.Flags & EnchantmentFlags.Attribute2nd) != 0) {
                    statName = ((VitalID)enchantment.StatKey).ToString();
                }


                //Logger.WriteToChat($"Found enchantment: {(spell == null ? "nullspell" : spell.Name)} // id {enchantment.SpellId} // Layer: {enchantment.SpellLayer} // Category: {enchantment.Category} // Power: {enchantment.Power} // Stat: {statName} // Value: {enchantment.StatValue} // Expires: {enchantment.ExpiresAt}");
            }

            //Logger.WriteToChat($"GameState weenie count: {gameState.WorldState.Weenies.Count}");

            //Logger.WriteToChat($"Character {gameState.CharacterState.Weenie.IntId} {gameState.CharacterState.Weenie.Id:X8} {gameState.CharacterState.Weenie.Name}: {gameState.CharacterState.Weenie.Skills.Count} {gameState.CharacterState.Weenie.Attributes.Count} {gameState.CharacterState.Weenie.Vitals.Count}");

            var attributeIds = Enum.GetValues(typeof(AttributeID)).OfType<AttributeID>().ToList();

            //attributeIds.Sort((a, b) => a.ToString().CompareTo(b.ToString()));

            foreach (AttributeID attributeId in attributeIds) {
                //Logger.WriteToChat($"Attribute: {attributeId}");
                var attributeEnchantments = gameState.CharacterState.GetActiveEnchantments(attributeId);
                var enchantmentBonus = attributeEnchantments.Sum(enchantment => enchantment.StatValue);

                if (gameState.CharacterState.Weenie.Attributes.TryGetValue(attributeId, out UBScript.Interfaces.Attribute ubAttr)) {
                    //Logger.WriteToChat($"   UB: {attributeId} Base: {ubAttr.Base} // Current: {ubAttr.Current}");
                    var multEnchants = gameState.CharacterState.GetActiveEnchantments(attributeId).Where(e => (e.Flags & EnchantmentFlags.Multiplicative) != 0);
                    var addEnchants = gameState.CharacterState.GetActiveEnchantments(attributeId).Where(e => (e.Flags & EnchantmentFlags.Additive) != 0);
                    foreach (var enchantment in multEnchants) {
                        var spell = UB.PortalDat.SpellTable.Spells[enchantment.SpellId];
                        //Logger.WriteToChat($"     - Mult {spell.Name} // Flags: {enchantment.Flags} // {enchantment.StatValue}");
                    }
                    foreach (var enchantment in addEnchants) {
                        var spell = UB.PortalDat.SpellTable.Spells[enchantment.SpellId];
                        //Logger.WriteToChat($"     - Add {spell.Name} // Flags: {enchantment.Flags} // {enchantment.StatValue}");
                    }
                }
                else {
                    //Logger.WriteToChat($"   UB: NA"); 
                }

                //var deAttr = UB.Core.CharacterFilter.Attributes[(Decal.Adapter.Wrappers.CharFilterAttributeType)attributeId];
                //var deEffective = UB.Core.CharacterFilter.EffectiveAttribute[(Decal.Adapter.Wrappers.CharFilterAttributeType)attributeId];

                //Logger.WriteToChat($"   DE: Base: {deAttr.Base} // Effective: {deEffective}");
            }

            var xpPercentageBonus = UB.Core.CharacterFilter.Enchantments.Where(e => e.Family == 615).OrderByDescending(e => e.Layer).Select(e => e.Adjustment).FirstOrDefault();
            xpPercentageBonus = Math.Max(xpPercentageBonus, 1f);
            xpPercentageBonus += UB.Core.WorldFilter[UB.Core.CharacterFilter.Id].Values((Decal.Adapter.Wrappers.LongValueKey)234) * 0.05f; // AugmentationBonusXP

            var vitalIds = Enum.GetValues(typeof(VitalID)).OfType<VitalID>().ToList();

            //attributeIds.Sort((a, b) => a.ToString().CompareTo(b.ToString()));

            foreach (VitalID vitalId in vitalIds) {
                if (gameState.CharacterState.Weenie.Vitals.TryGetValue(vitalId, out UBScript.Lib.Vital ubAttr)) {
                    //Logger.WriteToChat($"   UB: {ubAttr.Type} Base: {ubAttr.Base} // Current: {ubAttr.Current} // Max: {ubAttr.Max}");
                    var multEnchants = gameState.CharacterState.GetActiveEnchantments(vitalId).Where(e => (e.Flags & EnchantmentFlags.Multiplicative) != 0);
                    var addEnchants = gameState.CharacterState.GetActiveEnchantments(vitalId).Where(e => (e.Flags & EnchantmentFlags.Additive) != 0);
                    foreach (var enchantment in multEnchants) {
                        var spell = UB.PortalDat.SpellTable.Spells[enchantment.SpellId];
                        //Logger.WriteToChat($"     - Mult {spell.Name} // Flags: {enchantment.Flags} // {enchantment.StatValue}");
                    }
                    foreach (var enchantment in addEnchants) {
                        var spell = UB.PortalDat.SpellTable.Spells[enchantment.SpellId];
                        //Logger.WriteToChat($"     - Add {spell.Name} // Flags: {enchantment.Flags} // {enchantment.StatValue}");
                    }
                }

                //var deAttr = UB.Core.CharacterFilter.Attributes[(Decal.Adapter.Wrappers.CharFilterAttributeType)attributeId];
                //var deEffective = UB.Core.CharacterFilter.EffectiveAttribute[(Decal.Adapter.Wrappers.CharFilterAttributeType)attributeId];

                //Logger.WriteToChat($"   DE: Base: {deAttr.Base} // Effective: {deEffective}");
            }

            //*
            var skillIds = Enum.GetValues(typeof(SkillID)).OfType<SkillID>().ToList();

            //skillIds.Sort((a, b) => a.ToString().CompareTo(b.ToString()));
            foreach (SkillID skillId in skillIds) {
                Skill ubSkill = null;

                string ubSkillText = "";
                string deSkillText = "";
                bool hasUBSkill = false;
                bool hasDESkill = false;

                if (!gameState.CharacterState.Weenie.Skills.TryGetValue(skillId, out ubSkill)) {
                    //ubSkillText = $"   UB: No skill ({skillId})";
                }
                else {
                    hasUBSkill = true;

                    //ubSkillText = $"   UB: {skillId} Base: {ubSkill.Base} Effective: {ubSkill.Effective} Points:{ubSkill.InitLevel + ubSkill.PointsRaised} Training: {ubSkill.Training}";
                }

                if (hasUBSkill || hasDESkill) {
                    //Logger.WriteToChat($"Check Skill {skillId}:");
                    //Logger.WriteToChat(ubSkillText);
                    //Logger.WriteToChat(deSkillText);
                }
            }

            //Logger.WriteToChat($"Vitae: {gameState.CharacterState.Vitae}");
            //*/

            watch.Stop();
            Logger.WriteToChat($"Result: ({Math.Round(watch.ElapsedTicks / 10000.0, 3)}ms)", Logger.LogMessageType.Expression);

            //try {  
            /*
                Logger.WriteToChat($"Found spell id asdf: {0x00000006}");
                
                var components = ACE.DatLoader.FileTypes.SpellTable.GetSpellFormula(UB.PortalDat.SpellTable, 4311, UB.Core.CharacterFilter.AccountName);

                Logger.WriteToChat($"Found {components.Count} components");

                foreach (var componentId in components) {
                    var component = UB.PortalDat.SpellComponentsTable.SpellComponents[componentId];
                    Logger.WriteToChat($"Needs component: 9x{componentId:X8} // {component.Name} // {component.Type} // {component.Time}");
                }
              */
            //}
            //catch (Exception ex) { Logger.LogException(ex); }
        }
        /*
        public enum Scarab {
            Lead = 1,
            Iron = 2,
            Copper = 3,
            Silver = 4,
            Gold = 5,
            Pyreal = 6,
            Diamond = 110,
            Platinum = 112,
            Dark = 192,
            Mana = 193
        }

        /// <summary>
        /// A mapping of scarabs => their spell levels
        /// If the first component in a spell is a scarab,
        /// the client uses this to determine the spell level,
        /// for things like the spellbook filters.
        /// </summary>
        public static Dictionary<Scarab, uint> ScarabLevel = new Dictionary<Scarab, uint>()
        {
            { Scarab.Lead,     1 },
            { Scarab.Iron,     2 },
            { Scarab.Copper,   3 },
            { Scarab.Silver,   4 },
            { Scarab.Gold,     5 },
            { Scarab.Pyreal,   6 },
            { Scarab.Diamond,  6 },
            { Scarab.Platinum, 7 },
            { Scarab.Dark,     7 },
            { Scarab.Mana,     8 }
        };

        /// <summary>
        /// A mapping of scarabs => their power levels
        /// </summary>
        public static Dictionary<Scarab, uint> ScarabPower = new Dictionary<Scarab, uint>()
        {
            { Scarab.Lead,     1 },
            { Scarab.Iron,     2 },
            { Scarab.Copper,   3 },
            { Scarab.Silver,   4 },
            { Scarab.Gold,     5 },
            { Scarab.Pyreal,   6 },
            { Scarab.Diamond,  7 },
            { Scarab.Platinum, 8 },
            { Scarab.Dark,     9 },
            { Scarab.Mana,    10 }
        };

        /// <summary>
        /// Returns TRUE if this spell component is a scarab
        /// </summary>
        /// <param name="componentID">The ID from the spell components table</param>
        public static bool IsScarab(uint componentID) {
            return Enum.IsDefined(typeof(Scarab), (int)componentID);
        }

        public List<uint> GetFociFormula(List<uint> Components) {
            var FociFormula = new List<uint>();

            // Add all the scarabs (remember, some spells have multiple scarabs, like Ring spells)
            for (var i = 0; i < Components.Count; i++) {
                var component = Components[i];
                if (IsScarab(component) || component == 111)    // added: chorizite, as per client
                    FociFormula.Add(component);
            }

            uint Power = 0;

            if (Components == null || Components.Count == 0) {
                Power = 0;
            }
            else if (!IsScarab(Components[0])) {
                Power = 0;
            }
            else {
                Power = ScarabPower[(Scarab)Components[0]];
            }

            // Number of Prismatic Tapers is based on the spell "power"
            // See client CSpellBase::InqScarabOnlyFormula
            var numTapers = 0;
            switch (Power) {
                case 1:
                    numTapers = 1;
                    break;
                case 2:
                    numTapers = 2;
                    break;
                case 3:
                case 4:
                case 7:
                    numTapers = 3;
                    break;
                case 5:
                case 6:
                case 8:
                case 9:
                case 10:
                    numTapers = 4;
                    break;
            }

            for (var i = 0; i < numTapers; i++)
                FociFormula.Add(188);   // prismatic taper

            return FociFormula;
        }

        /// <summary>
        /// Returns the correct spell formula, which is hashed from a player's account name
        /// </summary>
        public static List<uint> GetSpellFormula(uint spellId, string accountName) {
            SpellBase spell = UBLoader.FilterCore.PortalDat.SpellTable.Spells[spellId];

            switch (spell.FormulaVersion) {
                case 1:
                    return RandomizeVersion1(spell, accountName);
                case 2:
                    return RandomizeVersion2(spell, accountName);
                case 3:
                    return RandomizeVersion3(spell, accountName);
                default:
                    return spell.Formula;
            }
        }

        /// <summary>
        /// Generates a hash based on the string. Used to decrypt spell formulas and calculate taper rotation for players.
        /// </summary>
        public static uint ComputeHash(string strToHash) {
            long result = 0;

            if (strToHash.Length > 0) {
                //Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                byte[] str = Encoding.GetEncoding(1252).GetBytes(strToHash);

                foreach (sbyte c in str) {
                    result = c + (result << 4);

                    if ((result & 0xF0000000) != 0)
                        result = (result ^ ((result & 0xF0000000) >> 24)) & 0x0FFFFFFF;
                }
            }

            return (uint)result;
        }

        private const uint LOWEST_TAPER_ID = 63; // This is the lowest id in the SpellComponentTable of a taper (Red Taper)

        private static List<uint> RandomizeVersion1(SpellBase spell, string accountName) {
            List<uint> comps = new List<uint>(spell.Formula);
            bool hasTaper1 = false;
            bool hasTaper2 = false;
            bool hasTaper3 = false;

            uint key = ComputeHash(accountName);
            uint seed = key % 0x13D573;

            uint scarab = comps[0];
            int herb_index = 1;
            if (comps.Count > 5) {
                herb_index = 2;
                hasTaper1 = true;
            }
            uint herb = comps[herb_index];

            int powder_index = herb_index + 1;
            if (comps.Count > 6) {
                powder_index++;
                hasTaper2 = true;
            }
            uint powder = comps[powder_index];

            int potion_index = powder_index + 1;
            uint potion = comps[potion_index];

            int talisman_index = potion_index + 1;
            if (comps.Count > 7) {
                talisman_index++;
                hasTaper3 = true;
            }
            uint talisman = comps[talisman_index];

            if (hasTaper1)
                comps[1] = (powder + 2 * herb + potion + talisman + scarab) % 0xC + LOWEST_TAPER_ID;

            if (hasTaper2)
                comps[3] = (scarab + herb + talisman + 2 * (powder + potion)) * (seed / (scarab + (powder + potion))) % 0xC + LOWEST_TAPER_ID;

            if (hasTaper3)
                comps[6] = (powder + 2 * talisman + potion + herb + scarab) * (seed / (talisman + scarab)) % 0xC + LOWEST_TAPER_ID;

            return comps;
        }

        private static List<uint> RandomizeVersion2(SpellBase spell, string accountName) {
            List<uint> comps = new List<uint>(spell.Formula);

            uint key = ComputeHash(accountName);
            uint seed = key % 0x13D573;

            uint p1 = comps[0];
            uint c = comps[4];
            uint x = comps[5];
            uint a = comps[7];

            comps[3] = (a + 2 * comps[0] + 2 * c * x + comps[0] + comps[2] + comps[1]) % 0xC + LOWEST_TAPER_ID;
            comps[6] = (a + 2 * p1 * comps[2] + 2 * x + p1 * comps[2] + c) * (seed / (comps[1] * a + 2 * c)) % 0xC + LOWEST_TAPER_ID;

            return comps;
        }

        private static List<uint> RandomizeVersion3(SpellBase spell, string accountName) {
            List<uint> comps = new List<uint>(spell.Formula);

            uint key = ComputeHash(accountName);
            uint seed1 = key % 0x13D573;
            uint seed2 = key % 0x4AEFD;
            uint seed3 = key % 0x96A7F;
            uint seed4 = key % 0x100A03;
            uint seed5 = key % 0xEB2EF;
            uint seed6 = key % 0x121E7D;

            uint compHash0 = (seed1 + comps[0]) % 0xC;
            uint compHash1 = (seed2 + comps[1]) % 0xC;
            uint compHash2 = (seed3 + comps[2]) % 0xC;
            uint compHash4 = (seed4 + comps[4]) % 0xC;
            uint compHash5 = (seed5 + comps[5]) % 0xC;

            // Some spells don't have the full number of comps. 2697 ("Aerfalle's Touch"), is one example.
            uint compHash7;
            if (comps.Count < 8)
                compHash7 = (seed6 + 0) % 0xC;
            else
                compHash7 = (seed6 + comps[7]) % 0xC;

            comps[3] = (compHash0 + compHash1 + compHash2 + compHash4 + compHash5 + compHash2 * compHash5 + compHash0 * compHash1 + compHash7 * (compHash4 + 1)) % 0xC + LOWEST_TAPER_ID;
            comps[6] = (compHash0 + compHash1 + compHash2 + compHash4 + key % 0x65039 % 0xC + compHash7 * (compHash4 * (compHash0 * compHash1 * compHash2 * compHash5 + 7) + 1) + compHash5 + 4 * compHash0 * compHash1 + compHash0 * compHash1 + 11 * compHash2 * compHash5) % 0xC + LOWEST_TAPER_ID;

            return comps;
        }
        */
        #endregion // /ub asdf

        #region /ub asdf2
        [Summary("asdf2")]
        [Usage("/ub asdf2")]
        [Example("/ub asdf2", "asdf")]
        [CommandPattern("asdf2", @"^ *$")]
        public void asdf2(string command, Match args) {
        }
        #endregion // /ub asdf2

        #endregion //Commands

        HudList UIScriptList;
        HudCombo UIAvailableScriptsCombo;
        HudButton UILoadSelectedScriptButton;

        public Scripts(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();

            UIScriptList = (HudList)UB.MainView.view["ScriptList"];
            UIAvailableScriptsCombo = (HudCombo)UB.MainView.view["AvailableScriptsCombo"];
            UILoadSelectedScriptButton = (HudButton)UB.MainView.view["LoadSelectedScriptButton"];

            if (!UBLoader.FilterCore.Global.EnableScripts)
                return;

            UBLoader.FilterCore.Scripts.OnScriptStarted += Scripts_OnScriptStarted;
            UBLoader.FilterCore.Scripts.OnScriptStopped += Scripts_OnScriptStopped;
            UBLoader.FilterCore.Scripts.OnScriptPaused += Scripts_OnScriptPaused;
            UBLoader.FilterCore.Scripts.OnScriptUnpaused += Scripts_OnScriptUnpaused;

            UB.MainView.view.VisibleChanged += View_VisibleChanged;
            UIScriptList.Click += UIScriptList_Click;
            UIAvailableScriptsCombo.GotFocus += UIAvailableScriptsCombo_GotFocus;
            UILoadSelectedScriptButton.Hit += UILoadSelectedScriptButton_Hit;

            LoadScripts();
        }

        private void UILoadSelectedScriptButton_Hit(object sender, EventArgs e) {
            try {
                if (UIAvailableScriptsCombo.Count == 0) {
                    return;
                }

                var selectedScript = ((HudStaticText)UIAvailableScriptsCombo[UIAvailableScriptsCombo.Current]).Text;
                UBLoader.FilterCore.Scripts.StartScript(selectedScript);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void UIAvailableScriptsCombo_GotFocus(object sender, EventArgs e) {
            try {
                PopulateAvailableScripts();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void PopulateAvailableScripts() {
            var availableScripts = UBLoader.FilterCore.Scripts.GetAvailable();
            var newCurrent = 0;
            var current = "";
            if (UIAvailableScriptsCombo.Count > 0)
                current = ((HudStaticText)UIAvailableScriptsCombo[UIAvailableScriptsCombo.Current]).Text;
            UIAvailableScriptsCombo.Clear();

            var _i = 0;
            foreach (var script in availableScripts) {
                if (script.Equals(current))
                    newCurrent = _i;
                UIAvailableScriptsCombo.AddItem(script, script);
                _i++;
            }

            UIAvailableScriptsCombo.Current = newCurrent;
        }

        private void UIScriptList_Click(object sender, int row, int col) {
            try {
                var scriptName = ((HudStaticText)UIScriptList[row][0]).Text;

                switch (col) {
                    case 0: // name
                        break;
                    case 1: // AutoLoad
                        break;
                    case 2: // status
                        break;
                    case 3: // stop
                        UBLoader.FilterCore.Scripts.StopScript(scriptName);
                        break;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void View_VisibleChanged(object sender, EventArgs e) {
            try {
                if (UB.MainView.view.Visible)
                    RefreshUI();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        #region Script Events
        private void Scripts_OnScriptUnpaused(object sender, UBScript.EventArgs.ScriptEventArgs e) {
            try {
                RefreshUI();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Scripts_OnScriptPaused(object sender, UBScript.EventArgs.ScriptEventArgs e) {
            try {
                RefreshUI();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Scripts_OnScriptStopped(object sender, UBScript.EventArgs.ScriptEventArgs e) {
            try {
                RefreshUI();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Scripts_OnScriptStarted(object sender, UBScript.EventArgs.ScriptEventArgs e) {
            try {
                RefreshUI();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion // Script Events

        private void RefreshUI() {
            UIScriptList.ClearRows();
            var allScripts = UBLoader.FilterCore.Scripts.GetAll();
            foreach (var script in allScripts) {
                var isGlobalAutoLoad = UBLoader.FilterCore.Global.AutoLoadScripts.Value.Contains(script.Name);
                var isAccountAutoLoad = UBLoader.FilterCore.Account.AutoLoadScripts.Value.Contains(script.Name);
                var isCharacterAutoLoad = AutoLoadScripts.Value.Contains(script.Name);

                var row = UIScriptList.AddRow();
                ((HudStaticText)row[0]).Text = script.Name;
                ((HudStaticText)row[1]).Text = (isGlobalAutoLoad ? "Global" : (isAccountAutoLoad ? "Account" : (isCharacterAutoLoad ? "Character" : "None")));
                ((HudStaticText)row[2]).Text = script.CurrentState.ToString();
                ((HudPictureBox)row[3]).Image = 0x060011F8; // stop
            }

            PopulateAvailableScripts();
        }

        private void LoadScripts() {
            foreach (var script in AutoLoadScripts.Value) {
                try {
                    UBLoader.FilterCore.Scripts.StartScript(script);
                }
                catch (Exception ex) { Logger.LogException(ex); }
            }
        }

        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
            UB.MainView.view.VisibleChanged -= View_VisibleChanged;
            UIScriptList.Click -= UIScriptList_Click;

            UBLoader.FilterCore.Scripts.OnScriptStarted -= Scripts_OnScriptStarted;
            UBLoader.FilterCore.Scripts.OnScriptStopped -= Scripts_OnScriptStopped;
            UBLoader.FilterCore.Scripts.OnScriptPaused -= Scripts_OnScriptPaused;
            UBLoader.FilterCore.Scripts.OnScriptUnpaused -= Scripts_OnScriptUnpaused;
        }
    }
}
