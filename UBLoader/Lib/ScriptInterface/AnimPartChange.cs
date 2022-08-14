using UBScript.Interfaces;

namespace UBLoader.Lib.ScriptInterface {
    internal class AnimPartChange : IAnimPartChange {
        public byte PartIndex { get; internal set; }

        public uint PartID { get; internal set; }
    }
}