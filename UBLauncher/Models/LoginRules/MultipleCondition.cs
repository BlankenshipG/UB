using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UBLauncher.Models.LoginRules {
    public enum MultipleConditionType : int {
        Any = 1,
        All = 2
    }

    public class MultipleCondition : JobCondition {
        public MultipleConditionType ConditionType { get; set; } = MultipleConditionType.All;
        public bool ExpectedResult { get; set; } = true;

        public ObservableCollection<JobCondition> Children { get; set; } = new ObservableCollection<JobCondition>();

        [Newtonsoft.Json.JsonIgnore]
        public IReadOnlyList<MultipleConditionType> ConditionTypes { get; } = Enum.GetValues(typeof(MultipleConditionType)).Cast<MultipleConditionType>().ToList();

        [Newtonsoft.Json.JsonIgnore]
        public IReadOnlyList<bool> ExpectedResultTypes { get; } = new List<bool>() { true, false };

        public MultipleCondition(MultipleCondition parent) : base(parent) {
            base.ConditionType = JobConditionType.Multiple;
        }

        public void NewMultipleRule() {
            var c = new MultipleCondition(this);
            Children.Add(c);
        }

        public void NewCharacterLevelRule() {
            Children.Add(new CharacterLevelCondition(this));
        }

        public void NewCharacterNameRule() {
            Children.Add(new CharacterNameCondition(this));
        }

        public void NewQuestRule() {
            Children.Add(new QuestCondition(this));
        }

        public void NewAlwaysRule() {
            Children.Add(new AlwaysCondition(this));
        }

        public void NewNeverRule() {
            Children.Add(new NeverCondition(this));
        }
    }
}
