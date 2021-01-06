using NetworkCommsDotNet.Connections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking {
    public class ClientInfo {
        private static int __id = 0;

        public int Id { get; set; }
        public string Name { get; set; } = "Unknown";
        public bool IsAuthenticated { get; private set; }

        public Connection Connection { get; private set; }

        public ClientInfo(Connection connection) {
            Id = ++__id;
            Connection = connection;
        }

        public void Authenticate(string name) {
            Name = name;
            IsAuthenticated = true;
        }
    }
}
