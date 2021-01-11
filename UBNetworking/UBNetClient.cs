using NetworkCommsDotNet;
using NetworkCommsDotNet.Connections;
using NetworkCommsDotNet.Connections.TCP;
using NetworkCommsDotNet.DPSBase;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using UBNetworking.Messages;
using UBNetworking.Models;

namespace UBNetworking {
    public class UBNetClient : IDisposable {
        private ConnectionInfo connectionInfo;

        public event EventHandler Connected;
        public event EventHandler Disconnected;

        public class ClientEventArgs : EventArgs {
            public ClientInfo Client { get; private set; }

            public ClientEventArgs(ClientInfo client) {
                Client = client;
            }
        }

        public class NetworkMessageEventArgs : EventArgs {
            public BaseMessage Message { get; private set; }
            public string MessageType { get; private set; }
            public int SenderClientId { get; private set; }

            public NetworkMessageEventArgs(int senderClientId, string messageType, BaseMessage message) {
                SenderClientId = senderClientId;
                MessageType = messageType;
                Message = message;
            
            }
        }

        public event EventHandler<ClientEventArgs> ClientJoined;
        public event EventHandler<ClientEventArgs> ClientParted;

        public event EventHandler<NetworkMessageEventArgs> OnClientInitMessage;
        public event EventHandler<NetworkMessageEventArgs> OnClientPartedMessage;
        public event EventHandler<NetworkMessageEventArgs> OnPlayerUpdateMessage;
        public event EventHandler<NetworkMessageEventArgs> OnCastAttemptMessage;
        public event EventHandler<NetworkMessageEventArgs> OnCastSuccessMessage;
        public event EventHandler<NetworkMessageEventArgs> OnChatCommandBroadcastMessage;
        public event EventHandler<NetworkMessageEventArgs> OnChatCommandMessage;
        public event EventHandler<NetworkMessageEventArgs> OnLoginCharacterCommandMessage;
        public event EventHandler<NetworkMessageEventArgs> OnGameStateChangeMessage;
        public event EventHandler<NetworkMessageEventArgs> OnServerInfoMessage;
        public event EventHandler<NetworkMessageEventArgs> OnLoginMessage;
        public event EventHandler<NetworkMessageEventArgs> OnLogoffMessage;

        public event EventHandler<NetworkMessageEventArgs> OnForwardedMessage;

        private ConcurrentQueue<Action> SendQueue = new ConcurrentQueue<Action>();
        private TCPConnection connection;
        private double lastConnectionAttempt;
        private double connectionRetryTimeout = 3;

        private Dictionary<string, Delegate> eventDelegateCache = new Dictionary<string, Delegate>();

        public ObservableCollection<ClientInfo> Clients = new ObservableCollection<ClientInfo>();

        private BackgroundWorker BackgroundWorker;

        internal UBNetHost Server { get; private set; }
        public bool IsServer { get; private set; }

        public string Host { get; private set; }
        public int Port { get; private set; }

        internal static int Now => (int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;

        private Action<Exception> LogExceptionFunc = null;
        private Action<Action> RunOnGameThreadFunc = null;

        public UBNetClient(string host, int port, Action<Exception> logExceptionFunc, Action<Action> runOnGameThreadFunc) {
            // dont start networking when in visual studio design mode...
            if (Process.GetCurrentProcess().ProcessName == "devenv")
                return;
            
            Host = host;
            Port = port;
            LogExceptionFunc = logExceptionFunc;
            RunOnGameThreadFunc = runOnGameThreadFunc;
            OnClientInitMessage += UBNetClient_OnClientInitMessage;
            OnClientPartedMessage += UBNetClient_OnClientPartedMessage;
            OnServerInfoMessage += UBNetClient_OnServerInfoMessage;
            OnLoginMessage += UBNetClient_OnLoginMessage;
            OnLogoffMessage += UBNetClient_OnLogoffMessage;
            StartBackgroundWorker();
        }

        #region Public API
        public void SendObject(object obj) {
            SendQueue.Enqueue(() => connection?.SendObject(obj.GetType().ToString().Split('.').Last(), obj));
        }

        public bool TryGetClient(int clientId, out ClientInfo client) {
            client = Clients.Where(c => c.ClientId == clientId).FirstOrDefault();
            return client != null;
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
                RunOnGameThread(() => { Connected?.Invoke(this, EventArgs.Empty); });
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
            eventDelegateCache.Add(message.MessageType, ev == null ? null : (Delegate)ev?.GetValue(this));
            RunMessageEventDelegate(message);
        }

        private void RunMessageEventDelegate(ForwardedMessage message) {
            if (eventDelegateCache.TryGetValue(message.MessageType, out Delegate del) && del != null)
                RunOnGameThread(() => {
                    del?.DynamicInvoke(new object[] { this, new NetworkMessageEventArgs(message.SenderClientId, message.MessageType, message.Message) });
                });

            RunOnGameThread(() => {
                OnForwardedMessage?.Invoke(this, new NetworkMessageEventArgs(message.SenderClientId, message.MessageType, message.Message));
            });
        }

        private void UBNetClient_OnClientInitMessage(object sender, NetworkMessageEventArgs e) {
            var initMessage = e.Message as ClientInitMessage;
            ClientInfo client;
            if (initMessage.ClientType == ClientInitMessage.ClientTypeEnum.ACClient)
                client = new ACClientInfo(initMessage.ClientId);
            else
                client = new ClientInfo(initMessage.ClientId);
            Clients.Add(client);
            client.Authenticate(initMessage.ClientId, initMessage.Hwnd, initMessage.ClientName, initMessage.ClientType);
            RunOnGameThread(() => { ClientJoined?.Invoke(this, new ClientEventArgs(client)); });
        }

        private void UBNetClient_OnClientPartedMessage(object sender, NetworkMessageEventArgs e) {
            var partedMessage = e.Message as ClientPartedMessage;
            if (!TryGetClient(partedMessage.ClientId, out ClientInfo client))
                return;
            Clients.Remove(client);
            RunOnGameThread(() => { ClientParted?.Invoke(this, new ClientEventArgs(client)); });
        }

        private void UBNetClient_OnLoginMessage(object sender, NetworkMessageEventArgs e) {
            var loginMessage = e.Message as LoginMessage;
            if (!TryGetClient(e.SenderClientId, out ClientInfo client))
                return;
            if (client is ACClientInfo acClient)
                acClient.SetACClientCharacter(loginMessage.Id, loginMessage.Name);
        }

        private void UBNetClient_OnLogoffMessage(object sender, NetworkMessageEventArgs e) {
            if (!TryGetClient(e.SenderClientId, out ClientInfo client))
                return;
            if (client is ACClientInfo acClient)
                acClient.SetACClientCharacter(0, "");
        }

        private void UBNetClient_OnServerInfoMessage(object sender, NetworkMessageEventArgs e) {
            var serverInfoMessage = e.Message as ServerInfoMessage;
            if (!TryGetClient(e.SenderClientId, out ClientInfo client))
                return;
            if (client is ACClientInfo acClient)
                acClient.SetACClientInfo(serverInfoMessage.ServerName, serverInfoMessage.Account, serverInfoMessage.Characters);
        }

        private void Client_Shutdown(Connection connection) {
            if (this.connection != null) {
                this.connection.RemoveIncomingPacketHandler("ForwardedMessage");
                this.connection.RemoveShutdownHandler(Client_Shutdown);
                this.connection.Dispose();
                this.connection = null;
                Clients.Clear();
                RunOnGameThread(() => { Disconnected?.Invoke(this, EventArgs.Empty); });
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

                        while (connection?.ConnectionInfo?.ConnectionState == ConnectionState.Established && SendQueue.TryDequeue(out Action action)) {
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
            OnClientPartedMessage -= UBNetClient_OnClientPartedMessage;
            OnLoginMessage -= UBNetClient_OnLoginMessage;
            OnLogoffMessage -= UBNetClient_OnLogoffMessage;
            OnServerInfoMessage += UBNetClient_OnServerInfoMessage;
            if (BackgroundWorker != null) {
                BackgroundWorker.DoWork -= BackgroundWorker_DoWork;
                BackgroundWorker.CancelAsync();
                BackgroundWorker.Dispose();
            }
            if (connection != null) {
                connection?.CloseConnection(false);
                connection?.Dispose();
            }
            if (IsServer) {
                StopServer();
            }
            NetworkComms.Shutdown();
        }
    }
}
