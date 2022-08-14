using System.Collections.Generic;
using UBScript.Interfaces;

namespace UBLoader.Lib.ScriptInterface {
    internal class RestrictionDB : IRestrictionDB {
        public uint Version { get; set; }

        public uint Bitmask { get; set; }

        public uint MonarchID { get; set; }

        internal Dictionary<uint, uint> _Table { get; } = new Dictionary<uint, uint>();
        public IDictionary<uint, uint> Table => _Table;
    }
}