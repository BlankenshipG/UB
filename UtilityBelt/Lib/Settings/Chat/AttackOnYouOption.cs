using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace UtilityBelt.Lib.Settings.Chat {
    public class AttackOnYouOption : SectionBase {

        private bool othersCast;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool OthersCast {
            get { return othersCast; }
            set {
                if (othersCast == value) return;
                othersCast = value;
                OnPropertyChanged("OthersCast");
            }
        }

        private bool damageSpellOnYou;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool DamageSpellOnYou {
            get { return damageSpellOnYou; }
            set {
                if (damageSpellOnYou == value) return;
                damageSpellOnYou = value;
                OnPropertyChanged("DamageSpellOnYou");
            }
        }

        private bool damageMeleeOnYou;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool DamageMeleeOnYou {
            get { return damageMeleeOnYou; }
            set {
                if (damageMeleeOnYou == value) return;
                damageMeleeOnYou = value;
                OnPropertyChanged("DamageMeleeOnYou");
            }
        }
        private bool youEvaded;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool YouEvaded {
            get { return youEvaded; }
            set {
                if (youEvaded == value) return;
                youEvaded = value;
                OnPropertyChanged("YouEvaded");
            }
        }

        private bool youResistSpell;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool YouResistSpell {
            get { return youResistSpell; }
            set {
                if (youResistSpell == value) return;
                youResistSpell = value;
                OnPropertyChanged("YouResistSpell");
            }
        }

        private bool failsToAffectYou;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool FailsToAffectYou {
            get { return failsToAffectYou; }
            set {
                if (failsToAffectYou == value) return;
                failsToAffectYou = value;
                OnPropertyChanged("FailsToAffectYou");
            }
        }


        private bool periodicDamage;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool PeriodicDamage {
            get { return periodicDamage; }
            set {
                if (periodicDamage == value) return;
                periodicDamage = value;
                OnPropertyChanged("PeriodicDamage");
            }
        }


        private bool debuffOnYou;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool DebuffOnYou {
            get { return debuffOnYou; }
            set {
                if (debuffOnYou == value) return;
                debuffOnYou = value;
                OnPropertyChanged("DebuffOnYou");
            }
        }

        public AttackOnYouOption(SectionBase parent, bool show) : base(parent) {
            DamageSpellOnYou = show;
            DamageMeleeOnYou = show;
            YouEvaded = show;
            YouResistSpell = show;
            FailsToAffectYou = show;
            DebuffOnYou = show;
        }

        new public string ToString() {
            return $"OthersCast:{OthersCast}, DamageSpellOnYou:{DamageSpellOnYou}, DamageMeleeOnYou:{DamageMeleeOnYou}, YouEvaded:{YouEvaded}, YouResistSpell:{YouResistSpell},FailsToAffectYou:{FailsToAffectYou},DebuffOnYou:{DebuffOnYou},PeriodicDamage:{PeriodicDamage}";
            //return $"Enabled:{HealKit}";
        }

        public bool Equals(AttackOnYouOption obj) {
            return ToString() == obj.ToString();
        }
    }
}