using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Lib.Constants {
    public enum RuleConditionFilter : uint {
        Weapon     = 0x00000001,
        Armor      = 0x00000002,
        Trophy     = 0x00000004,
        Salvage    = 0x00000008,

        Player     = 0x00000010,
        Monster    = 0x00000020,
        NPC        = 0x00000040,
        Vendor     = 0x00000080,


        Item       = Weapon | Armor | Trophy | Salvage,
        Creature   = Player | Monster | NPC | Vendor,

        All        = 0xFFFFFFFF
    }
}
