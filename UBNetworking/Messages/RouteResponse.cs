using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;
using UBNetworking.Lib;

namespace UBNetworking.Messages {
    [Serializable]
    public class RouteResponse {
        public enum RouteStatus : byte {
            Impossible = 0x00,
            NoStartFound = 0x01,
            NoEndFound = 0x02,

            Success = 0xFF
        }

        public uint Id { get; set; }
        public RouteStatus Status { get; set; }
        public uint StartLandblock { get; set; }
        public LocationType StartLocationType { get; set; }
        public float StartX { get; set; }
        public float StartY { get; set; }
        public float StartZ { get; set; }
        public uint EndLandblock { get; set; }
        public LocationType EndLocationType { get; set; }
        public float EndX { get; set; }
        public float EndY { get; set; }
        public float EndZ { get; set; }
        public List<Waypoint> Waypoints {get; set;} = new List<Waypoint>();

        public RouteResponse() { }

        public RouteResponse(uint id, uint startLandblock, LocationType startLocationType, float startX, float startY, float startZ, uint endLandblock, LocationType endLocationType, float endX, float endY, float endZ, List<Waypoint> waypoints) {
            Id = id;
            StartLandblock = startLandblock;
            StartLocationType = startLocationType;
            StartX = startX;
            StartY = startY;
            StartZ = startZ;
            EndLandblock = endLandblock;
            EndLocationType = endLocationType;
            EndX = endX;
            EndY = endY;
            EndZ = endZ;
            Waypoints = waypoints;
        }
    }
}
