using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum RadarBehavior : byte {
        Undefined = 0,
        ShowNever = 1,
        ShowMovement = 2,
        ShowAttacking = 3,
        ShowAlways = 4
    }
}
