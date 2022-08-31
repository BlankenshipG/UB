using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Interfaces {
    public struct TextureMapChange {
        public byte PartIndex { get; internal set; }

        public uint OldTexID { get; internal set; }

        public uint NewTexID { get; internal set; }
    }
}
