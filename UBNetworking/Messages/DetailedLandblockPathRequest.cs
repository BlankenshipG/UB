using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [Serializable]
    public class DetailedLandblockPathRequest {
        public uint Id { get; set; }
        public uint Landblock { get; set; }
        public float StartX { get; set; }
        public float StartY { get; set; }
        public float StartZ { get; set; }
        public float EndX { get; set; }
        public float EndY { get; set; }
        public float EndZ { get; set; }

        public DetailedLandblockPathRequest() { }

        public DetailedLandblockPathRequest(uint id, uint landblock, float startX, float startY, float startZ, float endX, float endY, float endZ) {
            Id = id;
            Landblock = landblock;
            StartX = startX;
            StartY = startY;
            StartZ = startZ;
            EndX = endX;
            EndY = endY;
            EndZ = endZ;
        }
    }
}
