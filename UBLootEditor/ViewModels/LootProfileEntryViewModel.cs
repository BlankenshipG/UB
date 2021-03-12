using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models;

namespace UBLootEditor.ViewModels {
    public class LootProfileEntryViewModel : INotifyPropertyChanged {
        private string name = "New";
        public string Name {
            get => name;
            set {
                name = value;
                OnPropertyChanged("Name");
            }
        }

        private bool isEnabled = true;
        public bool IsEnabled {
            get => isEnabled;
            set {
                isEnabled = value;
                OnPropertyChanged("IsEnabled");
            }
        }

        private bool visibleSelf = true;
        public bool VisibleSelf {
            get => visibleSelf;
            set {
                visibleSelf = value;
                OnPropertyChanged("VisibleSelf");
            }
        }

        private bool visibleChildOrSelf = true;
        public bool VisibleChildOrSelf {
            get => visibleChildOrSelf;
            set {
                visibleChildOrSelf = value;
                OnPropertyChanged("VisibleChildOrSelf");
            }
        }

        internal virtual void CheckVisibility(string searchText) {
            VisibleSelf = string.IsNullOrEmpty(searchText) || Name.ToLower().Contains(searchText);
            VisibleChildOrSelf = VisibleSelf;
        }

        #region INotifyPropertyChanged Members
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) {
            if (PropertyChanged != null) {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        #endregion INotifyPropertyChanged Members
    }
}