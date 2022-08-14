using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class PortalModeChangedEventArgs : System.EventArgs {
        public PortalEventType Type { get; }
    }
}
