using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models.LoginRules {
    class PackSpaceCondition : JobCondition {
        public int FreeSpace { get; set; } = 0;
        public NumberComparisonOperator ComparisonOperator { get; set; } = NumberComparisonOperator.GreaterThan;

        [Newtonsoft.Json.JsonIgnore]
        public IReadOnlyList<NumberComparisonOperator> ComparisonTypes { get; } = Enum.GetValues(typeof(NumberComparisonOperator)).Cast<NumberComparisonOperator>().ToList();

        public PackSpaceCondition(MultipleCondition parent) : base(parent) {
            ConditionType = JobConditionType.PackSpace;
        }
    }
}
