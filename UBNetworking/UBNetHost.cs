using NetworkCommsDotNet;
using NetworkCommsDotNet.Connections;
using NetworkCommsDotNet.Tools;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBNetworking.Messages;

namespace UBNetworking {
    internal class UBNetHost : IDisposable {
        private ConcurrentDictionary<ShortGuid, ClientInfo> ConnectedClients = new ConcurrentDictionary<ShortGuid, ClientInfo>();

        private UBNetClient Client { get; set; }

        public UBNetHost(string host, int port, UBNetClient client) {
            Client = client;
            Client.LogException(new Exception($"STarting Host"));
            Connection.ConnectionKeepAlivePollIntervalSecs = 2;
            Connection.StartListening(ConnectionType.TCP, new System.Net.IPEndPoint(System.Net.IPAddress.Parse(host), port));
            NetworkComms.AppendGlobalConnectionEstablishHandler(ConnectionEstablishedHandler);
            NetworkComms.AppendGlobalConnectionCloseHandler(ConnectionClosedHandler);
            NetworkComms.AppendGlobalIncomingPacketHandler<ClientInitMessage>("ClientInitMessage", Server_ClientInitMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<ClientPartedMessage>("ClientPartedMessage", Server_ClientPartedMessage);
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

        private bool TryGetClient(ShortGuid guid, out ClientInfo client) {
            if (!ConnectedClients.ContainsKey(guid)) {
                client = null;
                return false;
            }

            client = ConnectedClients[guid];
            return true;
        }

        private void Broadcast(BaseMessage message, ClientInfo sender = null) {
            var forwardedMessage = new ForwardedMessage(sender, message);
            foreach (var con in ConnectedClients.Keys) {
                if (!TryGetClient(con, out ClientInfo conClient) || (sender != null && conClient.ClientId == sender.ClientId))
                    continue;
                SendObject(conClient.Connection, forwardedMessage);
            }
        }

        private void BroadCastClientMessage(Connection connection, BaseMessage obj) {
            if (!TryGetClient(connection.ConnectionInfo.NetworkIdentifier, out ClientInfo client) || !client.IsAuthenticated)
                return;

            Broadcast(obj, client);
        }

        private void SendObject(Connection connection, object obj) {
            connection.SendObject(obj.GetType().ToString().Split('.').Last(), obj);
        }


        #region Server Events
        private void ConnectionEstablishedHandler(Connection connection) {
            if (!connection.ConnectionInfo.ServerSide)
                return;

            var client = new ClientInfo(connection);
            ConnectedClients.TryAdd(connection.ConnectionInfo.NetworkIdentifier, client);
            Client.LogException(new Exception($"Client Connected: {connection.ConnectionInfo.NetworkIdentifier}"));
        }

        private void ConnectionClosedHandler(Connection connection) {
            if (ConnectedClients.TryRemove(connection.ConnectionInfo.NetworkIdentifier, out ClientInfo client)) {
                Client.LogException(new Exception($"Client Disconnected: {connection.ConnectionInfo.NetworkIdentifier}"));
                Broadcast(new ClientPartedMessage(client.ClientId));
            }
        }

        private void Server_ClientInitMessage(PacketHeader packetHeader, Connection connection, ClientInitMessage incomingObject) {
            if (!TryGetClient(connection.ConnectionInfo.NetworkIdentifier, out ClientInfo client))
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

        private void Server_ClientPartedMessage(PacketHeader packetHeader, Connection connection, ClientPartedMessage incomingObject) {
            BroadCastClientMessage(connection, incomingObject);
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
            if (!TryGetClient(connection.ConnectionInfo.NetworkIdentifier, out ClientInfo client) || !client.IsAuthenticated)
                return;

            var index = 0;
            foreach (var con in ConnectedClients.Keys) {
                if (!TryGetClient(con, out ClientInfo conClient) || !conClient.IsAuthenticated)
                    continue;
                incomingObject.ClientIndex = index++;
                SendObject(conClient.Connection, new ForwardedMessage(client, incomingObject));
            }
        }

        private void Server_ChatCommandMessage(PacketHeader packetHeader, Connection connection, ChatCommandMessage incomingObject) {
            if (!TryGetClient(connection.ConnectionInfo.NetworkIdentifier, out ClientInfo client) || !client.IsAuthenticated)
                return;
            var targetClient = ConnectedClients.Values.Where(c => c.ClientId == incomingObject.ClientId).First();

            if (targetClient == null) {
                Client.LogException(new Exception($"Server_ChatCommandMessage: targetClient was null: {incomingObject.ClientId} cmd:{incomingObject.Command}"));
                return;
            }

            SendObject(targetClient.Connection, new ForwardedMessage(client, incomingObject));

        }

        private void Server_LoginCharacterCommandMessage(PacketHeader packetHeader, Connection connection, LoginCharacterCommandMessage incomingObject) {
            if (!TryGetClient(connection.ConnectionInfo.NetworkIdentifier, out ClientInfo client) || !client.IsAuthenticated)
                return;
            var targetClient = ConnectedClients.Values.Where(c => c.ClientId == incomingObject.ClientId).First();

            if (targetClient == null) {
                Client.LogException(new Exception($"Server_LoginCommandMessage: targetClient was null: {incomingObject.ClientId}//{incomingObject.CharacterId}//{incomingObject.CharacterName}"));
                return;
            }

            SendObject(targetClient.Connection, new ForwardedMessage(client, incomingObject));

        }

        private void Server_GameStateChangeMessage(PacketHeader packetHeader, Connection connection, GameStateChangeMessage incomingObject) {
            if (!TryGetClient(connection.ConnectionInfo.NetworkIdentifier, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientGameState(incomingObject.GameState);
            Broadcast(incomingObject, client);
        }

        private void Server_ServerInfoMessage(PacketHeader packetHeader, Connection connection, ServerInfoMessage incomingObject) {
            if (!TryGetClient(connection.ConnectionInfo.NetworkIdentifier, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientInfo(incomingObject.ServerName, incomingObject.Account, incomingObject.Characters);
            Broadcast(incomingObject, client);
        }

        private void Server_LoginMessage(PacketHeader packetHeader, Connection connection, LoginMessage incomingObject) {
            if (!TryGetClient(connection.ConnectionInfo.NetworkIdentifier, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientCharacter(incomingObject.Id, incomingObject.Name);
            Broadcast(incomingObject, client);
        }

        private void Server_LogoffMessage(PacketHeader packetHeader, Connection connection, LogoffMessage incomingObject) {
            if (!TryGetClient(connection.ConnectionInfo.NetworkIdentifier, out ClientInfo client) || !client.IsAuthenticated)
                return;
            client.SetACClientCharacter(0, "");
            Broadcast(incomingObject, client);
        }
        #endregion Server Events

        public void Dispose() {
            NetworkComms.RemoveGlobalConnectionEstablishHandler(ConnectionEstablishedHandler);
            NetworkComms.RemoveGlobalConnectionCloseHandler(ConnectionClosedHandler);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ClientInitMessage>("ClientInitMessage", Server_ClientInitMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ClientPartedMessage>("ClientPartedMessage", Server_ClientPartedMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<PlayerUpdateMessage>("PlayerUpdateMessage", Server_HandlePlayerUpdateMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<CastAttemptMessage>("CastAttemptMessage", Server_HandleCastAttemptMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<CastSuccessMessage>("CastSuccessMessage", Server_HandleCastSuccessMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ChatCommandBroadcastMessage>("ChatCommandBroadcastMessage", Server_ChatCommandBroadcastMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ChatCommandMessage>("ChatCommandMessage", Server_ChatCommandMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<LoginCharacterCommandMessage>("LoginCharacterCommandMessage", Server_LoginCharacterCommandMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<GameStateChangeMessage>("GameStateChangeMessage", Server_GameStateChangeMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<ServerInfoMessage>("ServerInfoMessage", Server_ServerInfoMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<LoginMessage>("LoginMessage", Server_LoginMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<LogoffMessage>("LogoffMessage", Server_LogoffMessage);
        }
    }
}
