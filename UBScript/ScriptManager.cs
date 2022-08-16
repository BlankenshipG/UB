using MoonSharp.Interpreter;
using MoonSharp.VsCodeDebugger;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UBScript.Interfaces;

// https://marketplace.visualstudio.com/items?itemName=xanathar.moonsharp-debug
namespace UBScript {
    public class ScriptManagerOptions {
        public bool StartVSCodeDebugServer { get; set;  } = false;
        public Action<string> LogAction { get; set; } = (s) => { };
        public string ScriptDirectory { get; set; } = "C:\\Games\\Decal Plugins\\UtilityBelt\\scripts\\";
    }

    public class ScriptManager<T> : IDisposable where T : GameInterface {
        public ScriptManagerOptions Options { get; }

        private Dictionary<string, UBScript> _activeScripts = new Dictionary<string, UBScript>();
        private MoonSharpVsCodeDebugServer vsCodeDebugServer = null;

        public UBScript GlobalScriptContext { get; private set; }

        public ScriptManager(ScriptManagerOptions options) {
            Options = options;

            Script.GlobalOptions.RethrowExceptionNested = true;

            if (Options.StartVSCodeDebugServer)
                StartVSCodeDebugServer();

            SetupScriptData();
            StartGlobalScriptContext();
        }

        private void SetupScriptData() {
            UserData.RegistrationPolicy = MoonSharp.Interpreter.Interop.InteropRegistrationPolicy.Default;

            // register common types
            var commonAssembly = typeof(UBCommon.MessageHandler).Assembly;
            foreach (var type in commonAssembly.GetTypes()) {
                if (type.FullName.StartsWith("UBCommon.Enums.")) {
                    UserData.RegisterType(type);
                }
                else if (type.FullName.StartsWith("UBCommon.DataTypes.")) {
                    UserData.RegisterType(type);
                }
                else if (type.FullName.StartsWith("UBCommon.MessageTypes.")) {
                    UserData.RegisterType(type);
                }
                else if (type.FullName.StartsWith("UBCommon.HandlerEventArgs.")) {
                    UserData.RegisterType(type);
                }
                else if (type.FullName.Equals("UBCommon.MessageHandler")) {
                    UserData.RegisterType(type);
                }
            }

            // register script types
            var scriptAssembly = GetType().Assembly;
            foreach (var type in scriptAssembly.GetTypes()) {
                if (type.FullName.StartsWith("UBScript.Enums.")) {
                    UserData.RegisterType(type);
                }
                else if (type.FullName.StartsWith("UBScript.Interfaces.")) {
                    UserData.RegisterType(type);
                }
            }
        }

        private ScriptContext MakeScriptContext() {
            ScriptContext context = new ScriptContext();
            context.GameInterface = (T)Activator.CreateInstance(typeof(T));

            // these globals will be available to all scripts
            context.Globals.Add("game", UserData.Create(context.GameInterface));

            // todo: cache statics, reflection is slow

            // create statics
            var assembly = GetType().Assembly;
            foreach (var type in assembly.GetTypes()) {
                if (type.FullName.StartsWith("UBScript.Enums.")) {
                    context.Globals.Add(type.Name, UserData.CreateStatic(type));
                }
            }

            var commonAssembly = typeof(UBCommon.MessageHandler).Assembly;
            foreach (var type in commonAssembly.GetTypes()) {
                if (type.FullName.StartsWith("UBCommon.Enums.")) {
                    context.Globals.Add(type.Name, UserData.CreateStatic(type));
                }
                else if (type.FullName.StartsWith("UBCommon.HandlerEventArgs.")) {
                    context.Globals.Add(type.Name, UserData.CreateStatic(type));
                }
            }

            return context;
        }

        private void StartGlobalScriptContext() {
            var context = MakeScriptContext();
            GlobalScriptContext = new UBScript("Global", "", context);
            vsCodeDebugServer?.AttachToScript(GlobalScriptContext._MoonScript, "Global");
        }

        private void StartVSCodeDebugServer() {
            vsCodeDebugServer = new MoonSharpVsCodeDebugServer();
            vsCodeDebugServer.Logger = Options.LogAction;
            
            vsCodeDebugServer.Start();
        }

        #region Public API
        public UBScript GetScript(string name) {
            if (_activeScripts.TryGetValue(name, out UBScript script)) {
                return script;
            }
            return null;
        }

        public UBScript CreateScript(string name) {
            if (name.ToLower().Equals("global")) {
                throw new Exception("Can't create a UB script named 'global', that name is reserved for internal use.");
            }

            var script = new UBScript(name, Path.Combine(Options.ScriptDirectory, name), MakeScriptContext());

            _activeScripts.Add(name, script);
            vsCodeDebugServer?.AttachToScript(script._MoonScript, name);

            return script;
        }

        public UBScript RestartScript(string name) {
            StopScript(name);
            return CreateScript(name);
        }

        public void PauseScript(string name) {
            GetScript(name)?.Pause();
        }

        public void UnPauseScript(string name) {
            GetScript(name)?.UnPause();
        }

        public void StopScript(string name) {
            var script = GetScript(name);
            if (script != null) {
                vsCodeDebugServer?.Detach(script._MoonScript);
                GetScript(name)?.Dispose();
                _activeScripts.Remove(name);
            }
        }

        public void Dispose() {
            foreach (var script in _activeScripts.Values) {
                vsCodeDebugServer?.Detach(script._MoonScript);
                script.Dispose();
            }
            _activeScripts.Clear();

            vsCodeDebugServer?.Dispose();
        }

        #endregion // Public API
    }
}
