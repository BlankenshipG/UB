using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    /// <summary>
    /// Sent from ACClients when server/charlist info has been received
    /// </summary>
    [ProtoContract]
    public class ServerInfoMessage : BaseMessage {
        [ProtoMember(1)]
        public string ServerName { get; set; }

        [ProtoMember(2)]
        public string Account { get; set; }

        [ProtoMember(3)]
        public Dictionary<int, string> Characters { get; private set; } = new Dictionary<int, string>();

        public ServerInfoMessage() { }

        public ServerInfoMessage(string name, string account, Dictionary<int, string> characters) {
            ServerName = name;
            Account = account;
            Characters = characters;
        }
    }
}
