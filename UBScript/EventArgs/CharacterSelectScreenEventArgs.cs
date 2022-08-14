using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.EventArgs {
    public class CharacterSelectScreenEventArgs : System.EventArgs {
        public List<CharacterInfo> Characters { get; set; }

        public uint NumberAllowedCharacters { get; set; }

        public string AccountName { get; set; }
    }

    public class CharacterInfo {
        public uint Id { get; set; }

        public string Name { get; set; }

        public uint SecondsGreyedOut { get; set; }

        public bool CanLogIn() {
            return SecondsGreyedOut <= 0;
        }
    }
}
