using System;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.StringValueCondition;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class StringValueConditionViewModel : LootConditionBaseViewModel {

        private StringValueOperatorType _operator = StringValueOperatorType.MatchesRegex;
        [IgnoreDataMember]
        public StringValueOperatorType Operator {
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

        private StringValueKey key = StringValueKey.Name;
        [IgnoreDataMember]
        public StringValueKey Key {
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

        private string _value = "";
        [IgnoreDataMember]
        public string Value {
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

        public StringValueConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator StringValueConditionViewModel(StringValueCondition condition) {
            return new StringValueConditionViewModel() {
                Key = condition.Key,
                Operator = condition.Operator,
                Value = condition.Value
            };
        }

        public static explicit operator StringValueCondition(StringValueConditionViewModel conditionVM) {
            return new StringValueCondition() {
                Key = conditionVM.Key,
                Operator = conditionVM.Operator,
                Value = conditionVM.Value
            };
        }
        #endregion Model Conversions
    }
}