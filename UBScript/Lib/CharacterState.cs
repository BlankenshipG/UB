using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon;
using UBCommon.Enums;
using UBCommon.HandlerEventArgs;

namespace UBScript.Lib {
    public class CharacterState : IDisposable {
        public uint CharacterId { get; }

        public CharacterOptions1 CharacterOptions1 { get; private set; }

        private readonly MessageHandler messageHandler;
        private readonly GameState gameState;

        public CharacterState(uint characterId, MessageHandler messageHandler, GameState gameState) {
            CharacterId = characterId;
            this.messageHandler = messageHandler;
            this.gameState = gameState;
            messageHandler.Login_PlayerDescription_S2C += MessageHandler_Login_PlayerDescription_S2C;
        }

        private void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            CharacterOptions1 = e.Data.playerModule.options;
        }

        public void Dispose() {
            messageHandler.Login_PlayerDescription_S2C -= MessageHandler_Login_PlayerDescription_S2C;
        }
    }
}
