using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class SpellCastEventArgs : System.EventArgs {
        public int SpellId { get; }
        public int TargetId { get; }
        public CastEventType EventType { get; set; }
    }
}
