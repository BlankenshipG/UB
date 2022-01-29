using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models.LootConditions;
using UBLootEditor.ViewModels;
using UBLootEditor.ViewModels.Conditions;

namespace UBLootEditor.Lib.UndoRedo.Commands {
    class InsertRuleConditionCommand : IUndoRedoCommand {
        private LootRuleViewModel parent;
        private LootConditionBaseViewModel condition;
        private int index = 0;
        private string lastActionText = "";

        public InsertRuleConditionCommand(LootConditionBaseViewModel condition, LootRuleViewModel parent, int index) {
            this.condition = condition;
            this.parent = parent;
            this.index = index;
        }

        #region ICommand Members
        public string LastActionText() {
            return lastActionText;
        }

        public void Execute() {
            parent.RootCondition.Children.Insert(index, condition);
            lastActionText = $"Inserted condition {condition.GetType()} into {parent.DisplayName}@{index}";
            condition.ParentRule.IsSelected = true;
        }

        public void UnExecute() {
            parent.RootCondition.Children.Remove(condition);
            lastActionText = $"Removed condition {condition.GetType()} from {parent.DisplayName}@{index}";
            condition.ParentRule.IsSelected = true;
        }
        #endregion
    }
}
