using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [ProtoContract]
    public class ClientInitMessage : BaseMessage {
        public enum ClientTypeEnum {
            Unknown = 0,
            ACClient = 1,
            Launcher = 2,
        }

        [ProtoMember(1)]
        public int ClientId { get; set; } = 0;

        [ProtoMember(2)]
        public string ClientName { get; set; }

        [ProtoMember(3)]
        public ClientTypeEnum ClientType { get; set; } = ClientTypeEnum.Unknown;

        [ProtoMember(4)]
        public int Hwnd { get; private set; }

        [ProtoMember(5)]
        public Dictionary<int, string> Characters { get; private set; } = new Dictionary<int, string>();

        public ClientInitMessage() { }

        public ClientInitMessage(int id, int hwnd, string clientName, ClientTypeEnum clientType, Dictionary<int, string> characters) {
            ClientId = id;
            Hwnd = hwnd;
            ClientName = clientName;
            ClientType = clientType;
            Characters = characters;
        }
    }
}
