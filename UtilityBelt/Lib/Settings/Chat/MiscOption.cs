using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace UtilityBelt.Lib.Settings.Chat {
    public class MiscOption : SectionBase {
        private bool burnedComps;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool BurnedComps {
            get { return burnedComps; }
            set {
                if (burnedComps == value) return;
                burnedComps = value;
                OnPropertyChanged("BurnedComps");
            }
        }

        private bool aetheriaSurge;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool AetheriaSurge {
            get { return aetheriaSurge; }
            set {
                if (aetheriaSurge == value) return;
                aetheriaSurge = value;
                OnPropertyChanged("AetheriaSurge");
            }
        }
        private bool dirtyFighting;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool DirtyFighting {
            get { return dirtyFighting; }
            set {
                if (dirtyFighting == value) return;
                dirtyFighting = value;
                OnPropertyChanged("DirtyFighting");
            }
        }

        private bool spellExpired;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool SpellExpired {
            get { return spellExpired; }
            set {
                if (spellExpired == value) return;
                spellExpired = value;
                OnPropertyChanged("SpellExpired");
            }
        }

        public MiscOption(SectionBase parent, bool show) : base(parent) {
            BurnedComps = show;
            AetheriaSurge = show;
            DirtyFighting = show;
            SpellExpired = show;
        }

        new public string ToString() {
            return $"BurnedComps:{BurnedComps}, AetheriaSurge:{AetheriaSurge}, DirtyFighting:{DirtyFighting}, SpellExpired:{SpellExpired}";
            //return $"Enabled:{HealKit}";
        }

        public bool Equals(ChatFilterTestOption obj) {
            return ToString() == obj.ToString();
        }
    }
}