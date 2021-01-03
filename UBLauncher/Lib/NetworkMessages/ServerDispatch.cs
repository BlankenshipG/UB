using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Lib.NetworkMessages {
    [ProtoContract]
    public class ServerDispatch {
        [ProtoMember(1)]
        public int Type;
        [ProtoMember(2)]
        public byte[] Data;

        private ServerDispatch() { }

        public ServerDispatch(int type, byte[] data) {
            Type = type;
            Data = data;
        }
    }
}
