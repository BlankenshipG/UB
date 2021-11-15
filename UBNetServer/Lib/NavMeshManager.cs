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
                if (_rdCache.ContainsKey(client.ClientId)) {
                    if (_rdCache.TryRemove(client.ClientId, out UBRecastDetourWrapper wrapper)) {
                        wrapper.Dispose();
                    }
                }

                var rd = new UBRecastDetourWrapper(obj.DataDirectory, obj.Landblock);
                _rdCache.TryAdd(client.ClientId, rd);

                new Thread(() => {
                    Thread.CurrentThread.IsBackground = true;
                    try {
                        var sw = new Stopwatch();
                        sw.Start();

                        var navmeshDir = Path.Combine(obj.DataDirectory, "navmesh");
                        if (!Directory.Exists(navmeshDir))
                            Directory.CreateDirectory(navmeshDir);

                        var objExporter = new ObjExporter(obj.Landblock);
                        objExporter.LoadLandblockInfo();
                        File.WriteAllText(@"E:\projects\recastnavigation-master\RecastDemo\Bin\Meshes\" + $"{obj.Landblock:X8}.obj", objExporter.ToObjString());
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
                }).Start();
            }
            catch (Exception ex) { Program.Log(ex.ToString()); }
        }

        internal static void FindPath(ServerClient client, NavPathRequest navPathRequest) {
            try {
                if (!_rdCache.TryGetValue(client.ClientId, out var rd)) {
                    return;
                }

                new Thread(() => {
                    Thread.CurrentThread.IsBackground = true;
                    try {
                        var sw = new Stopwatch();
                        sw.Start();

                        if (!rd.FindPath(navPathRequest.StartX, navPathRequest.StartY, navPathRequest.StartZ, navPathRequest.EndX, navPathRequest.EndY, navPathRequest.EndZ)) {
                            Program.Log("Unable to build path: " + rd.GetLastError());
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
                                Vectors = path.ToList()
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
                }).Start();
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
