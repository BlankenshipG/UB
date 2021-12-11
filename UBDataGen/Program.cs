using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CommandLine;
using UBCommon.Lib;
using UBCommon.Models;
using UBDataGen.Lib;
using UBDataGen.Lib.Scrapers;

namespace UBDataGen {
    class Program {
        public static bool Verbose { get; private set; }

        public class Options {
            [Verb("dumpdats", HelpText = "Dump data needed from dat files")]
            public class DatDumpOptions {
                [Option('o', "output-dir", Default = @"out\", HelpText = "Set output directory")]
                public string OutputDirectory { get; set; }

                [Option('d', "eor-dat-dir", Default = @"C:\Turbine\Asheron's Call\", HelpText = "Directory containing dat files")]
                public string DatDirectory { get; set; }
            }

            [Verb("dumpace", HelpText = "Dump data needed from ace content")]
            public class AceDumpOptions {
                [Option('o', "output-dir", Default = @"out\", HelpText = "Set output directory")]
                public string OutputDirectory { get; set; }

                [Option('p', "db-port", Default = (uint)3306, HelpText = "Database port for ace world db")]
                public uint DatabasePort { get; set; }

                [Option('h', "db-host", Default = "localhost", HelpText = "Database host for ace world db")]
                public string DatabaseHost { get; set; }

                [Option('u', "db-user", Default = "root", HelpText = "Database user for ace world db")]
                public string DatabaseUser { get; set; }

                [Option('w', "db-pass", Default = "mysql", HelpText = "Database password for ace world db")]
                public string DatabasePassword { get; set; }

                [Option('n', "db-name", Default = "ace_world", HelpText = "Database name for ace world db")]
                public string DatabaseName { get; set; }

                [Option('d', "eor-dat-dir", Default = @"C:\Turbine\Asheron's Call\", HelpText = "Directory containing end of retail dat files")]
                public string DatDirectory { get; set; }
            }

            [Verb("dumpgdle", HelpText = "Dump data needed from gdle content")]
            public class GDLEDumpOptions {
                [Option('o', "output-dir", Default = @"out\", HelpText = "Set output directory")]
                public string OutputDirectory { get; set; }

                [Option('g', "gdle-content-dir", Default = @"C:\ac\gdle\", HelpText = "Set gdle content directory")]
                public string ContentDirectory { get; set; }

                [Option('d', "eor-dat-dir", Default = @"C:\Turbine\Asheron's Call\", HelpText = "Directory containing end of retail dat files")]
                public string DatDirectory { get; set; }
            }

            [Verb("dumpclassic", HelpText = "Dump data needed from gdle classic content")]
            public class GDLEClassicDumpOptions {
                [Option('o', "output-dir", Default = @"out\", HelpText = "Set output directory")]
                public string OutputDirectory { get; set; }

                [Option('q', "classic-content-dir", Default = @"C:\ac\gdle-classic\", HelpText = "Set gdle classic content directory")]
                public string ContentDirectory { get; set; }

                [Option('c', "classic-dat-dir", Default = @"C:\Turbine\Asheron's Call - Classic\", HelpText = "Directory containing gdle classic dat files")]
                public string DatDirectory { get; set; }
            }

            [Verb("dumpall", HelpText = "Dump data needed from all content")]
            public class AllDumpOptions {
                [Option('o', "output-dir", Default = @"out\", HelpText = "Set output directory")]
                public string OutputDirectory { get; set; }

                [Option('p', "db-port", Default = (uint)3306, HelpText = "Database port for ace world db")]
                public uint ACEDatabasePort { get; set; }

                [Option('h', "db-host", Default = "localhost", HelpText = "Database host for ace world db")]
                public string ACEDatabaseHost { get; set; }

                [Option('u', "db-user", Default = "root", HelpText = "Database user for ace world db")]
                public string ACEDatabaseUser { get; set; }

                [Option('w', "db-pass", Default = "mysql", HelpText = "Database password for ace world db")]
                public string ACEDatabasePassword { get; set; }

                [Option('n', "db-name", Default = "ace_world", HelpText = "Database name for ace world db")]
                public string ACEDatabaseName { get; set; }

                [Option('d', "eor-dat-dir", Default = @"C:\Turbine\Asheron's Call\", HelpText = "Directory containing end of retail dat files")]
                public string EORDatDirectory { get; set; }

                [Option('c', "classic-dat-dir", Default = @"C:\Turbine\Asheron's Call - Classic\", HelpText = "Directory containing classic dat files")]
                public string ClassicDatDirectory { get; set; }

                [Option('g', "gdle-content-dir", Default = @"C:\ac\gdle\", HelpText = "Set gdle content directory")]
                public string GDLEContentDirectory { get; set; }

                [Option('q', "classic-content-dir", Default = @"C:\ac\gdle-classic\", HelpText = "Set gdle classic content directory")]
                public string ClassicContentDirectory { get; set; }
            }
        }

        static void Main(string[] args) {
            var result = Parser.Default.ParseArguments<Options, Options.DatDumpOptions, Options.AceDumpOptions, Options.GDLEDumpOptions, Options.GDLEClassicDumpOptions, Options.AllDumpOptions>(args)
                .WithParsed(Run);
        }

        private static void Run(object obj) {
            var sw = new Stopwatch();
            sw.Start();

            switch (obj) {
                case Options.DatDumpOptions datDumpOptions:
                    var dumper = new DatDumper(datDumpOptions.DatDirectory, datDumpOptions.OutputDirectory, "eor");
                    dumper.Dump();
                    break;

                case Options.AceDumpOptions aceDumpOptions:
                    var acedumper = new DatDumper(aceDumpOptions.DatDirectory, aceDumpOptions.OutputDirectory, "eor");
                    acedumper.Dump();

                    var ACEScraper = new ACEScraper();
                    //ACEScraper.Init(aceDumpOptions, acedumper);
                    //ACEScraper.Load();
                    //ACEScraper.SaveData();

                    var graphGen = new LandblockGraphGen(acedumper, ACEScraper.Portals, ACEScraper.Doors);
                    graphGen.Build();
                    //graphGen.SaveData(aceDumpOptions.OutputDirectory, "eor");

                    break;

                case Options.GDLEDumpOptions gdleDumpOptions:
                    var gdledumper = new DatDumper(gdleDumpOptions.DatDirectory, gdleDumpOptions.OutputDirectory, "eor");
                    gdledumper.Dump();
                    var GDLEScraper = new GDLEScraper();
                    GDLEScraper.Init(gdleDumpOptions, gdledumper);
                    GDLEScraper.Load();
                    GDLEScraper.SaveData();
                    break;

                case Options.GDLEClassicDumpOptions classicDumpOptions:
                    // just testing pathfinding....
                    var file = Path.Combine(classicDumpOptions.OutputDirectory, "eor.lbgraph.ubdat");
                    BinaryFormatter formatter = new BinaryFormatter();
                    FileStream fs = File.Open(file, FileMode.Open);
                    object o = formatter.Deserialize(fs);
                    LBGraph graph = (LBGraph)o;
                    fs.Flush();
                    fs.Close();
                    fs.Dispose();

                    graph.BuildEdgeNodeCaches();

                    var start = graph.Nodes.Where(n => (n.Landcell >> 16) == (0x00070000 >> 16)).FirstOrDefault();
                    var goal = graph.Nodes.Where(n => (n.Landcell >> 16) == (0x02A10000 >> 16)).FirstOrDefault();
                    var questFlags = new List<string>() {  };
                    var minLevel = 32;

                    if (start == null) {
                        Program.Log($"Start is null");
                        return;
                    }
                    if (goal == null) {
                        Program.Log($"Goal is null");
                        return;
                    }

                    var startName = $"Start: {start.FriendlyName}";
                    var goalName = $"End: {goal.FriendlyName}";

                    if (start.Type == LBNode.NodeType.Dungeon)
                        startName = UBCommon.Data.DungeonsNames.GetName(start.Landcell);
                    if (goal.Type == LBNode.NodeType.Dungeon)
                        goalName = UBCommon.Data.DungeonsNames.GetName(goal.Landcell);


                    Program.Log($"Generating path from {startName} -> {goalName} (With Quest Flags: {(questFlags.Count > 0 ? string.Join(", ", questFlags) : "none")}, MinLevel: {minLevel})");
                    var sw2 = new Stopwatch();
                    sw2.Start();
                    var path = LBAStar.FindPath(graph, start, goal, questFlags, minLevel, out float distance);
                    sw2.Stop();

                    if (path == null) {
                        Program.Log($"Path is null");
                        return;
                    }

                    var pathStrs = new List<string>();
                    var prevNode = path.First();
                    for (var i = 0; i < path.Count; i++) {
                        var node = path[i];
                        var reqs = node.Requirements == null ? "" : node.Requirements.ToString();

                        if (node.Type == LBNode.NodeType.Dungeon) {
                            pathStrs.Add($"- Enter Dungeon: {node.FriendlyName} [0x{node.Landcell >> 16:X4}] {reqs}");
                        }
                        else if (node.Type == LBNode.NodeType.Portal) {
                            if (prevNode.Type == LBNode.NodeType.Dungeon) {
                                pathStrs.Add($"- Run to: {node.Frame.ToLocalString()}");
                                pathStrs.Add($"- Use Portal: {node.FriendlyName} @ {node.Frame.ToLocalString()} {reqs}");
                            }
                            else {
                                pathStrs.Add($"- Use Portal: {node.FriendlyName}[{node.WeenieId}] @ {node.Frame.ToCoordinatesString(3, false)} {reqs}");
                            }
                        }
                        else {
                            var dest = node.Frame.ToCoordinatesString(3, false);
                            if (path.Count > i + 1 && path[i + 1].Type == LBNode.NodeType.Portal)
                                dest = path[i + 1].Frame.ToCoordinatesString(3, false);
                            pathStrs.Add($"- Run To: {dest} {reqs}");
                        }
                        prevNode = node;
                    }

                    Program.Log($"{String.Join("\n", pathStrs)}\n-- Cost: {distance:N2}");
                    Program.Log($"Took {sw2.ElapsedMilliseconds / 1000f:N3} seconds total to find path");
                    break;

                case Options.AllDumpOptions allDumpOptions:
                    var eordumper = new DatDumper(allDumpOptions.EORDatDirectory, allDumpOptions.OutputDirectory, "eor");
                    eordumper.Dump();
                    
                    var classicdumper = new DatDumper(allDumpOptions.ClassicDatDirectory, allDumpOptions.OutputDirectory, "classic");
                    classicdumper.Dump();

                    break;
            }

            sw.Stop();
            Program.Log($"Took {sw.ElapsedMilliseconds / 1000f:N3} seconds total to dump data");
        }

        public static void Log(string v, bool newLine=true) {
            if (newLine)
                Console.WriteLine(v);
            else
                Console.Write(v);
        }

        private static void ShowUsage() {
            Console.WriteLine("Processes data from emulator content into a format useable by UtilityBelt");
            Console.WriteLine("");
            Console.WriteLine("Example Usage:");
            Console.WriteLine("# TODO");
        }
    }
}
