using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    [Flags]
    public enum HookType : ushort {
        None = 0,
        Floor = 1,
        Wall = 2,
        Ceiling = 4,
        Yard = 8,
        Roof = 16
    }
}
