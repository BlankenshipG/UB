using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models.LoginRules {
    public enum CharacterNameComparisonType {
        EqualTo = 1,
        NotEqualTo = 2,
        MatchesRegex = 3
    }

    public class CharacterNameCondition : JobCondition {
        public string CharacterName { get; set; } = "";
        public CharacterNameComparisonType ComparisonType { get; set; } = CharacterNameComparisonType.EqualTo;

        [Newtonsoft.Json.JsonIgnore]
        public IReadOnlyList<CharacterNameComparisonType> ComparisonTypes { get; } = Enum.GetValues(typeof(CharacterNameComparisonType)).Cast<CharacterNameComparisonType>().ToList();

        public CharacterNameCondition(MultipleCondition parent) : base(parent) {
            ConditionType = JobConditionType.CharacterName;
        }
    }
}
