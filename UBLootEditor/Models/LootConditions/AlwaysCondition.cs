using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models.LootConditions {
    public class AlwaysCondition : LootConditionBase {
        public AlwaysCondition(MultipleCondition parent) : base(parent) {
            ConditionType = LootConditionType.Always;
        }
    }
}
