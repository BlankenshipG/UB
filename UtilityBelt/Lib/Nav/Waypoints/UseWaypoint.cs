using Decal.Adapter.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Nav.Waypoints {
    public class UseWaypoint : IWaypoint {
        public string Name { get; set; } = "";
        public int Id { get; set; } = 0;
        public ObjectClass ObjectClass { get; set; } = ObjectClass.Unknown;
        public Coordinates Position { get; set; } = new Coordinates(0, 0, 0);

        public WaypointType GetWaypointType() {
            return WaypointType.Use;
        }

        public void Run(BaseNavRoute currentRoute) {
            Logger.WriteToChat($"Nav:{GetWaypointType()}: Name:{Name} Id:0x{Id:X8} ObjectClass:{ObjectClass} Position:{Position}");
        }

        public void Stop() {

        }

        public bool IsFinished() {
            return false;
        }
    }
}
