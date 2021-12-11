using Microsoft.DirectX;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Nav.Waypoints {
    public class JumpWaypoint : IWaypoint {
        public Coordinates StartCoords { get; set; } = new Coordinates();
        public Coordinates Destination { get; set; } = null;

        private bool isFinished = false;
        private bool hasStarted = false;
        private bool hasJumped = false;
        private RunWaypoint runWaypoint = null;
        private bool isTestMoving = false; 
        private bool jumpCompleted = false;
        private DateTime jumpCompletedAt;
        public bool finishedRun;
        private DateTime runFinishedAt = DateTime.UtcNow;

        public WaypointType GetWaypointType() {
            return WaypointType.Jump;
        }

        public void Run(BaseNavRoute currentRoute) {
            if (!hasStarted) {
                StartCoords.Heading = StartCoords.HeadingTo(Destination);
                runWaypoint = new RunWaypoint() {
                    ConfirmPositionWithServer = true,
                    Destination = StartCoords,
                    WaypointMaxRange = 1,
                    //ForceHeading = true, 
                    StopWhenFinished = true,
                };
                hasStarted = true;
            }

            if (!runWaypoint.IsFinished()) {
                runWaypoint.Run(currentRoute);
                return;
            }
            else if (!finishedRun) {
                runFinishedAt = DateTime.UtcNow;
                finishedRun = true;
            }

            if (DateTime.UtcNow - runFinishedAt < TimeSpan.FromMilliseconds(500))
                return;

            if (!hasJumped) {
                Movement.Stop();
                var jumpSuccess = UtilityBeltPlugin.Instance.Jumper.DoTargetJump(Destination);
                if (jumpSuccess) {
                    Logger.WriteToChat($"I want to jump to: {Destination}");
                    UBHelper.Jumper.JumpComplete += Jumper_JumpComplete;
                    hasJumped = true;
                }
                else {
                    //need to do something here... we cant make the jump
                    Logger.WriteToChat($"I CANT jump to: {Destination}");
                }
            }

            if (jumpCompleted && DateTime.UtcNow - jumpCompletedAt > TimeSpan.FromMilliseconds(10)) {
                Movement.Stop();
                isFinished = true;
            }
        }

        private void Jumper_JumpComplete() {
            UBHelper.Jumper.JumpComplete -= Jumper_JumpComplete;
            jumpCompletedAt = DateTime.UtcNow;
            jumpCompleted = true;
            Movement.StrafeLeft();
        }

        public void Stop() {
            if (runWaypoint != null && !runWaypoint.IsFinished())
                runWaypoint.Stop();
            UBHelper.Jumper.JumpComplete -= Jumper_JumpComplete;
        }

        public bool IsFinished() {
            return isFinished;
        }
    }
}
