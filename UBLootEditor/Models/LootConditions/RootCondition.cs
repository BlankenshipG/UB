using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models.LootConditions {

    public class RootCondition : MultipleCondition {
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

        public LootAction Action { get; set; } = LootAction.Keep;

        public int KeepUpToCount { get; set; } = 1;

        public RootCondition() : base() {
            ConditionType = LootConditionType.Root;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new RootCondition() {
                Action = Action,
                ExpectedResult = ExpectedResult,
                MultipleType = MultipleType,
                Children = Children.Select(c => c.Clone()).ToList(),
                KeepUpToCount = KeepUpToCount
            };
        }
        #endregion Clone
    }
}
