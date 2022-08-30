using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static MoonSharp.Interpreter.Debugging.DebuggerAction;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class SelectObjectResult : ActionResult {
        /// <summary>
        /// The id of the selected object
        /// </summary>
        public uint ObjectId { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public SelectObjectError Error { get; }

        public SelectObjectResult(SelectObjectError errorCode, bool success, uint objectId) : base((int)errorCode, success) {
            ObjectId = objectId;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ ObjectId: 0x{ObjectId:X8}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
