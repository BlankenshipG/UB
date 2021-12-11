using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBCommon.Models {
    public class Polygon2d {
        public List<Vector2> Vertices { get; } = new List<Vector2>();
        public List<int> Indices { get; } = new List<int>();

        public List<Vector2> Points { get => Indices.Select(i => Vertices[i]).ToList(); }

        public bool CCW { get => SignedArea() > 0; }
        public bool CC { get => SignedArea() < 0; }
        public string Color { get; }
        public ushort Lbid { get; }

        public Polygon2d(List<Vector2> vertices, string color, ushort lbid) {
            foreach (var vertice in vertices) {
                var nv = new Vector2(vertice.X, (255 * 192f) - vertice.Y);
                var index = Vertices.IndexOf(nv);
                if (index != -1) {
                    Indices.Add(index);
                }
                else {
                    Vertices.Add(nv);
                    Indices.Add(Vertices.Count - 1);
                }
            }
            Color = color;
            Lbid = lbid;
        }

        private float SignedArea() {
            float signedArea = 0;
            for (var i =0; i < Indices.Count; i++) {
                Vector2 v1 = Vertices[Indices[i]];
                Vector2 v2;
                if (i == Indices.Count - 1) {
                    v2 = Vertices[Indices[0]];
                }
                else {
                    v2 = Vertices[Indices[i + 1]];
                }

                signedArea += (v1.X * v2.Y - v2.X * v1.Y);
            }

            return signedArea / 2f;
        }
    }
}
