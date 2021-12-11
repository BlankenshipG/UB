using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;

namespace UBCommon.Models {
    [Serializable]
    public class Door {
        public Frame Frame { get; set; }
        public DoorOpenType OpenType { get; set; }
        public int LockpickResist { get; set; }
        public Key Key { get; set; }
        public List<Lever> Levers { get; set; }

        public Door() { }

        public Door(Frame frame, DoorOpenType openType, int lpResist, Key key, List<Lever> levers) {
            Frame = frame;
            OpenType = openType;
            LockpickResist = lpResist;
            Key = key;
            Levers = levers;
        }
    }
}
