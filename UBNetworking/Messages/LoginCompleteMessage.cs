using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [ProtoContract]
    public class LoginCompleteMessage : BaseMessage {
        [ProtoMember(1)]
        public int Id { get; set; }

        [ProtoMember(2)]
        public string Name { get; set; }

        public LoginCompleteMessage() { }

        public LoginCompleteMessage(int id, string name) {
            Id = id;
            Name = name;
        }
    }
}
