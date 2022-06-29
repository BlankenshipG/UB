using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Nav.Waypoints {
    public class CastWaypoint : IWaypoint {
        public int SpellId { get; set; }

        private string _name = null;
        public string Name {
            get {
                if (String.IsNullOrEmpty(_name))
                    _name = Spells.GetName(SpellId);
                return _name;
            }
        }

        public WaypointType GetWaypointType() {
            return WaypointType.Cast;
        }

        public void Run(BaseNavRoute currentRoute) {
            Logger.WriteToChat($"Nav:{GetWaypointType()}: {Name} (0x{SpellId:X8})");
        }

        public void Stop() {

        }

        public bool IsFinished() {
            return false;
        }
    }
}
