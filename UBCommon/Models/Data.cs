using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;

namespace UBCommon.Models {
    [Serializable]
    public class Data {
        public List<Portal> Portals { get; set; }
        public List<Door> Doors { get; set; }

        public Data() { }
    }
}
