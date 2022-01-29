using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Lib.UndoRedo {
    public interface IUndoRedoCommand {
        void Execute();
        void UnExecute();
        string LastActionText();
    }
}
