using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;

namespace UBCommon.Models {
    [Serializable]
    public class Portal {
        public Frame Frame { get; set; }
        public Frame Destination { get; set; }
        public PortalBitmask Bitmask { get; set; }
        public PortalTravelType TravelType { get; set; }
        public int MinLevel { get; set; }
        public string QuestRestriction { get; set; } = "";
        public string Name { get; set; }
        public uint WeenieId { get; set; }

        public Portal() { }

        public Portal(Frame frame, Frame destination, PortalBitmask bitmask) {
            Frame = frame;
            Destination = destination;
            Bitmask = bitmask;
        }
    }
}
