using System;
using System.Threading;
using System.Collections;
using System.Collections.Generic;
using UBNetworking.Messages;
using UBNetworking.Lib;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections.Concurrent;
using ACE.DatLoader;

namespace UBNetServer {
    class Program {
        static bool shouldExit = false;
        static DateTime lastclientAction = DateTime.UtcNow;
        static TimeSpan programExitTimeout = TimeSpan.FromSeconds(5);
        public static CellDatDatabase CellDat { get; private set; }
        public static CellDatDatabase PortalDat { get; private set; }


        static void Main(string[] args) {
            try {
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

                    LoadDatFiles(@"C:\Turbine\Asheron's Call\");
                    NavigationManager.Init();
                    lastclientAction = DateTime.UtcNow;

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
            catch (Exception ex) { Log(ex.ToString()); }
        }

        private static void Server_OnClientDisconnected(object sender, EventArgs e) {
            lastclientAction = DateTime.UtcNow;

            if (sender is ServerClient client) {
                NavigationManager.Unload(client.ClientId);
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
                if (!(sender is ServerClient client) || (e.Header.Flags & MessageHeaderFlags.MessageToServer) == 0)
                    return;

                using (var stream = new MemoryStream(e.Body)) {
                    using (var reader = new BinaryReader(stream)) {
                        var typeStr = reader.ReadString();
                        var obj = new BinaryFormatter() {
                            //Binder = Binder
                        }.Deserialize(stream);

                        if (obj is NavMeshGenRequest navMeshGenRequest) {
                            Log($"Got NavMeshGenRequest from {client.ClientId} for {navMeshGenRequest.Landblock:X8}");
                            NavigationManager.LoadNavMeshGen(client, navMeshGenRequest);
                        }
                        else if (obj is DetailedLandblockPathRequest navPathRequest) {
                            //Log($"Got NavPathRequest from {client.ClientId}");
                            NavigationManager.FindDetailedLandblockPath(client, navPathRequest);
                        }
                        else if (obj is RouteRequest routeRequest) {
                            NavigationManager.FindRoute(client, routeRequest);
                        }
                    }
                }
            }
            catch (Exception ex) { Log(ex.ToString()); }
        }
        private static void LoadDatFiles(string datDirectory) {
            Log($"Loading dat files from: {datDirectory}");

            var cellDatPath = Path.Combine(datDirectory, "client_cell_1.dat");
            var portalDatPath = Path.Combine(datDirectory, "client_portal.dat");

            if (!File.Exists(cellDatPath)) {
                Console.WriteLine($"Unable to find cell dat: {cellDatPath}");
                return;
            }

            if (!File.Exists(portalDatPath)) {
                Console.WriteLine($"Unable to find portal dat: {portalDatPath}");
                return;
            }

            CellDat = new CellDatDatabase(cellDatPath, true);
            PortalDat = new CellDatDatabase(portalDatPath, true);
        }


        internal static void Log(string message) {
            Console.WriteLine(message);
        }
    }
}
