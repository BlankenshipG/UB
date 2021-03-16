using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Commands {
    public class Redo : ICommand {
        public event EventHandler CanExecuteChanged;
        private AppViewModel appViewModel;

        public Redo(AppViewModel appViewModel) {
            this.appViewModel = appViewModel;
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            AppViewModel.UndoRedo.Redo();
        }
    }
}
