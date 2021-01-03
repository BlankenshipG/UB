using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models.LoginActions {
    public class CommandAction : JobAction {
        private string _command = "";
        [Ignore]
        public string Command {
            get => _command;
            set {
                _command = value;
            }
        }

        public override string Data {
            get => Command;
            set {
                Command = Data;
            }
        }

        public CommandAction() : base() {
            ActionType = LoginActionType.Command;
        }
    }
}
