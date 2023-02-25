using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Navigation.Models {
    [Serializable]
    public class Data {
        public List<Portal> Portals { get; set; }
        public List<Door> Doors { get; set; }

        public Data() { }
    }
}
