using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBCommon.Enums;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class ApplyWeenieResult : ActionResult {
        /// <summary>
        /// The id of the item that was used.
        /// </summary>
        public uint ItemId { get; }

        /// <summary>
        /// The id of the item that was the target.
        /// </summary>
        public uint TargetItemId { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public ApplyItemError Error { get; }

        public ApplyWeenieResult(ApplyItemError errorCode, bool success, uint itemId, uint targetItemId) : base((int)errorCode, success) {
            ItemId = itemId;
            TargetItemId = targetItemId;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ ItemId: 0x{ItemId:X8}, TargetItemId: 0x{TargetItemId:X8}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
