using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBCommon.Enums;

namespace UBScript.Interfaces {
    public interface IAttribute {
        /// <summary>
        /// Attribute type
        /// </summary>
        AttributeID Type { get; }

        /// <summary>
        /// The amount of times this attribute has been raised
        /// </summary>
        uint PointsRaised { get; }

        /// <summary>
        /// starting point for advancement of the attribute (eg bonus points)
        /// </summary>
        uint InitLevel { get; }

        /// <summary>
        /// Total XP spent on this attribute
        /// </summary>
        uint XP { get; }
    }
}
