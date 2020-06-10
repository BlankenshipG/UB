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
using UtilityBelt.Tools;
using UtilityBelt.Lib.Chat;
using uTank2;
using Decal.Adapter.Wrappers;

namespace UtilityBelt.Tools {
    [Name("ChatFilter")]
    public class ChatFilter : ToolBase {

        public ChatFilter(UtilityBeltPlugin ub, string name) : base(ub, name) {
            //objectToSubscribeTo = new 
        }


        public override void Init() {
            base.Init();
            UB.ChatHandler.DefaultMessage += Current_DefaultMessage;
            VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Success?", "Success!!!");
        }


        #region Config

        [Summary("Filter aetheria surges")]
        [DefaultValue(false)]
        public bool AetheriaSurge {
            get { return (bool)GetSetting("AetheriaSurge"); }
            set { UpdateSetting("AetheriaSurge", value); }
        }
        [Summary("Debuffs on target")]
        [DefaultValue(false)]
        public bool DebuffOnTarget {
            get { return (bool)GetSetting("DebuffOnTarget"); }
            set { UpdateSetting("DebuffOnTarget", value); }
        }
        [Summary("Deuff on you")]
        [DefaultValue(false)]
        public bool DebuffOnYou {
            get { return (bool)GetSetting("DebuffOnYou"); }
            set { UpdateSetting("DebuffOnYou", value); }
        }
        [Summary("Filter damage on target")]
        [DefaultValue(false)]
        public bool DamageOnTarget {
            get { return (bool)GetSetting("DamageOnTarget"); }
            set { UpdateSetting("DamageOnTarget", value); }
        }
        [Summary("Filter heal kit uses")]
        [DefaultValue(false)]
        public bool HealKit {
            get { return (bool)GetSetting("HealKit"); }
            set { UpdateSetting("HealKit", value); }
        }
        [Summary("Filter damage from a spell cast on you")]
        [DefaultValue(false)]
        public bool DamageSpellOnYou {
            get { return (bool)GetSetting("DamageSpellOnYou"); }
            set { UpdateSetting("DamageSpellOnYou", value); }
        }
        [Summary("Filter damage from a melee hit on you")]
        [DefaultValue(false)]
        public bool DamageMeleeOnYou {
            get { return (bool)GetSetting("DamageMeleeOnYou"); }
            set { UpdateSetting("DamageMeleeOnYou", value); }
        }
        [Summary("Filter evades from monsters")]
        [DefaultValue(false)]
        public bool YouEvaded {
            get { return (bool)GetSetting("YouEvaded"); }
            set { UpdateSetting("YouEvaded", value); }
        }
        [Summary("Filter components burned")]
        [DefaultValue(false)]
        public bool BurnedComps {
            get { return (bool)GetSetting("BurnedComps"); }
            set { UpdateSetting("BurnedComps", value); }
        }
        [Summary("Filter your own spells casted")]
        [DefaultValue(false)]
        public bool YouCast {
            get { return (bool)GetSetting("YouCast"); }
            set { UpdateSetting("YouCast", value); }
        }
        [Summary("Filter resists cast on you")]
        [DefaultValue(false)]
        public bool YouResistSpell {
            get { return (bool)GetSetting("YouResistSpell"); }
            set { UpdateSetting("YouResistSpell", value); }
        }
        [Summary("Filter target resists your spell")]
        [DefaultValue(false)]
        public bool YourSpellResisted {
            get { return (bool)GetSetting("YourSpellResisted"); }
            set { UpdateSetting("YourSpellResisted", value); }
        }
        [Summary("Filter you fail to affect messages")]
        [DefaultValue(false)]
        public bool YouFailToAffect {
            get { return (bool)GetSetting("YouFailToAffect"); }
            set { UpdateSetting("YouFailToAffect", value); }
        }
        [Summary("Filter fails to affect you messages")]
        [DefaultValue(false)]
        public bool FailsToAffectYou {
            get { return (bool)GetSetting("FailsToAffectYou"); }
            set { UpdateSetting("FailsToAffectYou", value); }
        }
        [Summary("Filter dirty fighting messages")]
        [DefaultValue(false)]
        public bool DirtyFighting {
            get { return (bool)GetSetting("DirtyFighting"); }
            set { UpdateSetting("DirtyFighting", value); }
        }
        [Summary("Filter death messages")]
        [DefaultValue(false)]
        public bool DeathMessages {
            get { return (bool)GetSetting("DeathMessages"); }
            set { UpdateSetting("DeathMessages", value); }
        }
        [Summary("Filter buffs cast on yourself")]
        [DefaultValue(false)]
        public bool Buffs {
            get { return (bool)GetSetting("Buffs"); }
            set { UpdateSetting("Buffs", value); }
        }
        [Summary("Filter fizzled spells")]
        [DefaultValue(false)]
        public bool SpellFizzle {
            get { return (bool)GetSetting("SpellFizzle"); }
            set { UpdateSetting("SpellFizzle", value); }
        }
        [Summary("Filter damage spell cast on target")]
        [DefaultValue(false)]
        public bool DamageSpells {
            get { return (bool)GetSetting("DamageSpells"); }
            set { UpdateSetting("DamageSpells", value); }
        }
        [Summary("Filter damage spell cast on target")]
        [DefaultValue(false)]
        public bool TestTag {
            get { return (bool)GetSetting("TestTag"); }
            set { UpdateSetting("TestTag", value); }
        }

        #endregion

        #region Commands

        #region /ub chatfilter
        [Summary("Filter or unfilter all chat messages")]
        [Usage("/ub chatfilter (all|none)")]
        [Example("/ub chatfilter (all|none)", "filters or unfilters all chat messages")]
        [CommandPattern("chatfilter", @"^ *(?<option>(all|none))$", true)]
        public void FilterAllCommand(string command, Match args) {
            var option = args.Groups["option"].Value;
            switch (option) {
                case "all":
                    FilterAll();
                    break;
                case "none":
                    UnfilterAll();
                    break;
            }
        }

        #endregion

        #endregion



        private void Current_DefaultMessage(object sender, MyBaseEventArgs e) {
            if (AetheriaSurge && e.ChatMessageType == ChatType.AetheriaSurge) {
                Logger.Debug("ate AetheriaSurge");
                e.DecalEvent.Eat = true;
            }
            if (Buffs && e.ChatMessageType == ChatType.BuffOnTarget) {
                Logger.Debug("ate BuffOnTarget");
                e.DecalEvent.Eat = true;
            }
            if (BurnedComps && e.ChatMessageType == ChatType.BurnedComps) {
                Logger.Debug("ate BurnedComps");
                e.DecalEvent.Eat = true;
            }
            if (DamageMeleeOnYou && e.ChatMessageType == ChatType.DamageMeleeOnYou) {
                Logger.Debug("ate DamageMeleeOnYou");
                e.DecalEvent.Eat = true;
            }
            if (DamageOnTarget && e.ChatMessageType == ChatType.DamageOnTarget) {
                Logger.Debug("ate DamageOnTarget");
                e.DecalEvent.Eat = true;
            }
            if (DamageSpellOnYou && e.ChatMessageType == ChatType.DamageSpellOnYou) {
                Logger.Debug("ate DamageSpellOnYou");
                e.DecalEvent.Eat = true;
            }
            if (DamageSpells && e.ChatMessageType == ChatType.DamageSpells) {
                Logger.Debug("ate DamageSpells");
                e.DecalEvent.Eat = true;
            }
            if (DeathMessages && e.ChatMessageType == ChatType.Death) {
                Logger.Debug("ate Death");
                e.DecalEvent.Eat = true;
            }
            if (DebuffOnTarget && e.ChatMessageType == ChatType.DebuffOnTarget) {
                Logger.Debug("ate DebuffOnTarget");
                e.DecalEvent.Eat = true;
            }
            if (DebuffOnYou && e.ChatMessageType == ChatType.DebuffOnYou) {
                Logger.Debug("ate DebuffOnYou");
                e.DecalEvent.Eat = true;
            }
            if (DirtyFighting && e.ChatMessageType == ChatType.DirtyFighting) {
                Logger.Debug("ate DirtyFighting");
                e.DecalEvent.Eat = true;
            }
            if (FailsToAffectYou && e.ChatMessageType == ChatType.FailsToAffectYou) {
                Logger.Debug("ate FailsToAffectYou");
                e.DecalEvent.Eat = true;
            }
            if (HealKit && e.ChatMessageType == ChatType.HealKit) {
                Logger.Debug("ate HealKit");
                e.DecalEvent.Eat = true;
            }
            if (SpellFizzle && e.ChatMessageType == ChatType.SpellFizzle) {
                Logger.Debug("ate SpellFizzle");
                e.DecalEvent.Eat = true;
            }
            if (TestTag && e.ChatMessageType == ChatType.TestTag) {
                Logger.Debug("ate TestTag");
                e.DecalEvent.Eat = true;
            }
            if (YouCast && e.ChatMessageType == ChatType.YouCast) {
                Logger.Debug("ate YouCast");
                e.DecalEvent.Eat = true;
            }
            if (YouEvaded && e.ChatMessageType == ChatType.YouEvaded) {
                Logger.Debug("ate YouEvaded");
                e.DecalEvent.Eat = true;
            }
            if (YouFailToAffect && e.ChatMessageType == ChatType.YouFailToAffect) {
                Logger.Debug("ate YouFailToAffect");
                e.DecalEvent.Eat = true;
            }
            if (YouResistSpell && e.ChatMessageType == ChatType.YouResistSpell) {
                Logger.Debug("ate YouResistSpell");
                e.DecalEvent.Eat = true;
            }
            if (YourSpellResisted && e.ChatMessageType == ChatType.YourSpellResisted) {
                Logger.Debug("ate YourSpellResisted");
                e.DecalEvent.Eat = true;
            }
        }


        public void FilterAll() {
            HealKit = DamageOnTarget = DamageSpellOnYou = DamageMeleeOnYou = YouEvaded = BurnedComps = SpellFizzle = DamageSpells = Buffs = YouCast = YouResistSpell = YourSpellResisted = FailsToAffectYou = YouFailToAffect = DeathMessages = YouCast = AetheriaSurge = DirtyFighting = SpellFizzle = true;
        }

        public void UnfilterAll() {
            HealKit = DamageOnTarget = DamageSpellOnYou = DamageMeleeOnYou = YouEvaded = BurnedComps = SpellFizzle = DamageSpells = Buffs = YouCast = YouResistSpell = YourSpellResisted = FailsToAffectYou = YouFailToAffect = DeathMessages = YouCast = AetheriaSurge = DirtyFighting = SpellFizzle = false;
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UB.ChatHandler.DefaultMessage -= Current_DefaultMessage;
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }

    }
}
