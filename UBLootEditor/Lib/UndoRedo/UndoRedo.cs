using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Lib.UndoRedo {
    public class UnDoRedo : INotifyPropertyChanged {
        private Stack<IUndoRedoCommand> _Undocommands = new Stack<IUndoRedoCommand>();
        private Stack<IUndoRedoCommand> _Redocommands = new Stack<IUndoRedoCommand>();

        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler<UndoRedoEventArgs> ActionPerformed;

        public DateTime LastAction = DateTime.MinValue;

        public bool CanUndo { get => _Undocommands.Count > 0; }
        public bool CanRedo { get => _Redocommands.Count > 0; }

        public bool IsExecuting { get; private set; } = false;

        public void Clear() {
            _Undocommands.Clear();
            _Redocommands.Clear();
            OnPropertyChanged("CanUndo");
            OnPropertyChanged("CanRedo");
            LastAction = DateTime.MinValue;
        }

        public void Redo() {
            IsExecuting = true;
            if (_Redocommands.Count != 0) {
                IUndoRedoCommand command = _Redocommands.Pop();
                command.Execute();
                _Undocommands.Push(command);
                OnPropertyChanged("CanUndo");
                OnPropertyChanged("CanRedo");
                ActionPerformed?.Invoke(this, new UndoRedoEventArgs(command));
            }
            IsExecuting = false;
            LastAction = DateTime.UtcNow;
            OnPropertyChanged("LastAction");
        }


        public void Redo(int levels) {
            for (int i = 1; i <= levels; i++) {
                Redo();
            }
        }

        public void Undo() {
            IsExecuting = true;
            if (_Undocommands.Count != 0) {
                IUndoRedoCommand command = _Undocommands.Pop();
                command.UnExecute();
                _Redocommands.Push(command);
                OnPropertyChanged("CanUndo");
                OnPropertyChanged("CanRedo");
                ActionPerformed?.Invoke(this, new UndoRedoEventArgs(command));
            }
            IsExecuting = false;
            LastAction = DateTime.UtcNow;
            OnPropertyChanged("LastAction");
        }

        public void Undo(int levels) {
            for (int i = 1; i <= levels; i++) {
                Undo();
            }
        }

        public void PushCommand(IUndoRedoCommand command, bool execute=true) {
            IsExecuting = true;
            if (execute)
                command.Execute();
            _Undocommands.Push(command);
            _Redocommands.Clear();
            OnPropertyChanged("CanUndo");
            OnPropertyChanged("CanRedo");
            ActionPerformed?.Invoke(this, new UndoRedoEventArgs(command));
            IsExecuting = false;
            LastAction = DateTime.UtcNow;
            OnPropertyChanged("LastAction");
        }

        private void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class UndoRedoEventArgs : EventArgs {
        public IUndoRedoCommand Command { get; set; }
        public UndoRedoEventArgs(IUndoRedoCommand command) {
            Command = command;
        }
    }
}
