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
    public class ExitApplication : ICommand {
        public event EventHandler CanExecuteChanged;

        public ExitApplication() {
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            AppViewModel.Instance.Profile.IsSearchFocused = true;
            if (AppViewModel.Instance.HasUnsavedChanges) {
                var res = MessageBox.Show("You have unsaved changes, are you sure you want to exit the application? Unsaved changes will be lost!", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (res != DialogResult.OK)
                    return;
            }
            //todo: check for unsaved changes here
            System.Windows.Application.Current.Shutdown();
        }
    }
}
