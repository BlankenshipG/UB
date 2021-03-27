using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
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
            var prev = rule.GetPreviousEntry();
            parent.RemoveChild(rule);
            lastActionText = $"Removed {rule.DisplayName} from {originalParentName}@{originalIndex} (selected {prev.DisplayName})";
            prev.IsSelected = true;
        }

        public void UnExecute() {
            parent.AddChild(rule, originalIndex);
            lastActionText = $"Inserted {rule.DisplayName} into {rule.Parent.DisplayName}@{originalIndex}";
            rule.IsSelected = true;
        }
        #endregion
    }
}
