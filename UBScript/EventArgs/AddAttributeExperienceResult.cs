using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBCommon.Enums;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class AddAttributeExperienceResult : ActionResult {
        public AttributeID Attribute { get; }
        public AddAttributeExperienceError Error { get; }

        public AddAttributeExperienceResult(AddAttributeExperienceError errorCode, bool success, AttributeID attribute) : base((int)errorCode, success) {
            Attribute = attribute;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Attribute: {Attribute}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
