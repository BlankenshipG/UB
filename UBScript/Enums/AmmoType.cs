using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    [Flags]
    public enum AmmoType : ushort {
        ThrownWeapon = 0,
        Arrow = 1,
        Bolt = 2,
        Dart = 4
    }
}
