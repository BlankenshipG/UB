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
            AppViewModel.Instance.Profile.IsSearchFocused = true;
            if (AppViewModel.Instance.HasUnsavedChanges) {
                var res = MessageBox.Show("You have unsaved changes, are you sure you want to create a new file? Unsaved changes will be lost!", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (res != DialogResult.OK)
                    return;
            }
            AppViewModel.UndoRedo.Clear();
            appViewModel.Profile = new LootProfileViewModel();
            AppViewModel.Instance.StatusText = $"Created a new blank file";
            AppViewModel.Instance.OpenedFileName = "";
        }
    }
}
