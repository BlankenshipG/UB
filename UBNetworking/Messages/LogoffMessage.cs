using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    /// <summary>
    /// Sent from ACClients when a character logs off
    /// </summary>
    [ProtoContract]
    public class LogoffMessage : BaseMessage {
        [ProtoMember(1)]
        public int Id { get; set; }

        [ProtoMember(2)]
        public string Name { get; set; }

        public LogoffMessage() { }

        public LogoffMessage(int id, string name) {
            Id = id;
            Name = name;
        }
    }
}
