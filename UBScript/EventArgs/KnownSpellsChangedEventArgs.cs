using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class KnownSpellsChangedEventArgs : System.EventArgs {
        public AddRemoveEventType Type { get; }
        public int SpellId { get; }
    }
}
