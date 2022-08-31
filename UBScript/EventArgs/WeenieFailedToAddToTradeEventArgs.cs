using ACE.Entity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Lib;

namespace UBScript.EventArgs {
    public class WeenieFailedToAddToTradeEventArgs : System.EventArgs {
        /// <summary>
        /// The id of the object you attempted to add to the trade window
        /// </summary>
        public uint ObjectId { get; }

        /// <summary>
        /// The reason the item could not be added to the trade window
        /// </summary>
        public WeenieError Reason { get; }

        public WeenieFailedToAddToTradeEventArgs(uint objectId, WeenieError reason) {
            ObjectId = objectId;
            Reason = reason;
        }
    }
}
