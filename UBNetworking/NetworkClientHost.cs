using NetworkCommsDotNet;
using NetworkCommsDotNet.Connections;
using NetworkCommsDotNet.Connections.TCP;
using NetworkCommsDotNet.DPSBase;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
using UtilityBelt.Lib.Networking.Messages;

namespace UBNetworking {
    public class NetworkClientHost : IDisposable {
        private ConnectionInfo connectionInfo;

        public event EventHandler Connected;
        public event EventHandler Disconnected;
        public event EventHandler OnPlayerUpdateMessage;
        public event EventHandler OnCastAttemptMessage;
        public event EventHandler OnCastSuccessMessage;
        public event EventHandler OnCommandBroadcastMessage;

        private ConcurrentQueue<Action> SendQueue = new ConcurrentQueue<Action>();
        private TCPConnection connection;
        private double lastConnectionAttempt;
        private double connectionRetryTimeout = 0;

        private ConcurrentDictionary<Connection, ClientInfo> ConnectedClients = new ConcurrentDictionary<Connection, ClientInfo>();

        private BackgroundWorker BackgroundWorker;
        public bool IsServer { get; private set; }

        public string Host { get; private set; }
        public int Port { get; private set; }

        private int Now => (int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;

        Action<Exception> LogExceptionFunc = null;
        Action<Action> RunOnGameThreadFunc = null;

        public NetworkClientHost(string host, int port, Action<Exception> logExceptionFunc, Action<Action> runOnGameThreadFunc) {
            Host = host;
            Port = port;
            LogExceptionFunc = logExceptionFunc;
            RunOnGameThreadFunc = runOnGameThreadFunc;
            StartBackgroundWorker();
        }

        #region Public API
        public void SendObject(string packetType, object obj) {
            SendQueue.Enqueue(() => connection?.SendObject(packetType, obj));
        }
        #endregion Public API

        private void LogException(Exception ex) {
            RunOnGameThread(() => LogExceptionFunc?.Invoke(ex));
            
        }

        private void RunOnGameThread(Action action) {
            RunOnGameThreadFunc?.Invoke(action);
        }

        private void StartClient() {
            try {
                if (connection != null || Now - lastConnectionAttempt < connectionRetryTimeout)
                    return;

                SendReceiveOptions customSendReceiveOptions = new SendReceiveOptions<ProtobufSerializer>();
                connectionInfo = new ConnectionInfo(Host, Port);
                connection = TCPConnection.GetConnection(connectionInfo, customSendReceiveOptions);

                connectionRetryTimeout += 2;
                lastConnectionAttempt = Now;

                connection.EstablishConnection();
                connection.AppendShutdownHandler(Client_Shutdown);
                connection.AppendIncomingPacketHandler<PlayerUpdateMessage>("PlayerUpdateMessage", Client_PlayerUpdateMessage);
                connection.AppendIncomingPacketHandler<CastAttemptMessage>("CastAttemptMessage", Client_CastAttemptMessage);
                connection.AppendIncomingPacketHandler<CastSuccessMessage>("CastSuccessMessage", Client_CastSuccessMessage);
                connection.AppendIncomingPacketHandler<CommandBroadcastMessage>("CommandBroadcastMessage", Client_CommandBroadcastMessage);
                var connected = Connected;
                RunOnGameThread(() => { connected?.Invoke(this, EventArgs.Empty); });
                

            }
            catch (ConnectionSetupException ex) {
                if (connection != null) connection.Dispose();
                connection = null;
                // if the client cant connect, we attempt to start our own server
                StartServer();
            }
            catch (Exception ex) {
                LogException(ex);
            }
        }

        private void StartServer() {
            try {
                if (IsServer)
                    return;
                Connection.StartListening(ConnectionType.TCP, new System.Net.IPEndPoint(System.Net.IPAddress.Parse(Host), Port));
                NetworkComms.AppendGlobalConnectionEstablishHandler(ConnectionEstablishedHandler);
                NetworkComms.AppendGlobalConnectionCloseHandler(ConnectionClosedHandler);
                NetworkComms.AppendGlobalIncomingPacketHandler<LoginMessage>("LoginMessage", Server_HandleLoginMessage);
                NetworkComms.AppendGlobalIncomingPacketHandler<PlayerUpdateMessage>("PlayerUpdateMessage", Server_HandlePlayerUpdateMessage);
                NetworkComms.AppendGlobalIncomingPacketHandler<CastAttemptMessage>("CastAttemptMessage", Server_HandleCastAttemptMessage);
                NetworkComms.AppendGlobalIncomingPacketHandler<CastSuccessMessage>("CastSuccessMessage", Server_HandleCastSuccessMessage);
                NetworkComms.AppendGlobalIncomingPacketHandler<CommandBroadcastMessage>("CommandBroadcastMessage", Server_CommandBroadcastMessage);
                IsServer = true;
            }
            catch (CommsSetupShutdownException) {

            }
            catch (Exception ex) {
                LogException(ex);
            }
        }

        private void StopServer() {
            if (!IsServer)
                return;
            NetworkComms.RemoveGlobalConnectionEstablishHandler(ConnectionEstablishedHandler);
            NetworkComms.RemoveGlobalConnectionCloseHandler(ConnectionClosedHandler);
            NetworkComms.RemoveGlobalIncomingPacketHandler<LoginMessage>("LoginMessage", Server_HandleLoginMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<PlayerUpdateMessage>("PlayerUpdateMessage", Server_HandlePlayerUpdateMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<CastAttemptMessage>("CastAttemptMessage", Server_HandleCastAttemptMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<CastSuccessMessage>("CastSuccessMessage", Server_HandleCastSuccessMessage);
            NetworkComms.RemoveGlobalIncomingPacketHandler<CommandBroadcastMessage>("CommandBroadcastMessage", Server_CommandBroadcastMessage);
            IsServer = false;
        }

        #region Client Events
        private void Client_PlayerUpdateMessage(PacketHeader packetHeader, Connection connection, PlayerUpdateMessage incomingObject) {
            var ev = OnPlayerUpdateMessage;
            RunOnGameThread(() => {
                ev?.Invoke(incomingObject, EventArgs.Empty);
            });
        }

        private void Client_CastAttemptMessage(PacketHeader packetHeader, Connection connection, CastAttemptMessage incomingObject) {
            var ev = OnCastAttemptMessage;
            RunOnGameThread(() => {
                ev?.Invoke(incomingObject, EventArgs.Empty);
            });
        }

        private void Client_CastSuccessMessage(PacketHeader packetHeader, Connection connection, CastSuccessMessage incomingObject) {
            var ev = OnCastSuccessMessage;
            RunOnGameThread(() => {
                ev?.Invoke(incomingObject, EventArgs.Empty);
            });
        }

        private void Client_CommandBroadcastMessage(PacketHeader packetHeader, Connection connection, CommandBroadcastMessage incomingObject) {
            var ev = OnCommandBroadcastMessage;
            RunOnGameThread(() => {
                ev?.Invoke(incomingObject, EventArgs.Empty);
            });
        }

        private void Client_Shutdown(Connection connection) {
            if (this.connection != null) {
                this.connection.RemoveIncomingPacketHandler("PlayerUpdateMessage");
                this.connection.RemoveIncomingPacketHandler("CastAttemptMessage");
                this.connection.RemoveIncomingPacketHandler("CastSuccessMessage");
                this.connection.RemoveIncomingPacketHandler("CommandBroadcastMessage");
                this.connection.RemoveShutdownHandler(Client_Shutdown);
                this.connection.Dispose();
                this.connection = null;
            }
        }
        #endregion Client Events

        #region Server Events
        private bool GetClient(Connection connection, out ClientInfo client) {
            if (!ConnectedClients.ContainsKey(connection)) {
                client = null;
                return false;
            }

            client = ConnectedClients[connection];
            return true;
        }

        private void Broadcast(string type, object message, ClientInfo sender = null) {
            foreach (var con in ConnectedClients.Keys) {
                if (!GetClient(con, out ClientInfo conClient) || !conClient.IsAuthenticated || (sender != null && conClient.Id == sender.Id))
                    continue;

                con.SendObject(type, message);
            }
        }

        private void BroadCastClientMessage(Connection connection, string packetType, object obj) {
            if (!GetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;

            Broadcast(packetType, obj, client);
        }

        private void ConnectionEstablishedHandler(Connection connection) {
            try {
                if (!connection.ConnectionInfo.ServerSide)
                    return;

                var client = new ClientInfo(connection);
                ConnectedClients.TryAdd(connection, client);
            }
            catch (Exception ex) {
                LogException(ex);
            }
        }

        private void ConnectionClosedHandler(Connection connection) {
            try {
                if (ConnectedClients.TryRemove(connection, out ClientInfo client) && client != null) {
                    //RunOnGameThread(() => { Logger.WriteToChat($"Client disconnected: {client.Id}({client.Name})"); });
                }
            }
            catch (Exception ex) {
                LogException(ex);
            }
        }

        private void Server_HandleLoginMessage(PacketHeader packetHeader, Connection connection, LoginMessage incomingObject) {
            try {
                if (!GetClient(connection, out ClientInfo client))
                    return;
                client.Authenticate(incomingObject.Name);
            }
            catch (Exception ex) { 
                LogException(ex);
            }
        }

        private void Server_HandlerIncomingMessage(PacketHeader packetHeader, Connection connection, string incomingObject) {
            BroadCastClientMessage(connection, "Message", incomingObject);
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
            if (!GetClient(connection, out ClientInfo client) || !client.IsAuthenticated)
                return;

            var index = 0;
            foreach (var con in ConnectedClients.Keys) {
                if (!GetClient(con, out ClientInfo conClient) || !conClient.IsAuthenticated)
                    continue;
                incomingObject.ClientIndex = index++;
                con.SendObject("CommandBroadcastMessage", incomingObject);
            }
        }
        #endregion Server Events

        #region BackgroundWorker
        private void StartBackgroundWorker() {
            BackgroundWorker = new BackgroundWorker();
            BackgroundWorker.WorkerSupportsCancellation = true;
            BackgroundWorker.WorkerReportsProgress = false;
            BackgroundWorker.DoWork += BackgroundWorker_DoWork;
            BackgroundWorker.RunWorkerAsync();
        }

        private void BackgroundWorker_DoWork(object sender, DoWorkEventArgs e) {
            BackgroundWorker worker = sender as BackgroundWorker;
            try {
                while (worker.CancellationPending != true) {
                    try {
                        if (connection == null) {
                            StartClient();
                            continue;
                        }

                        while (connection != null && SendQueue.TryDequeue(out Action action)) {
                            action.Invoke();
                        }
                    }
                    catch (Exception ex) {
                        LogException(ex);
                    }
                    Thread.Sleep(15);
                }
            }
            catch (Exception ex) {
                LogException(ex);
            }
        }
        #endregion BackgroundWorker

        public void Dispose() {
            if (BackgroundWorker != null) {
                BackgroundWorker.DoWork -= BackgroundWorker_DoWork;
                BackgroundWorker.CancelAsync();
                BackgroundWorker.Dispose();
            }
            if (IsServer) {
                StopServer();
            }
            NetworkComms.Shutdown();
        }
    }
}
