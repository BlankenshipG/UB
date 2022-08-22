using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.EventArgs {
    public class ActionResult {
        public int ErrorCode { get; }
        public string ErrorString { get; set; }
        public bool Success { get; }

        public string ActionType { get; internal set; }

        public ActionResult(int errorCode, bool success) {
            ErrorCode = errorCode;
            Success = success;
            ActionType = GetType().ToString().Split('.').Last();
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
