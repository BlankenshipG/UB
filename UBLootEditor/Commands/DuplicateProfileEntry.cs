using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Input;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Commands {
    internal class DuplicateProfileEntry : ICommand {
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
            IFormatter formatter = new BinaryFormatter();
            using (Stream stream = new MemoryStream()) {
                formatter.Serialize(stream, rule);
                stream.Position = 0;
                var copy = formatter.Deserialize(stream) as LootProfileEntryViewModel;
                AppViewModel.UndoRedo.PushCommand(new InsertRuleCommand(copy, rule.Parent, rule.Position + 1));
            }
        }
    }
}