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
    public class AnySimilarColorCondition : LootConditionBase {
        public Color Color { get; set; } = Color.White;
        public double MaxDifferenceH { get; set; } = 10;
        public double MaxDifferenceSV { get; set; } = 0.1;

        public AnySimilarColorCondition() : base() {
            ConditionType = LootConditionType.AnySimilarColor;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new AnySimilarColorCondition() {
                Color = Color,
                MaxDifferenceH = MaxDifferenceH,
                MaxDifferenceSV = MaxDifferenceSV
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator AnySimilarColorCondition(VTClassic.AnySimilarColor iRule) {
            return new AnySimilarColorCondition() {
                Color = iRule.EColor,
                MaxDifferenceH = iRule.MaxDifferenceH,
                MaxDifferenceSV = iRule.MaxDifferenceSV
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.AnySimilarColor(AnySimilarColorCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.AnySimilarColor() {
                EColor = condition.Color,
                MaxDifferenceH = condition.MaxDifferenceH,
                MaxDifferenceSV = condition.MaxDifferenceSV
            };
        }
        #endregion VTClassic Conversions
    }
}
