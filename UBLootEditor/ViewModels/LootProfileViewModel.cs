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
        private string _searchText = "";
        public string SearchText {
            get => _searchText;
            set {
                _searchText = value;
                OnPropertyChanged("SearchText");
                FilterRules();
            }
        }

        private LootProfile profile;
        public LootDirectoryViewModel RootDirectory { get; private set; } = new LootDirectoryViewModel(new LootDirectoryEntry());

        public LootProfileViewModel(LootProfile profile) {
            this.profile = profile;
            var root = new LootDirectoryViewModel(new LootDirectoryEntry());
            foreach (var child in profile.Rules) {
                if (child is LootDirectoryEntry lootDirectoryEntry)
                    root.AddChild(new LootDirectoryViewModel(lootDirectoryEntry) { Parent = root });
                else if (child is LootRuleEntry lootRuleEntry)
                    root.AddChild(new LootRuleViewModel(lootRuleEntry) { Parent = root });
            }
            RootDirectory = root;
            FilterRules();
            OnPropertyChanged("RootDirectory");
        }

        internal void FilterRules() {
            Task.Run(() => {
                RootDirectory.CheckVisibility(SearchText.ToLower());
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
