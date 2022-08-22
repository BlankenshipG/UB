
using System.Text.RegularExpressions;
using UBScript.Enums;
using UBScript.EventArgs;


namespace UBScript.EventArgs {
    public class CastSpellResult : ActionResult {
        /// <summary>
        /// The spell id that was attempted being cast
        /// </summary>
        public uint SpellId { get; }

        /// <summary>
        /// The target object id that was attempted being cast on
        /// </summary>
        public uint TargetId { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public CastSpellError Error { get; }

        public CastSpellResult(CastSpellError errorCode, bool success, uint spellId, uint targetId) : base((int)errorCode, success) {
            SpellId = spellId;
            TargetId = targetId;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ SpellId: 0x{SpellId:X8}, TargetId: 0x{TargetId:X8} Success: {Success}, ErrorCode: {ErrorCode}, Error: {Error}, ErrorString: {ErrorString} }}";
        }
    }
}