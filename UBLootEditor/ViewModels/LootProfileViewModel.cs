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
        public int Count { get; set; } = 0;
        private LootProfile profile;

        public LootProfileViewModel(LootProfile profile) {
            this.profile = profile;
            foreach (var child in profile.Rules) {
                if (child is LootDirectoryEntry lootDirectoryEntry)
                    Rules.Add(new LootDirectoryViewModel(lootDirectoryEntry));
                else if (child is LootRuleEntry lootRuleEntry)
                    Rules.Add(new LootRuleViewModel(lootRuleEntry));
                Count++;
            }
            OnPropertyChanged("Count");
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
