using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBCommon.Enums;
using UBScript.Enums;

namespace UBScript.EventArgs {
    /// <summary>
    /// The results from attempting to spend experience into a skill
    /// </summary>
    public class AddSkillExperienceResult : ActionResult {
        /// <summary>
        /// The skill id you were attempting to spend experience in
        /// </summary>
        public SkillID Skill { get; }

        /// <summary>
        /// The amount of experience you were attempting to spend
        /// </summary>
        public uint ExperienceToSpend { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public AddSkillExperienceError Error { get; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="errorCode"></param>
        /// <param name="success"></param>
        /// <param name="skill"></param>
        /// <param name="experienceToSpend"></param>
        public AddSkillExperienceResult(AddSkillExperienceError errorCode, bool success, SkillID skill, uint experienceToSpend) : base((int)errorCode, success) {
            Skill = skill;
            ExperienceToSpend = experienceToSpend;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        /// <summary>
        /// Friendly string representation
        /// </summary>
        /// <returns></returns>
        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Skill: {Skill}, ExperienceToSpend: {ExperienceToSpend}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
