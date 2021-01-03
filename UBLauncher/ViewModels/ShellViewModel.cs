using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.ViewModels.Importers;

namespace UBLauncher.ViewModels {
    class ShellViewModel : Conductor<object> {
        private readonly ClientManager clientManager;
        private readonly IWindowManager windowManager;
        private readonly SimpleContainer container;
        private readonly IEventAggregator eventAggregator;
        public readonly DateTime StartedAt = DateTime.UtcNow;
        private readonly DispatcherTimer timer;

        public string Status {
            get {
                return IsRunning ? "Running" : "Idle";
            }
        }

        private bool _isRunning = false;

        public bool IsRunning {
            get {
                return _isRunning;
            }
            set {
                _isRunning = value;
                NotifyOfPropertyChange(() => IsRunning);
                NotifyOfPropertyChange(() => Status);
                NotifyOfPropertyChange(() => ShouldShowRunning);
                NotifyOfPropertyChange(() => ShouldShowIdle);
            }
        }

        public int ClientCount {
            get {
                return clientManager.Clients.Count;
            }
        }

        public bool ShouldShowIdle { get { return !IsRunning; } }
        public bool ShouldShowRunning { get { return IsRunning; } }

        public string Uptime {
            get {
                return FormatHelpers.GetFriendlyTimeDifference(DateTime.UtcNow - StartedAt);
            }
        }

        public int ConnectedClients {
            get { return 9; }
            set { }
        }

        public int TotalClients {
            get { return 10; }
            set { }
        }

        public ShellViewModel(IWindowManager windowManager, SimpleContainer container, IEventAggregator eventAggregator, ClientManager clientManager) {
            this.clientManager = clientManager;
            this.windowManager = windowManager;
            this.container = container;
            this.eventAggregator = eventAggregator;
            timer = new DispatcherTimer {
                Interval = TimeSpan.FromSeconds(1)
            };
        }

        protected override void OnActivate() {
            clientManager.Clients.CollectionChanged += Clients_CollectionChanged;
            timer.Tick += Timer_Tick;
            timer.Start();
            base.OnActivate();
        }

        protected override void OnDeactivate(bool close) {
            timer.Tick -= Timer_Tick;
            timer.Stop();
            clientManager.Clients.CollectionChanged -= Clients_CollectionChanged;
            base.OnDeactivate(close);
        }

        private void Clients_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            NotifyOfPropertyChange(() => ClientCount);
        }

        protected override void OnInitialize() {
            ShowProfiles();
        }

        private void Timer_Tick(object sender, EventArgs e) {
            IsRunning = !IsRunning;
            NotifyOfPropertyChange(() => Uptime);
        }

        public void ShowProfiles() {
            ActivateItem(container.GetInstance<ProfilesListViewModel>());
        }

        public void ShowQuickLaunch() {
            ActivateItem(container.GetInstance<QuickLaunchViewModel>());
        }

        public void ShowRemote() {
            ActivateItem(container.GetInstance<RemoteViewModel>());
        }

        public void ShowChat() {
            ActivateItem(container.GetInstance<ChatViewModel>());
        }

        public void ShowLog() {
            ActivateItem(container.GetInstance<LogsViewModel>());
        }

        public void ShowSettings() {
            ActivateItem(container.GetInstance<SettingsViewModel>());
        }

        public void AppExit() {
            Application.Current.Shutdown();
        }
    }
}
