using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels {
    class ProfileDetailsViewModel : Screen {
        private readonly IEventAggregator eventAggregator;
        private IWindowManager windowManager;
        private SimpleContainer container;

        public Profile Profile { get; set; }

        public ProfileDetailsViewModel(IEventAggregator eventAggregator, IWindowManager windowManager, SimpleContainer container) {
            this.eventAggregator = eventAggregator;
            this.windowManager = windowManager;
            this.container = container;
        }

        protected override void OnActivate() {
            eventAggregator.Subscribe(this);
            base.OnActivate();
        }

        protected override void OnDeactivate(bool close) {
            eventAggregator.Unsubscribe(this);
            base.OnDeactivate(close);
        }

        public void EditProfile() {
            var model = container.GetInstance<EditProfileViewModel>();
            model.Profile = Profile;
            windowManager.ShowDialog(model);
        }

        public async void RemoveProfile() {
            var title = "Delete Confirmation";
            var text = $"Are you sure you want to delete the profile '{Profile.Name}'?";
            MessageBoxResult messageBoxResult = MessageBox.Show(text, title, MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes) {
                await Database.Profiles.Remove(Profile);
            }
        }
    }
}
