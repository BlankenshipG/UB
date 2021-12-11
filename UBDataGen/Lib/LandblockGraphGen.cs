using ACE.DatLoader.FileTypes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using UBCommon.Enums;
using UBCommon.Lib.UtilityBelt.Lib;
using UBCommon.Models;
using UBDataGen.Lib.PolyPartition;
using Svg;
using ClipperLib;

namespace UBDataGen.Lib {
    public class LandblockGraphGen {
        private Dictionary<ushort, List<Portal>> portalCache;
        private Dictionary<ushort, List<Door>> doorCache;

        public LBGraph Graph { get; } = new LBGraph();
        public DatDumper DatDumper { get; }
        public List<Portal> Portals { get; }
        public List<Door> Doors { get; }
        public RegionDesc RegionDesc { get; private set; }
        public ACE.Server.Physics.Common.LandSurf LandSurf { get; private set; }

        public LandblockGraphGen(DatDumper datDumper, List<Portal> portals, List<Door> doors) {
            DatDumper = datDumper;
            Portals = portals;
            Doors = doors;
        }

        public void Build() {
            var sw = new Stopwatch();
            sw.Start();
            Program.Log($"Building LandblockGraph... ");
            portalCache = BuildPortalCache();
            doorCache = BuildDoorCache();


            var polys = BuildConvexLandmassMesh();

            //BuildNodes();
            //BuildEdges();

            sw.Stop();
            Program.Log($"Took {sw.ElapsedMilliseconds / 1000f:N3}s to build with {polys.Count} polys");

            //*
            var sw2 = new Stopwatch();
            sw2.Start();
            DrawLandmassMesh(polys);
            sw2.Stop();
            Program.Log($"Took {sw2.ElapsedMilliseconds / 1000f:N3}s to draw svg");
            //*/
        }

        private List<Polygon2d> BuildConvexLandmassMesh() {
            List<Polygon2d> polys = BuildLandmassPolys();
            //SimplifyLandmassPolys(ref polys);
            //ConvexPartition(ref polys);

            return polys;
        }

        private void DrawLandmassMesh(List<Polygon2d> polys) {
            var brushes = new Dictionary<string, System.Drawing.SolidBrush>() {
                { "green", new System.Drawing.SolidBrush(System.Drawing.Color.Green) },
                { "red", new System.Drawing.SolidBrush(System.Drawing.Color.Red) },
                { "orange", new System.Drawing.SolidBrush(System.Drawing.Color.Orange) },
                { "blue", new System.Drawing.SolidBrush(System.Drawing.Color.Blue) },
                { "black", new System.Drawing.SolidBrush(System.Drawing.Color.Black) },
                { "lightblue", new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(255, 0, 106, 235)) }
            };
            var scale = 0.4f;
            var mapSize = (int)(255 * 192 * scale);
            Program.Log($"d is {mapSize}");

            var lbPen = new System.Drawing.Pen(new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(60, System.Drawing.Color.Red)), 1);
            var lcPen = new System.Drawing.Pen(new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(50, System.Drawing.Color.Orange)), 1);
            var lbFont = new System.Drawing.Font("mono", 7, System.Drawing.FontStyle.Bold);
            var lbFontBrush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(200, System.Drawing.Color.White));

            using (var bmp = new System.Drawing.Bitmap(mapSize, mapSize))
            using (var gfx = System.Drawing.Graphics.FromImage(bmp)) {
                gfx.FillRectangle(brushes["black"], new System.Drawing.Rectangle(0, 0, mapSize, mapSize));

                foreach (var poly in polys) {
                    gfx.FillPolygon(brushes[poly.Color], poly.Points.Select(p => new System.Drawing.PointF(p.X * scale, p.Y * scale)).ToArray());
                }
                /*
                for (var x = 0; x < 255; x++) {
                    for (var y = 0; y < 255; y++) {
                        var lbid = (ushort)((x << 8) + (254 - y));
                        gfx.DrawRectangle(lbPen, new System.Drawing.Rectangle((int)(x * 192 * scale), (int)(y * 192 * scale), (int)(192 * scale), (int)(192 * scale)));
                        gfx.DrawString($"{lbid:X4}", lbFont, lbFontBrush, (int)(x * 192 * scale) + 2, (int)(y * 192 * scale) + 2);
                    }
                }
                //*/

                gfx.Save();
                bmp.Save(Path.Combine("./out/", "landscape.png"), System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        private void ConvexPartition(ref List<Polygon2d> polys) {
            //throw new NotImplementedException();
        }

        private void SimplifyLandmassPolys(ref List<Polygon2d> polys) {
            var sw = new Stopwatch();
            sw.Start();
            Program.Log($"Simplifying landmass polys.. ", false);

            Clipper c = new Clipper();
            foreach (var currentPoly in polys) {
                c.AddPolygon(currentPoly.Vertices.Select(v => new IntPoint((int)v.X / 8, (int)v.Y / 8)).ToList(), PolyType.ptSubject);
            }
            List<List<IntPoint>> solution = new List<List<IntPoint>>();
            c.Execute(ClipType.ctUnion, solution);

            polys = solution.Select(s => new Polygon2d(s.Select(v => new Vector2(v.X, v.Y)).ToList(), "green", 0)).ToList();
            sw.Stop();
            Program.Log($"Took {sw.ElapsedMilliseconds / 1000f:N3}s to simplify into {polys.Count} polys");
            DrawSimplified(solution);
        }

        private void DrawSimplified(List<List<IntPoint>> solution) {
            var brushes = new Dictionary<string, System.Drawing.SolidBrush>() {
                { "green", new System.Drawing.SolidBrush(System.Drawing.Color.Green) },
                { "red", new System.Drawing.SolidBrush(System.Drawing.Color.Red) },
                { "orange", new System.Drawing.SolidBrush(System.Drawing.Color.Orange) },
                { "blue", new System.Drawing.SolidBrush(System.Drawing.Color.Blue) },
                { "black", new System.Drawing.SolidBrush(System.Drawing.Color.Black) },
                { "lightblue", new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(255, 0, 106, 235)) }
            };
            var scale = 0.2f;
            var mapSize = (int)(255 * 192 * scale);

            var rand = new Random(123456);

            using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.Red))
            using (var bmp = new System.Drawing.Bitmap(mapSize, mapSize))
            using (var gfx = System.Drawing.Graphics.FromImage(bmp)) {
                gfx.FillRectangle(brushes["black"], new System.Drawing.Rectangle(0, 0, mapSize, mapSize));

                foreach (var poly in solution) {
                    var r = rand.Next(0, 255);
                    var g = rand.Next(0, 255);
                    var b = rand.Next(0, 255);
                    brush.Color = System.Drawing.Color.FromArgb(255, r, g, b);
                    gfx.FillPolygon(brush, poly.Select(p => new System.Drawing.PointF(p.X * scale, p.Y * scale)).ToArray());
                }
                /*
                for (var x = 0; x < 255; x++) {
                    for (var y = 0; y < 255; y++) {
                        var lbid = (ushort)((x << 8) + (254 - y));
                        gfx.DrawRectangle(lbPen, new System.Drawing.Rectangle((int)(x * 192 * scale), (int)(y * 192 * scale), (int)(192 * scale), (int)(192 * scale)));
                        gfx.DrawString($"{lbid:X4}", lbFont, lbFontBrush, (int)(x * 192 * scale) + 2, (int)(y * 192 * scale) + 2);
                    }
                }
                //*/

                gfx.Save();
                bmp.Save(Path.Combine("./out/", "landscape_simplified.png"), System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        private List<Polygon2d> BuildLandmassPolys() {
            RegionDesc = DatDumper.PortalDat.ReadFromDat<RegionDesc>(0x13000000);
            List<Polygon2d> polys = new List<Polygon2d>();

            //landblocks
            for (ushort x = 0; x < 255; x++) {
                for (ushort y = 0; y < 255; y++) {
                    var lbid = (ushort)((x << 8) + y);

                    // magic from ace
                    uint seedA = (uint)(((int)x << 3) * 214614067);
                    uint seedB = (uint)(((int)x << 3) * 1109124029);

                    //landcells
                    var landblockData = DatDumper.CellDat.ReadFromDat<CellLandblock>(((uint)lbid << 16) | 0x0000FFFF);

                    if (landblockData.Terrain.All(t => !TerrainTypeIsWalkable(t)))
                        continue;

                    if (landblockData.Height != null && landblockData.Height.Count > 0) {

                        GetBlockOrientationMagic(x, y, out uint magic1, out uint magic2);
                        var vertices = ConstructVertices(landblockData);

                        if (magic2 != 0)
                            TransAdjust(magic2, ref vertices);

                        for (uint tileX = 0; tileX < 8; tileX++) {
                            for (uint tileY = 0; tileY < 8; tileY++) {
                                var magicB = seedB;
                                var magicA = seedA + 1813693831;

                                if (landblockData.Terrain.All(t => TerrainIsWater(t)))
                                    continue;

                                var splitDir = (((int)y << 3) + tileY) * magicA - magicB - 1369149221;

                                List<int> tri1_t, tri2_t;

                                int v1 = (int)((tileX * 9) + tileY);
                                int v2 = (int)(((tileX + 1) * 9) + tileY);
                                int v3 = (int)(((tileX) * 9) + (tileY + 1));
                                int v4 = (int)(((tileX + 1) * 9) + tileY + 1);

                                if (splitDir * 2.3283064e-10 < 0.5f) {
                                    tri1_t = new List<int>() { v1, v2, v3 };
                                    tri2_t = new List<int>() { v4, v3, v2 };
                                }
                                else {
                                    tri1_t = new List<int>() { v1, v2, v4 };
                                    tri2_t = new List<int>() { v1, v4, v3 };
                                }

                                polys.AddRange(DrawCellTris(landblockData, vertices, x, y, tri1_t, tri2_t));
                            }
                            seedA += 214614067;
                            seedB += 1109124029;
                        }
                    }
                }
            }

            return polys;
        }

        // logic from gdle
        private void TransAdjust(uint trans_dir, ref List<Vector3> vertices) {
            if ((trans_dir == 1) || (trans_dir == 5) || (trans_dir == 7)) {
                for (var i = 1; i < 8; i += 2) {
                    vertices[((i) * 9) + 8] = new Vector3() {
                        X = vertices[((i) * 9) + 8].X,
                        Y = vertices[((i) * 9) + 8].Y,
                        Z = (vertices[((i - 1) * 9) + 8].Z + vertices[((i + 1) * 9) + 8].Z) / 2f
                    };
                }
            }

            if ((trans_dir == 4) || (trans_dir == 5) || (trans_dir == 6)) {
                for (var i = 1; i < 8; i += 2) {
                    vertices[i] = new Vector3() {
                        X = vertices[i].X,
                        Y = vertices[i].Y,
                        Z = (vertices[i - 1].Z + vertices[i + 1].Z) / 2f
                    };
                }
            }

            if ((trans_dir == 2) || (trans_dir == 6) || (trans_dir == 8)) {
                for (var i = 1; i < 8; i += 2) {
                    vertices[i * 9] = new Vector3() {
                        X = vertices[i * 9].X,
                        Y = vertices[i * 9].Y,
                        Z = (vertices[(i - 1) * 9].Z + vertices[(i + 1) * 9].Z) / 2f
                    };
                }
            }

            if ((trans_dir == 3) || (trans_dir == 7) || (trans_dir == 8)) {
                for (var i = 1; i < 8; i += 2) {
                    vertices[(9 * 8) + i] = new Vector3() {
                        X = vertices[(9 * 8) + i].X,
                        Y = vertices[(9 * 8) + i].Y,
                        Z = (vertices[(9 * 8) + i - 1].Z + vertices[(9 * 8) + i + 1].Z) / 2f
                    };
                }
            }
        }

        private List<Polygon2d> DrawCellTris(CellLandblock landblockData, List<Vector3> vertices, int x, int y, List<int> tri1_t, List<int> tri2_t) {
            var polys = new List<Polygon2d>();

            var t1 = new List<Vector2>() {
                                        new Vector2(x * 192.0f + vertices[tri1_t[0]].X, y * 192.0f + vertices[tri1_t[0]].Y),
                                        new Vector2(x * 192.0f + vertices[tri1_t[1]].X, y * 192.0f + vertices[tri1_t[1]].Y),
                                        new Vector2(x * 192.0f + vertices[tri1_t[2]].X, y * 192.0f + vertices[tri1_t[2]].Y)
                                    };
            var t2 = new List<Vector2>() {
                                        new Vector2(x * 192.0f + vertices[tri2_t[0]].X, y * 192.0f + vertices[tri2_t[0]].Y),
                                        new Vector2(x * 192.0f + vertices[tri2_t[1]].X, y * 192.0f + vertices[tri2_t[1]].Y),
                                        new Vector2(x * 192.0f + vertices[tri2_t[2]].X, y * 192.0f + vertices[tri2_t[2]].Y)
                                    };
            var tri1 = new List<Vector3>() { vertices[tri1_t[0]], vertices[tri1_t[1]], vertices[tri1_t[2]] };
            var tri2 = new List<Vector3>() { vertices[tri2_t[0]], vertices[tri2_t[1]], vertices[tri2_t[2]] };

            var lbId = (ushort)((x << 8) + y);

            AddCellPolys(landblockData, lbId, t1, tri1_t, tri1, ref polys);
            AddCellPolys(landblockData, lbId, t2, tri2_t, tri2, ref polys);
            return polys;
        }

        private void AddCellPolys(CellLandblock landblockData, ushort lbId, List<Vector2> t1, List<int> tri1_t, List<Vector3> tri1, ref List<Polygon2d> polys) {
            if (TriIsWalkable(landblockData, tri1_t, tri1)) {
                // walkable water
                if (TerrainIsWater(landblockData.Terrain[tri1_t[0]]) || TerrainIsWater(landblockData.Terrain[tri1_t[1]]) || TerrainIsWater(landblockData.Terrain[tri1_t[2]])) {
                    polys.Add(new Polygon2d(t1, "lightblue", lbId));
                }
                // walkable land
                else {
                    polys.Add(new Polygon2d(t1, "green", lbId));
                }
            }
            // steep slope
            else if (!TriSlopeIsWalkable(tri1)) {
                //polys.Add(new Polygon2d(t1, "black", lbId));
            }
        }

        public float GetLandHeight(byte height) {
            return RegionDesc.LandDefs.LandHeightTable[height];
        }

        internal bool TerrainTypeIsWalkable(ushort t) {
            TerrainType tType = (TerrainType)((t >> 2) & 0x3F);
            return tType != TerrainType.WaterDeepSea;
        }

        internal bool TerrainIsWater(ushort t) {
            TerrainType tType = (TerrainType)((t >> 2) & 0x3F);
            return tType == TerrainType.WaterDeepSea || tType == TerrainType.WaterShallowStillSea || tType == TerrainType.WaterRunning || tType == TerrainType.WaterShallowSea || tType == TerrainType.WaterStandingFresh;
        }

        internal bool TriIsWalkable(CellLandblock landblockData, List<int> tri_t, List<Vector3> tri) {
           // for (var i = 0; i < 3; i++) {
           //     if (!TerrainTypeIsWalkable(landblockData.Terrain[tri_t[i]]))
           //         return false;
           // }
            return TriSlopeIsWalkable(tri);
        }

        internal bool TriSlopeIsWalkable(List<Vector3> tri) {
            return Vector3.Normalize(Vector3.Cross(tri[0] - tri[1], tri[1] - tri[2])).Z >= 0.66417414618662751f;
        }

        // logic from gdle
        List<Vector3> ConstructVertices(CellLandblock landblockData) {
            List<Vector3> vertices = new List<Vector3>();
            for (var x = 0; x < 9; x++) {
                for (var y = 0; y < 9; y++) {
                    var z = GetLandHeight(landblockData.Height[((x * 9) + y)]);
                    vertices.Add(new Vector3());
                    vertices[(x * 9) + y] = new Vector3(x * 24f, y * 24f, z);
                }
            }

            return vertices;
        }

        // logic from gdle
        void GetBlockOrientationMagic(long x, long y, out uint magic1, out uint magic2) {
            long ydist = y - 5;
            long ydista = Math.Abs(ydist);
            long xdist = x - 5;
            long xdista = Math.Abs(xdist);

            if (xdista <= ydista)
                xdista = ydista;

            if (xdista <= 1)
                magic1 = 1;
            else
            if (xdista <= 2)
                magic1 = 2;
            else
            if (xdista <= 4)
                magic1 = 4;
            else {
                magic1 = 8;
                magic2 = 0;
                return;
            }

            if (xdist != magic1) {
                if (xdist != -magic1) {
                    if (ydist != magic1) {
                        if (ydist != -magic1)
                            magic2 = 0;
                        else
                            magic2 = 2;
                    }
                    else
                        magic2 = 1;
                }
                else
                if (ydist != magic1) {
                    if (ydist != -magic1)
                        magic2 = 4;
                    else
                        magic2 = 6;
                }
                else
                    magic2 = 5;
            }
            else
            if (ydist != magic1) {
                if (ydist != -magic1)
                    magic2 = 3;
                else
                    magic2 = 8;
            }
            else
                magic2 = 7;
        }

        uint edgeCount = 0;
        private void BuildNodes() {
            // landblock nodes
            for (ushort x = 0; x < 255; x++) {
                for (ushort y = 0; y < 255; y++) {
                    var lbFlag = DatDumper.MapData[x, y];
                    var lbid = (ushort)((x << 8) + y);

                    // check not walkable
                    if (lbFlag == LandblockFlag.Nothing || lbFlag.HasFlag(LandblockFlag.Unwalkable)) {
                        continue;
                    }

                    //Program.Log($"Add node: {(uint)lbid << 16:X8}");

                    if (lbFlag.HasFlag(LandblockFlag.Dungeon)) {
                        var requirements = new UseRequirements();
                        var keys = new List<Key>();
                        var lpResist = 0;
                        if (doorCache.ContainsKey(lbid))
                        foreach (var door in doorCache[lbid]) {
                                if (door.Key != null && !requirements.Keys.Select(k => k.Code).Contains(door.Key.Code))
                                    requirements.Keys.Add(door.Key);
                                else if (door.LockpickResist > requirements.LockpickResist)
                                    requirements.LockpickResist = door.LockpickResist;
                            }

                        // dungeon
                        Graph.AddNode(new LBNode() {
                            Landcell = (uint)lbid << 16,
                            Type = LBNode.NodeType.Dungeon,
                            FriendlyName = UBCommon.Data.DungeonsNames.GetName((uint)lbid << 16),
                            Requirements = requirements
                        });
                    }
                    else {
                        // walkable landblock
                        Graph.AddNode(new LBNode() {
                            Landcell = (uint)lbid << 16,
                            Type = LBNode.NodeType.Landblock,
                            FriendlyName = $"LB.{lbid:X4}"
                        });
                    }
                }
            }

            // portal nodes
            foreach (var (lbid, portalList) in portalCache) {
                foreach (var portal in portalList) {
                    var destLc = portal.Destination.Landblock >> 16 << 16;
                    var other = Graph.Nodes.Find(n => n.Type != LBNode.NodeType.Portal && n.Landcell == destLc);
                    if (other == null) {
                        Program.Log($"NoOther: {destLc:X8}");
                        continue;
                    }
                    Graph.AddNode(new LBNode() {
                        Landcell = portal.Frame.Landblock,
                        LocalX = portal.Frame.LocalX,
                        LocalY = portal.Frame.LocalY,
                        LocalZ = portal.Frame.LocalZ,
                        Type = LBNode.NodeType.Portal,
                        FriendlyName = portal.Name,
                        // we actually build an edge here early for the portal destination...
                        Edges = new List<LBEdge>() {
                            new LBEdge() {
                                OtherNodeId = other.Id,
                                StartFrame = portal.Frame,
                                DestinationFrame = new Frame(portal.Destination.Landblock, portal.Destination.LocalX, portal.Destination.LocalY, portal.Destination.LocalZ)
                            }
                        },
                        WeenieId = portal.WeenieId,
                        Requirements = new UseRequirements() {
                            MinLevel = portal.MinLevel,
                            QuestRestriction = portal.QuestRestriction
                        }
                    });
                }
            }
        }

        private void BuildEdges() {
            foreach (var node in Graph.Nodes) {
                // portal edges
                if ((node.Type == LBNode.NodeType.Landblock || node.Type == LBNode.NodeType.Dungeon) && portalCache.ContainsKey((ushort)(node.Landcell >> 16))) {
                    foreach (var portal in portalCache[(ushort)(node.Landcell >> 16)]) {
                        var other = Graph.Nodes.Find(n => n.Type == LBNode.NodeType.Portal && n.Landcell == portal.Frame.Landblock);
                        if (other == null) {
                            Program.Log($"NoOther: {portal.Frame.Landblock:X8}");
                            continue;
                        }

                        edgeCount++;
                        node.Edges.Add(new LBEdge() {
                            OtherNodeId = other.Id,
                            Type = LBEdge.LBEdgeType.Portal,
                            StartFrame = node.Frame,
                            DestinationFrame = new Frame(portal.Frame.Landblock, portal.Frame.LocalX, portal.Frame.LocalY, portal.Frame.LocalZ)
                        });
                    }
                }

                // landblock edges
                if (node.Type == LBNode.NodeType.Landblock) {
                    ushort x = (ushort)((node.Landcell >> 16) >> 8);
                    ushort y = (ushort)((node.Landcell >> 16) & 0xFF);

                    var dirs = new List<List<short>>() {
                        // top
                        new List<short>(){ 0, 1 },
                        // bottom
                        new List<short>(){ 0, -1 },
                        // left
                        new List<short>(){ 1, 0 },
                        // right
                        new List<short>(){ -1, 0 },

                    };

                    foreach (var dir in dirs) {
                        if (x + dir[0] >= 0 && x + dir[0] <= 254 && y + dir[1] >= 0 && y + dir[1] <= 254) {
                            var lc = (uint)((((uint)x + dir[0]) << 8) + ((uint)y + dir[1])) << 16;
                            //Program.Log($"{lc:X8}");
                            var top = Graph.Nodes.Find(n => n.Type == LBNode.NodeType.Landblock && n.Landcell == lc);
                            if (top != null) {
                                edgeCount++;
                                node.Edges.Add(new LBEdge() {
                                    OtherNodeId = top.Id,
                                    Type = LBEdge.LBEdgeType.Run,
                                    StartFrame = node.Frame,
                                    DestinationFrame = top.Frame
                                });
                            }
                        }
                    }
                }
            }
        }

        private Dictionary<ushort, List<Portal>> BuildPortalCache() {
            var portals = new Dictionary<ushort, List<Portal>>();

            foreach (var portal in Portals) {
                var lbid = (ushort)(portal.Frame.Landblock >> 16);
                if (!portals.ContainsKey(lbid))
                    portals.Add(lbid, new List<Portal>());

                portals[lbid].Add(portal);
            }

            return portals;
        }

        private Dictionary<ushort, List<Door>> BuildDoorCache() {
            var doors = new Dictionary<ushort, List<Door>>();

            foreach (var door in Doors) {
                var lbid = (ushort)(door.Frame.Landblock >> 16);
                if (!doors.ContainsKey(lbid))
                    doors.Add(lbid, new List<Door>());

                doors[lbid].Add(door);
            }

            return doors;
        }

        public void SaveData(string outDirectory, string type) {
            var sw = new Stopwatch();
            sw.Start();

            long size = 0;

            // Persist to file
            if (!Directory.Exists(outDirectory)) {
                Directory.CreateDirectory(outDirectory);
            }

            Program.Log("Saving data... ", false);

            var outFile = Path.Combine(outDirectory, $"{type}.lbgraph.ubdat");
            using (FileStream stream = File.Create(outFile)) {
                var formatter = new BinaryFormatter();
                formatter.Serialize(stream, Graph);
                size += stream.Length;
                stream.Close();
            }

            sw.Stop();
            Program.Log($"Took {sw.ElapsedMilliseconds / 1000f:N3}s to save {size:N0} bytes for {type} LandblockGraph");
        }
    }
}
