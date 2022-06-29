using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Models;

namespace UBNetworking.Messages {
    [Serializable]
    public class DetailedLandblockPathRequest {
        public uint Id { get; set; }
        public Frame StartFrame { get; set; }
        public Frame EndFrame { get; set; }

        public DetailedLandblockPathRequest() { }

        public DetailedLandblockPathRequest(uint id, Frame startFrame, Frame endFrame) {
            Id = id;
            StartFrame = startFrame;
            EndFrame = endFrame;
        }
    }
}
