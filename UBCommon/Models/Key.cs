using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBCommon.Models {
    [Serializable]
    public class Key {
        public uint WeenieId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }

        public Key() { }

        public Key(uint wcid, string code, string name) {
            WeenieId = wcid;
            Code = code;
            Name = name;
        }
    }
}
