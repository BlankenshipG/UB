using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using UBLootEditor.Lib;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models;
using UBLootEditor.Models.LootConditions;
using UBLootEditor.ViewModels;
using UBLootEditor.ViewModels.Conditions;

namespace UBLootEditor.Commands {
    public class RemoveRuleCondition : ICommand {
        public event EventHandler CanExecuteChanged;
        private AppViewModel appViewModel;

        public RemoveRuleCondition(AppViewModel appViewModel) {
            this.appViewModel = appViewModel;
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            LootConditionBaseViewModel conditionVM = (LootConditionBaseViewModel)parameter;

            if (conditionVM != null)
                AppViewModel.UndoRedo.PushCommand(new RemoveRuleConditionCommand(conditionVM, conditionVM.ParentRule));
        }
    }
}
