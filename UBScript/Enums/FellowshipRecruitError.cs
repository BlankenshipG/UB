using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum FellowshipRecruitError {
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
        /// You are not the leader of the fellowship, or the fellowship is closed
        /// </summary>
        NotTheLeaderOrFellowshipClosed,

        /// <summary>
        /// Fellowship already has maximum number of members
        /// </summary>
        FellowshipIsFull,

        /// <summary>
        /// Player you are attempting to recruit is too far away
        /// </summary>
        TooFarAway,

        /// <summary>
        /// The member is already a member of your fellowship
        /// </summary>
        AlreadyRecruited,

        /// <summary>
        /// Could not find object to recruit.
        /// </summary>
        InvalidObjectId,
    }
}
