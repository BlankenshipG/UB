using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models {
    public enum LoginCommandType {
        Login = 1,
        LoginComplete = 2
    }

    public class LoginCommand : ModelBase {
        private int _profileId = 0;
        [ForeignKey(typeof(Profile))]
        public int ProfileId {
            get => _profileId;
            set {
                _profileId = value;
                NotifyOfPropertyChange("ProfileId");
            }
        }

        private int _characterId = 0;
        [ForeignKey(typeof(Character))]
        public int CharacterId {
            get => _characterId;
            set {
                _characterId = value;
                NotifyOfPropertyChange("CharacterId");
            }
        }

        private int _order = 0;
        public int Order {
            get => _order;
            set {
                _order = value;
                NotifyOfPropertyChange("Order");
            }
        }

        private string _command = "";
        public string Command {
            get => _command;
            set {
                _command = value;
                NotifyOfPropertyChange("Command");
            }
        }

        private LoginCommandType _loginCommandType = LoginCommandType.LoginComplete;
        public LoginCommandType LoginCommandType {
            get => _loginCommandType;
            set {
                _loginCommandType = value;
                NotifyOfPropertyChange("LoginCommandType");
            }
        }

        private bool _enabled = true;
        public bool Enabled {
            get => _enabled;
            set {
                _enabled = value;
                NotifyOfPropertyChange("Enabled");
            }
        }
    }
}
