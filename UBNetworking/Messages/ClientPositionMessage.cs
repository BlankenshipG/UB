using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    /// <summary>
    /// Sent immediately when a character is attempting to cast a spell
    /// </summary>
    [ProtoContract]
    public class ClientPositionMessage : BaseMessage {
        [ProtoMember(1)]
        public int X { get; set; }

        [ProtoMember(2)]
        public int Y { get; set; }

        public ClientPositionMessage() { }

        public ClientPositionMessage(int x, int y) {
            X = x;
            Y = y;
        }
    }
}
