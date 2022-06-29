using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;
using UBCommon.Models;
using UBNetworking.Lib;

namespace UBNetworking.Messages {
    [Serializable]
    public class RouteResponse {
        public uint Id { get; set; } = 0;
        public WaypointRoute Route { get; set; } = new WaypointRoute();

        public RouteResponse() { }

        public RouteResponse(uint id, WaypointRoute route) {
            Id = id;
            Route = route;
        }
    }
}
