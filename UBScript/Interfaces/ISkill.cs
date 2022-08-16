using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBCommon.Enums;

namespace UBScript.Interfaces {
    public interface ISkill {
        /// <summary>
        /// Skill type
        /// </summary>
        SkillID Type { get; }

        /// <summary>
        /// The amount of times this skill has been raised
        /// </summary>
        uint PointsRaised { get; }

        /// <summary>
        /// If this is not 0, it appears to trigger the initLevel to be treated as extra XP applied to the skill 
        /// </summary>
        uint AdjustXP { get; }

        /// <summary>
        /// Total XP spent on this skill
        /// </summary>
        uint XP { get; }

        /// <summary>
        /// starting point for advancement of the skill (eg bonus points)
        /// </summary>
        uint InitLevel { get; }

        /// <summary>
        /// last use difficulty
        /// </summary>
        uint ResistanceOfLastCheck { get; }

        /// <summary>
        /// time skill was last used
        /// </summary>
        float LastUsedTime { get; }

        /// <summary>
        /// The training level of this skill
        /// </summary>
        SkillTrainingType Training { get; }
    }
}
