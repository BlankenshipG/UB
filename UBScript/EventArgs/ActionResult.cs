using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.EventArgs {
    /// <summary>
    /// Describes the results of an action.
    /// </summary>
    public class ActionResult {
        /// <summary>
        /// The error code, if any.
        /// </summary>
        public int ErrorCode { get; }

        /// <summary>
        /// The error in string format
        /// </summary>
        public string ErrorString { get; set; }

        /// <summary>
        /// Wether this action was successful or not
        /// </summary>
        public bool Success { get; }

        /// <summary>
        /// The type of action that was performed
        /// </summary>
        public string ActionType { get; internal set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="errorCode"></param>
        /// <param name="success"></param>
        public ActionResult(int errorCode, bool success) {
            ErrorCode = errorCode;
            Success = success;
            ActionType = GetType().ToString().Split('.').Last();
        }

        /// <summary>
        /// Friendly string representation for debugging
        /// </summary>
        /// <returns></returns>
        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
