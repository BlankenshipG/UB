using NetworkCommsDotNet;
using NetworkCommsDotNet.Connections;
using NetworkCommsDotNet.Connections.TCP;
using NetworkCommsDotNet.DPSBase;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using UBNetworking.Messages;

namespace UBNetworking {
    public class UBNetClient : IDisposable {
        private ConnectionInfo connectionInfo;

        public event EventHandler Connected;
        public event EventHandler Disconnected;

        public event EventHandler OnClientInitMessage;
        public event EventHandler OnPlayerUpdateMessage;
        public event EventHandler OnCastAttemptMessage;
        public event EventHandler OnCastSuccessMessage;
        public event EventHandler OnCommandBroadcastMessage;

        private ConcurrentQueue<Action> SendQueue = new ConcurrentQueue<Action>();
        private TCPConnection connection;
        private double lastConnectionAttempt;
        private double connectionRetryTimeout = 3;

        private ConcurrentDictionary<Connection, ClientInfo> ConnectedClients = new ConcurrentDictionary<Connection, ClientInfo>();
        private Dictionary<string, Delegate> eventDelegateCache = new Dictionary<string, Delegate>();

        public ClientInfo[] Clients => ConnectedClients.Values.ToArray();

        private BackgroundWorker BackgroundWorker;

        internal UBNetHost Server { get; private set; }
        public bool IsServer { get; private set; }

        public string Host { get; private set; }
        public int Port { get; private set; }

        internal static int Now => (int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;

        private Action<Exception> LogExceptionFunc = null;
        private Action<Action> RunOnGameThreadFunc = null;

        public UBNetClient(string host, int port, Action<Exception> logExceptionFunc, Action<Action> runOnGameThreadFunc) {
            Host = host;
            Port = port;
            LogExceptionFunc = logExceptionFunc;
            RunOnGameThreadFunc = runOnGameThreadFunc;
            OnClientInitMessage += UBNetClient_OnClientInitMessage;
            StartBackgroundWorker();
        }

        #region Public API
        public void SendObject(string packetType, object obj) {
            SendQueue.Enqueue(() => connection?.SendObject(packetType, obj));
        }
        #endregion Public API

        internal void LogException(Exception ex) {
            RunOnGameThread(() => LogExceptionFunc?.Invoke(ex));
            
        }

        internal void RunOnGameThread(Action action) {
            RunOnGameThreadFunc?.Invoke(action);
        }

        private void StartClient() {
            try {
                if (connection != null || Now - lastConnectionAttempt < connectionRetryTimeout)
                    return;

                SendReceiveOptions customSendReceiveOptions = new SendReceiveOptions<ProtobufSerializer>();
                connectionInfo = new ConnectionInfo(Host, Port);
                connection = TCPConnection.GetConnection(connectionInfo, customSendReceiveOptions);

                // TODO: better retry timeouts
                connectionRetryTimeout += connectionRetryTimeout * 0.33;
                lastConnectionAttempt = Now;

                connection.EstablishConnection();
                connection.AppendShutdownHandler(Client_Shutdown);
                connection.AppendIncomingPacketHandler<ForwardedMessage>("ForwardedMessage", Client_ForwardedMessage);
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
                Server = new UBNetHost(Host, Port, this);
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
            Server?.Dispose();
            Server = null;
            IsServer = false;
        }

        #region Client Events
        private void Client_ForwardedMessage(PacketHeader packetHeader, Connection connection, ForwardedMessage message) {
            if (eventDelegateCache.ContainsKey(message.MessageType)) {
                RunMessageEventDelegate(message);
                return;
            }

            var ev = GetType().GetField("On" + message.MessageType, BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
            eventDelegateCache.Add(message.MessageType, ev == null ? null : (Delegate)ev.GetValue(this));
            RunMessageEventDelegate(message);
        }

        private void RunMessageEventDelegate(ForwardedMessage message) {
            Delegate del = null;
            if (eventDelegateCache.ContainsKey(message.MessageType))
                del = eventDelegateCache[message.MessageType];
            if (del != null)
                RunOnGameThread(() => { del?.DynamicInvoke(new object[] { message.Message, EventArgs.Empty }); });
        }

        private void UBNetClient_OnClientInitMessage(object sender, EventArgs e) {
            if (!(sender is ClientInitMessage))
                return;
            var initMessage = sender as ClientInitMessage;
            var client = new ClientInfo(initMessage.ClientId);
            client.Authenticate(initMessage.ClientId, initMessage.Hwnd, initMessage.ClientName, initMessage.ClientType);
            ConnectedClients.TryAdd(connection, client);
        }

        private void Client_Shutdown(Connection connection) {
            if (this.connection != null) {
                this.connection.RemoveIncomingPacketHandler("ForwardedMessage");
                this.connection.RemoveShutdownHandler(Client_Shutdown);
                this.connection.Dispose();
                this.connection = null;
                Disconnected?.Invoke(this, EventArgs.Empty);
            }
        }
        #endregion Client Events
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
            OnClientInitMessage -= UBNetClient_OnClientInitMessage;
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
