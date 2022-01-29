using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using System.Linq;
using static UBLootEditor.Models.LootConditions.SpellCondition;
using System.Text.RegularExpressions;
using System;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class SpellConditionViewModel : LootConditionBaseViewModel {
        public bool IsSpellCount { get => Operator == SpellMatchOperator.SpellCount; }
        public bool IsSpellNameAndCount { get => Operator == SpellMatchOperator.SpellNameAndCount; }
        public bool IsSpellName { get => Operator == SpellMatchOperator.SpellName; }

        private SpellMatchOperator _operator = SpellMatchOperator.SpellName;
        [IgnoreDataMember]
        public SpellMatchOperator Operator {
            get => _operator;
            set {
                if (_operator == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _operator = value;
                    OnPropertyChanged("Operator");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "Operator", value));
                }
                OnPropertyChanged("IsSpellCount");
                OnPropertyChanged("IsSpellNameAndCount");
                OnPropertyChanged("IsSpellName");
            }
        }


        private int _spellCount = 0;
        [IgnoreDataMember]
        public int SpellCount {
            get => _spellCount;
            set {
                if (_spellCount == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _spellCount = value;
                    OnPropertyChanged("SpellCount");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "SpellCount", value));
                }
            }
        }

        private string _spellNameMatches = "";
        [IgnoreDataMember]
        public string SpellNameMatches {
            get => _spellNameMatches;
            set {
                if (_spellNameMatches == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _spellNameMatches = value;
                    OnPropertyChanged("SpellNameMatches");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "SpellNameMatches", value));
                }
            }
        }

        private string _spellNameDoesntMatch = "";
        [IgnoreDataMember]
        public string SpellNameDoesntMatch {
            get => _spellNameDoesntMatch;
            set {
                if (_spellNameDoesntMatch == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _spellNameDoesntMatch = value;
                    OnPropertyChanged("SpellNameDoesntMatch");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "SpellNameDoesntMatch", value));
                }
            }
        }

        public SpellConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator SpellConditionViewModel(SpellCondition condition) {
            return new SpellConditionViewModel() {
                Operator = condition.Operator,
                SpellCount = condition.SpellCount,
                SpellNameMatches = condition.SpellNameMatches.ToString(),
                SpellNameDoesntMatch = condition.SpellNameDoesntMatch.ToString()
            };
        }

        public static explicit operator SpellCondition(SpellConditionViewModel conditionVM) {
            return new SpellCondition() {
                Operator = conditionVM.Operator,
                SpellCount = conditionVM.SpellCount,
                SpellNameMatches = new Regex(conditionVM.SpellNameMatches),
                SpellNameDoesntMatch = new Regex(conditionVM.SpellNameDoesntMatch)
            };
        }
        #endregion Model Conversions
    }
}