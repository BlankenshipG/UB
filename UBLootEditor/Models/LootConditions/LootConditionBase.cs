using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models.LootConditions {
    public enum LootConditionType {
        Root = 1,

        Multiple = 10,

        //Always = 100,
        //Never = 101,

        StringValue = 110,
        IntValue = 111,
        DoubleValue = 112,

        BuffedDoubleValue = 113,
        //BuffedIntValue = 114,

        AnySimilarColor = 1001,
        ArmorTypeSimilarColor = 1002,
        BaseSkillRange = 1003,
    }

    public abstract class LootConditionBase {
        public LootConditionType ConditionType { get; set; } = LootConditionType.Multiple;

        public LootConditionBase() {

        }

        #region Clone
        public abstract LootConditionBase Clone();
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator LootConditionBase(VTClassic.iLootRule iRule) {
            switch (iRule.GetRuleType()) {
                case VTClassic.eLootRuleType.StringValueMatch:
                    return (StringValueCondition)(VTClassic.StringValueMatch)iRule;

                case VTClassic.eLootRuleType.LongValKeyE:
                    return (IntValueCondition)(VTClassic.LongValKeyE)iRule;
                case VTClassic.eLootRuleType.LongValKeyFlagExists:
                    return (IntValueCondition)(VTClassic.LongValKeyFlagExists)iRule;
                case VTClassic.eLootRuleType.LongValKeyGE:
                    return (IntValueCondition)(VTClassic.LongValKeyGE)iRule;
                case VTClassic.eLootRuleType.LongValKeyLE:
                    return (IntValueCondition)(VTClassic.LongValKeyLE)iRule;
                case VTClassic.eLootRuleType.LongValKeyNE:
                    return (IntValueCondition)(VTClassic.LongValKeyNE)iRule;
                //case VTClassic.eLootRuleType.BuffedLongValKeyGE:
                //    return (BuffedIntValueCondition)(VTClassic.BuffedLongValKeyGE)iRule;

                case VTClassic.eLootRuleType.DoubleValKeyGE:
                    return (DoubleValueCondition)(VTClassic.DoubleValKeyGE)iRule;
                case VTClassic.eLootRuleType.DoubleValKeyLE:
                    return (DoubleValueCondition)(VTClassic.DoubleValKeyLE)iRule;
                case VTClassic.eLootRuleType.BuffedDoubleValKeyGE:
                    return (BuffedDoubleValueCondition)(VTClassic.BuffedDoubleValKeyGE)iRule;

                case VTClassic.eLootRuleType.AnySimilarColor:
                    return (OneSimilarColorCondition)(VTClassic.AnySimilarColor)iRule;
                case VTClassic.eLootRuleType.SimilarColorArmorType:
                    return (ArmorTypeSimilarColorCondition)(VTClassic.SimilarColorArmorType)iRule;
                case VTClassic.eLootRuleType.CharacterBaseSkill:
                    return (BaseSkillRangeCondition)(VTClassic.CharacterBaseSkill)iRule;
            }

            return null;
        }

        public virtual bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.iLootRule(LootConditionBase condition) {
            //return new iLootRule();
            return null;
        }
        #endregion VTClassic Conversions
    }
}
