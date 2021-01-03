using Caliburn.Micro;
using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;

namespace UBLauncher.Models {
    public class Profile : ModelBase {
        private string _name = "New Profile";
        public string Name {
            get => _name;
            set {
                _name = value;
                NotifyOfPropertyChange("Name");
            }
        }

        private bool _enabled;
        public bool Enabled {
            get => _enabled;
            set {
                _enabled = value;
                NotifyOfPropertyChange("Enabled");
            }
        }

        private int _maxClients;
        public int MaxClients {
            get => _maxClients;
            set {
                _maxClients = value;
                NotifyOfPropertyChange("MaxClients");
            }
        }

        private int _launchPriority;
        public int LaunchPriority {
            get => _launchPriority;
            set {
                _launchPriority = value;
                NotifyOfPropertyChange("LaunchPriority");
            }
        }

        [Ignore]
        public IEnumerable<ProfileCharacter> ProfileCharacters { get => Database.ProfileCharacters.Items.Where(pc => pc.ProfileId == Id); }

        [Ignore]
        public IEnumerable<Job> Jobs { get => Database.Jobs.Items.Where(j => j.ProfileId == Id); }

        [Ignore]
        public IEnumerable<LoginCommand> LoginCommands { get => Database.LoginCommands.Items.Where(lc => lc.ProfileId == Id); }

        [Ignore]
        public IEnumerable<DecalPlugin> DecalPlugins { get => Database.DecalPlugins.Items.Where(dp => dp.ProfileId == Id); }

        [Ignore]
        public IEnumerable<DecalNetworkFilter> DecalNetworkFilters { get => Database.DecalNetworkFilters.Items.Where(dnf => dnf.ProfileId == Id); }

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

        public Profile() : base() {
            Database.LoginCommands.Items.CollectionChanged += LoginCommands_CollectionChanged;
            Database.Jobs.Items.CollectionChanged += Jobs_CollectionChanged;
            Database.ProfileCharacters.Items.CollectionChanged += ProfileCharacters_CollectionChanged;
            Database.DecalPlugins.Items.CollectionChanged += DecalPlugins_CollectionChanged;
            Database.DecalNetworkFilters.Items.CollectionChanged += DecalNetworkFilters_CollectionChanged;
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

        private void ProfileCharacters_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            if (e.NewItems != null)
                foreach (var item in e.NewItems)
                    if (item is ProfileCharacter pc && pc.ProfileId == Id) {
                        NotifyOfPropertyChange("ProfileCharacters");
                        return;
                    }

            if (e.OldItems != null)
                foreach (var item in e.OldItems)
                    if (item is ProfileCharacter pc && pc.ProfileId == Id) {
                        NotifyOfPropertyChange("ProfileCharacters");
                        return;
                    }
        }

        private void Jobs_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            if (e.NewItems != null)
                foreach (var item in e.NewItems)
                    if (item is Job j && j.ProfileId == Id) {
                        NotifyOfPropertyChange("Jobs");
                        return;
                    }

            if (e.OldItems != null)
                foreach (var item in e.OldItems)
                    if (item is Job j && j.ProfileId == Id) {
                        NotifyOfPropertyChange("Jobs");
                        return;
                    }
        }

        private void LoginCommands_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            if (e.NewItems != null)
                foreach (var item in e.NewItems)
                    if (item is LoginCommand lc && lc.ProfileId == Id) {
                        NotifyOfPropertyChange("LoginCommands");
                        return;
                    }

            if (e.OldItems != null)
                foreach (var item in e.OldItems)
                    if (item is LoginCommand lc && lc.ProfileId == Id) {
                        NotifyOfPropertyChange("LoginCommands");
                        return;
                    }
        }

        public override void Dispose() {
            Database.LoginCommands.Items.CollectionChanged -= LoginCommands_CollectionChanged;
            Database.Jobs.Items.CollectionChanged -= Jobs_CollectionChanged;
            Database.ProfileCharacters.Items.CollectionChanged -= ProfileCharacters_CollectionChanged;
            Database.DecalPlugins.Items.CollectionChanged -= DecalPlugins_CollectionChanged;
            Database.DecalNetworkFilters.Items.CollectionChanged -= DecalNetworkFilters_CollectionChanged;
            base.Dispose();
        }
    }
}
