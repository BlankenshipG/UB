using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.ViewModels;
using System.Reflection;
using UBLootEditor.ViewModels.Conditions;

namespace UBLootEditor.Lib.UndoRedo.Commands {
    class UpdateObjectPropertyCommand : IUndoRedoCommand {
        private object obj;
        private object originalValue;
        private object newValue;
        private string lastActionText = "";
        private PropertyInfo prop;

        public UpdateObjectPropertyCommand(object obj, string propertyName, object newValue) {
            prop = obj.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
            if (prop == null)
                throw new Exception($"Unable to find public property {propertyName} on {obj.GetType()}");
            this.obj = obj;
            this.newValue = newValue;
            originalValue = prop.GetValue(obj);
        }

        #region ICommand Members
        public string LastActionText() {
            return lastActionText;
        }

        public void Execute() {
            prop.SetValue(obj, newValue);
            lastActionText = $"Changed {prop.Name} from \"{originalValue}\" to \"{newValue}\" on {obj}";
            if (obj is LootConditionBaseViewModel condition)
                condition.ParentRule.IsSelected = true;
        }

        public void UnExecute() {
            prop.SetValue(obj, originalValue);
            lastActionText = $"Changed {prop.Name} from \"{newValue}\" to \"{originalValue}\" on {obj}";
            if (obj is LootConditionBaseViewModel condition)
                condition.ParentRule.IsSelected = true;
        }
        #endregion
    }
}
