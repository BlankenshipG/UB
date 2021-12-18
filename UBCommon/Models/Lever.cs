using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UBCommon.Models {
    [Serializable]
    public class Lever {
        public uint WeenieId { get; set; }
        public Frame Frame { get; set; } = new Frame();

        public Lever() { }

        public Lever(uint wcid, Frame frame) {
            WeenieId = wcid;
            Frame = frame;
        }

        public bool Serialize(BinaryWriter writer) {
            writer.Write(WeenieId);
            Frame.Serialize(writer);

            return true;
        }

        public bool Deserialize(BinaryReader reader) {
            WeenieId = reader.ReadUInt32();
            Frame.Deserialize(reader);

            return true;
        }
    }
}
