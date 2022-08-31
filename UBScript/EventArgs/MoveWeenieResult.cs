using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using static MoonSharp.Interpreter.Debugging.DebuggerAction;
using System.Text.RegularExpressions;
using UBScript.Enums;

namespace UBScript.EventArgs {
    public class MoveWeenieResult : ActionResult {
        /// <summary>
        /// The objectId to move
        /// </summary>
        public uint ObjectId { get; } 

        /// <summary>
        /// The containerId to move it to
        /// </summary>
        public uint ContainerId { get; }
        
        /// <summary>
        /// The slot in the container to move it to (0 is the first slot)
        /// </summary>
        public uint Slot { get; }
        
        /// <summary>
        /// Wether or not to try and merge this with an existing stack in the container
        /// </summary>
        public bool Stack { get; }

        /// <summary>
        /// The error, if any
        /// </summary>
        public MoveItemError Error { get; }

        public MoveWeenieResult(MoveItemError errorCode, bool success, uint objectId, uint containerId, uint slot, bool stack) : base((int)errorCode, success) {
            ObjectId = objectId;
            ContainerId = containerId;
            Slot = slot;
            Stack = stack;
            Error = errorCode;
            ErrorString = Regex.Replace(errorCode.ToString(), "(\\B[A-Z])", " $1");
        }

        public override string ToString() {
            return $"(ActionType:{ActionType}) {{ ObjectId: 0x{ObjectId:X8}, ContainerId: 0x{ContainerId:X8}, Slot: {Slot}, Stack: {Stack}, Success: {Success}, ErrorCode: {ErrorCode}, ErrorString: {ErrorString} }}";
        }
    }
}
