using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;

namespace UBNetworking.Messages {
    [Serializable]
    public class RouteRequest {
        public uint Id { get; set; }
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

        public List<string> QuestFlags { get; set; } = new List<string>();
        public int Level { get; set; } = 0;

        public RouteRequest() { }

        public RouteRequest(uint id, uint startLandblock, LocationType startLocationType, float startX, float startY, float startZ, uint endLandblock, LocationType endLocationType, float endX, float endY, float endZ, List<string> questFlags, int level) {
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
            QuestFlags = questFlags;
            Level = level;
        }
    }
}
