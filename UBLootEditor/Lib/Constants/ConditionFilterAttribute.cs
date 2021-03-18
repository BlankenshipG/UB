using System;

namespace UBLootEditor.Lib.Constants {
    internal class ConditionFilterAttribute : Attribute {
        private RuleConditionFilter filter;

        public ConditionFilterAttribute(RuleConditionFilter filter) {
            this.filter = filter;
        }
    }
}