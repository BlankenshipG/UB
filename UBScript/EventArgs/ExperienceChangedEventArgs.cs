using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class ExperienceChangedEventArgs : System.EventArgs {
        /// <summary>
        /// The type of change, either total or unassigned
        /// </summary>
        public XPChangeType ChangeType { get; }

        /// <summary>
        /// The amount of XP that changed
        /// </summary>
        public int Amount { get; }
    }
}
