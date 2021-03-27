using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using UBLootEditor.Lib.Constants;

namespace UBLootEditor.Models.LootConditions {
    public class IntValueCondition : LootConditionBase {
        public enum IntValueOperatorType {
            IsEqualTo = 1,
            IsNotEqualTo = 2,
            IsLessThanOrEqualTo = 3,
            IsGreaterThanOrEqualTo = 4,
            HasFlag = 5
        }

        public IntValueOperatorType Operator { get; set; } = IntValueOperatorType.IsEqualTo;
        public IntValueKey Key { get; set; } = IntValueKey.ActivationReqSkillId;
        public int Value { get; set; } = 0;

        public IntValueCondition() : base() {
            ConditionType = LootConditionType.IntValue;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new IntValueCondition() {
                Operator = Operator,
                Key = Key,
                Value = Value
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator IntValueCondition(VTClassic.LongValKeyE iRule) {
            return new IntValueCondition() {
                Operator = IntValueOperatorType.IsEqualTo,
                Key = (IntValueKey)iRule.vk,
                Value = iRule.keyval
            };
        }

        public static explicit operator IntValueCondition(VTClassic.LongValKeyFlagExists iRule) {
            return new IntValueCondition() {
                Operator = IntValueOperatorType.HasFlag,
                Key = (IntValueKey)iRule.vk,
                Value = iRule.keyval
            };
        }

        public static explicit operator IntValueCondition(VTClassic.LongValKeyGE iRule) {
            return new IntValueCondition() {
                Operator = IntValueOperatorType.IsGreaterThanOrEqualTo,
                Key = (IntValueKey)iRule.vk,
                Value = iRule.keyval
            };
        }

        public static explicit operator IntValueCondition(VTClassic.LongValKeyLE iRule) {
            return new IntValueCondition() {
                Operator = IntValueOperatorType.IsLessThanOrEqualTo,
                Key = (IntValueKey)iRule.vk,
                Value = iRule.keyval
            };
        }

        public static explicit operator IntValueCondition(VTClassic.LongValKeyNE iRule) {
            return new IntValueCondition() {
                Operator = IntValueOperatorType.IsNotEqualTo,
                Key = (IntValueKey)iRule.vk,
                Value = iRule.keyval
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.LongValKeyE(IntValueCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.LongValKeyE(condition.Value, (VTClassic.IntValueKey)condition.Key);
        }
        #endregion VTClassic Conversions
    }
}
