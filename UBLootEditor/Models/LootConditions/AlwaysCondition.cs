using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models.LootConditions {
    public class AlwaysCondition : LootConditionBase {
        public AlwaysCondition() : base() {
            ConditionType = LootConditionType.Always;
        }
    }
}
