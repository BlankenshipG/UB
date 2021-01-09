using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    /// <summary>
    /// Sends a chat command to a specific client
    /// </summary>
    [ProtoContract]
    public class ChatCommandMessage : BaseMessage {
        [ProtoMember(1)]
        public int ClientId { get; set; }

        [ProtoMember(2)]
        public string Command { get; set; }

        public ChatCommandMessage() { }

        public ChatCommandMessage(int clientId, string command) {
            ClientId = clientId;
            Command = command;
        }
    }
}
