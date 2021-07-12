using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using UBLootEditor.Models.LootConditions;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class LootConditionBaseViewModel : INotifyPropertyChanged {

        public enum DragOverStates {
            None = 0,
            Above = 1,
            Below = 2
        }

        [NonSerialized]
        private DragOverStates dragOverState = DragOverStates.None;
        [IgnoreDataMember]
        public DragOverStates DragOverState {
            get => dragOverState;
            set {
                if (dragOverState == value)
                    return;
                dragOverState = value;
                OnPropertyChanged("DragOverState");
            }
        }

        [NonSerialized]
        private bool isSelected = false;
        [IgnoreDataMember]
        public bool IsSelected {
            get => isSelected;
            set {
                if (IsSelected == value)
                    return;
                isSelected = value;
                OnPropertyChanged("IsSelected");
                if (isSelected)
                    ParentRule.SelectedCondition = this;
            }
        }

        [IgnoreDataMember]
        public RootConditionViewModel Parent {
            get => ParentRule.RootCondition;
        }

        [IgnoreDataMember]
        public int Position { get => Parent.Children.IndexOf(this); }

        protected bool ShouldUndoRedoActions => AppViewModel.Instance.ShouldUndoRedoActions && !AppViewModel.UndoRedo.IsExecuting;

        public LootRuleViewModel ParentRule { get; protected set; }

        internal virtual void SetParentRule(LootRuleViewModel lootRuleViewModel) {
            ParentRule = lootRuleViewModel;
        }

        #region RemoveRuleCondition Command
        [NonSerialized]
        private ICommand mRemoveRuleCondition;

        [IgnoreDataMember]
        public ICommand RemoveRuleConditionCommand {
            get {
                if (mRemoveRuleCondition == null) {
                    mRemoveRuleCondition = new Commands.RemoveRuleCondition(AppViewModel.Instance);
                }
                return mRemoveRuleCondition;
            }
            set {
                mRemoveRuleCondition = value;
            }
        }
        #endregion RemoveRuleCondition Command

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

        public static explicit operator LootConditionBase(LootConditionBaseViewModel baseVM) {
            if (baseVM is CharacterFreePackSpaceConditionViewModel)
                return (CharacterFreePackSpaceCondition)(CharacterFreePackSpaceConditionViewModel)baseVM;
            else if (baseVM is CharacterLevelConditionViewModel)
                return (CharacterLevelCondition)(CharacterLevelConditionViewModel)baseVM;
            else if (baseVM is CharacterSkillConditionViewModel)
                return (CharacterSkillCondition)(CharacterSkillConditionViewModel)baseVM;
            else if (baseVM is ColorConditionViewModel)
                return (ColorCondition)(ColorConditionViewModel)baseVM;
            else if (baseVM is DoubleValueConditionViewModel)
                return (DoubleValueCondition)(DoubleValueConditionViewModel)baseVM;
            else if (baseVM is IntValueConditionViewModel)
                return (IntValueCondition)(IntValueConditionViewModel)baseVM;
            else if (baseVM is MagConditionViewModel)
                return (MagCondition)(MagConditionViewModel)baseVM;
            else if (baseVM is ObjectClassConditionViewModel)
                return (ObjectClassCondition)(ObjectClassConditionViewModel)baseVM;
            else if (baseVM is SpellConditionViewModel)
                return (SpellCondition)(SpellConditionViewModel)baseVM;
            else if (baseVM is StringValueConditionViewModel)
                return (StringValueCondition)(StringValueConditionViewModel)baseVM;
            else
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
