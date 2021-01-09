using NetworkCommsDotNet.Connections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static UBNetworking.Messages.ClientInitMessage;

namespace UBNetworking {
    public class ClientInfo {
        public int ClientId { get; set; }
        public string ClientName { get; private set; } = "Unknown";
        public ClientTypeEnum ClientType { get; private set; }
        public bool IsAuthenticated { get; private set; }

        public Connection Connection { get; private set; }

        public string Account { get; private set; }

        public int Hwnd { get; private set; }

        public Dictionary<int, string> Characters { get; private set; }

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
        }

        internal void SetACClientInfo(string account, Dictionary<int, string> characters) {
            Account = account;
            Characters = characters;
        }
    }
}
