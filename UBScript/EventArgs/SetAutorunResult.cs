using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static MoonSharp.Interpreter.Debugging.DebuggerAction;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class SetAutorunResult : ActionResult {
        /// <summary>
        /// Wether autorun was set to enabled or not
        /// </summary>
        public bool Enabled { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public SetAutorunError Error { get; }

        public SetAutorunResult(SetAutorunError errorCode, bool success, bool enabled) : base((int)errorCode, success) {
            Enabled = enabled;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Enabled: {Enabled}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
