using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;

namespace UBScript.Interfaces {
    /// <summary>
    /// Some skills use a formula to boost the level based on attributes. If `UseFormula` is
    /// false the skill has no formula boost. These formulas are read from the portal.dat
    /// 
    /// The formula is `(Attribute1 + Attribute2) / Divisor`.
    /// 
    /// For example, the formula for Melee Defense is `(Coordination + Quickness) / 3`
    /// 
    /// If Attribute2 is set to 0, only Attribute1 will be used.
    /// </summary>
    public class SkillFormula {
        /// <summary>
        /// Wether or not to use this formula when calculating the skill total
        /// </summary>
        public bool UseFormula { get; }

        /// <summary>
        /// Used for dividing the results of the attribute additions
        /// </summary>
        public float Divisor { get; }
        
        /// <summary>
        /// The first attribute this formula uses
        /// </summary>
        public AttributeID Attribute1 { get; }

        /// <summary>
        /// The second attribute this formula uses. This is added to the first if it is not 0
        /// </summary>
        public AttributeID Attribute2 { get; }

        /// <summary>
        /// Initialize a new formula
        /// </summary>
        /// <param name="useFormula">Wether or not to use this formula when calculating the skill total</param>
        /// <param name="divisor">Used for dividing the results of the attribute additions</param>
        /// <param name="attribute1">The first attribute this formula uses</param>
        /// <param name="attribute2">The second attribute this formula uses. This is added to the first if it is not 0</param>
        public SkillFormula(bool useFormula, uint divisor, AttributeID attribute1, AttributeID attribute2) {
            UseFormula = useFormula;
            Divisor = divisor;
            Attribute1 = attribute1;
            Attribute2 = attribute2;
        }
    }
}
