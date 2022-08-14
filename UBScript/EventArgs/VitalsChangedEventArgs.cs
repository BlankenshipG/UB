using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class VitalsChangedEventArgs : System.EventArgs {
        /// <summary>
        /// The vital that changed
        /// </summary>
        public VitalType Type { get; }

        /// <summary>
        /// The new amount
        /// </summary>
        public int Amount { get; }
    }
}
