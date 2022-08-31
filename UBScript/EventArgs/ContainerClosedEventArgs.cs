using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Interfaces;

namespace UBScript.EventArgs {
    /// <summary>
    /// ContainerClosedEventArgs
    /// </summary>
    public class ContainerClosedEventArgs : System.EventArgs {
        /// <summary>
        /// The container weenie that was closed
        /// </summary>
        public Weenie Container { get; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="container"></param>
        public ContainerClosedEventArgs(Weenie container) {
            Container = container;
        }
    }
}
