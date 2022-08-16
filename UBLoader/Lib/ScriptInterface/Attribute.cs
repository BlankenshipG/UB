using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBScript.Interfaces;
using UBCommon.Enums;

namespace UBLoader.Lib.ScriptInterface {
    public class Attribute : IAttribute {
        public AttributeID Type { get; set; }

        public uint PointsRaised { get; set; }

        public uint InitLevel { get; set; }

        public uint XP { get; set; }
    }
}
