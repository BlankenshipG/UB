using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.DataTypes;
using UBScript.Interfaces;

namespace UBScript.Interfaces {
    public class Frame {
        /// <summary>
        /// Frame origin
        /// </summary>
        public Vector3 Origin { get; } = new Vector3();

        /// <summary>
        /// Frame orientation
        /// </summary>
        public Quaternion Orientation { get; } = new Quaternion();
    }
}
