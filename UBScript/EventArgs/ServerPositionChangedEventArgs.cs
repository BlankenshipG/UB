using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Interfaces;

namespace UBScript.EventArgs {
    public class ServerPositionChangedEventArgs : System.EventArgs {
        /// <summary>
        /// The weenie that changed positions
        /// </summary>
        public Weenie Weenie { get; }

        /// <summary>
        /// The new position
        /// </summary>
        public Position Position { get; }

        public ServerPositionChangedEventArgs(Weenie weenie, Position position) {
            Weenie = weenie;
            Position = position;
        }
    }
}
