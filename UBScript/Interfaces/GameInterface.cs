using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon;
using UBCommon.HandlerEventArgs;
using UBScript.Enums;
using UBScript.EventArgs;

namespace UBScript.Interfaces {
    /// <summary>
    /// Interface for interacting with game clients. AC game clients can implement this interface to 
    /// allow for ubscripts support.
    /// </summary>
    public class GameInterface : IDisposable {
        private CharacterInterface _character = null;
        private uint _characterId = 0;

        /// <summary>
        /// Called when the script interface is shutting down. Do cleanup and unsubscribe from events here.
        /// </summary>
        public virtual event EventHandler<System.EventArgs> OnShutdown;

        /// <summary>
        /// Called when your character has started logging into the game.
        /// </summary>
        public virtual event EventHandler<LoginEventArgs> OnLogin;

        /// <summary>
        /// Called when your character has completely logged into the game.
        /// </summary>
        public virtual event EventHandler<LoginCompleteEventArgs> OnLoginComplete;

        /// <summary>
        /// Called when your character has logged out of the game.
        /// </summary>
        public virtual event EventHandler<System.EventArgs> OnLogout;

        /// <summary>
        /// Information / events related to the logged in character.  Will be null if your aren't logged in.
        /// </summary>
        public virtual CharacterInterface Character {
            get {
                if (_characterId == 0)
                    return null;
                else if (_character == null || _character.Id != _characterId) {
                    _character?.Dispose();
                    _character = _manager.Resolve<CharacterInterface>(new Dictionary<object, object> {
                        { "characterId", _characterId }
                    });
                }
                return _character;
            }
        }

        private WorldInterface _world = null;
        /// <summary>
        /// Information / events related to the world state. This includes all the objects in the game.
        /// </summary>
        public WorldInterface World {
            get {
                if (_characterId == 0)
                    return null;
                else if (_world == null) {
                    _world = new WorldInterface();
                }
                return _world;
            }
        }

        /// <summary>
        /// The name of the server this client is connected to
        /// </summary>
        public virtual string ServerName { get; protected set; }

        /// <summary>
        /// The account name this client is logged in as
        /// </summary>
        public virtual string AccountName { get; protected set; }

        /// <summary>
        /// Current client state
        /// </summary>
        public virtual ClientState CurrentClientState { get; protected set; }

        protected readonly MessageHandler _messageHandler;
        protected readonly ScriptManager _manager;

        public GameInterface(ScriptManager manager, MessageHandler messageHandler) {
            _manager = manager;
            _messageHandler = messageHandler;
            _messageHandler.Login_LoginCharacterSet_S2C += MessageHandler_Login_LoginCharacterSet_S2C;
            _messageHandler.Login_WorldInfo_S2C += MessageHandler_Login_WorldInfo_S2C;
            _messageHandler.Login_PlayerDescription_S2C += MessageHandler_Login_PlayerDescription_S2C;
            _messageHandler.Login_EnterGame_ServerReady_S2C += MessageHandler_Login_EnterGame_ServerReady_S2C;
            _messageHandler.Login_SendEnterWorld_C2S += MessageHandler_Login_SendEnterWorld_C2S;
            _messageHandler.Login_LogOffCharacter_S2C += MessageHandler_Login_LogOffCharacter_S2C;
            _messageHandler.Character_LoginCompleteNotification_C2S += MessageHandler_Character_LoginCompleteNotification_C2S;
        }

        #region Message Handlers
        private void MessageHandler_Character_LoginCompleteNotification_C2S(object sender, Character_LoginCompleteNotification_C2S_EventArgs e) {
            OnLoginComplete?.Invoke(this, new LoginCompleteEventArgs() {
                Id = _characterId
            });
        }

        private void MessageHandler_Login_LogOffCharacter_S2C(object sender, Login_LogOffCharacter_S2C_EventArgs e) {
            OnLogout?.Invoke(this, System.EventArgs.Empty);
            Character?.Dispose();
            //World?.Dispose();
            _characterId = 0;
        }

        private void MessageHandler_Login_SendEnterWorld_C2S(object sender, Login_SendEnterWorld_C2S_EventArgs e) {
            _characterId = e.Data.gid;
            //WorldState = new WorldState(_messageHandler);
            //CharacterState = new CharacterState(CharacterId, _messageHandler);
        }

        private void MessageHandler_Login_EnterGame_ServerReady_S2C(object sender, Login_EnterGame_ServerReady_S2C_EventArgs e) {
            OnLogin?.Invoke(this, new LoginEventArgs() {
                Id = _characterId
            });
        }

        private void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Login_WorldInfo_S2C(object sender, Login_WorldInfo_S2C_EventArgs e) {
            ServerName = e.Data.worldName;
        }

        private void MessageHandler_Login_LoginCharacterSet_S2C(object sender, Login_LoginCharacterSet_S2C_EventArgs e) {
            AccountName = e.Data.account;
            /*
            OnCharacterSelectScreen.Invoke(this, new CharacterSelectScreenEventArgs() {
                AccountName = e.Data.account,
                NumberAllowedCharacters = e.Data.numAllowedCharacters,
                Characters = e.Data.set.Select(c => new CharacterInfo() {
                    Id = c.gid,
                    Name = c.name,
                    SecondsGreyedOut = c.secondsGreyedOut
                }).ToList()
            });
            */
        }
        #endregion // Message Handlers

        /// <summary>
        /// Log text
        /// </summary>
        /// <param name="text"></param>
        public virtual void LogText(string text) {
            _manager.Resolve<ILogger>()?.Log(text, LogLevel.Info);
        }

        public void Dispose() {
            
        }
    }
}
