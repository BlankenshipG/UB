using System;
using System.Configuration;
using System.IO.Ports;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Dungeon;
using UtilityBelt.Lib.Settings;
using UtilityBelt.Service.Lib.Settings;
using UtilityBelt.Views;
using System.Text.RegularExpressions;

namespace UtilityBelt.Tools.Leaftide {
    [Name("Leaftide")]
    [Summary("Leaftide ILT augmentation tool")]
    [FullDescription("Tool for managing ILT augmentation calculations and planning")]
    public class Leaftide : ToolBase {

        #region Settings
        [Summary("Enabled")]
        [Hotkey("Leaftide", "Toggle Leaftide display")]
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        [Summary("WindowVisible")]
        [Hotkey("WindowVisible", "Toggle Leaftide display")]
        public readonly Setting<bool> WindowVisible = new Setting<bool>(false);

        [Summary("Enable auto chunking of Coalesced Aetheria")]
        public readonly Setting<bool> AutoChunkAetheria = new Setting<bool>(false);

        [Summary("Interval in ms for auto chunking (0 = as fast as possible)")]
        public readonly Setting<int> AetheriaChunkIntervalMs = new Setting<int>(7000);

        // Auto-Clap settings
        [Summary("Enable auto-clap (combine items for enlightened coins)")]
        public readonly Setting<bool> AutoClapEnabled = new Setting<bool>(false);

        [Summary("Interval in ms for auto-clap (0 = as fast as possible)")]
        public readonly Setting<int> AutoClapIntervalMs = new Setting<int>(7000);
        #endregion

        public Leaftide(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            base.Init();

            try {
                // Listen for window visibility changes
                WindowVisible.Changed += WindowVisible_Changed;

                // Listen for tool enable/disable
                Enabled.Changed += Enabled_Changed;

                // Set initial state - delay to ensure view is ready
                var initTimer = new System.Windows.Forms.Timer();
                initTimer.Interval = 1000; // Wait 1 second for view to be ready
                initTimer.Tick += (s, e) => {
                    initTimer.Stop();
                    initTimer.Dispose();
                    try {
                        //Logger.WriteToChat($"Leaftide tool initializing with Enabled={Enabled.Value}, WindowVisible={WindowVisible.Value}");
                        UpdateViewState();
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"Error in delayed init: {ex.Message}");
                        Logger.LogException(ex);
                    }
                };
                initTimer.Start();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateViewState() {
            try {
                Logger.WriteToChat($"UpdateViewState called: Enabled={Enabled.Value}, WindowVisible={WindowVisible.Value}");

                if (UB?.LeaftideView != null) {
                    if (Enabled.Value) {
                        // Tool is enabled - show in bar and handle window visibility
                        //Logger.WriteToChat("Leaftide enabled - showing in bar");
                        UB.LeaftideView.ShowInBar();

                        // Show window if WindowVisible is true
                        if (WindowVisible.Value) {
                            //Logger.WriteToChat("Showing Leaftide window");
                            UB.LeaftideView.Show();
                        }
                        else {
                            //Logger.WriteToChat("Hiding Leaftide window (but keeping in bar)");
                            UB.LeaftideView.Hide();
                        }
                    }
                    else {
                        // Tool is disabled - hide from bar completely (no icon slot)
                        //Logger.WriteToChat("Leaftide disabled - hiding from bar completely");
                        UB.LeaftideView.HideFromBar();
                        UB.LeaftideView.Hide();
                    }
                }
                else {
                    Logger.WriteToChat("UB.LeaftideView is null in UpdateViewState");
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Error in UpdateViewState: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void WindowVisible_Changed(object sender, SettingChangedEventArgs e) {
            try {
                if (UB?.LeaftideView != null && Enabled.Value) {
                    if (WindowVisible.Value) {
                        UB.LeaftideView.Show();
                    }
                    else {
                        UB.LeaftideView.Hide();
                    }
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void Enabled_Changed(object sender, SettingChangedEventArgs e) {
            try {
                Logger.WriteToChat($"Leaftide Enabled changed to: {Enabled.Value}");

                if (Enabled.Value) {
                    // Tool was enabled - show in bar and open window
                    Logger.WriteToChat("Leaftide tool was enabled - creating bar icon and opening window");

                    // Set WindowVisible to true so the window openss
                    //WindowVisible.Value = true;

                    // Update view state (this will show bar icon and window)
                    UpdateViewState();
                }
                else {
                    // Tool was disabled - remove from bar completely (removes icon slot)
                    Logger.WriteToChat("Leaftide tool was disabled - removing bar icon completely");
                    if (UB?.LeaftideView != null) {
                        UB.LeaftideView.HideFromBar();
                        UB.LeaftideView.Hide();
                        Logger.WriteToChat("Successfully removed Leaftide from bar");
                    }
                    else {
                        Logger.WriteToChat("ERROR: UB.LeaftideView is null when trying to hide");
                    }

                    // Set WindowVisible to false when disabled
                    Logger.WriteToChat("Setting WindowVisible to false");
                    WindowVisible.Value = false;
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"ERROR in Enabled_Changed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        [CommandPattern("chunkstatus", @"^$")]
        public void DoChunkStatus(string command, Match args) {
            if (UB.LeaftideView != null)
                UB.LeaftideView.DoChunkStatusCommand(command);
            else
                Logger.WriteToChat("[AetheriaChunk] LeaftideView is not initialized.");
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue && disposing) {
                try {
                    if (WindowVisible != null) {
                        WindowVisible.Changed -= WindowVisible_Changed;
                    }
                    if (Enabled != null) {
                        Enabled.Changed -= Enabled_Changed;
                    }
                }
                catch (Exception ex) {
                    Logger.LogException(ex);
                }
            }
            base.Dispose(disposing);
        }
    }
}