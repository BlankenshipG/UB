using Decal.Adapter.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Models {
    class Character {
        public int Id { get; set; }
        public int CharacterId { get; set; }
        public string Name { get; set; }
        public string WorldName { get; set; }
        public int Level { get; set; }

        public Dictionary<CharFilterVitalType, int> Vitals { get; set; } = new Dictionary<CharFilterVitalType, int>();
        public Dictionary<CharFilterAttributeType, int> Attributes { get; set; } = new Dictionary<CharFilterAttributeType, int>();
        public Dictionary<CharFilterSkillType, CharacterSkill> Skills { get; set; } = new Dictionary<CharFilterSkillType, CharacterSkill>();

        public List<int> KnownSpells { get; set; } = new List<int>();

        public DateTime LastLogin { get; set; }
        public DateTime LastUpdated { get; set; }

        public Character() {
            foreach (CharFilterVitalType type in Enum.GetValues(typeof(CharFilterVitalType))) {
                Vitals.Add(type, 0);
            }
            foreach (CharFilterAttributeType type in Enum.GetValues(typeof(CharFilterAttributeType))) {
                Attributes.Add(type, 0);
            }
            foreach (CharFilterSkillType type in Enum.GetValues(typeof(CharFilterSkillType))) {
                Skills.Add(type, new CharacterSkill() {
                    Id = (int)type
                });
            }
        }
    }
}
