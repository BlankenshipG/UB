using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Lib.UndoRedo.Commands {
    class RemoveRuleCommand : IUndoRedoCommand {
        private LootDirectoryViewModel parent;
        private LootProfileEntryViewModel rule;
        private int originalIndex = 0;
        private string lastActionText = "";

        public RemoveRuleCommand(LootProfileEntryViewModel rule) {
            this.rule = rule;
            parent = rule.Parent;
            originalIndex = parent.Children.IndexOf(rule);
        }

        #region ICommand Members
        public string LastActionText() {
            return lastActionText;
        }

        public void Execute() {
            var originalParentName = rule.Parent.DisplayName;
            parent.RemoveChild(rule);
            lastActionText = $"Removing {rule.DisplayName} from {originalParentName}@{originalIndex}";
        }

        public void UnExecute() {
            parent.AddChild(rule, originalIndex);
            lastActionText = $"Inserting {rule.DisplayName} into {rule.Parent.DisplayName}@{originalIndex}";
        }
        #endregion
    }
}
