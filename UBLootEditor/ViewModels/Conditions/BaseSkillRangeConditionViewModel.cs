using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.IntValueCondition;
using System.Linq;

namespace UBLootEditor.ViewModels.Conditions {
    public class BaseSkillRangeConditionViewModel : LootConditionBaseViewModel {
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

        public BaseSkillRangeConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator BaseSkillRangeConditionViewModel(BaseSkillRangeCondition condition) {
            return new BaseSkillRangeConditionViewModel() {
                SkillId = condition.SkillId,
                MinSkill = condition.MinSkill,
                MaxSkill = condition.MaxSkill
            };
        }

        public static explicit operator BaseSkillRangeCondition(BaseSkillRangeConditionViewModel conditionVM) {
            return new BaseSkillRangeCondition() {
                SkillId = conditionVM.SkillId,
                MinSkill = conditionVM.MinSkill,
                MaxSkill = conditionVM.MaxSkill,
            };
        }
        #endregion Model Conversions
    }
}