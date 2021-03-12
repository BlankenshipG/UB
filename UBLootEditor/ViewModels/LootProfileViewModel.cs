using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using UBLootEditor.Models;

namespace UBLootEditor.ViewModels {

    public class LootProfileViewModel : INotifyPropertyChanged {
        public ObservableCollection<LootProfileEntryViewModel> Rules { get; } = new ObservableCollection<LootProfileEntryViewModel>();
        private string _searchText;
        public string SearchText {
            get => _searchText;
            set {
                _searchText = value;
                OnPropertyChanged("SearchText");
                FilterRules();
            }
        }

        private LootProfile profile;

        public LootProfileViewModel(LootProfile profile) {
            this.profile = profile;
            foreach (var child in profile.Rules) {
                if (child is LootDirectoryEntry lootDirectoryEntry)
                    Rules.Add(new LootDirectoryViewModel(lootDirectoryEntry));
                else if (child is LootRuleEntry lootRuleEntry)
                    Rules.Add(new LootRuleViewModel(lootRuleEntry));
            }
        }

        private async void FilterRules() {
            var lower = SearchText.ToLower();
            await Task.Run(() => {
                foreach (var rule in Rules) {
                    rule.CheckVisibility(lower);
                }
            });
        }

        #region Update Command
        private ICommand mUpdater;

        public ICommand UpdateCommand {
            get {
                if (mUpdater == null)
                    mUpdater = new Updater();
                return mUpdater;
            }
            set {
                mUpdater = value;
            }
        }

        private class Updater : ICommand {
            public event EventHandler CanExecuteChanged;

            public bool CanExecute(object parameter) {
                return true;
            }

            public void Execute(object parameter) {

            }
        }
        #endregion Update Command

        #region INotifyPropertyChanged Members
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion INotifyPropertyChanged Members
    }
}
