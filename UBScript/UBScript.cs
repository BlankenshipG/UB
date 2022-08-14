using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace UBScript {
    public class UBScript : IDisposable {
        public enum State {
            Running,
            Paused
        }

        public string Name { get; }
        public string Directory { get; }
        public ScriptContext Context { get; }
        public Script _MoonScript;
        public State CurrentState { get; private set; }

        public UBScript(string name, string directory, ScriptContext context) {
            Name = name;
            Directory = directory;
            Context = context;

            _MoonScript = new Script(CoreModules.Preset_SoftSandbox | CoreModules.Debug);

            _MoonScript.Options.DebugPrint = (s) => Context.GameInterface.LogText(s);
            _MoonScript.Options.UseLuaErrorLocations = true;

            foreach (var kv in Context.Globals) {
                _MoonScript.Globals.Set(kv.Key, kv.Value);
            }

            _MoonScript.Options.DebugPrint("testing debug print");

            _MoonScript.DoString("return 1;");
            CurrentState = State.Running;

            LoadDirectoryScripts();
        }

        private void LoadDirectoryScripts() {
            if (Name.Equals("Global"))
                return;

            var indexScript = "index.lua";
            // todo: support for projectinfo.json that allows for customized start script?
            var scriptPath = Path.Combine(Directory, indexScript);

            if (File.Exists(scriptPath)) {
                RunFile(scriptPath);
            }
            else {
                Context.GameInterface.LogText($"Could not find script: {scriptPath}");
            }
        }

        public void Pause() {
            CurrentState = State.Paused;
        }

        public void UnPause() {
            CurrentState = State.Running;
        }

        public object RunFile(string filename) {
            DynValue result = null;
            try {
                var scriptPath = Path.Combine(Directory, filename);
                //Context.GameInterface.LogText($"Running script file {scriptPath}");
                result = _MoonScript.DoFile(scriptPath);
            }
            catch (ScriptRuntimeException ex) {
                Context.GameInterface.LogText($"An error occured! {ex.DecoratedMessage}");
            }
            catch (Exception ex) {
                Context.GameInterface.LogText($"Error running script:");
                Context.GameInterface.LogText(ex.ToString());
            }

            return FixResult(result);
        }

        public object RunText(string scriptCode) {
            DynValue result = null;
            try {
                //Context.GameInterface.LogText($"Running script string: {scriptCode}");
                result = _MoonScript.DoString(scriptCode);
            }
            catch (ScriptRuntimeException ex) {
                Context.GameInterface.LogText($"An error occured! {ex.DecoratedMessage}");
            }
            catch (Exception ex) {
                Context.GameInterface.LogText($"Error running script:");
                Context.GameInterface.LogText(ex.ToString());
            }

            return FixResult(result);
        }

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

        public void Dispose() {
            Context.GameInterface.Dispose();
        }
    }
}
