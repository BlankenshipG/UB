using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace UtilityBelt.Lib.Settings.Chat {
    public class OthersCastOption : SectionBase {
        private bool otherBuffs;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool OtherBuffs {
            get { return otherBuffs; }
            set {
                if (otherBuffs == value) return;
                otherBuffs = value;
                OnPropertyChanged("OtherBuffs");
            }
        }

        private bool otherCastsDamageSpell;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool OtherCastsDamageSpell {
            get { return otherCastsDamageSpell; }
            set {
                if (otherCastsDamageSpell == value) return;
                otherCastsDamageSpell = value;
                OnPropertyChanged("OtherCastsDamageSpell");
            }
        }
        private bool regenSpell;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool RegenSpell {
            get { return regenSpell; }
            set {
                if (regenSpell == value) return;
                regenSpell = value;
                OnPropertyChanged("RegenSpell");
            }
        }

        private bool stamRegenSpell;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool StamRegenSpell {
            get { return stamRegenSpell; }
            set {
                if (stamRegenSpell == value) return;
                stamRegenSpell = value;
                OnPropertyChanged("StamRegenSpell");
            }
        }

        public OthersCastOption(SectionBase parent, bool show) : base(parent) {
            OtherBuffs = show;
            OtherCastsDamageSpell = show;
            RegenSpell = show;
            StamRegenSpell = show;
        }

        new public string ToString() {
            return $"OtherBuffs:{OtherBuffs}, OtherCastsDamageSpell:{OtherCastsDamageSpell}, RegenSpell:{RegenSpell}, StamRegenSpell:{StamRegenSpell}";
            //return $"Enabled:{HealKit}";
        }

        public bool Equals(ChatFilterTestOption obj) {
            return ToString() == obj.ToString();
        }
    }
}