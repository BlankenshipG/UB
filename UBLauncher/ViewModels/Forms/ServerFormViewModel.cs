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

namespace UBLauncher.ViewModels.Forms{
    class ServerFormViewModel : Screen {
        private IEventAggregator eventAggregator;
        private bool isEditing = false;

        private Server _server = new Server();
        public Server Server {
            get { return _server; }
            set {
                isEditing = true;
                _server = value;
                Host = _server.Host;
                Port = _server.Port;
                Name = _server.Name;
                ReadOnlyDat = _server.ReadOnlyDat;
                SelectedServerType = _server.ServerType;

                NotifyOfPropertyChange(() => Server);
                NotifyOfPropertyChange(() => WindowTitle);
            }
        }

        public string WindowTitle { get => isEditing ? "Edit Server" : "New Server"; }

        private ServerType _selectedServerType = Models.ServerType.ACE;
        public ServerType SelectedServerType {
            get {
                return _selectedServerType;
            }
            set {
                _selectedServerType = value;
                NotifyOfPropertyChange(() => SelectedServerType);
            }
        }

        public IReadOnlyList<ServerType> ServerType { get; } = Enum.GetValues(typeof(ServerType)).Cast<ServerType>().ToList();

        private string _name;
        public string Name {
            get => _name;
            set {
                _name = value;
                NotifyOfPropertyChange(() => Name);
            }
        }

        private string _host;
        public string Host {
            get => _host;
            set {
                _host = value;
                NotifyOfPropertyChange(() => Host);
            }
        }

        private int _port = 9000;
        public int Port {
            get {
                return _port;
            }
            set {
                _port = value;
                NotifyOfPropertyChange(() => Port);
            }
        }

        public bool ReadOnlyDat { get; set; } = true;

        public ServerFormViewModel(IEventAggregator eventAggregator) {
            this.eventAggregator = eventAggregator;
        }

        public async void Save() {
            Server.Host = Host;
            Server.Port = Port;
            Server.Name = Name;
            Server.ReadOnlyDat = ReadOnlyDat;
            Server.ServerType = SelectedServerType;

            var error = Server.Validate();
            if (!string.IsNullOrEmpty(error)) {
                MessageBoxResult messageBoxResult = MessageBox.Show(error, "Invalid Server", MessageBoxButton.OK);
                return;
            }

            await Database.Servers.Upsert(Server);

            TryClose();
        }

        public void Cancel() {
            TryClose();
        }
    }
}
