using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Lib.UndoRedo.Commands {
    class MultiCommand : IUndoRedoCommand {
        private IEnumerable<IUndoRedoCommand> commands;

        public MultiCommand(IEnumerable<IUndoRedoCommand> commands) {
            this.commands = commands;
        }

        #region ICommand Members
        public void Execute() {
            foreach(var command in commands)
                command.Execute();
        }

        public void UnExecute() {
            foreach (var command in commands.Reverse())
                command.UnExecute();
        }
        #endregion
    }
}
