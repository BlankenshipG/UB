using Microsoft.DirectX;
using Microsoft.DirectX.Direct3D;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Renderer {
    public class Sphere : Primitive {
        public readonly float Radius;
        private readonly int quality;

        public Sphere(float radius, int quality, Color color, Coordinates coords) {
            this.Radius = radius;
            this.quality = quality;
            SetColor(color);
            Coordinates = coords;
        }

        public override void Initialize(Device device) {
            base.Initialize(device);
            AddSphere();
        }

        private void AddSphere() {
            var vectors = new List<Vector3>();
            var indices = new List<int>();

            Icosahedron(vectors, indices);

            for (var i = 0; i < quality; i++)
                Subdivide(vectors, indices, true);

            /// normalize vectors to "inflate" the icosahedron into a sphere.
            for (var i = 0; i < indices.Count / 3; i++) {
                var testIndicies = new List<int>();
                for (var x = 2; x >= 0; x--) {
                    var ii = (i * 3) + x;
                    vectors[indices[ii]] = Vector3.Normalize(vectors[indices[ii]]) * Radius;
                    testIndicies.Add(indices[ii]);
                }

                var centroid = new Vector3() {
                    X = (vectors[testIndicies[0]].X + vectors[testIndicies[1]].X + vectors[testIndicies[2]].X) / 3.0f,
                    Y = (vectors[testIndicies[0]].Y + vectors[testIndicies[1]].Y + vectors[testIndicies[2]].Y) / 3.0f,
                    Z = (vectors[testIndicies[0]].Z + vectors[testIndicies[1]].Z + vectors[testIndicies[2]].Z) / 3.0f
                };
                var normal = Tools.Renderer.CalculateTriSurfaceNormal(vectors[testIndicies[0]], vectors[testIndicies[1]], vectors[testIndicies[2]]);
                var wantedNormal = (new Vector3()) - centroid;
                normal.Normalize();
                wantedNormal.Normalize();

                if ((normal - wantedNormal).Length() == 0) {
                    AddTriangle(vectors[testIndicies[0]], vectors[testIndicies[1]], vectors[testIndicies[2]]);
                }
                else {
                    AddTriangle(vectors[testIndicies[2]], vectors[testIndicies[1]], vectors[testIndicies[0]]);
                }
            }
        }

        private static int GetMidpointIndex(Dictionary<string, int> midpointIndices, List<Vector3> vertices, int i0, int i1) {
            var edgeKey = string.Format("{0}_{1}", Math.Min(i0, i1), Math.Max(i0, i1));

            var midpointIndex = -1;

            if (!midpointIndices.TryGetValue(edgeKey, out midpointIndex)) {
                var v0 = vertices[i0];
                var v1 = vertices[i1];

                var midpoint = (v0 + v1);
                midpoint.X /= 2f;
                midpoint.Y /= 2f;
                midpoint.Z /= 2f;

                if (vertices.Contains(midpoint))
                    midpointIndex = vertices.IndexOf(midpoint);
                else {
                    midpointIndex = vertices.Count;
                    vertices.Add(midpoint);
                    midpointIndices.Add(edgeKey, midpointIndex);
                }
            }


            return midpointIndex;

        }

        /// <remarks>
        ///      i0
        ///     /  \
        ///    m02-m01
        ///   /  \ /  \
        /// i2---m12---i1
        /// </remarks>
        /// <param name="vectors"></param>
        /// <param name="indices"></param>
        private static void Subdivide(List<Vector3> vectors, List<int> indices, bool removeSourceTriangles) {
            var midpointIndices = new Dictionary<string, int>();

            var newIndices = new List<int>(indices.Count * 4);

            if (!removeSourceTriangles)
                newIndices.AddRange(indices);

            for (var i = 0; i < indices.Count - 2; i += 3) {
                var i0 = indices[i];
                var i1 = indices[i + 1];
                var i2 = indices[i + 2];

                var m01 = GetMidpointIndex(midpointIndices, vectors, i0, i1);
                var m12 = GetMidpointIndex(midpointIndices, vectors, i1, i2);
                var m02 = GetMidpointIndex(midpointIndices, vectors, i2, i0);

                newIndices.AddRange(
                    new[] {
                    i0,m01,m02
                    ,
                    i1,m12,m01
                    ,
                    i2,m02,m12
                    ,
                    m02,m01,m12
                    }
                    );

            }

            indices.Clear();
            indices.AddRange(newIndices);
        }

        /// <summary>
        /// create a regular icosahedron (20-sided polyhedron)
        /// </summary>
        /// <param name="primitiveType"></param>
        /// <param name="size"></param>
        /// <param name="vertices"></param>
        /// <param name="indices"></param>
        /// <remarks>
        /// You can create this programmatically instead of using the given vertex 
        /// and index list, but it's kind of a pain and rather pointless beyond a 
        /// learning exercise.
        /// </remarks>

        /// note: icosahedron definition may have come from the OpenGL red book. I don't recall where I found it. 
        private static void Icosahedron(List<Vector3> vertices, List<int> indices, float scale = 1f) {

            indices.AddRange(
                new int[]
                {
                0,4,1,
                0,9,4,
                9,5,4,
                4,5,8,
                4,8,1,
                8,10,1,
                8,3,10,
                5,3,8,
                5,2,3,
                2,7,3,
                7,10,3,
                7,6,10,
                7,11,6,
                11,0,6,
                0,1,6,
                6,1,10,
                9,0,11,
                9,11,2,
                9,2,5,
                7,2,11
                }
                .Select(i => i + vertices.Count)
            );

            var X = 0.525731112119133606f;
            var Z = 0.850650808352039932f;

            vertices.AddRange(
                new[]
                {
                new Vector3(-X, 0f, Z),
                new Vector3(X, 0f, Z),
                new Vector3(-X, 0f, -Z),
                new Vector3(X, 0f, -Z),
                new Vector3(0f, Z, X),
                new Vector3(0f, Z, -X),
                new Vector3(0f, -Z, X),
                new Vector3(0f, -Z, -X),
                new Vector3(Z, X, 0f),
                new Vector3(-Z, X, 0f),
                new Vector3(Z, -X, 0f),
                new Vector3(-Z, -X, 0f)
                }
            );
        }
    }
}
