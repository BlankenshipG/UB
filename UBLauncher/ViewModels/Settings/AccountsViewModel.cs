using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels.Settings {
    class AccountsViewModel : Screen {
        private IWindowManager windowManager;
        private SimpleContainer container;
        private IEventAggregator eventAggregator;

        public BindableCollection<Account> Accounts { get => Database.Accounts.Items; }

        private bool _showPasswords;
        public bool ShowPasswords {
            get { return _showPasswords; }
            set {
                _showPasswords = value;
                NotifyOfPropertyChange(() => ShowPasswords);
            }
        }

        public AccountsViewModel(IWindowManager windowManager, SimpleContainer container, IEventAggregator eventAggregator) {
            this.windowManager = windowManager;
            this.container = container;
            this.eventAggregator = eventAggregator;
        }

        protected override void OnActivate() {
            eventAggregator.Subscribe(this);
            RefreshData();
            Accounts.CollectionChanged += Accounts_CollectionChanged;
            base.OnActivate();
        }

        protected override void OnDeactivate(bool close) {
            eventAggregator.Unsubscribe(this);
            Accounts.CollectionChanged -= Accounts_CollectionChanged;
            base.OnDeactivate(close);
        }

        private void Accounts_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            RefreshData();
        }

        private void RefreshData() {
            NotifyOfPropertyChange(() => Accounts);
        }

        public void NewAccount() {
            windowManager.ShowDialog(container.GetInstance<Forms.AccountFormViewModel>());
        }

        public void EditAccount(Account account) {
            var model = container.GetInstance<Forms.AccountFormViewModel>();
            model.Account = account;
            windowManager.ShowDialog(model);
        }

        async public void RemoveAccount(Account account) {
            var title = "Delete Confirmation";
            var text = $"Are you SURE you want to delete the account '{account.Username} / {account.FriendlyName}'? This will also delete all characters under this account.";
            MessageBoxResult messageBoxResult = MessageBox.Show(text, title, MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes) {
                await Database.Accounts.Remove(account);
            }
        }
    }
}
