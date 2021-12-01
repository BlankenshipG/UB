using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UBNetServer.Lib;
using UBNetworking.Lib;
using UBNetworking.Messages;

namespace UBNetServer {
    static class NavMeshManager {
        static ConcurrentDictionary<int, UBRecastDetourWrapper> _rdCache = new ConcurrentDictionary<int, UBRecastDetourWrapper>();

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

        internal static void FindPath(ServerClient client, NavPathRequest navPathRequest) {
            try {
                if (!_rdCache.TryGetValue(client.ClientId, out var rd)) {
                    //TODO: load navmesh
                    return;
                }

                var sw = new Stopwatch();
                sw.Start();

                var start = new Waypoint() { X = navPathRequest.StartX, Y = navPathRequest.StartY, Z = navPathRequest.StartZ, Landblock = navPathRequest.StartLandblock };
                var end = new Waypoint() { X = navPathRequest.EndX, Y = navPathRequest.EndY, Z = navPathRequest.EndZ, Landblock = navPathRequest.EndLandblock };

                if (!rd.FindPath(start, end)) {
                    Program.Log("Unable to build path: " + rd.GetLastError());
                    var response = new NavPathResult() {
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
                    var response = new NavPathResult() {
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

        internal static void Unload(int clientId) {
            if (_rdCache.TryRemove(clientId, out UBRecastDetourWrapper wrapper)) {
                wrapper.Dispose();
            }
        }
    }
}
