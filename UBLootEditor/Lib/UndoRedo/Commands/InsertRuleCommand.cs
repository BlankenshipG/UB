using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Lib.UndoRedo.Commands {
    class InsertRuleCommand : IUndoRedoCommand {
        private LootDirectoryViewModel newParent;
        private LootProfileEntryViewModel rule;
        private int index = 0;
        private string lastActionText = "";

        public InsertRuleCommand(LootProfileEntryViewModel rule, LootDirectoryViewModel newParent, int index) {
            this.rule = rule;
            this.newParent = newParent;
            this.index = index;
        }

        #region ICommand Members
        public string LastActionText() {
            return lastActionText;
        }

        public void Execute() {
            newParent.AddChild(rule, index);
            lastActionText = $"Inserted {rule.DisplayName} into {rule.Parent.DisplayName}@{index}";
            rule.IsSelected = true;
        }

        public void UnExecute() {
            newParent.RemoveChild(rule);
            lastActionText = $"Removed {rule.DisplayName} from {rule.Parent.DisplayName}@{index}";
        }
        #endregion
    }
}
