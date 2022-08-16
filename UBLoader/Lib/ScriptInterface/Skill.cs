using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBScript.Interfaces;
using UBCommon.Enums;

namespace UBLoader.Lib.ScriptInterface {
    public class Skill : ISkill {
        public SkillID Type { get; set; }

        public uint PointsRaised { get; set; }

        public uint AdjustXP { get; set; }

        public uint XP { get; set; }

        public uint InitLevel { get; set; }

        public uint ResistanceOfLastCheck { get; set; }

        public float LastUsedTime { get; set; }

        public SkillTrainingType Training { get; set; }
    }
}
