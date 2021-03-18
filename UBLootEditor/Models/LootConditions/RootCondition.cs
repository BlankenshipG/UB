using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models.LootConditions {
    public enum LootAction : int {
        //NoLoot = 0,
        Keep = 1,
        Salvage = 2,
        Sell = 3,
        Read = 4,
        //User1 = 5,
        //User2 = 6,
        //User3 = 7,
        //User4 = 8,
        //User5 = 9,
        KeepUpTo = 10,
    }

    public class RootCondition : MultipleCondition {
        public LootAction Action { get; set; } = LootAction.Keep;

        public RootCondition() : base() {
            ConditionType = LootConditionType.Root;
        }
    }
}
