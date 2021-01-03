using Caliburn.Micro;
using Newtonsoft.Json;
using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models {
    public enum LoginActionType {
        Command = 1
    }

    public class JobAction {
        private LoginActionType _actionType = LoginActionType.Command;
        public LoginActionType ActionType {
            get => _actionType;
            set {
                _actionType = value;
            }
        }

        private int _order = 0;
        public int Order {
            get => _order;
            set {
                _order = value;
            }
        }

        private int _jobId = 0;
        public int JobId {
            get => _jobId;
            set {
                _jobId = value;
            }
        }

        public virtual string Data { get; set; }
    }
}
