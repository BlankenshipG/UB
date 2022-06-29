using Microsoft.DirectX;
using Microsoft.DirectX.Direct3D;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Renderer {
    public class Polygon : Primitive {
        private List<Vector3> _vertices;
        public float TransformByNormalAmount { get; set; } = 0.0f;

        public Polygon(List<Vector3> vertices, Color color, Coordinates coords) {
            _vertices = vertices;
            SetColor(color);
            Coordinates = coords;
        }

        public override void Initialize(Device device) {
            base.Initialize(device);
            // to triangles
            for (int i = 2; i < _vertices.Count; i++) {
                var normal = Tools.Renderer.CalculateTriSurfaceNormal(_vertices[i], _vertices[i - 1], _vertices[0]);
                AddTriangle(_vertices[i] + (normal * TransformByNormalAmount), _vertices[i - 1] + (normal * TransformByNormalAmount), _vertices[0] + (normal * TransformByNormalAmount));
            }
        }
    }
}
