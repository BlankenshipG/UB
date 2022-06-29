namespace UBCommon.Models {
    public struct Vector2 {
        public float X;
        public float Y;
        public Vector2(float x, float y) {
            X = x;
            Y = y;
        }
        public static Vector2 Normalize(Vector2 value) {
            float ls = value.X * value.X + value.Y * value.Y;
            float length = (float)System.Math.Sqrt(ls);
            return new Vector2(value.X / length, value.Y / length);
        }

        public override string ToString() {
            return $"{X}, {Y}";
        }
    }
}