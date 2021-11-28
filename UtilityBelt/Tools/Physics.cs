using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using System.Text.RegularExpressions;
using UtilityBelt.Lib;
using UBLoader.Lib.Settings;
using UBNetworking.Messages;
using UBNetworking.Lib;
using Microsoft.DirectX;
using UtilityBelt.Lib.Renderer;
using UtilityBelt.Lib.Physics;
using System.Diagnostics;
using System.Drawing;

namespace UtilityBelt.Tools {
    [Name("Physics")]
    [Summary("Physics.")]
    public class Physics : ToolBase {
        private List<List<Vector3>> physicsPolys = new List<List<Vector3>>();
        private List<Polygon> drawPolys = new List<Polygon>();
        private uint landblock;

        #region Config
        [Summary("Draw physics polys (this will probably kill your fps, used for debugging)")]
        public readonly Setting<bool> DrawPhysicsPolys = new Setting<bool>(false);
        #endregion

        public Physics(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();
            DrawPhysicsPolys.Changed += DrawPhysicsPolys_Changed;
            UB.Networking.RunOnGameThread(() => {
                Start();
            });
        }

        private void DrawPhysicsPolys_Changed(object sender, SettingChangedEventArgs e) {
            if (DrawPhysicsPolys)
                DrawDebugPolys();
            else
                DestroyDebugPolys();
        }

        private void Start() {
            UB.Networking.AddMessageHandler<NavMeshGenResponse>(Handle_NavMeshGenResponse);
        }

        public bool HasPhysicsLoaded {
            get => landblock == (uint)UB.Core.Actions.Landcell >> 16 << 16 && physicsPolys.Count > 0;
        }

        #region Environment Collision Helpers
        static bool intersectSegmentTriangle(Vector3 sp, Vector3 sq, Vector3 a, Vector3 b, Vector3 c, out float t) {
            t = 0;
            var ab = b - a;
            var ac = c - a;
            var qp = sp - sq;
            // Compute triangle normal. Can be precalculated or cached if
            // intersecting multiple segments against the same triangle
            var norm = Vector3.Cross(ab, ac);

            // Compute denominator d. If d <= 0, segment is parallel to or points
            // away from triangle, so exit early
            var d = Vector3.Dot(qp, norm);
	        if (d <= 0.0f) return false;

            // Compute intersection t value of pq with plane of triangle. A ray
            // intersects iff 0 <= t. Segment intersects iff 0 <= t <= 1. Delay
            // dividing by d until intersection has been found to pierce triangle
            var ap = sp - a;
            t = Vector3.Dot(ap, norm);
	        if (t < 0.0f) return false;
	        if (t > d) return false; // For segment; exclude this code line for a ray test

            // Compute barycentric coordinate components and test if within bounds
            var e = Vector3.Cross(qp, ap);
            var v = Vector3.Dot(ac, e);

	        if ( v< 0.0f || v> d) return false;
	        var w = -Vector3.Dot(ab, e);
	        if (w< 0.0f || v + w> d) return false;
	
	        // Segment/ray intersects triangle. Perform delayed division
	        t /= d;
	
	        return true;
        }

        static long _i = 0;

        public bool RayIntersects(Ray ray, out float distance) {
            //var s = new Stopwatch();
            //s.Start();
            distance = 0;
            foreach (var t in physicsPolys) {
                for (int i = 2; i < t.Count; i++) {
                    if (intersectSegmentTriangle(ray.Origin, ray.Length, t[i], t[i - 1], t[0], out distance))
                        return true;
                }
            }
            //s.Stop();
            //if (_i++ % 300 == 0) {
            //    Logger.WriteToChat($"Took {s.ElapsedTicks / 10000.0:N4}ms to check ray intersects dungeon mesh");
            //}

            return false;
        }

        #endregion Environment Collision Helpers

        private void Handle_NavMeshGenResponse(MessageHeader header, NavMeshGenResponse res) {
            try {
                DestroyDebugPolys();
                physicsPolys.Clear();
                landblock = res.Landblock >> 16 << 16;

                foreach (var poly in res.PhysicsPolygons) {
                    var vertices = new List<Vector3>();
                    foreach (var i in poly) {
                        vertices.Add(new Vector3() {
                            X = res.Vertices[i - 1].X,
                            Y = res.Vertices[i - 1].Y,
                            Z = res.Vertices[i - 1].Z,
                        });
                    }
                    if (vertices.Count > 0) {
                        physicsPolys.Add(vertices);
                    }
                }

                if (DrawPhysicsPolys)
                    DrawDebugPolys();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        #region Debug Polys
        private void DrawDebugPolys() {
            DestroyDebugPolys();
            if (!DrawPhysicsPolys)
                return;
            
            foreach (var poly in physicsPolys) {
                    var pp = new Polygon(poly, Color.FromArgb(50, Color.Magenta), Coordinates.FromLocalPosition(landblock, 0, 0, 0)) {
                    TransformByNormalAmount = 0.001f
                };
                UB.Renderer.AddPrimitive(pp);
                drawPolys.Add(pp);
            }
        }

        private void DestroyDebugPolys() {
            foreach (var pp in drawPolys) {
                UB.Renderer.RemovePrimitive(pp);
            }
            drawPolys.Clear();
        }
        #endregion Debug Polys

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    DrawPhysicsPolys.Changed -= DrawPhysicsPolys_Changed;
                    UB.Networking.RemoveMessageHandler<NavMeshGenResponse>(Handle_NavMeshGenResponse);
                    DestroyDebugPolys();
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}
