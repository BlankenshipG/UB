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
    public class CharacterSkillCondition : LootConditionBase {
        public enum SkillOperator {
            Base = 1,
            Buffed = 2
        }

        public SkillID SkillId { get; set; } = SkillID.Alchemy;
        public SkillOperator Operator { get; set; } = SkillOperator.Buffed;
        public int MinSkill { get; set; } = 0;
        public int MaxSkill { get; set; } = 999;

        public CharacterSkillCondition() : base() {
            ConditionType = LootConditionType.CharacterSkill;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new CharacterSkillCondition() {
                MinSkill = MinSkill,
                MaxSkill = MaxSkill,
                SkillId = SkillId,
                Operator = Operator
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator CharacterSkillCondition(VTClassic.CharacterBaseSkill iRule) {
            return new CharacterSkillCondition() {
                MinSkill = iRule.minskill,
                MaxSkill = iRule.maxskill,
                SkillId = (SkillID)iRule.vk,
                Operator = SkillOperator.Base
            };
        }

        public static explicit operator CharacterSkillCondition(VTClassic.CharacterSkillGE iRule) {
            return new CharacterSkillCondition() {
                MinSkill = iRule.keyval,
                SkillId = (SkillID)iRule.vk,
                Operator = SkillOperator.Buffed
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.CharacterBaseSkill(CharacterSkillCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.CharacterBaseSkill() {
                minskill = condition.MinSkill,
                maxskill = condition.MaxSkill,
                vk = (VTClassic.VTCSkillID)condition.SkillId
            };
        }

        public static explicit operator VTClassic.CharacterSkillGE(CharacterSkillCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.CharacterSkillGE() {
                keyval = condition.MinSkill,
                vk = (VTClassic.VTCSkillID)condition.SkillId
            };
        }
        #endregion VTClassic Conversions
    }
}
