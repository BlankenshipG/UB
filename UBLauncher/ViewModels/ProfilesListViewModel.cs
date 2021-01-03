using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels {
    class ProfilesListViewModel : Conductor<object> {
        private IWindowManager windowManager;
        private SimpleContainer container;
        private IEventAggregator eventAggregator;
        public BindableCollection<Profile> Profiles { get => Database.Profiles.Items; }

        public ProfilesListViewModel(IWindowManager windowManager, SimpleContainer container, IEventAggregator eventAggregator) {
            this.windowManager = windowManager;
            this.container = container;
            this.eventAggregator = eventAggregator;
        }

        protected override void OnActivate() {
            Database.Profiles.Items.CollectionChanged += Profiles_CollectionChanged;
            eventAggregator.Subscribe(this);
            RefreshData();
            base.OnActivate();
        }

        protected override void OnDeactivate(bool close) {
            Database.Profiles.Items.CollectionChanged -= Profiles_CollectionChanged;
            eventAggregator.Unsubscribe(this);
            base.OnDeactivate(close);
        }

        private void Profiles_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            RefreshData();
        }

        private void RefreshData() {
            NotifyOfPropertyChange(() => Profiles);
        }

        public void NewProfile() {
            windowManager.ShowDialog(container.GetInstance<EditProfileViewModel>());
        }

        public void ViewProfile(Profile profile) {
            var model = container.GetInstance<ProfileDetailsViewModel>();
            model.Profile = profile;
            ActivateItem(model);
        }

        async public void ToggleProfile(Profile profile) {
            await Database.Profiles.Upsert(profile);
        }

        public void EditProfile(Profile profile) {
            var model = container.GetInstance<EditProfileViewModel>();
            model.Profile = profile;
        }

        async public Task RemoveProfile(Profile profile) {
            await Database.Profiles.Remove(profile);
            RefreshData();
        }
    }
}
