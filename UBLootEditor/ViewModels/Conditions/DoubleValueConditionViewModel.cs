using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.DoubleValueCondition;

namespace UBLootEditor.ViewModels.Conditions {
    public class DoubleValueConditionViewModel : LootConditionBaseViewModel {

        private DoubleValueOperatorType _operator = DoubleValueOperatorType.IsGreaterThanOrEqualTo;
        [IgnoreDataMember]
        public DoubleValueOperatorType Operator {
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

        private DoubleValueKey key = DoubleValueKey.AcidProt;
        [IgnoreDataMember]
        public DoubleValueKey Key {
            get => key;
            set {
                if (key == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    key = value;
                    OnPropertyChanged("Key");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "Key", value));
                }
            }
        }

        private double _value = 0;
        [IgnoreDataMember]
        public double Value {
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

        public DoubleValueConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator DoubleValueConditionViewModel(DoubleValueCondition condition) {
            return new DoubleValueConditionViewModel() {
                Key = condition.Key,
                Operator = condition.Operator,
                Value = condition.Value
            };
        }

        public static explicit operator DoubleValueCondition(DoubleValueConditionViewModel conditionVM) {
            return new DoubleValueCondition() {
                Key = conditionVM.Key,
                Operator = conditionVM.Operator,
                Value = conditionVM.Value
            };
        }
        #endregion Model Conversions
    }
}