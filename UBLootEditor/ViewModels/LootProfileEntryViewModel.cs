using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models;

namespace UBLootEditor.ViewModels {
    [Serializable]
    public class LootProfileEntryViewModel : INotifyPropertyChanged {
        protected bool ShouldUndoRedoActions => AppViewModel.Instance.ShouldUndoRedoActions && !AppViewModel.UndoRedo.IsExecuting;

        public LootProfileEntryViewModel() {
        }

        public LootProfileViewModel profile => AppViewModel.Instance.Profile;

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

                if (!ShouldUndoRedoActions) {
                    name = value;
                    OnPropertyChanged("Name");
                    OnPropertyChanged("DisplayName");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "Name", value));
                }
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
                try {
                    if (isEnabled == value)
                        return;

                    if (!ShouldUndoRedoActions) {
                        isEnabled = value;
                        OnPropertyChanged("IsEnabled");
                    }
                    else {
                        AppViewModel.UndoRedo.PushCommand(new ToggleRuleCommand(this));
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.ToString()); }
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
                if (IsSelected == value)
                    return;
                isSelected = value;
                OnPropertyChanged("IsSelected");
                if (isSelected)
                    AppViewModel.Instance.Profile.SelectedRule = this;
            }
        }

        private bool isExpanded = true;
        public bool IsExpanded {
            get => isExpanded;
            set {
                if (isExpanded == value || !(this is LootDirectoryViewModel))
                    return;

                if (!ShouldUndoRedoActions) {
                    isExpanded = value;
                    OnPropertyChanged("IsExpanded");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "IsExpanded", value));
                }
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

        internal LootProfileEntryViewModel GetPreviousEntry() {
            if (Position > 0)
                return Parent.Children[Position - 1];
            else if (Position == 0 && Parent.Children.Count > 1)
                return Parent.Children[Position + 1];
            else
                return Parent;
        }

        internal virtual void FixAfterPasting() {

        }

        public static explicit operator LootProfileEntry(LootProfileEntryViewModel entryVM) {
            if (entryVM is LootDirectoryViewModel dirVM)
                return new LootDirectoryEntry() {
                    IsEnabled = dirVM.IsEnabled,
                    IsExpanded = dirVM.IsExpanded,
                    Name = dirVM.Name,
                    Children = dirVM.Children.Select(c => (LootProfileEntry)c).ToList()
                };
            else if (entryVM is LootRuleViewModel ruleVM)
                return new LootRuleEntry() {
                    IsEnabled = ruleVM.IsEnabled,
                    Name = ruleVM.Name,
                    RootCondition = (Models.LootConditions.RootCondition)ruleVM.RootCondition
                };
            else {

                return null;
            }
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