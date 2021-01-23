using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using NetworkCommsDotNet.Connections;
using UBLauncher.Models;
using SQLiteNetExtensionsAsync.Extensions;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using UBNetworking.Messages;
using UBNetworking;
using System.IO;
using Microsoft.Win32;
using System.ComponentModel;

namespace UBLauncher.Lib {
    public class ClientInstance : IDisposable, INotifyPropertyChanged {
        public int Id { get; private set; }
        public string ACClientPath {
            get {
                if (Account != null && Account.UseACClientPath)
                    return Account.ACClientPath;
                if (Profile != null && Profile.UseACClientPath)
                    return Profile.ACClientPath;
                return Database.Settings.ACClientPath;
            }
        }

        public string ACClientPrefsPath {
            get {
                if (Account != null && Account.UseACClientPrefsPath)
                    return Account.ACClientPrefsPath;
                if (Profile != null && Profile.UseACClientPrefsPath)
                    return Profile.ACClientPrefsPath;
                return Database.Settings.ACClientPrefsPath;
            }
        }

        public bool RememberClientPosition {
            get {
                if (Account != null && Account.UseRememberClientPosition)
                    return Account.RememberClientPosition;
                if (Profile != null && Profile.UseRememberClientPosition)
                    return Profile.RememberClientPosition;
                return Database.Settings.RememberClientPosition;
            }
        }


        public bool IsManaged { get; private set; }
        public Process ACProcess { get; set; }

        private string _serverName;
        private UBNetClient UBNet;
        private bool hasDecalPluginsRegistryChangesWritten = false;
        private bool hasDecalFiltersRegistryChangesWritten = false;

        public string ServerName {
            get {
                if (Server != null)
                    return Server.Name;
                return _serverName;
            }
            private set {
                _serverName = value;
            }
        }

        private string _accountName;
        public string AccountName {
            get {
                if (Account != null)
                    return Account.Username;
                return _accountName;
            }
            private set {
                _accountName = value;
            }
        }

        private string _characterName;
        public string CharacterName {
            get {
                if (Character != null)
                    return Character.Name;
                return _characterName;
            }
            set {
                _characterName = value;
            }
        }

        public Account Account { get; }
        public Server Server { get; }
        public Character Character { get; }
        public Profile Profile { get; }
        public bool IsInitialized { get; private set; }
        public bool IsLoggedIn { get; private set; }
        public int Hwnd { get; private set; }

        public bool ClientRunning { get => ACProcess != null && !ACProcess.HasExited; }

        public event EventHandler Closed;
        public event PropertyChangedEventHandler PropertyChanged;

        public Dictionary<string, bool> ModifiedDecalFilters = new Dictionary<string, bool>();
        public Dictionary<string, bool> ModifiedDecalPlugins = new Dictionary<string, bool>();

        public ClientInstance(UBNetClient net, string server, string account, int acProcessId) {
            UBNet = net;
            ServerName = server;
            AccountName = account;
            ACProcess = Process.GetProcessById(acProcessId);
            Id = acProcessId;
        }

        public ClientInstance(UBNetClient net, Server server, Account account, Character character, Profile profile=null) {
            UBNet = net;
            Server = server;
            Account = account;
            Character = character;
            Profile = profile;
            IsManaged = Profile != null;
        }

        #region imports
        const UInt32 WM_CLOSE = 0x0010;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        static extern int SetWindowText(IntPtr hWnd, string text);[DllImport("user32.dll", SetLastError = true)]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GetWindowRect(IntPtr hWnd, ref RECT lpRect);
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
        #endregion //imports

        private void NotifyPropertyChanged(string propertName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertName));
        }

        public bool Launch() {
            if (ClientRunning)
                return false;

            CopyUserPreferences();
            DisableDecalFilters();

            var args = "";
            if (Server.ServerType == ServerType.GDLE)
                args = $"-h {Server.Host} -p {Server.Port} -a {Account.Username}:{Account.Password} -rodat";
            else
                args = $"-h {Server.Host} -p {Server.Port} -a {Account.Username} -v {Account.Password} -rodat";

            Id = Injector.RunSuspendedCommaInjectCommaAndResume(ACClientPath, args, DecalHelpers.GetDecalLocation(), "DecalStartup", 0);
            ACProcess = Process.GetProcessById(Id);
            ACProcess.EnableRaisingEvents = true;
            ACProcess.Exited += LauncherProc_Exited;
            Logger.Log($"Launched PID: {Id} for {ServerName}//{AccountName}//{CharacterName}");
            NotifyPropertyChanged("ClientRunning");
            return true;
        }

        public void Login() {
            DisableDecalPlugins();
            UBNet.SendObject(new LoginCharacterCommandMessage(Id, Character == null ? 0 : Character.CharacterId, CharacterName));
        }

        private void CopyUserPreferences() {
            var defaultPrefsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Asheron's Call", "UserPreferences.ini");
            if (ACClientPrefsPath != defaultPrefsPath && File.Exists(ACClientPrefsPath)) {
                if (File.Exists(defaultPrefsPath))
                    File.Move(defaultPrefsPath, defaultPrefsPath + ".bak");
                File.Copy(ACClientPrefsPath, defaultPrefsPath, true);
            }
        }

        private void RestoreUserPreferences() {
            var defaultPrefsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Asheron's Call", "UserPreferences.ini");
            if (ACClientPrefsPath != defaultPrefsPath && File.Exists(defaultPrefsPath + ".bak"))
                File.Move(defaultPrefsPath + ".bak", defaultPrefsPath);
        }

        internal void DisableDecalFilters() {
            if (hasDecalFiltersRegistryChangesWritten)
                return;
            var filtersToDisable = Account.DecalNetworkFilters.Where(f => f.Blacklisted == true);
            foreach (var x in filtersToDisable) {
                if (DecalHelpers.SetFilterValue(x.Guid, false, out bool oldValue) && !ModifiedDecalFilters.ContainsKey(x.Guid)) {
                    ModifiedDecalFilters.Add(x.Guid, oldValue);
                }
            }
            hasDecalFiltersRegistryChangesWritten = true;
        }

        internal void RestoreDecalFilters() {
            if (!hasDecalFiltersRegistryChangesWritten)
                return;
            Logger.Log("Restoring decal filters");
            var keys = ModifiedDecalFilters.Keys.ToArray();
            foreach (var key in keys) {
                Logger.Log($"Restoring decal filter: {key} to {ModifiedDecalFilters[key]}");
                DecalHelpers.SetFilterValue(key, ModifiedDecalFilters[key], out bool oldValue);
                ModifiedDecalFilters.Remove(key);
            }
            hasDecalFiltersRegistryChangesWritten = false;
        }

        internal void DisableDecalPlugins() {
            if (hasDecalPluginsRegistryChangesWritten)
                return;
            var pluginsToDisable = Account.DecalPlugins.Where(f => f.Blacklisted == true);
            foreach (var x in pluginsToDisable) {
                if (DecalHelpers.SetPluginValue(x.Guid, false, out bool oldValue) && !ModifiedDecalPlugins.ContainsKey(x.Guid)) {
                    ModifiedDecalPlugins.Add(x.Guid, oldValue);
                }
            }
            hasDecalPluginsRegistryChangesWritten = true;
        }

        internal void RestoreDecalPlugins() {
            if (!hasDecalPluginsRegistryChangesWritten)
                return;
            var keys = ModifiedDecalPlugins.Keys.ToArray();
            foreach (var key in keys) {
                DecalHelpers.SetPluginValue(key, ModifiedDecalPlugins[key], out bool oldValue);
                ModifiedDecalPlugins.Remove(key);
            }
            hasDecalPluginsRegistryChangesWritten = false;
        }

        private void LauncherProc_Exited(object sender, EventArgs e) {
            Logger.Log($"PID exited: {ACProcess.Id} for {ServerName}//{AccountName}//{CharacterName}");
            Closed?.Invoke(this, EventArgs.Empty);
            NotifyPropertyChanged("ClientRunning");
        }

        public void Close(string reason = "Unknown") {
            RestoreDecalFilters();
            RestoreDecalPlugins();
            if (ACProcess != null) {
                ACProcess.Kill();
                ACProcess.Close();
                ACProcess.Dispose();
                ACProcess = null;
            }
            Closed?.Invoke(this, EventArgs.Empty);
            NotifyPropertyChanged("ClientRunning");
        }

        internal void HandleNetworkMessage(BaseMessage message) {
            if (message is ClientInitMessage clientInitMessage) {
                IsInitialized = true;
                Hwnd = clientInitMessage.Hwnd;
                RestoreUserPreferences();
                RestoreDecalFilters();
                RestoreWindowPosition();
            }
            else if (message is ACClientStateMessage clientStateMessage) {
                switch (clientStateMessage.GameState) {
                    case ACClientStateMessage.GameStateType.Character_Select_Screen:
                        UpdateAccountCharacters(clientStateMessage);
                        break;
                    case ACClientStateMessage.GameStateType.Logging_Out:
                        IsLoggedIn = false;
                        break;
                }
            }
            else if (message is PluginsLifcycleMessage pluginLifecycleMessage) {
                switch (pluginLifecycleMessage.Event) {
                    case PluginsLifcycleMessage.EventType.Startup:
                        IsLoggedIn = true;
                        RestoreDecalPlugins();
                        break;
                }
            }
            else if (message is ClientPositionMessage clientPositionMessage) {
                SaveWindowPosition(clientPositionMessage.X, clientPositionMessage.Y);
            }
        }

        private void SaveWindowPosition(int x, int y) {
            if (RememberClientPosition && Account != null) {
                Account.WindowPositionX = x;
                Account.WindowPositionY = y;
                Database.Accounts.Update(Account);
                Logger.Log($"Storing client position: {Id}: x:{x} y:{y}");
            }
        }

        private void RestoreWindowPosition() {
            if (RememberClientPosition && Account != null && Account.WindowPositionX != int.MinValue && Account.WindowPositionY != int.MinValue) {
                RECT rct = new RECT();
                GetWindowRect((IntPtr)Hwnd, ref rct);
                SetWindowPos((IntPtr)Hwnd, IntPtr.Zero, Account.WindowPositionX, Account.WindowPositionY, rct.Right - rct.Left, rct.Bottom - rct.Top, 0);
            }
        }

        public void Dispose() {
            ACProcess?.Dispose();
        }

        async private void UpdateAccountCharacters(ACClientStateMessage clientState) {
            var ids = clientState.Characters.Select(c => c.Key);
            var foundCharacters = new List<int>();
            var chars = Account.Characters.ToArray();
            foreach (var character in chars) {
                if (!ids.Contains(character.CharacterId))
                    await Database.Characters.Remove(character);
                foundCharacters.Add(character.CharacterId);
            }

            foreach (var kv in clientState.Characters) {
                if (foundCharacters.Contains(kv.Key))
                    continue;

                var newCharacter = new Character() {
                    Name = kv.Value,
                    CharacterId = kv.Key,
                    AccountId = Account.Id
                };

                await Database.Characters.Add(newCharacter);
            }
        }
    }
}
