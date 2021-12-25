using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;

namespace UBCommon.Models {
    [Serializable]
    public struct Waypoint {
        public Frame Frame;
        public WaypointType WaypointType;
        public uint UseId;
        public string Name;
    }
}
