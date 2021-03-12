using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models;
using VTClassic;

namespace UBLootEditor.Lib {
    public class UTLParser {
        public string Filename { get; }

        public UTLParser(string filename) {
            Filename = filename;
        }

        public LootProfile Parse() {
            var profile = new LootProfile();

            var cLootRules = new cLootRules();
            bool success = false;
            using (var stream = new FileStream(Filename, FileMode.Open)) {
                using (var reader = new StreamReader(stream)) {
                    success = cLootRules.Read(reader, 0);
                }
            }

            if (!success)
                return null;

            var directoryStack = new List<LootDirectoryEntry>();
            var lastDirectoryIndent = 0;
            foreach (var cLootRule in cLootRules.Rules) {
                // skip blank named rules
                if (string.IsNullOrWhiteSpace(cLootRule.name))
                    continue;

                var indent = cLootRule.name.TakeWhile(c => c == ' ').Count();

                // looks like a directory?
                if (cLootRule.name.TrimStart().StartsWith("**")) {
                    var lootDirectory = new LootDirectoryEntry();
                    if (indent <= lastDirectoryIndent && directoryStack.Count > 0)
                        directoryStack.Remove(directoryStack.Last());
                    lootDirectory.Name = cLootRule.name.Trim(new char[] { ' ', '*' });
                    lootDirectory.IsEnabled = true;

                    if (indent == 0)
                        directoryStack.Clear();
                    if (directoryStack.Count > 0) {
                        directoryStack.Last().Children.Add(lootDirectory);
                    }
                    else {
                        profile.Rules.Add(lootDirectory);
                    }
                    lastDirectoryIndent = indent;
                    directoryStack.Add(lootDirectory);
                }
                // normal rules
                else {
                    var lootRule = new LootRuleEntry();
                    // if we are no longer indented, ditch the current directory
                    //if (directoryStack.Count > 0 && !cLootRule.name.StartsWith(" "))
                    //    directoryStack.Remove(directoryStack.Last());

                    if (directoryStack.Count > 0) {
                        directoryStack.Last().Children.Add(lootRule);
                    }
                    else {
                        profile.Rules.Add(lootRule);
                    }

                    lootRule.Name = cLootRule.name.Trim();
                    lootRule.IsEnabled = cLootRule.IntRules.Where(c => c.GetRuleType() == eLootRuleType.DisabledRule).Count() == 0;
                }
            }

            return profile;
        }
    }
}
