using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using UBLoader.Lib.Settings;

namespace UtilityBelt.Lib.Settings.Chat {
    public class Combine : ISetting {
        [Summary("Combine pyreal motes")]
        public readonly Setting<bool> PyrealMote = new Setting<bool>();

        [Summary("Combine pyreal slivers")]
        public readonly Setting<bool> PyrealSliver = new Setting<bool>();

        [Summary("Combine pyreal nuggets")]
        public readonly Setting<bool> PyrealNugget = new Setting<bool>();

        public Combine(bool pyrealMote, bool pyrealSliver, bool pyrealNugget) {
            PyrealMote.Value = pyrealMote;
            PyrealSliver.Value = pyrealSliver;
            PyrealNugget.Value = pyrealNugget;
        }

        new public string ToString() {
            return $"PyrealMote:{PyrealMote}, PyrealSliver:{PyrealSliver}, PyrealNugget:{PyrealNugget}";
            //return $"Enabled:{HealKit}";
        }

        public bool Equals(Combine obj) {
            return ToString() == obj.ToString();
        }
    }
}