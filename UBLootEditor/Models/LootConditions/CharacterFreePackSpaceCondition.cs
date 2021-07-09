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
    public class CharacterFreePackSpaceCondition : LootConditionBase {
        public enum CharacterFreePackSpaceOperator {
            GreaterThanOrEqualTo = 1
        }

        public CharacterFreePackSpaceOperator Operator { get; set; } = CharacterFreePackSpaceOperator.GreaterThanOrEqualTo;

        public int Value { get; set; } = 0;

        public CharacterFreePackSpaceCondition() : base() {
            ConditionType = LootConditionType.CharacterFreePackSpace;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new CharacterFreePackSpaceCondition() {
                Operator = Operator,
                Value = Value
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator CharacterFreePackSpaceCondition(VTClassic.CharacterMainPackEmptySlotsGE iRule) {
            return new CharacterFreePackSpaceCondition() {
                Operator = CharacterFreePackSpaceOperator.GreaterThanOrEqualTo,
                Value = iRule.keyval
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.CharacterMainPackEmptySlotsGE(CharacterFreePackSpaceCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.CharacterMainPackEmptySlotsGE() {
                keyval = condition.Value
            };
        }
        #endregion VTClassic Conversions
    }
}
