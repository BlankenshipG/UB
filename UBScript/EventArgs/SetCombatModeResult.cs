
using System.Text.RegularExpressions;
using UBCommon.Enums;
using UBScript.Enums;
using UBScript.EventArgs;


namespace UBScript.EventArgs {
    public class SetCombatModeResult : ActionResult {
        /// <summary>
        /// The combat mode you tried to change to
        /// </summary>
        public CombatMode CombatMode { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public SetCombatModeError Error { get; }

        public SetCombatModeResult(SetCombatModeError errorCode, bool success, CombatMode combatMode) : base((int)errorCode, success) {
            CombatMode = combatMode;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ CombatMode: {CombatMode} Success: {Success}, ErrorCode: {ErrorCode}, Error: {Error}, ErrorString: {ErrorString} }}";
        }
    }
}