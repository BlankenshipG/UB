using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UBCommon.Data;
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
            string execPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            EmuContentStore.TryDeserialize(Path.Combine(Path.Combine(execPath, "data"), @"content_ace.ubd"));
            MeshStore.TryDeserialize(Path.Combine(Path.Combine(execPath, "data"), @"landblockmesh_eor.ubd"));
            PolyCache = BuildPolygonCache();
            GraphStore.TryDeserialize(Path.Combine(Path.Combine(execPath, "data"), @"landblockgraph_ace.ubd"));
            GraphStore.Graph.BuildEdgeNodeCaches();
            Program.Log($"Loaded {GraphStore.Graph.Nodes.Count} nodes from graphStore {GraphStore.CanDeserializeFromFile(Path.Combine(Path.Combine(execPath, "data"), @"landblockgraph_ace.ubd"))}  {File.Exists(Path.Combine(Path.Combine(execPath, "data"), @"landblockgraph_ace.ubd"))} {Path.Combine(Path.Combine(execPath, "data"), @"landblockgraph_ace.ubd")}");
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

                var start = new Waypoint() {
                    X = navPathRequest.StartFrame.LocalX,
                    Y = navPathRequest.StartFrame.LocalY,
                    Z = navPathRequest.StartFrame.LocalZ,
                    Landblock = navPathRequest.StartFrame.Landblock
                };
                var end = new Waypoint() {
                    X = navPathRequest.EndFrame.LocalX,
                    Y = navPathRequest.EndFrame.LocalY,
                    Z = navPathRequest.EndFrame.LocalZ,
                    Landblock = navPathRequest.EndFrame.Landblock
                };

                if (!rd.FindPath(start, end)) {
                    Program.Log("Unable to build path: " + rd.GetLastError());
                    var response = new DetailedLandblockPathResult() {
                        Id = navPathRequest.Id,
                        Route = new WaypointRoute() {
                            Status = WaypointRouteStatus.Impossible,
                            StartFrame = navPathRequest.StartFrame,
                            EndFrame = navPathRequest.EndFrame
                        }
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
                        Id = navPathRequest.Id,
                        Route = new WaypointRoute() {
                            Status = WaypointRouteStatus.Success,
                            StartFrame = navPathRequest.StartFrame,
                            EndFrame = navPathRequest.EndFrame,
                            Waypoints = path.Select(w => new UBCommon.Models.Waypoint() {
                                Frame = new Frame(w.Landblock, w.X, w.Y, w.Z)
                                //Flags = (WaypointFlags)w.Flags
                            }).ToList()
                        }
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
            LBNode start = FindGraphNode(routeRequest.StartFrame);
            if (start == null) {
                client.SendObject(new MessageHeader() {
                    SendingClientId = 0,
                    TargetClientId = client.ClientId,
                    Type = MessageHeaderType.Serialized
                }, new RouteResponse() {
                    Id = routeRequest.Id,
                    Route = new WaypointRoute() {
                        StartFrame = routeRequest.StartFrame,
                        EndFrame = routeRequest.EndFrame,
                        Status = WaypointRouteStatus.NoStartFound
                    }
                });
                return;
            }

            LBNode end = FindGraphNode(routeRequest.EndFrame);
            if (end == null) {
                client.SendObject(new MessageHeader() {
                    SendingClientId = 0,
                    TargetClientId = client.ClientId,
                    Type = MessageHeaderType.Serialized
                }, new RouteResponse() {
                    Id = routeRequest.Id,
                    Route = new WaypointRoute() {
                        StartFrame = routeRequest.StartFrame,
                        EndFrame = routeRequest.EndFrame,
                        Status = WaypointRouteStatus.NoEndFound
                    }
                });
                return;
            }

            var questFlags = routeRequest.QuestFlags;
            var minLevel = routeRequest.Level;

            var startName = $"Start: {routeRequest.StartFrame}";
            var goalName = $"End: {routeRequest.EndFrame}";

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
                    Route = new WaypointRoute() {
                        StartFrame = routeRequest.StartFrame,
                        EndFrame = routeRequest.EndFrame,
                        Status = WaypointRouteStatus.Impossible
                    }
                });
                return;
            }

            var pathStrs = new List<string>();
            var prevNode = path.First();
            var waypoints = new List<UBCommon.Models.Waypoint>();
            waypoints.Add(new UBCommon.Models.Waypoint() {
                Frame = routeRequest.StartFrame,
                WaypointType = WaypointType.Start,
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

                if (node.Node.Type == LocationType.Portal && waypoints.Count > 0 && waypoints[waypoints.Count - 1].Frame.LocationType == LocationType.Landscape) {
                    waypoints.RemoveAt(waypoints.Count - 1);
                }

                waypoints.Add(new UBCommon.Models.Waypoint() {
                    Frame = f,
                    WaypointType = node.Node.Type != LocationType.Portal ? WaypointType.Run : (node.Node.Type == LocationType.Portal ? WaypointType.UsePortal : WaypointType.UseObject),
                    UseId = node.Node.WeenieId,
                    Name = node.Node.FriendlyName
                });

                prevNode = node;
            }
            waypoints.Add(new UBCommon.Models.Waypoint() {
                Frame = routeRequest.EndFrame,
                WaypointType = WaypointType.End,
                Name = "End"
            });

            var route = new WaypointRoute() {
                Status = WaypointRouteStatus.Success,
                StartFrame = routeRequest.StartFrame,
                EndFrame = routeRequest.EndFrame,
                Waypoints = waypoints
            };

            client.SendObject(new MessageHeader() {
                SendingClientId = 0,
                TargetClientId = client.ClientId,
                Type = MessageHeaderType.Serialized
            }, new RouteResponse() {
                Id = routeRequest.Id,
                Route = route
            });


            string output = JsonConvert.SerializeObject(route, Formatting.Indented);
            string execPath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            var saveDir = Path.Combine(execPath, "json");
            Directory.CreateDirectory(saveDir);
            File.WriteAllText(Path.Combine(saveDir, $"{route.StartFrame}-{route.EndFrame}.json"), output);
            //Program.Log($"{String.Join("\n", pathStrs)}\n-- Cost: {distance:N2}");
            Program.Log($"Took {sw2.ElapsedMilliseconds / 1000f:N3} seconds total to find path, with {checkedNodeCount:N0} nodes checked");
        }

        private static LBNode FindGraphNode(Frame frame) {
            if (frame.LocationType == LocationType.Dungeon) {
                // TODO: this should be a more specific check to see which "region" of the dungeon we land in. not all regions of the same dungeon are connected.
                return GraphStore.Graph.Nodes.Where(n => n.Type == LocationType.Dungeon && n.Frame.Landblock >> 16 == frame.Landblock >> 16).FirstOrDefault();
            }

            // this isnt the greatest... nodes dont have boundaries so we kinda just do a best guess kinda deal
            var possibleNodes = GraphStore.Graph.Nodes.Where(n => (n.Frame.Landblock >> 16) == (frame.Landblock >> 16)).ToList();
            var checkFrame = new Frame() {
                Landblock = frame.Landblock,
                LocalX = frame.LocalX,
                LocalY = frame.LocalY,
                LocalZ = frame.LocalZ
            };

            if (!PolyCache.ContainsKey((ushort)(frame.Landblock >> 16)))
                return null;

            var polys = PolyCache[(ushort)(frame.Landblock >> 16)];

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
