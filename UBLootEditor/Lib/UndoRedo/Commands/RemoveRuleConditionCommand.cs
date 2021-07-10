using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models.LootConditions;
using UBLootEditor.ViewModels;
using UBLootEditor.ViewModels.Conditions;

namespace UBLootEditor.Lib.UndoRedo.Commands {
    class RemoveRuleConditionCommand : IUndoRedoCommand {
        private LootRuleViewModel parent;
        private LootConditionBaseViewModel condition;
        private int originalIndex = 0;
        private string lastActionText = "";

        public RemoveRuleConditionCommand(LootConditionBaseViewModel condition, LootRuleViewModel parent) {
            this.condition = condition;
            this.parent = parent;
        }

        #region ICommand Members
        public string LastActionText() {
            return lastActionText;
        }

        public void Execute() {
            originalIndex = parent.RootCondition.Children.IndexOf(condition);
            parent.RootCondition.Children.Remove(condition);
            lastActionText = $"Removed condition {condition.GetType()} from {parent.DisplayName}@{originalIndex}";
            condition.ParentRule.IsSelected = true;
        }

        public void UnExecute() {
            parent.RootCondition.Children.Insert(originalIndex, condition);
            lastActionText = $"Added condition {condition.GetType()} to {parent.DisplayName}@{originalIndex}";
            condition.ParentRule.IsSelected = true;
        }
        #endregion
    }
}
