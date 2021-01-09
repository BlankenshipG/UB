using Decal.Adapter;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using UBNetworking;
using UBNetworking.Messages;

namespace UBLoader.Tools {
    public class Network : IDisposable {
        public UBNetClient UBNet { get; private set; }
        private ConcurrentQueue<Action> GameThreadActionQueue = new ConcurrentQueue<Action>();

        private bool networkStarted = false;

        public Network() {
            UBHelper.Core.GameStateChanged += Core_GameStateChanged;
            TryStartNetwork();
        }

        private void Core_GameStateChanged(UBHelper.GameState previous, UBHelper.GameState new_state) {
            switch (new_state) {
                case UBHelper.GameState.Character_Select_Screen:
                    UBNet.SendObject(new ServerInfoMessage("server-TODO", "account-TODO", UBHelper.Core.CharacterSet));
                    break;
                case UBHelper.GameState.Entering_Game:
                    UBNet.SendObject(new LoginMessage(UBHelper.Core.LoginCharacterID, UBHelper.Core.CharacterSet[UBHelper.Core.LoginCharacterID]));
                    break;
                case UBHelper.GameState.Logging_Out:
                    UBNet.SendObject(new LogoffMessage(UBHelper.Core.LoginCharacterID, UBHelper.Core.CharacterSet[UBHelper.Core.LoginCharacterID]));
                    break;
            }
            UBNet.SendObject(new GameStateChangeMessage((GameStateChangeMessage.GameStateType)new_state));
        }

        private void TryStartNetwork() {
            if (networkStarted)
                return;

            UBNet = new UBNetClient(FilterCore.Global.ServerHost, FilterCore.Global.ServerPort, FilterCore.LogException, RunOnGameThread);
            UBNet.Connected += UBNet_Connected;
            UBNet.Disconnected += UBNet_Disconnected;
            CoreManager.Current.RenderFrame += Core_RenderFrameGameThreadActions;
            networkStarted = true;

            UBNet.SendObject("ClientInitMessage", new ClientInitMessage(Process.GetCurrentProcess().Id, UBHelper.Core.Client_HWND, "ACClient Test", ClientInitMessage.ClientTypeEnum.ACClient));
        }

        private void UBNet_Connected(object sender, EventArgs e) {
            FilterCore.LogError($"UBNet_Connected");
        }

        private void UBNet_Disconnected(object sender, EventArgs e) {
            FilterCore.LogError($"UBNet_Disconnected");
            UBNet.Connected -= UBNet_Connected;
            UBNet.Disconnected -= UBNet_Disconnected;
            CoreManager.Current.RenderFrame -= Core_RenderFrameGameThreadActions;
            UBNet.Dispose();
            UBNet = null;
            networkStarted = false;
        }

        private void Core_RenderFrameGameThreadActions(object sender, EventArgs e) {
            try {
                while (GameThreadActionQueue.TryDequeue(out Action action)) {
                    action.Invoke();
                }
            }
            catch (Exception ex) { FilterCore.LogException(ex); }
        }

        public void RunOnGameThread(Action action) {
            GameThreadActionQueue.Enqueue(action);
        }

        public void Dispose() {
            UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
            if (networkStarted) {
                CoreManager.Current.RenderFrame -= Core_RenderFrameGameThreadActions;
                UBNet.Connected -= UBNet_Connected;
                UBNet.Disconnected -= UBNet_Disconnected;
                UBNet.Dispose();
            }
        }
    }
}
