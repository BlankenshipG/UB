using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models.LootConditions {
    public enum LootConditionType {
        Multiple = 1,

        Always = 100,
        Never = 101,
    }

    public enum NumberComparisonOperator {
        LessThan = 1,
        EqualTo = 2,
        GreaterThan = 3
    }
    public class LootConditionBase {
        public MultipleCondition Parent { get; set; }

        public LootConditionType ConditionType { get; set; } = LootConditionType.Multiple;

        public LootConditionBase() {

        }

        public LootConditionBase(MultipleCondition pp) {
            Parent = pp;
        }
    }
}
