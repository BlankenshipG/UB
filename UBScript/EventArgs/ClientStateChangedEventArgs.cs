using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class ClientStateChangedEventArgs : System.EventArgs {
        public ClientState NewState { get; set; }

        public ClientStateChangedEventArgs(ClientState newState) {
            NewState = newState;
        }
    }
}
