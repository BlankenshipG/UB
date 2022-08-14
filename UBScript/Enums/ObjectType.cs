using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    [Flags]
    public enum ObjectType : uint {
        MeleeWeapon = 1,
        Armor = 2,
        Clothing = 4,
        Jewelry = 8,
        Creature = 16,
        Food = 32,
        Money = 64,
        Misc = 128,
        MissileWeapon = 256,
        Container = 512,
        Useless = 1024,
        Gem = 2048,
        SpellComponents = 4096,
        Writable = 8192,
        Key = 16384,
        Caster = 32768,
        Portal = 65536,
        Lockable = 131072,
        PromissoryNote = 262144,
        ManaStone = 524288,
        Service = 1048576,
        MagicWieldable = 2097152,
        CraftCookingBase = 4194304,
        CraftAlchemyBase = 8388608,
        CraftFletchingBase = 33554432,
        CraftAlchemyIntermediate = 67108864,
        CraftFletchingIntermediate = 134217728,
        LifeStone = 268435456,
        TinkeringTool = 536870912,
        TinkeringMaterial = 1073741824,
        Gameboard = 2147483648
    }
}
