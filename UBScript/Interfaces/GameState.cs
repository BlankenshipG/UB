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

namespace UBScript.Interfaces {
    public class GameState : IDisposable {
        private WeakReference _scriptManagerRef;
        private ScriptManager _scriptManager => (ScriptManager)_scriptManagerRef.Target;

        protected MessageHandler _messageHandler { get; }

        private ILogger _log;

        private ClientState _clientState = ClientState.Initial;

        /// <summary>
        /// Fired when client state changes. See [ClientState](xref:UBScript.Enums.ClientState) for a list of valid states.
        /// </summary>
        public virtual event EventHandler<StateChangedEventArgs> OnClientStateChanged;

        /// <summary>
        /// When the last tick happened
        /// </summary>
        public DateTime LastTick { get; private set; } = DateTime.UtcNow;

        /// <summary>
        /// A list of [CharacterIdentity](xref:UBCommon.DataTypes.CharacterIdentity)'s available on the character select screen.
        /// 
        /// **Code Examples:**
        /// # [lua](#tab/lua)
        /// 
        /// <remarks><code language="lua"><![CDATA[
        /// -- loop through available characters on this account, printing their name and id
        /// for i, charIdentity in ipairs(game.CharacterSet) do
        ///   print("Found available character: ", charIdentity.name, charIdentity.id);
        /// end
        /// ]]></code></remarks>
        /// 
        /// # [csharp](#tab/csharp)
        /// 
        /// <remarks><code language="csharp"><![CDATA[
        /// // loop through available characters on this account, printing their name and id
        /// foreach (var charIdentity in GameState.CharacterSet) {
        ///    Console.WriteLine("Found available character: {charIdentity.name} {charIdentity.id}");
        /// }
        /// ]]></code></remarks>
        /// 
        /// ***
        /// 
        /// </summary>
        public virtual IEnumerable<CharacterIdentity> CharacterSet { get; set; } = new List<CharacterIdentity>();

        /// <summary>
        /// The name of this server
        /// </summary>
        public virtual string ServerName { get; private set; } = "";

        /// <summary>
        /// The weenie id of the currently logged in character. 0 if not logged in.
        /// </summary>
        public virtual uint CharacterId { get; private set; } = 0;

        /// <summary>
        /// Information about the currently logged in character
        /// </summary>
        public virtual CharacterState Character { get; private set; } = null;

        /// <summary>
        /// Information about the game world
        /// </summary>
        public virtual WorldState WorldState { get; private set; } = null;

        /// <summary>
        /// The name of the account this client is connected as
        /// </summary>
        public virtual string AccountName { get; private set; } = "";

        /// <summary>
        /// Maximum number of allowed characters on this server
        /// </summary>
        public virtual uint MaxCharacters { get; private set; } = 0;

        /// <summary>
        /// The current state of the client. Use this to check if you are logged in
        /// </summary>
        public virtual ClientState State {
            get => _clientState;
            set {
                if (value != _clientState) {
                    _clientState = value;
                    OnClientStateChanged?.Invoke(this, new StateChangedEventArgs(State));
                }
            }
        }

        /// <summary>
        /// Client actions
        /// </summary>
        public virtual ClientActions Actions { get; } = null;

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

            State = ClientState.Game_Started;
        }

        /// <summary>
        /// Should be called once per game frame. (Not by scripts, the script manager does this)
        /// </summary>
        public void Tick() {
            if (DateTime.UtcNow - LastTick > TimeSpan.FromSeconds(1)) {
                LastTick = DateTime.UtcNow;
                WorldState?.Tick();
                Character?.Tick();
            }
        }

        #region Message Handlers
        protected virtual void MessageHandler_Character_LoginCompleteNotification_C2S(object sender, Character_LoginCompleteNotification_C2S_EventArgs e) {
            // this gets fired every time you exit portal space, not just after logging in
            if (State != ClientState.In_Game)
                State = ClientState.In_Game;
        }

        protected virtual void MessageHandler_Login_LogOffCharacter_S2C(object sender, Login_LogOffCharacter_S2C_EventArgs e) {
            State = ClientState.Logging_Out;
            Character?.Dispose();
            WorldState?.Dispose();
            CharacterId = 0;
            Character = null;
            WorldState = null;
        }

        protected virtual void MessageHandler_Login_SendEnterWorld_C2S(object sender, Login_SendEnterWorld_C2S_EventArgs e) {
            try {
                Character?.Dispose();
                WorldState?.Dispose();

                CharacterId = e.Data.gid;
                State = ClientState.Entering_Game;

                Character = _scriptManager.Resolve<CharacterState>(new Dictionary<object, object> {
                    { "characterId", CharacterId }
                });
                WorldState = _scriptManager.Resolve<WorldState>(new Dictionary<object, object> {
                    { typeof(MessageHandler), _messageHandler }
                });
            }
            catch (Exception ex) { _log.Log(ex); }
        }

        protected void _messageHandler_Login_CreatePlayer_S2C(object sender, Login_CreatePlayer_S2C_EventArgs e) {

        }

        protected virtual void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            State = ClientState.PlayerDesc_Received;
        }

        protected virtual void MessageHandler_Login_WorldInfo_S2C(object sender, Login_WorldInfo_S2C_EventArgs e) {
            ServerName = e.Data.worldName;
        }

        protected virtual void MessageHandler_Login_LoginCharacterSet_S2C(object sender, Login_LoginCharacterSet_S2C_EventArgs e) {
            AccountName = e.Data.account;
            MaxCharacters = e.Data.numAllowedCharacters;
            CharacterSet = e.Data.set.ToList();
            State = ClientState.Character_Select_Screen;
        }
        #endregion // Message Handlers

        /// <summary>
        /// Cleans up. Only the script manager should call this, not individual scripts.
        /// </summary>
        public virtual void Dispose() {
            _messageHandler.Login_LoginCharacterSet_S2C -= MessageHandler_Login_LoginCharacterSet_S2C;
            _messageHandler.Login_WorldInfo_S2C -= MessageHandler_Login_WorldInfo_S2C;
            _messageHandler.Login_PlayerDescription_S2C -= MessageHandler_Login_PlayerDescription_S2C;
            _messageHandler.Login_CreatePlayer_S2C -= _messageHandler_Login_CreatePlayer_S2C;
            _messageHandler.Login_SendEnterWorld_C2S -= MessageHandler_Login_SendEnterWorld_C2S;
            _messageHandler.Login_LogOffCharacter_S2C -= MessageHandler_Login_LogOffCharacter_S2C;
            _messageHandler.Character_LoginCompleteNotification_C2S -= MessageHandler_Character_LoginCompleteNotification_C2S;

            Character?.Dispose();
            WorldState?.Dispose();
            CharacterId = 0;
            Character = null;
            WorldState = null;
        }
    }
}
