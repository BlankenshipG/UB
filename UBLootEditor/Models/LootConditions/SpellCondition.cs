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
    public class SpellCondition : LootConditionBase {
        public enum SpellMatchOperator {
            SpellCount = 1,
            SpellNameAndCount = 2,
            SpellName = 3
        }

        public SpellMatchOperator Operator { get; set; } = SpellMatchOperator.SpellCount;

        public int SpellCount { get; set; } = 0;
        public Regex SpellNameMatches { get; set; } = new Regex("");
        public Regex SpellNameDoesntMatch { get; set; } = new Regex("");

        public SpellCondition() : base() {
            ConditionType = LootConditionType.Spell;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new SpellCondition() {
                Operator = Operator,
                SpellCount = SpellCount,
                SpellNameMatches = SpellNameMatches,
                SpellNameDoesntMatch = SpellNameDoesntMatch
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator SpellCondition(VTClassic.SpellCountGE iRule) {
            return new SpellCondition() {
                Operator = SpellMatchOperator.SpellCount,
                SpellCount = iRule.keyval
            };
        }

        public static explicit operator SpellCondition(VTClassic.SpellNameMatch iRule) {
            return new SpellCondition() {
                Operator = SpellMatchOperator.SpellName,
                SpellNameMatches = iRule.rx
            };
        }

        public static explicit operator SpellCondition(VTClassic.SpellMatch iRule) {
            return new SpellCondition() {
                Operator = SpellMatchOperator.SpellNameAndCount,
                SpellCount = iRule.Count,
                SpellNameMatches = iRule.rxDoesMatch,
                SpellNameDoesntMatch = iRule.rxDoesNotMatch
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.SpellCountGE(SpellCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.SpellCountGE() {
                keyval = condition.SpellCount
            };
        }

        public static explicit operator VTClassic.SpellNameMatch(SpellCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.SpellNameMatch() {
                rx = condition.SpellNameMatches
            };
        }

        public static explicit operator VTClassic.SpellMatch(SpellCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.SpellMatch() {
                Count = condition.SpellCount,
                rxDoesMatch = condition.SpellNameMatches,
                rxDoesNotMatch = condition.SpellNameDoesntMatch
            };
        }
        #endregion VTClassic Conversions
    }
}
