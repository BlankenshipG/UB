using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.MultipleCondition;
using static UBLootEditor.Models.LootConditions.RootCondition;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class RootConditionViewModel : LootConditionBaseViewModel {
        private LootAction action = LootAction.Keep;
        [IgnoreDataMember]
        public LootAction Action {
            get => action;
            set {
                if (action == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    action = value;
                    OnPropertyChanged("Action");
                    OnPropertyChanged("IsKeepUpToAction");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "Action", value));
                }
            }
        }

        private ExpectedResultType expectedResult = ExpectedResultType.True;
        [IgnoreDataMember]
        public ExpectedResultType ExpectedResult {
            get => expectedResult;
            set {
                if (expectedResult == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    expectedResult = value;
                    OnPropertyChanged("ExpectedResult");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "ExpectedResult", value));
                }
            }
        }

        internal override void SetParentRule(LootRuleViewModel lootRuleViewModel) {
            base.SetParentRule(lootRuleViewModel);
            foreach (var child in Children) {
                child.SetParentRule(lootRuleViewModel);
            } 
        }

        private MultipleConditionType multipleType = MultipleConditionType.All;
        [IgnoreDataMember]
        public MultipleConditionType MultipleType {
            get => multipleType;
            set {
                if (multipleType == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    multipleType = value;
                    OnPropertyChanged("MultipleType");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "MultipleType", value));
                }
            }
        }

        private bool isKeepUpToAction = false;
        [IgnoreDataMember]
        public bool IsKeepUpToAction {
            get => isKeepUpToAction;
            set {
                if (isKeepUpToAction == value)
                    return;
                isKeepUpToAction = value;
                OnPropertyChanged("IsKeepUpToAction");
            }
        }

        private int keepUpToCount = 1;
        [IgnoreDataMember]
        public int KeepUpToCount {
            get => keepUpToCount;
            set {
                if (keepUpToCount == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    keepUpToCount = value;
                    OnPropertyChanged("KeepUpToCount");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "KeepUpToCount", value));
                }
            }
        }

        public ObservableCollection<LootConditionBaseViewModel> Children { get; set; } = new ObservableCollection<LootConditionBaseViewModel>();

        public RootConditionViewModel() : base() {

        }

        #region RootCondition Model Conversions
        public static explicit operator RootConditionViewModel(RootCondition rootCondition) {
            var rootVM = new RootConditionViewModel() {
                Action = rootCondition.Action,
                ExpectedResult = rootCondition.ExpectedResult,
                MultipleType = rootCondition.MultipleType
            };

            foreach (var child in rootCondition.Children) {
                rootVM.Children.Add((LootConditionBaseViewModel)child);
            }

            return rootVM;
        }

        public static explicit operator RootCondition(RootConditionViewModel dirVM) {
            //var vtcLootRules = new cLootRules();

            //return vtcLootRules;
            return null;
        }
        #endregion RootCondition Model Conversions
    }
}
