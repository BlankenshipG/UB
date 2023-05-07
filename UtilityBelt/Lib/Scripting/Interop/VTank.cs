using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilityBelt.Lib.Scripting.Actions;
using UtilityBelt.Scripting;
using UtilityBelt.Scripting.Interop;
using UtilityBelt.Service;

namespace UtilityBelt.Lib.Scripting.Interop {
    public class VTank {
        private readonly ScriptManager _manager;

        public string FOO { get; } = "bar";

        public VTank() {
            _manager = ScriptManager.Instance;
        }

        /// <summary>
        /// Navigate to a specific point with VTank
        /// </summary>
        /// <param name="options">Action options</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>A promise</returns>
        public VTNavigateToPoint NavigateToPoint(ActionOptions options = null, Action<VTNavigateToPoint> callback = null) {
            return UBService.Scripts.GameState.Actions.MakeAndEnqueuePromise(new VTNavigateToPoint(options), callback);
        }
    }
}
