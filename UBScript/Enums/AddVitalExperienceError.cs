using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum AddVitalExperienceError {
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
        /// Need to be logged in to spend experience
        /// </summary>
        NotLoggedIn,

        /// <summary>
        /// Tried to spend more experience than you have available.
        /// </summary>
        NotEnoughUnassignedExperience,

        /// <summary>
        /// Vital can't be raised any further.
        /// </summary>
        AlreadyMaxed,

        /// <summary>
        /// Spending this much experience would "overflow" the vital.  You need to cap
        /// spendExperience at the total amount left to max the vital.
        /// </summary>
        TooMuchSpendExperience,
    }
}
