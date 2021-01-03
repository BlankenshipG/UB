using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Lib.NetworkMessages {
    [ProtoContract]
    public class ChatCommand {
        [ProtoMember(1)]
        public string Command;

        private ChatCommand() { }

        public ChatCommand(string command) {
            Command = command;
        }
    }
}
