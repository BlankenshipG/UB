using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models.LoginRules {
    class ItemCountCondition : JobCondition {
        public string ItemName { get; set; } = "";
        public int ItemCount { get; set; } = 0;
        public NumberComparisonOperator ComparisonOperator { get; set; } = NumberComparisonOperator.GreaterThan;

        [Newtonsoft.Json.JsonIgnore]
        public IReadOnlyList<NumberComparisonOperator> ComparisonTypes { get; } = Enum.GetValues(typeof(NumberComparisonOperator)).Cast<NumberComparisonOperator>().ToList();

        public ItemCountCondition(MultipleCondition parent) : base(parent) {
            ConditionType = JobConditionType.ItemCount;
        }
    }
}
