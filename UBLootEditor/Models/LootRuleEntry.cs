using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLootEditor.Models.LootConditions;
using VTClassic;
using static UBLootEditor.Models.LootConditions.RootCondition;

namespace UBLootEditor.Models {
    public class LootRuleEntry : LootProfileEntry {
        public RootCondition RootCondition { get; set; } = new RootCondition();

        #region VTClassic Conversions
        public static explicit operator LootRuleEntry(cLootItemRule vtcRule) {
            var lootRule = new LootRuleEntry() {
                Name = vtcRule.name,
                IsEnabled = vtcRule.IntRules.Where(c => c.GetRuleType() == eLootRuleType.DisabledRule).Count() == 0
            };

            lootRule.RootCondition.Action = (LootAction)vtcRule.Action();

            if (lootRule.RootCondition.Action == LootAction.KeepUpTo)
                lootRule.RootCondition.KeepUpToCount = vtcRule.LootActionData;

            foreach (var intrule in vtcRule.IntRules) {
                var condition = (LootConditionBase)intrule;
                if (condition != null) {
                    lootRule.RootCondition.Children.Add(condition);
                }
            }

            return lootRule;
        }

        public static explicit operator cLootItemRule(LootRuleEntry rule) {
            var cLootItemRule = new cLootItemRule() {
                name = rule.Name,
                act = (eLootAction)rule.RootCondition.Action,
                LootActionData = rule.RootCondition.KeepUpToCount,
                IntRules = rule.RootCondition.Children.Select(c => (iLootRule)c).ToList()
            };

            if (!rule.IsEnabled)
                cLootItemRule.IntRules.Add(new DisabledRule());

            return cLootItemRule;
        }
        #endregion VTClassic Conversions
    }
}
