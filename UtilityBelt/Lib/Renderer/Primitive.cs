using Microsoft.DirectX;
using Microsoft.DirectX.Direct3D;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Renderer {
    public class Primitive : Renderable {
        private double _lastPositionNS;
        private double _lastPositionEW;
        private double _lastPositionZ;
        private Matrix _worldCached;
        private uint _lastLandblock = 0;
        public int SelectedIndex { get; set; } = -1;

        public Matrix World {
            get {
                var currentLandblock = Camera.GetFrame().landblock;
                if (false && currentLandblock == _lastLandblock && _lastPositionEW == Coordinates.EW && _lastPositionNS == Coordinates.NS && _lastPositionZ == Coordinates.Z) {
                    return _worldCached;
                }
                var m = Matrix.Identity;
                var cameraLandblock = Camera.GetFrame().landblock;
                var targetLandblock = Geometry.GetLandblockFromCoordinates(Coordinates.EW, Coordinates.NS);
                var lbXOffset = Geometry.LandblockXDifference(cameraLandblock, targetLandblock);
                var lbYOffset = Geometry.LandblockYDifference(cameraLandblock, targetLandblock);
                var x = lbXOffset + Geometry.EWToLandblock(Coordinates.LandBlock, (float)Coordinates.EW);
                var y = lbYOffset + Geometry.NSToLandblock(Coordinates.LandBlock, (float)Coordinates.NS);
                m.Translate(x, (float)Coordinates.Z, y);
                _worldCached = m;
                _lastLandblock = currentLandblock;
                _lastPositionEW = Coordinates.EW;
                _lastPositionNS = Coordinates.NS;
                _lastPositionZ = Coordinates.Z;

                return m;
            }
        }

        public double RotateX { get; set; } = 0;
        public double RotateY { get; set; } = 0;
        public double RotateZ { get; set; } = 0;

        public Coordinates Coordinates { get; set; }

        public List<Vector3> TrianglePointList { get; } = new List<Vector3>();
        public List<Vector3> LinePointList { get; } = new List<Vector3>();

        private Color color = Color.FromArgb(120, Color.Magenta);
        private bool needsRebuild = true;
        CustomVertex.PositionColored[] dataTris;
        CustomVertex.PositionColored[] dataLines;

        public override void Initialize(Device device) {

        }

        public void SetColor(Color color) {
            this.color = color;
            needsRebuild = true;
        }

        public override void Render(float frameTime, Device device) {
            if (TrianglePointList.Count == 0 && LinePointList.Count == 0)
                return;

            if (needsRebuild) {
                dataTris = new CustomVertex.PositionColored[TrianglePointList.Count];
                for (var i = 0; i < TrianglePointList.Count; i++) {
                    var color = this.color.ToArgb();
                    dataTris[i] = new CustomVertex.PositionColored(TrianglePointList[i], color);
                }
                dataLines = new CustomVertex.PositionColored[LinePointList.Count];
                for (var i = 0; i < LinePointList.Count; i++) {
                    var color = this.color.ToArgb();
                    dataLines[i] = new CustomVertex.PositionColored(LinePointList[i], color);
                }
                needsRebuild = false;
            }

            var r = Matrix.Identity;
            r.RotateYawPitchRoll((float)RotateZ, (float)RotateX, (float)RotateY);

            device.Transform.World = r * World;
            VertexFormats vertexFormats = device.VertexFormat;
            device.VertexFormat = VertexFormats.Position | VertexFormats.Diffuse;

            if (TrianglePointList.Count > 0) {
                device.RenderState.FillMode = FillMode.Solid;
                device.DrawUserPrimitives(PrimitiveType.TriangleList, dataTris.Length / 3, dataTris);

                device.RenderState.FillMode = FillMode.WireFrame;
                device.RenderState.AntiAliasedLineEnable = true;
                device.DrawUserPrimitives(PrimitiveType.TriangleList, dataTris.Length / 3, dataTris);

                device.RenderState.FillMode = FillMode.Solid;
            }

            if (LinePointList.Count > 0) {
                device.RenderState.FillMode = FillMode.Solid;
                device.RenderState.CullMode = Cull.None;
                device.DrawUserPrimitives(PrimitiveType.LineList, dataLines.Length / 2, dataLines);
                device.RenderState.CullMode = Cull.CounterClockwise;
                device.RenderState.FillMode = FillMode.Solid;
            }

            device.VertexFormat = vertexFormats;
        }

        public override void Update(float frameTime) {

        }

        internal void AddLine(Vector3 a, Vector3 b) {
            LinePointList.Add(a);
            LinePointList.Add(b);
        }

        internal void AddTriangle(Vector3 a, Vector3 b, Vector3 c) {
            TrianglePointList.Add(a);
            TrianglePointList.Add(b);
            TrianglePointList.Add(c);
            needsRebuild = true;
        }
    }
}
