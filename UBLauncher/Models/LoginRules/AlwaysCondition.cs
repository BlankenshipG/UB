using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models.LoginRules {
    public class AlwaysCondition : JobCondition {
        public AlwaysCondition(MultipleCondition parent) : base(parent) {
            ConditionType = JobConditionType.Always;
        }
    }
}
