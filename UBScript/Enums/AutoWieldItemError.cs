using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum AutoWieldItemError {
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
        /// item is invalid
        /// </summary>
        InvalidItem,

        /// <summary>
        /// item is not in inventory
        /// </summary>
        ItemNotInInventoryOrLandscape,

        /// <summary>
        /// Item is currently being traded
        /// </summary>
        ItemBeingTraded,

        /// <summary>
        /// You are too busy. (moving items, casting spells, etc)
        /// </summary>
        TooBusy,

        /// <summary>
        /// Unable to pickup the item
        /// </summary>
        YouCantPickThatUp,

        /// <summary>
        /// Too encumbered to pick up that item
        /// </summary>
        TooEncumbered,

        /// <summary>
        /// Attempted to wield into invalid slot
        /// </summary>
        InvalidInventoryLocation,

        /// <summary>
        /// Must be in peace mode when picking up items from the landscape to wield
        /// </summary>
        CannotPickThatUpWhileNotAtPeace,

        /// <summary>
        /// Item is already wielded
        /// </summary>
        ItemAlreadyWielded,
    }
}
