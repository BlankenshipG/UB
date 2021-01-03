using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Lib;
using UBLauncher.Models;
using UBLauncher.ViewModels;
using UBLauncher.ViewModels.Importers;

namespace UBLauncher {
    public class Bootstrapper : BootstrapperBase {
        private readonly SimpleContainer _container = new SimpleContainer();
        private readonly ClientManager _clientManager = new ClientManager();
        private NetworkServer _networkServer;

        public Bootstrapper() {
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            Initialize();
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e) {
            try {
                MessageBox.Show(e.ToString());
            }
            catch { }
        }

        protected override void Configure() {
            _container.Instance(_container);
            _container.Instance(_clientManager);
            _container.Instance(_networkServer);

            _container
                .Singleton<IEventAggregator, EventAggregator>()
                .Singleton<IWindowManager, WindowManager>();

            GetType().Assembly.GetTypes()
                .Where(type => {
                    return type.IsClass && type.Name.EndsWith("ViewModel");
                })
                .ToList()
                .ForEach(type => {
                    _container.RegisterPerRequest(type, type.ToString(), type);
                });

            _clientManager.Init(_container.GetInstance<IEventAggregator>());
        }

        protected override void OnStartup(object sender, StartupEventArgs e) {
            DoStartup();
        }

        protected override void OnExit(object sender, EventArgs e) {
            base.OnExit(sender, e);
        }

        async private void DoStartup() {
            await Database.Initialize();
            _networkServer = new NetworkServer(_clientManager);
            DisplayRootViewFor<ShellViewModel>();
            //DisplayRootViewFor<TestViewModel>();

            if (await Database.db.Table<Server>().CountAsync() == 0) {
                var msg = $"Do you want to import servers/accounts from thwarglauncher?";

                MessageBoxResult messageBoxResult = MessageBox.Show(msg, "Import", MessageBoxButton.YesNo);
                if (messageBoxResult == MessageBoxResult.Yes) {
                    DisplayRootViewFor<ThwargLauncherImporterViewModel>();
                }
            }
        }

        protected override object GetInstance(Type service, string key) {
            return _container.GetInstance(service, key);
        }

        protected override IEnumerable<object> GetAllInstances(Type service) {
            return _container.GetAllInstances(service);
        }

        protected override void BuildUp(object instance) {
            _container.BuildUp(instance);
        }
    }
}
