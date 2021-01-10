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

namespace UBLauncher.Lib {
    public class ClientInstance {
        public int Id { get; private set; }
        public string ACClientPath { get; private set; }

        public string ACClientPrefsPath { get; private set; }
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
        public Connection Connection { get; internal set; }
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

        public ClientInstance(UBNetClient net, Server server, Account account, Character character, string acClientPath, string acClientPrefsPath) {
            UBNet = net;
            Server = server;
            Account = account;
            Character = character;
            ACClientPath = acClientPath;
            ACClientPrefsPath = acClientPrefsPath;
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

            var args = "";
            if (Server.ServerType == ServerType.GDLE)
                args = $"-h {Server.Host} -p {Server.Port} -a {Account.Username}:{Account.Password} -rodat";
            else
                args = $"-h {Server.Host} -p {Server.Port} -a {Account.Username} -v {Account.Password} -rodat";

            string decalInjectPath = DecalHelpers.GetDecalLocation();

            var targetPID = Injector.RunSuspendedCommaInjectCommaAndResume(ACClientPath, args, decalInjectPath, "DecalStartup", 0);
            Id = targetPID;
            ACProcess = Process.GetProcessById(targetPID);
            ACProcess.EnableRaisingEvents = true;
            ACProcess.Exited += LauncherProc_Exited;
            Logger.Log($"Launched PID: {targetPID} for {ServerName}//{AccountName}//{CharacterName}");
            return true;
        }

        private void LauncherProc_Exited(object sender, EventArgs e) {
            if (Connection != null)
                Connection.CloseConnection(false);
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
            else if (message is ServerInfoMessage serverInfoMessage) {
                if (!string.IsNullOrEmpty(CharacterName)) {
                    UBNet.SendObject(new LoginCharacterCommandMessage(Id, Character == null ? 0 : Character.CharacterId, CharacterName));
                }
            }
        }

        /*
        async private void UpdateAccountCharacters(ClientInit characterSet) {
            var ids = characterSet.Characters.Select(c => c.Id);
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

            foreach (var character in characterSet.Characters) {
                if (foundCharacters.Contains(character.Id))
                    continue;

                var newCharacter = new Character() {
                    Name = character.Name,
                    CharacterId = character.Id,
                    AccountId = Account.Id
                };

                await Database.Characters.Add(newCharacter);
                needsAccountUpdate = true;
            }

            if (needsAccountUpdate) {
                await Database.Accounts.Update(Account);
            }
        }
        */
    }
}
