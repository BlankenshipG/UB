using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon;
using UBCommon.DataTypes;
using UBCommon.HandlerEventArgs;
using UBScript.Enums;
using UBScript.EventArgs;
using UBScript.Interfaces;

namespace UBScript.Lib {
    public class GameState : IDisposable {
        private ScriptManager _scriptManager;

        protected MessageHandler _messageHandler { get; }

        /// <summary>
        /// A list of [CharacterIdentity](xref:uid_of_the_topic)'s from the character select screen.
        /// 
        /// **Code Examples:**
        /// # [lua](#tab/lua)
        /// 
        /// <remarks><code language="lua"><![CDATA[
        /// -- loop through available characters on this account, printing their name and id
        /// for i, charIdentity in ipairs(game.CharacterSet) do
        ///   print("Found available character: ", charIdentity.name, charIdentity.guid);
        /// end
        /// ]]></code></remarks>
        /// 
        /// ***
        /// 
        /// </summary>
        public virtual List<CharacterIdentity> CharacterSet { get; private set; }

        public virtual string ServerName { get; private set; }

        public virtual uint CharacterId { get; private set; }
        public virtual CharacterState CharacterState { get; private set; }
        public virtual WorldState WorldState { get; private set; }
        public virtual string AccountName { get; private set; }
        public virtual uint NumberAllowedCharacters { get; private set; }

        private ClientState _clientState = ClientState.Initial;
        public virtual ClientState ClientState {
            get => _clientState;
            set {
                if (value != _clientState) {
                    _clientState = value;
                    OnClientStateChanged?.Invoke(this, new ClientStateChangedEventArgs(ClientState));
                }
            }
        }

        public virtual event EventHandler<ClientStateChangedEventArgs> OnClientStateChanged;

        public GameState(MessageHandler messageHandler, ScriptManager scriptManager, ILogger logger) {
            _scriptManager = scriptManager;
            _messageHandler = messageHandler;
            _messageHandler.Login_LoginCharacterSet_S2C += MessageHandler_Login_LoginCharacterSet_S2C;
            _messageHandler.Login_WorldInfo_S2C += MessageHandler_Login_WorldInfo_S2C;
            _messageHandler.Login_PlayerDescription_S2C += MessageHandler_Login_PlayerDescription_S2C;
            _messageHandler.Login_SendEnterWorld_C2S += MessageHandler_Login_SendEnterWorld_C2S;
            _messageHandler.Login_EnterGame_ServerReady_S2C += MessageHandler_Login_EnterGame_ServerReady_S2C;
            _messageHandler.Login_LogOffCharacter_S2C += MessageHandler_Login_LogOffCharacter_S2C;
            _messageHandler.Character_LoginCompleteNotification_C2S += MessageHandler_Character_LoginCompleteNotification_C2S;

            ClientState = ClientState.Game_Started;

            logger.Log("!!!! Started GameState");
        }

        #region Message Handlers
        public virtual void MessageHandler_Character_LoginCompleteNotification_C2S(object sender, Character_LoginCompleteNotification_C2S_EventArgs e) {
            ClientState = ClientState.In_Game;
        }

        public virtual void MessageHandler_Login_LogOffCharacter_S2C(object sender, Login_LogOffCharacter_S2C_EventArgs e) {
            ClientState = ClientState.Logging_Out;
            CharacterState?.Dispose();
            WorldState?.Dispose();
            CharacterId = 0;
        }

        public virtual void MessageHandler_Login_SendEnterWorld_C2S(object sender, Login_SendEnterWorld_C2S_EventArgs e) {
            CharacterId = e.Data.gid;
            ClientState = ClientState.Entering_Game;
        }

        public virtual void MessageHandler_Login_EnterGame_ServerReady_S2C(object sender, Login_EnterGame_ServerReady_S2C_EventArgs e) {
            WorldState = _scriptManager.Resolve<WorldState>(new Dictionary<object, object> {
                { typeof(MessageHandler), _messageHandler }
            });
            CharacterState = _scriptManager.Resolve<CharacterState>(new Dictionary<object, object> {
                { "characterId", CharacterId },
                { typeof(MessageHandler), _messageHandler }
            });
        }

        public virtual void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            ClientState = ClientState.PlayerDesc_Received;
        }

        public virtual void MessageHandler_Login_WorldInfo_S2C(object sender, Login_WorldInfo_S2C_EventArgs e) {
            ServerName = e.Data.worldName;
        }

        public virtual void MessageHandler_Login_LoginCharacterSet_S2C(object sender, Login_LoginCharacterSet_S2C_EventArgs e) {
            AccountName = e.Data.account;
            NumberAllowedCharacters = e.Data.numAllowedCharacters;
            CharacterSet = e.Data.set;
            ClientState = ClientState.Character_Select_Screen;
        }
        #endregion // Message Handlers

        public virtual void Dispose() {
            _messageHandler.Login_LoginCharacterSet_S2C -= MessageHandler_Login_LoginCharacterSet_S2C;
            _messageHandler.Login_WorldInfo_S2C -= MessageHandler_Login_WorldInfo_S2C;
            _messageHandler.Login_PlayerDescription_S2C -= MessageHandler_Login_PlayerDescription_S2C;
            _messageHandler.Login_EnterGame_ServerReady_S2C -= MessageHandler_Login_EnterGame_ServerReady_S2C;
            _messageHandler.Login_SendEnterWorld_C2S -= MessageHandler_Login_SendEnterWorld_C2S;
            _messageHandler.Login_LogOffCharacter_S2C -= MessageHandler_Login_LogOffCharacter_S2C;
            _messageHandler.Character_LoginCompleteNotification_C2S -= MessageHandler_Character_LoginCompleteNotification_C2S;
        }
    }
}
