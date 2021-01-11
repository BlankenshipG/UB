using NetworkCommsDotNet.Connections;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using UBNetworking.Messages;
using static UBNetworking.Messages.ClientInitMessage;

namespace UBNetworking.Models {
    public class ClientInfo : INotifyPropertyChanged {
        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler Authenticated;

        public int ClientId { get; set; }
        public string ClientName { get; private set; } = "Unknown";
        public ClientTypeEnum ClientType { get; private set; }
        public bool IsAuthenticated { get; private set; }
        public Connection Connection { get; private set; }
        public int Hwnd { get; private set; }


        public ClientInfo(Connection connection) {
            Connection = connection;
        }

        public ClientInfo(int id) {
            ClientId = id;
        }

        protected void NotifyOfPropertyChange(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void Authenticate(int clientId, int hwnd, string clientName, ClientTypeEnum clientType) {
            ClientId = clientId;
            Hwnd = hwnd;
            ClientName = clientName;
            ClientType = clientType;
            IsAuthenticated = true;
            Authenticated?.Invoke(this, EventArgs.Empty);
            NotifyOfPropertyChange("ClientId");
            NotifyOfPropertyChange("Hwnd");
            NotifyOfPropertyChange("ClientName");
            NotifyOfPropertyChange("ClientType");
            NotifyOfPropertyChange("IsAuthenticated");
        }
    }
}
