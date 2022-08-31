using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    /// <summary>
    /// Possible errors when casting a spell
    /// </summary>
    public enum CastSpellError {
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
        /// You're too busy
        /// </summary>
        TooBusy,

        /// <summary>
        /// Invalid target
        /// </summary>
        InvalidTarget,

        /// <summary>
        /// Not in magic combat state
        /// </summary>
        NotInMagicCombatState,
        
        /// <summary>
        /// The game doesn't know about this spell
        /// </summary>
        UnknownSpellId,

        /// <summary>
        /// The spell fizzled
        /// </summary>
        Fizzled,

        /// <summary>
        /// Your current character doesn't know this spell
        /// </summary>
        YouDontKnowThatSpell,

        /// <summary>
        /// You are missing spell components
        /// </summary>
        MissingComponents,
    }
}
