using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using System.Linq;
using static UBLootEditor.Models.LootConditions.ObjectClassCondition;
using System;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class ObjectClassConditionViewModel : LootConditionBaseViewModel {
        private ObjectClassOperator _operator = ObjectClassOperator.IsEqualTo;
        [IgnoreDataMember]
        public ObjectClassOperator Operator {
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


        private ObjectClass _value = 0;
        [IgnoreDataMember]
        public ObjectClass Value {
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

        public ObjectClassConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator ObjectClassConditionViewModel(ObjectClassCondition condition) {
            return new ObjectClassConditionViewModel() {
                Value = condition.Value,
                Operator = condition.Operator
            };
        }

        public static explicit operator ObjectClassCondition(ObjectClassConditionViewModel conditionVM) {
            return new ObjectClassCondition() {
                Value = conditionVM.Value,
                Operator = conditionVM.Operator
            };
        }
        #endregion Model Conversions
    }
}