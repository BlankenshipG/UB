using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Events;
using UBNetworking;
using UBNetworking.Messages;
using System.Collections.Concurrent;
using System.Windows.Forms;

namespace UBLauncher.Lib {
    public class ClientManager : IHandle<QuickLaunchEvent>, IDisposable {
        public ObservableCollection<ClientInstance> Clients = new ObservableCollection<ClientInstance>();
        private IEventAggregator eventManager;
        private UBNetClient UBNet;

        public static ClientManager instance;

        private class ClientQueueItem {
            public ClientInstance Client { get; }
            public DateTime LaunchedAt { get; set; } = DateTime.MinValue;
            public DateTime LastLoginTry { get; set; } = DateTime.MinValue;

            public ClientQueueItem(ClientInstance client) {
                Client = client;
            }
        }

        private DateTime lastClientLaunch = DateTime.MinValue;
        private Queue<ClientQueueItem> LaunchQueue = new Queue<ClientQueueItem>();
        private DateTime lastClientLogin = DateTime.MinValue;
        private Queue<ClientQueueItem> LoginQueue = new Queue<ClientQueueItem>();


        private Timer timer;
        private bool isLaunching;

        public void Init(IEventAggregator eventManager, UBNetClient UBNet) {
            instance = this;
            this.eventManager = eventManager;
            this.eventManager.Subscribe(this);
            this.UBNet = UBNet;
            UBNet.OnForwardedMessage += UBNet_OnForwardedMessage;
            timer = new Timer();
            timer.Interval = 200;
            timer.Tick += Timer_Tick;
            timer.Enabled = true;
        }

        private void Timer_Tick(object sender, EventArgs e) {
            if (LaunchQueue.Count > 0) {
                var item = LaunchQueue.Peek();

                // launch timeout?
                if (item.LaunchedAt != DateTime.MinValue && DateTime.UtcNow - item.LaunchedAt > TimeSpan.FromSeconds(15)) {
                    // ...should we close the client here?
                    if (item.Client.IsManaged)
                        item.Client.Close();
                    Logger.Log($"LaunchQueue TimedOut: {item.Client.Id}");
                    LaunchQueue.Dequeue();
                    return;
                }

                // launch
                if (!item.Client.ClientRunning && item.LaunchedAt == DateTime.MinValue) {
                    item.LaunchedAt = DateTime.UtcNow;
                    item.Client.Launch();
                    Logger.Log($"LaunchClient: {item.Client.Id}");
                    return;
                }

                if (item.Client.IsInitialized) {
                    Logger.Log($"DequeueLaunch: {item.Client.Id}");
                    Logger.Log($"EnqueueLogin: {item.Client.Id}");
                    LaunchQueue.Dequeue();
                    LoginQueue.Enqueue(item);
                    return;
                }
            }
            if (LoginQueue.Count > 0) {
                var item = LoginQueue.Peek();

                // login timeout?
                if (item.LaunchedAt != DateTime.MinValue && DateTime.UtcNow - item.LaunchedAt > TimeSpan.FromSeconds(25)) {
                    // ...should we close the client here?
                    if (item.Client.IsManaged)
                        item.Client.Close();
                    item.Client.RestoreDecalPlugins();
                    Logger.Log($"LoginQueue TimedOut: {item.Client.Id}");
                    LoginQueue.Dequeue();
                    return;
                }

                if (!item.Client.IsLoggedIn) {
                    if (item.Client.IsInitialized && DateTime.UtcNow - item.LastLoginTry > TimeSpan.FromSeconds(2)) {
                        Logger.Log($"Login: {item.Client.Id}");
                        item.Client.Login();
                        item.LastLoginTry = DateTime.UtcNow;
                    }
                    return;
                }
                else {
                    Logger.Log($"DequeueLogin: {item.Client.Id}");
                    LoginQueue.Dequeue();
                    return;
                }
            }
        }

        private void UBNet_OnForwardedMessage(object sender, UBNetClient.NetworkMessageEventArgs e) {
            var client = Clients.Where(c => c.Id == e.SenderClientId).FirstOrDefault();
            client?.HandleNetworkMessage(e.Message);
        }

        public ClientInstance FindByServerAccount(string server, string username) {
            var client = Clients.Where(c => {
                return c.Account.Username == username && c.Server.Name == server;
            }).FirstOrDefault();

            if (client != null)
                return client;

            return null;
        }

        public void Handle(QuickLaunchEvent message) {
            var existingClient = FindByServerAccount(message.Server.Name, message.Account.Username);

            if (existingClient != null) {
                var msg = $"Do you want to close client logged in as {existingClient.CharacterName}, in order to launch {message.Character.Name}?";

                MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(msg, "Client already running", MessageBoxButton.YesNo);
                if (messageBoxResult == MessageBoxResult.Yes) {
                    existingClient.Close();
                    Clients.Remove(existingClient);
                }
                else {
                    return;
                }
            }

            var client = new ClientInstance(UBNet, message.Server, message.Account, message.Character);
            client.Closed += Client_Closed;
            Clients.Add(client);
            LaunchQueue.Enqueue(new ClientQueueItem(client));
        }

        private void Client_Closed(object sender, EventArgs e) {
            ((ClientInstance)sender).Closed -= Client_Closed;
            Clients.Remove((ClientInstance)sender);
        }

        public void Dispose() {
            UBNet.OnForwardedMessage -= UBNet_OnForwardedMessage;
            if (timer != null) {
                timer.Enabled = false;
                timer.Dispose();
            }
            this.eventManager.Unsubscribe(this);
            foreach (var client in Clients)
                client.Dispose();
        }
    }
}
