using UBScript.Interfaces;

namespace UBLoader.Lib.ScriptInterface {
    internal class TextureMapChange : ITextureMapChange {
        public byte PartIndex { get; internal set; }

        public uint OldTexID { get; internal set; }

        public uint NewTexID { get; internal set; }
    }
}