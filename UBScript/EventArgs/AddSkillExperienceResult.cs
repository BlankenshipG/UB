using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBCommon.Enums;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class AddSkillExperienceResult : ActionResult {
        public SkillID Skill { get; }
        public AddSkillExperienceError Error { get; }

        public AddSkillExperienceResult(AddSkillExperienceError errorCode, bool success, SkillID skill) : base((int)errorCode, success) {
            Skill = skill;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Skill: {Skill}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
