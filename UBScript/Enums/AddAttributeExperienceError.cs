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
        /// Tried to spend more experience than you have available.
        /// </summary>
        NotEnoughUnassignedExperience,

        /// <summary>
        /// Attribute can't be raised any further.
        /// </summary>
        AttributeAlreadyMaxed,

        /// <summary>
        /// Spending this much experience would "overflow" the skill.  You need to cap
        /// spendExperience at the total amount left to max the skill.
        /// </summary>
        TooMuchSpendExperience,

        /// <summary> 
        /// Server complained. See [ActionResult.ErrorString](xref:UBScript.EventArgs.ActionResult#UBScript_EventArgs_ActionResult_ErrorString) for the reason.
        /// </summary>
        ServerError
    }
}
