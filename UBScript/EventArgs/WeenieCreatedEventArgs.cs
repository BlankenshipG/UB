using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.EventArgs {
    /// <summary>
    /// ObjectCreatedEventArgs
    /// </summary>
    public class WeenieCreatedEventArgs : System.EventArgs {
        /// <summary>
        /// The object id that was created
        /// </summary>
        public uint ObjectId { get; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="objectId"></param>
        public WeenieCreatedEventArgs(uint objectId) {
            ObjectId = objectId;
        }
    }
}
