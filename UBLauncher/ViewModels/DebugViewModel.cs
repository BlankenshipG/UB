using Caliburn.Micro;
using UBLauncher.ViewModels.Debug;

namespace UBLauncher.ViewModels {
    class DebugViewModel : Conductor<object> {
        private SimpleContainer container;
        private readonly IWindowManager windowManager;

        public DebugViewModel(IWindowManager windowManager, SimpleContainer container) {
            this.container = container;
            this.windowManager = windowManager;
            ShowNetworkClients();
        }

        public void ShowNetworkClients() {
            ActivateItem(container.GetInstance<NetworkClientsViewModel>());
        }
    }
}
