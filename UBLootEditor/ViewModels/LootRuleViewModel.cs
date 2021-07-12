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
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models;
using UBLootEditor.Models.LootConditions;
using UBLootEditor.ViewModels.Conditions;

namespace UBLootEditor.ViewModels {
    [Serializable]
    public class LootRuleViewModel : LootProfileEntryViewModel {
        private RuleConditionFilter type = RuleConditionFilter.All;
        [IgnoreDataMember]
        public RuleConditionFilter Type {
            get => type;
            set {
                if (type == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    type = value;
                    OnPropertyChanged("Type");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "Type", value));
                }
            }
        }

        private RootConditionViewModel rootCondition = null;
        [IgnoreDataMember]
        public RootConditionViewModel RootCondition {
            get => rootCondition;
            set {
                if (rootCondition == value)
                    return;
                rootCondition = value;
                OnPropertyChanged("RootCondition");
            }
        }

        [NonSerialized]
        private LootConditionBaseViewModel _selectedCondition = null;
        [IgnoreDataMember]
        public LootConditionBaseViewModel SelectedCondition {
            get => _selectedCondition;
            set {
                _selectedCondition = value;
                OnPropertyChanged("SelectedCondition");
                OnPropertyChanged("HasConditionSelected");
            }
        }

        [IgnoreDataMember]
        public bool HasConditionSelected {
            get => SelectedCondition != null && SelectedCondition is LootRuleViewModel;
        }

        public LootRuleViewModel() : base() {

        }

        #region AddRuleCondition Command
        [NonSerialized]
        private ICommand mAddRuleCondition;

        [IgnoreDataMember]
        public ICommand AddRuleConditionCommand {
            get {
                if (mAddRuleCondition == null) {
                    mAddRuleCondition = new Commands.AddRuleCondition(AppViewModel.Instance);
                }
                return mAddRuleCondition;
            }
            set {
                mAddRuleCondition = value;
            }
        }
        #endregion AddRuleCondition Command

        #region Model Conversions
        public static explicit operator LootRuleViewModel(LootRuleEntry rule) {
            var ruleVM = new LootRuleViewModel() {
                Name = rule.Name,
                IsEnabled = rule.IsEnabled,
                RootCondition = (RootConditionViewModel)rule.RootCondition,
                Type = RuleConditionFilter.All
            };

            ruleVM.RootCondition.SetParentRule(ruleVM);

            return ruleVM;
        }

        public static explicit operator LootRuleEntry(LootRuleViewModel dirVM) {
            return new LootRuleEntry() {
                IsEnabled = dirVM.IsEnabled,
                Name = dirVM.Name,
                RootCondition = (RootCondition)dirVM.RootCondition
            };
        }
        #endregion Model Conversions

        public override string ToString() {
            return DisplayName;
        }
    }
}
