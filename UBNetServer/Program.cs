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
using CommandLine;

namespace UBNetServer {
    class Program {
        static bool shouldExit = false;
        static DateTime lastclientAction = DateTime.UtcNow;
        static TimeSpan programExitTimeout = TimeSpan.FromSeconds(5);
        public static CellDatDatabase CellDat { get; private set; }
        public static CellDatDatabase PortalDat { get; private set; }
        public class Options {
            [Option('p', "port", Required = false, HelpText = "UBNet server TCP port", Default = 42163)]
            public int Port { get; set; }

            [Option('a', "api-port", Required = false, HelpText = "UBNet server http rest api port", Default = 42164)]
            public int HTTPPort { get; set; }

            [Option('t', "timeout", Required = false, HelpText = "Amount of seconds of inactivity before the server closes itself. 0 to disable.", Default = 0)]
            public int Timeout { get; set; }

            [Option('d', "dat-dir", Required = false, HelpText = "Directory containing game dat files", Default = @"C:\Turbine\Asheron's Call\")]
            public string DatDir { get; set; }
        }

        static void Main(string[] args) {
            CommandLine.Parser.Default.ParseArguments<Options>(args)
                .WithParsed(RunOptions)
                .WithNotParsed(HandleParseError);
        }

        private static void RunOptions(Options opts) {
            try {
                using (var mutex = new Mutex(false, "com.UBNetServer.Instance")) {
                    bool isAnotherInstanceOpen = !mutex.WaitOne(TimeSpan.Zero);
                    if (isAnotherInstanceOpen) {
                        Log("Only one instance of this app is allowed.");
                        return;
                    }

                    if (!LoadDatFiles(opts.DatDir)) {
                        return;
                    }

                    NavigationManager.Init();
                    lastclientAction = DateTime.UtcNow;

                    var apiServer = new APIServer(opts.HTTPPort, 4);
                    apiServer.Start();

                    var server = new UBNetworking.UBServer("127.0.0.1", opts.Port, Log);
                    server.OnClientConnected += Server_OnClientConnected;
                    server.OnClientDisconnected += Server_OnClientDisconnected;

                    while (!shouldExit) {
                        if (opts.Timeout != 0 && server.Clients.Count == 0 && DateTime.UtcNow - lastclientAction > TimeSpan.FromSeconds(opts.Timeout)) {
                            Log("Exiting due to inactivity.");
                            break;
                        }
                        Thread.Sleep(1000);
                    }
                    server?.Dispose();
                    apiServer?.Dispose();
                }
            }
            catch (Exception ex) { Log(ex.ToString()); }
        }

        private static void HandleParseError(IEnumerable<Error> obj) {
            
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
        private static bool LoadDatFiles(string datDirectory) {
            Log($"Loading dat files from: {datDirectory}");

            var cellDatPath = Path.Combine(datDirectory, "client_cell_1.dat");
            var portalDatPath = Path.Combine(datDirectory, "client_portal.dat");

            if (!File.Exists(cellDatPath)) {
                Console.WriteLine($"Unable to find cell dat: {cellDatPath}");
                return false;
            }

            if (!File.Exists(portalDatPath)) {
                Console.WriteLine($"Unable to find portal dat: {portalDatPath}");
                return false;
            }

            CellDat = new CellDatDatabase(cellDatPath, true);
            PortalDat = new CellDatDatabase(portalDatPath, true);

            return true;
        }


        internal static void Log(string message) {
            Console.WriteLine(message);
        }

        internal static void LogException(Exception ex) {
            Log(ex.Message);
        }
    }
}
