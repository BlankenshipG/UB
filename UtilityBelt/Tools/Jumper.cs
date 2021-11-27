using Decal.Adapter;
using System;
using Decal.Adapter.Wrappers;
using Decal.Filters;
using System.Text.RegularExpressions;
using VirindiViewService.Controls;
using UtilityBelt.Lib;
using System.ComponentModel;
using UtilityBelt.Lib.Settings;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib.Renderer;
using System.Drawing;
using Microsoft.DirectX;
using System.Collections.Generic;

namespace UtilityBelt.Tools {
    [Name("Jumper")]
    [Summary("Used to jump and face heading, with built-in VTank pausing.")]
    [FullDescription(@"
Jumper is used for well... Jumping and turning. These commands will turn off Vtank navigation while running and set back to previous state once complete
    ")]
    public class Jumper : ToolBase {
        private bool isTurning = false;
        private bool needToTurn = false;
        private bool needToJump = false;
        private bool addW = false;
        private bool addZ = false;
        private bool addX = false;
        private bool addC = false;
        private bool addShift = false;
        private int msToHoldDown;
        private double faceDirectionDouble;
        private double targetDirection;
        private DateTime lastThought = DateTime.MinValue;
        private DateTime turningSeconds = DateTime.MinValue;
        private DateTime navSettingTimer = DateTime.MinValue;
        private TimeSpan enableNavTimer;
        private bool waitingForJump = false;
        private int jumpTries = 0;
        private bool renderFrameSubscribed = false;
        private Sphere jumpTargetSphere = null;
        private List<Sphere> jumpSimulationSpheres = new List<Sphere>();
        private bool hasAirTurnHeading;
        private double wantedAirTurnHeading;

        #region Config
        [Summary("Pause Navigation while jumping")]
        public readonly Setting<bool> PauseNav = new Setting<bool>(true);

        [Summary("Think to yourself when the jump is complete")]
        public readonly Setting<bool> ThinkComplete = new Setting<bool>(false);

        [Summary("The to yourself when(if) the jump fails")]
        public readonly Setting<bool> ThinkFail = new Setting<bool>(false);

        [Summary("Jump attempts before it gives up")]
        public readonly Setting<int> Attempts = new Setting<int>(3);
        #endregion

        #region Commands

        #region /ub face
        [Summary("Face heading commands with built in VTank pausing and retries")]
        [Usage("/ub face <heading>")]
        [Example("/ub face 180", "Faces your character towards 180 degrees (south).")]
        [CommandPattern("face", @"^ *(?<Heading>[\.\d]+) *$")]
        public void DoFace(string command, Match args) {
            if (!double.TryParse(args.Groups["Heading"].Value, out targetDirection)) {
                LogError("Invalid jump heading: " + args.Groups["Heading"].Value);
                return;
            }
            isTurning = true;
            turningSeconds = DateTime.UtcNow;
            if (PauseNav)
                UBHelper.vTank.Decision_Lock(uTank2.ActionLockType.Navigation, TimeSpan.FromMilliseconds(15000));

            needToTurn = false;
            UBHelper.Core.TurnToHeading((float)targetDirection);
            LogDebug("Turning to " + targetDirection);
            if (!renderFrameSubscribed) {
                UB.Core.RenderFrame += Core_RenderFrame;
            }
        }
        #endregion

        #region /ub jump
        [Summary("Jump commands with built in VTank pausing and retries")]
        [Usage("/ub jump[swzxc] [heading] [holdtime]")]
        [Example("/ub jumpsw 180 500", "Face 180 degrees (south) and jump forward with 500/1000 power.")]
        [Example("/ub jumpsx 300", "Jump backward with 300/1000 power.")]
        [Example("/ub jump", "Taps jump.")]
        [CommandPattern("jump", @"^ *((?<faceDirection>[\.\d]+)\s+)?(?<msToHoldDown>\d+)? *$", true)]
        public void DoJump(string command, Match args) {
            if (needToJump || waitingForJump) {
                LogError("You are already jumping. try again later.");
                return;
            }

            //set jump duration in ms
            if (!string.IsNullOrEmpty(args.Groups["msToHoldDown"].Value)) {
                if (!int.TryParse(args.Groups["msToHoldDown"].Value, out msToHoldDown)) return;
                if (msToHoldDown < 0 || msToHoldDown > 1000) {  //check jump held for 0-1000 ms 
                    LogError("holdtime should be a number between 0 and 1000");
                    return;
                }
            } else { msToHoldDown = 0; }
            if (!string.IsNullOrEmpty(args.Groups["faceDirection"].Value)) {
                if (!double.TryParse(args.Groups["faceDirection"].Value, out faceDirectionDouble)) return;
                if (faceDirectionDouble < 0 || faceDirectionDouble > 359) {
                    LogError("direction should be a number between 0 and 359");
                    return;
                }
                needToTurn = true;
                targetDirection = faceDirectionDouble;
            }
            else {
                needToTurn = false;
                targetDirection = CoreManager.Current.Actions.Heading;
            }

            //set jump direction
            if (command.Contains("w")) addW = true;
            if (command.Contains("z")) addZ = true;
            if (command.Contains("x")) addX = true;
            if (command.Contains("c")) addC = true;
            if (command.Contains("s")) addShift = true;

            if (PauseNav) {
                UBHelper.vTank.Decision_Lock(uTank2.ActionLockType.Navigation, TimeSpan.FromMilliseconds(20000));
                UBHelper.vTank.Decision_Lock(uTank2.ActionLockType.CorpseOpenAttempt, TimeSpan.FromMilliseconds(20000));
            }
            needToJump = true;
            //start turning
            isTurning = needToTurn;
            if (needToTurn) {
                turningSeconds = DateTime.UtcNow;
                needToTurn = false;
                UBHelper.Core.TurnToHeading((float)targetDirection);
            }
            if (!renderFrameSubscribed) {
                UB.Core.RenderFrame += Core_RenderFrame;
            }
        }
        #endregion

        #region /ub testjump
        [Summary("Do a test jump and attempt to jump to the point set with /ub testjump set")]
        [Usage("/ub testjump [set|clear]")]
        [Example("/ub testjump set", "Sets the current jump target")]
        [Example("/ub testjump clear", "Clears the current jump target")]
        [Example("/ub testjump", "Attempts to jump to the current jump target")]
        [CommandPattern("testjump", @"^ *(?<cmd>(set|clear))? *$", true)]
        public void Dotestjump(string command, Match args) {
            if (string.IsNullOrEmpty(args.Groups["cmd"].Value)) {
                if (jumpTargetSphere == null) {
                    Logger.Error($"No jump target set! set one with /ub testjump set ({(int)UB.Core.Actions.PhysicsObject(UB.Core.CharacterFilter.Id):X8})");
                    return;
                }

                if (Coordinates.Me.DistanceTo(jumpTargetSphere.Coordinates) < 1) {
                    Logger.Error("Jump distance too short!");
                    return;
                }

                float speed = Character.GetBaseSpeed();
                var heading = (float)Coordinates.Me.HeadingTo(jumpTargetSphere.Coordinates);
                float time = 0;
                Vector3 wantedVelocity;

                var simulate = command.EndsWith("s");
                bool foundSolution = false;

                for (var i = 0; i < jumpSimulationSpheres.Count; i++)
                    UB.Renderer.RemovePrimitive(jumpSimulationSpheres[i]);
                jumpSimulationSpheres.Clear();

                Logger.WriteToChat($"Speeds: WalkSide: {speed * 0.82f},   WalkBack: {speed * 1.05f},   WalkFront: {speed * 1.25f},   RunFront: {speed * 4.0f}");

                //try to solve with walking forward jump
                if (SolveBallisticArc(Coordinates.Me.World, speed * 1.25f, jumpTargetSphere.Coordinates.World, out wantedVelocity, out time)) {
                    var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                    if (power <= 1) {
                        foundSolution = true;
                        jumpSimulationSpheres.AddRange(GetJumpSphereSimulation(Coordinates.Me, heading, speed * 1.25f, wantedVelocity, time, Color.FromArgb(160, Color.Green)));
                        Logger.WriteToChat($"solve_ballistic_arc: walking time:{time:N2}  speed:{speed * 1.25f:N2} power:{power:N2}");
                        if (!simulate) {
                            UBHelper.Jumper.Jump(heading, power, true, true, false, false, false);
                            return;
                        }
                    }
                }

                //try to solve with walking sidestep jump
                if (SolveBallisticArc(Coordinates.Me.World, speed * 0.82f, jumpTargetSphere.Coordinates.World, out wantedVelocity, out time)) {
                    var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                    if (power <= 1) {
                        foundSolution = true;
                        jumpSimulationSpheres.AddRange(GetJumpSphereSimulation(Coordinates.Me, heading, speed * 0.82f, wantedVelocity, time, Color.FromArgb(160, Color.Purple)));
                        Logger.WriteToChat($"solve_ballistic_arc: back walking time:{time:N2}  speed:{speed * 1.1f:N2} power:{power:N2}");
                        if (!simulate) {
                            UBHelper.Jumper.Jump(heading + 90f, power, true, false, false, true, false);
                            return;
                        }
                    }
                }

                //try to solve with walking backwards jump
                if (SolveBallisticArc(Coordinates.Me.World, speed * 1.05f, jumpTargetSphere.Coordinates.World, out wantedVelocity, out time)) {
                    var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                    if (power <= 1) {
                        foundSolution = true;
                        jumpSimulationSpheres.AddRange(GetJumpSphereSimulation(Coordinates.Me, heading, speed * 1.05f, wantedVelocity, time, Color.FromArgb(160, Color.Orange)));
                        Logger.WriteToChat($"solve_ballistic_arc: back walking time:{time:N2}  speed:{speed:N2} power:{power:N2}");
                        if (!simulate) {
                            UBHelper.Jumper.Jump(heading - 180f, power, true, false, true, false, false);
                            return;
                        }
                    }
                }

                // try to solve with full speed forward jump
                if (SolveBallisticArc(Coordinates.Me.World, speed * 4.0f, jumpTargetSphere.Coordinates.World, out wantedVelocity, out time)) {
                    var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                    jumpSimulationSpheres.AddRange(GetJumpSphereSimulation(Coordinates.Me, heading, speed * 4.0f, wantedVelocity, time, Color.FromArgb(160, Color.Blue)));
                    if (power <= 1) {
                        foundSolution = true;
                        Logger.WriteToChat($"solve_ballistic_arc: running time:{time:N2}  speed:{speed * 4.0f:N2} power:{power:N2}");
                        if (!simulate) {
                            UBHelper.Jumper.Jump(heading, power, false, true, false, false, false);
                            return;
                        }
                    }
                }

                if (!foundSolution)
                    Logger.WriteToChat("solve_ballistic_arc failed");
            }
            else if (args.Groups["cmd"].Value == "set") {
                if (jumpTargetSphere != null) {
                    UB.Renderer.RemovePrimitive(jumpTargetSphere);
                    jumpTargetSphere = null;
                    for (var i = 0; i < jumpSimulationSpheres.Count; i++)
                        UB.Renderer.RemovePrimitive(jumpSimulationSpheres[i]);
                    jumpSimulationSpheres.Clear();
                }
                jumpTargetSphere = UB.Renderer.CreateSphere(0.25f, Color.FromArgb(100, Color.Blue), Coordinates.Me);
            }
            else if (args.Groups["cmd"].Value == "clear") {
                if (jumpTargetSphere != null) {
                    UB.Renderer.RemovePrimitive(jumpTargetSphere);
                    jumpTargetSphere = null;
                    for (var i = 0; i < jumpSimulationSpheres.Count; i++)
                        UB.Renderer.RemovePrimitive(jumpSimulationSpheres[i]);
                    jumpSimulationSpheres.Clear();
                }
            }
        }

        private List<Sphere> GetJumpSphereSimulation(Coordinates start, float heading, float speed, Vector3 wantedVelocity, float time, Color color) {
            var stepCount = speed > 5 ? (int)Math.Floor(time / 0.04f) : (int)Math.Floor(time / 0.075f);
            var currentVelocity = new Vector3(wantedVelocity.X, wantedVelocity.Y, wantedVelocity.Z);
            var acceleration = new Vector3(0, 0, -9.8000002f);
            var spheres = new List<Sphere>();
            for (var s = 0; s < stepCount; s++) {
                float quantum = time / (float)stepCount * (float)s;
                var movement = acceleration * 0.5f * quantum * quantum + currentVelocity * quantum;
                var currentPos = new Coordinates();
                currentPos.EW = start.EW + ((movement.X / 24f)) / 10f;
                currentPos.NS = start.NS + ((movement.Y / 24f)) / 10f;
                currentPos.Z = start.Z + movement.Z;
                spheres.Add(UB.Renderer.CreateSphere(0.1f, color, currentPos));
            }
            //Logger.WriteToChat($"Drew {stepCount} simulation spheres in time: {time}");
            return spheres;
        }
        #endregion
        #endregion

        public Jumper(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();
            UB.Core.RenderFrame += Core_RenderFrame1;
        }

        public bool DoTargetJump(Coordinates end) {
            float speed = Character.GetBaseSpeed();
            var heading = (float)Coordinates.Me.HeadingTo(end);
            float time = 0;
            Vector3 wantedVelocity;

            // try to solve with full speed forward jump
            if (SolveBallisticArc(Coordinates.Me.World, speed * 4.0f, end.World, out wantedVelocity, out time)) {
                var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                if (power <= 1) {
                    //UBHelper.Jumper.Jump(heading, power, false, true, false, false, false);
                    Util.Decal_DispatchOnChatCommand($"/ub jumpw {heading} {power * 1000.0:N0}");
                    return true;
                }
            }

            //try to solve with walking sidestep jump
            if (SolveBallisticArc(Coordinates.Me.World, speed * 0.82f, end.World, out wantedVelocity, out time)) {
                var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                if (power <= 1) {
                    //UBHelper.Jumper.Jump(heading + 90f, power, true, false, false, true, false);
                    Util.Decal_DispatchOnChatCommand($"/ub jumpsz {(heading + 90f > 360f ? heading + 90f - 360f : heading + 90f)} {power * 1000.0:N0}");
                    return true;
                }
            }

            //try to solve with walking backwards jump 
            if (SolveBallisticArc(Coordinates.Me.World, speed * 1.05f, end.World, out wantedVelocity, out time)) {
                var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                if (power <= 1) {
                    //UBHelper.Jumper.Jump(heading - 180f, power, true, false, true, false, false);
                    Util.Decal_DispatchOnChatCommand($"/ub jumpsx {(heading - 180f < 0 ? heading + 360f - 180f : heading - 180f)} {power * 1000.0:N0}");
                    return true;
                }
            }

            //try to solve with walking forward jump 
            if (SolveBallisticArc(Coordinates.Me.World, speed * 1.23f, end.World, out wantedVelocity, out time)) {
                var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                if (power <= 1) {
                    //UBHelper.Jumper.Jump(heading, power, true, true, false, false, false);
                    Util.Decal_DispatchOnChatCommand($"/ub jumpsw {heading} {power*1000.0:N0}");
                    return true;
                }
            }

            return false;
        }

        public bool GetJumpSpheres(Coordinates start, Coordinates end, out List<Sphere> spheres) {
            float speed = Character.GetBaseSpeed();
            float time = 0;
            Vector3 wantedVelocity;
            spheres = new List<Sphere>();
            var heading = (float)start.HeadingTo(end);

            //try to solve with walking forward jump
            if (SolveBallisticArc(start.World, speed * 1.25f, end.World, out wantedVelocity, out time)) {
                var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                if (power <= 1) {
                    spheres = GetJumpSphereSimulation(start, heading, speed * 1.25f, wantedVelocity, time, Color.FromArgb(160, Color.Green));
                    return true;
                }
            }

            // try to solve with walking sidestep jump 
            if (SolveBallisticArc(start.World, speed * 0.82f, end.World, out wantedVelocity, out time)) {
                var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                if (power <= 1) {
                    spheres = GetJumpSphereSimulation(start, heading + 90, speed * 0.82f, wantedVelocity, time, Color.FromArgb(160, Color.Purple));
                    return true;
                }
            }

            // try to solve with walking backwards jump 
            if (SolveBallisticArc(start.World, speed * 1.05f, end.World, out wantedVelocity, out time)) {
                var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                if (power <= 1) {
                    spheres = GetJumpSphereSimulation(start, heading, speed * 1.05f, wantedVelocity, time, Color.FromArgb(160, Color.Orange));
                    return true;
                }
            }

            // try to solve with full speed forward jump 
            if (SolveBallisticArc(start.World, speed * 4.0f, end.World, out wantedVelocity, out time)) {
                var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                if (power <= 1) {
                    spheres = GetJumpSphereSimulation(start, heading, speed * 4.0f, wantedVelocity, time, Color.FromArgb(160, Color.Blue));
                    return true;
                }
            }

            return false;
        }

        private void Core_RenderFrame1(object sender, EventArgs e) {
            try {
                /*
                if (jumpTargetSphere == null)
                    return;
                float speed = Character.GetBaseSpeed();
                float time = 0;
                Vector3 wantedVelocity;
                var heading = (float)Coordinates.Me.HeadingTo(jumpTargetSphere.Coordinates);
                for (var i = 0; i < jumpSimulationSpheres.Count; i++)
                    UB.Renderer.RemovePrimitive(jumpSimulationSpheres[i]);
                jumpSimulationSpheres.Clear();

                if (Coordinates.Me.DistanceTo(jumpTargetSphere.Coordinates) < 1) {
                    jumpTargetSphere.SetColor(Color.Red);
                    return;
                }

                bool didFindJump = false;

                //Logger.WriteToChat($"WalkSpeed: {speed * 1.25f:N3}   RunSpeed: {speed * 4.0f:N3}  BackWalkSpeed: {speed * 1.25f * 6.4999998e-1f}");

                // try to solve with walking sidestep jump
                if (SolveBallisticArc(Coordinates.Me.World, speed * 0.82f, jumpTargetSphere.Coordinates.World, out wantedVelocity, out time)) {
                    var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                    if (power <= 1) {
                        if (!didFindJump)
                            jumpTargetSphere.SetColor(Color.Purple);
                        didFindJump = true;
                        DoJumpSphereSimulation(heading + 90, speed * 0.82f, wantedVelocity, time, Color.FromArgb(160, Color.Purple));
                    }
                }

                // try to solve with walking backwards jump
                if (SolveBallisticArc(Coordinates.Me.World, speed * 1.05f, jumpTargetSphere.Coordinates.World, out wantedVelocity, out time)) {
                    var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                    if (power <= 1) {
                        if (!didFindJump)
                            jumpTargetSphere.SetColor(Color.Orange);
                        didFindJump = true;
                        DoJumpSphereSimulation(heading, speed * 1.05f, wantedVelocity, time, Color.FromArgb(160, Color.Orange));
                    }
                }

                //try to solve with walking forward jump
                if (SolveBallisticArc(Coordinates.Me.World, speed * 1.25f, jumpTargetSphere.Coordinates.World, out wantedVelocity, out time)) {
                    var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                    if (power <= 1) {
                        if (!didFindJump)
                            jumpTargetSphere.SetColor(Color.Green);
                        DoJumpSphereSimulation(heading, speed * 1.25f, wantedVelocity, time, Color.FromArgb(160, Color.Green));
                        didFindJump = true;
                    }
                }

                // try to solve with full speed forward jump
                if (SolveBallisticArc(Coordinates.Me.World, speed * 4.0f, jumpTargetSphere.Coordinates.World, out wantedVelocity, out time)) {
                    var power = (float)Character.GetJumpPowerFromTargetVelocity(wantedVelocity);
                    if (power > 1)
                        jumpTargetSphere.SetColor(Color.Red);
                    else {
                        if (!didFindJump)
                            jumpTargetSphere.SetColor(Color.Blue);
                        didFindJump = true;
                        DoJumpSphereSimulation(heading, speed * 4.0f, wantedVelocity, time, Color.FromArgb(160, Color.Blue));
                    }
                }
                */
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void Core_RenderFrame(object sender, EventArgs e) {
            try {
                if (isTurning && DateTime.UtcNow - lastThought >= TimeSpan.FromMilliseconds(100)) {
                    lastThought = DateTime.UtcNow;
                    if (Math.Abs(targetDirection - CoreManager.Current.Actions.Heading) < 1) {
                        if (ThinkComplete && !needToJump)
                            Util.Think("Turning Success");
                        isTurning = false;
                        if (!needToJump) {
                            UBHelper.vTank.Decision_UnLock(uTank2.ActionLockType.Navigation);
                            UBHelper.vTank.Decision_UnLock(uTank2.ActionLockType.CorpseOpenAttempt);
                        }
                    }
                    else UBHelper.Core.TurnToHeading((float)targetDirection); // giv'er!
                }

                //abort turning if takes longer than 15 seconds
                if (isTurning && DateTime.UtcNow - turningSeconds >= TimeSpan.FromSeconds(5)) {
                    isTurning = needToJump = false;
                    Util.ThinkOrWrite("Turning failed", ThinkFail);
                    UBHelper.vTank.Decision_UnLock(uTank2.ActionLockType.Navigation);
                    UBHelper.vTank.Decision_UnLock(uTank2.ActionLockType.CorpseOpenAttempt);
                }
                //Do the jump thing
                if (needToJump && !isTurning) {
                    needToJump = false;
                    enableNavTimer = TimeSpan.FromMilliseconds(msToHoldDown + 5000);
                    UBHelper.Jumper.JumpComplete += Jumper_JumpComplete;
                    UBHelper.Jumper.JumpStarted += Jumper_JumpStarted; 
                    UBHelper.Jumper.Jump((float)targetDirection, ((float)msToHoldDown / 1000), addShift, addW, addX, addZ, addC);
                    waitingForJump = true;

                    navSettingTimer = DateTime.UtcNow;
                }
                //Set vtank nav setting back to original state after jump/turn complete
                if (waitingForJump && DateTime.UtcNow - navSettingTimer >= enableNavTimer) {
                    jumpTries++;
                    if (jumpTries < Attempts) {
                        navSettingTimer = DateTime.UtcNow;
                        //I don't know if this can even still fail.....
                        Logger.Debug("Timeout waiting for jump, trying again...");
                        if (PauseNav)
                            UBHelper.vTank.Decision_Lock(uTank2.ActionLockType.Navigation, TimeSpan.FromMilliseconds(15000));
                        UBHelper.Jumper.Jump((float)targetDirection, ((float)msToHoldDown / 1000), addShift, addW, addX, addZ, addC);
                    }
                    else {
                        Util.ThinkOrWrite("You have failed to jump too many times.", ThinkFail);
                        UBHelper.Jumper.JumpCancel();
                        UBHelper.vTank.Decision_UnLock(uTank2.ActionLockType.Navigation);
                        UBHelper.vTank.Decision_UnLock(uTank2.ActionLockType.CorpseOpenAttempt);
                        waitingForJump = false;
                        if (renderFrameSubscribed) {
                            UB.Core.RenderFrame -= Core_RenderFrame;
                        }
                        //clear settings
                        addShift = addW = addZ = addX = addC = false;
                        jumpTries = 0;
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Jumper_JumpStarted() {
            UBHelper.Jumper.JumpStarted -= Jumper_JumpStarted;
            Logger.WriteToChat($"Left the ground");
            if (hasAirTurnHeading) {
                hasAirTurnHeading = false;
                UB.Core.Actions.Heading = wantedAirTurnHeading;
            }
        }

        private void Jumper_JumpComplete() {
            try {
                UBHelper.Jumper.JumpComplete -= Jumper_JumpComplete;
                if (renderFrameSubscribed) {
                    UB.Core.RenderFrame -= Core_RenderFrame;
                }
                if (ThinkComplete)
                    Util.Think("Jumper Success");
                UBHelper.vTank.Decision_UnLock(uTank2.ActionLockType.Navigation);
                UBHelper.vTank.Decision_UnLock(uTank2.ActionLockType.CorpseOpenAttempt);
                waitingForJump = false;
                //clear settings
                addShift = addW = addZ = addX = addC = false;
                jumpTries = 0;
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        // from ace / https://www.forrestthewoods.com/blog/solving_ballistic_trajectories/
        /// <summary>
        /// Solve for a firing arc with a fixed gravity. Method was adapted for use by ACE by gmriggs from the original
        /// </summary>
        /// <param name="projectilePosition"></param>
        /// <param name="lateralSpeed"></param>
        /// <param name="targetPosition"></param>
        /// <param name="velocityVector"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static bool SolveBallisticArc(Vector3 projectilePosition, float lateralSpeed, Vector3 targetPosition, out Vector3 velocityVector, out float time) {
            // Handling these cases is up to your project's coding standards
            //Debug.Assert(projectilePosition != targetPosition && lateralSpeed > 0, "fts.solve_ballistic_arc called with invalid data");
            velocityVector = new Vector3(0, 0, 0);
            time = float.NaN;

            if (projectilePosition == targetPosition || lateralSpeed <= 0)
                return false;

            Vector3 diff = targetPosition - projectilePosition;
            Vector3 diffXY = new Vector3(diff.X, diff.Y, 0f);
            float lateralDist = diffXY.Length();

            if (lateralDist == 0)
                return false;

            time = lateralDist / lateralSpeed;

            velocityVector = Vector3.Normalize(diffXY) * lateralSpeed;

            // System of equations. Hit max_height at t=.5*time. Hit target at t=time.
            //
            // peak = z0 + vertical_speed*halfTime + .5*gravity*halfTime^2
            // end = z0 + vertical_speed*time + .5*gravity*time^s
            // Wolfram Alpha: solve b = a + .5*v*t + .5*g*(.5*t)^2, c = a + vt + .5*g*t^2 for g, v
            float a = projectilePosition.Z; // initial
            float c = targetPosition.Z;     // final

            // Gravity value pulled from ACE property
            var g = -9.8000002f;
            var b = (4 * a + 4 * c - g * time * time) / 8;

            velocityVector.Z = (2 * a - 2 * c + g * time * time) / (time * 2) * -1;

            return true;
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    UB.Core.RenderFrame -= Core_RenderFrame1;
                    UBHelper.Jumper.JumpStarted -= Jumper_JumpStarted;
                    UBHelper.Jumper.JumpComplete -= Jumper_JumpComplete;
                    UBHelper.Jumper.JumpCancel();
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}
