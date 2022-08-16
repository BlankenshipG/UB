using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBCommon.Enums;

namespace UBScript.Interfaces {
    public interface IVital {
        /// <summary>
        /// vital type
        /// </summary>
        VitalID Type { get; }

        /// <summary>
        /// The amount of times this vital has been raised
        /// </summary>
        uint PointsRaised { get; }

        /// <summary>
        /// starting point for advancement of the vital (eg bonus points)
        /// </summary>
        uint InitLevel { get; }

        /// <summary>
        /// Total XP spent on this vital
        /// </summary>
        uint XP { get; }
    }
}
