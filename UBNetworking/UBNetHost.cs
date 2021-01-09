using NetworkCommsDotNet;
using NetworkCommsDotNet.Connections;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBNetworking.Messages;

namespace UBNetworking {
    internal class UBNetHost : IDisposable {
        private ConcurrentDictionary<Connection, ClientInfo> ConnectedClients = new ConcurrentDictionary<Connection, ClientInfo>();

        private UBNetClient Client { get; set; }

        public UBNetHost(string host, int port, UBNetClient client) {
            Client = client;
            Connection.StartListening(ConnectionType.TCP, new System.Net.IPEndPoint(System.Net.IPAddress.Parse(host), port));
            NetworkComms.AppendGlobalConnectionEstablishHandler(ConnectionEstablishedHandler);
            NetworkComms.AppendGlobalConnectionCloseHandler(ConnectionClosedHandler);
            NetworkComms.AppendGlobalIncomingPacketHandler<ClientInitMessage>("ClientInitMessage", Server_ClientInitMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<PlayerUpdateMessage>("PlayerUpdateMessage", Server_HandlePlayerUpdateMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<CastAttemptMessage>("CastAttemptMessage", Server_HandleCastAttemptMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<CastSuccessMessage>("CastSuccessMessage", Server_HandleCastSuccessMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<ChatCommandBroadcastMessage>("ChatCommandBroadcastMessage", Server_ChatCommandBroadcastMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<ChatCommandMessage>("ChatCommandMessage", Server_ChatCommandMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<LoginCharacterCommandMessage>("LoginCharacterCommandMessage", Server_LoginCharacterCommandMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<GameStateChangeMessage>("GameStateChangeMessage", Server_GameStateChangeMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<ServerInfoMessage>("ServerInfoMessage", Server_ServerInfoMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<LoginMessage>("LoginMessage", Server_LoginMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<LogoffMessage>("LogoffMessage", Server_LogoffMessage);
        }

        private bool TryGetClient(Connection connection, out ClientInfo client) {
            if (!ConnectedClients.ContainsKey(connection)) {
                client = null;
                return false;
            }

            client = ConnectedClients[connection];
            return true;
        }

        private void Broadcast(BaseMessage message, ClientInfo sender = null) {
            var forwardedMessage = new ForwardedMessage(sender, message);
            foreach (var con in ConnectedClients.Keys) {
                if (!TryGetClient(con, out ClientInfo conClient) || conClient.ClientId == sender.ClientId)
                    continue;
                SendObject(con, forwardedMessage);
            }
        }

        private void BroadCastClientMessage(Connection connection, BaseMessage obj) {
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;

            Broadcast(obj, client);
        }

        private void SendObject(Connection connection, object obj) {
            Client.LogException(new Exception($"Server.SendObject: {obj.GetType().ToString().Split('.').Last()}"));
            connection.SendObject(obj.GetType().ToString().Split('.').Last(), obj);
        }


        #region Server Events
        private void ConnectionEstablishedHandler(Connection connection) {
            if (!connection.ConnectionInfo.ServerSide)
                return;

            var client = new ClientInfo(connection);
            ConnectedClients.TryAdd(connection, client);
        }

        private void ConnectionClosedHandler(Connection connection) {
            if (ConnectedClients.TryRemove(connection, out ClientInfo client) && client != null) {
                Broadcast(new ClientPartedMessage(client.ClientId));
            }
        }

        private void Server_ClientInitMessage(PacketHeader packetHeader, Connection connection, ClientInitMessage incomingObject) {
            try {
                Client.LogException(new Exception($"Got Init from {incomingObject.ClientId}"));
                if (!TryGetClient(connection, out ClientInfo client))
                    return;

                client.Authenticate(incomingObject.ClientId, incomingObject.Hwnd, incomingObject.ClientName, incomingObject.ClientType);
                BroadCastClientMessage(connection, incomingObject);

                // send existing client inits to this newly init client
                var clients = ConnectedClients.Keys.ToArray();
                foreach (var con in clients) {
                    if (!TryGetClient(con, out ClientInfo conClient) || !conClient.IsAuthenticated || (conClient.ClientId == client.ClientId))
                        continue;
                    var clientInit = new ClientInitMessage(conClient.ClientId, conClient.Hwnd, conClient.ClientName, conClient.ClientType);
                    SendObject(connection, new ForwardedMessage(conClient, clientInit));
                }
            }
            catch (Exception ex) { Client.LogException(ex); }
        }

        private void Server_HandlePlayerUpdateMessage(PacketHeader packetHeader, Connection connection, PlayerUpdateMessage incomingObject) {
            BroadCastClientMessage(connection, incomingObject);
        }

        private void Server_HandleCastAttemptMessage(PacketHeader packetHeader, Connection connection, CastAttemptMessage incomingObject) {
            BroadCastClientMessage(connection, incomingObject);
        }

        private void Server_HandleCastSuccessMessage(PacketHeader packetHeader, Connection connection, CastSuccessMessage incomingObject) {
            BroadCastClientMessage(connection, incomingObject);
        }

        private void Server_ChatCommandBroadcastMessage(PacketHeader packetHeader, Connection connection, ChatCommandBroadcastMessage incomingObject) {
            Client.LogException(new Exception($"Server Got Server_ChatCommandBroadcastMessage"));
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;

            var index = 0;
            foreach (var con in ConnectedClients.Keys) {
                if (!TryGetClient(con, out ClientInfo conClient) || !conClient.IsAuthenticated)
                    continue;
                incomingObject.ClientIndex = index++;
                SendObject(con, new ForwardedMessage(client, incomingObject));
            }
        }

        private void Server_ChatCommandMessage(PacketHeader packetHeader, Connection connection, ChatCommandMessage incomingObject) {
            Client.LogException(new Exception($"Server Got Server_ChatCommandMessage"));
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            var targetClient = ConnectedClients.Values.Where(c => c.ClientId == incomingObject.ClientId).First();

            if (targetClient == null) {
                Client.LogException(new Exception($"Server_ChatCommandMessage: targetClient was null: {incomingObject.ClientId} cmd:{incomingObject.Command}"));
                return;
            }

            SendObject(targetClient.Connection, new ForwardedMessage(client, incomingObject));

        }

        private void Server_LoginCharacterCommandMessage(PacketHeader packetHeader, Connection connection, LoginCharacterCommandMessage incomingObject) {
            Client.LogException(new Exception($"Server Got Server_LoginCharacterCommandMessage"));
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            var targetClient = ConnectedClients.Values.Where(c => c.ClientId == incomingObject.ClientId).First();

            if (targetClient == null) {
                Client.LogException(new Exception($"Server_LoginCommandMessage: targetClient was null: {incomingObject.ClientId}//{incomingObject.CharacterId}//{incomingObject.CharacterName}"));
                return;
            }

            SendObject(targetClient.Connection, new ForwardedMessage(client, incomingObject));

        }

        private void Server_GameStateChangeMessage(PacketHeader packetHeader, Connection connection, GameStateChangeMessage incomingObject) {
            Client.LogException(new Exception($"Server Got Server_GameStateChangeMessage"));
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientGameState(incomingObject.GameState);
            Broadcast(incomingObject, client);
        }

        private void Server_ServerInfoMessage(PacketHeader packetHeader, Connection connection, ServerInfoMessage incomingObject) {
            Client.LogException(new Exception($"Server Got Server_ServerInfoMessage"));
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientInfo(incomingObject.ServerName, incomingObject.Account, incomingObject.Characters);
            Broadcast(incomingObject, client);
        }

        private void Server_LoginMessage(PacketHeader packetHeader, Connection connection, LoginMessage incomingObject) {
            Client.LogException(new Exception($"Server Got Server_LoginMessage"));
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientCharacter(incomingObject.Id, incomingObject.Name);
            Broadcast(incomingObject, client);
        }

        private void Server_LogoffMessage(PacketHeader packetHeader, Connection connection, LogoffMessage incomingObject) {
            Client.LogException(new Exception($"Server Got Server_LogoffMessage"));
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientCharacter(0, "");
            Broadcast(incomingObject, client);
        }
        #endregion Server Events

        public void Dispose() {
            NetworkComms.RemoveGlobalConnectionEstablishHandler(ConnectionEstablishedHandler);
            NetworkComms.RemoveGlobalConnectionCloseHandler(ConnectionClosedHandler);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ClientInitMessage>("ClientInitMessage", Server_ClientInitMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<PlayerUpdateMessage>("PlayerUpdateMessage", Server_HandlePlayerUpdateMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<CastAttemptMessage>("CastAttemptMessage", Server_HandleCastAttemptMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<CastSuccessMessage>("CastSuccessMessage", Server_HandleCastSuccessMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ChatCommandBroadcastMessage>("CommandBroadcastMessage", Server_ChatCommandBroadcastMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ChatCommandMessage>("ChatCommandMessage", Server_ChatCommandMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<LoginCharacterCommandMessage>("LoginCommandMessage", Server_LoginCharacterCommandMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<GameStateChangeMessage>("GameStateChangeMessage", Server_GameStateChangeMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ServerInfoMessage>("ServerInfoMessage", Server_ServerInfoMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<LoginMessage>("LoginMessage", Server_LoginMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<LogoffMessage>("LogoffMessage", Server_LogoffMessage);
        }
    }
}
