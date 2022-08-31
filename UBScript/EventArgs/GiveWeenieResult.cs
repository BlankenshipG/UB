using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class GiveWeenieResult : ActionResult {
        /// <summary>
        /// The id of the item attempting to be given
        /// </summary>
        public uint ObjectId { get; }

        /// <summary>
        /// The id of the target that the item is being given to
        /// </summary>
        public uint TargetId { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public GiveItemError Error { get; }

        public GiveWeenieResult(GiveItemError errorCode, bool success, uint objectId, uint targetId) : base((int)errorCode, success) {
            ObjectId = objectId;
            TargetId = targetId;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ ObjectId: 0x{ObjectId:X8}, TargetId: 0x{TargetId:X8}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
