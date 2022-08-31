using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    public enum SelectObjectError {
        /// <summary>
        /// No error.
        /// </summary>
        None,

        /// <summary>
        /// Must be logged in
        /// </summary>
        NotLoggedIn = 3,

        /// <summary>
        /// Invalid object
        /// </summary>
        InvalidObject,
    }
}
