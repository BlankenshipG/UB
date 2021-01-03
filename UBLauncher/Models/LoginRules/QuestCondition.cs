using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models.LoginRules {
    public enum QuestConditionType {
        IsReady = 1,
        IsNotReady = 2,
        HasEverBeenCompleted = 3,
        HasNeverBeenCompleted = 4
    }

    public class QuestCondition : JobCondition {
        public string QuestFlag { get; set; } = "";
        public QuestConditionType ConditionType { get; set; } = QuestConditionType.IsReady;

        [Newtonsoft.Json.JsonIgnore]
        public IReadOnlyList<QuestConditionType> ConditionTypes { get; } = Enum.GetValues(typeof(QuestConditionType)).Cast<QuestConditionType>().ToList();

        public QuestCondition(MultipleCondition parent) : base(parent) {
            base.ConditionType = JobConditionType.QuestFlag;
        }
    }
}
