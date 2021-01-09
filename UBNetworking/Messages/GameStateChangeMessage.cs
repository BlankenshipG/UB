using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    /// <summary>
    /// Sent whenever an ACClient changes GameState
    /// </summary>
    [ProtoContract]
    public class GameStateChangeMessage : BaseMessage {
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

        public GameStateChangeMessage() {

        }

        public GameStateChangeMessage(GameStateType gameState) {
            GameState = gameState;
        }
    }
}
