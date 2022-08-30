using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class TradeAddResult : ActionResult {
        /// <summary>
        /// The id of the object being added to the trade window
        /// </summary>
        public uint ObjectId { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public TradeAddError Error { get; }

        public TradeAddResult(TradeAddError errorCode, bool success, uint objectId) : base((int)errorCode, success) {
            ObjectId = objectId;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ ItemId: 0x{ObjectId:X8}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
