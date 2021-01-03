using NetworkCommsDotNet;
using NetworkCommsDotNet.Tools;
using ProtoBuf;
using System.Collections.Generic;

namespace UBLauncher.Lib.NetworkMessages {
    [ProtoContract]
    public class LoginCharacter {
        [ProtoMember(1)]
        public int Id;
        [ProtoMember(2)]
        public string Name;

        private LoginCharacter() { }

        public LoginCharacter(int id, string name) {
            Id = id;
            Name = name;
        }
    }

    [ProtoContract]
    public class ClientInit {
        [ProtoMember(1)]
        public string Account;
        [ProtoMember(2)]
        public string Server;
        [ProtoMember(3)]
        public int Hwnd;
        [ProtoMember(4)]
        public List<LoginCharacter> Characters;

        private ClientInit() { }

        public ClientInit(string account, string server, int hwnd) {
            Account = account;
            Server = server;
            Hwnd = hwnd;
            Characters = new List<LoginCharacter>();
        }
    }
}
