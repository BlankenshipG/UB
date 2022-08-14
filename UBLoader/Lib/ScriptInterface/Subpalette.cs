using UBScript.Interfaces;

namespace UBLoader.Lib.ScriptInterface {
    internal class Subpalette : ISubpalette {
        public uint Palette { get; internal set; }

        public byte Offset { get; internal set; }

        public byte NumColors { get; internal set; }
    }
}