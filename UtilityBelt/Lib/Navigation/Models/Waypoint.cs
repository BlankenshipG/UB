using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UtilityBelt.Lib.Navigation.Enums;

namespace UtilityBelt.Lib.Navigation.Models {
    [Serializable]
    public struct Waypoint {
        public Frame Frame;
        public WaypointType WaypointType;
        public uint UseId;
        public string Name;
    }
}
