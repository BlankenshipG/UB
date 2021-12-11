using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBCommon.Models {
    [Serializable]
    public class Lever {
        public uint WeenieId { get; set; }
        public Frame Frame { get; set; }

        public Lever() { }

        public Lever(uint wcid, Frame frame) {
            WeenieId = wcid;
            Frame = frame;
        }
    }
}
