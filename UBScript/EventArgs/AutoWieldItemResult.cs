using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBCommon.Enums;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class AutoWieldItemResult : ActionResult {
        /// <summary>
        /// The id of the item that was to be wielded
        /// </summary>
        public uint ObjectId { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public AutoWieldItemError Error { get; }

        public AutoWieldItemResult(AutoWieldItemError errorCode, bool success, uint objectId) : base((int)errorCode, success) {
            ObjectId = objectId;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ ObjectId: 0x{ObjectId:X8}, Success: {Success}, ErrorCode: {ErrorCode}, Error: {Error}, ErrorString: {ErrorString} }}";
        }
    }
}
