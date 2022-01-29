using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.ColorCondition;
using System.Linq;
using System;

namespace UBLootEditor.ViewModels.Conditions {
    [Serializable]
    public class ColorConditionViewModel : LootConditionBaseViewModel {
        [IgnoreDataMember]
        public bool IsArmorRegionOperator { get => Operator == ColorOperatorType.ArmorRegion; }
        [IgnoreDataMember]
        public bool IsAnyOperator { get => Operator == ColorOperatorType.Any; }
        [IgnoreDataMember]
        public bool IsSlotExactPaletteOperator { get => Operator == ColorOperatorType.SlotExactPallet; }
        [IgnoreDataMember]
        public bool IsSlotSimilarOperator { get => Operator == ColorOperatorType.SlotSimilar; }

        [IgnoreDataMember]
        public IEnumerable<string> AvailableArmorColorSlots {
            get => VTClassic.ColorXML.SlotDefinitions.Select(s => s.Key);
        }

        private Color _color = Color.White;
        [IgnoreDataMember]
        public Color Color {
            get => _color;
            set {
                if (_color == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _color = value;
                    OnPropertyChanged("Color");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "Color", value));
                }
            }
        }

        private double maxDifferenceH = 10;
        [IgnoreDataMember]
        public double MaxDifferenceH {
            get => maxDifferenceH;
            set {
                if (maxDifferenceH == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    maxDifferenceH = value;
                    OnPropertyChanged("MaxDifferenceH");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "MaxDifferenceH", value));
                }
            }
        }

        private double maxDifferenceSV = 0.1;
        [IgnoreDataMember]
        public double MaxDifferenceSV {
            get => maxDifferenceSV;
            set {
                if (maxDifferenceSV == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    maxDifferenceSV = value;
                    OnPropertyChanged("MaxDifferenceSV");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "MaxDifferenceSV", value));
                }
            }
        }

        private string armorColorSlot = "None";
        [IgnoreDataMember]
        public string ArmorColorSlot {
            get => armorColorSlot;
            set {
                if (armorColorSlot == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    armorColorSlot = value;
                    OnPropertyChanged("ArmorColorSlot");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "ArmorColorSlot", value));
                }
            }
        }

        private ColorOperatorType _operator = ColorOperatorType.Any;
        [IgnoreDataMember]
        public ColorOperatorType Operator {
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
                OnPropertyChanged("IsArmorRegionOperator");
                OnPropertyChanged("IsAnyOperator");
                OnPropertyChanged("IsSlotExactPaletteOperator");
                OnPropertyChanged("IsSlotSimilarOperator");
            }
        }

        private int _paletteEntry = 0;
        [IgnoreDataMember]
        public int PaletteEntry {
            get => _paletteEntry;
            set {
                if (_paletteEntry == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _paletteEntry = value;
                    OnPropertyChanged("PaletteEntry");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "PaletteEntry", value));
                }
            }
        }

        private int _paletteId = 0;
        [IgnoreDataMember]
        public int PaletteId {
            get => _paletteId;
            set {
                if (_paletteId == value)
                    return;

                if (!ShouldUndoRedoActions) {
                    _paletteId = value;
                    OnPropertyChanged("PaletteId");
                }
                else {
                    AppViewModel.UndoRedo.PushCommand(new UpdateObjectPropertyCommand(this, "PaletteId", value));
                }
            }
        }

        public ColorConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator ColorConditionViewModel(ColorCondition condition) {
            return new ColorConditionViewModel() {
                Color = condition.Color,
                MaxDifferenceH = condition.MaxDifferenceH,
                MaxDifferenceSV = condition.MaxDifferenceSV,
                ArmorColorSlot = condition.ArmorColorSlot,
                PaletteId = condition.PaletteId,
                PaletteEntry = condition.PaletteEntry,
                Operator = condition.Operator
            };
        }

        public static explicit operator ColorCondition(ColorConditionViewModel conditionVM) {
            return new ColorCondition() {
                Color = conditionVM.Color,
                MaxDifferenceH = conditionVM.MaxDifferenceH,
                MaxDifferenceSV = conditionVM.MaxDifferenceSV,
                ArmorColorSlot = conditionVM.ArmorColorSlot,
                PaletteId = conditionVM.PaletteId,
                PaletteEntry = conditionVM.PaletteEntry,
                Operator = conditionVM.Operator
            };
        }
        #endregion Model Conversions
    }
}