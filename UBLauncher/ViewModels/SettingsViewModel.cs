using Caliburn.Micro;
using UBLauncher.ViewModels.Settings;

namespace UBLauncher.ViewModels {
    class SettingsViewModel : Conductor<object> {
        private SimpleContainer container;
        private readonly IWindowManager windowManager;

        public SettingsViewModel(IWindowManager windowManager, SimpleContainer container) {
            this.container = container;
            this.windowManager = windowManager;
            ShowGlobalDefaults();
        }

        public void ShowGlobalDefaults() {
            ActivateItem(container.GetInstance<GlobalDefaultsViewModel>());
        }

        public void ShowLoginCommands() {
            ActivateItem(container.GetInstance<LoginCommandsViewModel>());
        }

        public void ShowAccounts() {
            ActivateItem(container.GetInstance<AccountsViewModel>());
        }

        public void ShowServers() {
            ActivateItem(container.GetInstance<ServersViewModel>());
        }
    }
}
