using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using UBLoader.Lib.Settings;

namespace UtilityBelt.Lib.Settings.Chat {
    public class RingKeys : ISetting {
        [Summary("Aged Legendary Key")]
        public readonly Setting<bool> AgedLegendaryKey = new Setting<bool>();

        public RingKeys(bool agedLegendaryKey) {
            AgedLegendaryKey.Value = agedLegendaryKey;
        }

        new public string ToString() {
            return $"AgedLegendaryKey:{AgedLegendaryKey}";
            //return $"Enabled:{HealKit}";
        }

        public bool Equals(RingKeys obj) {
            return ToString() == obj.ToString();
        }
    }
}