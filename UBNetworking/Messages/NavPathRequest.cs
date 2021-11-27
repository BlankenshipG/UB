using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [Serializable]
    public class NavPathRequest {
        public uint StartLandblock { get; set; }
        public uint EndLandblock { get; set; }
        public float StartX { get; set; }
        public float StartY { get; set; }
        public float StartZ { get; set; }
        public float EndX { get; set; }
        public float EndY { get; set; }
        public float EndZ { get; set; }

        public NavPathRequest() { }

        public NavPathRequest(float startX, float startY, float startZ, float endX, float endY, float endZ) {
            StartX = startX;
            StartY = startY;
            StartZ = startZ;
            EndX = endX;
            EndY = endY;
            EndZ = endZ;
        }
    }
}
