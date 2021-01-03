using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels.Forms {
    class AccountFormViewModel : Screen {
        private IEventAggregator eventAggregator;
        private bool isEditing = false;

        public BindableCollection<Server> Servers { get => Database.Servers.Items; }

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

        async protected override void OnActivate() {
            base.OnActivate();
        }

        public async void Save() {
            Account.FriendlyName = FriendlyName;
            Account.Username = Username;
            Account.Password = Password;
            Account.ServerId = SelectedServer.Id;

            var error = Account.Validate();
            if (!string.IsNullOrEmpty(error)) {
                MessageBoxResult messageBoxResult = MessageBox.Show(error, "Invalid Account", MessageBoxButton.OK);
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
