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

        public RemoveRuleCommand(LootProfileEntryViewModel rule) {
            this.rule = rule;
            parent = rule.Parent;
            originalIndex = parent.Children.IndexOf(rule);
        }

        #region ICommand Members
        public void Execute() {
            parent.RemoveChild(rule);
        }

        public void UnExecute() {
            parent.AddChild(rule, originalIndex);
        }
        #endregion
    }
}
