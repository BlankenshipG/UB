using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBScript.Enums;
using static MoonSharp.Interpreter.Debugging.DebuggerAction;

namespace UBScript.EventArgs {
    public class FellowshipCreateResult : ActionResult {
        /// <summary>
        /// The name of the fellowship you were attempting to create
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Wether or not experience was set to be shared
        /// </summary>
        public bool ShareExperience { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public FellowshipCreateError Error { get; }

        public FellowshipCreateResult(FellowshipCreateError errorCode, bool success, string name, bool shareExperience) : base((int)errorCode, success) {
            Name = name;
            ShareExperience = shareExperience;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Name: {Name}, ShareExperience:{ShareExperience}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
