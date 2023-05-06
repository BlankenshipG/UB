using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilityBelt.Scripting;

namespace UtilityBelt.Lib.Scripting.Interop {
    public class VTank {
        private readonly ScriptManager _manager;
        private readonly VTank _vtank;
        public VTankActions Actions;

        public VTank() {
            _manager = ScriptManager.Instance;
            Actions = _manager.Resolve<VTankActions>();
        }
    }
}
