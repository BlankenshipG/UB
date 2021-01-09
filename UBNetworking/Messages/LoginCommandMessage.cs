using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [ProtoContract]
    public class LoginCommandMessage : BaseMessage {
        [ProtoMember(1)]
        public int ClientId { get; set; }

        [ProtoMember(2)]
        public int CharacterId { get; set; }

        [ProtoMember(3)]
        public string CharacterName { get; set; }

        public LoginCommandMessage() { }

        public LoginCommandMessage(int clientId, int characterId, string characterName) {
            ClientId = clientId;
            CharacterId = characterId;
            CharacterName = characterName;
        }
    }
}
