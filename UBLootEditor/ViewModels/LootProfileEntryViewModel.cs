using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models;

namespace UBLootEditor.ViewModels {
    [Serializable]
    public class LootProfileEntryViewModel : INotifyPropertyChanged {
        [IgnoreDataMember]
        public LootProfileViewModel profile { get; set; }

        public LootProfileEntryViewModel(LootProfileViewModel profile) {
            this.profile = profile;
        }

        internal LootProfileEntryViewModel GetPreviousEntry() {
            if (Position > 0)
                return Parent.Children[Position - 1];
            else if (Position == 0 && Parent.Children.Count > 1)
                return Parent.Children[Position + 1];
            else
                return Parent;
        }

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
                OnPropertyChanged("DisplayName");
            }
        }

        [IgnoreDataMember]
        public string DisplayName { get => (this is LootDirectoryViewModel) ? Name.Trim(new char[] { ' ', '*' }) : Name.Trim(); }

        [NonSerialized]
        private LootDirectoryViewModel parent = null;
        [IgnoreDataMember]
        public LootDirectoryViewModel Parent {
            get => parent;
            set {
                if (parent == value)
                    return;
                parent = value;
                OnPropertyChanged("Parent");
            }
        }

        [IgnoreDataMember]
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

        [NonSerialized]
        private DragOverStates dragOverState = DragOverStates.None;
        [IgnoreDataMember]
        public DragOverStates DragOverState {
            get => dragOverState;
            set {
                if (dragOverState == value)
                    return;
                dragOverState = value;
                OnPropertyChanged("DragOverState");
            }
        }

        [NonSerialized]
        private bool isSelected = false;
        [IgnoreDataMember]
        public bool IsSelected {
            get => isSelected;
            set {
                if (isSelected == value)
                    return;
                isSelected = value;
                OnPropertyChanged("IsSelected");
                profile.SelectedRule = this;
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

        [NonSerialized]
        private bool visibleSelf = true;
        [IgnoreDataMember]
        public bool VisibleSelf {
            get => visibleSelf;
            set {
                if (visibleSelf == value)
                    return;
                visibleSelf = value;
                OnPropertyChanged("VisibleSelf");
            }
        }

        [NonSerialized]
        private bool visibleChildOrSelf = true;
        [IgnoreDataMember]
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

        internal virtual void FixAfterPasting() {
            this.profile = AppViewModel.Instance.Profile;
        }

        #region INotifyPropertyChanged Members
        [field: NonSerialized]
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion INotifyPropertyChanged Members
    }
}