using Caliburn.Micro;
using GongSolutions.Wpf.DragDrop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels.Settings {
    class LoginCommandsViewModel : Screen, IDropTarget, IHandle<SaveLoginCommandEvent> {
        private IEventAggregator eventAggregator;
        private SimpleContainer container;
        private IWindowManager windowManager;

        public List<LoginCommand> LoginCommands { get; set; }

        public LoginCommandsViewModel(IEventAggregator eventAggregator, SimpleContainer container, IWindowManager windowManager) {
            this.eventAggregator = eventAggregator;
            this.container = container;
            this.windowManager = windowManager;
        }

        protected override void OnActivate() {
            eventAggregator.Subscribe(this);
            RefreshData();
            Database.LoginCommands.Items.CollectionChanged += LoginCommands_CollectionChanged;
            base.OnActivate();
        }

        protected override void OnDeactivate(bool close) {
            Database.LoginCommands.Items.CollectionChanged -= LoginCommands_CollectionChanged;
            eventAggregator.Unsubscribe(this);
            base.OnDeactivate(close);
        }

        private void LoginCommands_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            RefreshData();
        }

        private void RefreshData() {
            LoginCommands = Database.LoginCommands.Items.Where(lc => lc.ProfileId == 0).ToList();
            NotifyOfPropertyChange(() => LoginCommands);
        }

        void IDropTarget.DragOver(IDropInfo dropInfo) {
            dropInfo.DropTargetAdorner = DropTargetAdorners.Insert;
            dropInfo.Effects = DragDropEffects.All;
        }

        async void IDropTarget.Drop(IDropInfo dropInfo) {
            LoginCommand sourceItem = null;

            if (dropInfo.Data is LoginCommand)
                sourceItem = dropInfo.Data as LoginCommand;

            if (sourceItem == null)
                return;

            var currentPos = LoginCommands.IndexOf(sourceItem);
            LoginCommands.Remove(sourceItem);
            LoginCommands.Insert(currentPos < dropInfo.InsertIndex ? dropInfo.InsertIndex - 1 : dropInfo.InsertIndex, sourceItem);
            await UpdateLoginCommandOrder();
            RefreshData();
        }

        BindingGroup _UpdateBindingGroup = new BindingGroup { Name = "Group1" };

        public BindingGroup UpdateBindingGroup {
            get {
                return _UpdateBindingGroup;
            }
            set {
                if (_UpdateBindingGroup != value) {
                    _UpdateBindingGroup = value;
                    NotifyOfPropertyChange(() => UpdateBindingGroup);
                }
            }
        }

        public void NewLoginCommand() {
            windowManager.ShowDialog(container.GetInstance<Forms.LoginCommandFormViewModel>());
        }

        public void EditLoginCommand(LoginCommand loginCommand) {
            var model = container.GetInstance<Forms.LoginCommandFormViewModel>();
            model.LoginCommand = loginCommand;
            windowManager.ShowDialog(model);
        }

        async public void Handle(SaveLoginCommandEvent message) {
            if (message.LoginCommand.Id != 0) {
                await Database.LoginCommands.Update(message.LoginCommand);
            }
            else {
                message.LoginCommand.Order = LoginCommands.Count > 0 ? LoginCommands.Max(lc => lc.Order) : 0;
                await Database.LoginCommands.Add(message.LoginCommand);
            }
        }

        async public void RemoveLoginCommand(LoginCommand command) {
            var title = "Delete Confirmation";
            var text = $"Are you sure you want to delete the login command '{command.Command}'?";
            MessageBoxResult messageBoxResult = MessageBox.Show(text, title, MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes) {
                await Database.LoginCommands.Remove(command);
            }
        }

        async private Task UpdateLoginCommandOrder() {
            for (var i = 0; i < LoginCommands.Count; i++) {
                LoginCommands[i].Order = i;
            }

            for (var i = 0; i < LoginCommands.Count; i++) {
                await Database.LoginCommands.Update(LoginCommands[i]);
            }
        }
    }
}
