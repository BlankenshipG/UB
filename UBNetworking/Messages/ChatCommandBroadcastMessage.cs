using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    /// <summary>
    /// Used to broadcast a chat command to all clients
    /// </summary>
    [ProtoContract]
    public class ChatCommandBroadcastMessage : BaseMessage {
        [ProtoMember(1)]
        public string Command { get; set; }

        [ProtoMember(2)]
        public int DelayMsBetweenClients { get; set; }

        [ProtoMember(3)]
        public int ClientIndex { get; set; }

        public ChatCommandBroadcastMessage() { }

        public ChatCommandBroadcastMessage(string command, int delayMsBetweenClients=0) {
            Command = command;
            DelayMsBetweenClients = delayMsBetweenClients;
        }
    }
}
