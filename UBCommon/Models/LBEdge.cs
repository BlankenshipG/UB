using System;

namespace UBCommon.Models {
    [Serializable]
    public class LBEdge {
        public enum LBEdgeType : byte {
            Portal = 0x1,
            Run = 0x2
        }

        public uint OtherNodeId { get; set; }
        public LBEdgeType Type { get; set; }

        public Frame StartFrame { get; set; }
        public Frame DestinationFrame { get; set; }
    }
}