using Microsoft.DirectX;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UBLoader.Lib.Settings;
using UBNetworking.Lib;
using UBNetworking.Messages;
using UtilityBelt.Lib;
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
        #endregion

        public BaseNavRoute CurrentRoute { get; private set; } = null;
        private DateTime lastAction = DateTime.MinValue;
        private bool isRunning = false;

        private uint _landblock = 0;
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
            Logger.WriteToChat($"UB.Core.CharacterFilter.LoginStatus:{UB.Core.CharacterFilter.LoginStatus}");
            if (UB.Core.CharacterFilter.LoginStatus <= 2)
                UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
            else
                Start();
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
            /*
            var fp = @"E:\projects\UBNavmeshGenerator\Debug\test.bin";
            var numMeshes = 0;
            List<Vector3> points = new List<Vector3>();
            using (var stream = File.OpenRead(fp)) {
                using (var reader = new BinaryReader(stream)) {
                    numMeshes = reader.ReadInt32();
                    Logger.WriteToChat($"Found {numMeshes} points");
                    var primitive = new Primitive();
                    var lb = (uint)UB.Core.Actions.Landcell >> 16 << 16;
                    var coords = new Coordinates(Geometry.LandblockToEW(lb, 0), Geometry.LandblockToNS(lb, 0), -0.29);
                    primitive.Coordinates = coords;
                    for (var i = 0; i < numMeshes; ++i) {
                        var numTris = reader.ReadInt32();
                        for (var x = 0; x < numTris; ++x) {
                            var ax = reader.ReadSingle();
                            var ay = reader.ReadSingle();
                            var az = reader.ReadSingle();
                            var bx = reader.ReadSingle();
                            var by = reader.ReadSingle();
                            var bz = reader.ReadSingle();
                            var cx = reader.ReadSingle();
                            var cy = reader.ReadSingle();
                            var cz = reader.ReadSingle();
                            primitive.AddTriangle(new Vector3(-cx, cy, cz), new Vector3(-bx, by, bz), new Vector3(-ax, ay, az));
                        }
                    }
                    UB.Renderer.AddPrimitive(primitive);
                }
            }
            */

            UB.Core.RenderFrame += Core_RenderFrame;
            OnLandblockChanged += Navigation_OnLandblockChanged;
            UB.Networking.AddMessageHandler<NavMeshGenRequest>(Handle_NavMeshGenRequestResponse);
            isRunning = true;
        }

        private void Handle_NavMeshGenRequestResponse(MessageHeader header, NavMeshGenRequest req) {
            Logger.WriteToChat($"Got NavMeshGenRequest Response for: {req.Landblock:X8} {header.TargetClientId} {header.SendingClientId}");
        }

        private void Navigation_OnLandblockChanged(object sender, EventArgs e) {
            var landblock = (uint)UB.Core.Actions.Landcell >> 16 << 16;
            Logger.WriteToChat($"Landblock changed: {landblock:X8}");
            var dataDir = Path.Combine(Path.Combine(Util.GetPluginDirectory(), "data"), "environment");
            if (!Directory.Exists(dataDir))
                Directory.CreateDirectory(dataDir);
            UB.Networking.SendObject(new NavMeshGenRequest(landblock, dataDir));
        }

        private void Stop() {
            if (!isRunning)
                return;
            UB.Core.RenderFrame -= Core_RenderFrame;
            OnLandblockChanged -= Navigation_OnLandblockChanged;
            UB.Networking.RemoveMessageHandler<NavMeshGenRequest>(Handle_NavMeshGenRequestResponse);
            CurrentRoute?.Stop();
            isRunning = false;
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                if (DateTime.UtcNow - lastAction > TimeSpan.FromMilliseconds(MinActionTime)) {
                    lastAction = DateTime.UtcNow;

                    if (Landblock != (uint)UB.Core.Actions.Landcell >> 16 << 16) {
                        Landblock = (uint)UB.Core.Actions.Landcell >> 16 << 16;
                    }

                    if (CurrentRoute != null && !CurrentRoute.IsFinished()) {
                        CurrentRoute.Run();
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void SetRoute(BaseNavRoute route) {
            CurrentRoute = route;
            route.Start(Coordinates.Me);
            OnRouteChanged?.Invoke(this, EventArgs.Empty);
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
