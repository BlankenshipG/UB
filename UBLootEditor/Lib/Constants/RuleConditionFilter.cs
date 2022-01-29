using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Lib.Constants {
    public enum RuleConditionFilter : uint {
        //Weapon           = 0x00000001,
        Armor            = 0x00000002,
        Trophy           = 0x00000004,
        Salvage          = 0x00000008,

        Player           = 0x00000010,
        Monster          = 0x00000020,
        NPC              = 0x00000040,
        Vendor           = 0x00000080,

        Me               = 0x00000100,

        Wand             = 0x00001000,
        MissileWeapon    = 0x00002000,
        MeleeWeapon      = 0x00003000,

        Weapons          = Wand | MissileWeapon | MeleeWeapon,
        Item             = Weapons | Armor | Trophy | Salvage,
        Players          = Player | Me,
        Creature         = Players | Monster | NPC | Vendor,
        Equippable       = Weapons | Armor,
        Tinkerable       = Weapons | Armor,

        All              = 0xFFFFFFFF
    }
}
