using Decal.Adapter.Wrappers;
using Decal.Filters;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.DungeonMaps {
    public class Dungeon {
        private const int PLAYER_SIZE = 4;
        private SolidBrush PLAYER_BRUSH = new SolidBrush(Color.Red);
        private Rectangle PLAYER_RECT = new Rectangle(-(PLAYER_SIZE / 2), -(PLAYER_SIZE / 2), PLAYER_SIZE, PLAYER_SIZE);

        public const int CELL_SIZE = 10;
        public Color TRANSPARENT_COLOR = Color.White;
        public int LandBlockId;
        private List<int> checkedCells = new List<int>();
        private List<string> filledCoords = new List<string>();
        public Dictionary<int, List<DungeonCell>> zLayers = new Dictionary<int, List<DungeonCell>>();
        private Dictionary<int, DungeonCell> allCells = new Dictionary<int, DungeonCell>();
        public static List<int> portalIds = new List<int>();
        public Dictionary<int, List<Portal>> zPortals = new Dictionary<int, List<Portal>>();
        private bool? isDungeon;
        private float minX = 0;
        private float maxX = 0;
        private float minY = 0;
        private float maxY = 0;
        public int dungeonWidth = 0;
        public int dungeonHeight = 0;

        public Dictionary<int, Bitmap> bitmapLayers = new Dictionary<int, Bitmap>();

        public Dungeon(int landCell) {

            LandBlockId = landCell >> 16 << 16;

            LoadCells();

            dungeonWidth = (int)(Math.Abs(maxX) + Math.Abs(minX) + CELL_SIZE);
            dungeonHeight = (int)(Math.Abs(maxY) + Math.Abs(minY) + CELL_SIZE);
        }

        internal void LoadCells() {
            try {
                int cellCount;
                FileService service = Globals.Core.Filter<FileService>();

                try {
                    cellCount = BitConverter.ToInt32(service.GetCellFile(65534 + LandBlockId), 4);
                }
                catch {
                    return;
                }

                for (uint index = 0; (long)index < (long)cellCount; ++index) {
                    int num = ((int)index + LandBlockId + 256);
                    var cell = new DungeonCell(num);
                    if (cell.CellId != 0 && !this.filledCoords.Contains(cell.GetCoords())) {
                        this.filledCoords.Add(cell.GetCoords());
                        int roundedZ = (int)Math.Round(cell.Z);
                        if (!zLayers.ContainsKey(roundedZ)) {
                            zLayers.Add(roundedZ, new List<DungeonCell>());
                        }

                        if (cell.X < minX) minX = cell.X;
                        if (cell.X > maxX) maxX = cell.X;
                        if (cell.Y < minY) minY = cell.Y;
                        if (cell.Y > maxY) maxY = cell.Y;

                        allCells.Add(num, cell);

                        zLayers[roundedZ].Add(cell);
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public bool IsDungeon() {
            if ((uint)(Globals.Core.Actions.Landcell << 16 >> 16) < 0x0100) {
                return false;
            }

            if (isDungeon.HasValue) {
                return isDungeon.Value;
            }

            bool _hasCells = false;
            bool _hasOutdoorCells = false;

            if (zLayers.Count > 0) {
                foreach (var zKey in zLayers.Keys) {
                    foreach (var cell in zLayers[zKey]) {
                        // When this value is >= 0x0100 you are inside (either in a building or in a dungeon).
                        if ((uint)(cell.CellId << 16 >> 16) < 0x0100) {
                            _hasOutdoorCells = true;
                            break;
                        }
                        else {
                            _hasCells = true;
                        }
                    }

                    if (_hasOutdoorCells) break;
                }
            }

            isDungeon = _hasCells && !_hasOutdoorCells;

            return isDungeon.Value;
        }

        public Bitmap Draw(float centerX, float centerY, float scale, int rotation, Rectangle r) {
            Bitmap drawBitmap;
            if (r.Width > 600 || r.Height > 600) {
                drawBitmap = new Bitmap(r.Width / 2, r.Height / 2, PixelFormat.Format32bppPArgb);
                scale /= 2;
            }
            else {
                drawBitmap = new Bitmap(r.Width, r.Height, PixelFormat.Format32bppPArgb);
            }
            drawBitmap.MakeTransparent();

            var drawGfx = Graphics.FromImage(drawBitmap);

            float mapDrawOffsetX = centerX;
            float mapDrawOffsetY = centerY;
            int offsetX = (int)(drawBitmap.Width / 2);
            int offsetY = (int)(drawBitmap.Height / 2);
            
            drawGfx.SmoothingMode = SmoothingMode.HighSpeed;
            drawGfx.InterpolationMode = InterpolationMode.Low;
            drawGfx.CompositingQuality = CompositingQuality.HighSpeed;
            drawGfx.Clear(Color.Transparent);
            GraphicsState gs = drawGfx.Save();

            drawGfx.TranslateTransform(offsetX, offsetY);
            drawGfx.RotateTransform(rotation);
            drawGfx.ScaleTransform(scale, scale);
            drawGfx.TranslateTransform(mapDrawOffsetX, mapDrawOffsetY);
            var portals = Globals.Core.WorldFilter.GetByObjectClass(ObjectClass.Portal);

            ColorMatrix matrix = new ColorMatrix(new float[][]{
                            new float[] {1, 0, 0, 0, 0},
                            new float[] {0, 1, 0, 0, 0},
                            new float[] {0, 0, 1, 0, 0},
                            new float[] {0, 0, 0, 1, 0},
                            new float[] {0, 0, 0, 0, 1},
                        });
            ColorMatrix visitedMatrix = new ColorMatrix(new float[][] {
                            new float[] {.3f, .3f, .3f, 0, 0},
                            new float[] {.59f, .59f, .59f, 0, 0},
                            new float[] {.11f, .11f, .11f, 0, 0},
                            new float[] {0, 0, 0, 1, 0},
                            new float[] {0, 0, 0, 0, 1}
                        });

            foreach (var zLayer in zLayers.Keys) {
                foreach (var cell in zLayers[zLayer]) {
                    var rotated = TileCache.Get(cell.EnvironmentId);
                    var x = (int)Math.Round(cell.X);
                    var y = (int)Math.Round(cell.Y);

                    if (rotated == null) continue;

                    GraphicsState gs1 = drawGfx.Save();
                    drawGfx.TranslateTransform(x, y);
                    drawGfx.RotateTransform(cell.R);

                    ImageAttributes attributes = new ImageAttributes();
                    var isVisited = false;

                    //visited cells
                    //if (Globals.Config.DungeonMaps.ShowVisitedTiles.Value && visitedTiles.Contains((uint)(cell.CellId << 16 >> 16))) {
                    //    isVisited = true;
                    //}

                    // floors above your char
                    if (Globals.Core.Actions.LocationZ - cell.Z < -3) {
                        float b = 1.0F - (float)(Math.Abs(Globals.Core.Actions.LocationZ - cell.Z) / 6) * 0.5F;
                        matrix = new ColorMatrix(new float[][]{
                            new float[] {1, 0, 0, 0, 0},
                            new float[] {0, 1, 0, 0, 0},
                            new float[] {0, 0, 1, 0, 0},
                            new float[] {0, 0, 0, b, 0},
                            new float[] {0, 0, 0, 0, 1},
                        });
                    }
                    // current floor
                    else if (Math.Abs(Globals.Core.Actions.LocationZ - cell.Z) < 3) {
                        float b = 1.0F;
                        matrix = new ColorMatrix(new float[][]{
                            new float[] {1, 0, 0, 0, 0},
                            new float[] {0, 1, 0, 0, 0},
                            new float[] {0, 0, 1, 0, 0},
                            new float[] {0, 0, 0, b, 0},
                            new float[] {0, 0, 0, 0, 1},
                        });
                    }
                    // floors below
                    else {
                        float b = 1.0F - (float)(Math.Abs(Globals.Core.Actions.LocationZ - cell.Z) / 6) * 0.4F;
                        matrix = new ColorMatrix(new float[][]{
                            new float[] {b, 0, 0, 0, 0},
                            new float[] {0, b, 0, 0, 0},
                            new float[] {0, 0, b, 0, 0},
                            new float[] {0, 0, 0, 1, 0},
                            new float[] {0, 0, 0, 0, 1},
                        });
                    }

                    if (isVisited) {
                        using (Bitmap rotatedVisited = new Bitmap(rotated)) {
                            using (var rotatedGfx = Graphics.FromImage(rotatedVisited)) {
                                attributes.SetColorMatrix(visitedMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                                rotatedGfx.DrawImage(rotated, new Rectangle(0, 0, rotated.Width, rotated.Height), 0, 0, rotated.Width, rotated.Height, GraphicsUnit.Pixel, attributes);
                                attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                                drawGfx.DrawImage(rotatedVisited, new Rectangle(-5, -5, rotatedVisited.Width + 1, rotatedVisited.Height + 1), 0, 0, rotatedVisited.Width, rotatedVisited.Height, GraphicsUnit.Pixel, attributes);
                            }
                        }
                    }
                    else {
                        attributes.SetColorMatrix(matrix);
                        drawGfx.DrawImage(rotated, new Rectangle(-5, -5, rotated.Width + 1, rotated.Height + 1), 0, 0, rotated.Width, rotated.Height, GraphicsUnit.Pixel, attributes);
                    }

                    drawGfx.RotateTransform(-cell.R);
                    drawGfx.TranslateTransform(-x, -y);
                    attributes.Dispose();
                    drawGfx.Restore(gs1);
                }
                var opacity = Math.Max(Math.Min(1 - (Math.Abs(Globals.Core.Actions.LocationZ - zLayer) / 6) * 0.4F, 1), 0) * 255;
                var portalBrush = new SolidBrush(Color.FromArgb((int)opacity, 153, 0, 204));

                // draw portal markers
                if (zPortals.ContainsKey(zLayer)) {
                    foreach (var portal in zPortals[zLayer]) {
                        drawGfx.FillEllipse(portalBrush, -(float)(portal.X + 1.5), (float)(portal.Y - 1.5), 2F, 2F);
                    }
                }

                // draw player marker
                var playerXOffset = (float)Globals.Core.Actions.LocationX - centerX;
                var playerYOffset = (float)Globals.Core.Actions.LocationY - centerY;
                drawGfx.FillRectangle(PLAYER_BRUSH, PLAYER_RECT);
                drawGfx.FillEllipse(PLAYER_BRUSH, playerXOffset, playerYOffset, 3f, 3f);

                //Util.WriteToChat($"po: {playerXOffset} {playerYOffset}");

                portalBrush.Dispose();
            }

            drawGfx.TranslateTransform(-mapDrawOffsetX, -mapDrawOffsetY);
            drawGfx.ScaleTransform(1 / scale, 1 / scale);
            
            drawGfx.RotateTransform(-rotation);

            drawGfx.Restore(gs);
            
            return drawBitmap;
        }

        public List<DungeonCell> GetCurrentCells() {
            var cells = new List<DungeonCell>();
            foreach (var zKey in zLayers.Keys) {
                foreach (var cell in zLayers[zKey]) {
                    if (-Math.Round(cell.X / 10) == Math.Round(Globals.Core.Actions.LocationX / 10) && Math.Round(cell.Y / 10) == Math.Round(Globals.Core.Actions.LocationY / 10)) {
                        cells.Add(cell);
                    }
                }
            }

            return cells;
        }

        public void AddPortal(WorldObject portalObject) {
            if (portalIds.Contains(portalObject.Id)) return;

            var portal = new Portal(portalObject);
            var portalZ = (int)Math.Floor(portal.Z / 6) * 6;

            if (!zPortals.Keys.Contains(portalZ)) {
                zPortals.Add(portalZ, new List<Portal>());
            }

            portalIds.Add(portal.Id);
            zPortals[portalZ].Add(portal);
        }
    }
}
