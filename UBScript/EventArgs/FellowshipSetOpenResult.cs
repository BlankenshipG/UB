using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class FellowshipSetOpenResult : ActionResult {
        /// <summary>
        /// The openness you attempted to set on the fellow
        /// </summary>
        public bool Open { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public FellowshipSetOpenError Error { get; }

        public FellowshipSetOpenResult(FellowshipSetOpenError errorCode, bool success, bool open) : base((int)errorCode, success) {
            Open = open;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Open: {Open}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
