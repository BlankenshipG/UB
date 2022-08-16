using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using UtilityBelt;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Settings;
using UBLoader.Lib.Settings;

namespace UBDocsGen {
    #region UB Attribute data
    class SettingInfo {
        public string Name { get; }
        public object DefaultValue { get; }
        public string Summary { get; }

        public SettingInfo(string name, object defaultValue, string summary) {
            Name = name;
            DefaultValue = defaultValue;
            Summary = summary;
        }
    }
    class CommandInfo {
        public string Verb { get; }
        public string ArgsPattern { get; }
        public string Summary { get; }
        public string Usage { get; }
        public Dictionary<string, string> Examples { get; }

        public CommandInfo(string verb, string argsPattern, string summary, string usage, Dictionary<string, string> examples) {
            Verb = verb;
            ArgsPattern = argsPattern;
            Summary = summary;
            Usage = usage;
            Examples = examples;
        }
    }

    class ExpressionParameterInfo {
        public string Name { get; }
        public Type Type { get; }
        public string Description { get; }
        public object DefaultValue { get; }

        public string FriendlyType {
            get {
                return UtilityBelt.Lib.Expressions.ExpressionVisitor.GetFriendlyType(Type);
            }
        }

        public ExpressionParameterInfo(string name, Type type, string description, object defaultValue) {
            Name = name;
            Type = type;
            Description = description;
            DefaultValue = defaultValue;
        }
    }

    class ExpressionReturnInfo {
        public Type Type { get; }
        public string Description { get; }
        public string FriendlyType {
            get {
                return UtilityBelt.Lib.Expressions.ExpressionVisitor.GetFriendlyType(Type);
            }
        }

        public ExpressionReturnInfo(Type type, string description) {
            Type = type;
            Description = description;
        }
    }

    class ExpressionInfo {
        public string MethodName { get; }
        public List<ExpressionParameterInfo> Parameters { get; }
        public string Summary { get; }
        public Dictionary<string, string> Examples { get; }
        public ExpressionReturnInfo ReturnInfo { get; }

        public ExpressionInfo(string methodName, string summary, List<ExpressionParameterInfo> parameters, Dictionary<string, string> examples, ExpressionReturnInfo returnInfo) {
            MethodName = methodName;
            Parameters = parameters;
            Summary = summary;
            Examples = examples;
            ReturnInfo = returnInfo;
        }
    }

    class ToolInfo {
        public string Name { get; }
        public string Summary { get; }
        public string Description { get; }
        public List<CommandInfo> Commands { get; }
        public List<SettingInfo> Settings { get; }
        public List<ExpressionInfo> ExpressionMethods { get; }

        public ToolInfo(string name, string summary, string description, List<CommandInfo> commands, List<SettingInfo> settings, List<ExpressionInfo> expressions) {
            Name = name;
            Summary = summary;
            Description = description;
            Commands = commands;
            Settings = settings;
            ExpressionMethods = expressions;
            Console.WriteLine($"Added tool {Name} with {Commands.Count} commands, {ExpressionMethods.Count} expression methods, and {Settings.Count} settings.");
        }
    }
    #endregion

    class Program {
        static Dictionary<string, ToolInfo> AvailableTools = new Dictionary<string, ToolInfo>();
        static string RepoURL = "https://gitlab.com/utilitybelt/utilitybelt.gitlab.io";
        static string StagingURL = "https://ubstaging.surge.sh/";

        public static string BuildBranch { get; private set; }
        public static string AssemblyPath { get; private set; }
        public static string ProjectRoot { get; private set; }
        public static string DocFXRoot { get; private set; }
        public static UtilityBeltPlugin UB { get; private set; }
        public static UBLoader.FilterCore Loader { get; private set; }
        public static List<SettingInfo> GlobalSettingInfos { get; private set; }

        public class Route {
            public Route Parent { get; set; } = null;
            public string Name { get; set; } = "";
            public string MarkDown { get; set; } = "";
            public string Path {
                get {
                    if (!string.IsNullOrEmpty(CustomPath))
                        return CustomPath;
                    if (Children.Count > 0) {
                        return EncodePath(Name);
                    }
                    else {
                        return $"{EncodePath(Name)}.md";
                    }
                }
            }

            public string File { get; set; } = "";
            public List<Route> Children { get; } = new List<Route>();
            public bool WriteMarkdown { get; internal set; } = true;
            public string CustomPath { get; internal set; }

            public void AddChild(Route route) {
                route.Parent = this;
                Children.Add(route);
            }

            public string GetFullPath() {
                var current = this;
                var parts = new List<string>();
                while (current != null) {
                    parts.Insert(0, current.Path);
                    current = current.Parent;
                }

                return $"{string.Join("/", parts.ToArray())}";
            }

            public string GetMarkdownContent() {
                if (!string.IsNullOrEmpty(File) && System.IO.File.Exists(File)) {
                    return System.IO.File.ReadAllText(File);
                }

                return MarkDown;
            }

            public static string EncodePath(string name) {
                return name.ToLower().Replace(" ", "-");
            }
        }

        public static List<Route> DocRoutes = new List<Route>();
        public static List<Route> ReleaseRoutes = new List<Route>();

        static void Main(string[] args) {
            try {
                BuildBranch = args[0];
                if (string.IsNullOrEmpty(BuildBranch)) {
                    throw new Exception($"BuildBranch invalid: {BuildBranch}");
                }
                AssemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                ProjectRoot = Path.GetFullPath(Path.Combine(Path.GetFullPath(AssemblyPath), ".."));
                DocFXRoot = Path.Combine(ProjectRoot, "docs");
                Console.WriteLine($"Project Root: {ProjectRoot}");
                Init();
            }
            catch (Exception ex) {
                LogException(ex);
                Environment.Exit(1);
            }
        }

        private static void Init() {
            docsDir = Path.Combine(DocFXRoot, "docs");
            if (Directory.Exists(docsDir))
                Directory.Delete(docsDir, true);
            Directory.CreateDirectory(docsDir);
            if (Directory.Exists(Path.Combine(ProjectRoot, "public")))
                Directory.Delete(Path.Combine(ProjectRoot, "public"), true);
            Directory.CreateDirectory(Path.Combine(ProjectRoot, "public"));

            Loader = new UBLoader.FilterCore();
            UBLoader.FilterCore.Settings = new Settings(Loader, "");
            UB = new UtilityBeltPlugin();
            UB.Settings = new Settings(UB, "");
            UB.LoadTools();

            InitToolInfo(UB);
            GlobalSettingInfos = GetSettings(Loader, "Global");

            Console.WriteLine($"Global Settings: {GlobalSettingInfos.Count}");

            DocRoutes.Add(new Route() { Name = "Overview", File = Path.Combine(Path.Combine(Path.Combine(DocFXRoot, "content"), "docs"), "overview.md") });
            DocRoutes.Add(new Route() { Name = "Config Files", File = Path.Combine(Path.Combine(Path.Combine(DocFXRoot, "content"), "docs"), "config-files.md") });


            GenerateIndexPage(Path.Combine(DocFXRoot, "index.md"));
            GenerateToolSummaries(Path.Combine(DocFXRoot, "docs/tools/index.md"));
            GenerateToolPages(Path.Combine(DocFXRoot, "docs/tools/"));
            GenerateCommandLinePage(Path.Combine(DocFXRoot, "docs/command-line.md"));
            GenerateExpressionsPage(Path.Combine(DocFXRoot, "docs/expressions.md"));
            GenerateSettingsPage(Path.Combine(DocFXRoot, "docs/settings.md"));
            GenerateReleases(Path.Combine(DocFXRoot, "releases/"), Path.Combine(DocFXRoot, "content/partials/"));

            DocRoutes.Add(new Route() { Name = "Scripts", File = Path.Combine(Path.Combine(Path.Combine(Path.Combine(DocFXRoot, "content"), "docs"), "scripts"), "index.md") });
            DocRoutes.Add(new Route() { Name = "Reporting Bugs", File = Path.Combine(Path.Combine(Path.Combine(DocFXRoot, "content"), "docs"), "reporting-bugs.md") });

            GenerateDocs(DocRoutes);
        }

        private static void GenerateDocs(List<Route> routes) {
            var stringBuilder = new StringBuilder();
            foreach (var route in routes) {
                WriteRouteFiles(stringBuilder, route, 0);
            }

            WriteTOC(Path.Combine(docsDir, "toc.yml"), routes);
        }

        private static void WriteTOC(string v, List<Route> routes) {
            Console.WriteLine($"Generating TOC: {v}");
            var stringBuilder = new StringBuilder();
            foreach (var route in routes) {
                WriteRouteTOC(stringBuilder, route, 0);
            }

            File.WriteAllText(v, stringBuilder.ToString());
        }

        private static void WriteRouteTOC(StringBuilder stringbuilder, Route route, int depth) {
            var pad = new string(' ', depth * 2);
            stringbuilder.AppendLine($"{pad}- name: {route.Name}");

            var path = Path.Combine(DocFXRoot, Path.Combine("docs", route.GetFullPath()));

            if (route.Children.Count > 0) {
                stringbuilder.AppendLine($"{pad}  href: {route.GetFullPath()}/index.md");
                stringbuilder.AppendLine($"{pad}  homepage: {route.Path}/index.md");
                stringbuilder.AppendLine($"{pad}  items:");
                foreach (var child in route.Children) {
                    WriteRouteTOC(stringbuilder, child, depth + 1);
                }
            }
            else {
                stringbuilder.AppendLine($"{pad}  href: {route.GetFullPath()}");
            }
        }

        private static void WriteRouteFiles(StringBuilder stringbuilder, Route route, int depth) { 
            var path = Path.Combine(DocFXRoot, Path.Combine("docs", route.GetFullPath()));

            if (route.Children.Count > 0) {
                Directory.CreateDirectory(path);
                foreach (var child in route.Children) {
                    WriteRouteFiles(stringbuilder, child, depth + 1);
                }

                if (route.WriteMarkdown)
                    File.WriteAllText(Path.Combine(path, "index.md"), route.GetMarkdownContent());
            }
            else {
                if (route.WriteMarkdown)
                    File.WriteAllText(path, route.GetMarkdownContent());
            }
        }

        private static void MakeFooter() {
            var productVersion = FileVersionInfo.GetVersionInfo(Path.Combine(AssemblyPath, "UtilityBelt.dll")).ProductVersion;
            //0.1.7.bin-cleanup.3bcea54 (2020-11-25 00:13:21)
            var versionRe = new Regex(@"(?<version>\d+\.\d+\.\d+)\.(?<branch>[^\.]+)\.(?<commit>\S+) (?<releaseDate>.*)");
            var matches = versionRe.Match(productVersion);

            StringWriter stringWriter = new StringWriter();
            using (HtmlTextWriter writer = new HtmlTextWriter(stringWriter)) {
                writer.Write(matches.Groups["version"].Value);

                writer.Write(".");

                writer.AddAttribute(HtmlTextWriterAttribute.Href, $"{RepoURL}/-/tree/{matches.Groups["branch"].Value}");
                writer.RenderBeginTag(HtmlTextWriterTag.A); // Begin a
                writer.Write(matches.Groups["branch"].Value);
                writer.RenderEndTag(); // End a

                writer.Write(".");

                writer.AddAttribute(HtmlTextWriterAttribute.Href, $"{RepoURL}/-/commit/{matches.Groups["commit"].Value}");
                writer.RenderBeginTag(HtmlTextWriterTag.A); // Begin a
                writer.Write(matches.Groups["commit"].Value);
                writer.RenderEndTag(); // End a

                writer.Write($" {matches.Groups["releaseDate"].Value}");
            }

            File.WriteAllText(Path.Combine(ProjectRoot, "Site/layouts/partials/footer_custom.html"), stringWriter.ToString());
        }

        private static void InitToolInfo(UtilityBelt.UtilityBeltPlugin UB) {
            var toolProps = UB.GetToolInfos();

            foreach (var toolProp in toolProps) {
                var nameAttrs = toolProp.FieldType.GetCustomAttributes(typeof(NameAttribute), true);

                if (nameAttrs.Length == 1) {
                    try {
                        var name = ((NameAttribute)nameAttrs[0]).Name;
                        var summary = GetSummary(toolProp);
                        var description = GetFullDescription(toolProp);
                        var commands = GetCommands(toolProp);
                        var settings = GetSettings(toolProp.GetValue(UB), toolProp.Name);
                        var expressions = GetExpressions(toolProp);

                        commands.Sort((a, b) => a.Verb.CompareTo(b.Verb));
                        settings.Sort((a, b) => a.Name.CompareTo(b.Name));
                        expressions.Sort((a, b) => a.MethodName.CompareTo(b.MethodName));


                        var info = new ToolInfo(name, summary, description, commands, settings, expressions);

                        AvailableTools.Add(name, info);
                    }
                    catch (Exception ex) {
                        LogException(ex);
                    }
                }
            }
        }

        #region Attribute getters
        private static string GetSummary(FieldInfo prop) {
            var summary = "";
            var attrs = prop.FieldType.GetCustomAttributes(typeof(SummaryAttribute), true);

            if (attrs.Length == 1) {
                summary = ((SummaryAttribute)attrs[0]).Summary;
            }

            return summary;
        }

        private static string GetSummary(MethodInfo methodInfo) {
            var summary = "";
            var attrs = methodInfo.GetCustomAttributes(typeof(SummaryAttribute), true);

            if (attrs.Length == 1) {
                summary = ((SummaryAttribute)attrs[0]).Summary;
            }

            return summary;
        }

        private static string GetUsage(MethodInfo methodInfo) {
            var usage = "";
            var attrs = methodInfo.GetCustomAttributes(typeof(UsageAttribute), true);

            if (attrs.Length == 1) {
                usage = ((UsageAttribute)attrs[0]).Usage;
            }

            return usage;
        }

        private static ExpressionReturnInfo GetReturnInfo(MethodInfo methodInfo) {
            var attrs = methodInfo.GetCustomAttributes(typeof(ExpressionReturnAttribute), true);

            if (attrs.Length == 1) {
                return new ExpressionReturnInfo(((ExpressionReturnAttribute)attrs[0]).Type, ((ExpressionReturnAttribute)attrs[0]).Description);
            }

            return null;
        }

        private static Dictionary<string, string> GetExamples(MethodInfo methodInfo) {
            var examples = new Dictionary<string, string>();
            var attrs = methodInfo.GetCustomAttributes(typeof(ExampleAttribute), true);

            foreach (var attr in attrs) {
                examples.Add(((ExampleAttribute)attr).Command, ((ExampleAttribute)attr).Description);
            }

            return examples;
        }

        private static List<ExpressionParameterInfo> GetParameters(MethodInfo methodInfo) {
            var parameters = new List<ExpressionParameterInfo>();
            var attrs = methodInfo.GetCustomAttributes(typeof(ExpressionParameterAttribute), true);

            foreach (var attr in attrs) {
                var name = ((ExpressionParameterAttribute)attr).Name;
                var type = ((ExpressionParameterAttribute)attr).Type;
                var description = ((ExpressionParameterAttribute)attr).Description;
                var defaultValue = ((ExpressionParameterAttribute)attr).DefaultValue;
                parameters.Add(new ExpressionParameterInfo(name, type, description, defaultValue));
            }

            return parameters;
        }

        private static string GetFullDescription(FieldInfo toolProp) {
            var description = "";
            var attrs = toolProp.FieldType.GetCustomAttributes(typeof(FullDescriptionAttribute), true);

            if (attrs.Length == 1) {
                description = ((FullDescriptionAttribute)attrs[0]).Description;
            }

            return description;
        }
        #endregion

        #region Tool Reflectors
        private static List<CommandInfo> GetCommands(FieldInfo toolProp) {
            var commandInfos = new List<CommandInfo>();

            foreach (var method in toolProp.FieldType.GetMethods()) {
                var commandPatternAttrs = method.GetCustomAttributes(typeof(CommandPatternAttribute), true);

                foreach (var attr in commandPatternAttrs) {
                    var verb = ((CommandPatternAttribute)attr).Verb;
                    var argsPattern = ((CommandPatternAttribute)attr).ArgumentsPattern;
                    var summary = GetSummary(method);
                    var usage = GetUsage(method);
                    var examples = GetExamples(method);

                    var commandInfo = new CommandInfo(verb, argsPattern, summary, usage, examples);

                    commandInfos.Add(commandInfo);
                }
            }

            return commandInfos;
        }

        private static List<SettingInfo> GetSettings(object parent, string history="") {
            var settings = new List<SettingInfo>();
            if (parent == null) {
                Console.WriteLine($"parent null: {history}");
                return settings;
            }

            if (parent.GetType() == typeof(UBLoader.FilterCore)) {
                parent = parent.GetType().GetField("Global").GetValue(parent);
            }

            var children = parent.GetType().GetFields(Settings.BindingFlags);
            if (children != null && children.Length > 0) {
                var childrenSettings = children.ToList().Where(f => typeof(ISetting).IsAssignableFrom(f.FieldType));
                foreach (var field in childrenSettings) {
                    var settingInfo = RegisterSetting(field, parent, history);
                    if (settingInfo != null) {
                        settings.Add(settingInfo);
                    }
                }
            }
            return settings;
        }

        private static SettingInfo RegisterSetting(FieldInfo settingField, object parent, string history="") {
            var summaryAttrs = settingField.GetCustomAttributes(typeof(SummaryAttribute), true);
            var summary = "";
            var setting = ((ISetting)settingField.GetValue(parent));
            var defaultValue = setting.GetDefaultValue();
            var name = string.IsNullOrEmpty(history) ? settingField.Name : $"{history}.{settingField.Name}";

            // these default paths get set to the environment variable on the build machine... so we need to override
            if (name == "Global.PluginStorageDirectory") {
                defaultValue = @"`[Environment.SpecialFolder.Personal]`\Decal Plugins\UtilityBelt";
            }
            else if (name == "Global.DatabaseFile") {
                defaultValue = @"`[Environment.SpecialFolder.Personal]`\Decal Plugins\UtilityBelt\utilitybelt.db";
            }

            if (summaryAttrs.Length == 1 && defaultValue != null && !typeof(ISetting).IsAssignableFrom(defaultValue.GetType())) {
                summary = ((SummaryAttribute)summaryAttrs[0]).Summary;

                var settingInfo = new SettingInfo(name, defaultValue, summary);
                return settingInfo;
            }
            return null;
        }

        private static List<ExpressionInfo> GetExpressions(FieldInfo toolProp) {
            var expresionInfos = new List<ExpressionInfo>();

            foreach (var method in toolProp.FieldType.GetMethods()) {
                var expressionMethodAttrs = method.GetCustomAttributes(typeof(ExpressionMethodAttribute), true);

                foreach (var attr in expressionMethodAttrs) {
                    var name = ((ExpressionMethodAttribute)attr).Name;
                    var parameters = GetParameters(method);
                    var summary = GetSummary(method);
                    var usage = GetUsage(method);
                    var examples = GetExamples(method);
                    var returnInfo = GetReturnInfo(method);

                    var expressionInfo = new ExpressionInfo(name, summary, parameters, examples, returnInfo);
                    expresionInfos.Add(expressionInfo);
                }
            }

            return expresionInfos;
        }
        #endregion

        #region Template Generators
        private static void GenerateIndexPage(string v) {
            Directory.CreateDirectory(Path.GetDirectoryName(v));
            StringBuilder stringWriter = new StringBuilder();
            var templateContents = File.ReadAllText(Path.Combine(DocFXRoot, "content/index.md"));

            stringWriter.AppendLine("| Tool | Description |");
            stringWriter.AppendLine("|------|-------------|");
            foreach (var kp in AvailableTools) {
                // skip tools without a summary defined
                if (string.IsNullOrEmpty(kp.Value.Summary)) continue;

                stringWriter.AppendLine($"| **[{kp.Key}](/docs/tools/{Route.EncodePath(kp.Key)}.html)** | {kp.Value.Summary} |");
            }
            stringWriter.AppendLine("");
            File.WriteAllText(v, templateContents.Replace("{{tool_summaries}}", stringWriter.ToString()));
        }

        private static void GenerateToolSummaries(string v) {
            Directory.CreateDirectory(Path.GetDirectoryName(v));
            StringBuilder stringWriter = new StringBuilder();
            stringWriter.AppendLine(File.ReadAllText(Path.Combine(DocFXRoot, "content/docs/tools/index.md")));

            foreach (var kp in AvailableTools) {
                // skip tools without a summary defined
                if (string.IsNullOrEmpty(kp.Value.Summary)) continue;

                stringWriter.AppendLine($"### [{kp.Key}](/docs/tools/{Route.EncodePath(kp.Key)}.html)");
                stringWriter.AppendLine("");
                stringWriter.AppendLine(kp.Value.Summary);
                stringWriter.AppendLine("");
            }
            File.WriteAllText(v, stringWriter.ToString());
        }

        private static Regex changelogTitleRe = new Regex(@"^## (?<version>\d+\.\d+\.\d+) ?\(?(?<releaseDate>[^)]+)\)? ?(?<downloadMarkdown>\[(?<downloadText>[^]]+)\])?(\((?<downloadLink>[^\)]+)\))?");
        private static string docsDir;

        private static void GenerateReleases(string releasePagesPath, string partialsPath) {
            if (Directory.Exists(releasePagesPath))
                Directory.Delete(releasePagesPath, true);
            Directory.CreateDirectory(releasePagesPath);
            var changelog = File.ReadAllLines(Path.Combine(ProjectRoot, "./Changelog.md"));

            var latestRelease = new Route() {
                Name = "Latest Release",
                CustomPath = "index.md"
            };
            ReleaseRoutes.Add(latestRelease);
            var oldReleases = new Route() {
                Name = "Old Releases"
            };
            ReleaseRoutes.Add(oldReleases);

            var stringWriter = new StringWriter();
            var title = "";
            var releaseDate = "";
            var downloadLink = "";
            var installerPath = "";
            bool didWriteLatest = false;

            var releaseIndexContent = new StringWriter();

            var i = 23;
            foreach (var line in changelog) {
                if (changelogTitleRe.IsMatch(line)) {
                    var match = changelogTitleRe.Match(line);
                    if (stringWriter.ToString().Length > 0) {
                        var path = Path.Combine(releasePagesPath, $"{title}.md");
                        stringWriter.WriteLine($"<div class='download-installer'><a href='{installerPath}' class='btn btn-success btn-lg get-started-btn'>Download UtilityBelt {title} Installer</a></div>");

                        Console.WriteLine($"Writing Release: {title} to {path}");
                       // File.WriteAllText(path, stringWriter.ToString());

                        if (didWriteLatest) {
                            releaseIndexContent.WriteLine(stringWriter.ToString());
                        }
                        else {
                            didWriteLatest = true;
                            latestRelease.File = path;
                            latestRelease.Name = $"Latest Release ({title})";
                            File.WriteAllText(Path.Combine(releasePagesPath, $"index.md"), $"## Latest Release\n\n{stringWriter}");
                        }

                        if (releaseDate != match.Groups["releaseDate"].Value) i = 23;

                        i--;

                        // how do you clear a stringwriter?
                        stringWriter = new StringWriter();
                        title = "";
                        releaseDate = "";
                    }

                    releaseDate = match.Groups["releaseDate"].Value;
                    downloadLink = match.Groups["downloadLink"].Value;
                    title = $"v{match.Groups["version"].Value}";


                    if (releaseDate == "TBD") {
                        // we want this to throw an exception if it fails, so the build will fail
                        var productVersion = FileVersionInfo.GetVersionInfo(Path.Combine(AssemblyPath, "UtilityBelt.dll")).ProductVersion;
                        //0.1.7.bin-cleanup.3bcea54 (2020-11-25 00:13:21)
                        var versionRe = new Regex(@"(?<version>\d+\.\d+\.\d+)\.(?<branch>[^\.]+)\.(?<commit>\S+) (?<releaseDate>.*)");
                        var matches = versionRe.Match(productVersion);
                        var installerName = $"UtilityBeltInstaller-{ matches.Groups["version"].Value}.exe";
                        var newInstallerName = $"UtilityBeltInstaller-{ matches.Groups["version"].Value}-{BuildBranch}.exe";
                        var expectedInstallerPath = Path.Combine(ProjectRoot, $"bin/{installerName}");

                        if (!File.Exists(expectedInstallerPath)) {
                            throw new Exception($"Could not find installer: {expectedInstallerPath}");
                        }
                        installerPath = $"{StagingURL}{BuildBranch}/installers/{newInstallerName}";
                        Directory.CreateDirectory(Path.Combine(DocFXRoot, $"installers"));
                        var p = Path.Combine(DocFXRoot, $"installers\\{newInstallerName}");
                        if (File.Exists(p))
                            File.Delete(p);
                        File.Copy(expectedInstallerPath, p);
                        releaseDate = DateTime.Now.ToString("yyyy-MM-dd");
                    }
                    else {
                        // todo: read from changelog header
                        installerPath = match.Groups["downloadLink"].Value;
                    }

                    // TZ is for hacky ordering of releases on the same day, since thats all we track...
                    //WritePageHeader(stringWriter, title, $"{releaseDate}T00:00:{i:D2}Z", "");

                    stringWriter.WriteLine($"### {title}");
                    stringWriter.WriteLine($"");
                }
                else {
                    if (line.StartsWith("- ")) {
                        stringWriter.WriteLine("* " + line.Substring(2));
                    }
                    else {
                        stringWriter.WriteLine(line);
                    }
                }

                stringWriter.Flush();
            }


            var fp = Path.Combine(Path.Combine(DocFXRoot, "releases"), "old-releases.md");
            File.WriteAllText(fp, $"## Old Releases\n\n{releaseIndexContent.ToString()}");
            oldReleases.File = fp;

            WriteTOC(Path.Combine(Path.Combine(DocFXRoot, "releases"), "toc.yml"), ReleaseRoutes);
        }

        private static void GenerateToolPages(string toolDocsPath) {
            Directory.CreateDirectory(toolDocsPath);
            var toolsRoute = new Route() { Name = "Tools", WriteMarkdown = false };
            DocRoutes.Add(toolsRoute);
            foreach (var kp in AvailableTools) {
                if (string.IsNullOrEmpty(kp.Value.Summary)) continue;

                var outFile = Path.Combine(toolDocsPath, kp.Key.ToLower() + ".md");
                var stringWriter = new StringWriter();

                //WritePageHeader(stringWriter, kp.Key, "", "tool: true");
                WriteToolPage(stringWriter, kp);

                toolsRoute.AddChild(new Route() {
                    Name = kp.Value.Name,
                    MarkDown = stringWriter.ToString()
                });
            }
        }

        private static void GenerateSettingsPage(string v) {
            var stringWriter = new StringWriter();
            stringWriter.WriteLine(File.ReadAllText(Path.Combine(DocFXRoot, "content/docs/settings.md")));

            stringWriter.WriteLine("");
            stringWriter.WriteLine("### Setting Commands");
            stringWriter.WriteLine("");

            WriteCommand(stringWriter, AvailableTools["Plugin"].Commands.Find(t => t.Verb == "opt"));

            stringWriter.WriteLine("");
            stringWriter.WriteLine("### Global Settings");
            stringWriter.WriteLine("");

            GlobalSettingInfos.Sort((a, b) => a.Name.CompareTo(b.Name));
            foreach (var setting in GlobalSettingInfos) {
                WriteSetting(stringWriter, setting);
            }

            stringWriter.WriteLine("");
            stringWriter.WriteLine("### Character Settings");
            stringWriter.WriteLine("");

            var settings = new List<SettingInfo>();
            foreach (var tool in AvailableTools) {
                foreach (var setting in tool.Value.Settings) {
                    settings.Add(setting);
                }
            }

            settings.Sort((a, b) => a.Name.CompareTo(b.Name));
            foreach (var setting in settings) {
                WriteSetting(stringWriter, setting);
            }

            File.WriteAllText(v, stringWriter.ToString());
            DocRoutes.Add(new Route() { Name = "Settings", File = v });
        }

        private static void GenerateCommandLinePage(string v) {
            var stringWriter = new StringWriter();
            stringWriter.WriteLine(File.ReadAllText(Path.Combine(DocFXRoot, "content/docs/command-line.md")));

            var commands = new List<CommandInfo>();
            foreach (var tool in AvailableTools) {
                foreach (var command in tool.Value.Commands) {
                    commands.Add(command);
                }
            }

            commands.Sort((a, b) => a.Verb.CompareTo(b.Verb));
            foreach (var command in commands) {
                WriteCommand(stringWriter, command);
            }

            File.WriteAllText(v, stringWriter.ToString());
            DocRoutes.Add(new Route() { Name = "Command Line", File = v });
        }

        private static void GenerateExpressionsPage(string v) {
            var stringWriter = new StringWriter();
            stringWriter.WriteLine(File.ReadAllText(Path.Combine(DocFXRoot, "content/docs/expressions.md")));
            var methods = new List<ExpressionInfo>();
            foreach (var tool in AvailableTools) {
                foreach (var method in tool.Value.ExpressionMethods) {
                    methods.Add(method);
                }
            }

            methods.Sort((a, b) => a.MethodName.CompareTo(b.MethodName));
            foreach (var method in methods) {
                WriteExpressionMethod(stringWriter, method);
            }
            File.WriteAllText(v, stringWriter.ToString());
            DocRoutes.Add(new Route() { Name = "Expressions", File = v });
        }
        #endregion

        #region Template Writers
        private static void WriteSetting(StringWriter stringWriter, SettingInfo setting) {
            var type = setting.DefaultValue.GetType().ToString().Replace("System.", "");
            var defaultValue = setting.DefaultValue.ToString();

            if (typeof(IList).IsAssignableFrom(setting.DefaultValue.GetType())) {
                type = "List";
                defaultValue = ((IList)setting.DefaultValue).Count == 0 ? "Empty List" : "";
                foreach (var item in ((IList)setting.DefaultValue)) {
                    defaultValue += $"{item}, ";
                }
            }

            stringWriter.WriteLine($"#### {setting.Name}");
            stringWriter.WriteLine("> " + setting.Summary + "<br />");
            stringWriter.WriteLine("> **Type:** <span style=\"color:black\">" + type + "</span><br />");
            stringWriter.WriteLine("> **Default Value:** <span style=\"color:black\">" + defaultValue + "</span>");

            stringWriter.WriteLine("");
        }

        private static void WriteCommand(StringWriter stringWriter, CommandInfo command) {
            stringWriter.WriteLine($"#### {HttpUtility.HtmlEncode(command.Verb)}");
            stringWriter.WriteLine($"##### **{HttpUtility.HtmlEncode(command.Usage)}**");
            stringWriter.WriteLine("> ");
            stringWriter.WriteLine("> " + command.Summary);

            if (command.Examples.Count > 0) {
                stringWriter.WriteLine("> ");
                stringWriter.WriteLine("> **Examples:**<br />");
                stringWriter.WriteLine("> ");

                foreach (var example in command.Examples) {
                    stringWriter.WriteLine($">* &nbsp;```{example.Key}``` - {example.Value}");
                }
                stringWriter.WriteLine("> ");
            }

            stringWriter.WriteLine("");
        }

        private static void WriteExpressionMethod(StringWriter stringWriter, ExpressionInfo method) {
            var parameters = new List<string>();
            foreach (var p in method.Parameters) {
                parameters.Add($"{p.FriendlyType} {p.Name}{(p.DefaultValue != null ? $"={p.DefaultValue}" : "")}");
            }

            stringWriter.WriteLine($"#### {HttpUtility.HtmlEncode(method.MethodName)}");
            var ps = string.Join(", ", method.Parameters.Select(p => $"{p.FriendlyType} {p.Name}").ToArray());
            stringWriter.WriteLine($"> ##### **{HttpUtility.HtmlEncode(method.MethodName)}[{ps}]**");
            stringWriter.WriteLine("> ");
            stringWriter.WriteLine("> " + method.Summary);
            stringWriter.WriteLine("> ");

            if (method.Parameters.Count > 0) {
                stringWriter.WriteLine("> **Parameters:**<br />");
                stringWriter.WriteLine("> ");
                stringWriter.WriteLine("> | \\# | Name | Type | Description | Default |");
                stringWriter.WriteLine("> |-----|------|------|-------------|---------|");

                var i = 0;
                foreach (var p in method.Parameters) {
                    stringWriter.WriteLine($"> | \\#{i++} | {p.Name} | {p.FriendlyType} | {p.Description} | {(p.DefaultValue != null ? $"(Default: {p.DefaultValue})" : "")} |");
                }
                stringWriter.WriteLine("> ");
            }

            stringWriter.WriteLine($"> **Returns:** {method.ReturnInfo.FriendlyType} - {method.ReturnInfo.Description}");
            stringWriter.WriteLine("> ");

            if (method.Examples.Count > 0) {
                stringWriter.WriteLine("> ");
                stringWriter.WriteLine("> **Examples:**<br />");
                stringWriter.WriteLine("> ");
                stringWriter.WriteLine("> | Code | Description |");
                stringWriter.WriteLine("> |------|-------------|");

                foreach (var example in method.Examples) {
                    stringWriter.WriteLine($"> | ```{example.Key}``` | {example.Value} |");
                }
            }

            stringWriter.WriteLine("");
        }

        private static void WritePageHeader(StringWriter stringWriter, string title, string date, string extra) {
            stringWriter.WriteLine("---");
            stringWriter.WriteLine($"title: {title}");
            if (!string.IsNullOrEmpty(date)) {
                stringWriter.WriteLine($"date: {date}");
            }
            if (!string.IsNullOrEmpty(extra)) {
                stringWriter.WriteLine(extra);
            }
            stringWriter.WriteLine("---");
        }

        private static void WriteToolPage(StringWriter stringWriter, KeyValuePair<string, ToolInfo> kp) {
            stringWriter.WriteLine($"## {kp.Value.Name}");
            stringWriter.WriteLine("");

            stringWriter.WriteLine("### Overview");
            stringWriter.WriteLine(kp.Value.Description);
            stringWriter.WriteLine("");
            stringWriter.WriteLine("");

            if (kp.Value.Commands.Count > 0) {
                stringWriter.WriteLine("### Commands");
                stringWriter.WriteLine();
                foreach (var command in kp.Value.Commands) {
                    WriteCommand(stringWriter, command);
                }
            }

            if (kp.Value.Settings.Count > 0) {
                stringWriter.WriteLine("### Settings");
                stringWriter.WriteLine();
                foreach (var setting in kp.Value.Settings) {
                    stringWriter.WriteLine($"#### {setting.Name}");
                    stringWriter.WriteLine("> **Default Value:** " + setting.DefaultValue.ToString() + "<br />");
                    stringWriter.WriteLine("> " + setting.Summary);

                    stringWriter.WriteLine("");
                }
            }

            if (kp.Value.ExpressionMethods.Count > 0) {
                stringWriter.WriteLine("### Expression Methods");
                stringWriter.WriteLine();
                foreach (var expressionMethod in kp.Value.ExpressionMethods) {
                    WriteExpressionMethod(stringWriter, expressionMethod);
                }
            }
        }
        #endregion

        public static void LogException(Exception ex) {
            try {
                Console.WriteLine("============================================================================");
                Console.WriteLine(DateTime.Now.ToString());
                Console.WriteLine("Error: " + ex.Message);
                Console.WriteLine("Source: " + ex.Source);
                Console.WriteLine("Stack: " + ex.StackTrace);
                if (ex.InnerException != null) {
                    Console.WriteLine("Inner: " + ex.InnerException.Message);
                    Console.WriteLine("Inner Stack: " + ex.InnerException.StackTrace);
                }
                Console.WriteLine("============================================================================");
                Console.WriteLine("");
            }
            catch {
            }
        }
    }
}
