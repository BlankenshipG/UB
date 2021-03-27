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
    public class OpenReportBug : ICommand {
        public event EventHandler CanExecuteChanged;

        public OpenReportBug() {
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            System.Diagnostics.Process.Start("https://utilitybelt.gitlab.io/docs/reporting-bugs/");
        }
    }
}

