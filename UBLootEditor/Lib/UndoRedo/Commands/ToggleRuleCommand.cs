using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Lib.UndoRedo.Commands {
    class ToggleRuleCommand : IUndoRedoCommand {
        private LootProfileEntryViewModel rule;
        private string lastActionText = "";
        private bool startState;

        public ToggleRuleCommand(LootProfileEntryViewModel rule) {
            this.rule = rule;
            startState = rule.IsEnabled;
        }

        #region ICommand Members
        public string LastActionText() {
            return lastActionText;
        }

        public void Execute() {
            // todo: how should we support this?
            if (rule is LootDirectoryViewModel)
                return;
            rule.IsEnabled = !startState;
            lastActionText = $"{(rule.IsEnabled ? "Enabled" : "Disabled")} rule {rule.DisplayName}";
            rule.IsSelected = true;
        }

        public void UnExecute() {
            // todo: how should we support this?
            if (rule is LootDirectoryViewModel)
                return;
            rule.IsEnabled = startState;
            lastActionText = $"{(rule.IsEnabled ? "Enabled" : "Disabled")} rule {rule.DisplayName}";
            rule.IsSelected = true;
        }
        #endregion
    }
}
