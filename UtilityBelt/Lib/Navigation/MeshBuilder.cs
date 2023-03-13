using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ACE.DatLoader.Entity;
using System.Drawing;
using UtilityBelt.Lib.Navigation.Enums;
using System.Numerics;
using RecastSharp;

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
            var ctx = new Recast.rcContext(false);

            //
            // Step 0. Load verts
            //
            float[] verts = new float[Geometry.Vertices.Count];
            float[] bmin = new float[3] { 0, 0, 0 };
            float[] bmax = new float[3] { 0, 0, 0 };

            for (var i = 0; i < Geometry.Vertices.Count; i++) {
                verts[i + 0] = Geometry.Vertices[i].X;
                verts[i + 1] = Geometry.Vertices[i].Y;
                verts[i + 2] = Geometry.Vertices[i].Z;
            }

            Recast.rcCalcBounds(verts, verts.Length / 3, bmin, bmax);

            //
            // Step 1. Initialize build config.
            //
            var cellWidth = 0.1f;
            var cellHeight = 0.2f;
            var m_cfg = new Recast.rcConfig() {
                cs = cellWidth,
                ch = cellHeight,
                walkableHeight = (int)Math.Ceiling(2.0f / cellHeight),
                walkableRadius = (int)Math.Ceiling(0.4f / cellWidth),
                walkableSlopeAngle = 50f, //TODO??
                walkableClimb = (int)Math.Floor(0.4f / cellHeight),
                maxEdgeLen = (int)(12.0f / cellWidth),
                maxSimplificationError = 1.3f,
                minRegionArea = (int)(4 * 4),
                mergeRegionArea = (int)(16 * 16),
                maxVertsPerPoly = 6,
                detailSampleDist = cellHeight * 6f,
                detailSampleMaxError = cellHeight
            };

            Recast.rcVcopy(m_cfg.bmin, bmin);
            Recast.rcVcopy(m_cfg.bmax, bmax);
            Recast.rcCalcGridSize(m_cfg.bmin, m_cfg.bmax, m_cfg.cs, out var width, out var height);

            m_cfg.width = width;
            m_cfg.height = height;

            //
            // Step 2. Rasterize input polygon soup.
            //

            // Allocate voxel heightfield where we rasterize our input data to.
            var m_solid = new Recast.rcHeightfield();
            if (!Recast.rcCreateHeightfield(ctx, m_solid, m_cfg.width, m_cfg.height, m_cfg.bmin, m_cfg.bmax, m_cfg.cs, m_cfg.ch)) {
                throw new Exception($"Could not create HeightField for {Geometry.Landblock:X8}");
            }

            // Allocate array that can hold triangle area types.
            // If you have multiple meshes you need to process, allocate
            // and array which can hold the max number of triangles you need to process.
            var allTriangles = new List<List<int>>();
            allTriangles.AddRange(Geometry.OtherTriangles);
            allTriangles.AddRange(Geometry.StaticTriangles);
            allTriangles.AddRange(Geometry.WalkableTriangles);

            int[] tris = new int[allTriangles.Count * 3];

            for (var i = 0; i < allTriangles.Count; i++) {
                tris[i + 0] = allTriangles[i][0];
                tris[i + 1] = allTriangles[i][1];
                tris[i + 2] = allTriangles[i][2];
            }

            var m_triareas = new byte[tris.Length];

            // Find triangles which are walkable based on their slope and rasterize them.
            // If your input data is multiple meshes, you can transform them here, calculate
            // the are type for each of the meshes and rasterize them.
            Recast.rcMarkWalkableTriangles(ctx, m_cfg.walkableSlopeAngle, verts, verts.Length, tris, tris.Length / 3, m_triareas);
            Recast.rcRasterizeTriangles(ctx, verts, verts.Length / 3, tris, m_triareas, tris.Length / 3, m_solid, m_cfg.walkableClimb);


            //
            // Step 3. Filter walkables surfaces.
            //

            // Once all geoemtry is rasterized, we do initial pass of filtering to
            // remove unwanted overhangs caused by the conservative rasterization
            // as well as filter spans where the character cannot possibly stand.
            Recast.rcFilterLowHangingWalkableObstacles(ctx, m_cfg.walkableClimb, m_solid);
            //rcFilterLedgeSpans(&ctx, m_cfg.walkableHeight, m_cfg.walkableClimb, *m_solid);
            Recast.rcFilterWalkableLowHeightSpans(ctx, m_cfg.walkableHeight, m_solid);

            var m_chf = new Recast.rcCompactHeightfield();
            if (!Recast.rcBuildCompactHeightfield(ctx, m_cfg.walkableHeight, m_cfg.walkableClimb, m_solid, m_chf)) {
                throw new Exception($"Could not build compact data for {Geometry.Landblock:X8}");
            }

            // Erode the walkable area by agent radius.
            // TODO: can we do this only where there are vertical walls / obstacles...? things like
            // lamp posts / other small geometries that have no obstructions around them should not be eroded.
            if (!Recast.rcErodeWalkableArea(ctx, m_cfg.walkableRadius, m_chf)) {
                throw new Exception($"Could not erode for {Geometry.Landblock:X8}");
            }


            // Prepare for region partitioning, by calculating distance field along the walkable surface.
            if (!Recast.rcBuildDistanceField(ctx, m_chf)) {
                throw new Exception($"Could not build distance field for {Geometry.Landblock:X8}");
            }

            // Partition the walkable surface into simple regions without holes.
            if (!Recast.rcBuildRegions(ctx, m_chf, 0, m_cfg.minRegionArea, m_cfg.mergeRegionArea)) {
                throw new Exception($"Could not build watershed regions for {Geometry.Landblock:X8}");
            }

            //
            // Step 5. Trace and simplify region contours.
            //

            // Create contours.
            var m_cset = new Recast.rcContourSet();
            if (!Recast.rcBuildContours(ctx, m_chf, m_cfg.maxSimplificationError, m_cfg.maxEdgeLen, m_cset)) {
                throw new Exception($"Could not create contours for {Geometry.Landblock:X8}");
            }

            //
            // Step 6. Build polygons mesh from contours.
            //

            // Build polygon navmesh from the contours.
            var m_pmesh = new Recast.rcPolyMesh();
            if (!Recast.rcBuildPolyMesh(ctx, m_cset, m_cfg.maxVertsPerPoly, m_pmesh)) {
                throw new Exception($"Could not triangulate contours for {Geometry.Landblock:X8}");
            }

            //
            // Step 7. Create detail mesh which allows to access approximate height on each polygon.
            //

            var m_dmesh = new Recast.rcPolyMeshDetail();
            if (!Recast.rcBuildPolyMeshDetail(ctx, m_pmesh, m_chf, m_cfg.detailSampleDist, m_cfg.detailSampleMaxError, m_dmesh)) {
                throw new Exception($"Could not build detail mesh for {Geometry.Landblock:X8}");
            }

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
