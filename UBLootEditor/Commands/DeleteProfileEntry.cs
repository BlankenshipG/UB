using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Input;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Commands {
    internal class DeleteProfileEntry : ICommand {
        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            var selected = AppViewModel.Instance.Profile.SelectedRule;
            selected.GetPreviousEntry().IsSelected = true;
            AppViewModel.UndoRedo.PushCommand(new RemoveRuleCommand(selected));
        }
    }
}