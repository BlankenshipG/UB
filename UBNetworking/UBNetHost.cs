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
            NetworkComms.AppendGlobalIncomingPacketHandler<CommandBroadcastMessage>("CommandBroadcastMessage", Server_CommandBroadcastMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<LoginCommandMessage>("LoginCommandMessage", Server_LoginCommandMessage);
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

        private void Broadcast(string type, BaseMessage message, ClientInfo sender = null) {
            var forwardedMessage = new ForwardedMessage(sender, type, message);
            foreach (var con in ConnectedClients.Keys) {
                if (!TryGetClient(con, out ClientInfo conClient) || conClient.ClientId == sender.ClientId)
                    continue;

                con.SendObject("ForwardedMessage", forwardedMessage);
            }
        }

        private void BroadCastClientMessage(Connection connection, string packetType, BaseMessage obj) {
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;

            Broadcast(packetType, obj, client);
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
                Broadcast("ClientPartedMessage", new ClientPartedMessage(client.ClientId));
            }
        }

        private void Server_ClientInitMessage(PacketHeader packetHeader, Connection connection, ClientInitMessage incomingObject) {
            try {
                if (!TryGetClient(connection, out ClientInfo client))
                    return;

                client.Authenticate(incomingObject.ClientId, incomingObject.Hwnd, incomingObject.ClientName, incomingObject.ClientType);
                BroadCastClientMessage(connection, "ClientInitMessage", incomingObject);

                // send existing client inits to this newly init client
                var clients = ConnectedClients.Keys.ToArray();
                foreach (var con in clients) {
                    if (!TryGetClient(con, out ClientInfo conClient) || !conClient.IsAuthenticated || (conClient.ClientId == client.ClientId))
                        continue;
                    connection.SendObject("ClientInitMessage", new ClientInitMessage(conClient.ClientId, conClient.Hwnd, conClient.ClientName, conClient.ClientType));
                }
            }
            catch (Exception ex) { Client.LogException(ex); }
        }

        private void Server_HandlePlayerUpdateMessage(PacketHeader packetHeader, Connection connection, PlayerUpdateMessage incomingObject) {
            BroadCastClientMessage(connection, "PlayerUpdateMessage", incomingObject);
        }

        private void Server_HandleCastAttemptMessage(PacketHeader packetHeader, Connection connection, CastAttemptMessage incomingObject) {
            BroadCastClientMessage(connection, "CastAttemptMessage", incomingObject);
        }

        private void Server_HandleCastSuccessMessage(PacketHeader packetHeader, Connection connection, CastSuccessMessage incomingObject) {
            BroadCastClientMessage(connection, "CastSuccessMessage", incomingObject);
        }

        private void Server_CommandBroadcastMessage(PacketHeader packetHeader, Connection connection, CommandBroadcastMessage incomingObject) {
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;

            var index = 0;
            foreach (var con in ConnectedClients.Keys) {
                if (!TryGetClient(con, out ClientInfo conClient) || !conClient.IsAuthenticated)
                    continue;
                incomingObject.ClientIndex = index++;
                var forwardedMessage = new ForwardedMessage(client, "CommandBroadcastMessage", incomingObject);
                con.SendObject("ForwardedMessage", forwardedMessage);
            }
        }

        private void Server_LoginCommandMessage(PacketHeader packetHeader, Connection connection, LoginCommandMessage incomingObject) {
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            var targetClient = ConnectedClients.Values.Where(c => c.ClientId == incomingObject.ClientId).First();

            if (targetClient == null) {
                Client.LogException(new Exception($"Server_LoginCommandMessage: targetClient was null: {incomingObject.ClientId}//{incomingObject.CharacterId}//{incomingObject.CharacterName}"));
                return;
            }

            var forwardedMessage = new ForwardedMessage(client, "LoginCommandMessage", incomingObject);
            targetClient.Connection.SendObject("ForwardedMessage", forwardedMessage);

        }

        private void Server_GameStateChangeMessage(PacketHeader packetHeader, Connection connection, GameStateChangeMessage incomingObject) {
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientGameState(incomingObject.GameState);
            Broadcast("GameStateChangeMessage", incomingObject, client);
        }

        private void Server_ServerInfoMessage(PacketHeader packetHeader, Connection connection, ServerInfoMessage incomingObject) {
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientInfo(incomingObject.ServerName, incomingObject.Account, incomingObject.Characters);
            Broadcast("ServerInfoMessage", incomingObject, client);
        }

        private void Server_LoginMessage(PacketHeader packetHeader, Connection connection, LoginMessage incomingObject) {
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientCharacter(incomingObject.Id, incomingObject.Name);
            Broadcast("LoginMessage", incomingObject, client);
        }

        private void Server_LogoffMessage(PacketHeader packetHeader, Connection connection, LogoffMessage incomingObject) {
            if (!TryGetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientCharacter(0, "");
            Broadcast("LogoffMessage", incomingObject, client);
        }
        #endregion Server Events

        public void Dispose() {
            NetworkComms.RemoveGlobalConnectionEstablishHandler(ConnectionEstablishedHandler);
            NetworkComms.RemoveGlobalConnectionCloseHandler(ConnectionClosedHandler);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ClientInitMessage>("ClientInitMessage", Server_ClientInitMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<PlayerUpdateMessage>("PlayerUpdateMessage", Server_HandlePlayerUpdateMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<CastAttemptMessage>("CastAttemptMessage", Server_HandleCastAttemptMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<CastSuccessMessage>("CastSuccessMessage", Server_HandleCastSuccessMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<CommandBroadcastMessage>("CommandBroadcastMessage", Server_CommandBroadcastMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<LoginCommandMessage>("LoginCommandMessage", Server_LoginCommandMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<GameStateChangeMessage>("GameStateChangeMessage", Server_GameStateChangeMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ServerInfoMessage>("ServerInfoMessage", Server_ServerInfoMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<LoginMessage>("LoginMessage", Server_LoginMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<LogoffMessage>("LogoffMessage", Server_LogoffMessage);
        }
    }
}
