using Decal.Adapter;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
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
        private bool windowMoved;
        private DateTime windowLastMoved;

        #region imports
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
        #endregion

        public Network() {
            UBHelper.Core.GameStateChanged += Core_GameStateChanged;
            FilterCore.CM.PluginInitComplete += CM_PluginInitComplete;
            FilterCore.CM.PluginTermComplete += CM_PluginTermComplete;
            FilterCore.CM.WindowMessage += CM_WindowMessage;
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
            try {
                UBNet.SendObject(new PluginsLifcycleMessage(PluginsLifcycleMessage.EventType.Startup));
            }
            catch (Exception ex) { FilterCore.LogException(ex); }
        }

        private void CM_PluginTermComplete(object sender, EventArgs e) {
            try {
                UBNet.SendObject(new PluginsLifcycleMessage(PluginsLifcycleMessage.EventType.Shutdown));
            }
            catch (Exception ex) { FilterCore.LogException(ex); }
        }

        private void CM_WindowMessage(object sender, WindowMessageEventArgs e) {
            try {
                switch (e.Msg) {
                    case 0x0216:
                        windowMoved = true;
                        windowLastMoved = DateTime.UtcNow;
                        break;
                }
            }
            catch (Exception ex) { FilterCore.LogException(ex); }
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
                if (windowMoved && DateTime.UtcNow - windowLastMoved > TimeSpan.FromMilliseconds(500)) {
                    windowMoved = false;
                    RECT rct = new RECT();
                    GetWindowRect(FilterCore.CM.Decal.Hwnd, ref rct);
                    UBNet.SendObject(new ClientPositionMessage(rct.Left, rct.Top));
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
            FilterCore.CM.WindowMessage -= CM_WindowMessage;
            if (networkStarted) {
                CoreManager.Current.RenderFrame -= Core_RenderFrameGameThreadActions;
                UBNet.Connected -= UBNet_Connected;
                UBNet.Disconnected -= UBNet_Disconnected;
                UBNet.Dispose();
            }
        }
    }
}
