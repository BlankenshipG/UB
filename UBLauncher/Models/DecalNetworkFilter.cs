using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models {
    public class DecalNetworkFilter : ModelBase {
        private string _name;
        public string Name {
            get => _name;
            set {
                _name = value;
                NotifyOfPropertyChange("Name");
            }
        }

        private bool _blacklisted;
        public bool Blacklisted {
            get => _blacklisted;
            set {
                _blacklisted = value;
                NotifyOfPropertyChange("Blacklisted");
            }
        }

        private string _guid;
        public string Guid {
            get => _guid;
            set {
                _guid = value;
                NotifyOfPropertyChange("Guid");
            }
        }

        private int _profileId;
        public int ProfileId {
            get => _profileId;
            set {
                _profileId = value;
                NotifyOfPropertyChange("ProfileId");
            }
        }

        private int _accountId;
        public int AccountId {
            get => _accountId;
            set {
                _accountId = value;
                NotifyOfPropertyChange("AccountId");
            }
        }
    }
}
