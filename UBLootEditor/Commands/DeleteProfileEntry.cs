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
            LootProfileEntryViewModel rule;
            if (parameter is LootProfileEntryViewModel)
                rule = parameter as LootProfileEntryViewModel;
            else
                rule = AppViewModel.Instance.Profile.SelectedRule;
            rule.GetPreviousEntry().IsSelected = true;
            AppViewModel.UndoRedo.PushCommand(new RemoveRuleCommand(rule));
        }
    }
}