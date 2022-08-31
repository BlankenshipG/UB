using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.EventArgs {
    /// <summary>
    /// ObjectReleasedEventArgs
    /// </summary>
    public class WeenieReleasedEventArgs : System.EventArgs {
        /// <summary>
        /// The object id that was released
        /// </summary>
        public uint ObjectId { get; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="objectId"></param>
        public WeenieReleasedEventArgs(uint objectId) {
            ObjectId = objectId;
        }
    }
}
