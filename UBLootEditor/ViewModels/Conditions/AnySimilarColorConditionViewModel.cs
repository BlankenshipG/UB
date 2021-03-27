using System.Drawing;
using System.Runtime.Serialization;
using UBLootEditor.Lib.Constants;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.Models.LootConditions;
using static UBLootEditor.Models.LootConditions.IntValueCondition;

namespace UBLootEditor.ViewModels.Conditions {
    public class AnySimilarColorConditionViewModel : LootConditionBaseViewModel {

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

        public AnySimilarColorConditionViewModel() : base() {

        }

        #region Model Conversions
        public static explicit operator AnySimilarColorConditionViewModel(AnySimilarColorCondition condition) {
            return new AnySimilarColorConditionViewModel() {
                Color = condition.Color,
                MaxDifferenceH = condition.MaxDifferenceH,
                MaxDifferenceSV = condition.MaxDifferenceSV
            };
        }

        public static explicit operator AnySimilarColorCondition(AnySimilarColorConditionViewModel conditionVM) {
            return new AnySimilarColorCondition() {
                Color = conditionVM.Color,
                MaxDifferenceH = conditionVM.MaxDifferenceH,
                MaxDifferenceSV = conditionVM.MaxDifferenceSV
            };
        }
        #endregion Model Conversions
    }
}