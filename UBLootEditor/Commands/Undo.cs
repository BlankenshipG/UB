using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Commands {
    public class Undo : ICommand {
        public event EventHandler CanExecuteChanged;
        private AppViewModel appViewModel;

        public Undo(AppViewModel appViewModel) {
            this.appViewModel = appViewModel;
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            appViewModel.UndoRedo.Undo();
        }
    }
}
