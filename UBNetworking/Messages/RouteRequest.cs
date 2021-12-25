using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;
using UBCommon.Models;

namespace UBNetworking.Messages {
    [Serializable]
    public class RouteRequest {
        public uint Id { get; set; }
        public Frame StartFrame { get; set; } = new Frame();
        public Frame EndFrame { get; set; } = new Frame();

        public List<string> QuestFlags { get; set; } = new List<string>();
        public int Level { get; set; } = 0;

        public RouteRequest() { }

        public RouteRequest(uint id, Frame startFrame, Frame endFrame, List<string> questFlags, int level) {
            Id = id;
            StartFrame = startFrame;
            EndFrame = endFrame;
            QuestFlags = questFlags;
            Level = level;
        }
    }
}
