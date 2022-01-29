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
    public class ObjectClassCondition : LootConditionBase {
        public enum ObjectClassOperator {
            IsEqualTo = 1
        }

        public ObjectClassOperator Operator { get; set; } = ObjectClassOperator.IsEqualTo;

        public ObjectClass Value { get; set; } = ObjectClass.Armor;

        public ObjectClassCondition() : base() {
            ConditionType = LootConditionType.ObjectClass;
        }

        #region Clone
        public override LootConditionBase Clone() {
            return new ObjectClassCondition() {
                Operator = Operator,
                Value = Value
            };
        }
        #endregion Clone

        #region VTClassic Conversions
        public static explicit operator ObjectClassCondition(VTClassic.ObjectClassE iRule) {
            return new ObjectClassCondition() {
                Operator = ObjectClassOperator.IsEqualTo,
                Value = (ObjectClass)iRule.vk
            };
        }

        public override bool CanConvertToVTClassic() {
            return true;
        }

        public static explicit operator VTClassic.ObjectClassE(ObjectClassCondition condition) {
            if (!condition.CanConvertToVTClassic())
                return null;
            return new VTClassic.ObjectClassE() {
                vk = (VTClassic.ObjectClass)condition.Value
            };
        }
        #endregion VTClassic Conversions
    }
}
