using NetworkCommsDotNet;
using NetworkCommsDotNet.Connections;
using NetworkCommsDotNet.DPSBase;
using NetworkCommsDotNet.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib.NetworkMessages;

namespace UBLauncher.Lib {
    class NetworkServer {
        private ClientManager clientManager;
        private readonly SendReceiveOptions<ProtobufSerializer> customSendReceiveOptions;

        private Dictionary<string, ClientInstance> Clients = new Dictionary<string, ClientInstance>();
        private readonly TcpListener listenerInstance;

        public NetworkServer(ClientManager clientManager) {
            //ILogger logger = new LiteLogger(LiteLogger.LogMode.LogFileOnly, "DebugTests_" + NetworkComms.NetworkIdentifier + ".txt");
            //NetworkComms.EnableLogging(logger);

            this.clientManager = clientManager;
            customSendReceiveOptions = new SendReceiveOptions<ProtobufSerializer>();
            NetworkComms.DefaultSendReceiveOptions = customSendReceiveOptions;
            NetworkComms.ConnectionListenModeUseSync = true;

            NetworkComms.AppendGlobalConnectionEstablishHandler(ClientConnected);
            NetworkComms.AppendGlobalConnectionCloseHandler(ClientDisconnected);
            NetworkComms.AppendGlobalIncomingPacketHandler<string>("Message", HandleMessage);
            NetworkComms.AppendGlobalIncomingPacketHandler<ClientInit>("ClientInit", HandleClientInit);
            NetworkComms.AppendGlobalIncomingPacketHandler<ServerDispatch>("ServerDispatch", HandleServerDispatch);
            NetworkComms.AppendGlobalIncomingPacketHandler<ClientDispatch>("ClientDispatch", HandleClientDispatch);
            NetworkComms.AppendGlobalIncomingPacketHandler<Login>("Login", HandleLogin);
            NetworkComms.AppendGlobalIncomingPacketHandler<LoginComplete>("LoginComplete", HandleLoginComplete);

            Connection.StartListening(ConnectionType.TCP, new System.Net.IPEndPoint(System.Net.IPAddress.Loopback, 29854), false);
        }

        public void Shutdown() {
            NetworkComms.CloseAllConnections();
            //listenerInstance.Stop();
        }

        private void TCPConnectionReceivedAsync(IAsyncResult ar) { }

        private ClientInstance GetClient(Connection connection) {
            if (Clients.ContainsKey(connection.ConnectionInfo.RemoteEndPoint.ToString()))
                return Clients[connection.ConnectionInfo.RemoteEndPoint.ToString()];

            return null;
        }

        private void ClientConnected(Connection connection) {
            //Form1.instance.WriteLog($"Client connected: {connection.ConnectionInfo.RemoteEndPoint}");
        }

        private void ClientDisconnected(Connection connection) {
            //Form1.instance.WriteLog($"Client disconnected: {connection.ConnectionInfo.RemoteEndPoint}");
            if (Clients.ContainsKey(connection.ConnectionInfo.RemoteEndPoint.ToString()))
                Clients.Remove(connection.ConnectionInfo.RemoteEndPoint.ToString());
        }

        private void HandleMessage(PacketHeader header, Connection connection, string message) {
            //Form1.instance.WriteLog("GOT: '" + message + "'.");
        }

        private void HandleClientInit(PacketHeader header, Connection connection, ClientInit characterSet) {
            var client = clientManager.FindByServerAccount(characterSet.Server, characterSet.Account);
            if (client == null) {
                connection.CloseConnection(false);
                return;
            }
            client.Connection = connection;

            if (Clients.ContainsKey(connection.ConnectionInfo.RemoteEndPoint.ToString()))
                Clients[connection.ConnectionInfo.RemoteEndPoint.ToString()] = client;
            else
                Clients.Add(connection.ConnectionInfo.RemoteEndPoint.ToString(), client);
            client.HandleClientInit(characterSet);
        }

        private void HandleLoginComplete(PacketHeader packetHeader, Connection connection, LoginComplete incomingObject) {
            GetClient(connection)?.HandleLoginComplete(incomingObject);
        }

        private void HandleLogin(PacketHeader packetHeader, Connection connection, Login incomingObject) {
            GetClient(connection)?.HandleLogin(incomingObject);
        }

        private void HandleClientDispatch(PacketHeader packetHeader, Connection connection, ClientDispatch incomingObject) {
            //Utils.Log($"HandleClientDispatch: {incomingObject.Type:X4}");
            GetClient(connection)?.HandleClientDispatch(incomingObject);
        }

        private void HandleServerDispatch(PacketHeader packetHeader, Connection connection, ServerDispatch incomingObject) {
            //Utils.Log($"HandleServerDispatch: {incomingObject.Type:X4}");
            GetClient(connection)?.HandleServerDispatch(incomingObject);
        }
    }
}
