using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using UBLoader.Lib.Settings;

namespace UtilityBelt.Lib.Settings.Chat {
    public class CarveHearts : ISetting {
        [Summary("Black Coral Heart")]
        public readonly Setting<bool> BlackCoralHeart = new Setting<bool>();

        [Summary("Burning Sands Golem Heart")]
        public readonly Setting<bool> BurningSandsGolemHeart = new Setting<bool>();

        [Summary("Copper Heart")]
        public readonly Setting<bool> CopperHeart = new Setting<bool>();

        [Summary("Coral Heart")]
        public readonly Setting<bool> CoralHeart = new Setting<bool>();

        [Summary("Diamdon Heart")]
        public readonly Setting<bool> DiamdondHeart = new Setting<bool>();

        [Summary("Coral Golem Heart")]
        public readonly Setting<bool> CoralGolemHeart = new Setting<bool>();

        [Summary("Glacial Golem Heart")]
        public readonly Setting<bool> GlacialGolemHeart = new Setting<bool>();

        [Summary("Gold Golem Heart")]
        public readonly Setting<bool> GoldGolemHeart = new Setting<bool>();

        [Summary("Granite Heart")]
        public readonly Setting<bool> GraniteHeart = new Setting<bool>();

        [Summary("Infused Blood Golem Heart")]
        public readonly Setting<bool> InfusedBloodGolemHeart = new Setting<bool>();

        [Summary("Iron Heart")]
        public readonly Setting<bool> IronHeart = new Setting<bool>();

        [Summary("Obsidian Heart")]
        public readonly Setting<bool> ObsidianHeart = new Setting<bool>();

        [Summary("Platinum Golem Heart")]
        public readonly Setting<bool> PlatinumGolemHeart = new Setting<bool>();

        [Summary("Pyreal Golem Heart")]
        public readonly Setting<bool> PyrealGolemHeart = new Setting<bool>();

        [Summary("Wood Heart")]
        public readonly Setting<bool> WoodHeart = new Setting<bool>();

        public CarveHearts(bool blackCoralHeart, bool burningSandsGolemHeart) {
            BlackCoralHeart.Value = blackCoralHeart;
            BurningSandsGolemHeart.Value = burningSandsGolemHeart;
        }

        new public string ToString() {
            return $"BlackCoralHeart:{BlackCoralHeart}, BurningSandsGolemHeart:{BurningSandsGolemHeart}";
            //return $"Enabled:{HealKit}";
        }

        public bool Equals(CarveHearts obj) {
            return ToString() == obj.ToString();
        }
    }
}