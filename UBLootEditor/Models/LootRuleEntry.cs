using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models.LootConditions;
using VTClassic;

namespace UBLootEditor.Models {
    public class LootRuleEntry : LootProfileEntry {
        public MultipleCondition RootCondition { get; set; }
    }
}
