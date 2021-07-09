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
    public class CharacterLevelCondition : LootConditionBase {
        public enum CharacterLevelOperator {
            LessThanOrEqualTo = 1,
            GreaterThanOrEqualTo = 2
        }

        public CharacterLevelOperator Operator { get; set; } = CharacterLevelOperator.LessThanOrEqualTo;
        public int Value { get; set; } = 0;

        public CharacterLevelCondition() : base() {
            ConditionType = LootConditionType.CharacterLevel;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new CharacterLevelCondition() {
                Operator = Operator,
                Value = Value
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator CharacterLevelCondition(VTClassic.CharacterLevelLE iRule) {
            return new CharacterLevelCondition() {
                Operator = CharacterLevelOperator.LessThanOrEqualTo,
                Value = iRule.keyval
            };
        }

        public static explicit operator CharacterLevelCondition(VTClassic.CharacterLevelGE iRule) {
            return new CharacterLevelCondition() {
                Operator = CharacterLevelOperator.GreaterThanOrEqualTo,
                Value = iRule.keyval
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.CharacterLevelLE(CharacterLevelCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.CharacterLevelLE() {
                keyval = condition.Value
            };
        }

        public static explicit operator VTClassic.CharacterLevelGE(CharacterLevelCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.CharacterLevelGE() {
                keyval = condition.Value
            };
        }
        #endregion VTClassic Conversions
    }
}
