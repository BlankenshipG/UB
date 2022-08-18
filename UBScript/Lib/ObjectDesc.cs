using System.Collections.Generic;
using UBCommon.DataTypes;
using UBScript.Interfaces;

namespace UBScript.Lib {
    public class ObjectDesc : IObjectDesc {
        public byte Version { get; set; }

        public byte PaletteCount { get; set; }

        public byte TextureCount { get; set; }

        public byte ModelCount { get; set; }

        public uint Palette { get; set; }

        public List<Subpalette> _Subpallettes { get; } = new List<Subpalette>();
        public IEnumerable<ISubpalette> Subpalettes => (IEnumerable<ISubpalette>)_Subpallettes;

        public List<TextureMapChange> _TMChanges { get; } = new List<TextureMapChange>();
        public IEnumerable<ITextureMapChange> TMChanges => (IEnumerable<ITextureMapChange>)_TMChanges;

        public List<AnimPartChange> _APChanges { get; } = new List<AnimPartChange>();
        public IEnumerable<IAnimPartChange> APChanges => (IEnumerable<IAnimPartChange>)_APChanges;
    }
}