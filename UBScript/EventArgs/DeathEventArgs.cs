using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.EventArgs {
    public class DeathEventArgs : System.EventArgs {
        /// <summary>
        /// Death message
        /// </summary>
        public string Text { get; }
    }
}
