using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBNetworking.Models;

namespace UBNetworking.Messages {
    /// <summary>
    /// All messages that the server retransmits are wrapped in this
    /// </summary>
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

        public ForwardedMessage(ClientInfo sender, BaseMessage message) {
            SenderClientId = sender == null ? 0 : sender.ClientId;
            MessageType = message.GetType().ToString().Split('.').Last();
            Message = message;
        }
    }
}
