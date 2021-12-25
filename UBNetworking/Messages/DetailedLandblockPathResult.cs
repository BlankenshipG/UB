using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Models;
using UBNetworking.Lib;

namespace UBNetworking.Messages {
    [Serializable]
    public class DetailedLandblockPathResult {
        public uint Id { get; set; }
        public WaypointRoute Route { get; set; }

        public DetailedLandblockPathResult() { }

        public DetailedLandblockPathResult(uint id, WaypointRoute route) {
            Id = id;
            Route = route;
        }
    }
}
