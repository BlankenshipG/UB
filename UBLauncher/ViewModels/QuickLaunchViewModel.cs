using Caliburn.Micro;
using Dwm;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.Models;
using UBNetworking;

namespace UBLauncher.ViewModels {
    class QuickLaunchViewModel : Screen {
        public BindableCollection<Character> FilteredCharacters { get; set; } = new BindableCollection<Character>();
        public BindableCollection<Account> FilteredAccounts { get; set; } = new BindableCollection<Account>();
        public BindableCollection<ClientInstance> RunningClients { get; set; } = new BindableCollection<ClientInstance>();

        private WindowInteropHelper wih;

        public UBNetClient UBNet { get; }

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
        private List<Thumbnail> Thumbnails = new List<Thumbnail>();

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

        public QuickLaunchViewModel(IEventAggregator eventAggregator, ClientManager clientManager, WindowInteropHelper wih, UBNetClient ubnet) {
            this.wih = wih;
            this.UBNet = ubnet;
            this.clientManager = clientManager;
            this.eventAggregator = eventAggregator;
        }

        protected override void OnActivate() {
            DrawThumbnails();
            FilterCharacters();
            FilterAccounts();
            UBNet.Clients.CollectionChanged += Clients_CollectionChanged;
            Database.Accounts.Items.CollectionChanged += Accounts_CollectionChanged;
            Database.Characters.Items.CollectionChanged += Characters_CollectionChanged;
            base.OnActivate();
        }

        private void DrawThumbnails() {
            // TODO: finish this
            return;
            foreach (var thumb in Thumbnails) {
                thumb.SetVisible(false);
                thumb.Dispose();
            }
            Thumbnails.Clear();
            var x = 30;
            var y = 100;
            foreach (var client in UBNet.Clients) {
                if ((IntPtr)client.Hwnd == IntPtr.Zero)
                    continue;

                var t = new Thumbnail(wih.Handle, (IntPtr)client.Hwnd);
                var w = t.GetSourceSize().Width;
                var h = t.GetSourceSize().Height;
                t.SetDestinationRectangle(new System.Drawing.Rectangle(x, y, x+150, y+150));
                t.SetSourceRectangle(new System.Drawing.Rectangle(0, 0, w, h));
                t.SetOpacity(255);
                t.SetSourceClientAreaOnly(true);
                t.SetVisible(true);
                Thumbnails.Add(t);
                x += 160;
            }
        }

        protected override void OnDeactivate(bool close) {
            UBNet.Clients.CollectionChanged -= Clients_CollectionChanged;
            Database.Accounts.Items.CollectionChanged -= Accounts_CollectionChanged;
            Database.Characters.Items.CollectionChanged -= Characters_CollectionChanged;
            foreach (var thumb in Thumbnails) {
                thumb.SetVisible(false);
                thumb.Dispose();
            }
            base.OnDeactivate(close);
        }

        private void Clients_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            FilterCharacters();
            FilterAccounts();
            DrawThumbnails();
            RunningClients = new BindableCollection<ClientInstance>(clientManager.Clients);
            NotifyOfPropertyChange(() => RunningClients);
        }

        private void Characters_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            FilterCharacters();
        }

        private void Accounts_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            FilterAccounts();
        }

        private void FilterCharacters() {
            FilteredCharacters = new BindableCollection<Character>(Database.Characters.Items.Where(c => {
                return c.Name.ToLower().Contains(CharacterFilter.ToLower()) ||
                c.Account.FriendlyName.ToLower().Contains(CharacterFilter.ToLower()) ||
                c.Account.Username.ToLower().Contains(CharacterFilter.ToLower()) || 
                c.Account.Server.Name.ToLower().Contains(CharacterFilter.ToLower());
            }));
            NotifyOfPropertyChange(() => FilteredCharacters);
        }

        private void FilterAccounts() {
            FilteredAccounts = new BindableCollection<Account>(Database.Accounts.Items.Where(c => {
                return c.FriendlyName.ToLower().Contains(AccountFilter.ToLower()) ||
                c.Username.ToLower().Contains(AccountFilter.ToLower()) ||
                c.Server.Name.ToLower().Contains(AccountFilter.ToLower());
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
