using SharpNav.IO;
using SharpNav;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharpNav.IO.Json;
using SharpNav.Geometry;

namespace UtilityBelt.Lib.Navigation {
    public class MeshBuilder {
        public LandblockGeometry Geometry { get; }

        //public Dictionary<string, List<List<Vector3>>> TriangleSets = new Dictionary<string, List<List<Vector3>>>();
        public Dictionary<string, TiledNavMesh> NavMeshes = new Dictionary<string, TiledNavMesh>();
        public List<SharpNav.Geometry.Triangle3> triangles;

        public MeshBuilder(LandblockGeometry geometry) {
            Geometry = geometry;

            var sw = new System.Diagnostics.Stopwatch();
            sw.Start();

            try {
                Build();
            }
            catch (Exception ex) { Logger.LogException(ex); }

            sw.Stop();
            Logger.WriteToChat($"Generated NavMesh for {Geometry.Landblock:X8} in ({Math.Round(sw.ElapsedTicks / 10000.0, 3)}ms)", Logger.LogMessageType.Debug);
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
            settings.MaxEdgeLength = 20;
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

            foreach (var tri in allTriangles) {
                var t = new SharpNav.Geometry.Triangle3(toVector(Geometry.Vertices[tri[0]]), toVector(Geometry.Vertices[tri[1]]), toVector(Geometry.Vertices[tri[2]]));
                triangles.Add(t);
            }

            //TiledNavMesh navmesh = NavMesh.Generate(triangles, settings);

            BBox3 bounds = triangles.GetBoundingBox(settings.CellSize);
            var hf = new Heightfield(bounds, settings);
            hf.RasterizeTriangles(triangles);
            //hf.FilterLedgeSpans(settings.VoxelAgentHeight, settings.VoxelMaxClimb);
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

            var buildData = new NavMeshBuilder(polyMesh, polyMeshDetail, new SharpNav.Pathfinding.OffMeshConnection[0], settings);

            var navmesh = new NavMesh(buildData);
            new NavMeshJsonSerializer().Serialize(@"H:\projects\utilitybelt.gitlab.io\bin\NavMeshes\" + Geometry.Landblock.ToString("X8") + ".json", navmesh);

            System.IO.File.WriteAllText(@"H:\projects\utilitybelt.gitlab.io\bin\Meshes\nav_test.obj", Geometry.ToObjString());

            NavMeshes.Add("floors", navmesh);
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
