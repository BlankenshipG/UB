using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UBCommon.Enums;
using UBCommon.Lib;
using UBCommon.Lib.Data;
using UBCommon.Models;
using UBNetServer.Lib;
using UBNetworking.Lib;
using UBNetworking.Messages;

namespace UBNetServer {
    static class NavigationManager {
        static ConcurrentDictionary<int, UBRecastDetourWrapper> _rdCache = new ConcurrentDictionary<int, UBRecastDetourWrapper>();

        public static LandblockGraphStore GraphStore = new LandblockGraphStore();
        public static EmuContentStore EmuContentStore = new EmuContentStore();
        public static LandblockMeshStore MeshStore = new LandblockMeshStore();
        public static Dictionary<ushort, List<Polygon2d>> PolyCache;

        public static void Init() {
            EmuContentStore.TryDeserialize(@"E:\projects\utilitybelt.gitlab.io\bin\data\content_ace.ubd");
            MeshStore.TryDeserialize(@"E:\projects\utilitybelt.gitlab.io\bin\data\landblockmesh_eor.ubd");
            PolyCache = BuildPolygonCache();
            GraphStore.TryDeserialize(@"E:\projects\utilitybelt.gitlab.io\bin\data\landblockgraph_ace.ubd");
            GraphStore.Graph.BuildEdgeNodeCaches();
            Program.Log($"Loaded {GraphStore.Graph.Nodes.Count} nodes from graphStore {GraphStore.CanDeserializeFromFile(@"E:\projects\utilitybelt.gitlab.io\bin\data\landblockgraph_ace.ubd")}  {File.Exists(@"E:\projects\utilitybelt.gitlab.io\bin\data\landblockgraph_ace.ubd")}");
        }

        private static Dictionary<ushort, List<Polygon2d>> BuildPolygonCache() {
            var polys = new Dictionary<ushort, List<Polygon2d>>();

            foreach (var poly in MeshStore.Polygons) {
                ;
                if (!polys.ContainsKey(poly.Lbid))
                    polys.Add(poly.Lbid, new List<Polygon2d>());

                polys[poly.Lbid].Add(poly);
            }

            return polys;
        }

        internal static void LoadNavMeshGen(ServerClient client, NavMeshGenRequest obj) {
            try {
                UBRecastDetourWrapper rd = null;
                if (_rdCache.ContainsKey(client.ClientId)) {
                    if (_rdCache.TryGetValue(client.ClientId, out rd) && rd.GetLandblock() != obj.Landblock) {
                        if (_rdCache.TryRemove(client.ClientId, out UBRecastDetourWrapper wrapper)) {
                            rd.Dispose();
                            rd = null;
                        }
                    }
                }

                if (rd == null) {
                    rd = new UBRecastDetourWrapper(obj.DataDirectory, obj.Landblock, (uint)client.ClientId);
                    _rdCache.TryAdd(client.ClientId, rd);
                }

                try {
                    var sw = new Stopwatch();
                    sw.Start();

                    var navmeshDir = Path.Combine(obj.DataDirectory, "navmesh");
                    if (!Directory.Exists(navmeshDir))
                        Directory.CreateDirectory(navmeshDir);

                    var objExporter = new ObjExporter(obj.Landblock);
                    objExporter.LoadLandblockInfo();
                    //File.WriteAllText(@"E:\projects\recastnavigation-master\RecastDemo\Bin\Meshes\" + $"{obj.Landblock:X8}--2.obj", objExporter.ToObjString());

                    var res = new NavMeshGenResponse() {
                        Landblock = obj.Landblock,
                        DataDirectory = obj.DataDirectory,
                        Vertices = objExporter.Vertices.Select(v => new Vec3() { X = -v.X, Y = v.Y, Z = v.Z }).ToList(),
                        PhysicsPolygons = objExporter.Polygons
                    };

                    Program.Log($"Send {res.PhysicsPolygons.Count} polys and {res.Vertices.Count} verts");

                    client.SendObject(new MessageHeader() {
                        SendingClientId = 0,
                        TargetClientId = client.ClientId,
                        Type = MessageHeaderType.Serialized
                    }, res);

                    if (!rd.LoadOrBuild(objExporter.ToObjString())) {
                        Program.Log($"Could not LoadOrBuild: {obj.Landblock:X8} in {obj.DataDirectory}: {rd.GetLastError()}");
                    }

                    rd.Save();

                    sw.Stop();
                    Program.Log($"Took {sw.ElapsedTicks / 10000.0:N2}ms to generate navmesh for {obj.Landblock:x8}");

                    client.SendObject(new MessageHeader() {
                        SendingClientId = 0,
                        TargetClientId = client.ClientId,
                        Type = MessageHeaderType.Serialized
                    }, obj);
                }
                catch (Exception ex) { Program.Log(ex.ToString()); }
            }
            catch (Exception ex) { Program.Log(ex.ToString()); }
        }

        internal static void FindDetailedLandblockPath(ServerClient client, DetailedLandblockPathRequest navPathRequest) {
            try {
                if (!_rdCache.TryGetValue(client.ClientId, out var rd)) {
                    //TODO: load navmesh
                    return;
                }

                var sw = new Stopwatch();
                sw.Start();

                var start = new Waypoint() { X = navPathRequest.StartX, Y = navPathRequest.StartY, Z = navPathRequest.StartZ, Landblock = navPathRequest.Landblock };
                var end = new Waypoint() { X = navPathRequest.EndX, Y = navPathRequest.EndY, Z = navPathRequest.EndZ, Landblock = navPathRequest.Landblock };

                if (!rd.FindPath(start, end)) {
                    Program.Log("Unable to build path: " + rd.GetLastError());
                    var response = new DetailedLandblockPathResult() {
                        StartX = navPathRequest.StartX,
                        StartY = navPathRequest.StartY,
                        StartZ = navPathRequest.StartZ,
                        EndX = navPathRequest.EndX,
                        EndY = navPathRequest.EndY,
                        EndZ = navPathRequest.EndZ,
                        Waypoints = new List<UBNetworking.Lib.Waypoint>() { new UBNetworking.Lib.Waypoint() }
                    };
                    client.SendObject(new MessageHeader() {
                        SendingClientId = 0,
                        TargetClientId = client.ClientId,
                        Type = MessageHeaderType.Serialized
                    }, response);
                }
                else {
                    var path = rd.GetPath();
                    var response = new DetailedLandblockPathResult() {
                        StartX = navPathRequest.StartX,
                        StartY = navPathRequest.StartY,
                        StartZ = navPathRequest.StartZ,
                        EndX = navPathRequest.EndX,
                        EndY = navPathRequest.EndY,
                        EndZ = navPathRequest.EndZ,
                        Waypoints = path.Select(w => new UBNetworking.Lib.Waypoint() {
                            X = w.X,
                            Y = w.Y,
                            Z = w.Z,
                            Landblock = w.Landblock,
                            Flags = (WaypointFlags)w.Flags
                        }).ToList()
                    };
                    client.SendObject(new MessageHeader() {
                        SendingClientId = 0,
                        TargetClientId = client.ClientId,
                        Type = MessageHeaderType.Serialized
                    }, response);
                }

                sw.Stop();
                Program.Log($"Took {sw.ElapsedTicks / 10000.0:N2}ms to generate nav path");
            }
            catch (Exception ex) { Program.Log(ex.ToString()); }
        }

        internal static void FindRoute(ServerClient client, RouteRequest routeRequest) {
            LBNode start = FindGraphNode(routeRequest.StartLandblock, routeRequest.StartLocationType, routeRequest.StartX, routeRequest.StartY, routeRequest.StartZ);
            if (start == null) {
                client.SendObject(new MessageHeader() {
                    SendingClientId = 0,
                    TargetClientId = client.ClientId,
                    Type = MessageHeaderType.Serialized
                }, new RouteResponse() {
                    Id = routeRequest.Id,
                    Status = RouteResponse.RouteStatus.NoStartFound
                });
                return;
            }

            LBNode end = FindGraphNode(routeRequest.EndLandblock, routeRequest.EndLocationType, routeRequest.EndX, routeRequest.EndY, routeRequest.EndZ);
            if (end == null) {
                client.SendObject(new MessageHeader() {
                    SendingClientId = 0,
                    TargetClientId = client.ClientId,
                    Type = MessageHeaderType.Serialized
                }, new RouteResponse() {
                    Id = routeRequest.Id,
                    Status = RouteResponse.RouteStatus.NoEndFound
                });
                return;
            }

            var questFlags = routeRequest.QuestFlags;
            var minLevel = routeRequest.Level;

            var startName = $"Start: {start.FriendlyName}";
            var goalName = $"End: {end.FriendlyName}";

            if (start.Type == LocationType.Dungeon)
                startName = UBCommon.Data.DungeonsNames.GetName(start.Frame.Landblock);
            if (end.Type == LocationType.Dungeon)
                goalName = UBCommon.Data.DungeonsNames.GetName(end.Frame.Landblock);


            Program.Log($"Generating path from {startName} -> {goalName} (With Quest Flags: {(questFlags.Count > 0 ? string.Join(", ", questFlags) : "none")}, MinLevel: {minLevel})");
            var sw2 = new Stopwatch();
            sw2.Start();
            var path = GraphStore.Graph.FindPath(start, end, questFlags, minLevel, out float distance, out uint checkedNodeCount);
            sw2.Stop();

            if (path == null || path.Count == 0) {
                Program.Log($"Path is null! Took {sw2.ElapsedMilliseconds / 1000f:N3} seconds total to check {checkedNodeCount:N0} nodes");
                client.SendObject(new MessageHeader() {
                    SendingClientId = 0,
                    TargetClientId = client.ClientId,
                    Type = MessageHeaderType.Serialized
                }, new RouteResponse() {
                    Id = routeRequest.Id,
                    Status = RouteResponse.RouteStatus.Impossible
                });
                return;
            }

            var pathStrs = new List<string>();
            var prevNode = path.First();
            var waypoints = new List<UBNetworking.Lib.Waypoint>();
            waypoints.Add(new UBNetworking.Lib.Waypoint() {
                Landblock = routeRequest.StartLandblock,
                X = routeRequest.StartX,
                Y = routeRequest.StartY,
                Z = routeRequest.StartZ,
                LocationType = routeRequest.StartLocationType,
                Name = "Start"
            });
            for (var i = 0; i < path.Count - 1; i++) {
                var node = path[i];
                var reqs = node.Node.Requirements == null ? "" : node.Node.Requirements.ToString();
                var f = node.Node.Frame;
                LBEdge edge = null;
                if (node.Node.Type == LocationType.Landscape && i < path.Count - 1) {
                    var o = path[i + 1].Node;
                    edge = node.Node.Edges.Find(e => e.OtherNodeId == o.Id);
                }
                if (edge != null) {
                    var x = (edge.StartFrame.EW + edge.DestinationFrame.EW) / 2;
                    var y = (edge.StartFrame.NS + edge.DestinationFrame.NS) / 2;
                    f = new Frame(x, y);
                }

                if (node.Node.Type == LocationType.Portal && waypoints.Count > 0 && waypoints[waypoints.Count - 1].LocationType == LocationType.Landscape) {
                    waypoints.RemoveAt(waypoints.Count - 1);
                }

                waypoints.Add(new UBNetworking.Lib.Waypoint() {
                    Landblock = f.Landblock,
                    X = f.LocalX,
                    Y = f.LocalY,
                    Z = node.Node.Frame.LocalZ,
                    LocationType = node.Node.Type,
                    UseId = node.Node.WeenieId,
                    Name = node.Node.FriendlyName
                });

                prevNode = node;
            }
            waypoints.Add(new UBNetworking.Lib.Waypoint() {
                Landblock = routeRequest.EndLandblock,
                X = routeRequest.EndX,
                Y = routeRequest.EndY,
                Z = routeRequest.EndZ,
                LocationType = routeRequest.EndLocationType,
                Name = "End"
            });

            client.SendObject(new MessageHeader() {
                SendingClientId = 0,
                TargetClientId = client.ClientId,
                Type = MessageHeaderType.Serialized
            }, new RouteResponse() {
                Id = routeRequest.Id,
                Status = RouteResponse.RouteStatus.Success,
                StartLandblock = routeRequest.StartLandblock,
                StartLocationType = routeRequest.StartLocationType,
                StartX = routeRequest.StartX,
                StartY = routeRequest.StartY,
                StartZ = routeRequest.StartZ,
                EndLandblock = routeRequest.EndLandblock,
                EndLocationType = routeRequest.EndLocationType,
                EndX = routeRequest.EndX,
                EndY = routeRequest.EndY,
                EndZ = routeRequest.EndZ,
                Waypoints = waypoints
            });

            //Program.Log($"{String.Join("\n", pathStrs)}\n-- Cost: {distance:N2}");
            Program.Log($"Took {sw2.ElapsedMilliseconds / 1000f:N3} seconds total to find path, with {checkedNodeCount:N0} nodes checked");
        }

        private static LBNode FindGraphNode(uint startLandblock, LocationType startLocationType, float startX, float startY, float startZ) {
            // this isnt the greatest... nodes dont have boundaries so we kinda just do a best guess kinda deal
            var possibleNodes = GraphStore.Graph.Nodes.Where(n => (n.Frame.Landblock >> 16) == (startLandblock >> 16)).ToList();
            var checkFrame = new Frame() {
                Landblock = startLandblock,
                LocalX = startX,
                LocalY = startY,
                LocalZ = startZ
            };

            if (!PolyCache.ContainsKey((ushort)(startLandblock >> 16)))
                return null;

            var polys = PolyCache[(ushort)(startLandblock >> 16)];

            foreach (var poly in polys) {
                if (poly.ContainsPoint(checkFrame)) {
                    var node = possibleNodes.Find(n => n.RegionId == poly.RegionId);
                    if (node != null)
                        return node;
                }
            }

            var closest = Double.MaxValue;
            LBNode bestNode = null;
            foreach (var node in possibleNodes) {
                var distance = node.Frame.DistanceToFlat(checkFrame);
                if (distance < closest) {
                    bestNode = node;
                    closest = distance;
                }
            }

            return bestNode;
        }

        internal static void Unload(int clientId) {
            if (_rdCache.TryRemove(clientId, out UBRecastDetourWrapper wrapper)) {
                wrapper.Dispose();
            }
        }
    }
}
