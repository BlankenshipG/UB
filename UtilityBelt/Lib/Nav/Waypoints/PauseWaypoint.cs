using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Nav.Waypoints {
    public class PauseWaypoint : IWaypoint {
        public int Duration { get; set; }

        public WaypointType GetWaypointType() {
            return WaypointType.Pause;
        }

        public void Run(BaseNavRoute currentRoute) {
            Logger.WriteToChat($"Nav:{GetWaypointType()}: Duration:{Duration}");
        }

        public void Stop() {

        }

        public bool IsFinished() {
            return false;
        }
    }
}
