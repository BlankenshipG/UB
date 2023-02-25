using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UtilityBelt.Common.Enums;

namespace UtilityBelt.Lib.Navigation.Models {
    [Serializable]
    public class Weenie {
        public uint Id { get; set; }
        public uint SetupId { get; set; }
        public WeenieType Type { get; set; }

        public Dictionary<BoolId, bool> BoolProps { get; set; } = new Dictionary<BoolId, bool>();
        public Dictionary<IntId, int> IntProps { get; set; } = new Dictionary<IntId, int>();
        public Dictionary<StringId, string> StringProps { get; set; } = new Dictionary<StringId, string>();
        public Dictionary<PositionPropertyID, Frame> Positions { get; set; } = new Dictionary<PositionPropertyID, Frame>();

        public bool HasProp(BoolId prop) {
            return BoolProps.ContainsKey(prop);
        }

        public bool HasProp(IntId prop) {
            return IntProps.ContainsKey(prop);
        }

        public bool HasProp(StringId prop) {
            return StringProps.ContainsKey(prop);
        }

        public bool HasPosition(PositionPropertyID prop) {
            return Positions.ContainsKey(prop);
        }

        public bool GetProp(BoolId prop, bool defaultValue = false) {
            return BoolProps.ContainsKey(prop) ? BoolProps[prop] : defaultValue;
        }

        public int GetProp(IntId prop, int defaultValue = 0) {
            return IntProps.ContainsKey(prop) ? IntProps[prop] : defaultValue;
        }

        public string GetProp(StringId prop, string defaultValue = "") {
            return StringProps.ContainsKey(prop) ? StringProps[prop] : defaultValue;
        }

        public Frame GetPosition(PositionPropertyID prop) {
            return Positions.ContainsKey(prop) ? Positions[prop] : new Frame();
        }
    }
}
