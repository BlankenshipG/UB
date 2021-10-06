using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Nav {
    public enum WaypointType {
        Run = 0,
        Use = 1,
        Pause = 2,
        Chat = 3,
        Jump = 4,
        Cast = 5
    }

    public enum NavType {
        Circular = 1,
        Linear = 2,
        Target = 3,
        Once = 4,
        Synced = 5
    }
}
