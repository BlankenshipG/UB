using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Lib.NetworkMessages {
    [ProtoContract]
    public class Login {
        [ProtoMember(1)]
        public int Id;
        [ProtoMember(2)]
        public string Character;

        private Login() { }

        public Login(int id, string character) {
            Id = id;
            Character = character;
        }
    }
}
