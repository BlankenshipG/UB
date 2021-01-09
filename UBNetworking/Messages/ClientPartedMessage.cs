using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    /// <summary>
    /// Sent by the server when a client disconnects
    /// </summary>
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
