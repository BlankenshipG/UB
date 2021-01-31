using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Models {
    class Character {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WorldName { get; set; }
        public int Level { get; set; }
        public DateTime LastLogin { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
