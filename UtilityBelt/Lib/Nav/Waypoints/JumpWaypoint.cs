using ACMessageDefs.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Nav.Waypoints {
    public class JumpWaypoint : IWaypoint {
        public int Heading { get; set; } = 0;
        public Vector3 Velocity { get; set; } = new Vector3();
        public bool Walk { get; set; } = false;
        public Coordinates StartCoords { get; set; } = new Coordinates();

        private bool isFinished = false;
        private bool hasStarted = false;
        private bool hasJumped = false;
        private RunWaypoint runWaypoint = new RunWaypoint();

        public WaypointType GetWaypointType() {
            return WaypointType.Jump;
        }

        public void Run(BaseNavRoute currentRoute) {
            if (!hasStarted) {
                StartCoords.Heading = Heading;
                runWaypoint.ConfirmPositionWithServer = true;
                runWaypoint.Destination = StartCoords;
                runWaypoint.WaypointMaxRange = 0.5;
                runWaypoint.ForceHeading = true;
                runWaypoint.StopWhenFinished = true;
                hasStarted = true;
            }

            if (!runWaypoint.IsFinished()) {
                runWaypoint.Run(currentRoute);
                return;
            }

            if (!hasJumped) {
                var power = Character.GetJumpPowerFromTargetVelocity(Velocity);
                UBHelper.Jumper.Jump((float)StartCoords.Heading, (float)power, Walk, Velocity.y > 0, Velocity.y < 0, Velocity.x < 0, Velocity.x > 0);
                UBHelper.Jumper.JumpComplete += Jumper_JumpComplete;
                hasJumped = true;
            }
        }

        private void Jumper_JumpComplete() {
            UBHelper.Jumper.JumpComplete -= Jumper_JumpComplete;
            isFinished = true;
        }

        public void Stop() {
            if (!runWaypoint.IsFinished())
                runWaypoint.Stop();
            UBHelper.Jumper.JumpComplete -= Jumper_JumpComplete;
        }

        public bool IsFinished() {
            return isFinished;
        }
    }
}
