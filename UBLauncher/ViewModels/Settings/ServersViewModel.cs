using Caliburn.Micro;
using SQLiteNetExtensionsAsync.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels.Settings {
    class ServersViewModel : Screen {
        private IWindowManager windowManager;
        private SimpleContainer container;
        private IEventAggregator eventAggregator;

        public BindableCollection<Server> Servers { get => Database.Servers.Items; }

        public ServersViewModel(IWindowManager windowManager, SimpleContainer container, IEventAggregator eventAggregator) {
            this.windowManager = windowManager;
            this.container = container;
            this.eventAggregator = eventAggregator;
        }

        protected override void OnActivate() {
            eventAggregator.Subscribe(this);
            RefreshData();
            Database.Servers.Items.CollectionChanged += Servers_CollectionChanged;
            base.OnActivate();
        }

        protected override void OnDeactivate(bool close) {
            eventAggregator.Unsubscribe(this);
            Database.Servers.Items.CollectionChanged -= Servers_CollectionChanged;
            base.OnDeactivate(close);
        }

        private void Servers_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            RefreshData();
        }

        private void RefreshData() {
            NotifyOfPropertyChange(() => Servers);
        }

        public void NewServer() {
            windowManager.ShowDialog(container.GetInstance<Forms.ServerFormViewModel>());
        }

        public void EditServer(Server server) {
            var model = container.GetInstance<Forms.ServerFormViewModel>();
            model.Server = server;
            windowManager.ShowDialog(model);
        }

        async public void RemoveServer(Server server) {
            var title = "Delete Confirmation";
            var text = $"Are you SURE you want to delete the server '{server.Name}'? This will also delete all associated accounts / characters from the launcher.";
            MessageBoxResult messageBoxResult = MessageBox.Show(text, title, MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes) {
                await Database.Servers.Remove(server);
            }
        }

        public void BrowseServerList() {
            windowManager.ShowDialog(container.GetInstance<ServerBrowserViewModel>());
        }
    }
}
