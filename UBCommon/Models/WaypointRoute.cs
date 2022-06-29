using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;

namespace UBCommon.Models {
    [Serializable]
    public class WaypointRoute {
        public Frame StartFrame { get; set; } = new Frame();
        public Frame EndFrame { get; set; } = new Frame();
        public List<Waypoint> Waypoints { get; set; } = new List<Waypoint>();
        public WaypointRouteStatus Status { get; set; }

    }
}
