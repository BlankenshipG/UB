using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace UtilityBelt.Lib.Settings.Chat {
    public class YouCastOption : SectionBase {

        private bool youCast;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool YouCast {
            get { return youCast; }
            set {
                if (youCast == value) return;
                youCast = value;
                OnPropertyChanged("YouCast");
            }
        }

        private bool youFailToAffect;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool YouFailToAffect {
            get { return youFailToAffect; }
            set {
                if (youFailToAffect == value) return;
                youFailToAffect = value;
                OnPropertyChanged("YouFailToAffect");
            }
        }

        private bool spellFizzle;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool SpellFizzle {
            get { return spellFizzle; }
            set {
                if (spellFizzle == value) return;
                spellFizzle = value;
                OnPropertyChanged("SpellFizzle");
            }
        }
        private bool selfBuffs;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool SelfBuffs {
            get { return selfBuffs; }
            set {
                if (selfBuffs == value) return;
                selfBuffs = value;
                OnPropertyChanged("SelfBuffs");
            }
        }

        private bool healSelf;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool HealSelf {
            get { return healSelf; }
            set {
                if (healSelf == value) return;
                healSelf = value;
                OnPropertyChanged("HealSelf");
            }
        }


        private bool giveAndTake;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool GiveAndTake {
            get { return giveAndTake; }
            set {
                if (giveAndTake == value) return;
                giveAndTake = value;
                OnPropertyChanged("GiveAndTake");
            }
        }


        private bool youCastDamageSpell;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool YouCastDamageSpell {
            get { return youCastDamageSpell; }
            set {
                if (youCastDamageSpell == value) return;
                youCastDamageSpell = value;
                OnPropertyChanged("YouCastDamageSpell");
            }
        }


        private bool debuffs;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool Debuffs {
            get { return debuffs; }
            set {
                if (debuffs == value) return;
                debuffs = value;
                OnPropertyChanged("Debuffs");
            }
        }
        public YouCastOption(SectionBase parent, bool show) : base(parent) {
            YouFailToAffect = show;
            SpellFizzle = show;
            SelfBuffs = show;
            HealSelf = show;
            GiveAndTake = show;
            YouCastDamageSpell = show;
            Debuffs = show;
        }

        new public string ToString() {
            return $"YouCast:{YouCast}, YouFailToAffect:{YouFailToAffect}, SpellFizzle:{SpellFizzle}, SelfBuffs:{SelfBuffs}, HealSelf:{HealSelf}, GiveAndTake:{GiveAndTake}, YouCastDamageSpell:{YouCastDamageSpell}, Debuffs:{Debuffs}";
            //return $"Enabled:{HealKit}";
        }

        public bool Equals(ChatFilterTestOption obj) {
            return ToString() == obj.ToString();
        }
    }
}