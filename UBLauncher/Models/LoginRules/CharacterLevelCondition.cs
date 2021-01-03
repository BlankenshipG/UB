using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models.LoginRules {
    public class CharacterLevelCondition : JobCondition {
        public int CharacterLevel { get; set; } = 1;
        public NumberComparisonOperator ComparisonOperator { get; set; } = NumberComparisonOperator.GreaterThan;

        [Newtonsoft.Json.JsonIgnore]
        public IReadOnlyList<NumberComparisonOperator> ComparisonTypes { get; } = Enum.GetValues(typeof(NumberComparisonOperator)).Cast<NumberComparisonOperator>().ToList();

        public CharacterLevelCondition(MultipleCondition parent) : base(parent) {
            ConditionType = JobConditionType.CharacterLevel;
        }
    }
}
