using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Commands {
    class OpenSalvageCombinationRules : ICommand {
        public event EventHandler CanExecuteChanged;

        public OpenSalvageCombinationRules() {
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            var cw = new SalvageCombinationRules();
            cw.DataContext = AppViewModel.Instance.Profile;
            cw.ShowInTaskbar = false;
            cw.Owner = Application.Current.MainWindow;
            cw.ShowDialog();
        }
    }
}
