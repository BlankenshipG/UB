using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Interfaces;

namespace UBScript.EventArgs {
    /// <summary>
    /// ContainerOpenedEventArgs
    /// </summary>
    public class ContainerOpenedEventArgs : System.EventArgs {
        /// <summary>
        /// The container weenie that was opened
        /// </summary>
        public Weenie Container { get; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="container"></param>
        public ContainerOpenedEventArgs(Weenie container) {
            Container = container;
        }
    }
}
