using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.EventArgs {
    public class LoginCompleteEventArgs : System.EventArgs {
        /// <summary>
        /// Id of the logged in character
        /// </summary>
        public uint Id { get; set; }
    }
}
