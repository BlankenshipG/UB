using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Models;

namespace UBCommon.Lib {
    public class LBAStar {
        static public double Heuristic(LBNode a, LBNode b, LBEdge edge = null) {
            double mod = 1;
            // dungeons cost more to navigate
            if (a.Type == LBNode.NodeType.Dungeon)
                mod = 2;
            // portals are fixed cost
            // TODO: how far can you run in the time it takes to enter/exit portalspace?
            else if (a.Type == LBNode.NodeType.Portal)
                return 5;

            if (edge != null)
                return edge.DestinationFrame.DistanceTo(edge.StartFrame) * mod;
            else
                return a.Frame.DistanceTo(b.Frame) * mod;
        }

        public static List<LBNode> FindPath(LBGraph graph, LBNode start, LBNode goal, List<string> questFlags, int minLevel, out float cost) {
            cost = 0;
            bool hasPath = false;
            LBNode current = null;
            Dictionary<LBNode, LBNode> cameFrom = new Dictionary<LBNode, LBNode>();
            Dictionary<LBNode, double> costSoFar = new Dictionary<LBNode, double>();
            var frontier = new PriorityQueue<LBNode>();
            frontier.Enqueue(start, 0);

            cameFrom[start] = start;
            costSoFar[start] = 0;

            while (frontier.Count > 0) {
                current = frontier.Dequeue();

                if (current.Equals(goal)) {
                    cost = (float)costSoFar[current];
                    hasPath = true;
                    break;
                }

                for (var i = 0; i < current.Edges.Count; i++) {
                    var next = current.EdgeNodes[i];
                    if (next.Requirements != null && !next.Requirements.CanMeet(minLevel, questFlags))
                        continue;

                    double newCost = costSoFar[current] + Heuristic(current, next, current.Edges[i]);
                    if (!costSoFar.ContainsKey(next) || newCost < costSoFar[next]) {
                        costSoFar[next] = newCost;
                        double priority = newCost + Heuristic(next, goal);
                        frontier.Enqueue(next, priority);
                        cameFrom[next] = current;
                    }
                }
            }

            if (!hasPath) {
                return null;
            }

            var currentNode = goal;
            var path = new List<LBNode>();
            
            while (currentNode != start) {
                path.Add(currentNode);
                currentNode = cameFrom[currentNode];
            }
            path.Add(start);
            path.Reverse();

            // clean path
            var cleanPath = new List<LBNode>();
            currentNode = path.First();
            path.RemoveAt(0);
            //bool setFirstLandscapeNode = true;
            while (path.Count > 0) {
                if (currentNode.Type == LBNode.NodeType.Landscape && path.Count > 0 && path.First().Type == LBNode.NodeType.Landscape) {
                    //if (setFirstLandscapeNode == true) {
                    //    cleanPath.Add(currentNode);
                    //    setFirstLandscapeNode = false;
                    //}
                    currentNode = path.First();
                    path.RemoveAt(0);
                    continue;
                }
                //setFirstLandscapeNode = true;
                cleanPath.Add(currentNode);
                currentNode = path.First();
                path.RemoveAt(0);
            }
            cleanPath.Add(goal);

            return cleanPath;
        }
    }
}
