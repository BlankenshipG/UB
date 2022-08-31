using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon;
using UBCommon.DataTypes;
using UBCommon.HandlerEventArgs;
using UBCommon.Lib;
using UBScript.Enums;
using UBScript.EventArgs;
using UBScript.Interfaces;

namespace UBScript.Lib {
    public class GameState : IDisposable {
        private WeakReference _scriptManagerRef;
        private ScriptManager _scriptManager => (ScriptManager)_scriptManagerRef.Target;

        protected MessageHandler _messageHandler { get; }

        private ILogger _log;

        private ClientState _clientState = ClientState.Initial;
        private DateTime _lastTick = DateTime.UtcNow;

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
        public virtual uint MaxCharacters { get; private set; }
        public virtual ClientState ClientState {
            get => _clientState;
            set {
                if (value != _clientState) {
                    _clientState = value;
                    OnClientStateChanged?.Invoke(this, new ClientStateChangedEventArgs(ClientState));
                }
            }
        }

        public virtual ClientActions Actions { get; }

        public virtual event EventHandler<ClientStateChangedEventArgs> OnClientStateChanged;

        public GameState(MessageHandler messageHandler, ScriptManager scriptManager, ILogger logger) {
            _scriptManagerRef = new WeakReference(scriptManager);
            _messageHandler = messageHandler;
            _log = logger;

            Actions = _scriptManager.Resolve<ClientActions>();

            _messageHandler.Login_LoginCharacterSet_S2C += MessageHandler_Login_LoginCharacterSet_S2C;
            _messageHandler.Login_WorldInfo_S2C += MessageHandler_Login_WorldInfo_S2C;
            _messageHandler.Login_PlayerDescription_S2C += MessageHandler_Login_PlayerDescription_S2C;
            _messageHandler.Login_SendEnterWorld_C2S += MessageHandler_Login_SendEnterWorld_C2S;
            _messageHandler.Login_CreatePlayer_S2C += _messageHandler_Login_CreatePlayer_S2C;
            _messageHandler.Login_LogOffCharacter_S2C += MessageHandler_Login_LogOffCharacter_S2C;
            _messageHandler.Character_LoginCompleteNotification_C2S += MessageHandler_Character_LoginCompleteNotification_C2S;

            ClientState = ClientState.Game_Started;
        }

        public void Tick() {
            if (DateTime.UtcNow - _lastTick > TimeSpan.FromSeconds(1)) {
                _lastTick = DateTime.UtcNow;
                WorldState?.Tick();
                CharacterState?.Tick();
            }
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
            CharacterState = null;
            WorldState = null;
        }

        public virtual void MessageHandler_Login_SendEnterWorld_C2S(object sender, Login_SendEnterWorld_C2S_EventArgs e) {
            try {
                CharacterState?.Dispose();
                WorldState?.Dispose();

                CharacterId = e.Data.gid;
                ClientState = ClientState.Entering_Game;

                WorldState = _scriptManager.Resolve<WorldState>(new Dictionary<object, object> {
                    { typeof(MessageHandler), _messageHandler }
                });
                CharacterState = _scriptManager.Resolve<CharacterState>(new Dictionary<object, object> {
                    { "characterId", CharacterId }
                });
            }
            catch (Exception ex) { _log.Log(ex); }
        }

        private void _messageHandler_Login_CreatePlayer_S2C(object sender, Login_CreatePlayer_S2C_EventArgs e) {

        }

        public virtual void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            ClientState = ClientState.PlayerDesc_Received;
        }

        public virtual void MessageHandler_Login_WorldInfo_S2C(object sender, Login_WorldInfo_S2C_EventArgs e) {
            ServerName = e.Data.worldName;
        }

        public virtual void MessageHandler_Login_LoginCharacterSet_S2C(object sender, Login_LoginCharacterSet_S2C_EventArgs e) {
            AccountName = e.Data.account;
            MaxCharacters = e.Data.numAllowedCharacters;
            CharacterSet = e.Data.set;
            ClientState = ClientState.Character_Select_Screen;
        }
        #endregion // Message Handlers

        public virtual void Dispose() {
            _messageHandler.Login_LoginCharacterSet_S2C -= MessageHandler_Login_LoginCharacterSet_S2C;
            _messageHandler.Login_WorldInfo_S2C -= MessageHandler_Login_WorldInfo_S2C;
            _messageHandler.Login_PlayerDescription_S2C -= MessageHandler_Login_PlayerDescription_S2C;
            _messageHandler.Login_CreatePlayer_S2C -= _messageHandler_Login_CreatePlayer_S2C;
            _messageHandler.Login_SendEnterWorld_C2S -= MessageHandler_Login_SendEnterWorld_C2S;
            _messageHandler.Login_LogOffCharacter_S2C -= MessageHandler_Login_LogOffCharacter_S2C;
            _messageHandler.Character_LoginCompleteNotification_C2S -= MessageHandler_Character_LoginCompleteNotification_C2S;

            CharacterState?.Dispose();
            WorldState?.Dispose();
            CharacterId = 0;
            CharacterState = null;
            WorldState = null;
        }
    }
}
