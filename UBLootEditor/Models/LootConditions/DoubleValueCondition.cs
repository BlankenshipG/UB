using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using UBLootEditor.Lib.Constants;

namespace UBLootEditor.Models.LootConditions {
    public class DoubleValueCondition : LootConditionBase {
        public enum DoubleValueOperatorType {
            IsLessThanOrEqualTo = 3,
            IsGreaterThanOrEqualTo = 4,
        }

        public enum DoubleValueType {
            Base = 1,
            Buffed = 2
        }

        public DoubleValueOperatorType Operator { get; set; } = DoubleValueOperatorType.IsGreaterThanOrEqualTo;
        public DoubleValueKey Key { get; set; } = DoubleValueKey.AcidProt;
        public double Value { get; set; } = 0;
        public DoubleValueType ValueType { get; set; } = DoubleValueType.Base;

        public DoubleValueCondition() : base() {
            ConditionType = LootConditionType.DoubleValue;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new DoubleValueCondition() {
                Operator = Operator,
                Key = Key,
                Value = Value,
                ValueType = ValueType
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator DoubleValueCondition(VTClassic.DoubleValKeyGE iRule) {
            return new DoubleValueCondition() {
                Operator = DoubleValueOperatorType.IsGreaterThanOrEqualTo,
                Key = (DoubleValueKey)iRule.vk,
                Value = iRule.keyval,
                ValueType = DoubleValueType.Base
            };
        }

        public static explicit operator DoubleValueCondition(VTClassic.DoubleValKeyLE iRule) {
            return new DoubleValueCondition() {
                Operator = DoubleValueOperatorType.IsLessThanOrEqualTo,
                Key = (DoubleValueKey)iRule.vk,
                Value = iRule.keyval,
                ValueType = DoubleValueType.Base
            };
        }

        public static explicit operator DoubleValueCondition(VTClassic.BuffedDoubleValKeyGE iRule) {
            return new DoubleValueCondition() {
                Operator = DoubleValueOperatorType.IsGreaterThanOrEqualTo,
                Key = (DoubleValueKey)iRule.vk,
                Value = iRule.keyval,
                ValueType = DoubleValueType.Buffed
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.DoubleValKeyGE(DoubleValueCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.DoubleValKeyGE(condition.Value, (VTClassic.DoubleValueKey)condition.Key);
        }

        public static explicit operator VTClassic.DoubleValKeyLE(DoubleValueCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.DoubleValKeyLE(condition.Value, (VTClassic.DoubleValueKey)condition.Key);
        }

        public static explicit operator VTClassic.BuffedDoubleValKeyGE(DoubleValueCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.BuffedDoubleValKeyGE(condition.Value, (VTClassic.DoubleValueKey)condition.Key);
        }
        #endregion VTClassic Conversions
    }
}
