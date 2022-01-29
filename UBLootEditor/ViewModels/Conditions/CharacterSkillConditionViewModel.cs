using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.IntValueCondition;
using System.Linq;
using static UBLootEditor.Models.LootConditions.CharacterSkillCondition;
using System;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class CharacterSkillConditionViewModel : LootConditionBaseViewModel {
        [IgnoreDataMember]
        public bool IsRangedOperator { get => Operator == SkillOperator.Base; }

        private SkillID _skillId = SkillID.Alchemy;
        [IgnoreDataMember]
        public SkillID SkillId {
            get => _skillId;
            set {
                if (_skillId == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _skillId = value;
                    OnPropertyChanged("SkillId");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "SkillId", value));
                }
            }
        }

        private SkillOperator _operator = SkillOperator.Buffed;
        [IgnoreDataMember]
        public SkillOperator Operator {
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
                OnPropertyChanged("IsRangedOperator");
            }
        }


        private int _minSkill = 0;
        [IgnoreDataMember]
        public int MinSkill {
            get => _minSkill;
            set {
                if (_minSkill == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _minSkill = value;
                    OnPropertyChanged("MinSkill");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "MinSkill", value));
                }
            }
        }

        private int _maxSkill = 999;
        [IgnoreDataMember]
        public int MaxSkill {
            get => _maxSkill;
            set {
                if (_maxSkill == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _maxSkill = value;
                    OnPropertyChanged("MaxSkill");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "MaxSkill", value));
                }
            }
        }

        public CharacterSkillConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator CharacterSkillConditionViewModel(CharacterSkillCondition condition) {
            return new CharacterSkillConditionViewModel() {
                SkillId = condition.SkillId,
                MinSkill = condition.MinSkill,
                MaxSkill = condition.MaxSkill,
                Operator = condition.Operator
            };
        }

        public static explicit operator CharacterSkillCondition(CharacterSkillConditionViewModel conditionVM) {
            return new CharacterSkillCondition() {
                SkillId = conditionVM.SkillId,
                MinSkill = conditionVM.MinSkill,
                MaxSkill = conditionVM.MaxSkill,
                Operator = conditionVM.Operator
            };
        }
        #endregion Model Conversions
    }
}