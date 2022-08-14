using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Interfaces {
    public interface IRestrictionDB {
        uint Version { get; }
        uint Bitmask { get; }
        uint MonarchID { get; }
        IDictionary<uint, uint> Table { get; }
    }
}
