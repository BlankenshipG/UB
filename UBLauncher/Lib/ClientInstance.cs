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

namespace UBLauncher.Lib {
    public class ClientInstance : IDisposable {
        public int Id { get; private set; }
        public string ACClientPath {
            get {
                if (Account != null && Account.UseACClientPath)
                    return Account.ACClientPath;
                return Database.Settings.ACClientPath;
            }
        }

        public string ACClientPrefsPath {
            get {
                if (Account != null && Account.UseACClientPrefsPath)
                    return Account.ACClientPrefsPath;
                return Database.Settings.ACClientPrefsPath;
            }
        }
        public bool IsManaged { get; private set; }
        public Process ACProcess { get; set; }

        public DateTime LastPacketReceived { get; private set; } = DateTime.UtcNow;
        public DateTime LastPacketSent { get; private set; } = DateTime.UtcNow;

        private string _serverName;
        private UBNetClient UBNet;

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

        public Account Account { get; private set; }
        public Server Server { get; private set; }
        public Character Character { get; private set; }
        public int Hwnd { get; private set; }

        public bool ClientRunning { get => ACProcess != null && !ACProcess.HasExited; }

        public event EventHandler Connected;
        public event EventHandler Login;
        public event EventHandler LoginComplete;
        public event EventHandler Closed;

        public ClientInstance(UBNetClient net, string server, string account, int acProcessId) {
            UBNet = net;
            ServerName = server;
            AccountName = account;
            ACProcess = Process.GetProcessById(acProcessId);
            Id = acProcessId;
        }

        public ClientInstance(UBNetClient net, Server server, Account account, Character character) {
            UBNet = net;
            Server = server;
            Account = account;
            Character = character;
            IsManaged = true;
        }

        #region imports
        const UInt32 WM_CLOSE = 0x0010;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        static extern IntPtr SendMessage(IntPtr hWnd, UInt32 Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        static extern int SetWindowText(IntPtr hWnd, string text);
        #endregion //imports

        public bool Launch() {
            if (ClientRunning)
                return false;

            CopyUserPreferences();
            DisableDecalPlugins();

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
            return true;
        }

        private void CopyUserPreferences() {
            var defaultPrefsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Asheron's Call", "UserPreferences.ini");
            if (ACClientPrefsPath != defaultPrefsPath && File.Exists(ACClientPrefsPath))
                File.Copy(ACClientPrefsPath, defaultPrefsPath, true);
        }

        private void DisableDecalPlugins() {
            //throw new NotImplementedException();
        }

        private void LauncherProc_Exited(object sender, EventArgs e) {
            Logger.Log($"PID exited: {ACProcess.Id} for {ServerName}//{AccountName}//{CharacterName}");
            Closed?.Invoke(this, new EventArgs());
        }

        public void Close(string reason = "Unknown") {
            if (ClientRunning && (IntPtr)Hwnd != IntPtr.Zero) {
                SendMessage((IntPtr)Hwnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            }
        }

        internal void HandleNetworkMessage(BaseMessage message) {
            if (message is ClientInitMessage clientInitMessage) {
                Hwnd = clientInitMessage.Hwnd;
            }
            else if (message is ACClientStateMessage clientStateMessage) {
                if (clientStateMessage.GameState == ACClientStateMessage.GameStateType.Character_Select_Screen) {
                    UBNet.SendObject(new LoginCharacterCommandMessage(Id, Character == null ? 0 : Character.CharacterId, CharacterName));
                    UpdateAccountCharacters(clientStateMessage);
                }
            }
        }

        public void Dispose() {

        }

        async private void UpdateAccountCharacters(ACClientStateMessage clientState) {
            var ids = clientState.Characters.Select(c => c.Key);
            var foundCharacters = new List<int>();
            var needsAccountUpdate = false;
            var chars = Account.Characters.ToArray();
            foreach (var character in chars) {
                if (!ids.Contains(character.CharacterId)) {
                    await Database.Characters.Remove(character);
                    needsAccountUpdate = true;
                }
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
                needsAccountUpdate = true;
            }
        }
    }
}
