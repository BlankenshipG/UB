using Decal.Adapter;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using UBNetworking;
using UBNetworking.Messages;
using UBNetworking.Models;

namespace UBLoader.Tools {
    public class Network : IDisposable {
        public UBNetClient UBNet { get; private set; }

        private ConcurrentQueue<Action> GameThreadActionQueue = new ConcurrentQueue<Action>();
        private ACClientStateMessage clientState = new ACClientStateMessage();
        private bool networkStarted = false;

        public Network() {
            UBHelper.Core.GameStateChanged += Core_GameStateChanged;
            FilterCore.CM.PluginInitComplete += CM_PluginInitComplete;
            FilterCore.CM.PluginTermComplete += CM_PluginTermComplete;
            TryStartNetwork();
        }

        private void Core_GameStateChanged(UBHelper.GameState previous, UBHelper.GameState new_state) {
            clientState.GameState = (ACClientStateMessage.GameStateType)new_state;
            clientState.Characters = UBHelper.Core.CharacterSet;
            clientState.WorldName = UBHelper.Core.WorldName;
            clientState.CurrentCharacter = UBHelper.Core.LoginCharacterID;
            UBNet.SendObject(clientState);
        }

        private void CM_PluginInitComplete(object sender, EventArgs e) {
            UBNet.SendObject(new PluginsLifcycleMessage(PluginsLifcycleMessage.EventType.Startup));
        }

        private void CM_PluginTermComplete(object sender, EventArgs e) {
            UBNet.SendObject(new PluginsLifcycleMessage(PluginsLifcycleMessage.EventType.Shutdown));
        }

        private void TryStartNetwork() {
            if (networkStarted)
                return;

            UBNet = new UBNetClient(FilterCore.Global.ServerHost, FilterCore.Global.ServerPort, FilterCore.LogException, RunOnGameThread);
            UBNet.Connected += UBNet_Connected;
            UBNet.Disconnected += UBNet_Disconnected;
            CoreManager.Current.RenderFrame += Core_RenderFrameGameThreadActions;
            networkStarted = true;
        }

        private void UBNet_Connected(object sender, EventArgs e) {
            UBNet.SendObject(new ClientInitMessage(Process.GetCurrentProcess().Id, UBHelper.Core.Client_HWND, "ACClient Test", ClientInitMessage.ClientTypeEnum.ACClient));
        }

        private void UBNet_Disconnected(object sender, EventArgs e) {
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
            FilterCore.CM.PluginInitComplete -= CM_PluginInitComplete;
            FilterCore.CM.PluginTermComplete -= CM_PluginTermComplete;
            if (networkStarted) {
                CoreManager.Current.RenderFrame -= Core_RenderFrameGameThreadActions;
                UBNet.Connected -= UBNet_Connected;
                UBNet.Disconnected -= UBNet_Disconnected;
                UBNet.Dispose();
            }
        }
    }
}
