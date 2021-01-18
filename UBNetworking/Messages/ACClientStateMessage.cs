using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [ProtoContract]
    public class ACClientStateMessage : BaseMessage {
        public enum GameStateType {
            Initial = 0,
            Game_Started = 1,
            Character_Select_Screen = 2,
            Creating_Character = 3,
            Entering_Game = 4,
            PlayerDesc_Received = 5,
            In_Game = 6,
            Logging_Out = 7,
            Disconnected = 8
        }

        [ProtoMember(1)]
        public GameStateType GameState { get; set; } = 0;

        [ProtoMember(2)]
        public string WorldName { get; set; }

        [ProtoMember(3)]
        public Dictionary<int, string> Characters { get; set; }

        [ProtoMember(4)]
        public int CurrentCharacter { get; set; }

        public ACClientStateMessage() {

        }

        public ACClientStateMessage(GameStateType gameState) {
            GameState = gameState;
        }
    }
}
