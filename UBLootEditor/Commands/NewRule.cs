using System;
using System.Windows;
using System.Windows.Input;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Commands {
    internal class NewRule : ICommand {
        public event EventHandler CanExecuteChanged;

        public NewRule() {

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

            int index;
            LootDirectoryViewModel newParent;
            // paste at the end of the selected directory
            if (AppViewModel.Instance.Profile.RootDirectory.Children.Count == 0) {
                index = 0;
                newParent = AppViewModel.Instance.Profile.RootDirectory;
            }
            else if (rule is LootDirectoryViewModel lootDir) {
                newParent = lootDir;
                index = lootDir.Children.Count;
            }
            // paste below selected rule
            else {
                newParent = rule.Parent;
                index = rule.Position + 1;
            }
            var newRule = new LootRuleViewModel() {
                Name = "New Rule",
                RootCondition = new ViewModels.Conditions.RootConditionViewModel()
            };
            newRule.FixAfterPasting();
            AppViewModel.UndoRedo.PushCommand(new InsertRuleCommand(newRule, newParent, index));
        }
    }
}