using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace UtilityBelt.Lib.Settings.Chat {
    public class AttackOnTargetOption : SectionBase {
        private bool damageOnTarget;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool DamageOnTarget {
            get { return damageOnTarget; }
            set {
                if (damageOnTarget == value) return;
                damageOnTarget = value;
                OnPropertyChanged("DamageOnTarget");
            }
        }

        private bool yourSpellResisted;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool YourSpellResisted {
            get { return yourSpellResisted; }
            set {
                if (yourSpellResisted == value) return;
                yourSpellResisted = value;
                OnPropertyChanged("YourSpellResisted");
            }
        }

        private bool missileAttackMissed;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool MissileAttackMissed {
            get { return missileAttackMissed; }
            set {
                if (missileAttackMissed == value) return;
                missileAttackMissed = value;
                OnPropertyChanged("MissileAttackMissed");
            }
        }

        private bool debuffOnTarget;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool DebuffOnTarget {
            get { return debuffOnTarget; }
            set {
                if (debuffOnTarget == value) return;
                debuffOnTarget = value;
                OnPropertyChanged("DebuffOnTarget");
            }
        }

        private bool deathMessages;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool DeathMessages {
            get { return deathMessages; }
            set {
                if (deathMessages == value) return;
                deathMessages = value;
                OnPropertyChanged("DeathMessages");
            }
        }

        public AttackOnTargetOption(SectionBase parent, bool show) : base(parent) {
            DamageOnTarget = show;
            YourSpellResisted = show;
            MissileAttackMissed = show;
            DebuffOnTarget = show;
            DeathMessages = show;
        }

        new public string ToString() {
            return $"DamageOnTarget:{DamageOnTarget}, YourSpellResisted:{YourSpellResisted}, MissileAttackMissed:{MissileAttackMissed}, DebuffOnTarget:{DebuffOnTarget}, DeathMessages:{DeathMessages}";
            //return $"Enabled:{HealKit}";
        }

        public bool Equals(AttackOnTargetOption obj) {
            return ToString() == obj.ToString();
        }
    }
}