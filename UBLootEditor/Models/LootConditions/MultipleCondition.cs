using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models.LootConditions {
    public class MultipleCondition : LootConditionBase {
        public enum MultipleConditionType : int {
            [Description("If *all* of the below conditions")]
            All = 1,
            /*
            [Description("If *any* of the below conditions")]
            Any = 2,
            */
        }
        
        public enum ExpectedResultType : int {
            [Description("Evaluates to true")]
            True = 1,
            /*
            [Description("Evaluates to false")]
            [RequiresProfileFeature()]
            False = 0,
            */
        }

        public ExpectedResultType ExpectedResult { get; set; } = ExpectedResultType.True;
        public MultipleConditionType MultipleType { get; set; } = MultipleConditionType.All;

        public List<LootConditionBase> Children { get; set; } = new List<LootConditionBase>();

        public MultipleCondition() : base() {
            ConditionType = LootConditionType.Multiple;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new MultipleCondition() {
                ExpectedResult = ExpectedResult,
                MultipleType = MultipleType,
                Children = Children.Select(c => c.Clone()).ToList()
            };
        }
        #endregion Clone
    }
}
