using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using System.Linq;
using static UBLootEditor.Models.LootConditions.CharacterLevelCondition;
using System;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class CharacterLevelConditionViewModel : LootConditionBaseViewModel {
        private CharacterLevelOperator _operator = CharacterLevelOperator.LessThanOrEqualTo;
        [IgnoreDataMember]
        public CharacterLevelOperator Operator {
            get => _operator;
            set {
                if (_operator == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _operator = value;
                    OnPropertyChanged("Operator");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "Operator", value));
                }
                OnPropertyChanged("IsRangedOperator");
            }
        }


        private int _value = 0;
        [IgnoreDataMember]
        public int Value {
            get => _value;
            set {
                if (_value == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _value = value;
                    OnPropertyChanged("Value");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "Value", value));
                }
            }
        }

        public CharacterLevelConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator CharacterLevelConditionViewModel(CharacterLevelCondition condition) {
            return new CharacterLevelConditionViewModel() {
                Value = condition.Value,
                Operator = condition.Operator
            };
        }

        public static explicit operator CharacterLevelCondition(CharacterLevelConditionViewModel conditionVM) {
            return new CharacterLevelCondition() {
                Value = conditionVM.Value,
                Operator = conditionVM.Operator
            };
        }
        #endregion Model Conversions
    }
}