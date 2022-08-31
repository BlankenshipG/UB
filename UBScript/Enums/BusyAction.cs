using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    /// <summary>
    /// The different actions a character can be busy doing. Only one action is allowed at a time.
    /// </summary>
    public enum BusyAction {
        /// <summary>
        /// Not busy
        /// </summary>
        None,

        /// <summary>
        /// Crafting (using one item on another)
        /// </summary>
        Crafting,

        /// <summary>
        /// Wielding / unwielding a piece of equipment
        /// </summary>
        Wielding,

        /// <summary>
        /// Casting a spell
        /// </summary>
        SpellCasting,

        /// <summary>
        /// Changing combat stance
        /// </summary>
        ChangingStance,

        /// <summary>
        /// Dropping an object on the ground
        /// </summary>
        DroppingObject,

        /// <summary>
        /// Giving an object
        /// </summary>
        GivingObject,

        /// <summary>
        /// Logging out
        /// </summary>
        LoggingOut,

        /// <summary>
        /// Moving an object
        /// </summary>
        MovingObject,
        UsingItem,
    }
}
