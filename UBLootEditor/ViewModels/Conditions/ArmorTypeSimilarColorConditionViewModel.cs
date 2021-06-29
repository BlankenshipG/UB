using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.IntValueCondition;
using System.Linq;

namespace UBLootEditor.ViewModels.Conditions {
    public class ArmorTypeSimilarColorConditionViewModel : LootConditionBaseViewModel {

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

        public ArmorTypeSimilarColorConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator ArmorTypeSimilarColorConditionViewModel(ArmorTypeSimilarColorCondition condition) {
            return new ArmorTypeSimilarColorConditionViewModel() {
                Color = condition.Color,
                MaxDifferenceH = condition.MaxDifferenceH,
                MaxDifferenceSV = condition.MaxDifferenceSV,
                ArmorColorSlot = condition.ArmorColorSlot
            };
        }

        public static explicit operator ArmorTypeSimilarColorCondition(ArmorTypeSimilarColorConditionViewModel conditionVM) {
            return new ArmorTypeSimilarColorCondition() {
                Color = conditionVM.Color,
                MaxDifferenceH = conditionVM.MaxDifferenceH,
                MaxDifferenceSV = conditionVM.MaxDifferenceSV,
                ArmorColorSlot = conditionVM.ArmorColorSlot
            };
        }
        #endregion Model Conversions
    }
}