using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    [Flags]
    public enum IconHighlight : uint {
        Invalid = 0,
        Magical = 1,
        Poisoned = 2,
        BoostHealth = 4,
        BoostMana = 8,
        BoostStamina = 16,
        Fire = 32,
        Lightning = 64,
        Frost = 128,
        Acid = 256,
        Bludgeoning = 512,
        Slashing = 1024,
        Piercing = 2048,
        Nether = 4096
    }
}
