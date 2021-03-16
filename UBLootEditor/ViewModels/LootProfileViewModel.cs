using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using UBLootEditor.Models;

namespace UBLootEditor.ViewModels {
    [Serializable]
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

        [NonSerialized]
        private LootProfile profile;
        [IgnoreDataMember]
        public LootDirectoryViewModel RootDirectory { get; private set; }

        [NonSerialized]
        private LootProfileEntryViewModel _selectedRule = null;
        [IgnoreDataMember]
        public LootProfileEntryViewModel SelectedRule {
            get => _selectedRule;
            set {
                _selectedRule = value;
                OnPropertyChanged("SelectedRule");
            }
        }

        public LootProfileViewModel(LootProfile profile) {
            this.profile = profile;
            var root = new LootDirectoryViewModel(new LootDirectoryEntry(), this) { Name = "Root" };
            foreach (var child in profile.Rules) {
                if (child is LootDirectoryEntry lootDirectoryEntry)
                    root.AddChild(new LootDirectoryViewModel(lootDirectoryEntry, this) { Parent = root });
                else if (child is LootRuleEntry lootRuleEntry)
                    root.AddChild(new LootRuleViewModel(lootRuleEntry, this) { Parent = root });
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

        #region Cut Command
        [NonSerialized]
        private ICommand mCut;

        [IgnoreDataMember]
        public ICommand CutCommand {
            get {
                if (mCut == null) {
                    mCut = new Commands.CutProfileEntry();
                }
                return mCut;
            }
            set {
                mCut = value;
            }
        }
        #endregion Copy Command
        #region Copy Command
        [NonSerialized]
        private ICommand mCopy;

        [IgnoreDataMember]
        public ICommand CopyCommand {
            get {
                if (mCopy == null) {
                    mCopy = new Commands.CopyProfileEntry();
                }
                return mCopy;
            }
            set {
                mCopy = value;
            }
        }
        #endregion Copy Command
        #region Duplicate Command
        [NonSerialized]
        private ICommand mDuplicate;

        [IgnoreDataMember]
        public ICommand DuplicateCommand {
            get {
                if (mDuplicate == null) {
                    mDuplicate = new Commands.DuplicateProfileEntry();
                }
                return mDuplicate;
            }
            set {
                mDuplicate = value;
            }
        }
        #endregion Duplicate Command
        #region Paste Command
        [NonSerialized]
        private ICommand mPaste;

        [IgnoreDataMember]
        public ICommand PasteCommand {
            get {
                if (mPaste == null) {
                    mPaste = new Commands.PasteProfileEntry();
                }
                return mPaste;
            }
            set {
                mPaste = value;
            }
        }
        #endregion Paste Command


        #region Delete Command
        [NonSerialized]
        private ICommand mDelete;

        [IgnoreDataMember]
        public ICommand DeleteCommand {
            get {
                if (mDelete == null) {
                    mDelete = new Commands.DeleteProfileEntry();
                }
                return mDelete;
            }
            set {
                mDelete = value;
            }
        }
        #endregion Delete Command

        #region Toggle Command
        [NonSerialized]
        private ICommand mToggle;

        [IgnoreDataMember]
        public ICommand ToggleCommand {
            get {
                if (mToggle == null) {
                    mToggle = new Commands.ToggleProfileEntry();
                }
                return mToggle;
            }
            set {
                mToggle = value;
            }
        }
        #endregion Toggle Command

        #region INotifyPropertyChanged Members
        [field: NonSerialized]
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion INotifyPropertyChanged Members
    }
}
