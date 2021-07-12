using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.ViewModels;
using UBLootEditor.ViewModels.Conditions;

namespace UBLootEditor.Lib.UndoRedo.Commands {
    public class MoveRuleConditionCommand : IUndoRedoCommand {
        private List<IUndoRedoCommand> commands = new List<IUndoRedoCommand>();
        private string lastActionText = "";
        private LootConditionBaseViewModel condition;
        private LootRuleViewModel newParent;
        private int index;

        public MoveRuleConditionCommand(LootConditionBaseViewModel condition, LootRuleViewModel newParent, int index) {
            this.condition = condition;
            this.newParent = newParent;
            commands.Add(new RemoveRuleConditionCommand(condition, condition.ParentRule));
            commands.Add(new InsertRuleConditionCommand(condition, newParent, index));
        }

        #region ICommand Members
        public string LastActionText() {
            return lastActionText;
        }

        public void Execute() {
            var oldParentName = condition.ParentRule.DisplayName;
            var originalIndex = condition.Position;
            foreach (var command in commands)
                command.Execute();
            lastActionText = $"Moved condition from position {originalIndex} to {condition.Position} in rule {newParent.DisplayName}";
            condition.IsSelected = true;
        }

        public void UnExecute() {
            var originalIndex = condition.Position;
            foreach (var command in ((IEnumerable<IUndoRedoCommand>)commands).Reverse())
                command.UnExecute();
            lastActionText = $"Moved condition from position {originalIndex} to {condition.Position} in rule {newParent.DisplayName}";
            condition.IsSelected = true;
        }
        #endregion
    }
}
