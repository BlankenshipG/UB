using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum SalvagePanelAddError {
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
        /// Must be in game
        /// </summary>
        NotLoggedIn,

        /// <summary>
        /// Invalid object
        /// </summary>
        InvalidObject,

        /// <summary>
        /// Tried to add an unsalvageable item
        /// </summary>
        UnsalvageableItem,

        /// <summary>
        /// Must have an ust
        /// </summary>
        NoUst,
    }
}
