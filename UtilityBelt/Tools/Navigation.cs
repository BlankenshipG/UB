using Microsoft.DirectX;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBLoader.Lib.Settings;
using UBNetworking.Lib;
using UBNetworking.Messages;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Dungeon;
using UtilityBelt.Lib.Nav;
using UtilityBelt.Lib.Nav.Waypoints;
using UtilityBelt.Lib.Renderer;

namespace UtilityBelt.Tools {
    [Name("Navigation")]
    [Summary("Used to navigate around the world of Dereth.")]
    [FullDescription(@"Used to navigate around the world of Dereth.")]
    public class Navigation : ToolBase {
        public event EventHandler OnRouteChanged;
        public event EventHandler OnWaypointChanged;
        public event EventHandler OnLandblockChanged;

        private List<Sphere> navSpheres = new List<Sphere>();
        private List<Polygon> physicsPolys = new List<Polygon>();

        #region Config
        [Summary("Replace VTank Navigation with UB")]
        public readonly CharacterState<bool> Enabled = new CharacterState<bool>(false);

        [Summary("When following a target, attempt to mimic their movements instead of running in a straight line to them")]
        public readonly Setting<bool> FollowAroundCorners = new Setting<bool>(true);

        [Summary("The minimum distance between points when building a follow target route")]
        public readonly Setting<double> FollowTargetMinDistanceBetweenPoints = new Setting<double>(1);

        [Summary("The distance to attempt to stay at while following a target.")]
        public readonly Setting<double> FollowTargetDistance = new Setting<double>(1.5);

        [Summary("The distance to attempt to get within for each waypoint")]
        public readonly Setting<double> WaypointMaxRange = new Setting<double>(1.5);

        [Summary("The maximum angle offset before correcting heading.")]
        public readonly Setting<int> MaxHeadingOffsetAngle = new Setting<int>(3);

        [Summary("The maximum angle offset before stopping movement to correct heading.")]
        public readonly Setting<int> MaxHeadingOffsetStopAngle = new Setting<int>(90);

        [Summary("The minimum amount of time (ms) between actions.")]
        public readonly Setting<int> MinActionTime = new Setting<int>(30);

        [Summary("The distance at which doors are considered for opening")] 
        public readonly Setting<double> DoorOpenRange = new Setting<double>(2);
        #endregion

        #region commands
        #region /ub navto
        [Summary("navto")]
        [Usage("/ub navto [selected]")]
        [CommandPattern("navto", @"^\s*(?<cmd>(selected))$\s*")]
        public void DoNavTo(string _, Match args) {
            if (args.Groups["cmd"].Value == "selected") {
                var selectedId = UB.Core.Actions.CurrentSelection;
                if (selectedId == 0 || !UB.Core.Actions.IsValidObject(selectedId)) {
                    Logger.Error($"Invalid or no object selected");
                    return;
                }

                var myPos = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
                var endPos = PhysicsObject.GetPosition(selectedId);
                UB.Networking.SendObject(new NavPathRequest() {
                    StartX = myPos.X,
                    StartY = myPos.Y,
                    StartZ = myPos.Z,
                    StartLandblock = (uint)(UB.Core.Actions.Landcell >> 16 << 16),
                    EndX = endPos.X,
                    EndY = endPos.Y,
                    EndZ = endPos.Z,
                    EndLandblock = (uint)(UB.Core.Actions.Landcell >> 16 << 16)
                }, new MessageHeader() {
                    Flags = MessageHeaderFlags.MessageToServer
                });
            }
        }
        #endregion
        #region /ub testpath
        [Summary("testpath")]
        [Usage("/ub testpath 0x016C01BD [54.957951 -35.005699 0.005000]")]
        [CommandPattern("testpath", @"^.*0x(?<lb>[0-9a-f]{8}) \[(?<x>\-?\d+\.?\d+?)\s+(?<y>\-?\d+\.?\d+?)\s+(?<z>\-?\d+\.?\d+?)\].*$")]
        public void DoPathfinding(string _, Match args) { 
            // bm3 jump uzzl:e    0x5F4B05A9 [76.660347 -72.553085 -5.994000]     
            // Your location is: 0x016C01BD [54.957951 -35.005699 0.005000]      
            // Your location is: 0x016C02BD [110.430420 -10.751141 6.006000] 0.685662 0.000000 0.000000 0.727920  
            uint end_lb = uint.Parse(args.Groups["lb"].Value, System.Globalization.NumberStyles.HexNumber) >> 16 << 16;
            float end_x = float.Parse(args.Groups["x"].Value);
            float end_y = float.Parse(args.Groups["y"].Value);
            float end_z = float.Parse(args.Groups["z"].Value);
            var myPos = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
            Logger.WriteToChat($"Sending NavPathRequest: {end_lb:X8} {end_x}, {end_y}, {end_z} (me: {Coordinates.Me.LandBlock:X8})");
            UB.Networking.SendObject(new NavPathRequest() {
                StartX = myPos.X,
                StartY = myPos.Y,
                StartZ = myPos.Z,
                StartLandblock = (uint)(UB.Core.Actions.Landcell >> 16 << 16),
                EndX = end_x,
                EndY = end_y,
                EndZ = end_z,
                EndLandblock = end_lb
            }, new MessageHeader() {
                Flags = MessageHeaderFlags.MessageToServer 
            });
        }
        #endregion
        #endregion commands

        public BaseNavRoute CurrentRoute { get; private set; } = null;
        private DateTime lastAction = DateTime.MinValue;
        private bool isRunning = false;
        private bool waitingForNavMesh = false;

        private uint _landblock = 0;
        private int openDoorId;
        private DateTime lastDoorAction = DateTime.UtcNow;

        private Primitive leftRay = new Primitive();
        private Primitive rightRay = new Primitive();
        public bool touchingLeft;
        public bool touchingRight;
        private Primitive leftFrontRay = new Primitive();
        private Primitive rightFrontRay = new Primitive();
        public bool touchingFrontLeft;
        public bool touchingFrontRight;

        public uint Landblock {
            get {
                return _landblock;
            }
            set {
                if (value == _landblock)
                    return;
                _landblock = value;
                OnLandblockChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public Navigation(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();
            Enabled.Changed += Enabled_Changed;
            if (UB.Core.CharacterFilter.LoginStatus <= 2) {
                UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
            }
            else {
                UB.Networking.RunOnGameThread(() => {
                    Start();
                });
            }
        }

        private void Enabled_Changed(object sender, SettingChangedEventArgs e) {
            if (Enabled)
                Start();
            else
                Stop();
        }

        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            try {
                Start();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Start() {
            if (!Enabled)
                return;
            var len = 1.3f;
            var len2 = 1.3f;
            leftRay.AddLine(new Vector3(-0.35f, 0, 0), new Vector3(-len, 0, 0));
            rightRay.AddLine(new Vector3(0.35f, 0, 0), new Vector3(len, 0, 0));
            leftRay.Coordinates = Coordinates.Me; 
            rightRay.Coordinates = Coordinates.Me;
            leftRay.SetColor(Color.Magenta);
            rightRay.SetColor(Color.Magenta);

            leftFrontRay.AddLine(new Vector3(-0.15f, 0, 0.15f), new Vector3(-len2 * 0.75f, 0, len2));
            rightFrontRay.AddLine(new Vector3(0.15f, 0, 0.15f), new Vector3(len2 * 0.75f, 0, len2));
            leftFrontRay.Coordinates = Coordinates.Me;
            rightFrontRay.Coordinates = Coordinates.Me;
            leftFrontRay.SetColor(Color.Magenta);
            rightFrontRay.SetColor(Color.Magenta);

            UB.Renderer.AddPrimitive(leftRay);
            UB.Renderer.AddPrimitive(rightRay);
            UB.Renderer.AddPrimitive(leftFrontRay);
            UB.Renderer.AddPrimitive(rightFrontRay);

            OnLandblockChanged += Navigation_OnLandblockChanged;
            UB.Networking.AddMessageHandler<NavMeshGenRequest>(Handle_NavMeshGenRequestResponse);
            UB.Networking.AddMessageHandler<NavMeshGenResponse>(Handle_NavMeshGenResponse);
            UB.Networking.AddMessageHandler<NavPathResult>(Handle_NavPathResult); 
            UB.Core.RenderFrame += Core_RenderFrame;
            isRunning = true;
        }

        private void Handle_NavMeshGenResponse(MessageHeader header, NavMeshGenResponse res) {
            try {
                Logger.WriteToChat($"Got Handle_NavMeshGenResponse pp: {res.PhysicsPolygons.Count} v: {res.Vertices.Count}");
                return;
                foreach (var pp in physicsPolys) {
                    UB.Renderer.RemovePrimitive(pp);
                }
                physicsPolys.Clear();

                foreach (var poly in res.PhysicsPolygons) {
                    var vertices = new List<Vector3>();
                    foreach (var i in poly) {
                        vertices.Add(new Vector3() {
                            X = res.Vertices[i - 1].X,
                            Y = res.Vertices[i - 1].Y,
                            Z = res.Vertices[i - 1].Z,
                        });
                    }
                    if (vertices.Count > 0) {
                        var pp = new Polygon(vertices, Color.FromArgb(50, Color.Magenta), Coordinates.FromLocalPosition(res.Landblock, 0, 0, 0)) {
                            TransformByNormalAmount = 0.001f
                        };
                        UB.Renderer.AddPrimitive(pp);
                        physicsPolys.Add(pp);
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); } 
        }

        private void Handle_NavPathResult(MessageHeader header, NavPathResult res) {
            var route = new OnceNavRoute();
            int jumpCount = 0;
            for (var i = 0; i < res.Waypoints.Count; i++) {
                if (i == 0)
                    continue;
                var waypoint = res.Waypoints[i];
                if ((waypoint.Flags & WaypointFlags.JUMP) != 0 && i + 1 < res.Waypoints.Count) {
                    route.Waypoints.Add(new JumpWaypoint() {
                        StartCoords = Coordinates.FromLocalPosition(waypoint.Landblock, waypoint.X, waypoint.Y, waypoint.Z),
                        Destination = Coordinates.FromLocalPosition(res.Waypoints[i + 1].Landblock, res.Waypoints[i + 1].X, res.Waypoints[i + 1].Y, res.Waypoints[i + 1].Z)
                    });
                    Logger.WriteToChat($"JumpWaypoint:  {waypoint.Landblock:X8} {waypoint.X:N4}, {waypoint.Y:N4}, {waypoint.Z:N4} ");
                    jumpCount++;
                    i++;
                }
                else { 
                    route.Waypoints.Add(new RunWaypoint() {
                        Destination = Coordinates.FromLocalPosition(waypoint.Landblock, waypoint.X, waypoint.Y, waypoint.Z),
                        StopWhenFinished = i == res.Waypoints.Count - 1 ? true : false,
                        WaypointMaxRange = 1.5
                    });
                    Logger.WriteToChat($"RunWaypoint: {waypoint.Landblock:X8} {waypoint.X:N4}, {waypoint.Y:N4}, {waypoint.Z:N4}");
                }
            }
            Logger.WriteToChat($"Got NavPathResult Response: WaypointCount: {(res.Waypoints.Count)} JumpCount: {jumpCount}");
            SetRoute(route);
        }

        private void Handle_NavMeshGenRequestResponse(MessageHeader header, NavMeshGenRequest req) {
            waitingForNavMesh = false;
            Logger.WriteToChat($"Got NavMeshGenRequest Response for: {req.Landblock:X8} {header.TargetClientId} {header.SendingClientId}");
        }

        private void Navigation_OnLandblockChanged(object sender, EventArgs e) {
            var landblock = (uint)UB.Core.Actions.Landcell >> 16 << 16;
            waitingForNavMesh = true;
            var dataDir = Path.Combine(Util.GetPluginDirectory(), "data");

            UB.Networking.SendObject(new NavMeshGenRequest(landblock, dataDir), new MessageHeader() {
                Flags = MessageHeaderFlags.MessageToServer
            });

            Logger.WriteToChat($"Sent navmesh gen request for: {landblock:X8}");
        }

        private void Stop() {
            if (!isRunning)
                return;
            UB.Core.RenderFrame -= Core_RenderFrame;
            OnLandblockChanged -= Navigation_OnLandblockChanged;
            UB.Networking.RemoveMessageHandler<NavMeshGenRequest>(Handle_NavMeshGenRequestResponse);
            UB.Networking.RemoveMessageHandler<NavMeshGenResponse>(Handle_NavMeshGenResponse);
            UB.Networking.RemoveMessageHandler<NavPathResult>(Handle_NavPathResult);
            isRunning = false;
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                leftRay.Coordinates = Coordinates.Me;
                rightRay.Coordinates = Coordinates.Me;
                leftRay.Coordinates.Z += 0.15;
                rightRay.Coordinates.Z += 0.15;
                leftRay.RotateZ = UB.Core.Actions.HeadingRadians;
                rightRay.RotateZ = UB.Core.Actions.HeadingRadians;

                leftFrontRay.Coordinates = Coordinates.Me;
                rightFrontRay.Coordinates = Coordinates.Me;
                leftFrontRay.Coordinates.Z += 0.15;
                rightFrontRay.Coordinates.Z += 0.15;
                leftFrontRay.RotateZ = UB.Core.Actions.HeadingRadians;
                rightFrontRay.RotateZ = UB.Core.Actions.HeadingRadians;

                var r = Matrix.Identity;
                r.RotateYawPitchRoll((float)leftRay.RotateZ, (float)leftRay.RotateX, (float)leftRay.RotateY);
                var lo = new Vector3(leftRay.LinePointList[0].X, leftRay.LinePointList[0].Y, leftRay.LinePointList[0].Z);
                var le = new Vector3(leftRay.LinePointList[1].X, leftRay.LinePointList[1].Y, leftRay.LinePointList[1].Z);
                lo.TransformCoordinate(r * leftRay.World);
                le.TransformCoordinate(r * leftRay.World);

                r = Matrix.Identity;
                r.RotateYawPitchRoll((float)rightRay.RotateZ, (float)rightRay.RotateX, (float)rightRay.RotateY);
                var ro = new Vector3(rightRay.LinePointList[0].X, rightRay.LinePointList[0].Y, rightRay.LinePointList[0].Z);
                var re = new Vector3(rightRay.LinePointList[1].X, rightRay.LinePointList[1].Y, rightRay.LinePointList[1].Z);
                ro.TransformCoordinate(r * rightRay.World);
                re.TransformCoordinate(r * leftRay.World);

                r = Matrix.Identity;
                r.RotateYawPitchRoll((float)leftFrontRay.RotateZ, (float)leftFrontRay.RotateX, (float)leftFrontRay.RotateY);
                var lfo = new Vector3(leftFrontRay.LinePointList[0].X, leftFrontRay.LinePointList[0].Y, leftFrontRay.LinePointList[0].Z);
                var lfe = new Vector3(leftFrontRay.LinePointList[1].X, leftFrontRay.LinePointList[1].Y, leftFrontRay.LinePointList[1].Z);
                lfo.TransformCoordinate(r * leftFrontRay.World);
                lfe.TransformCoordinate(r * leftFrontRay.World);

                r = Matrix.Identity;
                r.RotateYawPitchRoll((float)rightFrontRay.RotateZ, (float)rightFrontRay.RotateX, (float)rightFrontRay.RotateY);
                var rfo = new Vector3(rightFrontRay.LinePointList[0].X, rightFrontRay.LinePointList[0].Y, rightFrontRay.LinePointList[0].Z);
                var rfe = new Vector3(rightFrontRay.LinePointList[1].X, rightFrontRay.LinePointList[1].Y, rightFrontRay.LinePointList[1].Z);
                rfo.TransformCoordinate(r * rightRay.World);
                rfe.TransformCoordinate(r * leftRay.World);

                var lr = new Lib.Physics.Ray(lo, le);
                var rr = new Lib.Physics.Ray(ro, re);
                var lfr = new Lib.Physics.Ray(lfo, lfe);
                var rfr = new Lib.Physics.Ray(rfo, rfe);
                if (UB.Physics.RayIntersects(lr, out float distancelr)) {
                    leftRay.SetColor(Color.Red);
                    touchingLeft = true;
                }
                else {
                    touchingLeft = false;
                    leftRay.SetColor(Color.Green);
                }
                if (UB.Physics.RayIntersects(rr, out float distancerr)) {
                    touchingRight = true;
                    rightRay.SetColor(Color.Red);
                }
                else {
                    touchingRight = false;
                    rightRay.SetColor(Color.Green);
                }
                if (UB.Physics.RayIntersects(lfr, out float distancelfr)) {
                    leftFrontRay.SetColor(Color.Red);
                    touchingFrontLeft = true;
                }
                else {
                    touchingFrontLeft = false;
                    leftFrontRay.SetColor(Color.Green);
                }
                if (UB.Physics.RayIntersects(rfr, out float distancerfr)) {
                    touchingFrontRight = true;
                    rightFrontRay.SetColor(Color.Red);
                }
                else {
                    touchingFrontRight = false;
                    rightFrontRay.SetColor(Color.Green);
                }

                if (DateTime.UtcNow - lastAction > TimeSpan.FromMilliseconds(MinActionTime)) {
                    lastAction = DateTime.UtcNow;

                    var currentLandblock = (uint)UB.Core.Actions.Landcell >> 16 << 16;
                    if (Landblock != currentLandblock) {
                        Landblock = currentLandblock;
                    }

                    if (CurrentRoute != null && !CurrentRoute.IsFinished()) {
                        if (DoDoors()) {
                            if (!Movement.IsPaused) {
                                Movement.Pause();
                            }
                            return;
                        }

                        if (Movement.IsPaused) {
                            Movement.Unpause();
                        }
                        DoNavigation();
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void DoNavigation() {
            if (CurrentRoute == null)
                return;

            if (!CurrentRoute.IsFinished()) {
                CurrentRoute.Run();
            }
        }

        private bool DoDoors() {
            if (openDoorId == 0) {
                // find doors
                using (var wos = UB.Core.WorldFilter.GetByObjectClass(Decal.Adapter.Wrappers.ObjectClass.Door)) {
                    foreach (var wo in wos) {
                        if (PhysicsObject.GetDistance(wo.Id) <= DoorOpenRange && !UBHelper.InventoryManager.IsDoorOpen(wo.Id)) {
                            Logger.WriteToChat($"Found door to open: {wo.Id:X8}"); 
                            openDoorId = wo.Id;
                            return true;
                        }
                    }
                }
            }
            else {
                // open door
                if (!UB.Core.Actions.IsValidObject(openDoorId) || PhysicsObject.GetDistance(openDoorId) >= DoorOpenRange || UBHelper.InventoryManager.IsDoorOpen(openDoorId)) {
                    openDoorId = 0;
                    return true;
                }

                // todo: check los to door before using. 
                if (DateTime.UtcNow - lastDoorAction > TimeSpan.FromSeconds(1)) {
                    lastDoorAction = DateTime.UtcNow;
                    UB.Core.Actions.UseItem(openDoorId, 0);
                    return true;
                }
            }

            return false;
        }

        public void SetRoute(BaseNavRoute route) {
            CurrentRoute = route;
            route.Start(Coordinates.Me);
            Logger.WriteToChat($"Loaded route with {route.Waypoints.Count} waypoints.");
            OnRouteChanged?.Invoke(this, EventArgs.Empty);

            foreach (var sphere in navSpheres) {
                UB.Renderer.RemovePrimitive(sphere);
            }
            navSpheres.Clear();

            foreach (var wp in route.Waypoints) {
                if (wp is RunWaypoint rwp) {
                    var sphere = UB.Renderer.CreateSphere(0.1f, Color.FromArgb(150, Color.Magenta), rwp.Destination);
                    navSpheres.Add(sphere);
                    Logger.WriteToChat($"Run @ {rwp.Destination.LandBlock:X8} {rwp.Destination.Local.X:N4}, {rwp.Destination.Local.Y:N4}, {rwp.Destination.Local.Z:N4}");
                }
                else if (wp is JumpWaypoint jwp) {
                    if (UB.Jumper.GetJumpSpheres(jwp.StartCoords, jwp.Destination, out List<Sphere> jspheres)) {
                        Logger.WriteToChat($"Jump @ {jwp.StartCoords.LandBlock:X8} {jwp.StartCoords.Local.X:N4}, {jwp.StartCoords.Local.Y:N4}, {jwp.StartCoords.Local.Z:N4} -> {jwp.Destination.LandBlock:X8} {jwp.Destination.Local.X:N4}, {jwp.Destination.Local.Y:N4}, {jwp.Destination.Local.Z:N4} had {jspheres.Count} spheres");
                        navSpheres.AddRange(jspheres);
                    }
                    else {
                        Logger.Error($"Found jump we couldnt complete... {jwp.StartCoords} to {jwp.Destination}");
                    }
                }
            }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    Enabled.Changed -= Enabled_Changed;
                    UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
                    Stop();
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}
