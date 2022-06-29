using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using UtilityBelt.Lib.Nav.Waypoints;

namespace UtilityBelt.Lib.Nav {
    public abstract class BaseNavRoute : INotifyPropertyChanged, IDisposable {

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<IWaypoint> Waypoints { get; } = new ObservableCollection<IWaypoint>();

        public IWaypoint CurrentWaypoint { get; protected set; }
        public NavType NavType { get; set; } = NavType.Circular;
        public string Name { get; set; }

        public BaseNavRoute() {
            Waypoints.CollectionChanged += Waypoints_CollectionChanged;
        }

        public virtual void Run() {
            if (CurrentWaypoint == null || CurrentWaypoint.IsFinished()) {
                // current waypoint is finished, grab the next
                CurrentWaypoint = GetNextWaypoint();
            }
            CurrentWaypoint?.Run(this);
        }

        public abstract void Start(Coordinates position);
        public abstract void Stop();
        public abstract bool IsFinished();
        public abstract IWaypoint GetNextWaypoint();

        protected IWaypoint FindClosestWaypoint(Coordinates position) {
            IWaypoint closest = null;
            double closestDistance = Double.MaxValue;

            foreach (var waypoint in Waypoints) {
                if (waypoint is RunWaypoint runWaypoint && closestDistance > runWaypoint.Destination.DistanceTo(position)) {
                    closestDistance = runWaypoint.Destination.DistanceTo(position);
                    closest = runWaypoint;
                    continue;
                }
                else if (waypoint is UseWaypoint useWaypoint && closestDistance > useWaypoint.Position.DistanceTo(position)) {
                    closestDistance = useWaypoint.Position.DistanceTo(position);
                    closest = useWaypoint;
                    continue;
                }
            }

            return closest;
        }

        private void Waypoints_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Waypoints"));
        }

        public void Dispose() {
            Waypoints.CollectionChanged -= Waypoints_CollectionChanged;
        }
    }
}
