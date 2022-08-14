using System.Collections.Generic;
using UBScript.Interfaces;

namespace UBLoader.Lib.ScriptInterface {
    internal class ObjectDesc : IObjectDesc {
        public byte Version { get; set; }

        public byte PaletteCount { get; set; }

        public byte TextureCount { get; set; }

        public byte ModelCount { get; set; }

        public uint Palette { get; set; }

        internal List<Subpalette> _Subpallettes { get; } = new List<Subpalette>();
        public IEnumerable<ISubpalette> Subpalettes => (IEnumerable<ISubpalette>)_Subpallettes;

        internal List<TextureMapChange> _TMChanges { get; } = new List<TextureMapChange>();
        public IEnumerable<ITextureMapChange> TMChanges => (IEnumerable<ITextureMapChange>)_TMChanges;

        internal List<AnimPartChange> _APChanges { get; } = new List<AnimPartChange>();
        public IEnumerable<IAnimPartChange> APChanges => (IEnumerable<IAnimPartChange>)_APChanges;
    }
}