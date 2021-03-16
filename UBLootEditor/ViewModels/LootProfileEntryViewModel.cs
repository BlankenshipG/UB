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
        public enum DragOverStates {
            None = 0,
            Above = 1,
            Below = 2
        }

        private string name = "New";
        public string Name {
            get => name;
            set {
                if (name == value)
                    return;
                name = value;
                OnPropertyChanged("Name");
            }
        }
        private LootDirectoryViewModel parent = null;
        public LootDirectoryViewModel Parent {
            get => parent;
            set {
                if (parent == value)
                    return;
                parent = value;
                OnPropertyChanged("Parent");
            }
        }

        public int Position { get => Parent.Children.IndexOf(this); }

        private bool isEnabled = true;
        public bool IsEnabled {
            get => isEnabled;
            set {
                if (isEnabled == value)
                    return;
                isEnabled = value;
                OnPropertyChanged("IsEnabled");
            }
        }

        private DragOverStates dragOverState = DragOverStates.None;
        public DragOverStates DragOverState {
            get => dragOverState;
            set {
                if (dragOverState == value)
                    return;
                dragOverState = value;
                OnPropertyChanged("DragOverState");
            }
        }

        private bool isSelected = false;
        public bool IsSelected {
            get => isSelected;
            set {
                if (isSelected == value)
                    return;
                isSelected = value;
                OnPropertyChanged("IsSelected");
            }
        }

        private bool isExpanded = true;
        public bool IsExpanded {
            get => isExpanded;
            set {
                if (isExpanded == value)
                    return;
                isExpanded = value;
                OnPropertyChanged("IsExpanded");
            }
        }

        private bool visibleSelf = true;
        public bool VisibleSelf {
            get => visibleSelf;
            set {
                if (visibleSelf == value)
                    return;
                visibleSelf = value;
                OnPropertyChanged("VisibleSelf");
            }
        }

        private bool visibleChildOrSelf = true;
        public bool VisibleChildOrSelf {
            get => visibleChildOrSelf;
            set {
                if (visibleChildOrSelf == value)
                    return;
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
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion INotifyPropertyChanged Members
    }
}