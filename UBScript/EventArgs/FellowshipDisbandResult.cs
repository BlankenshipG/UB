using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class FellowshipDisbandResult : ActionResult {
        /// <summary>
        /// The error, if any
        /// </summary>
        public FellowshipDisbandError Error { get; }

        public FellowshipDisbandResult(FellowshipDisbandError errorCode, bool success) : base((int)errorCode, success) {
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
