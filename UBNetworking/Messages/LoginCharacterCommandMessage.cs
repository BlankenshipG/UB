using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    /// <summary>
    /// Tells an ACClient to log in a specific character. Only works while at the character select screen.
    /// </summary>
    [ProtoContract]
    public class LoginCharacterCommandMessage : BaseMessage {
        [ProtoMember(1)]
        public int ClientId { get; set; }

        [ProtoMember(2)]
        public int CharacterId { get; set; }

        [ProtoMember(3)]
        public string CharacterName { get; set; }

        public LoginCharacterCommandMessage() { }

        public LoginCharacterCommandMessage(int clientId, int characterId, string characterName) {
            ClientId = clientId;
            CharacterId = characterId;
            CharacterName = characterName;
        }
    }
}
