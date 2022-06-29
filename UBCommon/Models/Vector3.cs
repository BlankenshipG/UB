namespace UBCommon.Models {
    public struct Vector3 {
        public float X;
        public float Y;
        public float Z;
        public Vector3(float x, float y, float z) {
            X = x;
            Y = y;
            Z = z;
        }
        public static Vector3 Cross(Vector3 vector1, Vector3 vector2) {
            return new Vector3(
                vector1.Y * vector2.Z - vector1.Z * vector2.Y,
                vector1.Z * vector2.X - vector1.X * vector2.Z,
                vector1.X * vector2.Y - vector1.Y * vector2.X);
        }
        public static Vector3 Normalize(Vector3 value) {
            float ls = value.X * value.X + value.Y * value.Y + value.Z * value.Z;
            float length = (float)System.Math.Sqrt(ls);
            return new Vector3(value.X / length, value.Y / length, value.Z / length);
        }

        public static Vector3 operator -(Vector3 a, Vector3 b) {
            return new Vector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }

        public override string ToString() {
            return $"Vector3({X}, {Y}, {Z})";
        }
    }
}