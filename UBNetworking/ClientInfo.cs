using NetworkCommsDotNet.Connections;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using UBNetworking.Messages;
using static UBNetworking.Messages.ClientInitMessage;

namespace UBNetworking {
    public class ClientInfo : INotifyPropertyChanged {
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler GameStateChanged;
        public event EventHandler Authenticated;
        public event EventHandler ClientInfoReceived;
        public event EventHandler CharacterChanged;

        public int ClientId { get; set; }
        public string ClientName { get; private set; } = "Unknown";
        public ClientTypeEnum ClientType { get; private set; }
        public bool IsAuthenticated { get; private set; }
        public Connection Connection { get; private set; }
        public int Hwnd { get; private set; }
        public string ServerName { get; private set; }
        public string Account { get; private set; }
        public Dictionary<int, string> Characters { get; private set; }
        public GameStateChangeMessage.GameStateType GameState { get; private set; }
        public string CharacterName { get; private set; }
        public int CharacterId { get; private set; }
        public ClientInfo(Connection connection) {
            Connection = connection;
        }

        public ClientInfo(int id) {
            ClientId = id;
        }

        public void Authenticate(int clientId, int hwnd, string clientName, ClientTypeEnum clientType) {
            ClientId = clientId;
            Hwnd = hwnd;
            ClientName = clientName;
            ClientType = clientType;
            IsAuthenticated = true;
            Authenticated?.Invoke(this, EventArgs.Empty);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ClientId"));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Hwnd"));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ClientName"));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ClientType"));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsAuthenticated"));
        }

        internal void SetACClientInfo(string serverName, string account, Dictionary<int, string> characters) {
            ServerName = serverName;
            Account = account;
            Characters = characters;
            ClientInfoReceived?.Invoke(this, EventArgs.Empty);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ServerName"));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Account"));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Characters"));
        }

        internal void SetACClientGameState(GameStateChangeMessage.GameStateType gameState) {
            if (GameState != gameState) {
                GameState = gameState;
                GameStateChanged?.Invoke(this, EventArgs.Empty);
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("GameState"));
            }
        }

        internal void SetACClientCharacter(int id, string name) {
            CharacterId = id;
            CharacterName = name;
            CharacterChanged?.Invoke(this, EventArgs.Empty);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CharacterId"));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CharacterName"));
        }
    }
}
