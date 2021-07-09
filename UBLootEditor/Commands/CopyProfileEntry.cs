using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows;
using System.Windows.Input;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Commands {
    internal class CopyProfileEntry : ICommand {
        public event EventHandler CanExecuteChanged;

        public CopyProfileEntry() {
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
            catch (Exception ex) {
                // failed to serialize rule for copying...
                AppViewModel.Instance.StatusText = $"Something went wrong.. Failed to copy rule: {(rule == null ? "null" : rule.DisplayName)}";
                MessageBox.Show(ex.Message);
                return;
            }

            Clipboard.SetData("UBLootEditor.Formats.Rule", rule);
            AppViewModel.Instance.StatusText = $"Copied Rule: {(rule == null ? "null" : rule.DisplayName)}";
        }
    }
}