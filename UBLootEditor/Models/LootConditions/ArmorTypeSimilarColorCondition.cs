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
    public class ArmorTypeSimilarColorCondition : LootConditionBase {
        public Color Color { get; set; } = Color.White;
        public double MaxDifferenceH { get; set; } = 10;
        public double MaxDifferenceSV { get; set; } = 0.1;
        public string ArmorColorSlot { get; set; } = "None";

        public ArmorTypeSimilarColorCondition() : base() {
            ConditionType = LootConditionType.ArmorTypeSimilarColor;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new OneSimilarColorCondition() {
                Color = Color,
                MaxDifferenceH = MaxDifferenceH,
                MaxDifferenceSV = MaxDifferenceSV
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator ArmorTypeSimilarColorCondition(VTClassic.SimilarColorArmorType iRule) {
            return new ArmorTypeSimilarColorCondition() {
                Color = iRule.EColor,
                MaxDifferenceH = iRule.MaxDifferenceH,
                MaxDifferenceSV = iRule.MaxDifferenceSV,
                ArmorColorSlot = iRule.ArmorGroup
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.SimilarColorArmorType(ArmorTypeSimilarColorCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.SimilarColorArmorType() {
                EColor = condition.Color,
                MaxDifferenceH = condition.MaxDifferenceH,
                MaxDifferenceSV = condition.MaxDifferenceSV,
                ArmorGroup = condition.ArmorColorSlot
            };
        }
        #endregion VTClassic Conversions
    }
}
