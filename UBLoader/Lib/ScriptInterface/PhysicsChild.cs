using UBScript.Interfaces;

namespace UBLoader.Lib.ScriptInterface {
    internal class PhysicsChild : IPhysicsChild {
        public uint ItemID { get; set; }

        public uint LocationID { get; set; }
    }
}