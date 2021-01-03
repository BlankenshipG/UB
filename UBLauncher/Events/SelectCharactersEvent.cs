using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Models;

namespace UBLauncher.Events {
    class SelectCharactersEvent {
        public List<Character> Characters;

        public SelectCharactersEvent(List<Character> characters) {
            Characters = characters;
        }
    }
}
