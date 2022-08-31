using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBCommon.Enums;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class AddVitalExperienceResult : ActionResult {
        /// <summary>
        /// The id of the vital you attempting to spend experience into
        /// </summary>
        public VitalID Vital { get; }

        /// <summary>
        /// The amount of experience you attempted to spend in this vital
        /// </summary>
        public uint ExperienceToSpend { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public AddVitalExperienceError Error { get; }

        public AddVitalExperienceResult(AddVitalExperienceError errorCode, bool success, VitalID vital, uint experienceToSpend) : base((int)errorCode, success) {
            Vital = vital;
            ExperienceToSpend = experienceToSpend;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Vital: {Vital}, ExperienceToSpend: {ExperienceToSpend} Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
