using Decal.Adapter.Wrappers;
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
        public readonly Setting<int> MaxHeadingOffsetStopAngle = new Setting<int>(40);

        [Summary("The minimum amount of time (ms) between actions.")]
        public readonly Setting<int> MinActionTime = new Setting<int>(30);

        [Summary("The minimum amount of time (ms) between pathing requests.")]
        public readonly Setting<int> MinPathRequestTime = new Setting<int>(100);

        [Summary("The distance at which doors are considered for opening")] 
        public readonly Setting<double> DoorOpenRange = new Setting<double>(2);

        [Summary("Draw debug collision rays")]
        public readonly CharacterState<bool> DrawDebugCollisionRays = new CharacterState<bool>(false);
        #endregion

        #region commands
        #region /ub navto
        [Summary("navto")]
        [Usage("/ub navto[p] [selected|</loc output>|stop]")]
        [CommandPattern("navto", @"^\s*(?<cmd>(stop|selected|.*0x(?<lb>[0-9a-f]{8}) \[(?<x>\-?\d+\.?\d+?)\s+(?<y>\-?\d+\.?\d+?)\s+(?<z>\-?\d+\.?\d+?)\].*))$\s*", true)]
        public void DoNavTo(string _, Match args) {
            if (args.Groups["cmd"].Value == "stop") {
                Logger.WriteToChat($"Stopping current navto");
                CurrentRoute = null;
                return;
            }

            if (waitingForPathing || waitingForNavMesh) {
                Logger.Error($"Waiting for pathing / nav data");
                return;
            }

            isSimulating = _.EndsWith("p");

            if (args.Groups["cmd"].Value == "selected") {
                var selectedId = UB.Core.Actions.CurrentSelection;
                if (selectedId == 0 || !UB.Core.Actions.IsValidObject(selectedId)) {
                    Logger.Error($"Invalid or no object selected");
                    return;
                }

                var myPos = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
                var endPos = PhysicsObject.GetPosition(selectedId);
                Logger.WriteToChat($"Sending NavPathRequest");
                target_lb = (uint)(UB.Core.Actions.Landcell >> 16 << 16);
                target_x = endPos.X;
                target_y = endPos.Y;
                target_z = endPos.Z;
                waitingForPathing = true;
                UB.Networking.SendObject(new DetailedLandblockPathRequest() {
                    StartFrame = new UBCommon.Models.Frame((uint)(UB.Core.Actions.Landcell >> 16 << 16), myPos.X, myPos.Y, myPos.Z),
                    EndFrame = new UBCommon.Models.Frame((uint)(UB.Core.Actions.Landcell >> 16 << 16), endPos.X, endPos.Y, endPos.Z)
                }, new MessageHeader() {
                    Flags = MessageHeaderFlags.MessageToServer
                });
            }
            else {
                // bm3 jump uzzl:e start    0x5F4B05A9 [76.660347 -72.553085 -5.994000] 
                uint end_lb = uint.Parse(args.Groups["lb"].Value, System.Globalization.NumberStyles.HexNumber) >> 16 << 16;
                float end_x = float.Parse(args.Groups["x"].Value);
                float end_y = float.Parse(args.Groups["y"].Value);
                float end_z = float.Parse(args.Groups["z"].Value);
                var myPos = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
                target_lb = end_lb;
                target_x = end_x;
                target_y = end_y;
                target_z = end_z;
                waitingForPathing = true;
                UB.Networking.SendObject(new DetailedLandblockPathRequest() {
                    StartFrame = new UBCommon.Models.Frame((uint)(UB.Core.Actions.Landcell >> 16 << 16), myPos.X, myPos.Y, myPos.Z),
                    EndFrame = new UBCommon.Models.Frame((uint)(UB.Core.Actions.Landcell >> 16 << 16), end_x, end_y, end_z)
                }, new MessageHeader() {
                    Flags = MessageHeaderFlags.MessageToServer
                });
            }
        }
        #endregion
        #endregion commands 

        public BaseNavRoute CurrentRoute { get; private set; } = null;
        private DateTime lastAction = DateTime.MinValue;
        private bool isRunning = false;
        private bool waitingForNavMesh = false;
        private bool isSimulating = false;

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
        private DateTime lastPathRequest = DateTime.UtcNow;
        private DateTime _lastLandblockChange = DateTime.UtcNow;

        public uint target_lb = 0;
        public float target_x = 0;
        public float target_y = 0;
        public float target_z = 0;
        private bool waitingForPathing;

        public uint Landblock {
            get {
                return _landblock;
            }
            set {
                if (value == _landblock)
                    return;
                _landblock = value;
                _lastLandblockChange = DateTime.UtcNow;
                OnLandblockChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public Navigation(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();
            Enabled.Changed += Enabled_Changed;
            DrawDebugCollisionRays.Changed += DrawDebugCollisionRays_Changed;
            if (UB.Core.CharacterFilter.LoginStatus <= 2) {
                UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
            }
            else {
                UB.Plugin.RunOnGameThread(() => {
                    Start();
                });
            }
        }

        private void DrawDebugCollisionRays_Changed(object sender, SettingChangedEventArgs e) {
            if (DrawDebugCollisionRays)
                SetupRays();
            else
                DestroyRays();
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
             
            SetupRays();
            UB.Jumper.JumpStarted += Jumper_JumpStarted;
            UB.Jumper.JumpFinished += Jumper_JumpFinished;
            OnLandblockChanged += Navigation_OnLandblockChanged;
            UB.Networking.AddMessageHandler<NavMeshGenRequest>(Handle_NavMeshGenRequestResponse);
            UB.Networking.AddMessageHandler<NavMeshGenResponse>(Handle_NavMeshGenResponse);
            UB.Networking.AddMessageHandler<DetailedLandblockPathResult>(Handle_NavPathResult); 
            UB.Core.RenderFrame += Core_RenderFrame;
            UB.Networking.OnConnected += Networking_OnConnected;
            UB.Networking.OnDisconnected += Networking_OnDisconnected;
            isRunning = true;
        }

        private void Networking_OnDisconnected(object sender, EventArgs e) {
            lastLandblockRequested = 0;
        }

        private void Networking_OnConnected(object sender, EventArgs e) {
            try {
                UpdateLandblock();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Jumper_JumpFinished(object sender, EventArgs e) {
            if (Movement.IsPaused)
                Movement.Unpause();
        }

        private void Jumper_JumpStarted(object sender, EventArgs e) {
            if (!Movement.IsPaused)
                Movement.Pause();
        }

        private void Stop() {
            if (!isRunning) 
                return;
            UB.Jumper.JumpStarted -= Jumper_JumpStarted;
            UB.Jumper.JumpFinished -= Jumper_JumpFinished;
            UB.Core.RenderFrame -= Core_RenderFrame;
            OnLandblockChanged -= Navigation_OnLandblockChanged;
            UB.Networking.OnConnected -= Networking_OnConnected;
            UB.Networking.OnDisconnected -= Networking_OnDisconnected;
            UB.Networking.RemoveMessageHandler<NavMeshGenRequest>(Handle_NavMeshGenRequestResponse);
            UB.Networking.RemoveMessageHandler<NavMeshGenResponse>(Handle_NavMeshGenResponse);
            UB.Networking.RemoveMessageHandler<DetailedLandblockPathResult>(Handle_NavPathResult);
            DestroyRays();
            isRunning = false;
        }

        #region Collision Rays
        private void SetupRays() {
            DestroyRays();
             
            var len = 1.3f;
            leftRay = SetupRay(new Vector3(-0.35f, 0, 0), new Vector3(-len, 0, 0));
            rightRay = SetupRay(new Vector3(0.35f, 0, 0), new Vector3(len, 0, 0));
            leftFrontRay = SetupRay(new Vector3(0, 0, 0.15f), new Vector3(-len * 0.75f, 0, len));
            rightFrontRay = SetupRay(new Vector3(0, 0, 0.15f), new Vector3(len * 0.75f, 0, len));
        }

        private Primitive SetupRay(Vector3 start, Vector3 end) {
            var ray = new Primitive();

            ray.AddLine(start, end);
            ray.Coordinates = Coordinates.Me;
            ray.SetColor(Color.Magenta);
            UB.Renderer.AddPrimitive(ray);
            
            return ray;
        }

        private void DestroyRays() {
            DestroyRay(ref leftRay);
            DestroyRay(ref rightRay);
            DestroyRay(ref leftFrontRay);
            DestroyRay(ref rightFrontRay);
        }
        private void DestroyRay(ref Primitive ray) {
            if (ray != null) {
                UB.Renderer.RemovePrimitive(ray);
                ray = null;
            }
        }

        private void UpdateRay(ref Primitive ray, out bool isTouching, out float touchDistance) {
            ray.Coordinates = Coordinates.Me;
            ray.Coordinates.Z += 0.15;
            ray.RotateZ = UB.Core.Actions.HeadingRadians;

            var r = Matrix.Identity;
            r.RotateYawPitchRoll((float)ray.RotateZ, (float)ray.RotateX, (float)ray.RotateY);
            var lo = new Vector3(ray.LinePointList[0].X, ray.LinePointList[0].Y, ray.LinePointList[0].Z);
            var le = new Vector3(ray.LinePointList[1].X, ray.LinePointList[1].Y, ray.LinePointList[1].Z);
            lo.TransformCoordinate(r * ray.World);
            le.TransformCoordinate(r * ray.World);
            var lr = new Lib.Physics.Ray(lo, le);

            if (UB.Physics.RayIntersects(lr, out touchDistance)) {
                isTouching = true;
                ray.SetColor(Color.Red);
            }
            else {
                isTouching = false;
                ray.SetColor(Color.Green);
            }
        }

        private void UpdateRays() {
            UpdateRay(ref leftRay, out touchingLeft, out float touchDistanceLeft);
            UpdateRay(ref rightRay, out touchingRight, out float touchDistanceRight);
            UpdateRay(ref leftFrontRay, out touchingFrontLeft, out float touchDistanceFrontLeft);
            UpdateRay(ref rightFrontRay, out touchingFrontRight, out float touchDistanceFrontRight);
        }
        #endregion Collision Rays

        #region UBNet Message Handlers
        private void Handle_NavMeshGenResponse(MessageHeader header, NavMeshGenResponse res) {
            try {
            }
            catch (Exception ex) { Logger.LogException(ex); } 
        }
        private DateTime pathsStarted = DateTime.UtcNow;
        private uint pathCount = 0;
        private void Handle_NavPathResult(MessageHeader header, DetailedLandblockPathResult res) {
            waitingForPathing = false;
            var route = new OnceNavRoute();
            int jumpCount = 0;
            if (pathCount == 0)
               pathsStarted = DateTime.UtcNow;
            pathCount++;

            if (CurrentRoute != null && CurrentRoute.CurrentWaypoint is JumpWaypoint jwp && jwp.finishedRun == true)
                return;

            if (false && pathCount % 60 == 0) {
                var seconds = (DateTime.UtcNow - pathsStarted).TotalSeconds; 
                Logger.WriteToChat($"Doing {(double)pathCount / seconds:N2} {(DateTime.UtcNow - pathsStarted).TotalMilliseconds / 1000.0} / {(double)pathCount} paths per second");
            }

            // skip the first nav point, because its us (or more likely slightly behind us because we are running)      
            for (var i = 1; i < res.Route.Waypoints.Count; i++) {
                var waypoint = res.Route.Waypoints[i];
                if ((waypoint.WaypointType == UBCommon.Enums.WaypointType.Jump)&& i + 1 < res.Route.Waypoints.Count) {
                    route.Waypoints.Add(new JumpWaypoint() {
                        StartCoords = Coordinates.FromLocalPosition(waypoint.Frame.Landblock, waypoint.Frame.LocalX, waypoint.Frame.LocalY, waypoint.Frame.LocalZ),
                        Destination = Coordinates.FromLocalPosition(res.Route.Waypoints[i + 1].Frame.Landblock, res.Route.Waypoints[i + 1].Frame.LocalX, res.Route.Waypoints[i + 1].Frame.LocalY, res.Route.Waypoints[i + 1].Frame.LocalZ)
                    });
                    //Logger.WriteToChat($"JumpWaypoint:  {waypoint.Landblock:X8} {waypoint.X:N4}, {waypoint.Y:N4}, {waypoint.Z:N4} ");
                    jumpCount++;
                    i++;
                }
                else {
                    route.Waypoints.Add(new RunWaypoint() {
                        Destination = Coordinates.FromLocalPosition(waypoint.Frame.Landblock, waypoint.Frame.LocalX, waypoint.Frame.LocalY, waypoint.Frame.LocalZ),
                        StopWhenFinished = i == res.Route.Waypoints.Count - 1 ? true : false,
                        WaypointMaxRange = i == res.Route.Waypoints.Count - 1 ? 1.5 : 1.5
                    });
                    //Logger.WriteToChat($"RunWaypoint: {waypoint.Landblock:X8} {waypoint.X:N4}, {waypoint.Y:N4}, {waypoint.Z:N4}");
                }
            }
            if (res.Route.Waypoints.Count > 1) {
                //Logger.WriteToChat($"Got NavPathResult Response: WaypointCount: {(res.Waypoints.Count)} JumpCount: {jumpCount}"); 
                // end eo: 0x002B0106 [17.504488 -126.828156 -59.993999]  
                SetRoute(route);
            }
        }

        private void Handle_NavMeshGenRequestResponse(MessageHeader header, NavMeshGenRequest req) {
            waitingForNavMesh = false;
            Logger.WriteToChat($"Got NavMeshGenRequest Response for: {req.Landblock:X8}");
        }
        #endregion UBNet Message Handlers

        private void Navigation_OnLandblockChanged(object sender, EventArgs e) {
            UpdateLandblock();
        }

        private void UpdateLandblock() {
            var landblock = (uint)UB.Core.Actions.Landcell >> 16 << 16;
            if (landblock == lastLandblockRequested)
                return;
            lastLandblockRequested = landblock;
            waitingForNavMesh = true;
            var dataDir = Path.Combine(Util.GetPluginDirectory(), "data");

            UB.Networking.SendObject(new NavMeshGenRequest(landblock, dataDir), new MessageHeader() {
                Flags = MessageHeaderFlags.MessageToServer
            });

            Logger.WriteToChat($"Sent navmesh gen request for: {landblock:X8}"); 
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                if (DateTime.UtcNow - lastAction > TimeSpan.FromMilliseconds(MinActionTime)) {
                    lastAction = DateTime.UtcNow;

                    var currentLandblock = (uint)UB.Core.Actions.Landcell >> 16 << 16;
                    if (Landblock != currentLandblock) {
                        Landblock = currentLandblock;
                    }

                    UpdateRays();

                    if (!UB.Jumper.IsJumping && CurrentRoute != null && !CurrentRoute.IsFinished()) {
                        if (DateTime.UtcNow - lastPathRequest > TimeSpan.FromMilliseconds(MinPathRequestTime)) {
                            lastPathRequest = DateTime.UtcNow;
                            RequestPath();
                        }

                        if (isSimulating)
                            return;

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
                    else {
                        Movement.Stop();
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        
        private void RequestPath() {
            if (waitingForPathing || (CurrentRoute != null && CurrentRoute.CurrentWaypoint is JumpWaypoint jwp && jwp.finishedRun == true))
                return;

            var myPos = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
            waitingForPathing = true;
            UB.Networking.SendObject(new DetailedLandblockPathRequest() {
                StartFrame = new UBCommon.Models.Frame((uint)(UB.Core.Actions.Landcell >> 16 << 16), myPos.X, myPos.Y, myPos.Z),
                EndFrame = new UBCommon.Models.Frame((uint)(UB.Core.Actions.Landcell >> 16 << 16), target_x, target_y, target_z)
            }, new MessageHeader() {
                Flags = MessageHeaderFlags.MessageToServer
            });
        }

        private void DoNavigation() {
            if (CurrentRoute == null || CurrentRoute.IsFinished())
                return;

            CurrentRoute.Run();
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

        List<D3DObj> d3dobjs = new List<D3DObj>();
        private uint lastLandblockRequested;

        public void SetRoute(BaseNavRoute route) {
            foreach (var d in d3dobjs) {
                d.Visible = false;
                d.Dispose();
            }
            d3dobjs.Clear();

            CurrentRoute = route;
            route.Start(Coordinates.Me);
            //Logger.WriteToChat($"Loaded route with {route.Waypoints.Count} waypoints.");
            OnRouteChanged?.Invoke(this, EventArgs.Empty);

            foreach (var sphere in navSpheres) {
                UB.Renderer.RemovePrimitive(sphere);
            }
            navSpheres.Clear();
            Coordinates previous = Coordinates.Me;
            foreach (var wp in route.Waypoints) {
                if (wp is RunWaypoint rwp) {
                    var sphere = UB.Renderer.CreateSphere(0.1f, Color.FromArgb(150, Color.Magenta), rwp.Destination);
                    navSpheres.Add(sphere);
                    //Logger.WriteToChat($"Run @ {rwp.Destination.LandBlock:X8} {rwp.Destination.Local.X:N4}, {rwp.Destination.Local.Y:N4}, {rwp.Destination.Local.Z:N4}");
                    if (previous != null) { 
                        var obj = UB.Core.D3DService.NewD3DObj();
                        obj.Color = Color.Magenta.ToArgb();
                        obj.SetShape(D3DShape.Cube);
                        obj.Anchor((float)(rwp.Destination.NS + previous.NS) / 2f, (float)(rwp.Destination.EW + previous.EW) / 2f, (float)((rwp.Destination.Z + previous.Z) / 2f));
                        obj.OrientToCoords((float)previous.NS, (float)previous.EW, (float)(previous.Z), true);
                        obj.ScaleX = 0.25f;
                        obj.ScaleZ = 0.25f;
                        obj.ScaleY = (float)previous.DistanceTo(rwp.Destination);
                        obj.Visible = true;
                        d3dobjs.Add(obj);
                        sphere.SetColor(Color.Blue);
                    }
                    previous = rwp.Destination;
                }
                else if (wp is JumpWaypoint jwp) {
                    var sphere = UB.Renderer.CreateSphere(0.1f, Color.FromArgb(150, Color.Green), jwp.StartCoords);
                    navSpheres.Add(sphere);
                    var sphere2 = UB.Renderer.CreateSphere(0.1f, Color.FromArgb(150, Color.Green), jwp.Destination);
                    navSpheres.Add(sphere2);
                    if (previous != null) {
                        var obj = UB.Core.D3DService.NewD3DObj();
                        obj.Color = Color.Magenta.ToArgb();
                        obj.SetShape(D3DShape.Cube);
                        obj.Anchor((float)(jwp.StartCoords.NS + previous.NS) / 2f, (float)(jwp.StartCoords.EW + previous.EW) / 2f, (float)((jwp.StartCoords.Z + previous.Z) / 2f));
                        obj.OrientToCoords((float)previous.NS, (float)previous.EW, (float)(previous.Z), true);
                        obj.ScaleX = 0.25f;
                        obj.ScaleZ = 0.25f;
                        obj.ScaleY = (float)previous.DistanceTo(jwp.StartCoords);
                        obj.Visible = true;
                        d3dobjs.Add(obj);
                        sphere.SetColor(Color.Blue);
                    }
                    previous = jwp.StartCoords; 
                    /*
                    if (UB.Jumper.GetJumpSpheres(jwp.StartCoords, jwp.Destination, out List<Sphere> jspheres)) {
                        //Logger.WriteToChat($"Jump @ {jwp.StartCoords.LandBlock:X8} {jwp.StartCoords.Local.X:N4}, {jwp.StartCoords.Local.Y:N4}, {jwp.StartCoords.Local.Z:N4} -> {jwp.Destination.LandBlock:X8} {jwp.Destination.Local.X:N4}, {jwp.Destination.Local.Y:N4}, {jwp.Destination.Local.Z:N4} had {jspheres.Count} spheres");
                        navSpheres.AddRange(jspheres);
                        previous = jwp.Destination;
                    }
                    else {
                        Logger.Error($"Found jump we couldnt complete... {jwp.StartCoords} to {jwp.Destination}");
                    }
                    */
                }
            }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    foreach (var d in d3dobjs) {
                        d.Visible = false;
                        d.Dispose();
                    }
                    d3dobjs.Clear();
                    DrawDebugCollisionRays.Changed -= DrawDebugCollisionRays_Changed;
                    Enabled.Changed -= Enabled_Changed;
                    UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
                    Stop();
                    DestroyRays();
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}
