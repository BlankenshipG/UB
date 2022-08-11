using System;
using System.Collections.Generic;
using System.Linq;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib;
using MoonSharp.Interpreter;
using System.Text.RegularExpressions;
using System.Text;
using System.IO;
using UtilityBelt.Lib.ScriptInterface;
using ACE.DatLoader.Entity;
using Decal.Filters;
using MoonSharp.VsCodeDebugger;

namespace UtilityBelt.Tools {
    [Name("Scripts")]
    [Summary("TODO Scripts")]
    [FullDescription(@"TODO Scripts")]
    public class Scripts : ToolBase {
        #region Config
        [Summary("Enabled")]
        public Setting<bool> Enabled = new Setting<bool>(true);
        private Script globalScript;
        private MoonSharpVsCodeDebugServer debugServer;
        #endregion // Config

        #region Commands

        #region /ub lexec
        [Summary("Run lua code")]
        [Usage("/ub lexec <script>")]
        [Example("/ub lexec 1+1", "returns 2")]
        [CommandPattern("lexec", @"^ *(?<script>.*)$")]
        public void Lexec(string command, Match args) {
            var scriptContents = args.Groups["script"].Value;

            var watch = new System.Diagnostics.Stopwatch();
            Logger.WriteToChat($"Evaluating script: \"{scriptContents}\"", Logger.LogMessageType.Expression, true, false);
            watch.Start();
            var result = RunLua(scriptContents);
            watch.Stop();
            Logger.WriteToChat($"Result: [{(result == null ? "null" : result.GetType().ToString())}] {(result == null ? "null" : result)} ({Math.Round(watch.ElapsedTicks / 10000.0, 3)}ms)", Logger.LogMessageType.Expression);
            Logger.WriteToChat($"GetPerformanceLog: {globalScript.PerformanceStats.GetPerformanceLog()}");
        }
        #endregion // /ub lexec

        #region /ub lexecf
        [Summary("Run lua code from a file")]
        [Usage("/ub lexec <file>")]
        [Example("/ub lexec file.lua", "returns 2")]
        [CommandPattern("lexecf", @"^ *(?<file>.*)$")]
        public void Lexecf(string command, Match args) {
            var filename = args.Groups["file"].Value;

            if (string.IsNullOrEmpty(filename))
                filename = "test.lua";

            var filepath = Path.Combine("h:\\lua\\", filename);

            if (!File.Exists(filepath)) {
                Logger.Error($"File does not exist: {filepath}");
            }

            var watch = new System.Diagnostics.Stopwatch();
            Logger.WriteToChat($"Evaluating script: \"{filename}\"", Logger.LogMessageType.Expression, true, false);
            watch.Start();
            var result = RunLuaFile(filename);


            watch.Stop();
            Logger.WriteToChat($"Result: [{(result == null ? "null" : result.GetType().ToString())}] {(result == null ? "null" : result)} ({Math.Round(watch.ElapsedTicks / 10000.0, 3)}ms)", Logger.LogMessageType.Expression);

            Logger.WriteToChat($"GetPerformanceLog: {globalScript.PerformanceStats.GetPerformanceLog()}");
        }
        #endregion // /ub lexec

        #endregion //Commands

        public Scripts(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();

            MoonSharp.Interpreter.Script.GlobalOptions.RethrowExceptionNested = true;
            // Create the debugger server
            debugServer = new MoonSharpVsCodeDebugServer();
            debugServer.Logger = (s) => { Logger.WriteToChat($"LuaDebugServer: {s}"); Logger.LogException($"LuaDebugServer: {s}"); };
            // Start the debugger server
            debugServer.Start();
            globalScript = MakeNewScriptInstance("test.lua");
        }

        private Script MakeNewScriptInstance(string filename) {
            var script = new Script();
            script.DoString("return 1+1;", null, filename);
            script.Options.DebugPrint = (s) => {
                s = Regex.Replace(s, @"[^\u0000-\u007F]+", string.Empty);
                s = s.Replace("\t", "  ");
                Logger.WriteToChat($"<Script:Global> {s}");
            };

            // https://marketplace.visualstudio.com/items?itemName=xanathar.moonsharp-debug

            script.DebuggerEnabled = true;
            script.Options.UseLuaErrorLocations = true;
            script.PerformanceStats.Enabled = true;

            UserData.RegistrationPolicy = MoonSharp.Interpreter.Interop.InteropRegistrationPolicy.Automatic;
            
            var scriptInterface = new ScriptInterface();
            scriptInterface.Init();
            var fs = UB.Core.Filter<FileService>();

            script.Globals["AttributeType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.AttributeType>();
            script.Globals["Augmentations"] = UserData.CreateStatic<Decal.Adapter.Wrappers.Augmentations>();
            script.Globals["BoolValueKey"] = UserData.CreateStatic<Decal.Adapter.Wrappers.BoolValueKey>();
            script.Globals["CastEventType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.CastEventType>();
            script.Globals["CharFilterAttributeType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.CharFilterAttributeType>();
            script.Globals["CharFilterIndex"] = UserData.CreateStatic<Decal.Adapter.Wrappers.CharFilterIndex>();
            script.Globals["CharFilterSkillType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.CharFilterSkillType>();
            script.Globals["CharFilterVitalType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.CharFilterVitalType>();
            script.Globals["CombatState"] = UserData.CreateStatic<Decal.Adapter.Wrappers.CombatState>();
            script.Globals["D3DShape"] = UserData.CreateStatic<Decal.Adapter.Wrappers.D3DShape>();
            script.Globals["D3DTextType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.D3DTextType>();
            script.Globals["DoubleValueKey"] = UserData.CreateStatic<Decal.Adapter.Wrappers.DoubleValueKey>();
            script.Globals["FellowshipEventType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.FellowshipEventType>();
            script.Globals["FontWeight"] = UserData.CreateStatic<Decal.Adapter.Wrappers.FontWeight>();
            script.Globals["LogoffEventType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.LogoffEventType>();
            script.Globals["LongValueKey"] = UserData.CreateStatic<Decal.Adapter.Wrappers.LongValueKey>();
            script.Globals["ObjectClass"] = UserData.CreateStatic<Decal.Adapter.Wrappers.ObjectClass>();
            script.Globals["PlayerModifyEventType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.PlayerModifyEventType>();
            script.Globals["PlayerXPEventType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.PlayerXPEventType>();
            script.Globals["PortalEventType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.PortalEventType>();
            script.Globals["SkillType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.SkillType>();
            script.Globals["StringValueKey"] = UserData.CreateStatic<Decal.Adapter.Wrappers.StringValueKey>();
            script.Globals["TrainingType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.TrainingType>();
            script.Globals["UIElementType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.UIElementType>();
            script.Globals["VitalType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.VitalType>();
            script.Globals["WorldChangeType"] = UserData.CreateStatic<Decal.Adapter.Wrappers.WorldChangeType>();
            script.Globals["WriteTextFormats"] = UserData.CreateStatic<Decal.Adapter.Wrappers.WriteTextFormats>();

            script.Globals["decal"] = UserData.Create(UB.Core);
            script.Globals["spellTable"] = UserData.Create(fs.SpellTable);
            script.Globals["decalfs"] = UserData.Create(fs);

            return script;
        }

        #region Public API
        public object RunLua(string scriptCode) {
            DynValue result = null;

            try {
                result = globalScript.DoString(scriptCode);
            }
            catch (ScriptRuntimeException ex) {
                foreach (var s in ex.CallStack) {
                    Logger.Error($"  Line {s.Location.ToLine}");
                }
                Logger.Error($"An error occured! {ex.DecoratedMessage}");
            }
            catch (Exception ex) {
                Logger.Error($"Error running script:");
                Logger.Error(ex.ToString());
            }

            return FixResult(result);
        }

        private bool didDebugAttach = false;

        public object RunLuaFile(string filename) {
            DynValue result = null;

            try {
                globalScript.DoString("onScriptExit()", globalScript.Globals, filename);
            }
            catch { }

            try {
                debugServer.Detach(globalScript);
            }
            catch { }

            globalScript = MakeNewScriptInstance(filename);

            try {
                //result = globalScript.DoString(File.ReadAllText(Path.Combine("h:\\lua\\", filename)), globalScript.Globals, "test.lua");
                result = globalScript.DoFile(Path.Combine("h:\\lua\\", filename));
                debugServer.AttachToScript(globalScript, Path.Combine("h:\\lua\\", filename));
            }
            catch (ScriptRuntimeException ex) {
                Logger.Error($"{ex.DecoratedMessage}");
            }
            catch (Exception ex) {
                Logger.Error($"Error running script:");
                Logger.Error(ex.ToString());
            }

            if (result == null) {
                return null;
            }

            return FixResult(result);
        }
        #endregion //Public API


        private object FixResult(DynValue result) {
            if (result == null) {
                return null;
            }

            switch (result.Type) {
                case DataType.Boolean:
                    return result.Boolean;
                case DataType.ClrFunction:
                    return result.Callback;
                case DataType.Function:
                    return result.Function;
                case DataType.Nil:
                    return null;
                case DataType.Number:
                    return result.Number;
                case DataType.String:
                    return result.String;
                case DataType.Table:
                    return result.Table;
                case DataType.TailCallRequest:
                    return result.TailCallData;
                case DataType.Thread:
                    return result.Coroutine;
                case DataType.Tuple:
                    return result.Tuple;
                case DataType.UserData:
                    return result.UserData;
                case DataType.Void:
                    return null;
                case DataType.YieldRequest:
                    return result.YieldRequest;
                default:
                    return null;
            }
        }
        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
            try {
                debugServer.Detach(globalScript);
            }
            catch { }
            debugServer.Dispose();
        }
    }
}
