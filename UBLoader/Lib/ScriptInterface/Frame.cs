using UBScript.Interfaces;

namespace UBLoader.Lib.ScriptInterface {
    public class Frame : IFrame {
        internal Vector3 _Origin { get; } = new Vector3();
        public IVector3 Origin => _Origin;

        internal Quaternion _Orientation { get; } = new Quaternion();
        public IQuaternion Orientation => _Orientation;
    }
}