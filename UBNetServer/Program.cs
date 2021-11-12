using System;
using System.Threading;
using System.Collections;
using System.Collections.Generic;
using UBNetworking.Messages;
using UBNetworking.Lib;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Concurrent;

namespace UBNetServer {
    class Program {
        static bool shouldExit = false;
        static DateTime lastclientAction = DateTime.UtcNow;
        static TimeSpan programExitTimeout = TimeSpan.FromSeconds(5);
        static ConcurrentDictionary<int, UBRecastDetourWrapper> _rdCache = new ConcurrentDictionary<int, UBRecastDetourWrapper>();

        static void Main(string[] args) {
            using (var mutex = new Mutex(false, "com.UBNetServer.Instance")) {
                bool isAnotherInstanceOpen = !mutex.WaitOne(TimeSpan.Zero);
                if (isAnotherInstanceOpen) {
                    Log("Only one instance of this app is allowed.");
                    return;
                }

                string host = "127.0.0.1";
                int port = 42163;

                if (args.Length == 2) {
                    host = args[0];
                    if (!Int32.TryParse(args[1], out port)) {
                        Log($"Unable to parse port! {args[1]}");
                        return;
                    }
                }

                var server = new UBNetworking.UBServer(host, port, Log);
                server.OnClientConnected += Server_OnClientConnected;
                server.OnClientDisconnected += Server_OnClientDisconnected;
                while (!shouldExit) {
                    if (server.Clients.Count == 0 && DateTime.UtcNow - lastclientAction > programExitTimeout) {
                        Log("Exiting due to inactivity.");
                        break;
                    }
                    Thread.Sleep(1000);
                }
                server?.Dispose();
            }
        }

        private static void Server_OnClientDisconnected(object sender, EventArgs e) {
            lastclientAction = DateTime.UtcNow;

            if (sender is ServerClient client && _rdCache.ContainsKey(client.ClientId)) {
                if (_rdCache.TryRemove(client.ClientId, out UBRecastDetourWrapper wrapper)) {
                    wrapper.Dispose();
                }
            }
        }

        private static void Server_OnClientConnected(object sender, EventArgs e) {
            lastclientAction = DateTime.UtcNow;

            if (sender is ServerClient client) {
                client.OnMessageReceived += Client_OnMessageReceived;
            }
        }

        private static void Client_OnMessageReceived(object sender, OnMessageEventArgs e) {
            try {
                if (e.Header.Type == MessageHeaderType.NavMeshGenRequest && sender is ServerClient client) {
                    Log($"Got NavMeshGenRequest from {client.ClientId}");
                    using (var stream = new MemoryStream(e.Body)) {
                        using (var reader = new BinaryReader(stream)) {
                            var typeStr = reader.ReadString();
                            var obj = (NavMeshGenRequest)new BinaryFormatter() {
                                //Binder = Binder
                            }.Deserialize(stream);
                            LoadNavMeshGen(client, obj);
                        }
                    }
                }
            }
            catch (Exception ex) { Log(ex.ToString()); }
        }

        internal static void LoadNavMeshGen(ServerClient client, NavMeshGenRequest obj) {
            try {
                if (_rdCache.ContainsKey(client.ClientId)) {
                    if (_rdCache.TryRemove(client.ClientId, out UBRecastDetourWrapper wrapper)) {
                        wrapper.Dispose();
                    }
                }

                var rd = new UBRecastDetourWrapper(obj.DataDirectory, obj.Landblock);
                _rdCache.TryAdd(client.ClientId, rd);
                /*
                new Thread(() => {
                    Thread.CurrentThread.IsBackground = true;
                    try {
                        var status = rd.LoadOrBuild();
                        Log($"Status for: {obj.Landblock:X8} in {obj.DataDirectory} is {status}");
                        client.SendObject(new MessageHeader() {
                            TargetClientId = client.ClientId,
                            Type = MessageHeaderType.Serialized
                        }, obj);
                    }
                    catch (Exception ex) { Log(ex.ToString()); }
                }).Start();
                */
            }
            catch (Exception ex) { Log(ex.ToString()); }
        }

        static void Log(string message) {
            Console.WriteLine(message);
        }
    }
}
