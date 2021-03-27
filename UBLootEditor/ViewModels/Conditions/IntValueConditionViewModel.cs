using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.IntValueCondition;

namespace UBLootEditor.ViewModels.Conditions {
    public class IntValueConditionViewModel : LootConditionBaseViewModel {

        private IntValueOperatorType _operator = IntValueOperatorType.IsEqualTo;
        [IgnoreDataMember]
        public IntValueOperatorType Operator {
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

        private IntValueKey key = IntValueKey.ActivationReqSkillId;
        [IgnoreDataMember]
        public IntValueKey Key {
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

        public IntValueConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator IntValueConditionViewModel(IntValueCondition condition) {
            return new IntValueConditionViewModel() {
                Key = condition.Key,
                Operator = condition.Operator,
                Value = condition.Value
            };
        }

        public static explicit operator IntValueCondition(IntValueConditionViewModel conditionVM) {
            return new IntValueCondition() {
                Key = conditionVM.Key,
                Operator = conditionVM.Operator,
                Value = conditionVM.Value
            };
        }
        #endregion Model Conversions
    }
}