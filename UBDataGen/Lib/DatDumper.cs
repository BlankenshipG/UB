using ACE.DatLoader;
using ACE.DatLoader.FileTypes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UBCommon.Enums;

namespace UBDataGen.Lib {
    public class DatDumper {
        public LandblockFlag[,] MapData { get; } = new LandblockFlag[255, 255];

        public string DatDirectory { get; }
        public string OutputDirectory { get; }
        public string Type { get; }
        public static CellDatDatabase CellDat { get; private set; }
        public static CellDatDatabase PortalDat { get; private set; }

        public DatDumper(string datDirectory, string outputDirectory, string type) {
            DatDirectory = datDirectory;
            OutputDirectory = outputDirectory;
            Type = type;
        }

        private void LoadDatFiles() {
            var cellDatPath = Path.Combine(DatDirectory, "client_cell_1.dat");
            var portalDatPath = Path.Combine(DatDirectory, "client_portal.dat");

            if (!File.Exists(cellDatPath)) {
                Console.WriteLine($"Unable to find cell dat: {cellDatPath}");
                return;
            }

            if (!File.Exists(portalDatPath)) {
                Console.WriteLine($"Unable to find portal dat: {portalDatPath}");
                return;
            }

            var csw = new Stopwatch();
            csw.Start();
            Program.Log($"Loading cell dat... ", false);
            CellDat = new CellDatDatabase(cellDatPath, true);
            csw.Stop();
            Program.Log($"Took {csw.ElapsedMilliseconds / 1000f:N3} seconds");

            var psw = new Stopwatch();
            psw.Start();
            Program.Log($"Loading portal dat... ", false);
            PortalDat = new CellDatDatabase(portalDatPath, true);
            psw.Stop();
            Program.Log($"Took {psw.ElapsedMilliseconds / 1000f:N3} seconds");
        }

        internal void Dump() {
            LoadDatFiles();
            DumpLandblockData();
        }

        private void DumpLandblockData() {
            var sw = new Stopwatch();
            sw.Start();

            Program.Log($"Loading Landblocks from dat... ", false);
            int validLandblocks = 0;
            int dungeons = 0;
            int walkableLandblocks = 0;
            int unwalkableLandblocks = 0;
            int total = 0;


            // init mapData
            for (int x = 0; x < 255; x++) {
                var ylist = new List<LandblockFlag>();
                for (int y = 0; y < 255; y++) {
                    uint lbid = (((uint)x << 8) + (uint)y) << 16;
                    MapData[x, y] = LandblockFlag.Nothing;
                }
            }

            // loop through all landblocks and set appropriate flags
            // 0,0 is bottom left
            for (int x = 0; x < 255; x++) {
                for (int y = 0; y < 255; y++) {
                    uint lbid = (((uint)x << 8) + (uint)y) << 16;
                    var landblockData = CellDat.ReadFromDat<CellLandblock>(lbid | 0x0000FFFF);
                    var landblockInfo = CellDat.ReadFromDat<LandblockInfo>(lbid | 0x0000FFFE);

                    total++;

                    MapData[x, y] = LandblockFlag.Nothing;

                    if (landblockData == null || landblockInfo == null || landblockData.Terrain == null)
                        continue;

                    validLandblocks++;

                    
                    if (IsDungeon(landblockData, landblockInfo) && !(x < 0x08 && y > 0xF8)) {
                        MapData[x, y] |= LandblockFlag.Dungeon;
                        dungeons++;
                    }

                    var unwalkable = landblockData.Terrain.All(t => {
                        uint itex1 = (uint)((1 >> 2) & 0x3F);
                        if (!(itex1 < 16 || itex1 > 20))
                            return false;
                        return true;
                    });

                    if (unwalkable) {
                        MapData[x, y] |= LandblockFlag.Unwalkable;
                        unwalkableLandblocks++;
                        continue;
                    }

                    var allImpassibleSlopes = AllImpassibleSlopes(landblockData);
                    if (allImpassibleSlopes) {
                        MapData[x, y] |= LandblockFlag.AllImpassibleSlopes;
                        unwalkableLandblocks++;
                        continue;
                    }

                    MapData[x, y] |= LandblockFlag.Landscape;
                    walkableLandblocks++;

                    var hasDeepSea = landblockData.Terrain.Any(t => (TerrainType)(t >> 2 & 0x1F) == TerrainType.WaterDeepSea);
                    if (hasDeepSea) {
                        MapData[x, y] |= LandblockFlag.HasDeepSea;
                    }

                    var hasImpassibleSlopes = HasImpassibleSlopes(landblockData);
                    if (hasImpassibleSlopes) {
                        MapData[x, y] |= LandblockFlag.HasImpassibleSlopes;
                    }

                }
            }

            //DrawMap(MapData);

            sw.Stop();
            Program.Log($"Took {sw.ElapsedMilliseconds / 1000f:N3}s to load:");
            Program.Log($"\t Dungeons: \t\t{dungeons:N0}");
            Program.Log($"\t Outside Landblocks: \t{walkableLandblocks + unwalkableLandblocks:N0}");
            Program.Log($"\t\t Walkable: \t\t{walkableLandblocks:N0}");
            Program.Log($"\t\t UnWalkable: \t\t{unwalkableLandblocks:N0}");
            Program.Log($"\t Total Saved: \t\t{validLandblocks:N0} / {total:N0}\n");
        }

        private bool HasImpassibleSlopes(CellLandblock landblockData) {
            for (uint tileX = 0; tileX < 8; tileX++) {
                for (uint tileY = 0; tileY < 8; tileY++) {
                    uint v1 = tileX * 9 + tileY;
                    uint v2 = tileX * 9 + tileY + 1;
                    uint v3 = (tileX + 1) * 9 + tileY;
                    uint v4 = (tileX + 1) * 9 + tileY + 1;

                    var p1 = new Vector3();
                    p1.X = tileX * 24;
                    p1.Y = tileY * 24;
                    p1.Z = landblockData.Height[(int)v1] * 2;

                    var p2 = new Vector3();
                    p2.X = tileX * 24;
                    p2.Y = (tileY + 1) * 24;
                    p2.Z = landblockData.Height[(int)v2] * 2;

                    var p3 = new Vector3();
                    p3.X = (tileX + 1) * 24;
                    p3.Y = tileY * 24;
                    p3.Z = landblockData.Height[(int)v3] * 2;

                    var p4 = new Vector3();
                    p4.X = (tileX + 1) * 24;
                    p4.Y = (tileY + 1) * 24;
                    p4.Z = landblockData.Height[(int)v4] * 2;

                    if (!TriIsWalkable(p3, p2, p1) || !TriIsWalkable(p4, p2, p3)) {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool AllImpassibleSlopes(CellLandblock landblockData) {
            for (uint tileX = 0; tileX < 8; tileX++) {
                for (uint tileY = 0; tileY < 8; tileY++) {
                    uint v1 = tileX * 9 + tileY;
                    uint v2 = tileX * 9 + tileY + 1;
                    uint v3 = (tileX + 1) * 9 + tileY;
                    uint v4 = (tileX + 1) * 9 + tileY + 1;

                    var p1 = new Vector3();
                    p1.X = tileX * 24;
                    p1.Y = tileY * 24;
                    p1.Z = landblockData.Height[(int)v1] * 2;

                    var p2 = new Vector3();
                    p2.X = tileX * 24;
                    p2.Y = (tileY + 1) * 24;
                    p2.Z = landblockData.Height[(int)v2] * 2;

                    var p3 = new Vector3();
                    p3.X = (tileX + 1) * 24;
                    p3.Y = tileY * 24;
                    p3.Z = landblockData.Height[(int)v3] * 2;

                    var p4 = new Vector3();
                    p4.X = (tileX + 1) * 24;
                    p4.Y = (tileY + 1) * 24;
                    p4.Z = landblockData.Height[(int)v4] * 2;

                    if (TriIsWalkable(p3, p2, p1) || TriIsWalkable(p4, p2, p3)) {
                        return false;
                    }
                }
            }

            return true;
        }

        internal bool TriIsWalkable(Vector3 p1, Vector3 p2, Vector3 p3) {
            return Vector3.Normalize(Vector3.Cross(p1 - p2, p2 - p3)).Z >= 0.66417414618662751f;
        }

        private void DrawMap(LandblockFlag[,] mapData) {
            // start at the top
            for (var y = 253; y >= 0; y--) {
                string line = "";
                for (var x = 0; x < 254; x++) {
                    var lb = mapData[x, y];
                    switch (lb) {
                        case LandblockFlag.Unwalkable:
                        case LandblockFlag.Nothing:
                            line += " ";
                            break;
                        default:
                            if (lb.HasFlag(LandblockFlag.Landscape)) {
                                if (lb.HasFlag(LandblockFlag.HasDeepSea) && lb.HasFlag(LandblockFlag.HasImpassibleSlopes)) {
                                    line += "#";
                                }
                                else if (lb.HasFlag(LandblockFlag.HasDeepSea)) {
                                    line += "~";
                                }
                                else if (lb.HasFlag(LandblockFlag.HasImpassibleSlopes)) {
                                    line += ",";
                                }
                                else {
                                    line += ".";
                                }
                            }
                            else if (lb.HasFlag(LandblockFlag.Dungeon)) {
                                line += " ";
                            }
                            else {
                                line += "?";
                            }
                            break;
                    }
                }
                Program.Log(line);
            }
        }

        // logic from ACE
        private bool IsDungeon(CellLandblock landblockData, LandblockInfo landblockInfo) {
            // a dungeon landblock is determined by:
            // - all heights being 0
            // - having at least 1 EnvCell (0x100+)
            // - contains no buildings 
            foreach (var height in landblockData.Height) {
                if (height != 0) {
                    return false;
                }
            }
            return HasDungeon(landblockData, landblockInfo);
        }

        private bool HasDungeon(CellLandblock landblockData, LandblockInfo landblockInfo) {
            return landblockInfo != null && landblockInfo.NumCells > 0 && landblockInfo.Buildings != null && landblockInfo.Buildings.Count == 0;
        }
    }
}
