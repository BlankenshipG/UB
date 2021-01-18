using NetworkCommsDotNet.Connections;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using UBNetworking.Messages;

namespace UBNetworking.Models {
    public class ACClientInfo : ClientInfo {
        public event EventHandler ClientInfoReceived;
        public event EventHandler CharacterChanged;

        public string WorldName { get; private set; }
        public Dictionary<int, string> Characters { get; private set; }
        public ACClientStateMessage.GameStateType GameState { get; private set; }
        public int CharacterId { get; private set; }
        public string CharacterName {
            get {
                if (Characters.ContainsKey(CharacterId))
                    return Characters[CharacterId];
                return null;
            }
        }

        public ACClientInfo(Connection connection) : base(connection) {

        }

        public ACClientInfo(int id) : base(id) {

        }

        internal void SetACClientInfo(string worldName, Dictionary<int, string> characters) {
            WorldName = worldName;
            Characters = characters;
            ClientInfoReceived?.Invoke(this, EventArgs.Empty);
            NotifyOfPropertyChange("WorldName");
            NotifyOfPropertyChange("Characters");
        }

        internal void SetACClientGameState(ACClientStateMessage.GameStateType gameState) {
            if (GameState != gameState) {
                GameState = gameState;
                NotifyOfPropertyChange("GameState");
            }
        }

        internal void SetACClientCharacter(int id) {
            CharacterId = id;
            CharacterChanged?.Invoke(this, EventArgs.Empty);
            NotifyOfPropertyChange("CharacterId");
            NotifyOfPropertyChange("CharacterName");
        }
    }
}
