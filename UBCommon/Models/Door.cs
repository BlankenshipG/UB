using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UBCommon.Enums;

namespace UBCommon.Models {
    [Serializable]
    public class Door {
        public uint WeenieId { get; set; }
        public Frame Frame { get; set; } = new Frame();
        public DoorOpenType OpenType { get; set; }
        public int LockpickResist { get; set; }
        public Key Key { get; set; } = new Key();
        public List<Lever> Levers { get; set; } = new List<Lever>();

        public Door() { }

        public Door(Frame frame, DoorOpenType openType, int lpResist, Key key, List<Lever> levers) {
            Frame = frame;
            OpenType = openType;
            LockpickResist = lpResist;
            Key = key;
            Levers = levers;
        }

        public bool Serialize(BinaryWriter writer) {
            writer.Write(WeenieId);
            Frame.Serialize(writer);
            writer.Write((byte)OpenType);
            writer.Write(LockpickResist);
            Key.Serialize(writer);

            writer.Write((uint)Levers.Count);
            foreach (var lever in Levers) {
                lever.Serialize(writer);
            }

            return true;
        }

        public bool Deserialize(BinaryReader reader) {
            WeenieId = reader.ReadUInt32();
            Frame.Deserialize(reader);
            OpenType = (DoorOpenType)reader.ReadByte();
            LockpickResist = reader.ReadInt32();
            Key.Deserialize(reader);

            var leverCount = reader.ReadUInt32();
            for (var i = 0; i < leverCount; i++) {
                var lever = new Lever();
                lever.Deserialize(reader);
                Levers.Add(lever);
            }

            return true;
        }
    }
}
