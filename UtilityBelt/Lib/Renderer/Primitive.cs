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
                if (currentLandblock == _lastLandblock && _lastPositionEW != Coordinates.EW && _lastPositionNS != Coordinates.NS && _lastPositionZ != Coordinates.Z) {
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

        public Coordinates Coordinates { get; set; }

        public List<Vector3> TrianglePointList { get; } = new List<Vector3>();

        private Color triangleColor = Color.FromArgb(120, Color.Magenta);

        public override void Initialize(Device device) {

        }

        public void SetColor(Color color) {
            triangleColor = color;
        }

        public override void Render(float frameTime, Device device) {
            if (TrianglePointList.Count == 0)
                return;

            // lol... pregen this
            var data = new CustomVertex.PositionColored[TrianglePointList.Count];
            for (var i = 0; i < TrianglePointList.Count; i++) {
                var color = triangleColor.ToArgb();
                if (Math.Floor(i / 3f) == SelectedIndex)
                    color = Color.FromArgb(255, Color.White).ToArgb();
                data[i] = new CustomVertex.PositionColored(TrianglePointList[i], color);
            }

            using (var stateBlock = new StateBlock(device, StateBlockType.All)) {
                stateBlock.Capture();
                device.Transform.World = World;
                VertexFormats vertexFormats = device.VertexFormat;
                device.VertexFormat = VertexFormats.Position | VertexFormats.Diffuse;
                
                device.RenderState.FillMode = FillMode.Solid;
                device.DrawUserPrimitives(PrimitiveType.TriangleList, data.Length / 3, data);

                device.RenderState.FillMode = FillMode.WireFrame;
                device.RenderState.AntiAliasedLineEnable = true;
                device.DrawUserPrimitives(PrimitiveType.TriangleList, data.Length / 3, data);

                device.VertexFormat = vertexFormats;
                stateBlock.Apply();
            }
        }

        public override void Update(float frameTime) {

        }

        internal void AddTriangle(Vector3 a, Vector3 b, Vector3 c) {
            TrianglePointList.Add(c);
            TrianglePointList.Add(b);
            TrianglePointList.Add(a);
        }
    }
}
