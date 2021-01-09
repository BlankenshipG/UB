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

namespace UBLauncher.Lib {
    public class ClientManager : IHandle<QuickLaunchEvent> {
        public ObservableCollection<ClientInstance> Clients = new ObservableCollection<ClientInstance>();
        private IEventAggregator eventManager;
        private UBNetClient UBNet;

        public static ClientManager instance;

        public void Init(IEventAggregator eventManager, UBNetClient UBNet) {
            instance = this;
            this.eventManager = eventManager;
            this.eventManager.Subscribe(this);
            this.UBNet = UBNet;

            UBNet.OnServerInfoMessage += UBNet_OnServerInfoMessage;
        }

        private void UBNet_OnServerInfoMessage(object sender, UBNetClient.NetworkMessageEventArgs e) {
            var infoMessage = e.Message as ServerInfoMessage;
            var client = Clients.Where(c => c.ACProcess?.Id == e.SenderClientId).First();
            if (client != null) {
                if (!string.IsNullOrEmpty(client.CharacterName)) {
                    UBNet.SendObject("LoginCommandMessage", new LoginCommandMessage(e.SenderClientId, client.Character.CharacterId, client.Character.Name));
                    Logger.Log($"Got ClientInit: Id:{e.SenderClientId}, sending Login Command: {client.Character.CharacterId}//{client.Character.Name}");
                }
            }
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

                MessageBoxResult messageBoxResult = MessageBox.Show(msg, "Client already running", MessageBoxButton.YesNo);
                if (messageBoxResult == MessageBoxResult.Yes) {
                    existingClient.Close();
                    Clients.Remove(existingClient);
                }
                else {
                    return;
                }
            }

            var client = new ClientInstance(message.Server, message.Account, message.Character, Database.Settings.ACClientPath, Database.Settings.ACClientPrefsPath);
            client.Closed += Client_Closed;
            Clients.Add(client);
            client.Launch();
        }

        private void Client_Closed(object sender, EventArgs e) {
            UBNet.OnServerInfoMessage -= UBNet_OnServerInfoMessage;
            ((ClientInstance)sender).Closed -= Client_Closed;
            Clients.Remove((ClientInstance)sender);
        }
    }
}
