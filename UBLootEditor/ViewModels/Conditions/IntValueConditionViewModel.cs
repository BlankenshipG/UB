using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.IntValueCondition;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class IntValueConditionViewModel : LootConditionBaseViewModel {
        [IgnoreDataMember]
        public IEnumerable<IntValueKey> AvailableValueKeys {
            get {
                var values = Enum.GetValues(typeof(IntValueKey)).OfType<IntValueKey>()
                    .Where(x => {
                        var memberInfos = typeof(IntValueKey).GetMember(x.ToString());
                        var enumValueMemberInfo = memberInfos.FirstOrDefault(m => m.DeclaringType == typeof(IntValueKey));
                        return ValueType == IntValueType.Buffed ? enumValueMemberInfo.GetCustomAttributes(typeof(HasBuffedValueAttribute), false).Length > 0 : true;
                    }).ToList();
                values.Sort((a, b) => a.ToString().CompareTo(b.ToString()));

                return values;
            }
        }

        [IgnoreDataMember]
        public IEnumerable<IntValueType> AvailableValueTypes {
            get {
                var values = Enum.GetValues(typeof(IntValueType)).OfType<IntValueType>().ToList();
                values.Sort((a, b) => a.ToString().CompareTo(b.ToString()));

                return values;
            }
        }

        [IgnoreDataMember]
        public IEnumerable<IntValueOperatorType> AvailableOperators {
            get {
                var values = Enum.GetValues(typeof(IntValueOperatorType)).OfType<IntValueOperatorType>()
                    .Where(v => {
                        return ValueType == IntValueType.Base ? true : (v == IntValueOperatorType.IsGreaterThanOrEqualTo);
                    }).ToList();
                values.Sort((a, b) => a.ToString().CompareTo(b.ToString()));

                return values;
            }
        }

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

        private IntValueType _valueType = IntValueType.Base;
        [IgnoreDataMember]
        public IntValueType ValueType {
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
                Value = condition.Value,
                ValueType = condition.ValueType
            };
        }

        public static explicit operator IntValueCondition(IntValueConditionViewModel conditionVM) {
            return new IntValueCondition() {
                Key = conditionVM.Key,
                Operator = conditionVM.Operator,
                Value = conditionVM.Value,
                ValueType = conditionVM.ValueType
            };
        }
        #endregion Model Conversions
    }
}