using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib.Nav.Waypoints;

namespace UtilityBelt.Lib.Nav {
    [Summary("Once routes execute from the start to finish exactly once.")]
    public class OnceNavRoute : BaseNavRoute {
        public override void Start(Coordinates position) {
            CurrentWaypoint = Waypoints.Count == 0 ? null : Waypoints.First();
        }

        public override IWaypoint GetNextWaypoint() {
            if (CurrentWaypoint == null)
                return Waypoints.Count > 0 ? Waypoints.First() : null;
            if (Waypoints.IndexOf(CurrentWaypoint) == Waypoints.Count - 1)
                return null;
            return Waypoints.ElementAt(Waypoints.IndexOf(CurrentWaypoint) + 1);
        }

        public override void Stop() {

        }

        public override bool IsFinished() {
            return Waypoints.Count == 0 || (Waypoints.IndexOf(CurrentWaypoint) == Waypoints.Count - 1 && CurrentWaypoint.IsFinished());
        }
    }
}
