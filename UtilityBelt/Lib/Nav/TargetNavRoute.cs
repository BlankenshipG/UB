using ACMessageDefs.DataTypes;
using ACMessageDefs.MessageTypes;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib.Nav.Waypoints;

namespace UtilityBelt.Lib.Nav {
    [Summary("Target nav routes will attempt to follow a character.")]
    public class TargetNavRoute : BaseNavRoute {
        public int TargetId { get; set; }
        public string TargetName { get; set; }

        private InterpertedMotionState lastTargetMotionState = new InterpertedMotionState();
        private bool targetIsGrounded = true;

        public override void Start(Coordinates position) {
            CurrentWaypoint = new RunWaypoint();
            UtilityBeltPlugin.Instance.Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;
        }

        public override void Stop() {
            CurrentWaypoint?.Stop();
            UtilityBeltPlugin.Instance.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
        }

        public override void Run() {
            if (!UtilityBeltPlugin.Instance.Core.Actions.IsValidObject(TargetId))
                return; // no target found

            if (!targetIsGrounded)
                return; // dont track while in the air...

            var minPointDistance = UtilityBeltPlugin.Instance.Navigation.FollowTargetMinDistanceBetweenPoints;
            var maxRange = UtilityBeltPlugin.Instance.Navigation.WaypointMaxRange;
            var targetPos = PhysicsObject.GetPosition(TargetId);
            var targetLandcell = PhysicsObject.GetLandcell(TargetId);
            var targetEW = Geometry.LandblockToEW((uint)targetLandcell, targetPos.X);
            var targetNS = Geometry.LandblockToNS((uint)targetLandcell, targetPos.Y);
            var targetHeading = Geometry.QuaternionToHeading(PhysicsObject.GetRot(TargetId)) * 180.0 / Math.PI + 180;
            var lastPoint = Waypoints.LastOrDefault();
            var targetCoords = new Coordinates(targetEW, targetNS, targetPos.Z, targetHeading);
            double pointDistance = 0;
            if (lastPoint != null && lastPoint is RunWaypoint runWaypoint)
                pointDistance = runWaypoint.Destination.DistanceToFlat(targetCoords);
            else if (lastPoint != null && lastPoint is JumpWaypoint jumpWaypoint)
                pointDistance = jumpWaypoint.StartCoords.DistanceToFlat(targetCoords);

            // this will attempt to mimic target movements by recording target positions as waypoints
            if (UtilityBeltPlugin.Instance.Navigation.FollowAroundCorners) {
                // if target is more than FollowTargetMinDistanceBetweenPoints from the last defined point,
                // or there is no current waypoints, we add a new one with the current target position
                if ((lastPoint == null || pointDistance > minPointDistance) && Coordinates.Me.DistanceTo(targetCoords) > maxRange) {
                    Waypoints.Add(new RunWaypoint() {
                        Destination = targetCoords
                    });
                    if (Waypoints.Count == 1)
                        CurrentWaypoint = Waypoints[0];
                    //Logger.WriteToChat($"Add waypoint {targetCoords} // {Coordinates.Me.DistanceTo(targetCoords)} // total:{Waypoints.Count}");
                }
            }
            // this will attempt to run in a straight line to the target
            else {
                // just update the current waypoint destination directly, very dumb, probably only good for landscape...
                // when we add pathfinding i think this will be much more useful
                ((RunWaypoint)CurrentWaypoint).Destination.NS = targetNS;
                ((RunWaypoint)CurrentWaypoint).Destination.EW = targetEW;
                ((RunWaypoint)CurrentWaypoint).Destination.Z = targetPos.Z;
                ((RunWaypoint)CurrentWaypoint).Destination.Heading = targetHeading;
            }

            base.Run();
        }

        private void EchoFilter_ServerDispatch(object sender, NetworkMessageEventArgs e) {
            try {
                /*
                switch (e.Message.Type) {
                    case 0xf74c: { // 0xF74C: Movement_SetObjectMovement 
                            var movement = new Movement_SetObjectMovement_S2C();
                            movement.ReadFromBuffer(new BinaryReader(new MemoryStream(e.Message.RawData.Skip(4).ToArray())));

                            if (movement.objectID != TargetId)
                                return;

                            var flags = movement.movementData.state.flags;
                            if ((flags & 0x00000001) != 0)
                                lastTargetMotionState.currentStyle = movement.movementData.state.currentStyle;
                            if ((flags & 0x00000002) != 0)
                                lastTargetMotionState.forwardCommand = movement.movementData.state.forwardCommand;
                            if ((flags & 0x00000008) != 0)
                                lastTargetMotionState.sidestepCommand = movement.movementData.state.forwardCommand;
                            if ((flags & 0x00000020) != 0)
                                lastTargetMotionState.turnCommand = movement.movementData.state.forwardCommand;
                            if ((flags & 0x00000004) != 0)
                                lastTargetMotionState.forwardSpeed = movement.movementData.state.forwardSpeed;
                            if ((flags & 0x00000010) != 0)
                                lastTargetMotionState.sidestepSpeed = movement.movementData.state.sidestepSpeed;
                            if ((flags & 0x00000040) != 0)
                                lastTargetMotionState.turnSpeed = movement.movementData.state.turnSpeed;

                            // target is starting a stand-still jump
                            // (note: we dont see this if they start a jump while issuing other movement commands...)
                            // i dont think we actually care about this...
                            //if ((movement.movementData.optionFlags & ACMessageDefs.Enums.MovementOption.StandingLongJump) != 0) {
                            //    Logger.WriteToChat($"Starting Jump: 0x{movement.objectID:X8}");
                            //}

                            //Logger.WriteToChat($"0x{movement.objectID:X8}// {movement.movementData.optionFlags.ToString()} // {movement.movementData.state.forwardCommand}:{movement.movementData.state.forwardSpeed} // {movement.movementData.state.sidestepCommand}:{movement.movementData.state.sidestepSpeed} // {movement.movementData.state.turnCommand}:{movement.movementData.state.turnSpeed}");
                        }
                        break;

                    case 0xf74e: // 0xF74E: Movement_VectorUpdate
                        var movementVec = new Movement_VectorUpdate_S2C();
                        movementVec.ReadFromBuffer(new BinaryReader(new MemoryStream(e.Message.RawData.Skip(4).ToArray())));
                        
                        if (movementVec.objectID != TargetId)
                            return;
                        //double jumpPower = Character.GetJumpPowerFromTargetVelocity(movementVec.Velocity);
                        if (UtilityBeltPlugin.Instance.Navigation.FollowAroundCorners) {
                            var targetPos = PhysicsObject.GetPosition(TargetId);
                            var targetLandcell = PhysicsObject.GetLandcell(TargetId);
                            var targetEW = Geometry.LandblockToEW((uint)targetLandcell, targetPos.X);
                            var targetNS = Geometry.LandblockToNS((uint)targetLandcell, targetPos.Y);
                            var targetHeading = Geometry.QuaternionToHeading(PhysicsObject.GetRot(TargetId)) * 180.0 / Math.PI + 180;
                            var lastPoint = Waypoints.LastOrDefault();
                            var targetCoords = new Coordinates(targetEW, targetNS, targetPos.Z, targetHeading);
                            var waypoint = new JumpWaypoint() {
                                Heading = (int)targetHeading,
                                StartCoords = targetCoords,
                                Velocity = movementVec.Velocity,
                                Walk = lastTargetMotionState.forwardCommand == ACMessageDefs.Enums.MovementCommand.WalkForward
                            };
                            Waypoints.Add(waypoint);
                            if (Waypoints.Count == 1)
                                CurrentWaypoint = Waypoints[0];
                            Logger.WriteToChat($"Added Jump Waypoint: {lastTargetMotionState.forwardCommand} {lastTargetMotionState.forwardSpeed}");
                        }
                        break;
                }
                */
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public override IWaypoint GetNextWaypoint() {
            if (UtilityBeltPlugin.Instance.Navigation.FollowAroundCorners) {
                if (Waypoints.Count > 0)
                    Waypoints.RemoveAt(0);
                return Waypoints.FirstOrDefault();
            }
            else
                return CurrentWaypoint;
        }

        public override bool IsFinished() {
            return false; // never finished, will always attempt to follow
        }
    }
}
