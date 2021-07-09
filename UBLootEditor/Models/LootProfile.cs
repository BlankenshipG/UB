using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using VTClassic;

namespace UBLootEditor.Models {
    [Serializable]
    public class LootProfile {
        public List<LootProfileEntry> Rules { get; set; } = new List<LootProfileEntry>();

        public string DefaultSalvageCombineRange { get; set; } = "1-6, 7-8, 9, 10";
        public Dictionary<int, string> SalvageCombineRanges { get; set; } = new Dictionary<int, string>();
        public Dictionary<int, int> SalvageCombineValues { get; set; } = new Dictionary<int, int>();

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

            using (var stream = new FileStream(filename, FileMode.OpenOrCreate)) {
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

            var salvageCombineRules = (VTClassic.UTLBlockHandlers.UTLBlock_SalvageCombine)vtcLootRules.ExtraBlockManager.GetFirstBlock("SalvageCombine");

            profile.DefaultSalvageCombineRange = salvageCombineRules.DefaultCombineString;
            profile.SalvageCombineRanges = salvageCombineRules.MaterialCombineStrings;
            profile.SalvageCombineValues = salvageCombineRules.MaterialValueModeValues;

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
            var salvageCombineRules = (VTClassic.UTLBlockHandlers.UTLBlock_SalvageCombine)vtcLootRules.ExtraBlockManager.GetFirstBlock("SalvageCombine");

            salvageCombineRules.DefaultCombineString = profile.DefaultSalvageCombineRange;
            salvageCombineRules.MaterialCombineStrings = profile.SalvageCombineRanges;
            salvageCombineRules.MaterialValueModeValues = profile.SalvageCombineValues;

            MessageBox.Show($"Default: {salvageCombineRules.DefaultCombineString} // {profile.DefaultSalvageCombineRange}");

            foreach (var rule in profile.Rules) {
                AddRules(ref vtcLootRules, rule);
            }

            return vtcLootRules;
        }

        private static void AddRules(ref cLootRules vtcLootRules, LootProfileEntry entry) {
            if (entry is LootRuleEntry ruleEntry) {
                vtcLootRules.Rules.Add((cLootItemRule)ruleEntry);
            }
            else if (entry is LootDirectoryEntry dirEntry) {
                vtcLootRules.Rules.Add((cLootItemRule)dirEntry);
                foreach (var childEntry in dirEntry.Children)
                    AddRules(ref vtcLootRules, childEntry);
            }
        }
        #endregion VTClassic Conversions
    }
}
