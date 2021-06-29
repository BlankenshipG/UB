using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.BuffedDoubleValueCondition;
using System.Linq;

namespace UBLootEditor.ViewModels.Conditions {
    public class BuffedDoubleValueConditionViewModel : LootConditionBaseViewModel {

        [IgnoreDataMember]
        public IEnumerable<DoubleValueKey> AvailableValues {
            get {
                var values = Enum.GetValues(typeof(DoubleValueKey)).OfType<DoubleValueKey>()
                    .Where(x => {
                        var memberInfos = typeof(DoubleValueKey).GetMember(x.ToString());
                        var enumValueMemberInfo = memberInfos.FirstOrDefault(m => m.DeclaringType == typeof(DoubleValueKey));
                        return enumValueMemberInfo.GetCustomAttributes(typeof(HasBuffedValueAttribute), false).Length > 0;
                    }).ToList();
                values.Sort((a,b) => a.ToString().CompareTo(b.ToString()));

                return values;
            }
        }

        private BuffedDoubleValueOperatorType _operator = BuffedDoubleValueOperatorType.IsGreaterThanOrEqualTo;
        [IgnoreDataMember]
        public BuffedDoubleValueOperatorType Operator {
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

        private DoubleValueKey key = DoubleValueKey.AttackBonus;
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

        public BuffedDoubleValueConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator BuffedDoubleValueConditionViewModel(BuffedDoubleValueCondition condition) {
            return new BuffedDoubleValueConditionViewModel() {
                Key = condition.Key,
                Operator = condition.Operator,
                Value = condition.Value
            };
        }

        public static explicit operator BuffedDoubleValueCondition(BuffedDoubleValueConditionViewModel conditionVM) {
            return new BuffedDoubleValueCondition() {
                Key = conditionVM.Key,
                Operator = conditionVM.Operator,
                Value = conditionVM.Value
            };
        }
        #endregion Model Conversions
    }
}