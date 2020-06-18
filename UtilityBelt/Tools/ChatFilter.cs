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
using System.Reflection;
using UtilityBelt.Lib.Settings.Chat;
using Newtonsoft.Json;
using System.Net.Sockets;
using System.Data;

namespace UtilityBelt.Tools {
    [Name("ChatFilter")]
    public class ChatFilter : ToolBase {

        public ChatFilter(UtilityBeltPlugin ub, string name) : base(ub, name) {
            //objectToSubscribeTo = new 
        }

        public List<PropertyInfo[]> options = new List<PropertyInfo[]>();  


        public override void Init() {
            base.Init();

            UB.ChatHandler.DefaultMessage += Current_DefaultMessage;
            VirindiHUDs.UIs.StatusModel.UpdateEntry("UtilityBelt", "Success?", "Success!!!");
        }


        #region Config

        #region Attack/Damage on you

        [Summary("Attack on you")]
        [DefaultEnabled(false)]
        public AttackOnYouOption AttackOnYou {
            get { return (AttackOnYouOption)GetSetting("AttackOnYou"); }
            private set { UpdateSetting("AttackOnYou", value); }
        }
        //[Summary("Filter damage from a spell cast on you")]
        //[DefaultValue(false)]
        //public bool DamageSpellOnYou {
        //    get { return (bool)GetSetting("DamageSpellOnYou"); }
        //    set { UpdateSetting("DamageSpellOnYou", value); }
        //}
        //[Summary("Filter damage from a melee hit on you")]
        //[DefaultValue(false)]
        //public bool DamageMeleeOnYou {
        //    get { return (bool)GetSetting("DamageMeleeOnYou"); }
        //    set { UpdateSetting("DamageMeleeOnYou", value); }
        //}
        //[Summary("Filter evades from monsters")]
        //[DefaultValue(false)]
        //public bool YouEvaded {
        //    get { return (bool)GetSetting("YouEvaded"); }
        //    set { UpdateSetting("YouEvaded", value); }
        //}
        //[Summary("Filter resists cast on you")]
        //[DefaultValue(false)]
        //public bool YouResistSpell {
        //    get { return (bool)GetSetting("YouResistSpell"); }
        //    set { UpdateSetting("YouResistSpell", value); }
        //}
        //[Summary("Filter fails to affect you messages")]
        //[DefaultValue(false)]
        //public bool FailsToAffectYou {
        //    get { return (bool)GetSetting("FailsToAffectYou"); }
        //    set { UpdateSetting("FailsToAffectYou", value); }
        //}
        //[Summary("Debuff on you")]
        //[DefaultValue(false)]
        //public bool DebuffOnYou {
        //    get { return (bool)GetSetting("DebuffOnYou"); }
        //    set { UpdateSetting("DebuffOnYou", value); }
        //}

        #endregion

        #region Attacks on target
        [Summary("AttacksOnTarget")]
        [DefaultEnabled(false)]
        public AttackOnTargetOption AttackOnTarget {
            get { return (AttackOnTargetOption)GetSetting("AttackOnTarget"); }
            private set { UpdateSetting("AttackOnTarget", value); }
        }
        #endregion

        #region Misc

        [Summary("Misc Chat Filter Options")]
        [DefaultEnabled(false)]
        public MiscOption Misc {
            get { return (MiscOption)GetSetting("Misc"); }
            private set { UpdateSetting("Misc", value); }
        }

        //[Summary("Filter components burned")]
        //[DefaultValue(false)]
        //public bool BurnedComps {
        //    get { return (bool)GetSetting("BurnedComps"); }
        //    set { UpdateSetting("BurnedComps", value); }
        //}
        //[Summary("Filter aetheria surges")]
        //[DefaultValue(false)]
        //public bool AetheriaSurge {
        //    get { return (bool)GetSetting("AetheriaSurge"); }
        //    set { UpdateSetting("AetheriaSurge", value); }
        //}
        //[Summary("Filter dirty fighting messages")]
        //[DefaultValue(false)]
        //public bool DirtyFighting {
        //    get { return (bool)GetSetting("DirtyFighting"); }
        //    set { UpdateSetting("DirtyFighting", value); }
        //}
        //[Summary("Filter damage spell cast on target")]
        //[DefaultValue(false)]
        //public bool SpellExpired {
        //    get { return (bool)GetSetting("SpellExpired"); }
        //    set { UpdateSetting("SpellExpired", value); }
        //}
        #endregion

        #region You cast spell

        [Summary("Filter others buffs cast")]
        [DefaultEnabled(false)]
        public YouCastOption YouCast {
            get { return (YouCastOption)GetSetting("YouCast"); }
            private set { UpdateSetting("YouCast", value); }
        }

        //[Summary("Filter your own spells casted")]
        //[DefaultValue(false)]
        //public bool YouCast {
        //    get { return (bool)GetSetting("YouCast"); }
        //    set { UpdateSetting("YouCast", value); }
        //}
        //[Summary("Filter you fail to affect messages")]
        //[DefaultValue(false)]
        //public bool YouFailToAffect {
        //    get { return (bool)GetSetting("YouFailToAffect"); }
        //    set { UpdateSetting("YouFailToAffect", value); }
        //}
        //[Summary("Filter fizzled spells")]
        //[DefaultValue(false)]
        //public bool SpellFizzle {
        //    get { return (bool)GetSetting("SpellFizzle"); }
        //    set { UpdateSetting("SpellFizzle", value); }
        //}
        //[Summary("Filter buffs cast on yourself")]
        //[DefaultValue(false)]
        //public bool SelfBuffs {
        //    get { return (bool)GetSetting("SelfBuffs"); }
        //    set { UpdateSetting("SelfBuffs", value); }
        //}
        //[Summary("Filter damage spell cast on target")]
        //[DefaultValue(false)]
        //public bool YouCastDamageSpell {
        //    get { return (bool)GetSetting("YouCastDamageSpell"); }
        //    set { UpdateSetting("YouCastDamageSpell", value); }
        //}
        //[Summary("Filter damage spell cast on target")]
        //[DefaultValue(false)]
        //public bool HealSelf {
        //    get { return (bool)GetSetting("HealSelf"); }
        //    set { UpdateSetting("HealSelf", value); }
        //}
        //[Summary("Filter damage spell cast on target")]
        //[DefaultValue(false)]
        //public bool GiveAndTake {
        //    get { return (bool)GetSetting("GiveAndTake"); }
        //    set { UpdateSetting("GiveAndTake", value); }
        //}
        //[Summary("Filter damage spell cast on target")]
        //[DefaultValue(false)]
        //public bool Debuffs {
        //    get { return (bool)GetSetting("Debuffs"); }
        //    set { UpdateSetting("Debuffs", value); }
        //}


        #endregion

        #region Others cast spell

        [Summary("Filter others buffs cast")]
        [DefaultEnabled(false)]
        public OthersCastOption OthersCast {
            get { return (OthersCastOption)GetSetting("OthersCast"); }
            private set { UpdateSetting("OthersCast", value); }
        }
        //[Summary("Filter damage spell cast on target")]
        //[DefaultValue(false)]
        //public bool OtherCastsDamageSpell {
        //    get { return (bool)GetSetting("OtherCastsDamageSpell"); }
        //    set { UpdateSetting("OtherCastsDamageSpell", value); }
        //}
        //[Summary("Filter damage spell cast on target")]
        //[DefaultValue(false)]
        //public bool RegenSpell {
        //    get { return (bool)GetSetting("RegenSpell"); }
        //    set { UpdateSetting("RegenSpell", value); }
        //}
        //[Summary("Filter damage spell cast on target")]
        //[DefaultValue(false)]
        //public bool StamRegenSpell {
        //    get { return (bool)GetSetting("StamRegenSpell"); }
        //    set { UpdateSetting("StamRegenSpell", value); }
        //}
        #endregion

        #region Recharge spells/consumable
        [Summary("Recharge spells and consumables")]
        [DefaultEnabled(false)]
        public RechargeOption Recharge {
            get { return (RechargeOption)GetSetting("Recharge"); }
            private set { UpdateSetting("Recharge", value); }
        }

        #endregion

        #region test

        [Summary("Test damage tag")]
        [DefaultEnabled(false)]
        public ChatFilterTestOption Test {
                get { return (ChatFilterTestOption)GetSetting("Test"); }
                private set { UpdateSetting("Test", value); }
            }
            #endregion

        #endregion

        #region Commands

        #region /ub chatfilter
        [Summary("Filter or unfilter all chat messages")]
        [Usage("/ub chatfilter (recharge|otherscast|youcast|misc) (true|false)")]
        [Example("/ub chatfilter recharge true", "filters all recharge group chat messages")]
        [CommandPattern("chatfilter", @"^ *(?<option>(recharge|otherscast|youcast|misc)) (?<toggle>(true|false))$", true)]
        public void FilterAllCommand(string command, Match args) {
            var option = args.Groups["option"].Value.ToLower();
            var toggle = args.Groups["toggle"].Value.ToLower();
            bool.TryParse(toggle, out bool filter);

            //options.Add(typeof(RechargeOption).GetProperties());
            if (option == "recharge") {
                PropertyInfo[] RechargeOption = typeof(RechargeOption).GetProperties();
                //options.Add(RechargeOption);
                UpdateGroupSetting(RechargeOption, this.Recharge, filter);
            }
            if (option == "otherscast") {
                PropertyInfo[] OthersCastOption = typeof(OthersCastOption).GetProperties();
                //options.Add(OthersCastOption);
                UpdateGroupSetting(OthersCastOption, this.OthersCast, filter);
            }
            if (option == "youcast") {
                PropertyInfo[] YouCastOption = typeof(YouCastOption).GetProperties();
                //options.Add(OthersCastOption);
                UpdateGroupSetting(YouCastOption, this.YouCast, filter);
            }
            if (option == "misc") {
                PropertyInfo[] MiscOption = typeof(MiscOption).GetProperties();
                //options.Add(OthersCastOption);
                UpdateGroupSetting(MiscOption, this.Misc, filter);
            }
            if (option == "attackontarget") {
                PropertyInfo[] AttackOnTargetOption = typeof(AttackOnTargetOption).GetProperties();
                //options.Add(OthersCastOption);
                UpdateGroupSetting(AttackOnTargetOption, this.AttackOnTarget, filter);
            }
            //if (options.Count > 0) {
            //    Logger.WriteToChat(options.Count.ToString());
            //    foreach (PropertyInfo[] o in options) {
            //        UpdateGroupSetting(o, filter);
            //    }
            //}
        }

        #endregion

        #endregion



        private void Current_DefaultMessage(object sender, MyBaseEventArgs e) {
            //Logger.WriteToChat("i'm in default message");
            //Logger.WriteToChat(e.DecalEvent.Text.ToString());
            //Logger.WriteToChat(Test.TestTag.ToString());
            if (Misc.AetheriaSurge && e.ChatMessageType == ChatType.AetheriaSurge) {
                //Logger.Debug("ate AetheriaSurge");
                e.DecalEvent.Eat = true;
            }
            if (YouCast.SelfBuffs && e.ChatMessageType == ChatType.SelfBuffs) {
                //Logger.Debug("ate BuffOnTarget");
                e.DecalEvent.Eat = true;
            }
            if (YouCast.Debuffs && e.ChatMessageType == ChatType.Debuff) {
                //Logger.Debug("ate BuffOnTarget");
                e.DecalEvent.Eat = true;
            }
            if (OthersCast.OtherBuffs && e.ChatMessageType == ChatType.OtherBuffs) {
                //Logger.Debug("ate BuffOnTarget");
                e.DecalEvent.Eat = true;
            }
            if (OthersCast.RegenSpell && e.ChatMessageType == ChatType.RegenSpell) {
                //Logger.Debug("ate BuffOnTarget");
                e.DecalEvent.Eat = true;
            }
            if (OthersCast.StamRegenSpell && e.ChatMessageType == ChatType.StamRegenSpell) {
                //Logger.Debug("ate BuffOnTarget");
                e.DecalEvent.Eat = true;
            }
            if (Misc.BurnedComps && e.ChatMessageType == ChatType.BurnedComps) {
                //Logger.Debug("ate BurnedComps");
                e.DecalEvent.Eat = true;
            }
            if (AttackOnYou.DamageMeleeOnYou && e.ChatMessageType == ChatType.DamageMeleeOnYou) {
                //Logger.Debug("ate DamageMeleeOnYou");
                e.DecalEvent.Eat = true;
            }
            if (AttackOnTarget.DamageOnTarget && e.ChatMessageType == ChatType.DamageOnTarget) {
                //Logger.Debug("ate DamageOnTarget");
                e.DecalEvent.Eat = true;
            }
            if (AttackOnYou.DamageSpellOnYou && e.ChatMessageType == ChatType.DamageSpellOnYou) {
                //Logger.Debug("ate DamageSpellOnYou");
                e.DecalEvent.Eat = true;
            }
            if (YouCast.YouFailToAffect && e.ChatMessageType == ChatType.YouCastDamageSpell) {
                //Logger.Debug("ate DamageSpells");
                e.DecalEvent.Eat = true;
            }
            if (OthersCast.OtherCastsDamageSpell && e.ChatMessageType == ChatType.OtherCastsDamageSpell) {
                //Logger.Debug("ate DamageSpells");
                e.DecalEvent.Eat = true;
            }
            if (AttackOnTarget.DeathMessages && e.ChatMessageType == ChatType.Death) {
                //Logger.Debug("ate Death");
                e.DecalEvent.Eat = true;
            }
            if (AttackOnTarget.DebuffOnTarget && e.ChatMessageType == ChatType.DebuffOnTarget) {
                //Logger.Debug("ate DebuffOnTarget");
                e.DecalEvent.Eat = true;
            }
            if (AttackOnYou.DebuffOnYou && e.ChatMessageType == ChatType.DebuffOnYou) {
                //Logger.Debug("ate DebuffOnYou");
                e.DecalEvent.Eat = true;
            }
            if (Misc.DirtyFighting && e.ChatMessageType == ChatType.DirtyFighting) {
                //Logger.Debug("ate DirtyFighting");
                e.DecalEvent.Eat = true;
            }
            if (AttackOnYou.FailsToAffectYou && e.ChatMessageType == ChatType.FailsToAffectYou) {
                //Logger.Debug("ate FailsToAffectYou");
                e.DecalEvent.Eat = true;
            }
            if (Recharge.HealKit && e.ChatMessageType == ChatType.HealKit) {
                //Logger.Debug("ate HealKit");
                e.DecalEvent.Eat = true;
            }
            if (YouCast.SpellFizzle && e.ChatMessageType == ChatType.SpellFizzle) {
                //Logger.Debug("ate SpellFizzle");
                e.DecalEvent.Eat = true;
            }
            if (Test.TestTag && e.ChatMessageType == ChatType.TestTag) {
                //Logger.WriteToChat(Test.TestTag.ToString());
                Logger.Debug("ate TestTag");
                e.DecalEvent.Eat = true;
            }
            //if (YouCast && e.ChatMessageType == ChatType.YouCast) {
            //    //Logger.Debug("ate YouCast");
            //    e.DecalEvent.Eat = true;
            //}
            if (AttackOnYou.YouEvaded && e.ChatMessageType == ChatType.YouEvaded) {
                //Logger.Debug("ate YouEvaded");
                e.DecalEvent.Eat = true;
            }
            if (YouCast.YouFailToAffect && e.ChatMessageType == ChatType.YouFailToAffect) {
                //Logger.Debug("ate YouFailToAffect");
                e.DecalEvent.Eat = true;
            }
            if (AttackOnYou.YouResistSpell && e.ChatMessageType == ChatType.YouResistSpell) {
                //Logger.Debug("ate YouResistSpell");
                e.DecalEvent.Eat = true;
            }
            if (AttackOnTarget.YourSpellResisted && e.ChatMessageType == ChatType.YourSpellResisted) {
                //Logger.Debug("ate YourSpellResisted");
                e.DecalEvent.Eat = true;
            }
            if (Misc.SpellExpired && e.ChatMessageType == ChatType.SpellExpired) {
                //Logger.Debug("ate SpellExpired");
                e.DecalEvent.Eat = true;
            }
            if (Recharge.PeriodicHealing && e.ChatMessageType == ChatType.PeriodicHealing) {
                //Logger.Debug("ate PeriodicHealing");
                e.DecalEvent.Eat = true;
            }
            if (Recharge.Philtre && e.ChatMessageType == ChatType.Philtre) {
                //Logger.Debug("ate Philtre");
                e.DecalEvent.Eat = true;
            }
            if (Recharge.FieldRation && e.ChatMessageType == ChatType.FieldRation) {
                //Logger.Debug("ate FieldRation");
                e.DecalEvent.Eat = true;
            }
            if (YouCast.HealSelf && e.ChatMessageType == ChatType.HealSelf) {
                //Logger.Debug("ate HealSelf");
                e.DecalEvent.Eat = true;
            }
            if (YouCast.GiveAndTake && e.ChatMessageType == ChatType.GiveAndTake) {
                //Logger.Debug("ate GiveAndTake");
                e.DecalEvent.Eat = true;
            }
            if (Recharge.Consumable && e.ChatMessageType == ChatType.Consumable) {
                //Logger.Debug("ate Consumables");
                e.DecalEvent.Eat = true;
            }
        }

        public void FilterAll(string group) {
            PropertyInfo[] properties = typeof(ChatFilter).GetProperties();
            foreach (PropertyInfo property in properties) {
                if (property.GetIndexParameters().Length == 0) {
                    //Logger.WriteToChat(property.ToString());
                    //Logger.WriteToChat(property.PropertyType.Name.ToString());
                    //Logger.WriteToChat(property.GetValue(this, null).ToString());
                    if (property.PropertyType.Name == "Boolean") {
                        property.SetValue(this, true, null);
                    }
                }
            }
        }


        public void UpdateGroupSetting(PropertyInfo[] option, object obj,  bool filter) {
            //Logger.WriteToChat(option.ToString());
            foreach (PropertyInfo o in option) {
                
                //Logger.WriteToChat(o.Name.ToString());
                if (o.GetIndexParameters().Length == 0) {
                    //Logger.WriteToChat(o.Name.ToString());
                    if (o.PropertyType.Name == "Boolean") {
                        o.SetValue(obj, filter, null);
                    }
                }

            }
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
