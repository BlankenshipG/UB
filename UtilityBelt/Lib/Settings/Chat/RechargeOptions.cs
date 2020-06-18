using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace UtilityBelt.Lib.Settings.Chat {
    public class RechargeOption : SectionBase {
        private bool healKit;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool HealKit {
            get { return healKit; }
            set {
                if (healKit == value) return;
                healKit = value;
                OnPropertyChanged("HealKit");
            }
        }

        private bool periodicHealing;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool PeriodicHealing {
            get { return periodicHealing; }
            set {
                if (periodicHealing == value) return;
                periodicHealing = value;
                OnPropertyChanged("PeriodicHealing");
            }
        }
        private bool philtre;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool Philtre {
            get { return philtre; }
            set {
                if (philtre == value) return;
                philtre = value;
                OnPropertyChanged("Philtre");
            }
        }

        private bool fieldRation;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool FieldRation {
            get { return fieldRation; }
            set {
                if (fieldRation == value) return;
                fieldRation = value;
                OnPropertyChanged("FieldRation");
            }
        }

        private bool consumable;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool Consumable {
            get { return consumable; }
            set {
                if (consumable == value) return;
                consumable = value;
                OnPropertyChanged("Consumable");
            }
        }


        public RechargeOption(SectionBase parent, bool show) : base(parent) {
            HealKit = show;
            PeriodicHealing = show;
            Philtre = show;
            FieldRation = show;
            Consumable = show;
        }

        new public string ToString() {
            return $"HealKit:{HealKit}, PeriodicHealing:{PeriodicHealing}, Philtre:{Philtre},  FieldRation:{FieldRation}, Consumable:{Consumable}";
            //return $"Enabled:{HealKit}";
        }

        public bool Equals(ChatFilterTestOption obj) {
            return ToString() == obj.ToString();
        }
    }
}
