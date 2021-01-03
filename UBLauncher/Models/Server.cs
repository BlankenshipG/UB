using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;

namespace UBLauncher.Models {
    public enum ServerType {
        ACE = 1,
        GDLE = 2
    }

    public class Server : ModelBase {
        private Guid _guid;
        public Guid Guid {
            get => _guid;
            set {
                _guid = value;
                NotifyOfPropertyChange("Guid");
            }
        }

        private string _name = "";
        public string Name {
            get => _name;
            set {
                _name = value;
                NotifyOfPropertyChange("Name");
            }
        }

        private string _host = "";
        public string Host {
            get => _host;
            set {
                _host = value;
                NotifyOfPropertyChange("Host");
            }
        }

        private int _port = 9000;
        public int Port {
            get => _port;
            set {
                _port = value;
                NotifyOfPropertyChange("Port");
            }
        }

        private ServerType _serverType = ServerType.ACE;
        public ServerType ServerType {
            get => _serverType;
            set {
                _serverType = value;
                NotifyOfPropertyChange("ServerType");
            }
        }

        private bool _readOnlyDat = true;
        public bool ReadOnlyDat {
            get => _readOnlyDat;
            set {
                _readOnlyDat = value;
                NotifyOfPropertyChange("ReadOnlyDat");
            }
        }

        public IEnumerable<Account> Accounts {
            get {
                return Database.Accounts.Items.Where(a => a.ServerId == Id);
            }
        }

        public string Validate() {
            if (Database.Servers.Items.Where(s => s.Id != Id && s.Name == Name).Count() != 0)
                return "A server with that name already exists.";

            return null;
        }

        public Server() {
            Database.Accounts.Items.CollectionChanged += Accounts_CollectionChanged;
        }

        private void Accounts_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            if (e.NewItems != null)
                foreach (var item in e.NewItems)
                    if (item is Account c && c.ServerId == Id) {
                        NotifyOfPropertyChange("Accounts");
                        return;
                    }

            if (e.OldItems != null)
                foreach (var item in e.OldItems)
                    if (item is Account c && c.ServerId == Id) {
                        NotifyOfPropertyChange("Accounts");
                        return;
                    }
        }

        public override void Dispose() {
            Database.Accounts.Items.CollectionChanged -= Accounts_CollectionChanged;
            base.Dispose();
        }
    }
}
