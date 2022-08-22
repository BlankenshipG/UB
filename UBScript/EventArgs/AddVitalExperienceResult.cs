using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBCommon.Enums;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class AddVitalExperienceResult : ActionResult {
        public VitalID Vital { get; }
        public AddVitalExperienceError Error { get; }

        public AddVitalExperienceResult(AddVitalExperienceError errorCode, bool success, VitalID vital) : base((int)errorCode, success) {
            Vital = vital;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Vital: {Vital}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
