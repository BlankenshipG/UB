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

        Color = 1000,

        CharacterSkill = 1003,
        CharacterLevel = 1004,
        CharacterFreePackSpace = 1005,

        ObjectClass = 2000,
        Spell = 2001,

        Mag = 10000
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
                // item props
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
                case VTClassic.eLootRuleType.BuffedLongValKeyGE:
                    return (IntValueCondition)(VTClassic.BuffedLongValKeyGE)iRule;

                case VTClassic.eLootRuleType.DoubleValKeyGE:
                    return (DoubleValueCondition)(VTClassic.DoubleValKeyGE)iRule;
                case VTClassic.eLootRuleType.DoubleValKeyLE:
                    return (DoubleValueCondition)(VTClassic.DoubleValKeyLE)iRule;
                case VTClassic.eLootRuleType.BuffedDoubleValKeyGE:
                    return (DoubleValueCondition)(VTClassic.BuffedDoubleValKeyGE)iRule;

                // custom item props
                case VTClassic.eLootRuleType.ObjectClass:
                    return (ObjectClassCondition)(VTClassic.ObjectClassE)iRule;

                // spells
                case VTClassic.eLootRuleType.SpellCountGE:
                    return (SpellCondition)(VTClassic.SpellCountGE)iRule;
                case VTClassic.eLootRuleType.SpellNameMatch:
                    return (SpellCondition)(VTClassic.SpellNameMatch)iRule;
                case VTClassic.eLootRuleType.SpellMatch:
                    return (SpellCondition)(VTClassic.SpellMatch)iRule;

                // colors
                case VTClassic.eLootRuleType.AnySimilarColor:
                    return (ColorCondition)(VTClassic.AnySimilarColor)iRule;
                case VTClassic.eLootRuleType.SimilarColorArmorType:
                    return (ColorCondition)(VTClassic.SimilarColorArmorType)iRule;
                case VTClassic.eLootRuleType.SlotSimilarColor:
                    return (ColorCondition)(VTClassic.SlotSimilarColor)iRule;
                case VTClassic.eLootRuleType.SlotExactPalette:
                    return (ColorCondition)(VTClassic.SlotExactPalette)iRule;

                // character
                case VTClassic.eLootRuleType.CharacterBaseSkill:
                    return (CharacterSkillCondition)(VTClassic.CharacterBaseSkill)iRule;
                case VTClassic.eLootRuleType.CharacterSkillGE:
                    return (CharacterSkillCondition)(VTClassic.CharacterSkillGE)iRule;
                case VTClassic.eLootRuleType.CharacterLevelLE:
                    return (CharacterLevelCondition)(VTClassic.CharacterLevelLE)iRule;
                case VTClassic.eLootRuleType.CharacterLevelGE:
                    return (CharacterLevelCondition)(VTClassic.CharacterLevelGE)iRule;
                case VTClassic.eLootRuleType.CharacterMainPackEmptySlotsGE:
                    return (CharacterFreePackSpaceCondition)(VTClassic.CharacterMainPackEmptySlotsGE)iRule;

                // mag stuff (buffed double/int have been moved under double/int conditions)
                case VTClassic.eLootRuleType.BuffedMedianDamageGE:
                    return (MagCondition)(VTClassic.BuffedMedianDamageGE)iRule;
                case VTClassic.eLootRuleType.BuffedMissileDamageGE:
                    return (MagCondition)(VTClassic.BuffedMissileDamageGE)iRule;
                case VTClassic.eLootRuleType.TotalRatingsGE:
                    return (MagCondition)(VTClassic.TotalRatingsGE)iRule;
                case VTClassic.eLootRuleType.CalcdBuffedTinkedDamageGE:
                    return (MagCondition)(VTClassic.CalcdBuffedTinkedDamageGE)iRule;
                case VTClassic.eLootRuleType.CalcedBuffedTinkedTargetMeleeGE:
                    return (MagCondition)(VTClassic.CalcedBuffedTinkedTargetMeleeGE)iRule;
            }

            return null;
        }

        public virtual bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.iLootRule(LootConditionBase condition) {
            switch (condition.ConditionType) {
                case LootConditionType.CharacterFreePackSpace:
                    return (VTClassic.CharacterMainPackEmptySlotsGE)(CharacterFreePackSpaceCondition)condition;
                case LootConditionType.CharacterLevel:
                    switch (((CharacterLevelCondition)condition).Operator) {
                        case CharacterLevelCondition.CharacterLevelOperator.GreaterThanOrEqualTo:
                            return (VTClassic.CharacterLevelGE)(CharacterLevelCondition)condition;
                        case CharacterLevelCondition.CharacterLevelOperator.LessThanOrEqualTo:
                            return (VTClassic.CharacterLevelLE)(CharacterLevelCondition)condition;
                    }
                    break;
                case LootConditionType.CharacterSkill:
                    switch (((CharacterSkillCondition)condition).Operator) {
                        case CharacterSkillCondition.SkillOperator.Base:
                            return (VTClassic.CharacterBaseSkill)(CharacterSkillCondition)condition;
                        case CharacterSkillCondition.SkillOperator.Buffed:
                            return (VTClassic.CharacterSkillGE)(CharacterSkillCondition)condition;
                    }
                    break;
                case LootConditionType.Color:
                    switch (((ColorCondition)condition).Operator) {
                        case ColorCondition.ColorOperatorType.Any:
                            return (VTClassic.AnySimilarColor)(ColorCondition)condition;
                        case ColorCondition.ColorOperatorType.ArmorRegion:
                            return (VTClassic.SimilarColorArmorType)(ColorCondition)condition;
                        case ColorCondition.ColorOperatorType.SlotExactPallet:
                            return (VTClassic.SlotExactPalette)(ColorCondition)condition;
                        case ColorCondition.ColorOperatorType.SlotSimilar:
                            return (VTClassic.SlotSimilarColor)(ColorCondition)condition;
                    }
                    break;
                case LootConditionType.DoubleValue:
                    switch (((DoubleValueCondition)condition).ValueType) {
                        case DoubleValueCondition.DoubleValueType.Base:
                            switch (((DoubleValueCondition)condition).Operator) {
                                case DoubleValueCondition.DoubleValueOperatorType.IsGreaterThanOrEqualTo:
                                    return (VTClassic.DoubleValKeyGE)(DoubleValueCondition)condition;
                                case DoubleValueCondition.DoubleValueOperatorType.IsLessThanOrEqualTo:
                                    return (VTClassic.DoubleValKeyLE)(DoubleValueCondition)condition;
                            }
                            break;
                        case DoubleValueCondition.DoubleValueType.Buffed:
                            return (VTClassic.BuffedDoubleValKeyGE)(DoubleValueCondition)condition;
                    }
                    break;
                case LootConditionType.IntValue:
                    switch (((IntValueCondition)condition).ValueType) {
                        case IntValueCondition.IntValueType.Base:
                            switch (((IntValueCondition)condition).Operator) {
                                case IntValueCondition.IntValueOperatorType.IsGreaterThanOrEqualTo:
                                    return (VTClassic.LongValKeyGE)(IntValueCondition)condition;
                                case IntValueCondition.IntValueOperatorType.IsLessThanOrEqualTo:
                                    return (VTClassic.LongValKeyLE)(IntValueCondition)condition;
                                case IntValueCondition.IntValueOperatorType.HasFlag:
                                    return (VTClassic.LongValKeyFlagExists)(IntValueCondition)condition;
                                case IntValueCondition.IntValueOperatorType.IsEqualTo:
                                    return (VTClassic.LongValKeyE)(IntValueCondition)condition;
                                case IntValueCondition.IntValueOperatorType.IsNotEqualTo:
                                    return (VTClassic.LongValKeyNE)(IntValueCondition)condition;
                            }
                            break;
                        case IntValueCondition.IntValueType.Buffed:
                            return (VTClassic.BuffedLongValKeyGE)(IntValueCondition)condition;
                    }
                    break;
                case LootConditionType.Mag:
                    switch (((MagCondition)condition).ValueType) {
                        case MagCondition.MagValueType.BuffedMedianDamage:
                            return (VTClassic.BuffedMedianDamageGE)(MagCondition)condition;
                        case MagCondition.MagValueType.BuffedMeleeTarget:
                            return (VTClassic.CalcedBuffedTinkedTargetMeleeGE)(MagCondition)condition;
                        case MagCondition.MagValueType.BuffedMissileDamage:
                            return (VTClassic.BuffedMissileDamageGE)(MagCondition)condition;
                        case MagCondition.MagValueType.BuffedTinkedDamage:
                            return (VTClassic.CalcdBuffedTinkedDamageGE)(MagCondition)condition;
                        case MagCondition.MagValueType.TotalRatings:
                            return (VTClassic.TotalRatingsGE)(MagCondition)condition;
                    }
                    break;
                case LootConditionType.ObjectClass:
                    return (VTClassic.ObjectClassE)(ObjectClassCondition)condition;
                case LootConditionType.Spell:
                    switch (((SpellCondition)condition).Operator) {
                        case SpellCondition.SpellMatchOperator.SpellCount:
                            return (VTClassic.SpellCountGE)(SpellCondition)condition;
                        case SpellCondition.SpellMatchOperator.SpellName:
                            return (VTClassic.SpellNameMatch)(SpellCondition)condition;
                        case SpellCondition.SpellMatchOperator.SpellNameAndCount:
                            return (VTClassic.SpellMatch)(SpellCondition)condition;
                    }
                    break;
                case LootConditionType.StringValue:
                    return (VTClassic.StringValueMatch)(StringValueCondition)condition;
            }
            return null;
        }
        #endregion VTClassic Conversions
    }
}
