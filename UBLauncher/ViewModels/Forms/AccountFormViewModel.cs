using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels.Forms {
    class AccountFormViewModel : Caliburn.Micro.Screen {
        private IEventAggregator eventAggregator;
        private bool isEditing = false;

        public BindableCollection<Server> Servers { get => Database.Servers.Items; }
        public BindableCollection<DecalPlugin> DecalPlugins { get; private set; } = new BindableCollection<DecalPlugin>();
        public BindableCollection<DecalNetworkFilter> DecalNetworkFilters { get; private set; } = new BindableCollection<DecalNetworkFilter>();
        private bool _useACClientPath = false;
        public bool UseACClientPath {
            get { return _useACClientPath; }
            set {
                _useACClientPath = value;
                NotifyOfPropertyChange(() => UseACClientPath);
                NotifyOfPropertyChange(() => ACClientPath);
            }
        }

        private string _acClientPath = Database.Settings.ACClientPath;
        public string ACClientPath {
            get {
                if (UseACClientPath)
                    return _acClientPath;
                else
                    return Database.Settings.ACClientPath;
            }
            set {
                _acClientPath = value;
                NotifyOfPropertyChange(() => ACClientPath);
            }
        }

        private bool _useACClientPrefsPath = false;
        public bool UseACClientPrefsPath {
            get { return _useACClientPrefsPath; }
            set {
                _useACClientPrefsPath = value;
                NotifyOfPropertyChange(() => UseACClientPrefsPath);
                NotifyOfPropertyChange(() => ACClientPrefsPath);
            }
        }

        private string _acClientPrefsPath = Database.Settings.ACClientPrefsPath;
        public string ACClientPrefsPath {
            get {
                if (UseACClientPrefsPath)
                    return _acClientPrefsPath;
                else
                    return Database.Settings.ACClientPrefsPath;
            }
            set {
                _acClientPrefsPath = value;
                NotifyOfPropertyChange(() => ACClientPrefsPath);
            }
        }

        private bool _useCaptureACClientWindows = false;
        public bool UseCaptureACClientWindows {
            get { return _useCaptureACClientWindows; }
            set {
                _useCaptureACClientWindows = value;
                NotifyOfPropertyChange(() => UseCaptureACClientWindows);
                NotifyOfPropertyChange(() => CaptureACClientWindows);
            }
        }
        private bool _captureACClientWindows = Database.Settings.ShouldEatClients;
        public bool CaptureACClientWindows {
            get {
                if (UseCaptureACClientWindows)
                    return _captureACClientWindows;
                else
                    return Database.Settings.ShouldEatClients;
            }
            set {
                _captureACClientWindows = value;
                NotifyOfPropertyChange(() => CaptureACClientWindows);
            }
        }

        private bool _useClientRelaunchDelayMilliseconds = false;
        public bool UseClientRelaunchDelayMilliseconds {
            get { return _useClientRelaunchDelayMilliseconds; }
            set {
                _useClientRelaunchDelayMilliseconds = value;
                NotifyOfPropertyChange(() => UseClientRelaunchDelayMilliseconds);
                NotifyOfPropertyChange(() => ClientRelaunchDelayMilliseconds);
            }
        }
        private int _clientRelaunchDelayMilliseconds = Database.Settings.ClientRelaunchDelayMilliseconds;
        public int ClientRelaunchDelayMilliseconds {
            get {
                if (UseClientRelaunchDelayMilliseconds)
                    return _clientRelaunchDelayMilliseconds;
                else
                    return Database.Settings.ClientRelaunchDelayMilliseconds;
            }
            set {
                _clientRelaunchDelayMilliseconds = value;
                NotifyOfPropertyChange(() => ClientRelaunchDelayMilliseconds);
            }
        }

        private bool _useClientLaunchIntervalMilliseconds = false;
        public bool UseClientLaunchIntervalMilliseconds {
            get { return _useClientLaunchIntervalMilliseconds; }
            set {
                _useClientLaunchIntervalMilliseconds = value;
                NotifyOfPropertyChange(() => UseClientLaunchIntervalMilliseconds);
                NotifyOfPropertyChange(() => ClientLaunchIntervalMilliseconds);
            }
        }
        private int _clientLaunchIntervalMilliseconds = Database.Settings.ClientLaunchIntervalMilliseconds;
        public int ClientLaunchIntervalMilliseconds {
            get {
                if (UseClientLaunchIntervalMilliseconds)
                    return _clientLaunchIntervalMilliseconds;
                else
                    return Database.Settings.ClientLaunchIntervalMilliseconds;
            }
            set {
                _clientLaunchIntervalMilliseconds = value;
                NotifyOfPropertyChange(() => ClientLaunchIntervalMilliseconds);
            }
        }

        private Account _account = new Account();
        public Account Account {
            get { return _account; }
            set {
                isEditing = true;
                _account = value;
                SelectedServer = Database.Servers.Items.Where(s => _account.ServerId == 0 || s.Id == _account.ServerId).FirstOrDefault();
                FriendlyName = _account.FriendlyName;
                Username = _account.Username;
                Password = _account.Password;
                UseCaptureACClientWindows = _account.UseShouldEatClients;
                CaptureACClientWindows = _account.ShouldEatClients;
                UseACClientPath = _account.UseACClientPath;
                ACClientPath = _account.ACClientPath;
                UseACClientPrefsPath = _account.UseACClientPrefsPath;
                UseClientLaunchIntervalMilliseconds = _account.UseClientLaunchIntervalMilliseconds;
                ClientLaunchIntervalMilliseconds = _account.ClientLaunchIntervalMilliseconds;
                UseClientRelaunchDelayMilliseconds = _account.UseClientRelaunchDelayMilliseconds;
                ClientRelaunchDelayMilliseconds = _account.ClientRelaunchDelayMilliseconds;
                DecalPlugins.Clear();
                DecalPlugins.AddRange(_account.DecalPlugins);
                DecalNetworkFilters.Clear();
                DecalNetworkFilters.AddRange(_account.DecalNetworkFilters);
                NotifyOfPropertyChange(() => Account);
                NotifyOfPropertyChange(() => WindowTitle);
            }
        }

        public string WindowTitle { get => isEditing ? "Edit Account" : "New Account"; }

        private Server _selectedServer;
        public Server SelectedServer {
            get {
                if (_selectedServer == null)
                    _selectedServer = Database.Servers.Items.FirstOrDefault();

                return _selectedServer;
            }
            set {
                _selectedServer = value;
                NotifyOfPropertyChange(() => SelectedServer);
            }
        }

        private bool _showPassword;
        public bool ShowPassword {
            get { return _showPassword; }
            set {
                _showPassword = value;
                NotifyOfPropertyChange(() => ShowPassword);
            }
        }

        private string _friendlyName;
        public string FriendlyName {
            get { return _friendlyName; }
            set {
                _friendlyName = value;
                NotifyOfPropertyChange(() => FriendlyName);
            }
        }

        private string _username;
        public string Username {
            get { return _username; }
            set {
                _username = value;
                NotifyOfPropertyChange(() => Username);
            }
        }

        private string _password;
        public string Password {
            get { return _password; }
            set {
                _password = value;
                NotifyOfPropertyChange(() => Password);
            }
        }

        public AccountFormViewModel(IEventAggregator eventAggregator) {
            this.eventAggregator = eventAggregator;
        }

        protected override void OnActivate() {
            eventAggregator.Subscribe(this);
            SetupDecalPlugins();

            base.OnActivate();
        }

        protected override void OnDeactivate(bool close) {
            eventAggregator.Unsubscribe(this);
            base.OnDeactivate(close);
        }

        private void SetupDecalPlugins() {
            var existingPluginBlacklistNames = DecalPlugins.Select(dp => dp.Name);
            foreach (var decalPlugin in DecalHelpers.GetPlugins()) {
                if (!existingPluginBlacklistNames.Contains(decalPlugin.Name)) {
                    DecalPlugins.Add(decalPlugin);
                }
            }

            var existingFilterBlacklistNames = DecalNetworkFilters.Select(dnf => dnf.Name);
            foreach (var decalFilter in DecalHelpers.GetNetworkFilters()) {
                if (!existingFilterBlacklistNames.Contains(decalFilter.Name)) {
                    DecalNetworkFilters.Add(decalFilter);
                }
            }

            NotifyOfPropertyChange(() => DecalPlugins);
            NotifyOfPropertyChange(() => DecalNetworkFilters);
        }

        public void BrowseACClientPath() {
            OpenFileDialog openFileDialog = new OpenFileDialog() {
                FileName = Path.GetFileName(ACClientPath),
                InitialDirectory = Path.GetDirectoryName(ACClientPath)
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
                ACClientPath = openFileDialog.FileName;

            openFileDialog.Dispose();
        }

        public void BrowseACClientPrefsPath() {
            OpenFileDialog openFileDialog = new OpenFileDialog() {
                FileName = Path.GetFileName(ACClientPrefsPath),
                InitialDirectory = Path.GetDirectoryName(ACClientPrefsPath)
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
                ACClientPrefsPath = openFileDialog.FileName;

            openFileDialog.Dispose();
        }

        public async void Save() {
            Account.FriendlyName = FriendlyName;
            Account.Username = Username;
            Account.Password = Password;
            Account.ServerId = SelectedServer.Id;
            Account.UseACClientPath = UseACClientPath;
            Account.ACClientPath = ACClientPath;
            Account.UseACClientPrefsPath = UseACClientPrefsPath;
            Account.ACClientPrefsPath = ACClientPrefsPath;
            Account.UseShouldEatClients = UseCaptureACClientWindows;
            Account.ShouldEatClients = CaptureACClientWindows;
            Account.UseClientLaunchIntervalMilliseconds = UseClientLaunchIntervalMilliseconds;
            Account.ClientLaunchIntervalMilliseconds = ClientLaunchIntervalMilliseconds;
            Account.UseClientRelaunchDelayMilliseconds = UseClientRelaunchDelayMilliseconds;
            Account.ClientRelaunchDelayMilliseconds = ClientRelaunchDelayMilliseconds;

            foreach (var plugin in DecalPlugins.ToArray()) {
                if (Account.DecalPlugins.Contains(plugin) && !plugin.Blacklisted && plugin.Id != 0)
                    await Database.DecalPlugins.Remove(plugin);
                else if (!Account.DecalPlugins.Contains(plugin) && plugin.Blacklisted) {
                    plugin.AccountId = Account.Id;
                    await Database.DecalPlugins.Upsert(plugin);
                }
            }

            foreach (var filter in DecalNetworkFilters.ToArray()) {
                if (Account.DecalNetworkFilters.Contains(filter) && !filter.Blacklisted && filter.Id != 0)
                    await Database.DecalNetworkFilters.Remove(filter);
                else if (!Account.DecalNetworkFilters.Contains(filter) && filter.Blacklisted) {
                    filter.AccountId = Account.Id;
                    await Database.DecalNetworkFilters.Upsert(filter);
                }
            }

            var error = Account.Validate();
            if (!string.IsNullOrEmpty(error)) {
                MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(error, "Invalid Account", MessageBoxButton.OK);
                return;
            }

            await Database.Accounts.Upsert(Account);

            TryClose();
        }

        public void Cancel() {
            TryClose();
        }
    }
}
