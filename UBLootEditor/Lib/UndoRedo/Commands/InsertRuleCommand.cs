using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Lib.UndoRedo.Commands {
    class InsertRuleCommand : IUndoRedoCommand {
        private LootDirectoryViewModel newParent;
        private LootProfileEntryViewModel child;
        private int index = 0;

        public InsertRuleCommand(LootDirectoryViewModel newParent, LootProfileEntryViewModel child, int index) {
            this.newParent = newParent;
            this.child = child;
            this.index = index;
        }

        #region ICommand Members
        public void Execute() {
            newParent.AddChild(child, index);
        }

        public void UnExecute() {
            newParent.RemoveChild(child);
        }
        #endregion
    }
}
