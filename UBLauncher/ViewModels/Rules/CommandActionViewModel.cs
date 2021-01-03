using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Events;
using UBLauncher.Models.LoginActions;

namespace UBLauncher.ViewModels.Rules {
    class CommandActionViewModel : Screen {
        private IEventAggregator eventAggregator;

        private CommandAction _commandAction = new CommandAction();
        public CommandAction CommandAction {
            get { return _commandAction; }
            set {
                _commandAction = value;
                Command = value.Command;
                NotifyOfPropertyChange(() => CommandAction);
            }
        }


        private string _command;
        public string Command {
            get { return _command; }
            set { _command = value; NotifyOfPropertyChange(() => Command); }
        }


        public CommandActionViewModel(IEventAggregator eventAggregator) {
            this.eventAggregator = eventAggregator;
            Command = CommandAction.Command;
        }

        public void Cancel() {
            TryClose();
        }

        public void Save() {
            CommandAction.Command = Command;

            eventAggregator.PublishOnUIThread(new UpdateCommandActionEvent() {
                CommandAction = CommandAction
            });

            TryClose();
        }
    }
}
