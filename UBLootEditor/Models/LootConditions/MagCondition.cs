using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using UBLootEditor.Lib.Constants;

namespace UBLootEditor.Models.LootConditions {
    public class MagCondition : LootConditionBase {
        public enum MagValueType {
            BuffedMedianDamage = 1,
            BuffedMissileDamage = 2,
            BuffedTinkedDamage = 3,
            BuffedMeleeTarget = 4,
            TotalRatings = 5,
        }

        public MagValueType ValueType { get; set; } = MagValueType.BuffedMedianDamage;
        public double Value { get; set; } = 0;
        public double TargetMeleeDefenseValue { get; set; } = 0;
        public double TargetAttackBonusValue { get; set; } = 0;

        public MagCondition() : base() {
            ConditionType = LootConditionType.Mag;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new MagCondition() {
                Value = Value,
                ValueType = ValueType,
                TargetAttackBonusValue = TargetAttackBonusValue,
                TargetMeleeDefenseValue = TargetMeleeDefenseValue
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator MagCondition(VTClassic.BuffedMedianDamageGE iRule) {
            return new MagCondition() {
                ValueType = MagValueType.BuffedMedianDamage,
                Value = iRule.keyval
            };
        }

        public static explicit operator MagCondition(VTClassic.BuffedMissileDamageGE iRule) {
            return new MagCondition() {
                ValueType = MagValueType.BuffedMissileDamage,
                Value = iRule.keyval
            };
        }

        public static explicit operator MagCondition(VTClassic.TotalRatingsGE iRule) {
            return new MagCondition() {
                ValueType = MagValueType.TotalRatings,
                Value = iRule.keyval
            };
        }

        public static explicit operator MagCondition(VTClassic.CalcdBuffedTinkedDamageGE iRule) {
            return new MagCondition() {
                ValueType = MagValueType.BuffedTinkedDamage,
                Value = iRule.keyval
            };
        }

        public static explicit operator MagCondition(VTClassic.CalcedBuffedTinkedTargetMeleeGE iRule) {
            return new MagCondition() {
                ValueType = MagValueType.BuffedMeleeTarget,
                Value = iRule.targetCalcedBuffedTinkedDoT,
                TargetAttackBonusValue = iRule.targetBuffedAttackBonus,
                TargetMeleeDefenseValue = iRule.targetBuffedMeleeDefenseBonus
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.BuffedMedianDamageGE(MagCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.BuffedMedianDamageGE() {
                keyval = condition.Value
            };
        }

        public static explicit operator VTClassic.BuffedMissileDamageGE(MagCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.BuffedMissileDamageGE() {
                keyval = condition.Value
            };
        }

        public static explicit operator VTClassic.TotalRatingsGE(MagCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.TotalRatingsGE() {
                keyval = condition.Value
            };
        }

        public static explicit operator VTClassic.CalcdBuffedTinkedDamageGE(MagCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.CalcdBuffedTinkedDamageGE() {
                keyval = condition.Value
            };
        }

        public static explicit operator VTClassic.CalcedBuffedTinkedTargetMeleeGE(MagCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.CalcedBuffedTinkedTargetMeleeGE() {
                targetBuffedAttackBonus = condition.TargetAttackBonusValue,
                targetCalcedBuffedTinkedDoT = condition.Value,
                targetBuffedMeleeDefenseBonus = condition.TargetMeleeDefenseValue
            };
        }
        #endregion VTClassic Conversions
    }
}
