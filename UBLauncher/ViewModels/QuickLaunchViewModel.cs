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

namespace UBLauncher.ViewModels {
    class QuickLaunchViewModel : Screen {
        public BindableCollection<Character> FilteredCharacters { get; set; } = new BindableCollection<Character>();
        public BindableCollection<Account> FilteredAccounts { get; set; } = new BindableCollection<Account>();

        private ClientManager clientManager;
        private IEventAggregator eventAggregator;

        private string _characterFilter = "";
        public string CharacterFilter {
            get {
                return _characterFilter;
            }
            set {
                _characterFilter = value;
                NotifyOfPropertyChange(() => CharacterFilter);
                FilterCharacters();
            }
        }

        private string _accountFilter = "";
        public string AccountFilter {
            get {
                return _accountFilter;
            }
            set {
                _accountFilter = value;
                NotifyOfPropertyChange(() => AccountFilter);
                FilterAccounts();
            }
        }

        public QuickLaunchViewModel(IEventAggregator eventAggregator, ClientManager clientManager) {
            this.clientManager = clientManager;
            this.eventAggregator = eventAggregator;
        }

        protected override void OnActivate() {
            FilterCharacters();
            FilterAccounts();
            clientManager.Clients.CollectionChanged += Clients_CollectionChanged;
            Database.Accounts.Items.CollectionChanged += Accounts_CollectionChanged;
            Database.Characters.Items.CollectionChanged += Characters_CollectionChanged;

            base.OnActivate();
        }

        protected override void OnDeactivate(bool close) {
            clientManager.Clients.CollectionChanged -= Clients_CollectionChanged;
            Database.Accounts.Items.CollectionChanged -= Accounts_CollectionChanged;
            Database.Characters.Items.CollectionChanged -= Characters_CollectionChanged;
            base.OnDeactivate(close);
        }

        private void Clients_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            FilterCharacters();
            FilterAccounts();
        }

        private void Characters_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            FilterCharacters();
        }

        private void Accounts_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            FilterAccounts();
        }

        private void FilterCharacters() {
            FilteredCharacters = new BindableCollection<Character>(Database.Characters.Items.Where(c => {
                return c.Name.ToLower().Contains(CharacterFilter.ToLower());
            }));
            NotifyOfPropertyChange(() => FilteredCharacters);
        }

        private void FilterAccounts() {
            FilteredAccounts = new BindableCollection<Account>(Database.Accounts.Items.Where(c => {
                return c.FriendlyName.ToLower().Contains(AccountFilter.ToLower()) || c.Username.ToLower().Contains(AccountFilter.ToLower());
            }));
            NotifyOfPropertyChange(() => FilteredAccounts);
        }

        public void QuickLaunchCharacter(Character character) {
            eventAggregator.PublishOnUIThread(new QuickLaunchEvent() {
                Account = character.Account,
                Character = character,
                Server = character.Account.Server
            });
        }

        public void QuickLaunchAccount(Account account) {
            eventAggregator.PublishOnUIThread(new QuickLaunchEvent() {
                Account = account,
                Server = account.Server
            });
        }
    }
}
