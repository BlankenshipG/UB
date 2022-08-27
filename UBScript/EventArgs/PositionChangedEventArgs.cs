using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Lib;

namespace UBScript.EventArgs {
    public class PositionChangedEventArgs : System.EventArgs {
        /// <summary>
        /// The weenie that changed positions
        /// </summary>
        public Weenie Weenie { get; }

        /// <summary>
        /// The new position
        /// </summary>
        public Position Position { get; }

        public PositionChangedEventArgs(Weenie weenie, Position position) {
            Weenie = weenie;
            Position = position;
        }
    }
}
