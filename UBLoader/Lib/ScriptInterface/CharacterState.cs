using ACMessageDefs;
using ACMessageDefs.HandlerEventArgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;

namespace UBLoader.Lib.ScriptInterface {
    public class CharacterState : IDisposable {
        public uint CharacterId { get; }
        public string CharacterName { get; private set; }
        public CharacterOptions1 CharacterOptions1 { get; private set; }

        private MessageHandler messageHandler;

        public CharacterState(uint characterId, MessageHandler messageHandler) {
            CharacterId = characterId;
            this.messageHandler = messageHandler;

            messageHandler.Login_PlayerDescription_S2C += MessageHandler_Login_PlayerDescription_S2C;
        }

        private void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            CharacterOptions1 = (CharacterOptions1)e.Data.playerModule.options;
        }

        public void Dispose() {
            messageHandler.Login_PlayerDescription_S2C -= MessageHandler_Login_PlayerDescription_S2C;
        }
    }
}
