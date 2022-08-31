using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.EventArgs {
    /// <summary>
    /// Death event args
    /// </summary>
    public class DeathEventArgs : System.EventArgs {
        /// <summary>
        /// Death message
        /// </summary>
        public string Text { get; }
    }
}
