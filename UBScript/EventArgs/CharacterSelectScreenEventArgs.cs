using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.DataTypes;

namespace UBScript.EventArgs {
    public class CharacterSelectScreenEventArgs : System.EventArgs {
        public List<CharacterIdentity> Characters { get; set; }

        public uint NumberAllowedCharacters { get; set; }

        public string AccountName { get; set; }
    }
}
