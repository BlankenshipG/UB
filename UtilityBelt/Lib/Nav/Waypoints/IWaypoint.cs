namespace UtilityBelt.Lib.Nav.Waypoints {
    public interface IWaypoint {
        WaypointType GetWaypointType();
        void Run(BaseNavRoute currentRoute);
        void Stop();
        bool IsFinished();
    }
}