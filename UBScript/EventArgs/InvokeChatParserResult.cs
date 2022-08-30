using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class InvokeChatParserResult : ActionResult {
        /// <summary>
        /// The text that was sent to the chat parser
        /// </summary>
        public string Text { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public InvokeChatParserError Error { get; }

        public InvokeChatParserResult(InvokeChatParserError errorCode, bool success, string text) : base((int)errorCode, success) {
            Text = text;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Text: {Text}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
