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
        private List<SVector3> smoothPath;
        public List<D3DObj> shapes = new List<D3DObj>();
        private bool doRoute;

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

        private void Core_GameStateChanged(UBHelper.GameState previous, UBHelper.GameState new_state) {
            UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
            TryStart();
        }

        private void TryStart() {
            if (Enabled && !isRunning) {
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

        }

        [Summary("test")]
        [Usage("/ubtest")]
        [Example("/ub test", "test")]
        [CommandPattern("test", @"^(?<Command>\S+)?$")]
        unsafe public void Test(string command, Match args) {
            doRoute = true;
        }

        private void MakeRoute() {
            var sw = new System.Diagnostics.Stopwatch();
            sw.Start();
            GeneratePathfinding();
            sw.Stop();
            //Logger.WriteToChat($"Generated random path with {smoothPath.Count} waypoints. Start: {startPt.Position} // End: {endPt.Position} ({Math.Round(sw.ElapsedTicks / 10000.0, 3)}ms)", Logger.LogMessageType.Debug);

            foreach (var shape in shapes) {
                shape.Dispose();
            }
            shapes.Clear();

            Coordinates rp = ToCoords(smoothPath.FirstOrDefault());
            foreach (var wp in smoothPath.Skip(1).Select(w => ToCoords(w))) {
                var color = Color.GreenYellow;

                DrawLineTo(wp, rp, color);
                rp = wp;
            }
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
            obj.ScaleX = 0.25f;
            obj.ScaleZ = 0.25f;
            obj.ScaleY = (float)1;
            obj.Visible = true;

            shapes.Add(obj);
        }
        public double DistanceTo(Coordinates wp, Coordinates rp) {
            return Math.Abs(Math.Sqrt(Math.Pow(rp.NS - wp.NS, 2) + Math.Pow(rp.EW - wp.EW, 2) + Math.Pow(rp.Z - wp.Z, 2))) * 100;
        }

        private void GeneratePathfinding() {
            Random rand = new Random();
            NavQueryFilter filter = new NavQueryFilter();

            navMeshQuery = new NavMeshQuery(NavMeshBuilder.NavMeshes["floors"], 2048);

            //Find random start and end points on the poly mesh
            //int startRef;
            //navMeshQuery.FindRandomPoint(out startRef, out startPos);

            var pos = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
            SVector3 c = new SVector3(pos.X, pos.Z, pos.Y);
            SVector3 e = new SVector3(5, 5, 5);
            navMeshQuery.FindNearestPoly(ref c, ref e, out startPt);

            navMeshQuery.FindRandomPointAroundCircle(ref startPt, 1000, out endPt);

            //calculate the overall path, which contains an array of polygon references
            int MAX_POLYS = 256;
            path = new Path();
            navMeshQuery.FindPath(ref startPt, ref endPt, filter, path);

            //find a smooth path over the mesh surface
            int npolys = path.Count;
            SVector3 iterPos = new SVector3();
            SVector3 targetPos = new SVector3();
            navMeshQuery.ClosestPointOnPoly(startPt.Polygon, startPt.Position, ref iterPos);
            navMeshQuery.ClosestPointOnPoly(path[npolys - 1], endPt.Position, ref targetPos);

            smoothPath = new List<SVector3>(2048);
            smoothPath.Add(iterPos);

            float STEP_SIZE = 1.5f;
            float SLOP = 0.1f;
            while (npolys > 0 && smoothPath.Count < smoothPath.Capacity) {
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

                //store results
                if (smoothPath.Count < smoothPath.Capacity) {
                    smoothPath.Add(iterPos);
                }
            }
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
            navMeshQuery.FindStraightPath(startPos, endPos, path, steerPath, 0);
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

            if (doRoute)
                MakeRoute();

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
            if (NavMeshBuilder != null && NavMeshBuilder.triangles != null) {
                foreach (var tri in NavMeshBuilder.triangles) {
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
            //*/
        }

        private void CheckCurrentLandblock() {
            var currentLb = (uint)(CoreManager.Current.Actions.Landcell & 0xFFFF0000);
            if (forceReload || isInDungeon != IsInDungeon() || currentLb != (uint)(LoadedLandblock & 0xFFFF0000)) {
                var key = $"{(uint)CoreManager.Current.Actions.Landcell & 0xFFFF0000}_{IsInDungeon()}";
                if (_builders.ContainsKey(key)) {
                    NavMeshBuilder = _builders[key];
                }
                else {
                    NavMeshBuilder = new MeshBuilder(new LandblockGeometry((uint)CoreManager.Current.Actions.Landcell));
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
                Color.FromArgb(150, 0, 255, 255),
                Color.FromArgb(150, 0, 255, 0),
                Color.FromArgb(150, 0, 0, 155),
                Color.FromArgb(150, 255, 0, 255),
                Color.FromArgb(150, 255, 255, 0),
                Color.FromArgb(150, 255, 255, 255)
            };
            int _ci = 0;
            Logger.WriteToChat($"MakeBuffers");

            foreach (var kv in NavMeshBuilder.NavMeshes) {
                var key = kv.Key;
                var mesh = kv.Value;
                var setVertices = new List<Vector3>();
                var setIndices = new List<int>();

                Logger.WriteToChat($"  Found mesh with {mesh.Tiles.Count} tiles");

                var _colors = new List<Color>();
                var _r = new Random();

                foreach (var tile in mesh.Tiles) {
                    foreach (var poly in tile.Polys) {
                        if (poly.Area == SharpNav.Area.Null)
                            continue;


                        var zBoost = 0.2f;
                        // split to triangles
                        for (int i = 2; i < poly.VertCount; i++) {
                            setVertices.Add(new Vector3(tile.Verts[poly.Verts[i]].X, tile.Verts[poly.Verts[i]].Y + zBoost, tile.Verts[poly.Verts[i]].Z));
                            setIndices.Add(setVertices.Count - 1);

                            setVertices.Add(new Vector3(tile.Verts[poly.Verts[i - 1]].X, tile.Verts[poly.Verts[i - 1]].Y + zBoost, tile.Verts[poly.Verts[i - 1]].Z));
                            setIndices.Add(setVertices.Count - 1);

                            setVertices.Add(new Vector3(tile.Verts[poly.Verts[0]].X, tile.Verts[poly.Verts[0]].Y + zBoost, tile.Verts[poly.Verts[0]].Z));
                            setIndices.Add(setVertices.Count - 1);

                            var c = Color.FromArgb(140, _r.Next(100, 255), _r.Next(100, 255), _r.Next(100, 255));
                            _colors.Add(c);
                            _colors.Add(c);
                            _colors.Add(c);
                        }
                    }
                }

                var vertices = new CustomVertex.PositionColored[setVertices.Count];
                Color color = Color.Red;
                if (!namedColors.TryGetValue(key, out color)) {
                    color = colors[_ci++];
                }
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

        private void DestroyBuffers() {
            foreach (var kv in _buffers) {
                kv.Key?.Dispose();
                kv.Value?.Dispose();
            }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    Changed -= NavigationSettings_Changed;
                    DestroyBuffers();
                    foreach (var shape in shapes) {
                        shape.Dispose();
                    }
                }
                disposedValue = true;
            }
        }
    }
}
