using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.EventArgs {
    public class ActionResult {
        public int ErrorCode { get; }
        public string ErrorString { get; set; }
        public bool Success { get; }

        public ActionResult(int errorCode, bool success) {
            ErrorCode = errorCode;
            Success = success;
        }   
    }
}
