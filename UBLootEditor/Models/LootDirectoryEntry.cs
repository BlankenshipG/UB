using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using VTClassic;

namespace UBLootEditor.Models {
    public class LootDirectoryEntry : LootProfileEntry {
        public List<LootProfileEntry> Children { get; set; } = new List<LootProfileEntry>();

        public bool IsExpanded { get; set; } = true;

        #region VTClassic Conversions
        public static explicit operator LootDirectoryEntry(cLootItemRule rule) {
            return new LootDirectoryEntry() {
                Name = rule.name,
            };
        }


        public static explicit operator cLootItemRule(LootDirectoryEntry dir) {
            return new cLootItemRule() {
                name = dir.Name,
                IntRules = new List<iLootRule>() { new VTClassic.StringValueMatch(new Regex("do not edit"), StringValueKey.Name) }
            };
        }
        #endregion VTClassic Conversions
    }
}
