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
    public class AddRuleCondition : ICommand {
        public event EventHandler CanExecuteChanged;
        private AppViewModel appViewModel;

        public AddRuleCondition(AppViewModel appViewModel) {
            this.appViewModel = appViewModel;
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            var values = (object[])parameter;
            LootConditionType conditionType = (LootConditionType)values[0];
            LootRuleViewModel vm = (LootRuleViewModel)values[1];
            LootConditionBaseViewModel conditionVM = null;

            switch (conditionType) {
                case LootConditionType.CharacterFreePackSpace:
                    conditionVM = new CharacterFreePackSpaceConditionViewModel();
                    break;
                case LootConditionType.CharacterLevel:
                    conditionVM = new CharacterLevelConditionViewModel();
                    break;
                case LootConditionType.CharacterSkill:
                    conditionVM = new CharacterSkillConditionViewModel();
                    break;
                case LootConditionType.Color:
                    conditionVM = new ColorConditionViewModel();
                    break;
                case LootConditionType.DoubleValue:
                    conditionVM = new DoubleValueConditionViewModel();
                    break;
                case LootConditionType.IntValue:
                    conditionVM = new IntValueConditionViewModel();
                    break;
                case LootConditionType.Mag:
                    conditionVM = new MagConditionViewModel();
                    break;
                case LootConditionType.ObjectClass:
                    conditionVM = new ObjectClassConditionViewModel();
                    break;
                case LootConditionType.Spell:
                    conditionVM = new SpellConditionViewModel();
                    break;
                case LootConditionType.StringValue:
                    conditionVM = new StringValueConditionViewModel();
                    break;
            }

            if (conditionVM != null && vm != null) {
                conditionVM.SetParentRule(vm);
                AppViewModel.UndoRedo.PushCommand(new InsertRuleConditionCommand(conditionVM, vm, vm.RootCondition.Children.Count()));
            }
        }
    }
}
