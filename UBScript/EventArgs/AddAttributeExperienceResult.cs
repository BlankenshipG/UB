using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBCommon.Enums;
using UBScript.Enums;

namespace UBScript.EventArgs {
    /// <summary>
    /// The results from attempting to add experience to an attribute.
    /// </summary>
    public class AddAttributeExperienceResult : ActionResult {
        /// <summary>
        /// The attribute id that your are attempting to put experience into
        /// </summary>
        public AttributeID Attribute { get; }

        /// <summary>
        /// The amount of experience you were attempting to spend
        /// </summary>
        public uint ExperienceToSpend { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public AddAttributeExperienceError Error { get; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="errorCode"></param>
        /// <param name="success"></param>
        /// <param name="attribute"></param>
        /// <param name="experienceToSpend"></param>
        public AddAttributeExperienceResult(AddAttributeExperienceError errorCode, bool success, AttributeID attribute, uint experienceToSpend) : base((int)errorCode, success) {
            Attribute = attribute;
            ExperienceToSpend = experienceToSpend;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        /// <summary>
        /// Friendly string representation
        /// </summary>
        /// <returns></returns>
        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ Attribute: {Attribute}, ExperienceToSpend: {ExperienceToSpend}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
