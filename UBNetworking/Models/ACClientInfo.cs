using NetworkCommsDotNet.Connections;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using UBNetworking.Messages;

namespace UBNetworking.Models {
    class ACClientInfo : ClientInfo {
        public event EventHandler GameStateChanged;
        public event EventHandler ClientInfoReceived;
        public event EventHandler CharacterChanged;

        public string ServerName { get; private set; }
        public string Account { get; private set; }
        public Dictionary<int, string> Characters { get; private set; }
        public GameStateChangeMessage.GameStateType GameState { get; private set; }
        public string CharacterName { get; private set; }
        public int CharacterId { get; private set; }

        public ACClientInfo(Connection connection) : base(connection) {

        }

        public ACClientInfo(int id) : base(id) {

        }

        internal void SetACClientInfo(string serverName, string account, Dictionary<int, string> characters) {
            ServerName = serverName;
            Account = account;
            Characters = characters;
            ClientInfoReceived?.Invoke(this, EventArgs.Empty);
            NotifyOfPropertyChange("ServerName");
            NotifyOfPropertyChange("Account");
            NotifyOfPropertyChange("Characters");
        }

        internal void SetACClientGameState(GameStateChangeMessage.GameStateType gameState) {
            if (GameState != gameState) {
                GameState = gameState;
                GameStateChanged?.Invoke(this, EventArgs.Empty);
                NotifyOfPropertyChange("GameState");
            }
        }

        internal void SetACClientCharacter(int id, string name) {
            CharacterId = id;
            CharacterName = name;
            CharacterChanged?.Invoke(this, EventArgs.Empty);
            NotifyOfPropertyChange("CharacterId");
            NotifyOfPropertyChange("CharacterName");
        }
    }
}
