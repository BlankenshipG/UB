using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum AddAttributeExperienceError {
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
        /// Must be logged in to spend attribute experience
        /// </summary>
        NotLoggedIn,

        /// <summary>
        /// Tried to spend more experience than you have available.
        /// </summary>
        NotEnoughUnassignedExperience,

        /// <summary>
        /// Attribute can't be raised any further.
        /// </summary>
        AlreadyMaxed,

        /// <summary>
        /// Spending this much experience would "overflow" the attribute.  You need to cap
        /// spendExperience at the total amount left to max the attribute.
        /// </summary>
        TooMuchSpendExperience,

        /// <summary>
        /// Tried to spend experience into an attribute that isn't your characters
        /// </summary>
        NotYourCharacter,
    }
}
