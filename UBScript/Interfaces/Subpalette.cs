using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Interfaces {
    public struct Subpalette {
        public uint Palette { get; internal set; }

        public byte Offset { get; internal set; }

        public byte NumColors { get; internal set; }
    }
}
