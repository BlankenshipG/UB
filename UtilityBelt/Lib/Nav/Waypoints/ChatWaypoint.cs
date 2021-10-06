using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Nav.Waypoints {
    public class ChatWaypoint : IWaypoint {
        public string Message { get; set; }
        bool isFinished = false;

        public WaypointType GetWaypointType() {
            return WaypointType.Chat;
        }

        public void Run(BaseNavRoute currentRoute) {
            Util.DispatchChatToBoxWithPluginIntercept(Message);
            isFinished = true;
        }

        public void Stop() {

        }

        public bool IsFinished() {
            return isFinished;
        }
    }
}
