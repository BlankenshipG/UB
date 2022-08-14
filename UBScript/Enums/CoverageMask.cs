using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    [Flags]
    public enum CoverageMask : uint {
        UpperLegsUnderwear = 2,
        LowerLegsUnderwear = 4,
        ChestUnderwear = 8,
        AbdomenUnderwear = 16,
        UpperArmsUnderwear = 32,
        LowerArmsUnderwear = 64,
        UpperLegs = 256,
        LowerLegs = 512,
        Chest = 1024,
        Abdomen = 2048,
        UpperArms = 4096,
        LowerArms = 8192,
        Head = 16384,
        Hands = 32768,
        Feet = 65536
    }
}
