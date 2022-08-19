using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon;
using UBCommon.HandlerEventArgs;
using UBScript.Enums;
using UBScript.EventArgs;
using UBScript.Lib;

namespace UBScript.Interfaces {
    /// <summary>
    /// Interface for interacting with game clients. AC game clients can implement this interface to 
    /// allow for ubscripts support.
    /// </summary>
    public class GameInterface : IDisposable {
        private WorldInterface _world = null;
        private readonly GameState _gameState;
        private readonly ScriptContext _context;
        private readonly ILogger _log;
        private readonly MessageHandler _messageHandler;
        private readonly ScriptManager _manager;
        private readonly IClientActions _actions;

        /// <summary>
        /// Called when the script interface is shutting down. Do cleanup and unsubscribe from events here.
        /// </summary>
        public event EventHandler<System.EventArgs> OnShutdown;

        /// <summary>
        /// Called when your character has started logging into the game.
        /// </summary>
        public event EventHandler<LoginEventArgs> OnLogin;

        /// <summary>
        /// Called when your character has completely logged into the game.
        /// </summary>
        public event EventHandler<LoginEventArgs> OnLoginComplete;

        /// <summary>
        /// Called when your character has logged out of the game.
        /// </summary>
        public event EventHandler<System.EventArgs> OnLogout;

        /// <summary>
        /// Called when client state changes.
        /// </summary>
        public event EventHandler<ClientStateChangedEventArgs> OnClientStateChanged;

        /// <summary>
        /// Information / events related to the world state. This includes all the objects in the game.
        /// </summary>
        public WorldInterface World {
            get {
                if (_gameState.CharacterId == 0)
                    return null;
                else if (_world == null || _world.Character.Id != _gameState.CharacterId) {
                    if (_world != null) {
                        _world.Dispose();
                    }
                    _world = _manager.Resolve<WorldInterface>();
                }
                return _world;
            }
        }

        /// <summary>
        /// Message Handler. Exposes all network message events.
        /// </summary>
        public virtual MessageHandler Messages => _messageHandler;

        /// <summary>
        /// Client actions
        /// </summary>
        public virtual IClientActions Actions => _actions;

        /// <summary>
        /// The name of the server this client is connected to
        /// </summary>
        public virtual string ServerName => _gameState.ServerName;

        /// <summary>
        /// The account name this client is logged in as
        /// </summary>
        public virtual string AccountName => _gameState.AccountName;

        /// <summary>
        /// Current client state
        /// </summary>
        public virtual ClientState CurrentClientState { get; protected set; }

        public GameInterface(ScriptManager manager, GameState gameState, ILogger logger, MessageHandler messageHandler, ScriptContext context, IClientActions actions) {
            _context = context;
            _log = logger;
            _messageHandler = messageHandler;
            _manager = manager;
            _gameState = gameState;
            _actions = actions;

            _gameState.OnClientStateChanged += _gameState_OnClientStateChanged;
        }

        private void _gameState_OnClientStateChanged(object sender, ClientStateChangedEventArgs e) {
            try {
                try {
                    OnClientStateChanged?.Invoke(this, e);
                }
                catch (Exception ex) { _log.Log(ex); }
                switch (e.NewState) {
                    case ClientState.PlayerDesc_Received:
                        OnLogin?.Invoke(this, new LoginEventArgs(World.Character.Id, AccountName));
                        break;
                    case ClientState.In_Game:
                        OnLoginComplete?.Invoke(this, new LoginEventArgs(World.Character.Id, AccountName));
                        break;
                    case ClientState.Logging_Out:
                        OnLogout?.Invoke(this, System.EventArgs.Empty);
                        break;
                }
            }
            catch (Exception ex) { _log.Log(ex); }
        }

        public virtual void Dispose() {
            try {
                OnShutdown?.Invoke(this, System.EventArgs.Empty);
            }
            catch (Exception ex) { _log.Log(ex); }

            _gameState.OnClientStateChanged -= _gameState_OnClientStateChanged;
        }
    }
}
