using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UBCommon.Enums;

namespace UBCommon.Models {
    [Serializable]
    public class Portal {
        public uint WeenieId { get; set; }
        public string Name { get; set; }
        public Frame Frame { get; set; } = new Frame();
        public Frame Destination { get; set; } = new Frame();
        public PortalBitmask Bitmask { get; set; }
        public PortalTravelType TravelType { get; set; }
        public UseRequirements Requirements { get; set; } = new UseRequirements();

        public Portal() { }

        public Portal(Frame frame, Frame destination, PortalBitmask bitmask) {
            Frame = frame;
            Destination = destination;
            Bitmask = bitmask;
        }

        public bool Serialize(BinaryWriter writer) {
            writer.Write(WeenieId);
            writer.Write(Name);
            writer.Write((ushort)Bitmask);
            writer.Write((byte)TravelType);
            Frame.Serialize(writer);
            Destination.Serialize(writer);
            Requirements.Serialize(writer);

            return true;
        }

        public bool Deserialize(BinaryReader reader) {
            WeenieId = reader.ReadUInt32();
            Name = reader.ReadString();
            Bitmask = (PortalBitmask)reader.ReadUInt16();
            TravelType = (PortalTravelType)reader.ReadByte();
            Frame.Deserialize(reader);
            Destination.Deserialize(reader);
            Requirements.Deserialize(reader);

            return true;
        }
    }
}
