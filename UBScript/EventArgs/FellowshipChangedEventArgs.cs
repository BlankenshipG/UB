using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class FellowshipChangedEventArgs : System.EventArgs {
        /// <summary>
        /// The type of fellowship change
        /// </summary>
        public FellowshipEventType Type { get; }

        /// <summary>
        /// The id of the player
        /// </summary>
        public int Id { get; }
    }
}
