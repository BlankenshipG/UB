using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using UBLauncher.Lib;
using UBLauncher.Models;
using UBLauncher.ViewModels;
using UBLauncher.ViewModels.Importers;
using UBNetworking;
using UBNetworking.Messages;

namespace UBLauncher {
    public class Bootstrapper : BootstrapperBase {
        private readonly SimpleContainer _container = new SimpleContainer();
        private readonly ClientManager _clientManager = new ClientManager();
        private UBNetClient _ubnet;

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
            _ubnet = new UBNetClient("127.0.0.1", 42163, LogException, RunOnAppThread);

            _container.Instance(_container);
            _container.Instance(_clientManager);
            _container.Instance(_ubnet);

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

            _clientManager.Init(_container.GetInstance<IEventAggregator>(), _container.GetInstance<UBNetClient>());
        }

        protected override void OnStartup(object sender, StartupEventArgs e) {
            DoStartup();
        }

        protected override void OnExit(object sender, EventArgs e) {
            _clientManager.Dispose();
            _ubnet.Dispose();
            base.OnExit(sender, e);
        }

        async private void DoStartup() {
            await Database.Initialize();

            _ubnet.SendObject(new ClientInitMessage(Process.GetCurrentProcess().Id, 0, "UBLauncher", ClientInitMessage.ClientTypeEnum.Launcher));

            DisplayRootViewFor<ShellViewModel>();
            _container.Instance(new WindowInteropHelper(Application.MainWindow));
            //DisplayRootViewFor<TestViewModel>();

            if (await Database.db.Table<Server>().CountAsync() == 0) {
                var msg = $"Do you want to import servers/accounts from thwarglauncher?";

                MessageBoxResult messageBoxResult = MessageBox.Show(msg, "Import", MessageBoxButton.YesNo);
                if (messageBoxResult == MessageBoxResult.Yes) {
                    DisplayRootViewFor<ThwargLauncherImporterViewModel>();
                }
            }
        }

        private void LogException(Exception ex) {
            Logger.Log(ex.ToString());
        }

        private void RunOnAppThread(System.Action action) {
            try {
                Application.Dispatcher.Invoke(action);
            }
            catch (TaskCanceledException ex) {
                // this can happen when shutting down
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
