using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {

    [Flags]
    public enum EquipMask : uint {
        Head = 1,
        ChestUnderwear = 2,
        AbdomenUnderwear = 4,
        UpperArmsUnderwear = 8,
        LowerArmsUnderwear = 16,
        Hands = 32,
        UpperLegsUnderwear = 64,
        LowerLegsUnderwear = 128,
        Feet = 256,
        Chest = 512,
        Abdomen = 1024,
        UpperArms = 2048,
        LowerArms = 4096,
        UpperLegs = 8192,
        LowerLegs = 16384,
        Necklace = 32768,
        RightBracelet = 65536,
        LeftBracelet = 131072,
        RightRing = 262144,
        LeftRing = 524288,
        MeleeWeapon = 1048576,
        Shield = 2097152,
        MissileWeapon = 4194304,
        Ammunition = 8388608,
        Wand = 16777216
    }
}
