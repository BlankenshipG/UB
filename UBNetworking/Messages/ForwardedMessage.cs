using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [ProtoContract]
    public class ForwardedMessage {
        [ProtoMember(1)]
        public int SenderClientId { get; set; }

        [ProtoMember(2)]
        public string MessageType { get; set; }

        [ProtoMember(3)]
        public BaseMessage Message { get; set; }

        public ForwardedMessage() {
        }

        public ForwardedMessage(ClientInfo sender, string type, BaseMessage message) {
            SenderClientId = sender.ClientId;
            MessageType = type;
            Message = message;
        }
    }
}
