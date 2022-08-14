using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Interfaces {
    public interface IObjectDesc {
        byte Version { get; }
        byte PaletteCount { get; }
        byte TextureCount { get; }
        byte ModelCount { get; }
        uint Palette { get; }

        IEnumerable<ISubpalette> Subpalettes { get; }
        IEnumerable<ITextureMapChange> TMChanges { get; }
        IEnumerable<IAnimPartChange> APChanges { get; }
    }
}
