using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static MoonSharp.Interpreter.Debugging.DebuggerAction;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class SalvagePanelSalvageResult : ActionResult {
        /// <summary>
        /// A list of object ids being salvaged
        /// </summary>
        public List<uint> ObjectIds { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public SalvagePanelSalvageError Error { get; }

        public SalvagePanelSalvageResult(SalvagePanelSalvageError errorCode, bool success, List<uint> objectIds) : base((int)errorCode, success) {
            ObjectIds = objectIds;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ ObjectIds: {string.Join(", ", ObjectIds.Select(id => $"0x{id:X8}").ToArray())}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
