using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows;
using System.Windows.Input;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Commands {
    internal class CutProfileEntry : ICommand {
        public event EventHandler CanExecuteChanged;

        public CutProfileEntry() {
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            LootProfileEntryViewModel rule;
            if (parameter is LootProfileEntryViewModel)
                rule = parameter as LootProfileEntryViewModel;
            else
                rule = AppViewModel.Instance.Profile.SelectedRule;
            // we do a dummy serialize because Clipboard.SetData fails silently if the object fails to serialize
            try {
                IFormatter formatter = new BinaryFormatter();
                using (Stream stream = new MemoryStream()) {
                    formatter.Serialize(stream, rule);
                }
            }
            catch (Exception) {
                // failed to serialize rule for copying...
                AppViewModel.Instance.StatusText = $"Something went wrong.. Failed to cut rule: {(rule == null ? "null" : rule.DisplayName)}";
                return;
            }


            var selected = AppViewModel.Instance.Profile.SelectedRule;
            selected.GetPreviousEntry().IsSelected = true;
            AppViewModel.UndoRedo.PushCommand(new RemoveRuleCommand(selected));

            Clipboard.SetData("UBLootEditor.Formats.Rule", rule);
            AppViewModel.Instance.StatusText = $"Cut Rule: {(rule == null ? "null" : rule.DisplayName)}";
        }
    }
}