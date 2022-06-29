using System;

namespace UtilityBelt.Lib.Nav.Waypoints {
    public class RunWaypoint : IWaypoint {
        public Coordinates Destination { get; set; } = new Coordinates(0, 0, 0);
        public bool ConfirmPositionWithServer { get; set; } = false;

        private bool hasWaypointMaxRange = false;
        private double _WaypointMaxRange = 0;
        public double WaypointMaxRange {
            set {
                _WaypointMaxRange = value;
                hasWaypointMaxRange = true;
            }
            get => hasWaypointMaxRange ? _WaypointMaxRange : UtilityBeltPlugin.Instance.Navigation.WaypointMaxRange;
        }

        public bool ForceHeading { get; set; } = false;
        public bool StopWhenFinished { get; set; } = false;

        private bool isFinished = false;
        private bool needsHeading = true;

        public WaypointType GetWaypointType() {
            return WaypointType.Run;
        }

        public void Run(BaseNavRoute currentRoute) {
            var ubnav = UtilityBeltPlugin.Instance.Navigation;
            bool isLastWaypoint = currentRoute.Waypoints.Count == 1;
            var me = Coordinates.Me;
            var wantedHeading = me.HeadingTo(Destination);
            var targetDistance = me.DistanceToFlat(Destination);
            var shouldWalk = WaypointMaxRange < 1.25 && (isLastWaypoint || StopWhenFinished) && targetDistance < 1.8;

            if (isLastWaypoint && targetDistance <= WaypointMaxRange) {
                wantedHeading = Destination.Heading;
                UBHelper.Player.SetHeading((float)wantedHeading);
            }

            var targetDirectionOffset = Math.Abs(Geometry.RelativeAngleOffset(UtilityBeltPlugin.Instance.Core.Actions.Heading, wantedHeading));

            if (needsHeading && targetDirectionOffset <= 5) {
                needsHeading = false;
                Movement.StopTurning();
                UBHelper.Player.SetHeading((float)wantedHeading);
            }

            if (targetDistance <= WaypointMaxRange && targetDirectionOffset <= ubnav.MaxHeadingOffsetAngle) {
                isFinished = true;
                if (StopWhenFinished || isLastWaypoint) {
                    Movement.Stop();
                }
                Movement.StopTurning();
                return;
            }

            var nav = UtilityBeltPlugin.Instance.Navigation;
            bool isCollisionStrafing = false;
            if ((nav.touchingLeft || nav.touchingFrontLeft) && (!nav.touchingRight || !nav.touchingFrontRight)) {
                Movement.StrafeRight();
                isCollisionStrafing = true;
            }
            else if ((nav.touchingRight || nav.touchingFrontRight) && (!nav.touchingLeft || !nav.touchingFrontLeft)) {
                Movement.StrafeLeft();
                isCollisionStrafing = true;
            }
            else {
                Movement.StopStrafing();
            }

            if (!isFinished && targetDistance > WaypointMaxRange) {
                // check if we need to change angle  
                if (targetDirectionOffset > ubnav.MaxHeadingOffsetAngle) {
                    // if target angle change is too large (or we are doing fine adjustments), we 
                    // stop moving and only rotate 
                    if (targetDirectionOffset > ubnav.MaxHeadingOffsetStopAngle || shouldWalk) {
                        Movement.Stop();
                        Movement.TurnToHeading(wantedHeading);
                        needsHeading = true;
                        return;
                    }
                    Movement.TurnToHeading(me.HeadingTo(Destination));
                    needsHeading = true;
                }
                else {
                    Movement.StopTurning();
                    if (!isCollisionStrafing)
                        Movement.StopStrafing();
                }
                Movement.Forward(!shouldWalk);
            }
            // if we have arrived at the target,  we try to match its heading so we are ready to move
            else if (!isFinished && (isLastWaypoint || ForceHeading) && targetDirectionOffset > ubnav.MaxHeadingOffsetAngle) {
                Movement.Stop();
                Movement.TurnToHeading(Destination.Heading);
                needsHeading = true;
            }
            else if (!isFinished) {
                // getting here means we reached the waypoint.  we stay running if its not the last 
                // point otherwise we end up constantly stopping 
                if (StopWhenFinished || isLastWaypoint) {
                    Movement.Stop();
                }
                Movement.StopTurning();
                isFinished = true;
            }
        }

        public void Stop() {
            Movement.Stop();
        }

        public bool IsFinished() {
            return isFinished;
        }

        public override string ToString() {
            return $"RunTo: {Destination}";
        }
    }
}
