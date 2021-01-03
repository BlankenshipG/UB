using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Events;
using UBLauncher.Models;

namespace UBLauncher.ViewModels.Forms {
    class LoginCommandFormViewModel : Screen {
        private IEventAggregator eventAggregator;
        private bool isEditing = false;

        private LoginCommand _loginCommand = new LoginCommand();
        public LoginCommand LoginCommand {
            get { return _loginCommand; }
            set {
                isEditing = true;
                _loginCommand = value;
                Command = _loginCommand.Command;
                SelectedLoginCommandType = _loginCommand.LoginCommandType;

                NotifyOfPropertyChange(() => LoginCommand);
                NotifyOfPropertyChange(() => WindowTitle);
            }
        }

        private LoginCommandType _selectedLoginCommandType = LoginCommandType.LoginComplete;
        public LoginCommandType SelectedLoginCommandType {
            get => _selectedLoginCommandType;
            set {
                Set(ref _selectedLoginCommandType, value);
                NotifyOfPropertyChange(() => SelectedLoginCommandType);
            }
        }

        public IReadOnlyList<LoginCommandType> LoginCommandTypes { get; } = Enum.GetValues(typeof(LoginCommandType)).Cast<LoginCommandType>().ToList();

        private string _command;
        public string Command {
            get { return _command; }
            set {
                _command = value;
                NotifyOfPropertyChange(() => Command);
            }
        }

        public string WindowTitle { get => isEditing ? "Edit Login Command" : "New Login Command"; }
        
        public LoginCommandFormViewModel(IEventAggregator eventAggregator) {
            this.eventAggregator = eventAggregator;
        }

        public void Save() {
            LoginCommand.Command = Command;
            LoginCommand.LoginCommandType = SelectedLoginCommandType;
            eventAggregator.PublishOnUIThread(new SaveLoginCommandEvent() {
                LoginCommand = LoginCommand
            });
            TryClose();
        }

        public void Cancel() {
            TryClose();
        }
    }
}
