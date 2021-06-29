using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using UBLootEditor.Lib.Constants;

namespace UBLootEditor.Models.LootConditions {
    public class BuffedDoubleValueCondition : LootConditionBase {
        public enum BuffedDoubleValueOperatorType {
            IsGreaterThanOrEqualTo = 4,
        }

        public BuffedDoubleValueOperatorType Operator { get; set; } = BuffedDoubleValueOperatorType.IsGreaterThanOrEqualTo;
        public DoubleValueKey Key { get; set; } = DoubleValueKey.AttackBonus;
        public double Value { get; set; } = 0;

        public BuffedDoubleValueCondition() : base() {
            ConditionType = LootConditionType.BuffedDoubleValue;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new BuffedDoubleValueCondition() {
                Operator = Operator,
                Key = Key,
                Value = Value
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator BuffedDoubleValueCondition(VTClassic.BuffedDoubleValKeyGE iRule) {
            return new BuffedDoubleValueCondition() {
                Operator = BuffedDoubleValueOperatorType.IsGreaterThanOrEqualTo,
                Key = (DoubleValueKey)iRule.vk,
                Value = iRule.keyval
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.BuffedDoubleValKeyGE(BuffedDoubleValueCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.BuffedDoubleValKeyGE(condition.Value, (VTClassic.DoubleValueKey)condition.Key);
        }
        #endregion VTClassic Conversions
    }
}
