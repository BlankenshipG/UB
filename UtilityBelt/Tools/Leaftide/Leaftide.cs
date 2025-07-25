using System;
using System.Configuration;
using System.IO.Ports;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Dungeon;
using UtilityBelt.Lib.Settings;
using UtilityBelt.Service.Lib.Settings;
using UtilityBelt.Views;
using System.Text.RegularExpressions;
using System.Linq;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Decal.Filters;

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


        [Summary("This is the level aetheria you want to chunk under.")]
        public readonly Setting<int> ChunkUnderLevel = new Setting<int>(4);

        // Auto-Clap settings
        [Summary("Enable auto-clap (combine items for enlightened coins)")]
        public readonly Setting<bool> AutoClapEnabled = new Setting<bool>(false);

        [Summary("Interval in ms for auto-clap (0 = as fast as possible)")]
        public readonly Setting<int> AutoClapIntervalMs = new Setting<int>(7000);
        #endregion

        // === Aetheria Auto-Chunking Logic (moved from LeaftideView) ===
        private bool autoChunkImmediateMode = false;
        private bool waitingForChunkResult = false;
        private double lastChunkTime = 0;
        private string lastCombatMode = "peace";
        private double waitingSince = 0;
        private const double WaitingFailsafeMs = 15000; // 15 seconds
        private bool chunkInterruptedByCombat = false;
        private string lastSkipReason = null;
        private double lastSkipLogTime = 0;
        private bool renderFrameSubscribed = false;
        private double lastChunkCheckTime = 0;
        private const int ChunkCheckIntervalMs = 500;
        private int lastBusyState = 0;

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
                        Logger.WriteToChat($"Leaftide tool initializing with Enabled={Enabled.Value}, WindowVisible={WindowVisible.Value}");
                        UpdateViewState();
                        AutoChunkAetheria.Changed += (s, e) => UpdateRenderFrameSubscription();
                        UpdateRenderFrameSubscription();
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"Error in delayed inits: {ex.Message}");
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
            this.DoChunkStatusCommand();
        }

        private void UpdateRenderFrameSubscription() {
            if (AutoChunkAetheria.Value && !renderFrameSubscribed) {
                UB.Core.RenderFrame += Core_RenderFrame_AutoChunk;
                UB.Core.ChatBoxMessage += Core_ChatBoxMessage;
                renderFrameSubscribed = true;
                Logger.WriteToChat("[AetheriaChunk] Subscribed to RenderFrame and ChatBoxMessage");
            } else if (!AutoChunkAetheria.Value && renderFrameSubscribed) {
                UB.Core.RenderFrame -= Core_RenderFrame_AutoChunk;
                UB.Core.ChatBoxMessage -= Core_ChatBoxMessage;
                renderFrameSubscribed = false;
                Logger.WriteToChat("[AetheriaChunk] Unsubscribed from RenderFrame and ChatBoxMessage");
            }
        }

        private void Core_RenderFrame_AutoChunk(object sender, EventArgs e) {
            //Logger.WriteToChat($"[AetheriaChunk] render");
            double now = Environment.TickCount;
            //Logger.WriteToChat("now: " + now.ToString());
            //Logger.WriteToChat("lastChunkCheckTime: " + lastChunkCheckTime.ToString());
            //Logger.WriteToChat("ChunkCheckIntervalMs: " + ChunkCheckIntervalMs.ToString());
            if (lastChunkCheckTime == 0) lastChunkCheckTime = now;
            if (now - lastChunkCheckTime < ChunkCheckIntervalMs) return;
            lastChunkCheckTime = now;

            string currentMode = UB.Core.Actions.CombatMode.ToString().ToLower();
            int busyState = UB.Core.Actions.BusyState;
            //Logger.WriteToChat("currentMode: " + currentMode);
            //Logger.WriteToChat("lastCombatMode: " + lastCombatMode);
            if (lastCombatMode != currentMode) {
                lastCombatMode = currentMode;
                Logger.WriteToChat($"[AetheriaChunk] Combat mode changed: {lastCombatMode} -> {currentMode}");
            }
            if (lastBusyState != busyState) {
                Logger.WriteToChat($"[AetheriaChunk] BusyState changed: {lastBusyState} -> {busyState}");
            }
            lastBusyState = busyState;

            // Detect entering combat
            if (lastCombatMode == "peace" && currentMode != "peace") {
                Logger.WriteToChat($"[AetheriaChunk] Transition: peace -> {currentMode}");
                if (waitingForChunkResult) {
                    Logger.WriteToChat("[AetheriaChunk] Entered combat while waiting for chunk result. Resetting waitingForChunkResult.");
                    Logger.WriteToChat("Entered combat while waiting for chunk result. Resetting waitingForChunkResult.");
                    waitingForChunkResult = false;
                    chunkInterruptedByCombat = true;
                } else {
                    chunkInterruptedByCombat = false;
                }
            }
            // Detect returning to peace
            if (lastCombatMode != "peace" && currentMode == "peace") {
                Logger.Debug($"[AetheriaChunk] Transition: {lastCombatMode} -> peace");
                if (chunkInterruptedByCombat) {
                    Logger.WriteToChat("[AetheriaChunk] Returned to peace after chunk was interrupted by combat. Ready to resume chunking.");
                    Logger.Debug("Returned to peace after chunk was interrupted by combat. Ready to resume chunking.");
                    chunkInterruptedByCombat = false;
                } else {
                    Logger.Debug("Returned to peace, but no chunk was interrupted.");
                }
            }

            // Failsafe: if waitingForChunkResult is stuck for too long, force reset
            if (waitingForChunkResult && (Environment.TickCount - waitingSince > WaitingFailsafeMs)) {
                Logger.WriteToChat($"[AetheriaChunk] Failsafe: waitingForChunkResult stuck for over 15s, forcing reset.");
                Logger.Debug($"Failsafe: waitingForChunkResult stuck for over 15s, forcing reset.");
                waitingForChunkResult = false;
                chunkInterruptedByCombat = false;
            }
            // Timeout: if waitingForChunkResult is true for more than 5 seconds, reset
            if (waitingForChunkResult && (Environment.TickCount - waitingSince > 5000)) {
                Logger.WriteToChat("[AetheriaChunk] Timeout: Resetting waitingForChunkResult after 5s (RenderFrame).");
                Logger.Debug("Timeout: Resetting waitingForChunkResult after 5s (RenderFrame).");
                waitingForChunkResult = false;
                chunkInterruptedByCombat = false;
            }
            //Logger.WriteToChat(AetheriaChunkIntervalMs.Value.ToString());
            if (!AutoChunkAetheria.Value) return;
            int interval = AetheriaChunkIntervalMs.Value;
            if (interval > 0) {
                // Interval mode
                autoChunkImmediateMode = false;
                double intervalNow = Environment.TickCount;
                if (intervalNow - lastChunkTime >= interval) {
                    if (!waitingForChunkResult && UB.Core.Actions.BusyState == 0) {
                        Logger.Debug("[AetheriaChunk] Attempting chunk (interval mode)");
                        var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
                        var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");
                        var eligibleAetheria = allAetheria.FirstOrDefault(a => a.ObjectClass == ObjectClass.Gem && a.Values((LongValueKey)319, 0) < ChunkUnderLevel);
                        if (hammer == null || eligibleAetheria == null) {
                            string skipReason = $"[AetheriaChunk] Skipping: hammer found={hammer != null}, eligibleAetheria found={eligibleAetheria != null}";
                            if (lastSkipReason != skipReason || Environment.TickCount - lastSkipLogTime > 1000) {
                                Logger.Debug(skipReason);
                                lastSkipReason = skipReason;
                                lastSkipLogTime = Environment.TickCount;
                            }
                        } else {
                            bool didChunk = RunAetheriaChunkLogic(hammer, eligibleAetheria);
                            if (didChunk) {
                                waitingForChunkResult = true;
                                waitingSince = Environment.TickCount;
                                Logger.Debug("waitingForChunkResult set to true (interval mode)");
                            }
                        }
                    } else {
                        Logger.Debug($"[AetheriaChunk] Skipped chunk (interval mode): waitingForChunkResult={waitingForChunkResult}, BusyState={UB.Core.Actions.BusyState}");
                    }
                    lastChunkTime = intervalNow;
                }
            } else {
                // Immediate mode
                autoChunkImmediateMode = true;
                if (!waitingForChunkResult && UB.Core.Actions.BusyState == 0) {
                    Logger.Debug("[AetheriaChunk] Attempting chunk (immediate mode)");
                    var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
                    var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");
                    var eligibleAetheria = allAetheria.FirstOrDefault(a => a.ObjectClass == ObjectClass.Gem && a.Values((LongValueKey)319, 0) < ChunkUnderLevel);
                    if (hammer == null || eligibleAetheria == null) {
                        string skipReason = $"[AetheriaChunk] Skipping: hammer found={hammer != null}, eligibleAetheria found={eligibleAetheria != null}";
                        if (lastSkipReason != skipReason || Environment.TickCount - lastSkipLogTime > 1000) {
                            Logger.Debug(skipReason);
                            lastSkipReason = skipReason;
                            lastSkipLogTime = Environment.TickCount;
                        }
                    } else {
                        bool didChunk = RunAetheriaChunkLogic(hammer, eligibleAetheria);
                        if (didChunk) {
                            waitingForChunkResult = true;
                            waitingSince = Environment.TickCount;
                            Logger.Debug("waitingForChunkResult set to true (immediate mode)");
                        }
                    }
                } else {
                    Logger.Debug($"[AetheriaChunk] Skipped chunk (immediate mode): waitingForChunkResult={waitingForChunkResult}, BusyState={UB.Core.Actions.BusyState}");
                }
            }
        }

        private bool RunAetheriaChunkLogic(WorldObject hammer, WorldObject aetheria) {
            try {
                if (!AutoChunkAetheria.Value) {
                    Logger.Debug("[AetheriaChunk] Skipped: AutoChunkAetheria is disabled.");
                    return false;
                }
                if (UB.Core.Actions.CombatMode.ToString().ToLower() != "peace") {
                    Logger.Debug("[AetheriaChunk] Skipped: Not in peace mode.");
                    return false;
                }
                if (hammer == null) {
                    Logger.Debug("[AetheriaChunk] Skipped: No Lugian Aetheria Hammer found.");
                    return false;
                }
                if (aetheria == null || aetheria.ObjectClass != ObjectClass.Gem || aetheria.Values((LongValueKey)319, 0) >= ChunkUnderLevel) {
                    return false;
                }
                Logger.WriteToChat($"[AetheriaChunk] Hammer: {hammer.Name} (ID: {hammer.Id})");
                Logger.WriteToChat($"[AetheriaChunk] Aetheria: {aetheria.Name} (ID: {aetheria.Id}, ObjectClass: {aetheria.ObjectClass}, Level: {aetheria.Values((LongValueKey)319, 0)})");
                Logger.WriteToChat($"[AetheriaChunk] BusyState before: {UB.Core.Actions.BusyState}");
                UB.Core.Actions.SelectItem(aetheria.Id);
                UB.Core.Actions.UseItem(hammer.Id, 1, aetheria.Id);
                Logger.WriteToChat($"[AetheriaChunk] BusyState after: {UB.Core.Actions.BusyState}");
                return true;
            } catch (Exception ex) { Logger.Debug($"[AetheriaChunk] Exception: {ex.Message}"); return false; }
        }

        private void Core_ChatBoxMessage(object sender, Decal.Adapter.ChatTextInterceptEventArgs e) {
            try {
                if (waitingForChunkResult && e.Text != null && e.Text.Contains("You smash the aetheria with the hammer.")) {
                    waitingForChunkResult = false;
                    Logger.WriteToChat("[AetheriaChunk] Success message detected, ready for next chunk.");
                }
            } catch { }
        }

        // Optionally, add a public method to output chunking state for debugging
        public void DoChunkStatusCommand() {
            var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
            var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");
            var eligibleAetheria = allAetheria.FirstOrDefault(a => a.ObjectClass == ObjectClass.Gem && a.Values((LongValueKey)319, 0) < ChunkUnderLevel);
            Logger.WriteToChat($"[AetheriaChunk] waitingForChunkResult={waitingForChunkResult}, autoChunkImmediateMode={autoChunkImmediateMode}, lastCombatMode={lastCombatMode}, chunkInterruptedByCombat={chunkInterruptedByCombat}, BusyState={UB.Core.Actions.BusyState}, hammer found={hammer != null}, eligibleAetheria found={eligibleAetheria != null} renderFrameSubscribed status={renderFrameSubscribed}");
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
                    if (AutoChunkAetheria != null) {
                        AutoChunkAetheria.Changed -= (s, e) => UpdateRenderFrameSubscription();
                    }
                    // Properly unsubscribe from RenderFrame if subscribed
                    if (renderFrameSubscribed) {
                        UB.Core.RenderFrame -= Core_RenderFrame_AutoChunk;
                        UB.Core.ChatBoxMessage -= Core_ChatBoxMessage;
                        renderFrameSubscribed = false;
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