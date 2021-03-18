using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models.LootConditions {
    public enum LootConditionType {
        Root = 1,

        Multiple = 10,

        Always = 100,
        Never = 101,

        StringValue = 110,
    }

    public enum NumberComparisonOperator {
        LessThan = 1,
        EqualTo = 2,
        GreaterThan = 3
    }

    public class LootConditionBase {
        public LootConditionType ConditionType { get; set; } = LootConditionType.Multiple;

        public LootConditionBase() {

        }

        #region VTClassic Conversions
        public static explicit operator LootConditionBase(VTClassic.iLootRule iRule) {
            switch (iRule.GetRuleType()) {
                case VTClassic.eLootRuleType.StringValueMatch:
                    return (StringValueCondition)(VTClassic.StringValueMatch)iRule;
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
