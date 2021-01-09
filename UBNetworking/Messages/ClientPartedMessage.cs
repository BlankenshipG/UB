using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [ProtoContract]
    public class ClientPartedMessage : BaseMessage {

        [ProtoMember(1)]
        public int ClientId { get; set; } = 0;

        public ClientPartedMessage() { }

        public ClientPartedMessage(int id) {
            ClientId = id;
        }
    }
}
