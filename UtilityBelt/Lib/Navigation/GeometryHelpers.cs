using SharpNav.Geometry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityBelt.Lib.Navigation {
    public class Ray {
        public Vector3 Origin { get; set; } = new Vector3();
        public Vector3 Length { get; set; } = new Vector3();
        public Vector3 Direction { get => Vector3.Normalize(Length); }

        public Ray(Vector3 origin, Vector3 length) {
            Origin = origin;
            Length = length;
        }
    }


    public static class GeometryHelpers {
        #region Environment Collision Helpers
        public static SharpNav.Geometry.Vector3 GetCentroid(SharpNav.Pathfinding.NavTile tile, SharpNav.Pathfinding.NavPoly poly) {
            var centroid = new SharpNav.Geometry.Vector3();
            for (var i = 0; i < poly.VertCount; i++) {
                centroid += tile.Verts[poly.Verts[i]];
            }

            centroid /= (float)poly.VertCount;

            return centroid;
        }

        public static bool IntersectSegmentTriangle(Vector3 sp, Vector3 sq, Vector3 a, Vector3 b, Vector3 c, out float t) {
            t = float.MaxValue;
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

            if (v < 0.0f || v > d) return false;
            var w = -Vector3.Dot(ab, e);
            if (w < 0.0f || v + w > d) return false;

            // Segment/ray intersects triangle. Perform delayed division
            t /= d;

            return true;
        }

        private static bool IntersectSegmentTriangle(Ray ray, Triangle3 triangle, out float distance) {
            distance = float.MaxValue;
            var ab = triangle.B - triangle.A;
            var ac = triangle.C - triangle.A;
            var qp = ray.Origin - ray.Length;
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
            var ap = ray.Origin - triangle.A;
            distance = Vector3.Dot(ap, norm);
            if (distance < 0.0f) return false;
            if (distance > d) return false; // For segment; exclude this code line for a ray test

            // Compute barycentric coordinate components and test if within bounds
            var e = Vector3.Cross(qp, ap);
            var v = Vector3.Dot(ac, e);

            if (v < 0.0f || v > d) return false;
            var w = -Vector3.Dot(ab, e);
            if (w < 0.0f || v + w > d) return false;

            // Segment/ray intersects triangle. Perform delayed division
            distance /= d;

            return true;
        }

        internal static bool RayIntersects(Ray ray, IEnumerable<Triangle3> triangles, out float distance) {
            var intersected = false;
            distance = float.MaxValue;

            foreach (var triangle in triangles) {
                if (IntersectSegmentTriangle(ray, triangle, out distance)) {
                    intersected = true;
                    break;
                }
            }

            return intersected;
        }

        #endregion Environment Collision Helpers

    }
}
