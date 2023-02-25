using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Decal.Interop.D3DService;
using Microsoft.DirectX;
using Microsoft.DirectX.Direct3D;
using SharpNav;
using SharpNav.Pathfinding;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Maps.Markers;
using UtilityBelt.Lib.Navigation;
using UtilityBelt.Lib.Navigation.Enums;
using UtilityBelt.Lib.Navigation.Models;
using UtilityBelt.Lib.VTNav.Waypoints;
using UtilityBelt.Service.Lib.Settings;
using YamlDotNet.Serialization;
using SVector3 = SharpNav.Geometry.Vector3;

namespace UtilityBelt.Tools {
    [Name("Navigation")]
    [Summary("Navigation")]
    [FullDescription(@"Todo...")]
    public class Navigation : ToolBase {
        #region Config
        [Summary("Enabled")]
        [Hotkey("NavigationToggle", "Toggle Navigation")]
        public Setting<bool> Enabled = new Setting<bool>(false);
        #endregion // Config

        #region Commands
        [Summary("navto")]
        [Usage("/ub navto <location>")]
        [Example("/ub navto", "test")]
        [CommandPattern("navto", @"^(?<location>.+)?$")]
        // 0x01A80179 [51.342384 -80.546509 0.005000] 
        unsafe public void Test(string command, Match args) {
            foreach (var shape in navShapes) {
                shape.Dispose();
            }
            navShapes.Clear();

            var sw = new System.Diagnostics.Stopwatch();
            var target = Frame.FromString(args.Groups["location"].Value);
            var me = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
            sw.Start();
            var waypoints = GeneratePathfinding(new SVector3(me.X, me.Z, me.Y), new SVector3(target.LocalX, target.LocalZ, target.LocalY), Color.Magenta.ToArgb());
            sw.Stop();

            if (waypoints != null) {
                /*
                Coordinates rp = ToCoords(waypoints.FirstOrDefault());
                foreach (var wp in waypoints.Skip(1).Select(w => ToCoords(w))) {
                    var obj = CoreManager.Current.D3DService.NewD3DObj();
                    obj.Visible = false;
                    obj.Color = Color.Magenta.ToArgb();
                    obj.SetShape(D3DShape.Cube);
                    obj.Anchor((float)(wp.NS + rp.NS) / 2, (float)(wp.EW + rp.EW) / 2, (float)((wp.Z + rp.Z) / 2));
                    obj.OrientToCoords((float)wp.NS, (float)wp.EW, (float)(wp.Z), true);
                    obj.ScaleX = 0.15f;
                    obj.ScaleZ = 0.15f;
                    obj.ScaleY = (float)0.2f;
                    obj.Visible = true;

                    navShapes.Add(obj);
                    rp = wp;
                }
                */
                foreach (var wp in waypoints.Select(w => ToCoords(w))) {
                    var obj1 = UB.Core.D3DService.MarkCoordsWithShape((float)wp.NS, (float)wp.EW, (float)wp.Z, D3DShape.Cube, Color.LightBlue.ToArgb());
                    obj1.Scale(0.1f);
                    obj1.Color = Color.Magenta.ToArgb();
                    obj1.Visible = true;
                    navShapes.Add(obj1);
                }
                Logger.WriteToChat($"Generated path with {waypoints.Count} waypoints. Start: {startPt.Position} // End: {endPt.Position} ({Math.Round(sw.ElapsedTicks / 10000.0, 3)}ms)", Logger.LogMessageType.Debug);
            }
            else {
                LogError($"Could not generate path from {me.X}, {me.Y}, {me.Z} to {target.LocalX}, {target.LocalY}, {target.LocalZ}");
            }
        }
        #endregion // Commands

        private Device D3Ddevice { get => UtilityBeltPlugin.Instance.D3Ddevice; }
        private bool isRunning = false;
        private bool forceReload = false;

        public Dictionary<IndexBuffer, VertexBuffer> _buffers = new Dictionary<IndexBuffer, VertexBuffer>();

        private uint LoadedLandblock;
        private bool isInDungeon;

        public MeshBuilder NavMeshBuilder { get; private set; }

        public Dictionary<string, MeshBuilder> _builders = new Dictionary<string, MeshBuilder>();
        private NavMeshQuery navMeshQuery;
        private NavPoint startPt;
        private NavPoint endPt;
        private Path path;
        public List<D3DObj> shapes = new List<D3DObj>();
        public List<D3DObj> navShapes = new List<D3DObj>();
        private EmuContentStore contentStore;
        private Dictionary<Door, D3DObj> doors = new Dictionary<Door, D3DObj>();
        public List<D3DObj> levers = new List<D3DObj>();
        public List<D3DObj> offMeshConnections = new List<D3DObj>();

        public Navigation(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();

            if (UBHelper.Core.GameState == UBHelper.GameState.In_Game) {
                TryStart();
            }
            else {
                UBHelper.Core.GameStateChanged += Core_GameStateChanged;
            }
            Changed += NavigationSettings_Changed;
        }

        public void LoadContentStore() {
            contentStore = new EmuContentStore();
            var contentDataPath = System.IO.Path.Combine(Util.AssemblyDirectory, System.IO.Path.Combine("data", "content_ace.ubd"));
            var sw = new System.Diagnostics.Stopwatch();
            sw.Start();
            contentStore.TryDeserialize(contentDataPath);
            sw.Stop();

            Logger.WriteToChat($"Loaded {contentStore.Doors.Count} doors and {contentStore.Portals.Count} portals ({Math.Round(sw.ElapsedTicks / 10000.0, 3)}ms)", Logger.LogMessageType.Generic);
        }

        private void Core_GameStateChanged(UBHelper.GameState previous, UBHelper.GameState new_state) {
            UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
            TryStart();
        }

        private void TryStart() {
            if (Enabled && !isRunning) {
                LoadContentStore();
                UB.Core.RenderFrame += Core_RenderFrame;
                isRunning = true;
            }
            else if (!Enabled && isRunning) {
                UB.Core.RenderFrame -= Core_RenderFrame;
                isRunning = false;
            }
        }

        private void NavigationSettings_Changed(object sender, SettingChangedEventArgs e) {
            forceReload = true;
            TryStart();
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                CheckCurrentLandblock();
                Render();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        internal void Render() {
            D3Ddevice.Transform.View = Camera.GetD3DViewTransform();

            using (var stateBlock = new StateBlock(D3Ddevice, StateBlockType.All)) {
                stateBlock.Capture();

                D3Ddevice.Transform.World = Matrix.Identity;

                //D3Ddevice.RenderState.CullMode = Cull.CounterClockwise;
                D3Ddevice.RenderState.Lighting = false;
                //D3Ddevice.RenderState.DepthBias = 1;
                //D3Ddevice.RenderState.DestinationBlend = Blend.InvSourceAlpha;
                //D3Ddevice.RenderState.DiffuseMaterialSource = ColorSource.Color1;
                //D3Ddevice.RenderState.AmbientMaterialSource = ColorSource.Color1;
                //D3Ddevice.RenderState.AlphaTestEnable = false;
                D3Ddevice.RenderState.AlphaBlendEnable = true;
                D3Ddevice.SetTexture(0, null);

                //D3Ddevice.RenderState.ZBufferEnable = true;
                //D3Ddevice.RenderState.ZBufferWriteEnable = true;
                //D3Ddevice.RenderState.ZBufferFunction = Compare.Always;

                D3Ddevice.RenderState.DestinationBlend = Blend.One;
                D3Ddevice.RenderState.SourceBlend = Blend.SourceAlpha;

                D3Ddevice.RenderState.FogEnable = true;
                D3Ddevice.RenderState.FogStart = 0;
                D3Ddevice.RenderState.FogEnd = 90;
                D3Ddevice.RenderState.FogColor = Color.FromArgb(255, 0, 20, 20);
                D3Ddevice.RenderState.FogDensity = 0.2f;

                RenderCurrentLandblock();

                stateBlock.Apply();
            }

            var pf = PlayerFrame();
            foreach (var kv in doors) {
                var s = new System.Numerics.Vector2(kv.Key.Frame.EW, kv.Key.Frame.NS);
                var _h = (kv.Key.Frame.Heading - 90) * Math.PI / 180f;
                var h = new System.Numerics.Vector2((float)Math.Cos(_h), (float)Math.Sin(_h));
                h = System.Numerics.Vector2.Normalize(h);

                var ph = kv.Key.Frame.HeadingTo(pf);
                var d = Math.Abs(kv.Key.Frame.Heading - ph);
                if (d >= 90) {
                    h *= -1;
                }

                if (kv.Key.OpenType.HasFlag(DoorOpenType.Lockpick)) {
                    if (d < 90) {
                        kv.Value.Color = Color.Red.ToArgb();
                    }
                    else {
                        kv.Value.Color = kv.Value.Color2;
                    }
                }
                
                s += h * 0.0008f;
                kv.Value.Anchor(s.Y, s.X, kv.Key.Frame.WorldZ + 1.6f);
                s += h * 1;
                kv.Value.OrientToCoords(s.Y, s.X, kv.Key.Frame.WorldZ + 1.6f, false);
            }
        }

        public Frame OffsetCoordinates(Frame start, float distance) {
            var s = new System.Numerics.Vector2((float)start.LocalX, (float)start.LocalY);
            var startHeading = (start.Heading + 90) % 360;
            var _h = (startHeading) * Math.PI / 180f;
            var h = new System.Numerics.Vector2((float)Math.Cos(_h), (float)Math.Sin(_h));
            h = System.Numerics.Vector2.Normalize(h);
            s += h * distance;

            return new Frame(start.Landblock, s.X, s.Y, start.WorldZ, start.Heading);
        }

        private Frame PlayerFrame() {
            var pos = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
            return new Frame((uint)UB.Core.Actions.Landcell, pos.X, pos.Y, pos.Z, (float)UB.Core.Actions.Heading);
        }

        private Coordinates ToCoords(SVector3 vector3) {
            var lc = Coordinates.Me.LandBlock;
            var ns = Geometry.LandblockToNS(lc, vector3.Z) + 0.8;
            var ew = Geometry.LandblockToEW(lc, vector3.X);
            return new Coordinates(ew, ns, vector3.Y);
        }

        public void DrawLineTo(Coordinates wp, Coordinates rp, Color color) {
            var obj = CoreManager.Current.D3DService.NewD3DObj();
            obj.Visible = false;
            obj.Color = color.ToArgb();
            obj.SetShape(D3DShape.Cube);
            obj.Anchor((float)(wp.NS + rp.NS) / 2, (float)(wp.EW + rp.EW) / 2, (float)((wp.Z + rp.Z) / 2));
            obj.OrientToCoords((float)wp.NS, (float)wp.EW, (float)(wp.Z), true);
            obj.ScaleX = 0.15f;
            obj.ScaleZ = 0.15f;
            obj.ScaleY = (float)0.2f;
            obj.Visible = true;

            shapes.Add(obj);
        }
        public double DistanceTo(Coordinates wp, Coordinates rp) {
            return Math.Abs(Math.Sqrt(Math.Pow(rp.NS - wp.NS, 2) + Math.Pow(rp.EW - wp.EW, 2) + Math.Pow(rp.Z - wp.Z, 2))) * 100;
        }
        public double DistanceTo(SVector3 wp, SVector3 rp) {
            return Math.Abs(Math.Sqrt(Math.Pow(rp.X - wp.X, 2) + Math.Pow(rp.Y - wp.Y, 2) + Math.Pow(rp.Z - wp.Z, 2)));
        }

        private List<SVector3> GeneratePathfinding(SVector3 start, SVector3 end, int color) {
            Random rand = new Random();
            NavQueryFilter filter = new NavQueryFilter();

            var navmesh = NavMeshBuilder.NavMeshes["floors"];
            navMeshQuery = new NavMeshQuery(navmesh, 2048);

            //Find random start and end points on the poly mesh
            //int startRef;
            //navMeshQuery.FindRandomPoint(out startRef, out startPos);

            SVector3 e = new SVector3(1f, 1f, 1f);
            try {
                navMeshQuery.FindNearestPoly(ref start, ref e, out startPt);
            }
            catch {
                Logger.Error($"Could not find start point: {start}");
                return null;
            }
            e = new SVector3(1f, 1f, 1f);
            try {
                navMeshQuery.FindNearestPoly(ref end, ref e, out endPt);
            }
            catch {
                Logger.Error($"Could not find end point: {end}");
                return null;
            }

            //navMeshQuery.FindRandomPointAroundCircle(ref startPt, 1000, out endPt);

            //calculate the overall path, which contains an array of polygon references
            int MAX_POLYS = 512;
            var path = new Path();
            var pathRes = navMeshQuery.FindPath(ref startPt, ref endPt, filter, path);
            Logger.WriteToChat($"pathRes: {pathRes}");


            //find a smooth path over the mesh surface
            int npolys = path.Count;
            SVector3 iterPos = new SVector3();
            SVector3 targetPos = new SVector3();
            navMeshQuery.ClosestPointOnPoly(startPt.Polygon, startPt.Position, ref iterPos);
            navMeshQuery.ClosestPointOnPoly(path[npolys - 1], endPt.Position, ref targetPos);

            
            List<SVector3> smoothPath = new List<SVector3>(4096);
            smoothPath.Add(startPt.Position);

            var pathX = new Path();
            SVector3? offMesh = null;
            for (var i = 0; i < npolys; i++) {
                var p = path[i];
                pathX.Add(p);
                if (navmesh.Tiles.First().Polys[navmesh.IdManager.DecodePolyIndex(ref p)].PolyType == NavPolyType.OffMeshConnection) {
                    offMesh = navmesh.Tiles.First().Verts[navmesh.Tiles.First().Polys[navmesh.IdManager.DecodePolyIndex(ref p)].Verts[0]];
                    break;
                }
            }

            StraightPath steerPath = new StraightPath();
            navMeshQuery.FindStraightPath(startPt.Position, offMesh.HasValue ? offMesh.Value : endPt.Position, pathX, steerPath, 0);

            for (var i = 0; i < steerPath.Count; i++) {
                smoothPath.Add(steerPath[i].Point.Position);
            }

            smoothPath.Add(offMesh.HasValue ? offMesh.Value : endPt.Position);

            return smoothPath;

            float STEP_SIZE = 1f;
            float SLOP = 0.1f;
            NavPolyId lastRef = NavPolyId.Null;
            while (npolys > 0 && smoothPath.Count < 20) {
                //find location to steer towards
                SVector3 steerPos = new SVector3();
                StraightPathFlags steerPosFlag = 0;
                NavPolyId steerPosRef = NavPolyId.Null;

                if (!GetSteerTarget(navMeshQuery, iterPos, targetPos, SLOP, path, ref steerPos, ref steerPosFlag, ref steerPosRef))
                    break;

                bool endOfPath = (steerPosFlag & StraightPathFlags.End) != 0 ? true : false;
                bool offMeshConnection = (steerPosFlag & StraightPathFlags.OffMeshConnection) != 0 ? true : false;

                //find movement delta
                SVector3 delta = steerPos - iterPos;
                float len = (float)Math.Sqrt(SVector3.Dot(delta, delta));

                //if steer target is at end of path or off-mesh link
                //don't move past location
                if ((endOfPath || offMeshConnection) && len < STEP_SIZE)
                    len = 1;
                else
                    len = STEP_SIZE / len;

                SVector3 moveTgt = new SVector3();
                VMad(ref moveTgt, iterPos, delta, len);

                //move
                SVector3 result = new SVector3();
                List<NavPolyId> visited = new List<NavPolyId>(16);
                NavPoint startPoint = new NavPoint(path[0], iterPos);
                navMeshQuery.MoveAlongSurface(ref startPoint, ref moveTgt, out result, visited);
                path.FixupCorridor(visited);
                npolys = path.Count;
                float h = 0;
                navMeshQuery.GetPolyHeight(path[0], result, ref h);
                result.Y = h;
                iterPos = result;

                //handle end of path when close enough
                if (endOfPath && InRange(iterPos, steerPos, SLOP, 1.0f)) {
                    //reached end of path
                    iterPos = targetPos;
                    if (smoothPath.Count < smoothPath.Capacity) {
                        smoothPath.Add(iterPos);
                    }
                    break;
                }

                if (offMeshConnection) {
                    Logger.WriteToChat($"offmesh {iterPos}, {targetPos}");
                }

                // advance offmesh connection
                if (offMeshConnection && InRange(iterPos, targetPos, 2.0f, 2.0f)) {
                    SVector3 s2 = new SVector3();
                    SVector3 e2 = new SVector3();
                    var r = navmesh.GetOffMeshConnectionPolyEndPoints(lastRef, steerPosRef, ref s2, ref e2);
                    smoothPath.Add(s2);
                    //smoothPath.Add(e2);

                    var ppp = GeneratePathfinding(e2, endPt.Position, 0);

                    if (ppp?.Count > 1) {
                        smoothPath.AddRange(ppp);
                    }

                    return smoothPath;
                }

                //store results
                if (smoothPath.Count < smoothPath.Capacity) {
                    smoothPath.Add(iterPos);
                }

                if (!offMeshConnection) {
                    lastRef = steerPosRef;
                }
            }

            /*
            // advance offmesh connection
            if (offMeshConnection && InRange(iterPos, steerPos, SLOP, 1.0f)) {
                smoothPath.Add(iterPos);
                Logger.WriteToChat("End on offmesh");
                return smoothPath;
            }
            */

            if (smoothPath.LastOrDefault() != null) {
                var l = smoothPath.Last();
                var dd = 1f;
                //if (Math.Abs(l.X - end.X) < dd && Math.Abs(l.Y - end.Y) < dd && Math.Abs(l.Z - end.Z) < dd) {
                    return smoothPath;
                //}
            }

            return null;
        }

        /// <summary>
        /// Scaled vector addition
        /// </summary>
        /// <param name="dest">Result</param>
        /// <param name="v1">Vector 1</param>
        /// <param name="v2">Vector 2</param>
        /// <param name="s">Scalar</param>
        private void VMad(ref SVector3 dest, SVector3 v1, SVector3 v2, float s) {
            dest.X = v1.X + v2.X * s;
            dest.Y = v1.Y + v2.Y * s;
            dest.Z = v1.Z + v2.Z * s;
        }

        private bool GetSteerTarget(NavMeshQuery navMeshQuery, SVector3 startPos, SVector3 endPos, float minTargetDist, SharpNav.Pathfinding.Path path,
            ref SVector3 steerPos, ref StraightPathFlags steerPosFlag, ref NavPolyId steerPosRef) {
            StraightPath steerPath = new StraightPath();
            navMeshQuery.FindStraightPath(startPos, endPos, path, steerPath, PathBuildFlags.None);
            int nsteerPath = steerPath.Count;
            if (nsteerPath == 0)
                return false;

            //find vertex far enough to steer to
            int ns = 0;
            while (ns < nsteerPath) {
                if ((steerPath[ns].Flags & StraightPathFlags.OffMeshConnection) != 0 ||
                    !InRange(steerPath[ns].Point.Position, startPos, minTargetDist, 1000.0f))
                    break;

                ns++;
            }

            //failed to find good point to steer to
            if (ns >= nsteerPath)
                return false;

            steerPos = steerPath[ns].Point.Position;
            steerPos.Y = startPos.Y;
            steerPosFlag = steerPath[ns].Flags;
            if (steerPosFlag == StraightPathFlags.None && ns == (nsteerPath - 1))
                steerPosFlag = StraightPathFlags.End; // otherwise seeks path infinitely!!!
            steerPosRef = steerPath[ns].Point.Polygon;

            return true;
        }

        private bool InRange(SVector3 v1, SVector3 v2, float r, float h) {
            float dx = v2.X - v1.X;
            float dy = v2.Y - v1.Y;
            float dz = v2.Z - v1.Z;
            return (dx * dx + dz * dz) < (r * r) && Math.Abs(dy) < h;
        }

        private void RenderCurrentLandblock() {
            foreach (var kv in _buffers) {
                var indexBuffer = kv.Key;
                var vertexBuffer = kv.Value;

                if (indexBuffer == null || vertexBuffer == null || indexBuffer.SizeInBytes == 0 || vertexBuffer.SizeInBytes == 0)
                    continue;

                D3Ddevice.SetStreamSource(0, vertexBuffer, 0);
                D3Ddevice.Indices = indexBuffer;
                D3Ddevice.VertexFormat = CustomVertex.PositionColored.Format;

                D3Ddevice.RenderState.CullMode = Cull.None;
                D3Ddevice.RenderState.FillMode = FillMode.WireFrame;
                D3Ddevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, 0, 0, indexBuffer.SizeInBytes / sizeof(int), 0, indexBuffer.SizeInBytes / sizeof(int) / 3);

                D3Ddevice.RenderState.FillMode = FillMode.Solid;
                D3Ddevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, 0, 0, indexBuffer.SizeInBytes / sizeof(int), 0, indexBuffer.SizeInBytes / sizeof(int) / 3);


            }

            /*
            var _r = new Random();
            if (NavMeshBuilder != null && NavMeshBuilder.doorTriangles != null) {
                foreach (var tri in NavMeshBuilder.doorTriangles) {
                    var triList = new CustomVertex.PositionColored[3];
                    var c = Color.FromArgb(150, 0, 200, 0).ToArgb();
                    triList[0] = new CustomVertex.PositionColored(new Vector3(tri.A.X, tri.A.Y, tri.A.Z), c);
                    triList[1] = new CustomVertex.PositionColored(new Vector3(tri.B.X, tri.B.Y, tri.B.Z), c);
                    triList[2] = new CustomVertex.PositionColored(new Vector3(tri.C.X, tri.C.Y, tri.C.Z), c);
                    D3Ddevice.RenderState.FillMode = FillMode.WireFrame;
                    D3Ddevice.DrawUserPrimitives(PrimitiveType.TriangleList, 1, triList);
                    D3Ddevice.RenderState.FillMode = FillMode.Solid;
                    D3Ddevice.DrawUserPrimitives(PrimitiveType.TriangleList, 1, triList);
                }
            }
            */
        }

        private void CheckCurrentLandblock() {
            var currentLb = (uint)(CoreManager.Current.Actions.Landcell & 0xFFFF0000);
            if (forceReload || isInDungeon != IsInDungeon() || currentLb != (uint)(LoadedLandblock & 0xFFFF0000)) {
                var key = $"{(uint)CoreManager.Current.Actions.Landcell & 0xFFFF0000}_{IsInDungeon()}";
                if (_builders.ContainsKey(key)) {
                    NavMeshBuilder = _builders[key];
                }
                else {
                    NavMeshBuilder = new MeshBuilder(new LandblockGeometry((uint)CoreManager.Current.Actions.Landcell), contentStore);
                    _builders.Add(key, NavMeshBuilder);
                }
                LoadedLandblock = (uint)CoreManager.Current.Actions.Landcell;
                isInDungeon = IsInDungeon();
                Logger.WriteToChat($"Reloading {LoadedLandblock:X8}");
                MakeBuffers();
            }

            forceReload = false;
        }

        public bool IsInDungeon() {
            if ((CoreManager.Current.Actions.Landcell & 0x0000FFFF) < 0x0100) {
                return false;
            }
            return true;
        }

        private void MakeBuffers() {
            DestroyBuffers();

            var namedColors = new Dictionary<string, Color>() {
                { "floors", Color.FromArgb(150, 255, 0, 255) },
                { "cutouts", Color.FromArgb(150, 255, 0, 0) },
            };

            var colors = new List<Color>() {
                Color.FromArgb(255, 111, 255, 255),
                Color.FromArgb(255, 188, 255, 188),
                Color.FromArgb(255, 188,188, 255),
                Color.FromArgb(255, 255, 188, 255),
                Color.FromArgb(255, 255, 255, 188),
                Color.FromArgb(255, 255, 255, 255)
            };
            int _ci = 0;

            foreach (var door in doors) {
                door.Value.Dispose();
            }
            doors.Clear();

            foreach (var lever in levers) {
                lever.Dispose();
            }
            levers.Clear();

            foreach (var offMeshConnection in offMeshConnections) {
                offMeshConnection.Dispose();
            }
            offMeshConnections.Clear();

            var lbDoors = contentStore.Doors.Where(d => d.Frame.Landblock >> 16 == LoadedLandblock >> 16);
            var doorId = 1;
            foreach (var door in lbDoors) {
                var did = doorId++;
                var t = door.OpenType & ~(DoorOpenType.Unknown);
                var n = $"{t} Door {did:X2}";
                if (door.OpenType.HasFlag(DoorOpenType.Lockpick)) {
                    n += $" ({door.LockpickResist} diff)";
                }
                var c = colors[_ci++].ToArgb();
                var obj = UB.Core.D3DService.MarkCoordsWith3DText(door.Frame.NS, door.Frame.EW, door.Frame.WorldZ + 1.6f, n, "Arial", 0);
                obj.Scale(0.3f);
                obj.Color = c; // Color.Orange.ToArgb();
                obj.Color2 = c; // Color.Orange.ToArgb();
                obj.Visible = true;
                doors.Add(door, obj);

                if (door.Levers.Count > 0) {
                    foreach (var lever in door.Levers) {
                        continue;
                        var nn = $"Lever {did:X2} ";
                        var obj2 = UB.Core.D3DService.MarkCoordsWith3DText(lever.Frame.NS, lever.Frame.EW, lever.Frame.WorldZ + 1f, nn, "Arial", 0);
                        obj2.Scale(0.3f);
                        obj2.Color = c; // Color.LightBlue.ToArgb();
                        obj2.Visible = true;
                        levers.Add(obj2);
                        var sideA = OffsetCoordinates(door.Frame, -0.8f);
                        var sideB = OffsetCoordinates(door.Frame, 0.8f);
                        var sideC = OffsetCoordinates(lever.Frame, 0.4f);


                        var z = (float)(Math.Floor(lever.Frame.LocalZ / 6) * 6) + 0.05f;
                        var smoothPath = GeneratePathfinding(new SVector3(sideA.LocalX, sideA.LocalZ, sideA.LocalY), new SVector3(lever.Frame.LocalX, z, lever.Frame.LocalY), c);

                        if (smoothPath == null) {
                            smoothPath = GeneratePathfinding(new SVector3(sideA.LocalX, sideA.LocalZ, sideA.LocalY), new SVector3(sideC.LocalX, sideC.LocalZ, sideC.LocalY), c);
                        }

                        if (smoothPath == null) {
                            smoothPath = GeneratePathfinding(new SVector3(sideB.LocalX, sideB.LocalZ, sideB.LocalY), new SVector3(lever.Frame.LocalX, z, lever.Frame.LocalY), c);
                        }

                        if (smoothPath == null) {
                            smoothPath = GeneratePathfinding(new SVector3(sideB.LocalX, sideB.LocalZ, sideB.LocalY), new SVector3(sideC.LocalX, sideC.LocalZ, sideC.LocalY), c);
                        }

                        if (smoothPath != null) {
                            Coordinates rp = ToCoords(smoothPath.FirstOrDefault());
                            foreach (var wp in smoothPath.Skip(1).Select(w => ToCoords(w))) {
                                DrawLineTo(wp, rp, Color.FromArgb(c));
                                rp = wp;
                            }
                        }
                        else {
                            Logger.Error($"Could not find side B path {nn}: {sideB} // {z}");
                        }
                    }
                }
                var x = ShiftPosition(door, 1.1f);
                var y = ShiftPosition(door, -1.1f);


                if (_ci > colors.Count - 1)
                    _ci = 0;
            }

            foreach (var kv in NavMeshBuilder.NavMeshes) {
                var key = kv.Key;
                var mesh = kv.Value;
                var setVertices = new List<Vector3>();
                var setIndices = new List<int>();

                Logger.WriteToChat($"  Found mesh with {mesh.Tiles.Count} tiles, {mesh.Tiles.Sum(t => t.OffMeshConnectionCount)} off mesh connections, and {lbDoors.Count()} doors.");

                var _colors = new List<Color>();
                var _r = new Random();

                foreach (var tile in mesh.Tiles) {
                    /*
                    foreach (var door in lbDoors) {
                        List<NavPolyId> polys = new List<NavPolyId>();
                        var min = new SVector3();
                        var max = new SVector3();
                        var doorSetup = new SetupGeometry(door.SetupId, true);
                        foreach (var v in doorSetup.Vertices) {
                            var x = v.X + door.Frame.LocalX;
                            var y = v.Y + door.Frame.LocalY;
                            var z = v.Z + door.Frame.LocalZ;
                            if (x < min.X || min.X == 0) min.X = x;
                            if (y < min.Y || min.Y == 0) min.Y = y;
                            if (z < min.Z || min.Z == 0) min.Z = z;
                            if (x > max.X || max.X == 0) max.X = x;
                            if (y > max.Y || max.Y == 0) max.Y = y;
                            if (z > max.Z || max.Z == 0) max.Z = z;
                        }
                        var bounds = new SharpNav.Geometry.BBox3(new SVector3(min.X, min.Z, min.Y), new SVector3(min.X, max.Z, max.Y));
                        var j = tile.QueryPolygons(bounds, polys);
                        
                        foreach (var pId in polys) {
                            var p = pId;
                            tile.Polys[mesh.IdManager.DecodePolyIndex(ref p)].Area = Area.Door;
                        }
                        Logger.WriteToChat($"Found {j} / {polys.Count} polys for door {door.Frame} // {min} // {max}");
                    }
                    */
                    foreach (var poly in tile.Polys) {
                        if (poly.Area == SharpNav.Area.Null)
                            continue;


                        var zBoost = 0.05f;
                        // split to triangles
                        for (int i = 2; i < poly.VertCount; i++) {
                            setVertices.Add(new Vector3(tile.Verts[poly.Verts[i]].X, tile.Verts[poly.Verts[i]].Y + zBoost, tile.Verts[poly.Verts[i]].Z));
                            setIndices.Add(setVertices.Count - 1);

                            setVertices.Add(new Vector3(tile.Verts[poly.Verts[i - 1]].X, tile.Verts[poly.Verts[i - 1]].Y + zBoost, tile.Verts[poly.Verts[i - 1]].Z));
                            setIndices.Add(setVertices.Count - 1);

                            setVertices.Add(new Vector3(tile.Verts[poly.Verts[0]].X, tile.Verts[poly.Verts[0]].Y + zBoost, tile.Verts[poly.Verts[0]].Z));
                            setIndices.Add(setVertices.Count - 1);

                            if (poly.Area == Area.Door) {
                                _colors.Add(Color.Magenta);
                                _colors.Add(Color.Magenta);
                                _colors.Add(Color.Magenta);
                            }
                            else {
                                var c = Color.FromArgb(70, _r.Next(100, 255), _r.Next(100, 255), _r.Next(100, 255));
                                _colors.Add(c);
                                _colors.Add(c);
                                _colors.Add(c);
                            }
                        }
                    }

                    var pos = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
                    foreach (var offMeshConnection in tile.OffMeshConnections) {
                        var coords = new Coordinates(
                            Geometry.LandblockToEW((uint)UB.Core.Actions.Landcell, offMeshConnection.Pos0.X),
                            Geometry.LandblockToNS((uint)UB.Core.Actions.Landcell, offMeshConnection.Pos0.Z),
                            offMeshConnection.Pos0.Y / 240
                        );
                        var orientCoords = new Coordinates(
                            Geometry.LandblockToEW((uint)UB.Core.Actions.Landcell, offMeshConnection.Pos1.X),
                            Geometry.LandblockToNS((uint)UB.Core.Actions.Landcell, offMeshConnection.Pos1.Z),
                            offMeshConnection.Pos1.Y / 240
                        );
                        //var obj = UB.Core.D3DService.MarkCoordsWithShape((float)coords.NS, (float)coords.EW, (float)coords.Z, D3DShape.HorizontalArrow, Color.Orange.ToArgb());
                        //var door = offMeshConnection.Tag as Door;
                        //obj.OrientToCoords((float)orientCoords.NS, (float)orientCoords.EW, (float)orientCoords.Z, false);
                        //offMeshConnections.Add(obj);

                        //var a = UB.Core.D3DService.MarkCoordsWithShape((float)coords.NS, (float)coords.EW, (float)coords.Z, D3DShape.Sphere, Color.Blue.ToArgb());
                        //a.Scale(0.1f);

                        //offMeshConnections.Add(a);

                        //var b = UB.Core.D3DService.MarkCoordsWithShape((float)orientCoords.NS, (float)orientCoords.EW, (float)orientCoords.Z, D3DShape.Sphere, Color.Orange.ToArgb());
                        //b.Scale(0.1f);

                        //offMeshConnections.Add(b);
                    }
                }

                var vertices = new CustomVertex.PositionColored[setVertices.Count];
                for (var i = 0; i < setVertices.Count; i++) {
                    vertices[i] = new CustomVertex.PositionColored(new Vector3(
                        setVertices[i].X,
                        setVertices[i].Y,
                        setVertices[i].Z
                    ), _colors[i].ToArgb());
                }

                if (vertices.Length == 0 || setIndices.Count == 0)
                    continue;

                var vertexBuffer = new VertexBuffer(vertices[0].GetType(), vertices.Length, D3Ddevice, Usage.WriteOnly, CustomVertex.PositionColored.Format, Pool.Managed);
                vertexBuffer.SetData(vertices, 0, LockFlags.None);

                var indexBuffer = new IndexBuffer(setIndices[0].GetType(), setIndices.Count, D3Ddevice, Usage.None, Pool.Managed);
                indexBuffer.SetData(setIndices.ToArray(), 0, LockFlags.None);

                if (vertexBuffer.SizeInBytes > 0 && indexBuffer.SizeInBytes > 0) {
                    _buffers.Add(indexBuffer, vertexBuffer);
                }
            }
        }

        private Vector3 ShiftPosition(Door door, float offset) {
            var s = new System.Numerics.Vector2(door.Frame.EW, door.Frame.NS);
            var _h = (door.Frame.Heading - 90) * Math.PI / 180f;
            var h = new System.Numerics.Vector2((float)Math.Cos(_h), (float)Math.Sin(_h));
            h = System.Numerics.Vector2.Normalize(h);
            s += h * (offset / 240);

            return new Vector3(s.Y, s.X, door.Frame.LocalZ);

        }

        private void DestroyBuffers() {
            foreach (var kv in _buffers) {
                kv.Key?.Dispose();
                kv.Value?.Dispose();
            }
            foreach (var shape in shapes) {
                shape.Dispose();
            }
            shapes.Clear();

            foreach (var shape in navShapes) {
                shape.Dispose();
            }
            navShapes.Clear();

            foreach (var door in doors) {
                door.Value.Dispose();
            }
            doors.Clear();

            foreach (var lever in levers) {
                lever.Dispose();
            }
            levers.Clear();

            foreach (var offMeshConnection in offMeshConnections) {
                offMeshConnection.Dispose();
            }
            offMeshConnections.Clear();
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    Changed -= NavigationSettings_Changed;
                    DestroyBuffers();
                }
                disposedValue = true;
            }
        }
    }
}
