using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Decal.Interop.Core;
using Decal.Interop.Render;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Diagnostics;
using UBLoader.Lib.Settings;
using Exceptionless;
using System.Text;
using System.Text.RegularExpressions;
using UBScript;
using UBLoader.Lib;
using UBLoader.Lib.ScriptInterface;
using UBScript.Interfaces;
using System.Collections.ObjectModel;
using UBScript.Lib;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using ACE.DatLoader;
using UBCommon.Lib;

namespace UBLoader {
    [FriendlyName("UtilityBelt")]
    public class FilterCore : FilterBase {
        public static object PluginInstance;
        public static Assembly CurrentAssembly;
        public static Type PluginType;
        public static FileSystemWatcher PluginWatcher = null;

        public static CoreManager DecalCore { get; private set; }
        public static Settings SettingsGlobal { get; set; }
        public static Settings SettingsAccount { get; set; }
        public static bool PluginsReady = false;

        private bool needsReload = false;
        private DateTime lastFileChange = DateTime.UtcNow;
        private static bool hasLoaded = false;
        private static bool didInitScripts = false;
        private bool isEchoFilterServerDispatchListening;
        private static string accountName = null;
        private static string serverName = null;
        private static bool didAccountInit;

        // we store player skills from PlayerDesc message because decal doesn't like old skills
        public static Dictionary<int, int> PlayerDescSkillState = new Dictionary<int, int>();

        public static string PluginName { get { return "UtilityBelt"; } }
        public static string PluginAssemblyNamespace { get { return "UtilityBelt.UtilityBeltPlugin"; } }
        public static string PluginAssemblyName { get { return "UtilityBelt.dll"; } }
        public static CellDatDatabase CellDat { get; private set; }
        public static PortalDatDatabase PortalDat { get; private set; }

        public static string PluginAssemblyDirectory {
            get {
                string fullPath = System.Reflection.Assembly.GetAssembly(typeof(FilterCore)).Location;
                return System.IO.Path.GetDirectoryName(fullPath);
            }
        }

        public static string PluginAssemblyPath {
            get {
                return System.IO.Path.Combine(PluginAssemblyDirectory, PluginAssemblyName);
            }
        }

        public static string DllConfigPath {
            get {
                return System.IO.Path.Combine(PluginAssemblyDirectory, $"{PluginAssemblyName}.config");
            }
        }

        public static ScriptManager Scripts { get; private set; }
        //public static GameState GameState { get; private set; }

        public static event EventHandler<NetworkMessageEventArgs> _ClientDispatch;
        public static event EventHandler<NetworkMessageEventArgs> _ServerDispatch;

        #region Global Settings
        [Summary("Global Settings")]
        public class GlobalSettings : ISetting {
            [Summary("Plugin storage directory path")]
            public Global<string> PluginStorageDirectory = new Global<string>(System.IO.Path.Combine(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Decal Plugins"), PluginName));

            [Summary("Database storage file path")]
            public Global<string> DatabaseFile = new Global<string>(System.IO.Path.Combine(System.IO.Path.Combine(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Decal Plugins"), PluginName), "utilitybelt.db"));

            [Summary("Log directory")]
            public Global<string> LogDirectory = new Global<string>(System.IO.Path.Combine(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Decal Plugins"), PluginName));

            [Summary("Enable plugin hot reloading when utilitybelt.dll changes")]
            public Global<bool> HotReload = new Global<bool>(false);

            [Summary("Global frame rate limit. Set to 0 to disable.")]
            public Global<int> FrameRate = new Global<int>(0);

            [Summary("Upload exceptions to the mothership")]
            public Global<bool> UploadExceptions = new Global<bool>(true);

            [Summary("Enable lua script interface. (If you change this you must relog for it to take effect.)")]
            public Global<bool> EnableScripts = new Global<bool>(true);

            [Summary("Lua script storage directory. (If you change this you must relog for it to take effect.)")]
            public Global<string> ScriptStorageDirectory = new Global<string>(System.IO.Path.Combine(PluginAssemblyDirectory, "scripts"));

            [Summary("List of scripts to auto load globally. Does not take effect until client is restarted.")]
            public readonly Global<ObservableCollection<string>> AutoLoadScripts = new Global<ObservableCollection<string>>(new ObservableCollection<string>());

        }
        public static GlobalSettings Global = new GlobalSettings();
        #endregion Global Settings

        #region Account Settings
        [Summary("Account Settings")]
        public class AccountSettings : ISetting {
            [Summary("List of scripts to auto load for this account. Does not take effect until client is restarted.")]
            public readonly Account<ObservableCollection<string>> AutoLoadScripts = new Account<ObservableCollection<string>>(new ObservableCollection<string>());
        }
        public static AccountSettings Account = new AccountSettings();
        #endregion Account Settings

        public FilterCore() {
            System.Resources.ResourceManager rm = new System.Resources.ResourceManager(GetType().Namespace + ".Properties.Resources", System.Reflection.Assembly.GetExecutingAssembly());
            System.Reflection.Assembly.Load((byte[])rm.GetObject("LiteDB"));
            System.Reflection.Assembly.Load((byte[])rm.GetObject("Newtonsoft_Json"));
            System.Reflection.Assembly.Load((byte[])rm.GetObject("Antlr4_Runtime"));
            System.Reflection.Assembly.Load((byte[])rm.GetObject("UBHelper"));
            System.Reflection.Assembly.Load((byte[])rm.GetObject("ACE_DatLoader"));
        }

        /// <summary>
        /// This is called when the plugin is started up. This happens only once.
        /// </summary>
        protected override void Startup() {
            try {
                DecalCore = Core;
                SettingsGlobal = new Settings(this, System.IO.Path.Combine(PluginAssemblyDirectory, "utilitybelt.settings.json"), p => p.SettingType == SettingType.Global);
                SettingsGlobal.Load();

                if (Global.UploadExceptions) {
                    Exceptionless.ExceptionlessClient.Current.Configuration.IncludePrivateInformation = false;
                    Exceptionless.ExceptionlessClient.Current.Startup();
                }

                Global.FrameRate.Changed += FrameRate_Changed;
                LoadAssemblyConfig();
                UBHelper.Core.GameStateChanged += Core_GameStateChanged;

                UBHelper.Core.FilterStartup(PluginAssemblyPath, Global.PluginStorageDirectory);

                if (!Global.FrameRate.IsDefault)
                    UBHelper.SimpleFrameLimiter.globalMax = Global.FrameRate;

                UBCommon.Lib.Logger.LogAction = (s) => LogError(s);

                LoadDats();

                if (Global.EnableScripts) {
                    var options = new ScriptManagerOptions() {
                        LogAction = (s) => LogError(s),
                        ScriptDirectory = Global.ScriptStorageDirectory,
                        StartVSCodeDebugServer = true
                    };

                    var gameLogger = new GameLogger();

                    Scripts = new ScriptManager(options);
                    Scripts.RegisterComponent(typeof(ILogger), typeof(GameLogger), true, gameLogger);
                    Scripts.RegisterComponent(typeof(IClientActions), typeof(ACClientActions), true, new ACClientActions(gameLogger, Scripts));
                    Scripts.Initialize();

                    ClientDispatch += FilterCore_ClientDispatch;
                    ServerDispatch += FilterCore_ServerDispatch;
                    Core.RenderFrame += (s, e) => {
                        try {
                            Scripts.Tick();
                        }
                        catch (Exception ex) { gameLogger.Log(ex); }
                    };
                }


                isEchoFilterServerDispatchListening = true;
                ServerDispatch += EchoFilter_ServerDispatch;
            }
            catch (Exception ex) { LogException(ex); }
        }

        public static PortalDatDatabase GetPortalDat() {
            return PortalDat;
        }

        private void LoadDats() {
            var datDirectory = "";
            var cellDatPath = System.IO.Path.Combine(datDirectory, "client_cell_1.dat");
            var portalDatPath = System.IO.Path.Combine(datDirectory, "client_portal.dat");

            if (!System.IO.File.Exists(cellDatPath)) {
                LogError($"Unable to load cellDat: {cellDatPath}");
                return;
            }
            if (!System.IO.File.Exists(portalDatPath)) {
                LogError($"Unable to load portalDat: {portalDatPath}");
                return;
            }

            CellDat = new CellDatDatabase(cellDatPath, true);
            PortalDat = new PortalDatDatabase(portalDatPath, true);
        }

        private void FilterCore_ServerDispatch(object sender, NetworkMessageEventArgs e) {
            try {
                Scripts.HandleIncoming(e.Message.RawData);
                _ServerDispatch?.Invoke(sender, e);
            }
            catch (Exception ex) {
                FilterCore.LogException(ex);
            }
        }

        private void FilterCore_ClientDispatch(object sender, NetworkMessageEventArgs e) {
            try {
                Scripts.HandleOutgoing(e.Message.RawData);
                _ClientDispatch?.Invoke(sender, e);
            }
            catch (Exception ex) {
                FilterCore.LogException(ex);
            }
        }

        private void FrameRate_Changed(object sender, SettingChangedEventArgs e) {
            UBHelper.SimpleFrameLimiter.globalMax = Global.FrameRate;
        }

        private void Core_GameStateChanged(UBHelper.GameState previous, UBHelper.GameState new_state) {
            try {
                switch (new_state) {
                    case UBHelper.GameState.Character_Select_Screen:
                        VersionWatermark.Display(Host, $"{PluginName} v{FileVersionInfo.GetVersionInfo(PluginAssemblyPath).ProductVersion}");
                        UnloadPluginAssembly();
                        if (!isEchoFilterServerDispatchListening) {
                            isEchoFilterServerDispatchListening = true;
                            ServerDispatch += EchoFilter_ServerDispatch;
                        }

                        if (previous == UBHelper.GameState.Logging_Out) 
                            LoaderLogin.Login();
                        break;
                    case UBHelper.GameState.In_Game:
                        LoaderLogin.ClearNextLogin();
                        break;
                    case UBHelper.GameState.Creating_Character:
                        VersionWatermark.Destroy();
                        break;
                    case UBHelper.GameState.Entering_Game:
                        VersionWatermark.Destroy();
                        PluginsReady = true;
                        LoadPluginAssembly();
                        break;
                    case UBHelper.GameState.Logging_Out:
                        PluginsReady = false;
                        UnloadPluginAssembly();
                        PlayerDescSkillState.Clear();
                        if (isEchoFilterServerDispatchListening) {
                            isEchoFilterServerDispatchListening = false;
                            ServerDispatch -= EchoFilter_ServerDispatch;
                        }
                        break;
                }
            }
            catch(Exception e) { LogException(e); }
        }

        private void LoadAssemblyConfig() {
            if (!System.IO.File.Exists(DllConfigPath))
                return;

            System.Configuration.Configuration config = null;
            try {
                config = System.Configuration.ConfigurationManager.OpenExeConfiguration(PluginAssemblyPath);
                var keys = config.AppSettings.Settings.AllKeys;
                if (keys.Contains("PluginDirectory")) {
                    Global.PluginStorageDirectory.Value = config.AppSettings.Settings["PluginDirectory"].Value;
                }
                if (keys.Contains("DatabaseFile")) {
                    Global.DatabaseFile.Value = config.AppSettings.Settings["DatabaseFile"].Value;
                }
                if (keys.Contains("HotReload")) {
                    Global.HotReload.Value = config.AppSettings.Settings["HotReload"].Value == "true";
                }
                if (keys.Contains("FrameRate")) {
                    int.TryParse(config.AppSettings.Settings["FrameRate"].Value, out int frameRate);
                    Global.FrameRate.Value = frameRate;
                }

                System.IO.File.Delete(DllConfigPath);
            }
            catch { }
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                if (needsReload && PluginsReady && DateTime.UtcNow - lastFileChange > TimeSpan.FromSeconds(1)) {
                    needsReload = false;
                    Core.RenderFrame -= Core_RenderFrame;
                    try {
                        if (hasLoaded) Core.Actions.AddChatText("Reloading UtilityBelt", 1);
                    }
                    catch { }
                    UnloadPluginAssembly();
                    LoadPluginAssembly();
                }
            }
            catch (Exception ex) { LogException(ex); }
        }

        private void EchoFilter_ServerDispatch(object sender, NetworkMessageEventArgs e) {
            try {
                //Find number of character slots.  Todo: remove this if Yonneh implements a direct approach
                if(e.Message.Type == 0xF658) {
                    LoaderLogin.SetSlots(Convert.ToInt32(e.Message["slotCount"]));
                }
                if (e.Message.Type == 0x02DD) {
                    var key = e.Message.Value<int>("key");
                    var skill = e.Message.Struct("value");
                    var state = skill.Value<int>("state");
                    if (PlayerDescSkillState.ContainsKey(key))
                        PlayerDescSkillState[key] = state;
                    else
                        PlayerDescSkillState.Add(key, state);
                }
                else if (e.Message.Type == 0xF658 && e.Message.Value<int>("event") == 0x0013) {
                    var vectors = e.Message.Struct("vectors");
                    var flags = vectors.Value<int>("flags");
                    if ((flags & 0x00000002) != 0) {
                        var skillCount = vectors.Value<short>("skillCount");
                        var skills = vectors.Struct("skills");
                        PlayerDescSkillState.Clear();
                        for (var i = 0; i < skillCount; i++) {
                            var key = skills.Struct(i).Value<short>("key");
                            var skill = skills.Struct(i).Struct("value");
                            var state = skill.Value<int>("state");
                            if (PlayerDescSkillState.ContainsKey(key))
                                PlayerDescSkillState[key] = state;
                            else
                                PlayerDescSkillState.Add(key, state);
                        }
                    }
                }
                else if (e.Message.Type == 0xF658) {
                    accountName = e.Message.Value<string>("zonename").Split(':')[0];
                    TryAccountInit();
                }
                else if (e.Message.Type == 0xF7E1) {
                    serverName = e.Message.Value<string>("server");
                    TryAccountInit();
                }
            }
            catch (Exception ex) { LogException(ex); }
        }

        private void TryAccountInit() {
            if (didAccountInit || string.IsNullOrEmpty(accountName) || string.IsNullOrEmpty(serverName))
                return;

            var accountSettingsPath = System.IO.Path.Combine(System.IO.Path.Combine(Global.PluginStorageDirectory, serverName), $"{accountName}.settings.json");
            LogError($"Account settings path: {accountSettingsPath}");
            SettingsAccount = new Settings(this, accountSettingsPath, p => p.SettingType == SettingType.Account);
            SettingsAccount.Load();

            didAccountInit = true;

            if (Global.EnableScripts) {
                AutoLoadScripts();
            }
        }

        private void AutoLoadScripts() {
            var scripts = new List<string>();
            scripts.AddRange(Global.AutoLoadScripts.Value);
            scripts.AddRange(Account.AutoLoadScripts.Value);
            var distinctScripts = scripts.Distinct();
            
            // todo: do we want to support some kind of load order... ? like for script dependencies?

            foreach (var script in distinctScripts) {
                try {
                    Scripts.StartScript(script);
                }
                catch (Exception ex) { LogException(ex); }
            }
        }

        private void PluginWatcher_Changed(object sender, FileSystemEventArgs e) {
            try {
                if (!Global.HotReload)
                    return;
                if (needsReload == false) {
                    Core.RenderFrame += Core_RenderFrame;
                }
                needsReload = true;
                lastFileChange = DateTime.UtcNow;
            }
            catch (Exception ex) { LogException(ex); }
        }

        internal void LoadPluginAssembly() {
            try {
                if (Global.HotReload && PluginWatcher == null) {
                    PluginWatcher = new FileSystemWatcher();
                    PluginWatcher.Path = PluginAssemblyDirectory;
                    PluginWatcher.NotifyFilter = NotifyFilters.LastAccess | NotifyFilters.LastWrite;
                    PluginWatcher.Filter = PluginAssemblyName;
                    PluginWatcher.Changed += PluginWatcher_Changed;
                    PluginWatcher.EnableRaisingEvents = true;
                }
                if (PluginInstance != null) {
                    LogError("************* Attempt to LoadPluginAssembly() when PluginInstance != null! ***************");
                    UnloadPluginAssembly();
                }

                var assemblyPath = System.IO.File.ReadAllBytes(PluginAssemblyPath);
                var pdbPath = System.IO.File.ReadAllBytes(PluginAssemblyPath.Replace(".dll", ".pdb"));
                CurrentAssembly = Assembly.Load(assemblyPath, pdbPath);
                PluginType = CurrentAssembly.GetType(PluginAssemblyNamespace);
                MethodInfo startupMethod = PluginType.GetMethod("Startup");
                PluginInstance = Activator.CreateInstance(PluginType);
                startupMethod.Invoke(PluginInstance, new object[] {
                    PluginAssemblyPath,
                    Global.PluginStorageDirectory.Value,
                    Global.DatabaseFile.Value,
                    Host,
                    Core
                });

                hasLoaded = true;
            }
            catch (Exception ex) { LogException(ex); }
        }

        private void UnloadPluginAssembly() {
            try {
                if (PluginInstance != null && PluginType != null) {
                    MethodInfo shutdownMethod = PluginType.GetMethod("Shutdown");
                    shutdownMethod.Invoke(PluginInstance, null);
                    PluginInstance = null;
                    CurrentAssembly = null;
                    PluginType = null;
                }
            }
            catch (Exception ex) { LogException(ex); }
        }

        /// <summary>
        /// This is called when the plugin is shut down. This happens only once.
        /// </summary>
        protected override void Shutdown() {
            try {
                if (SettingsGlobal.NeedsSave)
                    SettingsGlobal.Save();
                if (SettingsAccount.NeedsSave)
                    SettingsAccount.Save();
                Global.FrameRate.Changed -= FrameRate_Changed;
                Scripts?.Dispose();
                SettingsGlobal.Dispose();
                SettingsAccount.Dispose();
                UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
                UnloadPluginAssembly();
                UBHelper.Core.FilterShutdown();
            }
            catch (Exception ex) { LogException(ex); }
        }

        public static string GetAnonymousUserId() {
            var world = string.IsNullOrEmpty(UBHelper.Core.WorldName) ? "NoWorldInfo" : UBHelper.Core.WorldName;
            var character = $"{0:X16}";
            if (UBHelper.Core.CharacterSet.ContainsKey(UBHelper.Core.LoginCharacterID)) {
                byte[] stringbytes = Encoding.UTF8.GetBytes(UBHelper.Core.CharacterSet[UBHelper.Core.LoginCharacterID]);
                byte[] hashedBytes = new System.Security.Cryptography
                    .SHA1CryptoServiceProvider()
                    .ComputeHash(stringbytes);
                character = Convert.ToBase64String(hashedBytes);
            }

            return $"{world}:{character}";
        }

        public static bool IsDevelopmentVersion() {
            System.Reflection.Assembly assembly = System.Reflection.Assembly.GetAssembly(typeof(FilterCore));

            if (assembly != null) {
                var location = System.IO.Path.Combine(PluginAssemblyDirectory, "UBLoader.dll");
                var productVersion = FileVersionInfo.GetVersionInfo(location).ProductVersion;
                return !(new Regex(@"^\d+\.\d+.\d+\.(release|master)")).IsMatch(productVersion);
            }

            return false;
        }

        public static void LogException(Exception ex) {
            Lib.File.TryWrite(System.IO.Path.Combine(Global.LogDirectory, "exceptions.txt"), $"== {DateTime.Now} ==================================================\r\n{ex.ToString()}\r\n============================================================================\r\n\r\n", true);

            if (Global.UploadExceptions && !IsDevelopmentVersion()) {
                try {
                    ex.ToExceptionless(false)
                        .SetUserName(GetAnonymousUserId())
                        .Submit();
                }
                catch { }
            }
        }

        public static void LogError(string ex) {
            Lib.File.TryWrite(System.IO.Path.Combine(Global.LogDirectory, "exceptions.txt"), $"== {DateTime.Now} {ex}\r\n", true);
            try {
                if (hasLoaded) CoreManager.Current.Actions.AddChatText($"[UB] {ex}", 15);
            }
            catch { }
        }


    }
}
