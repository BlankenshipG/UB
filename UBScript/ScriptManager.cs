using MoonSharp.Interpreter;
using MoonSharp.VsCodeDebugger;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UBCommon;
using UBScript.Enums;
using UBScript.Interfaces;
using UBScript.Lib;

// https://marketplace.visualstudio.com/items?itemName=xanathar.moonsharp-debug
namespace UBScript {
    public class ScriptManagerOptions {
        public bool StartVSCodeDebugServer { get; set;  } = false;
        public Action<string> LogAction { get; set; } = (s) => { };
        public string ScriptDirectory { get; set; } = "C:\\Games\\Decal Plugins\\UtilityBelt\\scripts\\";
    }

    public class ScriptManager : IDisposable {
        private readonly Dictionary<Type, ScriptComponent> _registeredComponents = new Dictionary<Type, ScriptComponent>();

        public ScriptManagerOptions Options { get; }

        private Dictionary<string, UBScript> _activeScripts = new Dictionary<string, UBScript>();
        private MoonSharpVsCodeDebugServer vsCodeDebugServer = null;

        public UBScript GlobalScriptContext { get; private set; }

        /// <summary>
        /// Reference to the GameInterface implementation being used.
        /// </summary>
        public GameInterface GameInterface => Resolve<GameInterface>();

        /// <summary>
        /// Reference to the MessageHandler implementation being used.
        /// </summary>
        public MessageHandler MessageHandler => Resolve<MessageHandler>();

        /// <summary>
        /// Reference to the ILogger implementation being used.
        /// </summary>
        private ILogger Logger => Resolve<ILogger>();

        public ScriptManager(ScriptManagerOptions options) {
            Options = options;

            Script.GlobalOptions.RethrowExceptionNested = true;
        }

        /// <summary>
        /// Initialize the script manager. Make sure custom components are registered before calling this.
        /// </summary>
        public void Initialize() {
            // ScriptManagers should register themselves. This allows other components to have access
            // to the IoC container.
            RegisterComponent(typeof(ScriptManager), typeof(ScriptManager), true, this);
            RegisterComponent(typeof(MessageHandler), typeof(MessageHandler), true, new MessageHandler());

            // default interface implementations
            if (!_registeredComponents.ContainsKey(typeof(ILogger)))
                RegisterComponent(typeof(ILogger), typeof(DefaultLogger), true);
            if (!_registeredComponents.ContainsKey(typeof(GameInterface)))
                RegisterComponent(typeof(GameInterface), typeof(GameInterface));
            if (!_registeredComponents.ContainsKey(typeof(CharacterInterface)))
                RegisterComponent(typeof(CharacterInterface), typeof(CharacterInterface));
            if (!_registeredComponents.ContainsKey(typeof(WorldInterface)))
                RegisterComponent(typeof(WorldInterface), typeof(WorldInterface));

            if (Options.StartVSCodeDebugServer)
                StartVSCodeDebugServer();

            SetupScriptData();
            StartGlobalScriptContext();
        }

        #region Dependency Injection
        /// <summary>
        /// Registering a registerType that already exists will overwrite the old implementation. This allows for selectively
        /// overriding different interfaces with a custom implementation where needed.
        /// </summary>
        /// <param name="registerType"></param>
        /// <param name="implementedType"></param>
        /// <param name="isSingleton"></param>
        /// <param name="instance"></param>
        public void RegisterComponent(Type registerType, Type implementedType, bool isSingleton = false, object instance = null) {
            Logger?.Log($"Register {implementedType} as {registerType} isSingleton:{isSingleton} instance:{instance}", LogLevel.Verbose);
            // remove any existing implementations of registerType
            UnregisterComponent(registerType);

            _registeredComponents.Add(registerType, new ScriptComponent() {
                ImplementedType = implementedType,
                RegisteredType = registerType,
                IsSingleton = isSingleton,
                Instance = instance
            });
        }

        /// <summary>
        /// Unregister an engine component
        /// </summary>
        /// <param name="registerType"></param>
        public void UnregisterComponent(Type registerType) {
            if (_registeredComponents.ContainsKey(registerType))
                _registeredComponents.Remove(registerType);
        }

        /// <summary>
        /// Resolve engine component of type T
        /// </summary>
        /// <typeparam name="T">Type to resolve</typeparam>
        /// <returns></returns>
        public T Resolve<T>() where T : class {
            if (_registeredComponents.TryGetValue(typeof(T), out ScriptComponent component)) {
                var instance = (T)GetInstance(component);
                if (instance != null) {
                    return instance;
                }
            }

            if (!(typeof(ILogger).IsAssignableFrom(typeof(T))))
                Logger?.Log($"Resolve {typeof(T)} as {component.ImplementedType} WAS NULL", LogLevel.Warning);

            return null;
        }

        /// <summary>
        /// Resolve engine component of type T with constructor parameters.
        /// </summary>
        /// <typeparam name="T">Type to resolve</typeparam>
        /// <param name="parameterOverloads">Constructor parameters</param>
        /// <returns></returns>
        public T Resolve<T>(IDictionary<object, object> parameterOverloads) where T : class {
            if (_registeredComponents.TryGetValue(typeof(T), out ScriptComponent component)) {
                return (T)CreateInstance(component, parameterOverloads);
            }

            if (!(typeof(ILogger).IsAssignableFrom(typeof(T))))
                Logger?.Log($"Resolve {typeof(T)} as {component.ImplementedType} WAS NULL", LogLevel.Warning);

            return null;
        }

        private object GetInstance(ScriptComponent component) {
            if (component.IsSingleton && component.Instance != null)
                return component.Instance;

            return CreateInstance(component);
        }

        private object CreateInstance(ScriptComponent component, IDictionary<object, object> parameterOverloads = null) {
            if (component.RegisteredType != typeof(ILogger))
                Logger?.Log($"CreateInstance: {component.ImplementedType}//{component.RegisteredType}: {component.IsSingleton} // {component.Instance}", LogLevel.Verbose);

            if (component.IsSingleton && component.Instance != null)
                return component.Instance;

            object newInstance;
            object[] args = BuildArgs(component, parameterOverloads);

            if (args == null) {
                newInstance = Activator.CreateInstance(component.ImplementedType);
            }
            else {
                newInstance = Activator.CreateInstance(component.ImplementedType, args);
            }

            if (component.IsSingleton)
                component.Instance = newInstance;

            return newInstance;
        }

        private object[] BuildArgs(ScriptComponent component, IDictionary<object, object> parameterOverloads) {
            var constructors = component.ImplementedType.GetConstructors().ToList();

            // sort constructors by largest number of params first
            constructors.Sort((a, b) => -a.GetParameters().Count().CompareTo(b.GetParameters().Count()));

            foreach (var constructor in constructors) {
                if (TrySatisfyConstructorParams(parameterOverloads, constructor, out List<object> constructorArgs)) {
                    return constructorArgs.ToArray();
                }
            }

            return null;
        }

        private bool TrySatisfyConstructorParams(IDictionary<object, object> parameterOverloads, ConstructorInfo constructor, out List<object> constructorArgs) {
            var args = new List<object>();
            bool foundAllParams = true;
            IEnumerable<string> namedParameterKeys = new string[] { };
            IEnumerable<Type> typedParameterKeys = new Type[] { };

            if (parameterOverloads != null) {
                namedParameterKeys = parameterOverloads.Keys.Where(k => k is string).Select(k => k.ToString());
                typedParameterKeys = parameterOverloads.Keys.Where(k => k is Type).Select(k => (Type)k);
            }

            foreach (var param in constructor.GetParameters()) {
                // check for a namedParameter match
                if (namedParameterKeys.Contains(param.Name)) {
                    args.Add(parameterOverloads[param.Name]);
                    continue;
                }
                // check for a typedParameter match
                else if (typedParameterKeys.Contains(param.ParameterType)) {
                    args.Add(parameterOverloads[param.ParameterType]);
                    continue;
                }
                // check out existing component registry
                else if (_registeredComponents.TryGetValue(param.ParameterType, out ScriptComponent paramComponent)) {
                    args.Add(GetInstance(paramComponent));
                    continue;
                }

                foundAllParams = false;
                break;
            }

            constructorArgs = foundAllParams ? args : new List<object>();
            return foundAllParams;
        }
        #endregion // Dependency Injection

        private void SetupScriptData() {
            UserData.RegistrationPolicy = MoonSharp.Interpreter.Interop.InteropRegistrationPolicy.Default;

            // register common types
            var commonAssembly = typeof(MessageHandler).Assembly;
            foreach (var type in commonAssembly.GetTypes()) {
                if (type.FullName.StartsWith("UBCommon.Enums.")) {
                    //UserData.RegisterType(type);
                }
                else if (type.FullName.StartsWith("UBCommon.DataTypes.")) {
                    //UserData.RegisterType(type);
                }
                else if (type.FullName.StartsWith("UBCommon.MessageTypes.")) {
                    //UserData.RegisterType(type);
                }
                else if (type.FullName.StartsWith("UBCommon.HandlerEventArgs.")) {
                    //UserData.RegisterType(type);
                }
                else if (type.FullName.Equals("UBCommon.MessageHandler")) {
                    //UserData.RegisterType(type);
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
            context.GameInterface = Resolve<GameInterface>();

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

            var commonAssembly = typeof(MessageHandler).Assembly;
            foreach (var type in commonAssembly.GetTypes()) {
                if (type.FullName.StartsWith("UBCommon.Enums.")) {
                    context.Globals.Add(type.Name, UserData.CreateStatic(type));
                }
                else if (type.FullName.StartsWith("UBCommon.HandlerEventArgs.")) {
                    //context.Globals.Add(type.Name, UserData.CreateStatic(type));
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

            Logger.Log($"Created script: {name} {script}");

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
