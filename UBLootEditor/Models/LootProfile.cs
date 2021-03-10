using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models {
    public class LootProfile {
        public List<LootProfileEntry> Rules { get; set; } = new List<LootProfileEntry>();
    }
}
