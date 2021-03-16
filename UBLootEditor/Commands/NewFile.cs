using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using UBLootEditor.Lib;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Commands {
    public class NewFile : ICommand {
        public event EventHandler CanExecuteChanged;
        private AppViewModel appViewModel;

        public NewFile(AppViewModel appViewModel) {
            this.appViewModel = appViewModel;
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            AppViewModel.UndoRedo.Clear();
            appViewModel.Profile = new LootProfileViewModel(new Models.LootProfile());
        }
    }
}
