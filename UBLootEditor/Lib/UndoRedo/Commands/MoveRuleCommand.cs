using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Lib.UndoRedo.Commands {
    public class MoveRuleCommand : IUndoRedoCommand {
        private List<IUndoRedoCommand> commands = new List<IUndoRedoCommand>();
        private string lastActionText = "";
        private LootProfileEntryViewModel rule;
        private LootDirectoryViewModel newParent;
        private int index;

        public MoveRuleCommand(LootProfileEntryViewModel rule, LootDirectoryViewModel newParent, int index) {
            this.rule = rule;
            this.newParent = newParent;
            commands.Add(new RemoveRuleCommand(rule));
            commands.Add(new InsertRuleCommand(rule, newParent, index));
        }

        #region ICommand Members
        public string LastActionText() {
            return lastActionText;
        }

        public void Execute() {
            var oldParentName = rule.Parent.DisplayName;
            var originalIndex = rule.Position;
            foreach (var command in commands)
                command.Execute();
            lastActionText = $"Moved {rule.DisplayName} from {oldParentName}@{originalIndex} to {rule.Parent.DisplayName}@{rule.Position}";
            rule.IsSelected = true;
        }

        public void UnExecute() {
            var originalIndex = rule.Position;
            foreach (var command in ((IEnumerable<IUndoRedoCommand>)commands).Reverse())
                command.UnExecute();
            lastActionText = $"Moved {rule.DisplayName} from {newParent.DisplayName}@{originalIndex} to {rule.Parent.DisplayName}@{rule.Position}";
            rule.IsSelected = true;
        }
        #endregion
    }
}
