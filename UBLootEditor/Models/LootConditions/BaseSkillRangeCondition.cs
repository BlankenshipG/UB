using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using UBLootEditor.Lib.Constants;

namespace UBLootEditor.Models.LootConditions {
    public class BaseSkillRangeCondition : LootConditionBase {
        public SkillID SkillId { get; set; } = SkillID.Alchemy;
        public int MinSkill { get; set; } = 0;
        public int MaxSkill { get; set; } = 999;

        public BaseSkillRangeCondition() : base() {
            ConditionType = LootConditionType.BaseSkillRange;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new BaseSkillRangeCondition() {
                MinSkill = MinSkill,
                MaxSkill = MaxSkill,
                SkillId = SkillId
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator BaseSkillRangeCondition(VTClassic.CharacterBaseSkill iRule) {
            return new BaseSkillRangeCondition() {
                MinSkill = iRule.minskill,
                MaxSkill = iRule.maxskill,
                SkillId = (SkillID)iRule.vk
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.CharacterBaseSkill(BaseSkillRangeCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.CharacterBaseSkill() {
                minskill = condition.MinSkill,
                maxskill = condition.MaxSkill,
                vk = (VTClassic.VTCSkillID)condition.SkillId
            };
        }
        #endregion VTClassic Conversions
    }
}
