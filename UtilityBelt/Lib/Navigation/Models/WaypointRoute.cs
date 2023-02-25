using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UtilityBelt.Lib.Navigation.Enums;

namespace UtilityBelt.Lib.Navigation.Models {
    [Serializable]
    public class WaypointRoute {
        public Frame StartFrame { get; set; } = new Frame();
        public Frame EndFrame { get; set; } = new Frame();
        public List<Waypoint> Waypoints { get; set; } = new List<Waypoint>();
        public WaypointRouteStatus Status { get; set; }

    }
}
