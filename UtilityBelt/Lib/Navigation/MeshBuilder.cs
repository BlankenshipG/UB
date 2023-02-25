using SharpNav.IO;
using SharpNav;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharpNav.IO.Json;
using SharpNav.Geometry;
using ACE.DatLoader.Entity;
using SharpNav.Pathfinding;
using System.Drawing;
using UtilityBelt.Lib.Navigation.Enums;

namespace UtilityBelt.Lib.Navigation {
    public class MeshBuilder {
        public LandblockGeometry Geometry { get; }

        //public Dictionary<string, List<List<Vector3>>> TriangleSets = new Dictionary<string, List<List<Vector3>>>();
        public Dictionary<string, TiledNavMesh> NavMeshes = new Dictionary<string, TiledNavMesh>();
        public List<SharpNav.Geometry.Triangle3> triangles;
        public List<SharpNav.Geometry.Triangle3> doorTriangles = new List<Triangle3>();
        private EmuContentStore contentStore;
        private IEnumerable<Models.Door> lbDoors;

        public MeshBuilder(LandblockGeometry geometry, EmuContentStore contentStore) {
            Geometry = geometry;
            this.contentStore = contentStore;

            var sw = new System.Diagnostics.Stopwatch();
            sw.Start();

            try {
                lbDoors = contentStore.Doors.Where(d => d.Frame.Landblock >> 16 == Geometry.Landblock >> 16);
                foreach (var door in lbDoors) {
                    var doorSetup = new SetupGeometry(door.SetupId, true);
                    foreach (var tri in doorSetup.Triangles) {
                        geometry.AddPolygon(tri.Select(i => doorSetup.Vertices[i]).ToList(), new List<Frame>() {
                            new Frame(new Common.Messages.Types.Vector3(door.Frame.LocalX, door.Frame.LocalY, door.Frame.LocalZ), HeadingToQuaternion(door.Frame.Heading))
                        }, LandblockGeometry.GeometryType.StaticObject, 1f);
                    }
                }

                Build();
            }
            catch (Exception ex) { Logger.LogException(ex); }

            sw.Stop();
            Logger.WriteToChat($"Generated NavMesh for {Geometry.Landblock:X8} in ({Math.Round(sw.ElapsedTicks / 10000.0, 3)}ms)", Logger.LogMessageType.Debug);
        }

        public static Common.Messages.Types.Quaternion HeadingToQuaternion(float angle) {
            return ToQuaternion((float)Math.PI * angle / 180.0f, 0, 0);
        }

        public static double CalculateHeading(Vector3 start, Vector3 target) {
            var deltaY = target.Y - start.Y;
            var deltaX = target.X - start.X;
            return (360 - (Math.Atan2(deltaY, deltaX) * 180 / Math.PI) + 90) % 360;
        }

        // https://en.wikipedia.org/wiki/Conversion_between_quaternions_and_Euler_angles
        public static Common.Messages.Types.Quaternion ToQuaternion(float yaw, float pitch, float roll) { // yaw (Z), pitch (Y), roll (X)
            // Abbreviations for the various angular functions
            float cy = (float)Math.Cos(yaw * 0.5);
            float sy = (float)Math.Sin(yaw * 0.5);
            float cp = (float)Math.Cos(pitch * 0.5);
            float sp = (float)Math.Sin(pitch * 0.5);
            float cr = (float)Math.Cos(roll * 0.5);
            float sr = (float)Math.Sin(roll * 0.5);

            Common.Messages.Types.Quaternion q = new Common.Messages.Types.Quaternion();

            q.W = cy * cp * cr + sy * sp * sr;
            q.X = cy * cp * sr - sy * sp * cr;
            q.Y = sy * cp * sr + cy * sp * cr;
            q.Z = sy * cp * cr - cy * sp * sr;

            return q;
        }

        private void Build() {
            var settings = new NavMeshGenerationSettings();

            settings.AgentHeight = 1.8f;
            settings.AgentRadius = 0.5f;
            settings.CellSize = Geometry.IsDungeon() ?  0.2f : 0.3f;
            settings.CellHeight = Geometry.IsDungeon() ? 0.2f : 0.3f;
            settings.MaxClimb = 0.8f;
            settings.MinRegionSize = 8;
            settings.MergedRegionSize = 20;
            settings.MaxEdgeLength = 30;
            settings.MaxEdgeError = 1f;
            settings.VertsPerPoly = 6;
            settings.SampleDistance = 16;
            settings.MaxSampleError = 1;
            settings.ContourFlags = ContourBuildFlags.None;
            settings.BuildBoundingVolumeTree = true;

            triangles = new List<SharpNav.Geometry.Triangle3>();
            var allTriangles = new List<List<int>>();
            allTriangles.AddRange(Geometry.OtherTriangles);
            allTriangles.AddRange(Geometry.StaticTriangles);
            allTriangles.AddRange(Geometry.WalkableTriangles);

            foreach (var tri in Geometry.StaticTriangles) {
                var t = new SharpNav.Geometry.Triangle3(toVector(Geometry.Vertices[tri[0]]), toVector(Geometry.Vertices[tri[1]]), toVector(Geometry.Vertices[tri[2]]));
                doorTriangles.Add(t);
            }

            foreach (var tri in allTriangles) {
                var t = new SharpNav.Geometry.Triangle3(toVector(Geometry.Vertices[tri[0]]), toVector(Geometry.Vertices[tri[1]]), toVector(Geometry.Vertices[tri[2]]));
                triangles.Add(t);
            }

            //TiledNavMesh navmesh = NavMesh.Generate(triangles, settings);

            BBox3 bounds = triangles.GetBoundingBox(settings.CellSize);
            var hf = new Heightfield(bounds, settings);
            hf.RasterizeTriangles(triangles);
            hf.FilterLedgeSpans(settings.VoxelAgentHeight, settings.VoxelMaxClimb);
            hf.FilterLowHangingWalkableObstacles(settings.VoxelMaxClimb);
            hf.FilterWalkableLowHeightSpans(settings.VoxelAgentHeight);
            //hf.FilterOutOfBounds();

            var chf = new CompactHeightfield(hf, settings);
            chf.Erode(settings.VoxelAgentRadius);
            chf.BuildDistanceField();
            chf.BuildRegions(1, settings.MinRegionSize, settings.MergedRegionSize);

            var cont = chf.BuildContourSet(settings);

            var polyMesh = new PolyMesh(cont, settings);

            var polyMeshDetail = new PolyMeshDetail(polyMesh, chf, settings);

            List<OffMeshConnection> offMeshConnections = BuildOffMeshConnections(allTriangles, polyMesh, polyMeshDetail);

            var buildData = new NavMeshBuilder(polyMesh, polyMeshDetail, offMeshConnections.ToArray(), settings);

            var navmesh = new NavMesh(buildData);

            new NavMeshJsonSerializer().Serialize(@"H:\projects\utilitybelt.gitlab.io\bin\NavMeshes\" + Geometry.Landblock.ToString("X8") + ".json", navmesh);

            System.IO.File.WriteAllText(@"H:\projects\utilitybelt.gitlab.io\bin\Meshes\nav_test.obj", Geometry.ToObjString());

            Logger.WriteToChat($"Added {offMeshConnections.Count} / {buildData.OffMeshCons.Length} off mesh connections");

            NavMeshes.Add("floors", navmesh);
        }

        private List<OffMeshConnection> BuildOffMeshConnections(List<List<int>> allTriangles, PolyMesh polyMesh, PolyMeshDetail polyMeshDetail) {
            List<OffMeshConnection> offMeshConnections = new List<OffMeshConnection>();

            foreach (var door in lbDoors) {
                var con = new OffMeshConnection();
                con.Flags = OffMeshConnectionFlags.None;
                con.Side = BoundarySide.Internal;
                con.Pos0 = ShiftPosition(door, 1.1f);
                con.Pos1 = ShiftPosition(door, -1.1f);
                con.Radius = 0.5f;
                con.Tag = door;
                offMeshConnections.Add(con);

                var con2 = new OffMeshConnection();
                con2.Flags = OffMeshConnectionFlags.None;
                con2.Side = BoundarySide.Internal;
                con2.Pos0 = ShiftPosition(door, -1.1f);
                con2.Pos1 = ShiftPosition(door, 1.1f);
                con2.Radius = 0.5f;
                con2.Tag = door;
                //offMeshConnections.Add(con2);
            }

            return offMeshConnections;
        }

        private Vector3 ShiftPosition(Models.Door door, float offset) {
            var s = new System.Numerics.Vector2(door.Frame.LocalX, door.Frame.LocalY);
            var _h = (door.Frame.Heading - 90) * Math.PI / 180f;
            var h = new System.Numerics.Vector2((float)Math.Cos(_h), (float)Math.Sin(_h));
            h = System.Numerics.Vector2.Normalize(h);
            s += h * (offset);

            return new Vector3(s.X, door.Frame.LocalZ, s.Y);

        }

        private SharpNav.Geometry.Vector3 toVector(UtilityBelt.Common.Messages.Types.Vector3 arg) {
            return new SharpNav.Geometry.Vector3(
                arg.X,
                arg.Z,
                arg.Y
            );
        }
    }
}
