using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using UBLootEditor.Lib.Constants;

namespace UBLootEditor.Models.LootConditions {
    public class StringValueCondition : LootConditionBase {
        public enum StringValueOperatorType {
            MatchesRegex = 1
        }

        public StringValueOperatorType Operator { get; set; } = StringValueOperatorType.MatchesRegex;
        public StringValueKey Key { get; set; } = StringValueKey.Name;
        public string Value { get; set; } = "";

        public StringValueCondition() : base() {
            ConditionType = LootConditionType.StringValue;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new StringValueCondition() {
                Operator = Operator,
                Key = Key,
                Value = Value
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator StringValueCondition(VTClassic.StringValueMatch iRule) {
            return new StringValueCondition() {
                Operator = StringValueOperatorType.MatchesRegex,
                Key = (StringValueKey)iRule.vk,
                Value = iRule.rx.ToString(),
            };
        }

        public override bool CanConvertToVTClassic() {
            return Operator == StringValueOperatorType.MatchesRegex;
        }

        public static explicit operator VTClassic.StringValueMatch(StringValueCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.StringValueMatch(new Regex(condition.Value), (VTClassic.StringValueKey)condition.Key);
        }
        #endregion VTClassic Conversions
    }
}
