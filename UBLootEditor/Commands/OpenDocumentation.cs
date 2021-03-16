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
    public class OpenDocumentation : ICommand {
        public event EventHandler CanExecuteChanged;

        public OpenDocumentation() {
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            //todo: open beta docs if this is a beta build
            //todo: point to the actual loot editor docs when available
            System.Diagnostics.Process.Start("https://utilitybelt.gitlab.io/");
        }
    }
}

