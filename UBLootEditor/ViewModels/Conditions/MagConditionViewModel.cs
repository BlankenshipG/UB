using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.MagCondition;
using System.Linq;
using System;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class MagConditionViewModel : LootConditionBaseViewModel {
        public bool HasExtraFields {
            get => ValueType == MagValueType.BuffedMeleeTarget;
        }

        private MagValueType _valueType = MagValueType.BuffedMedianDamage;
        [IgnoreDataMember]
        public MagValueType ValueType {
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
                OnPropertyChanged("HasExtraFields");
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

        private double _targetMeleeDefenseValue = 0;
        [IgnoreDataMember]
        public double TargetMeleeDefenseValue {
            get => _targetMeleeDefenseValue;
            set {
                if (_targetMeleeDefenseValue == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _targetMeleeDefenseValue = value;
                    OnPropertyChanged("TargetMeleeDefenseValue");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "TargetMeleeDefenseValue", value));
                }
            }
        }

        private double _targetAttackBonusValue = 0;
        [IgnoreDataMember]
        public double TargetAttackBonusValue {
            get => _targetAttackBonusValue;
            set {
                if (_targetAttackBonusValue == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _targetAttackBonusValue = value;
                    OnPropertyChanged("TargetAttackBonusValue");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "TargetAttackBonusValue", value));
                }
            }
        }

        public MagConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator MagConditionViewModel(MagCondition condition) {
            return new MagConditionViewModel() {
                ValueType = condition.ValueType,
                Value = condition.Value,
                TargetAttackBonusValue = condition.TargetAttackBonusValue,
                TargetMeleeDefenseValue = condition.TargetMeleeDefenseValue
            };
        }

        public static explicit operator MagCondition(MagConditionViewModel conditionVM) {
            return new MagCondition() {
                ValueType = conditionVM.ValueType,
                Value = conditionVM.Value,
                TargetAttackBonusValue = conditionVM.TargetAttackBonusValue,
                TargetMeleeDefenseValue = conditionVM.TargetMeleeDefenseValue
            };
        }
        #endregion Model Conversions
    }
}