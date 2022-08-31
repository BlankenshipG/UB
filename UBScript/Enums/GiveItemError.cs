using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum GiveItemError {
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
        /// You are too busy. (moving items, casting spells, etc)
        /// </summary>
        TooBusy,

        /// <summary>
        /// Invalid object being given
        /// </summary>
        InvalidObject,

        /// <summary>
        /// Invalid target object
        /// </summary>
        InvalidTargetObject,

        /// <summary>
        /// Object must be in inventory to be dropped
        /// </summary>
        ObjectMustBeInInventory,
    }
}
