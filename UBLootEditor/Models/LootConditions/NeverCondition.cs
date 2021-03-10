using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models.LootConditions {
    public class NeverCondition : LootConditionBase {
        public NeverCondition(MultipleCondition parent) : base(parent) {
            ConditionType = LootConditionType.Never;
        }
    }
}
