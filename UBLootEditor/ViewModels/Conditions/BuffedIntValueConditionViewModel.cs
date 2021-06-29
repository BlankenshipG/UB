using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.IntValueCondition;
using System.Linq;

namespace UBLootEditor.ViewModels.Conditions {
    public class BuffedIntValueConditionViewModel : LootConditionBaseViewModel {

        [IgnoreDataMember]
        public IEnumerable<IntValueKey> AvailableValues {
            get {
                var values = Enum.GetValues(typeof(IntValueKey)).OfType<IntValueKey>()
                    .Where(x => {
                        var memberInfos = typeof(IntValueKey).GetMember(x.ToString());
                        var enumValueMemberInfo = memberInfos.FirstOrDefault(m => m.DeclaringType == typeof(IntValueKey));
                        return enumValueMemberInfo.GetCustomAttributes(typeof(HasBuffedValueAttribute), false).Length > 0;
                    }).ToList();
                values.Sort((a, b) => a.ToString().CompareTo(b.ToString()));

                return values;
            }
        }

        private BuffedIntValueOperatorType _operator = BuffedIntValueOperatorType.IsGreaterThanOrEqualTo;
        [IgnoreDataMember]
        public BuffedIntValueOperatorType Operator {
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

        private IntValueKey key = IntValueKey.ArmorLevel;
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

        public BuffedIntValueConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator BuffedIntValueConditionViewModel(BuffedIntValueCondition condition) {
            return new BuffedIntValueConditionViewModel() {
                Key = condition.Key,
                Operator = condition.Operator,
                Value = condition.Value
            };
        }

        public static explicit operator BuffedIntValueCondition(BuffedIntValueConditionViewModel conditionVM) {
            return new BuffedIntValueCondition() {
                Key = conditionVM.Key,
                Operator = conditionVM.Operator,
                Value = conditionVM.Value
            };
        }
        #endregion Model Conversions
    }
}