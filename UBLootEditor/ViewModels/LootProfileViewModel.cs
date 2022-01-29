using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Models;
using UBLootEditor.ViewModels.Conditions;

namespace UBLootEditor.ViewModels {
    [Serializable]
    public class LootProfileViewModel : INotifyPropertyChanged {
        public class SalvageCombinationRule : INotifyPropertyChanged {
            private Material _material = Material.Unknown;
            public Material Material {
                get => _material;
                set {
                    if (value != _material) {
                        _material = value;
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Material"));
                    }
                }
            }

            private string _combineRange = "";
            public string CombineRange {
                get => _combineRange;
                set {
                    if (value != _combineRange) {
                        _combineRange = value;
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CombineRange"));
                    }
                }
            }

            private int _maxValue = 0;
            public int MaxValue {
                get => _maxValue;
                set {
                    if (value != _maxValue) {
                        _maxValue = value;
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("MaxValue"));
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            public SalvageCombinationRule() {
                //if (string.IsNullOrWhiteSpace(CombineRange))
                //    CombineRange = AppViewModel.Instance.Profile.DefaultSalvageCombineRange;
            }
        }

        [IgnoreDataMember]
        public List<Material> AvailableMaterials {
            get {
                var values = Enum.GetValues(typeof(Material)).OfType<Material>()
                    .Where(x => {
                            return SalvageCombinationRules.Count(r => r.Material == x) == 0;
                    }).ToList();
                values.Sort((a, b) => a.ToString().CompareTo(b.ToString()));
                return values;
            }
        }

        private string _searchText = "";
        public string SearchText {
            get => _searchText;
            set {
                _searchText = value;
                OnPropertyChanged("SearchText");
                FilterRules();
            }
        }

        [IgnoreDataMember]
        public string DefaultSalvageCombineRange { get; set; } = "1-6, 7-8, 9, 10";
        [IgnoreDataMember]
        public ObservableCollection<SalvageCombinationRule> SalvageCombinationRules { get; } = new ObservableCollection<SalvageCombinationRule>();

        [IgnoreDataMember]
        public LootDirectoryViewModel RootDirectory { get; set; } = new LootDirectoryViewModel();

        [NonSerialized]
        private bool _isSearchFocused = false;
        [IgnoreDataMember]
        public bool IsSearchFocused {
            get => _isSearchFocused;
            set {
                _isSearchFocused = value;
                OnPropertyChanged("IsSearchFocused");
            }
        }

        [NonSerialized]
        private bool _hasSelectedRule = false;
        [IgnoreDataMember]
        public bool HasSelectedRule {
            get => _hasSelectedRule;
            set {
                _hasSelectedRule = value;
                OnPropertyChanged("HasSelectedRule");
            }
        }

        [NonSerialized]
        private LootProfileEntryViewModel _selectedRule = null;
        [IgnoreDataMember]
        public LootProfileEntryViewModel SelectedRule {
            get => _selectedRule;
            set {
                _selectedRule = value;
                HasSelectedRule = HasSelectedRule || _selectedRule != null;
                OnPropertyChanged("SelectedRule");
                OnPropertyChanged("HasRuleSelected");
                OnPropertyChanged("HasFolderSelected");
            }
        }

        [IgnoreDataMember]
        public bool HasRuleSelected {
            get => SelectedRule != null && SelectedRule is LootRuleViewModel;
        }

        [IgnoreDataMember]
        public bool HasFolderSelected {
            get => SelectedRule != null && SelectedRule is LootDirectoryViewModel;
        }

        public LootProfileViewModel() {
            SalvageCombinationRules.CollectionChanged += SalvageCombinationRules_CollectionChanged;
        }

        private void SalvageCombinationRules_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            OnPropertyChanged("AvailableMaterials");
        }

        internal void FilterRules() {
            Task.Run(() => {
                RootDirectory.CheckVisibility(SearchText.ToLower());
            });
        }

        #region Find Command
        [NonSerialized]
        private ICommand mFind;

        [IgnoreDataMember]
        public ICommand FindCommand {
            get {
                if (mFind == null) {
                    mFind = new Commands.Find();
                }
                return mFind;
            }
            set {
                mFind = value;
            }
        }
        #endregion Find Command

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

        #region NewFolder Command
        [NonSerialized]
        private ICommand mNewFolder;

        [IgnoreDataMember]
        public ICommand NewFolderCommand {
            get {
                if (mNewFolder == null) {
                    mNewFolder = new Commands.NewFolder();
                }
                return mNewFolder;
            }
            set {
                mNewFolder = value;
            }
        }
        #endregion NewFolder Command
        #region NewRule Command
        [NonSerialized]
        private ICommand mNewRule;

        [IgnoreDataMember]
        public ICommand NewRuleCommand {
            get {
                if (mNewRule == null) {
                    mNewRule = new Commands.NewRule();
                }
                return mNewRule;
            }
            set {
                mNewRule = value;
            }
        }
        #endregion NewRule Command

        #region Profile Model Conversions
        public static explicit operator LootProfileViewModel(LootProfile profile) {
            var profileVM = new LootProfileViewModel();
            var root = new LootDirectoryViewModel() { Name = "Root" };
            foreach (var child in profile.Rules) {
                if (child is LootDirectoryEntry lootDirectoryEntry) {
                    var dir = (LootDirectoryViewModel)lootDirectoryEntry;
                    dir.Parent = root;
                    root.AddChild(dir);
                }
                else if (child is LootRuleEntry lootRuleEntry) {
                    var rule = (LootRuleViewModel)lootRuleEntry;
                    rule.Parent = root;
                    root.AddChild(rule);
                }
            }

            profileVM.RootDirectory = root;
            profileVM.DefaultSalvageCombineRange = profile.DefaultSalvageCombineRange;
            profileVM.SalvageCombinationRules.Clear();
            foreach (var rangeKV in profile.SalvageCombineRanges) {
                profileVM.SalvageCombinationRules.Add(new SalvageCombinationRule() {
                    Material = (Material)rangeKV.Key,
                    CombineRange = rangeKV.Value,
                    MaxValue = profile.SalvageCombineValues.ContainsKey(rangeKV.Key) ? profile.SalvageCombineValues[rangeKV.Key] : 0
                });
            }

            return profileVM;
        }

        public static explicit operator LootProfile(LootProfileViewModel profileVM) {
            var combineRanges = new Dictionary<int, string>();
            var combineValues = new Dictionary<int, int>();
            foreach (var rule in profileVM.SalvageCombinationRules) {
                combineRanges.Add((int)rule.Material, rule.CombineRange);
                if (rule.MaxValue > 0)
                    combineValues.Add((int)rule.Material, rule.MaxValue);
            }
            var profile = new LootProfile() {
                Rules = profileVM.RootDirectory.Children.Select(c => (LootProfileEntry)c).ToList(),
                DefaultSalvageCombineRange = profileVM.DefaultSalvageCombineRange,
                SalvageCombineRanges = combineRanges,
                SalvageCombineValues = combineValues
            };
            return profile;
        }
        #endregion Profile Model Conversions

        #region INotifyPropertyChanged Members
        [field: NonSerialized]
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion INotifyPropertyChanged Members
    }
}
