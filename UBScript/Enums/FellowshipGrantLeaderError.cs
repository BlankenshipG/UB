using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum FellowshipGrantLeaderError {
        /// <summary>
        /// No error.
        /// </summary>
        None,

        /// <summary>
        /// Request to the server timed out.
        /// </summary>
        TimedOut,

        /// <summary> 
        /// Server complained. See [ActionResult.ErrorString](xref:UBScript.EventArgs.ActionResult#UBScript_EventArgs_ActionResult_ErrorString) for the reason.
        /// </summary>
        ServerError,

        /// <summary>
        /// Must be logged in
        /// </summary>
        NotLoggedIn,

        /// <summary>
        /// Your character is not in a fellowship
        /// </summary>
        NotInFellow,

        /// <summary>
        /// You are not the leader of the fellowship
        /// </summary>
        NotTheLeader,

        /// <summary>
        /// The specified fellowship member doesn't exist in the current fellowship
        /// </summary>
        MemberDoesntExist,
    }
}
