using Decal.Adapter;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using UBNetworking;
using UBNetworking.Messages;

namespace UBLoader.Lib {
    public class Network : IDisposable {
        public UBNetClient UBNet { get; private set; }
        private ConcurrentQueue<Action> GameThreadActionQueue = new ConcurrentQueue<Action>();

        private bool networkStarted = false;

        public Network() {
            UBHelper.Core.GameStateChanged += Core_GameStateChanged;
        }

        private void Core_GameStateChanged(UBHelper.GameState previous, UBHelper.GameState new_state) {
            switch (new_state) {
                case UBHelper.GameState.Character_Select_Screen:
                    TryStartNetwork();
                    break;
            }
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
            UBNet.SendObject("ClientInitMessage", new ClientInitMessage(Process.GetCurrentProcess().Id, (int)CoreManager.Current.Decal.Hwnd, "ACClient Test", ClientInitMessage.ClientTypeEnum.ACClient, UBHelper.Core.CharacterSet));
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
            if (networkStarted) {
                CoreManager.Current.RenderFrame -= Core_RenderFrameGameThreadActions;
                UBNet.Connected -= UBNet_Connected;
                UBNet.Disconnected -= UBNet_Disconnected;
                UBNet.Dispose();
            }
        }
    }
}
