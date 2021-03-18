using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VTClassic;

namespace UBLootEditor.Models {
    [Serializable]
    public class LootProfile {
        public List<LootProfileEntry> Rules { get; set; } = new List<LootProfileEntry>();

        public static LootProfile FromUtl(string filename) {
            var cLootRules = new cLootRules();
            bool success = false;
            using (var stream = new FileStream(filename, FileMode.Open)) {
                using (var reader = new StreamReader(stream)) {
                    success = cLootRules.Read(reader, 0);
                }
            }

            if (!success)
                return null;

            return (LootProfile)cLootRules;
        }

        public bool WriteUtl(string filename) {
            bool success;

            using (var stream = new FileStream(filename, FileMode.Open)) {
                using (var writer = new CountedStreamWriter(stream)) {
                    success = ((cLootRules)this).Write(writer);
                }
            }

            return success;
        }

        #region VTClassic Conversions
        public static explicit operator LootProfile(cLootRules vtcLootRules) {
            var profile = new LootProfile();

            var directoryStack = new List<LootDirectoryEntry>();
            var lastDirectoryIndent = 0;

            foreach (var cLootRule in vtcLootRules.Rules) {
                // skip blank named rules
                if (string.IsNullOrWhiteSpace(cLootRule.name))
                    continue;

                var indent = cLootRule.name.TakeWhile(c => c == ' ').Count();

                // looks like a directory?
                if (cLootRule.name.TrimStart().StartsWith("**")) {
                    LootDirectoryEntry lootDirectory = (LootDirectoryEntry)cLootRule;

                    if (indent <= lastDirectoryIndent && directoryStack.Count > 0)
                        directoryStack.Remove(directoryStack.Last());
                    if (indent == 0)
                        directoryStack.Clear();

                    if (directoryStack.Count > 0)
                        directoryStack.Last().Children.Add(lootDirectory);
                    else
                        profile.Rules.Add(lootDirectory);

                    lastDirectoryIndent = indent;
                    directoryStack.Add(lootDirectory);
                }
                // normal rules
                else {
                    // if we are no longer indented, ditch the current directory
                    //if (directoryStack.Count > 0 && !cLootRule.name.StartsWith(" "))
                    //    directoryStack.Remove(directoryStack.Last());

                    if (directoryStack.Count > 0)
                        directoryStack.Last().Children.Add((LootRuleEntry)cLootRule);
                    else
                        profile.Rules.Add((LootRuleEntry)cLootRule);
                }
            }

            return profile;
        }

        public static explicit operator cLootRules(LootProfile profile) {
            var vtcLootRules = new cLootRules();

            return vtcLootRules;
        }
        #endregion VTClassic Conversions
    }
}
