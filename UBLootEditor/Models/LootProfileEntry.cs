using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace UBLootEditor.Models {

    [Serializable]
    public class LootProfileEntry {
        public string Name { get; set; } = "New";

        public bool IsEnabled { get; set; } = true;
    }
}