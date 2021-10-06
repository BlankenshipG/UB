using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib.Nav.Waypoints;

namespace UtilityBelt.Lib.Nav {
    [Summary("Linear routes start from the nearest point when the nav is first started. They continue to run through the waypoints in order until reaching the end, at which point the direction changes and waypoints are moved through in reverse order. When in reverse order, once the first waypoint is hit the nav starts iterating over the waypoints in the original direction. Linear routes will never be `finished` running, they loop forever.")]
    public class LinearNavRoute : BaseNavRoute {
        public enum DirectionType {
            Forward = 1,
            Reverse = 2
        };

        public DirectionType Direction { get; set; } = DirectionType.Forward;

        public override void Start(Coordinates position) {
            IWaypoint closest = FindClosestWaypoint(position);

            CurrentWaypoint = closest == null ? Waypoints.FirstOrDefault() : closest;
        }

        public override IWaypoint GetNextWaypoint() {
            if (Waypoints.Count == 0)
                return null;

            var currentIndex = Waypoints.IndexOf(CurrentWaypoint);
            switch (Direction) {
                case DirectionType.Forward:
                    if (currentIndex >= Waypoints.Count - 1) {
                        Direction = DirectionType.Reverse;
                        return Waypoints.Count > 1 ? Waypoints.ElementAt(Waypoints.Count - 2) : Waypoints.Last();
                    }
                    return Waypoints.ElementAt(currentIndex + 1);
                case DirectionType.Reverse:
                    if (currentIndex <= 0) {
                        Direction = DirectionType.Forward;
                        return Waypoints.Count > 1 ? Waypoints.ElementAt(1) : Waypoints.First();
                    }
                    return Waypoints.ElementAt(currentIndex - 1);
            }

            return null;
        }

        public override void Stop() {

        }

        public override bool IsFinished() {
            return false; // linear routes never finish
        }
    }
}
