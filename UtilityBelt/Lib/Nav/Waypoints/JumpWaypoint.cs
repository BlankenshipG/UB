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

        public WaypointType GetWaypointType() {
            return WaypointType.Jump;
        }

        public void Run(BaseNavRoute currentRoute) {
            if (!hasStarted) {
                Logger.WriteToChat($"Starting run up to jump {Destination}");
                StartCoords.Heading = StartCoords.HeadingTo(Destination);
                runWaypoint = new RunWaypoint() {
                    ConfirmPositionWithServer = true,
                    Destination = StartCoords,
                    WaypointMaxRange = 4,
                    //ForceHeading = true, 
                    StopWhenFinished = true,
                };
                hasStarted = true;
            }

            if (!runWaypoint.IsFinished()) {
                runWaypoint.Run(currentRoute);
                return;
            }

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
                    if (isTestMoving) {
                        Logger.WriteToChat($"I can't make that jump.... STOP wiggling...");
                        isTestMoving = false;
                    }
                    else {
                        Logger.WriteToChat($"I can't make that jump.... wiggling..."); 
                        Movement.Forward(false);
                        isTestMoving = true;
                    }
                }
            }

            if (jumpCompleted && DateTime.UtcNow - jumpCompletedAt > TimeSpan.FromSeconds(1)) {
                isFinished = true;
            }
        }

        private void Jumper_JumpComplete() {
            UBHelper.Jumper.JumpComplete -= Jumper_JumpComplete;
            jumpCompletedAt = DateTime.UtcNow;
            jumpCompleted = true;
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
