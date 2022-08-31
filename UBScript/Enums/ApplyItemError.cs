using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum ApplyItemError {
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
        /// Your character has been in a pk battle too recently
        /// </summary>
        YouHaveBeenInPKBattleTooRecently,

        /// <summary>
        /// Source item is invalid
        /// </summary>
        InvalidSourceItem,

        /// <summary>
        /// Target item is invalid
        /// </summary>
        InvalidTargetItem,

        /// <summary>
        /// Source item is not in inventory
        /// </summary>
        SourceItemNotInInventory,

        /// <summary>
        /// Target item is not in inventory or landscape
        /// </summary>
        TargetItemNotInInventoryOrLandscape,

        /// <summary>
        /// Item is currently being traded
        /// </summary>
        ItemBeingTraded,

        /// <summary>
        /// You are too busy. (moving items, casting spells, etc)
        /// </summary>
        TooBusy,

        /// <summary>
        /// Cant use items on themselves
        /// </summary>
        CantUseOnItself,

        /// <summary>
        /// You dont meet the crafting requirements to use those items on eachother
        /// </summary>
        YouDoNotPassCraftingRequirements,
    }
}
