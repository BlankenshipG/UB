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
using UBScript.EventArgs;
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

        private Dictionary<string, UBScript> _activeScripts = new Dictionary<string, UBScript>();
        private MoonSharpVsCodeDebugServer vsCodeDebugServer = null;

        public event EventHandler<ScriptEventArgs> OnScriptStarted;
        public event EventHandler<ScriptEventArgs> OnScriptPaused;
        public event EventHandler<ScriptEventArgs> OnScriptUnpaused;
        public event EventHandler<ScriptEventArgs> OnScriptStopped;

        public event EventHandler<MessageBytesEventArgs> OnIncomingData;
        public event EventHandler<MessageBytesEventArgs> OnOutgoingData;

        public ScriptManagerOptions Options { get; }

        public UBScript GlobalScriptContext { get; private set; }

        /// <summary>
        /// Reference to the MessageHandler implementation being used.
        /// </summary>
        public MessageHandler MessageHandler { get; private set; }

        /// <summary>
        /// Reference to the ILogger implementation being used.
        /// </summary>
        private ILogger Logger => Resolve<ILogger>();

        private List<Callback> _callbacks = new List<Callback>();

        public ScriptManager(ScriptManagerOptions options) {
            Options = options;

            Script.GlobalOptions.RethrowExceptionNested = true;

            RegisterConverters();
        }

        private void RegisterConverters() {
            // todo: can we do this with reflection? should we?
            RegisterActionResultConversion<AddAttributeExperienceResult>();
            RegisterActionResultConversion<AddVitalExperienceResult>();
            RegisterActionResultConversion<AddSkillExperienceResult>();
            RegisterActionResultConversion<ApplyItemResult>();
            RegisterActionResultConversion<AutoWieldItemResult>();
            RegisterActionResultConversion<CastSpellResult>();

            Script.GlobalOptions.CustomConverters.SetScriptToClrCustomConversion(
                DataType.Function,
                typeof(Func<object, object>),
                val => {
                    return (Func<object, object>)delegate (object e) {
                        try {
                            return val.Function.Call(e);
                        }
                        catch (ScriptRuntimeException ex) {
                            Logger.Log($"An error occured! {ex.DecoratedMessage}", Enums.LogLevel.Error);
                        }
                        catch (Exception ex) { Logger.Log(ex); }
                        return null;
                    };
                }
            );
        }

        private void RegisterActionResultConversion<T>() {
            Script.GlobalOptions.CustomConverters.SetScriptToClrCustomConversion(
                DataType.Function,
                typeof(Action<T>),
                val => {
                    return (Action<T>)delegate (T e) {
                        try {
                            val.Function.Call(e);
                        }
                        catch (ScriptRuntimeException ex) {
                            Logger.Log($"An error occured! {ex.DecoratedMessage}", Enums.LogLevel.Error);
                        }
                        catch (Exception ex) { Logger.Log(ex); }
                    };
                }
            );
            /*
            Script.GlobalOptions.CustomConverters.SetClrToScriptCustomConversion(
                typeof(FakePromise<T>),
                (script, val) => {
                    try {
                        if (val == null) {
                            return null;
                        }

                        var nonGenericFakePromise = new FakePromise(Logger, this);
                        if (!(val is FakePromise<T>)) {
                            return null;
                        }

                        var fakePromiseT = ((FakePromise<T>)val);

                        nonGenericFakePromise.Name = $"Converted{fakePromiseT.Name}";

                        fakePromiseT
                            .Next(res => {
                                try {
                                    var r = nonGenericFakePromise.Resolve(res);
                                    return r;
                                }
                                catch (Exception ex) { Logger.Log(ex);  }
                                return null;
                            })
                            .Catch(res => {
                                try {
                                    var r = nonGenericFakePromise.Reject(res);
                                    return r;
                                }
                                catch (Exception ex) { Logger.Log(ex); }
                                return null;
                            })

                        var data = UserData.Create(nonGenericFakePromise);
                        return data;
                    }
                    catch (Exception ex) { Logger.Log(ex); }
                    return null;
                }
            );
            */
        }

        /// <summary>
        /// Initialize the script manager. Make sure custom components are registered before calling this.
        /// </summary>
        public void Initialize() {
            MessageHandler = new MessageHandler();
            var logger = new DefaultLogger();

            // ScriptManagers should register themselves. This allows other components to have access
            // to the IoC container.
            RegisterComponent(typeof(ScriptManager), typeof(ScriptManager), true, this);
            RegisterComponent(typeof(MessageHandler), typeof(MessageHandler));
            RegisterComponent(typeof(GameState), typeof(GameState), true, new GameState(MessageHandler, this, logger));

            // default interface implementations
            if (!_registeredComponents.ContainsKey(typeof(ILogger)))
                RegisterComponent(typeof(ILogger), typeof(DefaultLogger), true, logger);
            if (!_registeredComponents.ContainsKey(typeof(GameInterface)))
                RegisterComponent(typeof(GameInterface), typeof(GameInterface));
            if (!_registeredComponents.ContainsKey(typeof(CharacterInterface)))
                RegisterComponent(typeof(CharacterInterface), typeof(CharacterInterface));
            if (!_registeredComponents.ContainsKey(typeof(WorldInterface)))
                RegisterComponent(typeof(WorldInterface), typeof(WorldInterface));
            if (!_registeredComponents.ContainsKey(typeof(UBScript)))
                RegisterComponent(typeof(UBScript), typeof(UBScript));
            if (!_registeredComponents.ContainsKey(typeof(WorldState)))
                RegisterComponent(typeof(WorldState), typeof(WorldState));
            if (!_registeredComponents.ContainsKey(typeof(CharacterState)))
                RegisterComponent(typeof(CharacterState), typeof(CharacterState));
            if (!_registeredComponents.ContainsKey(typeof(IClientActions)))
                RegisterComponent(typeof(IClientActions), typeof(ClientActions), true, new ClientActions());

            if (Options.StartVSCodeDebugServer)
                StartVSCodeDebugServer();

            SetupScriptData();
            StartGlobalScriptContext();
        }

        public void HandleIncoming(byte[] rawData) {
            try {
                MessageHandler.HandleIncomingMessageData(rawData);
                OnIncomingData?.Invoke(this, new MessageBytesEventArgs(rawData));
            }
            catch (Exception ex) { Logger?.Log(ex); }
        }

        public void HandleOutgoing(byte[] rawData) {
            try {
                MessageHandler.HandleOutgoingMessageData(rawData);
                OnOutgoingData?.Invoke(this, new MessageBytesEventArgs(rawData));
            }
            catch (Exception ex) { Logger?.Log(ex); }
        }

        public Callback RegisterCallback<T>(Action<T> callback) where T : ActionResult {
            var cb = new Callback(Logger, this);
            cb.CallbackFunc = (e) => callback(e as T);
            _callbacks.Add(cb);
            return cb;
        }

        private void SetupScriptData() {
            UserData.RegistrationPolicy = MoonSharp.Interpreter.Interop.InteropRegistrationPolicy.Default;

            // this only gets called once so no need to cache
            var types = UserData.GetRegisteredTypes();
            foreach (var type in types) {
                if (type.ToString() == "MoonSharp.Interpreter.Interop.StandardDescriptors.EventFacade") {
                    UserData.UnregisterType(type);
                }
            }

            UserData.RegisterType<LuaEventFacade>();
            UserData.RegisterType<LuaEventDescriptor>();
            UserData.RegisterType<LuaDescriptor>();


            // system stuff
            UserData.RegisterType(typeof(System.EventArgs));
            UserData.RegisterType(typeof(System.Exception));

            // 3rd party stuff
            //UserData.RegisterType(Promise);

            // register common types
            var commonAssembly = typeof(MessageHandler).Assembly;
            foreach (var type in commonAssembly.GetTypes()) {
                if (type.FullName.StartsWith("UBCommon.Enums.")) {
                    UserData.RegisterType(new LuaDescriptor(type));
                }
                else if (type.FullName.StartsWith("UBCommon.DataTypes.")) {
                    UserData.RegisterType(new LuaDescriptor(type));
                }
                else if (type.FullName.StartsWith("UBCommon.MessageTypes.")) {
                    UserData.RegisterType(new LuaDescriptor(type));
                }
                else if (type.FullName.StartsWith("UBCommon.HandlerEventArgs.")) {
                    UserData.RegisterType(new LuaDescriptor(type));
                }
                else if (type.FullName.Equals("UBCommon.MessageHandler")) {
                    UserData.RegisterType(new LuaDescriptor(type));
                }
            }

            // register script types
            var scriptAssembly = GetType().Assembly;
            foreach (var type in scriptAssembly.GetTypes()) {
                if (type.FullName.StartsWith("UBScript.Enums.")) {
                    UserData.RegisterType(new LuaDescriptor(type));
                }
                else if (type.FullName.StartsWith("UBScript.Interfaces.")) {
                    UserData.RegisterType(new LuaDescriptor(type));
                }
                else if (type.FullName.StartsWith("UBScript.Lib.")) {
                    UserData.RegisterType(new LuaDescriptor(type));
                }
                else if (type.FullName.StartsWith("UBScript.EventArgs.")) {
                    UserData.RegisterType(new LuaDescriptor(type));
                }
            }
        }

        private void StartGlobalScriptContext() {
            GlobalScriptContext = Resolve<UBScript>(new Dictionary<object, object> {
                { "name", "Global" },
                { "directory", "" },
                { typeof(ScriptContext), new ScriptContext(this) }
            });
            vsCodeDebugServer?.AttachToScript(GlobalScriptContext._MoonScript, "Global");
            OnScriptStarted?.Invoke(this, new ScriptEventArgs(GlobalScriptContext));
        }

        private void StartVSCodeDebugServer() {
            //vsCodeDebugServer = new MoonSharpVsCodeDebugServer();
            //vsCodeDebugServer.Logger = Options.LogAction;
            
            //vsCodeDebugServer.Start();
        }

        #region Public API
        public void Tick() {
            var outstandingCallbacks = _callbacks.ToArray();
            foreach (var callback in outstandingCallbacks) {
                if (callback.IsScheduled && DateTime.UtcNow >= callback.InvokeAt) {
                    callback.Invoke(callback.InvokeWith);
                }
                else if (!callback.IsScheduled && DateTime.UtcNow - callback.StartedAt > callback.Timeout) {
                    callback.HandleTimeout?.Invoke();
                }

                if (callback.WasCalled) {
                    _callbacks.Remove(callback);
                    continue;
                }
            }
        }

        public IEnumerable<UBScript> GetAll() {
            return _activeScripts.Values.ToList();
        }

        public IEnumerable<string> GetAvailable() {
            var scripts = Directory.GetDirectories(Options.ScriptDirectory, "*", SearchOption.TopDirectoryOnly)
                .Select(d => Path.Combine(d, "index.lua"))
                .Where(d => File.Exists(d))
                .Select(d => Directory.GetParent(d).Name)
                .Where(d => !d.Contains(" "))
                .ToList();

            scripts.Sort();

            return scripts;
        }

        public UBScript GetScript(string name) {
            if (_activeScripts.TryGetValue(name, out UBScript script)) {
                return script;
            }
            return null;
        }

        public UBScript StartScript(string name) {
            if (name.ToLower().Equals("global")) {
                throw new Exception("Can't create a UB script named 'global', that name is reserved for internal use.");
            }

            var existingScript = GetScript(name);
            if (existingScript != null)
                StopScript(name);

            Logger.Log($"Created script: {name}", LogLevel.Verbose);
            var script = Resolve<UBScript>(new Dictionary<object, object> {
                { "name", name },
                { "directory", Path.Combine(Options.ScriptDirectory, name) },
                { typeof(ScriptContext), new ScriptContext(this) }
            });

            _activeScripts.Add(name, script);
            vsCodeDebugServer?.AttachToScript(script._MoonScript, name);

            OnScriptStarted?.Invoke(this, new ScriptEventArgs(script));

            return script;
        }

        public UBScript RestartScript(string name) {
            Logger.Log($"Restarting script: {name}", LogLevel.Verbose);
            return StartScript(name);
        }

        public void PauseScript(string name) {
            Logger.Log($"Pausing script: {name}", LogLevel.Verbose);
            var script = GetScript(name);
            if (script != null) {
                script.Pause();
                OnScriptPaused?.Invoke(this, new ScriptEventArgs(script));
            }
            else {
                Logger.Log($"Unable to find script with name: {name}.", LogLevel.Error);
            }
        }

        public void UnPauseScript(string name) {
            Logger.Log($"Unpausing script: {name}", LogLevel.Verbose);
            var script = GetScript(name);
            if (script != null) {
                script.Unpause();
                OnScriptUnpaused?.Invoke(this, new ScriptEventArgs(script));
            }
            else {
                Logger.Log($"Unable to find script with name: {name}.", LogLevel.Error);
            }
        }

        public void StopScript(string name) {
            Logger.Log($"Stopping script: {name}", LogLevel.Verbose);
            var script = GetScript(name);
            if (script != null) {
                _activeScripts.Remove(name);
                vsCodeDebugServer?.Detach(script._MoonScript);
                OnScriptStopped?.Invoke(this, new ScriptEventArgs(script));
                script.Dispose();
            }
            else {
                Logger.Log($"Unable to find script with name: {name}.", LogLevel.Error);
            }
        }
        #endregion // Public API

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
            //Logger?.Log($"Register {implementedType} as {registerType} isSingleton:{isSingleton} instance:{instance}", LogLevel.Verbose);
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
            try {
                if (_registeredComponents.TryGetValue(typeof(T), out ScriptComponent component)) {
                    var instance = (T)GetInstance(component);
                    if (instance != null) {
                        return instance;
                    }
                }

                if (!(typeof(ILogger).IsAssignableFrom(typeof(T)))) {
                    Logger?.Log((new Exception()).StackTrace);
                    throw new Exception($"Resolve {typeof(T)} WAS NULL");
                }
            }
            catch (Exception ex) {
                Logger?.Log($"Error while resolving type {typeof(T)}: ", LogLevel.Error);
                Logger?.Log(ex);
            }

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
            //if (component.RegisteredType != typeof(ILogger))
            //    Logger?.Log($"CreateInstance: {component.ImplementedType}//{component.RegisteredType}: {component.IsSingleton} // {component.Instance}", LogLevel.Verbose);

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

                Logger?.Log($"Could not satisfy type: {param.Name} ({param.ParameterType})", LogLevel.Error);

                foundAllParams = false;
                break;
            }

            constructorArgs = foundAllParams ? args : new List<object>();
            return foundAllParams;
        }
        #endregion // Dependency Injection

        public void Dispose() {
            OnScriptStopped?.Invoke(this, new ScriptEventArgs(GlobalScriptContext));
            GlobalScriptContext?.Dispose();
            GlobalScriptContext = null;
            foreach (var script in _activeScripts.Values) {
                OnScriptStopped?.Invoke(this, new ScriptEventArgs(script));
                vsCodeDebugServer?.Detach(script._MoonScript);
                script.Dispose();
            }
            _activeScripts.Clear();

            vsCodeDebugServer?.Dispose();
        }
    }
}
