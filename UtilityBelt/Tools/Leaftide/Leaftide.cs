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
        public readonly Setting<int> AutoChunkIntervalMs = new Setting<int>(7000);

        [Summary("Timeout in ms for waiting for chunk result (default: 10000)")]
        public readonly Setting<int> AutoChunkTimeoutMs = new Setting<int>(10000);

        [Summary("This is the level aetheria you want to chunk under.")]
        public readonly Setting<int> ChunkUnderLevel = new Setting<int>(4);

        // Auto-Clap settings
        [Summary("Enable auto-clap (combine items for enlightened coins)")]
        public readonly Setting<bool> AutoClapEnabled = new Setting<bool>(false);

        [Summary("Interval in ms for auto-clap (0 = as fast as possible, minimum 1000ms)")]
        public readonly Setting<int> AutoClapIntervalMs = new Setting<int>(7000);
        #endregion

        // Simplified Auto-Chunk variables
        private bool waitingForChunkResult = false;
        private DateTime lastChunkTime = DateTime.MinValue;
        private DateTime lastClapTime = DateTime.MinValue;
        private bool renderFrameSubscribed = false;
        private int retryCount = 0;
        private const int MaxRetries = 3;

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
                        Logger.Debug($"Leaftide tool initializing with Enabled={Enabled.Value}, WindowVisible={WindowVisible.Value}");
                        UpdateViewState();
                        AutoChunkAetheria.Changed += (s, e) => UpdateRenderFrameSubscription();
                        UpdateRenderFrameSubscription();
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Error in delayed inits: {ex.Message}");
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
                Logger.Debug($"UpdateViewState called: Enabled={Enabled.Value}, WindowVisible={WindowVisible.Value}");

                if (UB?.LeaftideView != null) {
                    if (Enabled.Value) {
                        // Tool is enabled - show in bar and handle window visibility
                        //Logger.Debug("Leaftide enabled - showing in bar");
                        UB.LeaftideView.ShowInBar();

                        // Show window if WindowVisible is true
                        if (WindowVisible.Value) {
                            //Logger.Debug("Showing Leaftide window");
                            UB.LeaftideView.Show();
                        }
                        else {
                            //Logger.Debug("Hiding Leaftide window (but keeping in bar)");
                            UB.LeaftideView.Hide();
                        }
                    }
                    else {
                        // Tool is disabled - hide from bar completely (no icon slot)
                        //Logger.Debug("Leaftide disabled - hiding from bar completely");
                        UB.LeaftideView.HideFromBar();
                        UB.LeaftideView.Hide();
                    }
                }
                else {
                    Logger.Debug("UB.LeaftideView is null in UpdateViewState");
                }
            }
            catch (Exception ex) {
                Logger.Debug($"Error in UpdateViewState: {ex.Message}");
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
                Logger.Debug($"Leaftide Enabled changed to: {Enabled.Value}");

                if (Enabled.Value) {
                    // Tool was enabled - show in bar and open window
                    Logger.Debug("Leaftide tool was enabled - creating bar icon and opening window");

                    // Set WindowVisible to true so the window openss
                    //WindowVisible.Value = true;

                    // Update view state (this will show bar icon and window)
                    UpdateViewState();
                }
                else {
                    // Tool was disabled - remove from bar completely (removes icon slot)
                    Logger.Debug("Leaftide tool was disabled - removing bar icon completely");
                    if (UB?.LeaftideView != null) {
                        UB.LeaftideView.HideFromBar();
                        UB.LeaftideView.Hide();
                        Logger.Debug("Successfully removed Leaftide from bar");
                    }
                    else {
                        Logger.Debug("ERROR: UB.LeaftideView is null when trying to hide");
                    }

                    // Set WindowVisible to false when disabled
                    Logger.Debug("Setting WindowVisible to false");
                    WindowVisible.Value = false;
                }
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR in Enabled_Changed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        [CommandPattern("chunkstatus", @"^$")]
        public void DoChunkStatus(string command, Match args) {
            DoChunkStatusCommand();
        }

        [CommandPattern("chunkdebug", @"^$")]
        public void DoChunkDebug(string command, Match args) {
            long timeWaiting = waitingForChunkResult ? (long)(DateTime.Now - lastChunkTime).TotalMilliseconds : 0;
            
            Logger.WriteToChat($"[AutoChunk] Debug Info:");
            Logger.WriteToChat($"  Enabled: {AutoChunkAetheria.Value}");
            Logger.WriteToChat($"  Interval: {AutoChunkIntervalMs.Value}ms");
            Logger.WriteToChat($"  Timeout: {AutoChunkTimeoutMs.Value}ms");
            Logger.WriteToChat($"  Waiting for result: {waitingForChunkResult}");
            Logger.WriteToChat($"  Time waiting: {timeWaiting}ms");
            Logger.WriteToChat($"  BusyState: {UB.Core.Actions.BusyState}");
            Logger.WriteToChat($"  Combat mode: {UB.Core.Actions.CombatMode}");
            Logger.WriteToChat($"  Retry count: {retryCount}/{MaxRetries}");
            
            var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
            var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");
            var eligibleAetheria = allAetheria.FirstOrDefault(a => a.ObjectClass == ObjectClass.Gem && a.Values((LongValueKey)319, 0) < ChunkUnderLevel);
            
            Logger.WriteToChat($"  Hammer found: {hammer != null}");
            Logger.WriteToChat($"  Eligible aetheria found: {eligibleAetheria != null}");
            if (eligibleAetheria != null) {
                Logger.WriteToChat($"  Aetheria level: {eligibleAetheria.Values((LongValueKey)319, 0)}");
            }
                }

        [CommandPattern("chunkreset", @"^$")]
        public void DoChunkReset(string command, Match args) {
            waitingForChunkResult = false;
            retryCount = 0;
            lastChunkTime = DateTime.Now;
            Logger.WriteToChat("[AutoChunk] Manually reset - ready to chunk again");
        }

        [CommandPattern("clapstatus", @"^$")]
        public void DoClapStatus(string command, Match args) {
            var inv = UB.Core.WorldFilter.GetInventory();
            bool hasRed = inv.Any(i => i.Name == "Coalesced Aetheria" && i.Type == 42636 && i.Values((LongValueKey)319, 0) <= 3);
            bool hasBlue = inv.Any(i => i.Name == "Coalesced Aetheria" && i.Type == 42635 && i.Values((LongValueKey)319, 0) <= 3);
            bool hasEmpTrinket = inv.Any(i => i.Name == "Ancient Empyrean Trinket");
            bool hasFalaTrinket = inv.Any(i => i.Name == "Ancient Falatacot Trinket");
            
            // Show all aetheria levels for debugging
            var redAetheria = inv.Where(i => i.Name == "Coalesced Aetheria" && i.Type == 42636).ToList();
            var blueAetheria = inv.Where(i => i.Name == "Coalesced Aetheria" && i.Type == 42635).ToList();
            
            Logger.WriteToChat($"[AutoClap] Status:");
            Logger.WriteToChat($"  Enabled: {AutoClapEnabled.Value}");
            Logger.WriteToChat($"  Interval: {AutoClapIntervalMs.Value}ms (min 1000ms)");
            Logger.WriteToChat($"  Last clap: {lastClapTime}");
            Logger.WriteToChat($"  BusyState: {UB.Core.Actions.BusyState}");
            Logger.WriteToChat($"  Red Aetheria (≤3): {hasRed} ({redAetheria.Count} total)");
            Logger.WriteToChat($"  Blue Aetheria (≤3): {hasBlue} ({blueAetheria.Count} total)");
            Logger.WriteToChat($"  Empyrean Trinket: {hasEmpTrinket}");
            Logger.WriteToChat($"  Falatacot Trinket: {hasFalaTrinket}");
            Logger.WriteToChat($"  Can clap: {((hasRed && hasEmpTrinket) || (hasBlue && hasFalaTrinket))}");
            
            // Show aetheria levels
            if (redAetheria.Any()) {
                var levels = redAetheria.Select(a => a.Values((LongValueKey)319, 0)).OrderBy(l => l);
                Logger.WriteToChat($"  Red Aetheria levels: {string.Join(", ", levels)}");
            }
            if (blueAetheria.Any()) {
                var levels = blueAetheria.Select(a => a.Values((LongValueKey)319, 0)).OrderBy(l => l);
                Logger.WriteToChat($"  Blue Aetheria levels: {string.Join(", ", levels)}");
            }
        }

        private void UpdateRenderFrameSubscription() {
            bool shouldSubscribe = AutoChunkAetheria.Value || AutoClapEnabled.Value;
            if (shouldSubscribe && !renderFrameSubscribed) {
                UB.Core.RenderFrame += Core_RenderFrame_AutoActions;
                UB.Core.ChatBoxMessage += Core_ChatBoxMessage;
                renderFrameSubscribed = true;
                Logger.Debug("[Leaftide] Subscribed to RenderFrame and ChatBoxMessage");
            } else if (!shouldSubscribe && renderFrameSubscribed) {
                UB.Core.RenderFrame -= Core_RenderFrame_AutoActions;
                UB.Core.ChatBoxMessage -= Core_ChatBoxMessage;
                renderFrameSubscribed = false;
                Logger.Debug("[Leaftide] Unsubscribed from RenderFrame and ChatBoxMessage");
            }
        }

        private void Core_RenderFrame_AutoActions(object sender, EventArgs e) {
            // Auto-Chunk Logic - Add timeout fallback with retry
            if (waitingForChunkResult) {
                double timeSinceChunk = (DateTime.Now - lastChunkTime).TotalMilliseconds;
                Logger.Debug($"[AutoChunk] Waiting for result: {timeSinceChunk:F0}ms / {AutoChunkTimeoutMs.Value}ms timeout");
                
                if (timeSinceChunk > AutoChunkTimeoutMs.Value) {
                    Logger.Debug($"[AutoChunk] Timeout after {AutoChunkTimeoutMs.Value}ms, retry {retryCount + 1}/{MaxRetries}");
                    waitingForChunkResult = false;
                    
                    // Retry if we haven't exceeded max retries
                    if (retryCount < MaxRetries) {
                        retryCount++;
                        Logger.Debug($"[AutoChunk] Retrying chunk attempt {retryCount}/{MaxRetries}");
                        // Don't reset lastChunkTime so it retries immediately
                    } else {
                        Logger.Debug("[AutoChunk] Max retries exceeded, waiting for next interval");
                        retryCount = 0;
                        lastChunkTime = DateTime.Now; // Reset for next interval
                    }
                }
            }
            
            // Only proceed if not busy and at least one auto-action is enabled
            if (UB.Core.Actions.BusyState != 0) return;
            if (!AutoChunkAetheria.Value && !AutoClapEnabled.Value) return;
            
            // Single inventory scan for efficiency
            var inv = UB.Core.WorldFilter.GetInventory();
            bool hasEmpTrinket = inv.Any(i => i.Name == "Ancient Empyrean Trinket");
            bool hasFalaTrinket = inv.Any(i => i.Name == "Ancient Falatacot Trinket");
            bool hasClappingMaterials = hasEmpTrinket || hasFalaTrinket;
            
            // Priority 1: Auto-Clap (when materials available)
            if (AutoClapEnabled.Value) {
                int clapInterval = Math.Max(AutoClapIntervalMs.Value, 1000);
                bool shouldClap = clapInterval == 0 || (DateTime.Now - lastClapTime).TotalMilliseconds >= clapInterval;
                
                if (shouldClap) {
                    // Check for Red Coalesced Aetheria (Type 42636) - level 3 and below only
                    bool hasRed = inv.Any(i => i.Name == "Coalesced Aetheria" && i.Type == 42636 && i.Values((LongValueKey)319, 0) <= 3);
                    bool hasBlue = inv.Any(i => i.Name == "Coalesced Aetheria" && i.Type == 42635 && i.Values((LongValueKey)319, 0) <= 3);
                    
                    // Only clap if we have both aetheria AND the required trinkets
                    bool canClapRed = hasRed && hasEmpTrinket;
                    bool canClapBlue = hasBlue && hasFalaTrinket;
                    
                    if (canClapRed || canClapBlue) {
                        Logger.Debug("[AutoClap] Materials available, executing /clap all");
                        UB.Core.Actions.InvokeChatParser("/clap all");
                        lastClapTime = DateTime.Now;
                        return; // Exit early since clapping was successful
                    }
                }
            }
            
            // Priority 2: Auto-Chunk (only when clapping not possible and in peace mode)
            if (AutoChunkAetheria.Value && !waitingForChunkResult) {
                // Only check for clapping materials if clap is enabled
                bool shouldSkipChunking = AutoClapEnabled.Value && hasClappingMaterials;
                
                if (!shouldSkipChunking) {
                    // Check if we're in peace mode (CombatMode == Peace and BusyState == 0)
                    bool inPeaceMode = UB.Core.Actions.CombatMode == CombatState.Peace;
                    
                    if (inPeaceMode) {
                        int interval = AutoChunkIntervalMs.Value;
                        bool shouldChunk = interval == 0 || (DateTime.Now - lastChunkTime).TotalMilliseconds >= interval;
                        
                        if (shouldChunk) {
                            var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
                            var allAetheria = inv.Where(item => item.Name == "Coalesced Aetheria");
                            
                            if (UB.Assessor.NeedsInventoryData(allAetheria.Select(a => a.Id))) {
                                Logger.Debug("[AutoChunk] Waiting for aetheria data to load (assessor)");
                                return;
                            }
                            
                            var eligibleAetheria = allAetheria
                                .Where(a => a.ObjectClass == ObjectClass.Gem)
                                .Select(a => new { Obj = a, Level = a.Values((LongValueKey)319, 0) })
                                .Where(x => x.Level > 0 && x.Level < ChunkUnderLevel)
                                .Select(x => x.Obj)
                                .FirstOrDefault();
                                
                            if (hammer != null && eligibleAetheria != null) {
                                UB.Core.Actions.SelectItem(eligibleAetheria.Id);
                                UB.Core.Actions.UseItem(hammer.Id, 1, eligibleAetheria.Id);
                                waitingForChunkResult = true;
                                lastChunkTime = DateTime.Now;
                                Logger.Debug($"[AutoChunk] Attempting chunk (retry {retryCount + 1}/{MaxRetries})");
                            }
                        }
                    } else {
                        Logger.Debug("[AutoChunk] Skipping chunk - not in peace mode (required for safety)");
                    }
                } else {
                    Logger.Debug("[AutoChunk] Skipping chunk - clapping materials available (clapping takes priority)");
                }
            }
        }

        private void Core_ChatBoxMessage(object sender, Decal.Adapter.ChatTextInterceptEventArgs e) {
            if (waitingForChunkResult && e.Text != null) {
                // Debug: Log all messages when waiting for chunk result
                Logger.Debug($"[AutoChunk] Received message while waiting: {e.Text}");
                
                // Simple success/failure detection
                if (e.Text.Contains("You smash the aetheria with the hammer.") ||
                    e.Text.Contains("The two artifacts link together effortlessly.") ||
                    e.Text.Contains("You successfully chunk the aetheria.") ||
                    e.Text.Contains("You fail to chunk the aetheria.") ||
                    e.Text.Contains("The aetheria is too powerful to chunk.") ||
                    e.Text.Contains("You cannot chunk this aetheria.")) {
                    waitingForChunkResult = false;
                    retryCount = 0; // Reset retry count on success/failure
                    Logger.Debug("[AutoChunk] Success/failure message detected, resetting waitingForChunkResult and retry count");
                }
            }
        }

        // Optionally, add a public method to output chunking state for debugging
        public void DoChunkStatusCommand() {
            var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
            var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");
            var eligibleAetheria = allAetheria.FirstOrDefault(a => a.ObjectClass == ObjectClass.Gem && a.Values((LongValueKey)319, 0) < ChunkUnderLevel);
            
            Logger.WriteToChat($"[AutoChunk] Status:");
            Logger.WriteToChat($"  Waiting for result: {waitingForChunkResult}");
            Logger.WriteToChat($"  Last chunk time: {lastChunkTime}");
            Logger.WriteToChat($"  Last clap time: {lastClapTime}");
            Logger.WriteToChat($"  BusyState: {UB.Core.Actions.BusyState}");
            Logger.WriteToChat($"  Hammer found: {hammer != null}");
            Logger.WriteToChat($"  Eligible aetheria found: {eligibleAetheria != null}");
            Logger.WriteToChat($"  RenderFrame subscribed: {renderFrameSubscribed}");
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
                        UB.Core.RenderFrame -= Core_RenderFrame_AutoActions;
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