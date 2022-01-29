using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using UBLootEditor.Lib.Constants;

namespace UBLootEditor.Models.LootConditions {
    public class ColorCondition : LootConditionBase {
        public enum ColorOperatorType {
            Any = 1,
            SlotExactPallet = 2,
            ArmorRegion = 3,
            SlotSimilar = 4
        };

        public ColorOperatorType Operator = ColorOperatorType.Any;
        public Color Color { get; set; } = Color.White;
        public double MaxDifferenceH { get; set; } = 10;
        public double MaxDifferenceSV { get; set; } = 0.1;
        public string ArmorColorSlot { get; set; } = "None";
        public int PaletteEntry { get; set; } = 0;
        public int PaletteId { get; set; } = 0;

        public ColorCondition() : base() {
            ConditionType = LootConditionType.Color;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new ColorCondition() {
                Color = Color,
                MaxDifferenceH = MaxDifferenceH,
                MaxDifferenceSV = MaxDifferenceSV,
                ArmorColorSlot = ArmorColorSlot,
                PaletteEntry = PaletteEntry,
                PaletteId = PaletteId
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator ColorCondition(VTClassic.SimilarColorArmorType iRule) {
            return new ColorCondition() {
                Color = iRule.EColor,
                MaxDifferenceH = iRule.MaxDifferenceH,
                MaxDifferenceSV = iRule.MaxDifferenceSV,
                ArmorColorSlot = iRule.ArmorGroup,
                Operator = ColorOperatorType.ArmorRegion
            };
        }

        public static explicit operator ColorCondition(VTClassic.AnySimilarColor iRule) {
            return new ColorCondition() {
                Color = iRule.EColor,
                MaxDifferenceH = iRule.MaxDifferenceH,
                MaxDifferenceSV = iRule.MaxDifferenceSV,
                Operator = ColorOperatorType.Any
            };
        }

        public static explicit operator ColorCondition(VTClassic.SlotExactPalette iRule) {
            return new ColorCondition() {
                PaletteEntry = iRule.Slot,
                PaletteId = iRule.Palette,
                Operator = ColorOperatorType.SlotExactPallet
            };
        }

        public static explicit operator ColorCondition(VTClassic.SlotSimilarColor iRule) {
            return new ColorCondition() {
                PaletteEntry = iRule.Slot,
                Color = iRule.EColor,
                MaxDifferenceH = iRule.MaxDifferenceH,
                MaxDifferenceSV = iRule.MaxDifferenceSV,
                Operator = ColorOperatorType.SlotSimilar
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.SimilarColorArmorType(ColorCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.SimilarColorArmorType() {
                EColor = condition.Color,
                MaxDifferenceH = condition.MaxDifferenceH,
                MaxDifferenceSV = condition.MaxDifferenceSV,
                ArmorGroup = condition.ArmorColorSlot
            };
        }

        public static explicit operator VTClassic.AnySimilarColor(ColorCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.AnySimilarColor() {
                EColor = condition.Color,
                MaxDifferenceH = condition.MaxDifferenceH,
                MaxDifferenceSV = condition.MaxDifferenceSV
            };
        }

        public static explicit operator VTClassic.SlotExactPalette(ColorCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.SlotExactPalette() {
                Slot = condition.PaletteEntry,
                Palette = condition.PaletteId
            };
        }

        public static explicit operator VTClassic.SlotSimilarColor(ColorCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.SlotSimilarColor() {
                Slot = condition.PaletteEntry,
                EColor = condition.Color,
                MaxDifferenceH = condition.MaxDifferenceH,
                MaxDifferenceSV = condition.MaxDifferenceSV
            };
        }
        #endregion VTClassic Conversions
    }
}
