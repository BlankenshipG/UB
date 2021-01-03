using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models.LoginRules {
    public class NeverCondition : JobCondition {
        public NeverCondition(MultipleCondition parent) : base(parent) {
            ConditionType = JobConditionType.Never;
        }
    }
}
