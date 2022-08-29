using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class FellowshipQuitResult : ActionResult {
        /// <summary>
        /// Wether or not the fellowship was disbanded when you quit
        /// </summary>
        public bool Disband { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public FellowshipQuitError Error { get; }

        public FellowshipQuitResult(FellowshipQuitError errorCode, bool success, bool disband) : base((int)errorCode, success) {
            Disband = disband;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Disband: {Disband}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
