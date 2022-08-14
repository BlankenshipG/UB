using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    [Flags]
    public enum ObjectDescriptionFlag : uint {
        Openable = 1,
        Inscribable = 2,
        Stuck = 4,
        Player = 8,
        Attackable = 16,
        PlayerKiller = 32,
        HiddenAdmin = 64,
        UiHidden = 128,
        Book = 256,
        Vendor = 512,
        PkSwitch = 1024,
        NpkSwitch = 2048,
        Door = 4096,
        Corpse = 8192,
        LifeStone = 16384,
        Food = 32768,
        Healer = 65536,
        Lockpick = 131072,
        Portal = 262144,
        Admin = 1048576,
        FreePkStatus = 2097152,
        ImmuneCellRestrictions = 4194304,
        RequiresPackSlot = 8388608,
        Retained = 16777216,
        PkLiteStatus = 33554432,
        IncludesSecondHeader = 67108864,
        BindStone = 134217728,
        VolatileRare = 268435456,
        WieldOnUse = 536870912,
        WieldLeft = 1073741824
    }
}
