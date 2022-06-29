using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using UBCommon.Enums;
using UBCommon.Models;
using UBNetServer.Lib;
using UBNetworking.Messages;

namespace UBNetServer {
    public class RouteRequestBody {
        public string Start { get; set; }
        public string End { get; set; }
    }

    public class APIServer : IDisposable {
        internal HttpServer Server { get; private set; }
        public int Port { get; }
        public int MaxThreads { get; }

        public APIServer(int port, int maxThreads) {
            Port = port;
            MaxThreads = maxThreads;
        }

        public void Start() {
            Program.Log($"Starting API Server on port {Port}");
            Server = new HttpServer(MaxThreads);
            Server.Start(Port);

            Server.ProcessRequest += Server_ProcessRequest;
        }

        private void Server_ProcessRequest(HttpListenerContext ctx) {
            try {
                var path = ctx.Request.Url.AbsolutePath.Trim('/');
                ctx.Response.Headers.Add("Server", "UBNet");

                switch (path) {
                    case "route":
                        HandleRouteRequest(ctx);
                        break;
                    default:
                        ctx.Response.StatusCode = 404;
                        ctx.Response.Close();
                        break;

                }
            }
            catch (Exception ex) { Program.LogException(ex); }
        }

        private void HandleRouteRequest(HttpListenerContext ctx) {
            try {
                string body;
                using (var reader = new StreamReader(ctx.Request.InputStream, ctx.Request.ContentEncoding)) {
                    body = reader.ReadToEnd();
                }

                RouteRequestBody routeReq = JsonConvert.DeserializeObject<RouteRequestBody>(body);

                var startFrame = UBCommon.Models.Frame.FromString(routeReq.Start);
                var endFrame = UBCommon.Models.Frame.FromString(routeReq.End);

                LBNode start = NavigationManager.FindGraphNode(startFrame);
                if (start == null) {
                    WriteJSON(ctx, JsonConvert.SerializeObject(new RouteResponse() {
                        Route = new WaypointRoute() {
                            StartFrame = startFrame,
                            EndFrame = endFrame,
                            Status = WaypointRouteStatus.NoStartFound
                        }
                    }));
                    return;
                }

                LBNode end = NavigationManager.FindGraphNode(endFrame);
                if (end == null) {
                    WriteJSON(ctx, JsonConvert.SerializeObject(new RouteResponse() {
                        Route = new WaypointRoute() {
                            StartFrame = startFrame,
                            EndFrame = endFrame,
                            Status = WaypointRouteStatus.NoEndFound
                        }
                    }));
                    return;
                }

                var startName = $"Start: {startFrame}";
                var goalName = $"End: {endFrame}";

                if (start.Type == LocationType.Dungeon)
                    startName = UBCommon.Data.DungeonsNames.GetName(start.Frame.Landblock);
                if (end.Type == LocationType.Dungeon)
                    goalName = UBCommon.Data.DungeonsNames.GetName(end.Frame.Landblock);

                var questFlags = new List<string>();
                var minLevel = 1;

                Program.Log($"Generating path from {startName} -> {goalName} (With Quest Flags: {(questFlags.Count > 0 ? string.Join(", ", questFlags) : "none")}, MinLevel: {minLevel})");
                var sw2 = new Stopwatch();
                sw2.Start();
                var path = NavigationManager.GraphStore.Graph.FindPath(start, end, questFlags, minLevel, out float distance, out uint checkedNodeCount);
                sw2.Stop();

                if (path == null || path.Count == 0) {
                    Program.Log($"Path is null! Took {sw2.ElapsedMilliseconds / 1000f:N3} seconds total to check {checkedNodeCount:N0} nodes");
                    WriteJSON(ctx, JsonConvert.SerializeObject(new RouteResponse() {
                        Route = new WaypointRoute() {
                            StartFrame = startFrame,
                            EndFrame = endFrame,
                            Status = WaypointRouteStatus.Impossible
                        }
                    }));
                    return;
                }

                var pathStrs = new List<string>();
                var prevNode = path.First();
                var waypoints = new List<UBCommon.Models.Waypoint>();
                waypoints.Add(new UBCommon.Models.Waypoint() {
                    Frame = startFrame,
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
                    Frame = endFrame,
                    WaypointType = WaypointType.End,
                    Name = "End"
                });

                WriteJSON(ctx, JsonConvert.SerializeObject(new RouteResponse() {
                    Route = new WaypointRoute() {
                        Status = WaypointRouteStatus.Success,
                        StartFrame = startFrame,
                        EndFrame = endFrame,
                        Waypoints = waypoints
                    }
                }));
                Program.Log($"Took {sw2.ElapsedMilliseconds / 1000f:N3} seconds total to check {checkedNodeCount:N0} nodes");
            }
            catch (Exception ex) {
                Program.LogException(ex);
                ctx.Response.StatusCode = 500;
                ctx.Response.Close();
            }
        }

        private void WriteJSON(HttpListenerContext ctx, string v) {
            ctx.Response.StatusCode = 200;
            ctx.Response.AddHeader("content-type", "text/json");
            using (var writer = new StreamWriter(ctx.Response.OutputStream)) {
                writer.Write(v);
            }
            ctx.Response.Close();
        }

        public void Dispose() {
            Server?.Dispose();
            Server = null;
        }
    }
}
