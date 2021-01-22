using Caliburn.Micro;
using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Lib;

namespace UBLauncher.Models {
    public class Account : ModelBase {
        private string _friendlyName = "";
        public string FriendlyName {
            get => string.IsNullOrEmpty(_friendlyName) ? Username : _friendlyName;
            set {
                _friendlyName = value;
                NotifyOfPropertyChange("FriendlyName");
            }
        }

        private string _username = "";
        public string Username {
            get => _username;
            set {
                _username = value;
                NotifyOfPropertyChange("Username");
            }
        }

        private string _password = "";

        public string Password {
            get => _password;
            set {
                _password = value;
                NotifyOfPropertyChange("Password");
            }
        }

        private int _serverId;
        public int ServerId {
            get => _serverId;
            set {
                _serverId = value;
                NotifyOfPropertyChange("ServerId");
                NotifyOfPropertyChange("Server");
            }
        }

        [Ignore]
        public Server Server { get => Database.Servers.Items.Where(s => s.Id == _serverId).FirstOrDefault(); }
        
        public IEnumerable<Character> Characters {
            get {
                return Database.Characters.Items.Where(c => c.AccountId == Id);
            }
        }

        [Ignore]
        public ClientInstance ActiveClient {
            get {
                return ClientManager.instance.Clients.Where(c => c.AccountName == Username && c.ServerName == Server?.Name).FirstOrDefault();
            }
        }

        [Ignore]
        public bool IsRunning {
            get {
                return ActiveClient != null;
            }
        }

        [Ignore]
        public string ActiveCharacterName {
            get {
                return ActiveClient?.CharacterName;
            }
        }

        [Ignore]
        public string Status {
            get {
                string character = "";
                if (!string.IsNullOrEmpty(ActiveCharacterName))
                    character = $" ({ActiveCharacterName})";
                return IsRunning ? $"Running{character}" : "Offline";
            }
        }

        #region setting overrides
        [Ignore]
        public IEnumerable<DecalPlugin> DecalPlugins { get => Database.DecalPlugins.Items.Where(dp => dp.AccountId == Id); }

        [Ignore]
        public IEnumerable<DecalNetworkFilter> DecalNetworkFilters { get => Database.DecalNetworkFilters.Items.Where(dnf => dnf.AccountId == Id); }

        private bool _useShouldEatClients;
        public bool UseShouldEatClients {
            get => _useShouldEatClients;
            set {
                _useShouldEatClients = value;
                NotifyOfPropertyChange("UseShouldEatClients");
            }
        }

        private bool _shouldEatClients { get; set; }
        public bool ShouldEatClients {
            get {
                if (UseShouldEatClients)
                    return _shouldEatClients;
                else
                    return Database.Settings.ShouldEatClients;
            }
            set {
                _shouldEatClients = value;
                NotifyOfPropertyChange("ShouldEatClients");
            }
        }

        private bool _useACClientPath;
        public bool UseACClientPath {
            get => _useACClientPath;
            set {
                _useACClientPath = value;
                NotifyOfPropertyChange("UseACClientPath");
            }
        }

        private string _acClientPath { get; set; }
        public string ACClientPath {
            get {
                if (UseACClientPath)
                    return _acClientPath;
                else
                    return Database.Settings.ACClientPath;
            }
            set {
                _acClientPath = value;
                NotifyOfPropertyChange("ACClientPath");
            }
        }


        private bool _useACClientPrefsPath;
        public bool UseACClientPrefsPath {
            get => _useACClientPrefsPath;
            set {
                _useACClientPrefsPath = value;
                NotifyOfPropertyChange("UseACClientPrefsPath");
            }
        }

        private string _acClientPrefsPath { get; set; }
        public string ACClientPrefsPath {
            get {
                if (UseACClientPrefsPath)
                    return _acClientPrefsPath;
                else
                    return Database.Settings.ACClientPrefsPath;
            }
            set {
                _acClientPrefsPath = value;
                NotifyOfPropertyChange("ACClientPrefsPath");
            }
        }

        private bool _useClientRelaunchDelayMilliseconds;
        public bool UseClientRelaunchDelayMilliseconds {
            get => _useClientRelaunchDelayMilliseconds;
            set {
                _useClientRelaunchDelayMilliseconds = value;
                NotifyOfPropertyChange("UseClientRelaunchDelayMilliseconds");
            }
        }

        private int _clientRelaunchDelayMilliseconds { get; set; }
        public int ClientRelaunchDelayMilliseconds {
            get {
                if (UseClientRelaunchDelayMilliseconds)
                    return _clientRelaunchDelayMilliseconds;
                else
                    return Database.Settings.ClientRelaunchDelayMilliseconds;
            }
            set {
                _clientRelaunchDelayMilliseconds = value;
                NotifyOfPropertyChange("ClientRelaunchDelayMilliseconds");
            }
        }


        private bool _useClientLaunchIntervalMilliseconds;
        public bool UseClientLaunchIntervalMilliseconds {
            get => _useClientLaunchIntervalMilliseconds;
            set {
                _useClientLaunchIntervalMilliseconds = value;
                NotifyOfPropertyChange("UseClientLaunchIntervalMilliseconds");
            }
        }

        private int _clientLaunchIntervalMilliseconds { get; set; }
        public int ClientLaunchIntervalMilliseconds {
            get {
                if (UseClientLaunchIntervalMilliseconds)
                    return _clientLaunchIntervalMilliseconds;
                else
                    return Database.Settings.ClientLaunchIntervalMilliseconds;
            }
            set {
                _clientLaunchIntervalMilliseconds = value;
                NotifyOfPropertyChange("ClientLaunchIntervalMilliseconds");
            }
        }
        #endregion setting overrides

        public string Validate() {
            if (Database.Accounts.Items.Where(a => a.Id != Id && a.ServerId == ServerId && a.Username == Username).Count() != 0)
                return "An account with that username already exists for this server.";
            if (Database.Accounts.Items.Where(a => a.Id != Id && a.ServerId == ServerId && a.FriendlyName == FriendlyName).Count() != 0)
                return "An account with that friendly name already exists for this server.";
            if (ServerId == 0)
                return "You must select a server for this account.";
            return null;
        }

        public Account() {
            Database.Characters.Items.CollectionChanged += Accounts_CollectionChanged;
            Database.DecalPlugins.Items.CollectionChanged += DecalPlugins_CollectionChanged;
            Database.DecalNetworkFilters.Items.CollectionChanged += DecalNetworkFilters_CollectionChanged;
        }

        private void Accounts_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            if (e.NewItems != null)
                foreach (var item in e.NewItems)
                    if (item is Character c && c.AccountId == Id) {
                        NotifyOfPropertyChange("Characters");
                        return;
                    }

            if (e.OldItems != null)
                foreach (var item in e.OldItems)
                    if (item is Character c && c.AccountId == Id) {
                        NotifyOfPropertyChange("Characters");
                        return;
                    }
        }

        private void DecalNetworkFilters_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            if (e.NewItems != null)
                foreach (var item in e.NewItems)
                    if (item is DecalNetworkFilter pc && pc.ProfileId == Id) {
                        NotifyOfPropertyChange("DecalNetworkFilters");
                        return;
                    }

            if (e.OldItems != null)
                foreach (var item in e.OldItems)
                    if (item is DecalNetworkFilter pc && pc.ProfileId == Id) {
                        NotifyOfPropertyChange("DecalNetworkFilters");
                        return;
                    }
        }

        private void DecalPlugins_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            if (e.NewItems != null)
                foreach (var item in e.NewItems)
                    if (item is DecalPlugin pc && pc.ProfileId == Id) {
                        NotifyOfPropertyChange("DecalPlugins");
                        return;
                    }

            if (e.OldItems != null)
                foreach (var item in e.OldItems)
                    if (item is DecalPlugin pc && pc.ProfileId == Id) {
                        NotifyOfPropertyChange("DecalPlugins");
                        return;
                    }
        }

        public override void Dispose() {
            Database.Characters.Items.CollectionChanged -= Accounts_CollectionChanged;
            Database.DecalPlugins.Items.CollectionChanged -= DecalPlugins_CollectionChanged;
            Database.DecalNetworkFilters.Items.CollectionChanged -= DecalNetworkFilters_CollectionChanged;
            base.Dispose();
        }
    }
}
