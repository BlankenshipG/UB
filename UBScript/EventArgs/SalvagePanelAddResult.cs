using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static MoonSharp.Interpreter.Debugging.DebuggerAction;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class SalvagePanelAddResult : ActionResult {
        /// <summary>
        /// The objectId that was being added to the salvage panel
        /// </summary>
        public uint ObjectId { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public SalvagePanelAddError Error { get; }

        public SalvagePanelAddResult(SalvagePanelAddError errorCode, bool success, uint objectId) : base((int)errorCode, success) {
            ObjectId = objectId;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ ObjectId: 0x{ObjectId:X8}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
