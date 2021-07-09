using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.DoubleValueCondition;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class DoubleValueConditionViewModel : LootConditionBaseViewModel {
        [IgnoreDataMember]
        public IEnumerable<DoubleValueKey> AvailableValueKeys {
            get {
                var values = Enum.GetValues(typeof(DoubleValueKey)).OfType<DoubleValueKey>()
                    .Where(x => {
                        var memberInfos = typeof(DoubleValueKey).GetMember(x.ToString());
                        var enumValueMemberInfo = memberInfos.FirstOrDefault(m => m.DeclaringType == typeof(DoubleValueKey));
                        return ValueType == DoubleValueType.Buffed ? enumValueMemberInfo.GetCustomAttributes(typeof(HasBuffedValueAttribute), false).Length > 0 : true;
                    }).ToList();
                values.Sort((a, b) => a.ToString().CompareTo(b.ToString()));

                return values;
            }
        }

        [IgnoreDataMember]
        public IEnumerable<DoubleValueType> AvailableValueTypes {
            get {
                var values = Enum.GetValues(typeof(DoubleValueType)).OfType<DoubleValueType>().ToList();
                values.Sort((a, b) => a.ToString().CompareTo(b.ToString()));

                return values;
            }
        }

        [IgnoreDataMember]
        public IEnumerable<DoubleValueOperatorType> AvailableOperators {
            get {
                var values = Enum.GetValues(typeof(DoubleValueOperatorType)).OfType<DoubleValueOperatorType>()
                    .Where(x => {
                        return ValueType == DoubleValueType.Buffed ? Operator == DoubleValueOperatorType.IsGreaterThanOrEqualTo : true;
                    }).ToList();
                values.Sort((a, b) => a.ToString().CompareTo(b.ToString()));

                return values;
            }
        }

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

        private DoubleValueType _valueType = DoubleValueType.Base;
        [IgnoreDataMember]
        public DoubleValueType ValueType {
            get => _valueType;
            set {
                if (_valueType == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _valueType = value;
                    OnPropertyChanged("ValueType");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "ValueType", value));
                }
                OnPropertyChanged("AvailableValueKeys");
                OnPropertyChanged("AvailableOperators");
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
                Value = condition.Value,
                ValueType = condition.ValueType
            };
        }

        public static explicit operator DoubleValueCondition(DoubleValueConditionViewModel conditionVM) {
            return new DoubleValueCondition() {
                Key = conditionVM.Key,
                Operator = conditionVM.Operator,
                Value = conditionVM.Value,
                ValueType = conditionVM.ValueType
            };
        }
        #endregion Model Conversions
    }
}