using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript;
using UBScript.Enums;
using UBScript.EventArgs;
using UBScript.Interfaces;
using UBCommon.HandlerEventArgs;

namespace UBLoader.Lib.ScriptInterface {
    public class ACGameInterface : GameInterface {
        private GameState _gameState => FilterCore.GameState;

        private ACCharacterInterface _character = null;

        public override ICharacterInterface Character {
            get {
                if (_gameState.CharacterId == 0)
                    return null;
                else if (_character == null || _character.Id != _gameState.CharacterId) {
                    _character?.Dispose();
                    _character = new ACCharacterInterface(_gameState.CharacterId, _gameState);
                }
                return _character;
            }
        }

        public override string ServerName => _gameState.ServerName;
        public override string AccountName => _gameState.AccountName;

        public override ClientState CurrentClientState => _gameState.CurrentState;

        private ACWorldInterface _world = null;
        public IWorldInterface World {
            get {
                if (_gameState.CharacterId == 0)
                    return null;
                else if (_world == null) {
                    _world = new ACWorldInterface();
                }
                return _world;
            }
        }

        //public override event EventHandler<CharacterSelectScreenEventArgs> OnCharacterSelectScreen;
        public override event EventHandler<LoginEventArgs> OnLogin;
        public override event EventHandler<LoginCompleteEventArgs> OnLoginComplete;
        public override event EventHandler<EventArgs> OnLogout;
        public override event EventHandler<EventArgs> OnShutdown;

        public ACGameInterface() {
            _gameState.OnCharacterSelectScreen += _gameState_OnCharacterSelectScreen;
            _gameState.OnLogin += _gameState_OnLogin;
            _gameState.OnLogout += _gameState_OnLogout;
            _gameState.OnShutdown += _gameState_OnShutdown;
            _gameState.OnLoginComplete += _gameState_OnLoginComplete1;
        }

        private void _gameState_OnLoginComplete1(object sender, LoginCompleteEventArgs e) {
            OnLoginComplete?.Invoke(this, e);
        }

        private void _gameState_OnShutdown(object sender, EventArgs e) {
            OnShutdown?.Invoke(this, e);
        }

        private void _gameState_OnLogout(object sender, EventArgs e) {
            OnLogout?.Invoke(this, e);
        }

        private void _gameState_OnLogin(object sender, LoginEventArgs e) {
            OnLogin?.Invoke(this, e);
        }

        private void _gameState_OnLoginComplete(object sender, LoginCompleteEventArgs e) {
            OnLoginComplete?.Invoke(this, e);
        }

        private void _gameState_OnCharacterSelectScreen(object sender, CharacterSelectScreenEventArgs e) {
            //OnCharacterSelectScreen?.Invoke(this, e);
        }

        public override void LogText(string text) {
            FilterCore.LogError(text);
        }

        public new void Dispose() {
            base.Dispose();
            _character?.Dispose();
            _character = null;
            OnShutdown?.Invoke(this, EventArgs.Empty);
        }
    }
}
