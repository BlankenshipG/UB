using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using System.Linq;
using static UBLootEditor.Models.LootConditions.CharacterFreePackSpaceCondition;
using System;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class CharacterFreePackSpaceConditionViewModel : LootConditionBaseViewModel {
        private CharacterFreePackSpaceOperator _operator = CharacterFreePackSpaceOperator.GreaterThanOrEqualTo;
        [IgnoreDataMember]
        public CharacterFreePackSpaceOperator Operator {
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

        public CharacterFreePackSpaceConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator CharacterFreePackSpaceConditionViewModel(CharacterFreePackSpaceCondition condition) {
            return new CharacterFreePackSpaceConditionViewModel() {
                Value = condition.Value,
                Operator = condition.Operator
            };
        }

        public static explicit operator CharacterFreePackSpaceCondition(CharacterFreePackSpaceConditionViewModel conditionVM) {
            return new CharacterFreePackSpaceCondition() {
                Value = conditionVM.Value,
                Operator = conditionVM.Operator
            };
        }
        #endregion Model Conversions
    }
}