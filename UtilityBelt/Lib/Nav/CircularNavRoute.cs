using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib.Nav.Waypoints;

namespace UtilityBelt.Lib.Nav {
    [Summary("Circular routes start from the nearest point when the nav is first started. They continue to run through the waypoints in order until reaching the end, at which point they start over from the beginning. Circular routes will never be `finished` running, they loop forever.")]
    public class CircularNavRoute : BaseNavRoute {
        public override void Start(Coordinates position) {
            IWaypoint closest = FindClosestWaypoint(position);

            CurrentWaypoint = closest == null ? Waypoints.FirstOrDefault() : closest;
        }

        public override IWaypoint GetNextWaypoint() {
            if (Waypoints.Count == 0)
                return null;

            var currentIndex = Waypoints.IndexOf(CurrentWaypoint);
            if (currentIndex >= Waypoints.Count - 1) {
                return Waypoints.Count > 1 ? Waypoints.ElementAt(Waypoints.Count - 2) : Waypoints.Last();
            }
            return Waypoints.ElementAt(currentIndex + 1);
        }

        public override void Stop() {

        }

        public override bool IsFinished() {
            return false; // circular routes never finish
        }
    }
}
