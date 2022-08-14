using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum WieldType : byte {
        Invalid = 0,
        MeleeWeapon = 1,
        Armor = 2,
        Clothing = 4,
        Jewelry = 8
    }
}
