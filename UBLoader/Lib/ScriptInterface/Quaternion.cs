using UBScript.Interfaces;

namespace UBLoader.Lib.ScriptInterface {
    internal class Quaternion : IQuaternion {
        public float W { get; set; }

        public float X { get; set; }

        public float Y { get; set; }

        public float Z { get; set; }
    }
}