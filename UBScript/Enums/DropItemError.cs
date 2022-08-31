using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum DropItemError {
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
        /// You are too busy. (moving items, casting spells, etc)
        /// </summary>
        TooBusy,

        /// <summary>
        /// Invalid item
        /// </summary>
        InvalidItem,

        /// <summary>
        /// Item must be in inventory to be dropped
        /// </summary>
        ItemMustBeInInventory,
        NotLoggedIn,
    }
}
