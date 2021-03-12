using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models {
    public class LootDirectoryEntry : LootProfileEntry {
        public List<LootProfileEntry> Children { get; } = new List<LootProfileEntry>();

        public bool IsExpanded { get; set; } = true;
    }
}
