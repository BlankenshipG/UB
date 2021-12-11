using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBCommon.Models {
    [Serializable]
    public class UseRequirements {
        public int MinLevel { get; set; }
        public string QuestRestriction { get; set; }
        public List<Key> Keys { get; set; } = new List<Key>();
        public int LockpickResist { get; set; }

        public bool CanMeet(int level, List<string> questFlags) {
            if (level < MinLevel)
                return false;
            if (!string.IsNullOrEmpty(QuestRestriction) && !questFlags.Contains(QuestRestriction))
                return false;
            if (LockpickResist > 0)
                return false;
            if (Keys != null && Keys.Count > 0)
                return false;

            return true;
        }

        public override string ToString() {
            List<string> details = new List<string>();
            if (MinLevel > 0)
                details.Add($"MinLevel: {MinLevel}");
            if (!string.IsNullOrEmpty(QuestRestriction))
                details.Add($"QuestFlag: {QuestRestriction}");
            if (Keys != null && Keys.Count > 0)
                details.Add($"Keys: ({string.Join(", ", Keys.Select(k => k.Name).ToArray())})");
            if (LockpickResist > 0)
                details.Add($"LockpickResist: {LockpickResist}");

            return details.Count > 0 ? $"({string.Join(", ", details.ToArray())})" : "";
        }
    }
}
