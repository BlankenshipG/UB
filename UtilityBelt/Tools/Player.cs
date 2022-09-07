using System;
using System.Drawing;
using UtilityBelt.Lib;
using UBLoader.Lib.Settings;
using AcClient;
using System.Runtime.InteropServices;
using ImGuiNET;


namespace UtilityBelt.Tools {
    [Name("Player")]
    [Summary("Player")]
    [FullDescription(@"TODO: Write this. This is still under development.")]
    public class Player : ToolBase {
        private UBService.Hud hud;
        #region Config

        #endregion
        #region Commands
        #region /ub player augs
        [Summary("Open Player Data")]
        [Usage("/ub player (aug|int|int64|bool|float|did|iid|str|pos|skill)s?")]
        [CommandPattern("player", @"^(?<cmd>aug|int|int64|bool|float|did|iid|str|pos|skill)s?$", false)]
        public unsafe void DoPlayer(string _, System.Text.RegularExpressions.Match args) {
            switch (args.Groups["cmd"].Value) {
                case "int":
                    //Panel_LoadPage = Player_Ints_LoadPage;
                    Panel_Title = "Player Ints";
                    break;
            }
            EnablePanel();
        }
        #endregion
        #endregion
        #region Expressions

        #endregion
        #region Common Interface

        #endregion
        #region Initialization
        public Player(UtilityBeltPlugin ub, string name) : base(ub, name) { }
        public override void Init() {
            base.Init();
        }
        #endregion
        #region Overall Enable/Disable
        public unsafe void EnablePanel() {
            Hud_Show();
        }
        public void DisablePanel() {
            Hud_Hide();
        }
        #endregion
        #region Hud Show/Hide
        internal void Hud_Show() {
            Hud_Hide();
            hud = UBService.HudManager.CreateHud("Player ...");
            hud.ShowInBar = false;
            hud.ShouldHide += Hud_ShouldHide;
            hud.Render += Hud_Render;
            hud.PreRender += Hud_PreRender;

            hud.WindowSettings |= ImGuiWindowFlags.AlwaysAutoResize;
            hud.WindowSettings |= ImGuiWindowFlags.NoResize;
        }
        public void Hud_Hide() {
            if (hud != null) {
                hud.ShouldHide -= Hud_ShouldHide;
                hud.Render -= Hud_Render;
                hud.PreRender -= Hud_PreRender;
                hud.Dispose();
                hud = null;
            }
        }
        #endregion
        #region Hud Events
        public UBHud.Event Panel_LoadPage = null;
        public string Panel_Title = "";
        private void Hud_PreRender(object sender, EventArgs e) {

        }
        private unsafe void Hud_Render(object sender, EventArgs e) {
            try {
                if (ImGui.BeginTabBar("Player", ImGuiTabBarFlags.None)) {
                    if (ImGui.BeginTabItem("INT")) {
                        ImGui.Text(Panel_Title);
                        if (ImGui.Button("<< PREV", new Vector2(100, 20))) {
                            //Page_PREV();
                        }
                        ImGui.Text("1-69 of 420");
                        if (ImGui.Button("NEXT >>", new Vector2(100, 20))) {
                            //Page_NEXT();
                        }
                        ImGui.EndTabItem();
                    }
                    if (ImGui.BeginTabItem("INT64")) {
                        ImGui.EndTabItem();
                    }
                    if (ImGui.BeginTabItem("BOOL")) {
                        ImGui.EndTabItem();
                    }
                    if (ImGui.BeginTabItem("FLOAT")) {
                        ImGui.EndTabItem();
                    }
                    if (ImGui.BeginTabItem("STR")) {
                        ImGui.EndTabItem();
                    }
                    if (ImGui.BeginTabItem("DID")) {
                        ImGui.EndTabItem();
                    }
                    if (ImGui.BeginTabItem("IID")) {
                        ImGui.EndTabItem();
                    }
                    if (ImGui.BeginTabItem("POS")) {
                        ImGui.EndTabItem();
                    }
                    if (ImGui.BeginTabItem("SKILL")) {
                        ImGui.EndTabItem();
                    }
                    ImGui.EndTabBar();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        private void Hud_ShouldHide(object sender, EventArgs e) {
            WriteToChat("Window closed, disable me!");
        }
        #endregion

        //public unsafe void Player_Ints_LoadPage() {
        //    CBaseQualities* playerQualities = &(*CPhysicsObj.player_object)->weenie_obj->m_pQualities->a0.a1;
        //    var table = playerQualities->_intStatsTable;
        //    AcClient.PackableHashData<uint, uint>*[] mytable = new AcClient.PackableHashData<uint, uint>*[16];
        //    if (StartIDX >= table->_currNum) StartIDX = 0;
        //    table->CopyTo(mytable, StartIDX);
        //    int iter = 0;
        //    foreach (var j in mytable) {
        //        if (j == null) continue;
        //        string left = $"{j->_key}";
        //        string text = $"{(STypeInt)j->_key}";
        //        string right = $"{j->_data}";
        //        Blocks.Add(new UBHud.Block(hud, new Rectangle(0, (20 * (iter + 1)), panelWidth, 20), left, text, right, left + ':' + right, 0));
        //        iter++;
        //    }
        //    titlebar.IndexLabel.Text = $"{StartIDX + 1}-{((StartIDX + 17) > table->_currNum ? table->_currNum : (StartIDX + 17))}";
        //}



        //TODO:
        /*
[11:30 PM] Hells: for credits i think its just a quest flag + adds one to TotalSkillCredits int 23 / AvailableSkillCredits int 24
quest flag for lum skill credit LumAugSkillQuest
https://github.com/ACEmulator/ACE-World-16PY-Patches/blob/master/Database/Patches/9%20WeenieDefaults/Creature/Human/43398%20Nalicana.sql#L365 
[11:36 PM] Hells: quest flag for benediction LesserBenedictionAug 
https://github.com/ACEmulator/ACE-World-16PY-Patches/blob/master/Database/Patches/9%20WeenieDefaults/Creature/Human/34259%20Donatello%20Linante.sql 
[11:36 PM] Hells: blackmoors favor is a bool
[11:36 PM] Hells: https://github.com/ACEmulator/ACE/blob/master/Source/ACE.Server/WorldObjects/Player_Networking.cs#L485
        */
        #region Static Augmentation Data
        public struct AugType {
            public STypeInt stype;
            public string name;
            public int repeat_count;
            public string poc;
            public AugType(STypeInt _stype, string _name, int _repeat_count, string _poc) {
                stype = _stype;
                name = _name;
                repeat_count = _repeat_count;
                poc = _poc;
            }
            public override string ToString() {
                return $"{stype}({(int)stype}) {name} {(repeat_count > 1 ? $"(*{repeat_count})" : "")} poc:{poc}";
            }
        }

        public AugType[] augTypes = new AugType[] {
            new AugType(STypeInt.LUM_AUG_DAMAGE_RATING,"Aura of Valor",5,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.LUM_AUG_DAMAGE_REDUCTION_RATING,"Aura of Protection",5,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.LUM_AUG_CRIT_DAMAGE_RATING,"Aura of Glory",5,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.LUM_AUG_CRIT_REDUCTION_RATING,"Aura of Temperance",5,"Nalicana,Asheron's Castle"),
//            new AugType(STypeInt.LUM_AUG_SURGE_EFFECT_RATING,"Aura of Surge Effect",5,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.LUM_AUG_SURGE_CHANCE_RATING,"Aura of Aetheric Vision",5,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.LUM_AUG_ITEM_MANA_USAGE,"Aura of Mana Flow",5,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.LUM_AUG_ITEM_MANA_GAIN,"Aura of Mana Infusion",5,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.LUM_AUG_HEALING_RATING,"Aura of Purity",5,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.LUM_AUG_SKILLED_CRAFT,"Aura of Craftsman",5,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.LUM_AUG_SKILLED_SPEC,"Aura of Specialization",5,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.LUM_AUG_ALL_SKILLS,"Aura of World",10,"Nalicana,Asheron's Castle"),
            new AugType(STypeInt.AUGMENTATION_INCREASED_CARRYING_CAPACITY,"Might of the Seventh Mule",5,"Husoon,Zaikhal"),
            new AugType(STypeInt.AUGMENTATION_EXTRA_PACK_SLOT,"Shadow of the Seventh Mule",1,"Dumida bint Ruminre,Zaikhal"),
            new AugType(STypeInt.AUGMENTATION_INFUSED_WAR_MAGIC,"Infused War Magic",1,"Raphel Detante,Silyun"),
            new AugType(STypeInt.AUGMENTATION_INFUSED_LIFE_MAGIC,"Infused Life Magic",1,"Akemi Fei,Hebian-To"),
            new AugType(STypeInt.AUGMENTATION_INFUSED_ITEM_MAGIC,"Infused Item Magic",1,"Gan Fo,Hebian-To"),
            new AugType(STypeInt.AUGMENTATION_INFUSED_CREATURE_MAGIC,"Infused Creature Magic",1,"Gustuv Lansdown,Cragstone"),
            new AugType(STypeInt.AUGMENTATION_INFUSED_VOID_MAGIC,"Infused Void Magic",1,"Morathe,Candeth Keep"),
            new AugType(STypeInt.AUGMENTATION_LESS_DEATH_ITEM_LOSS,"Clutch of the Miser",3,"Rohula bint Ludun,Ayan Baqur"),
            new AugType(STypeInt.AUGMENTATION_SPELLS_REMAIN_PAST_DEATH,"Enduring Enchantment",1,"Erik Festus,Ayan Baqur"),
            new AugType(STypeInt.AUGMENTATION_BONUS_XP,"Quick Learner",1,"Rickard Dumalia,Silyun"),
            new AugType(STypeInt.AUGMENTATION_FASTER_REGEN,"Innate Renewal",2,"Alison Dulane,Bandit Castle"),
//            new AugType(STypeInt.AUGMENTATION_STAT,"Stat",10,",Fiun Outpost"),
//            new AugType(STypeInt.AUGMENTATION_FAMILY_STAT,"Family Stat",10,",Fiun Outpost"),
            new AugType(STypeInt.AUGMENTATION_INNATE_FAMILY,"Innate Family",10,",Fiun Outpost"),
            new AugType(STypeInt.AUGMENTATION_INNATE_STRENGTH,"Reinforcement of the Lugians",10,"Fiun Luunere,Fiun Outpost"),
            new AugType(STypeInt.AUGMENTATION_INNATE_ENDURANCE,"Bleeargh's Fortitude",10,"Fiun Ruun,Fiun Outpost"),
            new AugType(STypeInt.AUGMENTATION_INNATE_COORDINATION,"Oswald's Enhancement",10,"Fiun Bayaas,Fiun Outpost"),
            new AugType(STypeInt.AUGMENTATION_INNATE_QUICKNESS,"Siraluun's Blessing",10,"Fiun Riish,Fiun Outpost"),
            new AugType(STypeInt.AUGMENTATION_INNATE_FOCUS,"Enduring Calm",10,"Fiun Vasherr,Fiun Outpost"),
            new AugType(STypeInt.AUGMENTATION_INNATE_SELF,"Steadfast Will",10,"Fiun Noress,Fiun Outpost"),
            new AugType(STypeInt.AUGMENTATION_RESISTANCE_FAMILY,"Resistance Family",2,"N/A,N/A"),
            new AugType(STypeInt.AUGMENTATION_RESISTANCE_BLUNT,"Enhancement of the Mace Turner",2,"Nawamara Dia,Hebian-To"),
            new AugType(STypeInt.AUGMENTATION_RESISTANCE_SLASH,"Enhancement of the Blade Turner",2,"Ilin Wis,Hebian-To"),
            new AugType(STypeInt.AUGMENTATION_RESISTANCE_PIERCE,"Enhancement of the Arrow Turner",2,"Kyujo Rujen,Hebian-To"),
            new AugType(STypeInt.AUGMENTATION_RESISTANCE_LIGHTNING,"Storm's Enhancement",2,"Enli Yuo,Hebian-To"),
            new AugType(STypeInt.AUGMENTATION_RESISTANCE_FIRE,"Fiery Enhancement",2,"Rikshen Ri,Hebian-To"),
            new AugType(STypeInt.AUGMENTATION_RESISTANCE_FROST,"Icy Enhancement",2,"Lu Bao,Hebian-To"),
            new AugType(STypeInt.AUGMENTATION_RESISTANCE_ACID,"Caustic Enhancement",2,"Shujio Milao,Hebian-To"),
            new AugType(STypeInt.AUGMENTATION_CRITICAL_DEFENSE,"Critical Protection",1,"Piersanti Linante,Sanamar"),
            new AugType(STypeInt.AUGMENTATION_DAMAGE_BONUS,"Frenzy of the Slayer",1,"Neela Nashua,Bandit Castle"),
            new AugType(STypeInt.AUGMENTATION_DAMAGE_REDUCTION,"Iron Skin of the Invincible",1,"Emily Yarow,Cragstone"),
            new AugType(STypeInt.AUGMENTATION_CRITICAL_EXPERTISE,"Eye of the Remorseless",1,"Anfram Mellow,Ayan Baqur"),
            new AugType(STypeInt.AUGMENTATION_CRITICAL_POWER,"Hand of the Remorseless",1,"Alishia bint Aldan,Ayan Baqur"),
            new AugType(STypeInt.AUGMENTATION_BONUS_SALVAGE,"Ciandra's Fortune",4,"Kris Cennis,Cragstone"),
            new AugType(STypeInt.AUGMENTATION_BONUS_IMBUE_CHANCE,"Charmed Smith",1,"Lug,Oolutanga's Refuge"),
            new AugType(STypeInt.AUGMENTATION_SPECIALIZE_ARMOR_TINKERING,"Jibril's Essence",1,"Joshun Felden,Cragstone"),
            new AugType(STypeInt.AUGMENTATION_SPECIALIZE_ITEM_TINKERING,"Yoshi's Essence",1,"Brienne Carlus,Cragstone"),
            new AugType(STypeInt.AUGMENTATION_SPECIALIZE_MAGIC_ITEM_TINKERING,"Celdiseth's Essence",1,"Burrell Sammrun,Cragstone"),
            new AugType(STypeInt.AUGMENTATION_SPECIALIZE_WEAPON_TINKERING,"Koga's Essence",1,"Lenor Turk,Cragstone"),
            new AugType(STypeInt.AUGMENTATION_SPECIALIZE_SALVAGING,"Ciandra's Essence",1,"Robert Crow,Cragstone"),
//            new AugType(STypeInt.AUGMENTATION_SPECIALIZE_GEARCRAFT,"Specialize Gearcraft",1,"N/A,N/A"),
            new AugType(STypeInt.AUGMENTATION_SKILLED_MELEE,"Master of the Steel Circle",1,"Carlito Gallo,Silyun"),
            new AugType(STypeInt.AUGMENTATION_SKILLED_MAGIC,"Master of the Five Fold Path",1,"Rahina bint Zalanis,Zaikhal"),
            new AugType(STypeInt.AUGMENTATION_SKILLED_MISSILE,"Master of the Focused Eye",1,"Kilaf,Zaikhal"),
            new AugType(STypeInt.AUGMENTATION_JACK_OF_ALL_TRADES,"Jack of All Trades",1,"Arianna the Adept,Bandit Castle"),
            new AugType(STypeInt.AUGMENTATION_INCREASED_SPELL_DURATION,"Archmage's Endurance",5,"Nawamara Ujio,Mayoi"),
        };
        #endregion
        #region IDisposable Support
        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    DisablePanel();
                }
                disposedValue = true;
            }
        }
        #endregion
    }


}

/* I'm just going to leave this here.
        #region Config
        #endregion
        #region Commands
        #endregion
        #region Expressions
        #endregion
        #region Common Interface
        #endregion
        #region Initialization
        #endregion
        #region Overall Enable/Disable
        #endregion
        #region Hud Show/Hide
        #endregion
        #region Hud Events
        #endregion
        #region IDisposable Support
        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    Disable();
                }
                disposedValue = true;
            }
        }
        #endregion
*/