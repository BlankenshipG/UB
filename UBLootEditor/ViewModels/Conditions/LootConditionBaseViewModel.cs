using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models.LootConditions;

namespace UBLootEditor.ViewModels.Conditions {
    public class LootConditionBaseViewModel : INotifyPropertyChanged {
        protected bool ShouldUndoRedoActions => AppViewModel.Instance.ShouldUndoRedoActions && !AppViewModel.UndoRedo.IsExecuting;

        public LootRuleViewModel ParentRule { get; protected set; }

        internal virtual void SetParentRule(LootRuleViewModel lootRuleViewModel) {
            ParentRule = lootRuleViewModel;
        }

        #region LootCondition Model Conversions
        public static explicit operator LootConditionBaseViewModel(LootConditionBase baseCondition) {
            switch (baseCondition.ConditionType) {
                //case LootConditionType.Always:
                //    return (AlwaysConditionViewModel)(AlwaysCondition)baseCondition;
                //case LootConditionType.Never:
                //    return (AlwaysConditionViewModel)(NeverCondition)baseCondition;
                case LootConditionType.StringValue:
                    return (StringValueConditionViewModel)(StringValueCondition)baseCondition;
                case LootConditionType.IntValue:
                    return (IntValueConditionViewModel)(IntValueCondition)baseCondition;
                case LootConditionType.DoubleValue:
                    return (DoubleValueConditionViewModel)(DoubleValueCondition)baseCondition;

                case LootConditionType.Spell:
                    return (SpellConditionViewModel)(SpellCondition)baseCondition;

                case LootConditionType.Color:
                    return (ColorConditionViewModel)(ColorCondition)baseCondition;

                case LootConditionType.CharacterSkill:
                    return (CharacterSkillConditionViewModel)(CharacterSkillCondition)baseCondition;
                case LootConditionType.CharacterLevel:
                    return (CharacterLevelConditionViewModel)(CharacterLevelCondition)baseCondition;
                case LootConditionType.CharacterFreePackSpace:
                    return (CharacterFreePackSpaceConditionViewModel)(CharacterFreePackSpaceCondition)baseCondition;

                case LootConditionType.ObjectClass:
                    return (ObjectClassConditionViewModel)(ObjectClassCondition)baseCondition;

                case LootConditionType.Mag:
                    return (MagConditionViewModel)(MagCondition)baseCondition;
            }

            return null;
        }

        public static explicit operator RootCondition(LootConditionBaseViewModel dirVM) {
            //var vtcLootRules = new cLootRules();

            //return vtcLootRules;
            return null;
        }
        #endregion LootCondition Model Conversions

        #region INotifyPropertyChanged Members
        [field: NonSerialized]
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion INotifyPropertyChanged Members
    }
}
