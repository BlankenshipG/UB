using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UtilityBelt.Lib.Constants;

namespace UtilityBelt.Lib {
    static class Movement {
        public enum MovementState {
            Forward        = 0x00000001,
            Backward       = 0x00000002,
            TurnLeft       = 0x00000004,
            TurnRight      = 0x00000008,
            StrafeLeft     = 0x00000010,
            StrafeRight    = 0x00000020,
            //Jumping        = 0x00000040,
            
            Walk           = 0x10000000
        }

        private static Dictionary<MovementState, int> movementKeyMappings = new Dictionary<MovementState, int>() {
            { MovementState.Forward, UtilityBeltPlugin.Instance.Core.QueryKeyBoardMap("MovementForward") },
            { MovementState.Backward, UtilityBeltPlugin.Instance.Core.QueryKeyBoardMap("MovementBackup") },
            { MovementState.TurnLeft, UtilityBeltPlugin.Instance.Core.QueryKeyBoardMap("MovementTurnLeft") },
            { MovementState.TurnRight, UtilityBeltPlugin.Instance.Core.QueryKeyBoardMap("MovementTurnRight") },
            { MovementState.StrafeLeft, UtilityBeltPlugin.Instance.Core.QueryKeyBoardMap("MovementStrafeLeft") },
            { MovementState.StrafeRight, UtilityBeltPlugin.Instance.Core.QueryKeyBoardMap("MovementStrafeRight") },
            { MovementState.Walk, UtilityBeltPlugin.Instance.Core.QueryKeyBoardMap("MovementWalkMode") },
        };

        private static UtilityBeltPlugin UB { get => UtilityBeltPlugin.Instance; }
        private static bool isDoingMovements = false;

        public static MovementState CurrentState { get; set; }
        private static MovementState wantedState { get; set; }
        private static MovementState pausedState { get; set; }
        public static bool IsPaused { get; set; } = false;
        private static bool hasPausedState = false;

        public static void Pause() {
            hasPausedState = isDoingMovements;
            if (isDoingMovements) {
                pausedState = CurrentState;
                DisableMovements();
            }
            IsPaused = true;
        }

        public static void Unpause() {
            if (hasPausedState) {
                wantedState = pausedState;
                EnableMovements();
            }
            IsPaused = false;
        }

        private static void EnableMovements() {
            if (!isDoingMovements) {
                isDoingMovements = true;
                UB.Core.RenderFrame += Core_RenderFrame;
                UB.Core.EchoFilter.ClientDispatch += EchoFilter_ClientDispatch;
            }
        }

        private static void DisableMovements() {
            if (isDoingMovements) {
                UB.Core.RenderFrame -= Core_RenderFrame;
                UB.Core.EchoFilter.ClientDispatch -= EchoFilter_ClientDispatch;
                foreach (MovementState stateFlag in Enum.GetValues(typeof(MovementState))) {
                    if ((CurrentState & stateFlag) == stateFlag) {
                        CurrentState &= ~stateFlag;
                        if (stateFlag == MovementState.Forward)
                            SetAutorun(false);
                        else
                            InputManager.KeyUp(movementKeyMappings[stateFlag]);
                    }
                }
                wantedState = 0;
                isDoingMovements = false;
            }
        }

        private static void EchoFilter_ClientDispatch(object sender, Decal.Adapter.NetworkMessageEventArgs e) {
            if (e.Message.Type == 0xF7B1 && (int)e.Message["action"] == 0xF61C) {
                // check if we are supposed to be moving forward, but client just told server we arent
                // this can happen when a user manually toggles autorun while nav is running
                // flag 0x00000004 is forwardHoldkey
                // TODO: need same check s2c, certain actions cause the server to cancel movement
                CheckMovementAgainstState((byte[])e.Message.RawData.Skip(12));
            }
        }

        private static void CheckMovementAgainstState(byte[] moveToStatePack) {
            var pos = 0;
            uint flags = BitConverter.ToUInt32(moveToStatePack, pos);
            pos += sizeof(UInt32);
            if ((CurrentState & MovementState.Forward) == MovementState.Forward && (flags & 0x00000004) == 0) {
                SetAutorun(true);
            }
        }

        private static void Core_RenderFrame(object sender, EventArgs e) {
            //make sure we handle walk stuff first so we dont do a little run start
            CheckMovementFlag(MovementState.Walk);
            foreach (MovementState stateFlag in Enum.GetValues(typeof(MovementState))) {
                if (stateFlag == MovementState.Walk)
                    continue;
                CheckMovementFlag(stateFlag);
            }
        }

        private static void ResetKeyStates() {
            foreach (MovementState stateFlag in Enum.GetValues(typeof(MovementState))) {
                if ((CurrentState & stateFlag) == stateFlag) {
                    InputManager.KeyUp(movementKeyMappings[stateFlag]);
                    InputManager.KeyDown(movementKeyMappings[stateFlag]);
                }
            }
        }

        private static void CheckMovementFlag(MovementState stateFlag) {
            if ((CurrentState & stateFlag) != (wantedState & stateFlag)) {
                if ((wantedState & stateFlag) == stateFlag) {
                    CurrentState |= stateFlag;
                    if (stateFlag == MovementState.Forward)
                        SetAutorun(true);
                    else
                        InputManager.KeyDown(movementKeyMappings[stateFlag]);
                }
                else {
                    CurrentState &= ~stateFlag;
                    if (stateFlag == MovementState.Forward)
                        SetAutorun(false);
                    else
                        InputManager.KeyUp(movementKeyMappings[stateFlag]);
                }
            }
        }


        #region public interface
        /// <summary>
        /// Toggle AutoRun on/off
        /// </summary>
        /// <param name="enabled"></param>
        public static void SetAutorun(bool enabled) {
            UB.Core.Actions.SetAutorun(enabled);
        }

        /// <summary>
        /// Turn the character to a specific heading, this wont happen instantly.  If no text inputs have focus it
        /// uses keypresses, otherwise it uses ubhelper SetHeading which kills autorun (we use autorun as well if 
        /// text inputs have focus..)
        /// </summary>
        /// <param name="newHeading"></param>
        public static void TurnToHeading(double newHeading) {
            // when a text input has focus we have to use SetHeading which currently kills autorun and is lame...
            // TODO: this does not detect when vvs text inputs have focus.  it also sucks really bad and is broken?
            if (UB.Core.Actions.ChatState) {
                DisableMovements();

                UBHelper.Core.TurnToHeading((float)newHeading);
            }
            else {
                EnableMovements();
                var diff = Geometry.RelativeAngleOffset(UB.Core.Actions.Heading, newHeading);
                if (diff < 0) {
                    wantedState |= MovementState.TurnRight;
                    wantedState &= ~MovementState.TurnLeft;
                    if (Math.Abs(diff) > 10) {
                        wantedState |= MovementState.StrafeRight;
                        wantedState &= ~MovementState.StrafeLeft;
                    }
                    else {
                        StopStrafing();
                    }
                }
                else {
                    wantedState |= MovementState.TurnLeft;
                    wantedState &= ~MovementState.TurnRight;
                    if (Math.Abs(diff) > 10) {
                        wantedState |= MovementState.StrafeLeft;
                        wantedState &= ~MovementState.StrafeRight;
                    }
                    else {
                        StopStrafing();
                    }
                }
            }
        }

        /// <summary> 
        /// Move forwards until stop / backwards is called. 
        /// </summary>
        /// <param name="run">if false, character will walk</param>
        public static void Forward(bool run=true) {
            wantedState &= ~MovementState.Backward;
            wantedState |= MovementState.Forward;
            if (run)
                wantedState &= ~MovementState.Walk;
            else
                wantedState |= MovementState.Walk;

            EnableMovements();
        }

        /// <summary>
        /// StrafeLeft
        /// </summary>
        public static void StrafeLeft() {
            wantedState &= ~MovementState.StrafeRight;
            wantedState |= MovementState.StrafeLeft;
        }

        /// <summary>
        /// StrafeRight
        /// </summary>
        public static void StrafeRight() {
            wantedState &= ~MovementState.StrafeLeft;
            wantedState |= MovementState.StrafeRight;
        }

        /// <summary>
        /// StopStrafing
        /// </summary>
        public static void StopStrafing() {
            wantedState &= ~MovementState.StrafeRight;
            wantedState &= ~MovementState.StrafeLeft;
        }

        /// <summary>
        /// stop all movement
        /// </summary>
        public static void StopTurning() {
            wantedState &= ~MovementState.TurnRight;
            wantedState &= ~MovementState.TurnLeft;
        }

        /// <summary>
        /// stop all movement
        /// </summary>
        public static void Stop() {
            DisableMovements();
        }
        #endregion public interface
    }
}
