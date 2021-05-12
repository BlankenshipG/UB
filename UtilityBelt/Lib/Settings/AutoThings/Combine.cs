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

        [Summary("Combine dark specks")]
        public readonly Setting<bool> DarkSpeck = new Setting<bool>();

        [Summary("Combine dark slivers")]
        public readonly Setting<bool> DarkSliver = new Setting<bool>();

        [Summary("Combine dark shards")]
        public readonly Setting<bool> DarkShard = new Setting<bool>();

        [Summary("Combine cracked shards")]
        public readonly Setting<bool> CrackedShard = new Setting<bool>();

        [Summary("Combine tiny shards")]
        public readonly Setting<bool> TinyShard = new Setting<bool>();

        [Summary("Combine small shards")]
        public readonly Setting<bool> SmallShard = new Setting<bool>();

        public Combine(bool pyrealMote, bool pyrealSliver, bool pyrealNugget, bool darkSpeck, bool darkSliver, bool darkShard,
            bool crackedShard, bool tinyShard, bool smallShard) {
            PyrealMote.Value = pyrealMote;
            PyrealSliver.Value = pyrealSliver;  
            PyrealNugget.Value = pyrealNugget;
            DarkSpeck.Value = darkSpeck;
            DarkSliver.Value = darkSliver;
            DarkShard.Value = darkShard;
            CrackedShard.Value = crackedShard;
            TinyShard.Value = tinyShard;
            SmallShard.Value = smallShard;
        }

        new public string ToString() {
            return $"PyrealMote:{PyrealMote}, PyrealSliver:{PyrealSliver}, PyrealNugget:{PyrealNugget}" +
                $"DarkSpeck:{DarkSpeck}, DarkSliver:{DarkSliver}, DarkShard:{DarkShard}" +
                $"CrackedShard:{CrackedShard}, TinyShard:{TinyShard}, SmallShard:{SmallShard}";
            //return $"Enabled:{HealKit}";
        }

        public bool Equals(Combine obj) {
            return ToString() == obj.ToString();
        }
    }
}