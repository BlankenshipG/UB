using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Constants {

    /// <summary>
    /// The movement (forward, side, turn) for a character or monster.
    /// </summary>
    public enum MovementCommand : ushort {
        /// <summary>
        /// TODO
        /// </summary>
        HoldRun = 0x01,

        /// <summary>
        /// TODO
        /// </summary>
        HoldSidestep = 0x02,

        /// <summary>
        /// TODO
        /// </summary>
        WalkForward = 0x05,

        /// <summary>
        /// TODO
        /// </summary>
        WalkBackwards = 0x06,

        /// <summary>
        /// TODO
        /// </summary>
        RunForward = 0x07,

        /// <summary>
        /// TODO
        /// </summary>
        TurnRight = 0x0D,

        /// <summary>
        /// TODO
        /// </summary>
        TurnLeft = 0x0E,

        /// <summary>
        /// TODO
        /// </summary>
        SideStepRight = 0x0F,

        /// <summary>
        /// TODO
        /// </summary>
        SideStepLeft = 0x10,

    }
}
