using System;
using VirindiViewService.Controls;
using UtilityBelt.Lib;
using VirindiViewService;
using System.Collections.Generic;
using System.Drawing;
using UtilityBelt.Service.Lib.Settings;
using System.Linq; // Added for FirstOrDefault
using ObjectClass = Decal.Adapter.Wrappers.ObjectClass;
using Decal.Adapter.Wrappers; // For LongValueKey
using UtilityBelt.Lib.Expressions; // For ExpressionWorldObject

namespace UtilityBelt.Views {
    public class LeaftideView : BaseView {
        // Dictionary for button mappings (similar to MainView)
        private readonly Dictionary<string, string> buttons = new Dictionary<string, string>() {
            { "AutoDispelEnable", "DispelTool.Enabled" },
            { "AutoEnlightenEnabled", "Enlightenment.AutoEnlightenEnabled" },
            // Add more IL-specific buttons here as needed
        };
        
        // Track selected row for removal in tracking tab
        private int selectedConversionRow = -1;

        // Remove local Setting fields for AutoChunkAetheria and AetheriaChunkIntervalMs
        // Use UB.Leaftide.AutoChunkAetheria and UB.Leaftide.AetheriaChunkIntervalMs instead
        // Remove autoChunkTimer
        private HudButton aetheriaChunkButton;
        private bool autoChunkImmediateMode = false;
        private bool waitingForChunkResult = false;
        // Removed chunkTimeoutTimer; use RenderFrame for timeout logic
        private double lastChunkTime = 0;
        private string lastCombatMode = "peace";
        private double waitingSince = 0; // Track when waitingForChunkResult was set
        private const double WaitingFailsafeMs = 15000; // 15 seconds
        private bool chunkInterruptedByCombat = false; // Track if chunk was interrupted by combat
        private string lastSkipReason = null;
        private double lastSkipLogTime = 0;
        private bool renderFrameSubscribed = false;
        private double lastChunkCheckTime = 0;
        private const int ChunkCheckIntervalMs = 500;

        public LeaftideView(UtilityBeltPlugin ub) : base(ub) {
            try {
                Logger.Debug("Creating LeaftideView from XML...");
                CreateFromXMLResource("UtilityBelt.Views.LeaftideView.xml");
                Logger.Debug("LeaftideView XML loaded successfully");
            }
            catch (Exception ex) {
                Logger.Debug($"FAILED to load LeaftideView.xml: {ex.Message}");
                Logger.LogException(ex);
                throw;
            }
        }

        public void Init() {
            try {
                Logger.Debug("LeaftideView.Init() starting...");

                if (view == null) {
                    Logger.Debug("ERROR: LeaftideView.view is null!");
                    return;
                }

                Logger.Debug("Setting properties...");
                view.UserResizeable = false;
                view.Visible = false;

                // Start with ShowInBar = false - only show when tool is enabled
                view.ShowInBar = false;

                // Try to set an icon - if this fails, XML icon will be used
                try {
                    view.Icon = GetIcon();
                    Logger.Debug("Icon set from resources");
                }
                catch (Exception ex) {
                    Logger.Debug($"Icon loading failed: {ex.Message} - Using default icon from XML");
                    Logger.LogException(ex);
                }

                // Set up toggle buttons (similar to MainView)
                SetupToggleButtons();

                // Subscribe/unsubscribe to RenderFrame for auto-chunk logic based on setting
                UB.Leaftide.AutoChunkAetheria.Changed += (s, e) => {
                    UpdateRenderFrameSubscription();
                };
                UpdateRenderFrameSubscription();

                Logger.Debug("LeaftideView.Init() completed successfully - ShowInBar = false");
            }
            catch (Exception ex) {
                Logger.Debug($"LeaftideView.Init() FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void SetupToggleButtons() {
            try {
                Logger.Debug("Setting up LeaftideView toggle buttons...");

                foreach (var kv in buttons) {
                    try {
                        var hudButton = (HudButton)view[kv.Key];
                        if (hudButton == null) {
                            Logger.Debug($"Button {kv.Key} not found in view - skipping");
                            continue;
                        }

                        var setting = GetSettingPropFromText(kv.Value);
                        if (setting == null) {
                            Logger.Debug($"Setting {kv.Value} not found - skipping");
                            continue;
                        }

                        Logger.Debug($"Setting up button: {kv.Key} -> {kv.Value}");
                        UpdateButton(kv);

                        // Capture variables properly for closures
                        var buttonKey = kv.Key;
                        var settingValue = kv.Value;
                        var capturedSetting = setting;

                        capturedSetting.Setting.Changed += (s, e) => {
                            try {
                                UpdateButton(new KeyValuePair<string, string>(buttonKey, settingValue));
                            }
                            catch (Exception ex) { Logger.LogException(ex); }
                        };

                        hudButton.Hit += (s, e) => {
                            try {
                                capturedSetting.Setting.SetValue(!(bool)capturedSetting.Setting.GetValue());
                                if (!UB.Plugin.Debug) {
                                    Logger.WriteToChat(capturedSetting.Setting.FullDisplayValue());
                                }
                            }
                            catch (Exception ex) { Logger.LogException(ex); }
                        };
                    }
                    catch (Exception ex) {
                        Logger.Debug($"ERROR processing button {kv.Key}: {ex.Message}");
                        Logger.LogException(ex);
                    }
                }

                // Add custom button handlers
                SetupCustomButtons();

                Logger.Debug("LeaftideView toggle buttons setup complete");
            }
            catch (Exception ex) {
                Logger.Debug($"SetupToggleButtons FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void SetupCustomButtons() {
            try {
                // StatusHUD Reset Button
                var statusHUDResetButton = (HudButton)view["StatusHUDReset"];
                if (statusHUDResetButton != null) {
                    statusHUDResetButton.Hit += (s, e) => {
                        try {
                            // Call the StatusHUD reset function directly
                            if (UB.StatusHUD != null) {
                                UB.StatusHUD.ResetSession();
                                Logger.WriteToChat("StatusHUD session reset via button");
                            }
                            else {
                                Logger.WriteToChat("StatusHUD tool not found");
                            }
                        }
                        catch (Exception ex) {
                            Logger.WriteToChat($"StatusHUD reset failed: {ex.Message}");
                        }
                    };
                    Logger.Debug("StatusHUD reset button handler attached");
                }
                else {
                    Logger.Debug("StatusHUD reset button not found in view");
                }

                // StatusHUD Track Button
                var statusHUDTrackButton = (HudButton)view["StatusHUDTrack"];
                if (statusHUDTrackButton != null) {
                    statusHUDTrackButton.Hit += (s, e) => {
                        try {
                            // Switch to Tracking tab
                            var notebook = (VirindiViewService.Controls.HudTabView)view["ILTNotebook"];
                            if (notebook != null) {
                                notebook.CurrentTab = 4; // Tracking tab (after Main, QB, Bank, Transactions)
                                Logger.WriteToChat("Opened StatusHUD tracking tab");
                            }
                        }
                        catch (Exception ex) {
                            Logger.WriteToChat($"Failed to open tracking tab: {ex.Message}");
                        }
                    };
                    Logger.Debug("StatusHUD track button handler attached");
                }
                else {
                    Logger.Debug("StatusHUD track button not found in view");
                }

                // Aetheria Chunk Button as toggle
                aetheriaChunkButton = (HudButton)view["AetheriaChunkButton"];
                if (aetheriaChunkButton != null) {
                    UpdateAetheriaChunkButton();
                    aetheriaChunkButton.Hit += (s, e) => {
                        UB.Leaftide.AutoChunkAetheria.Value = !UB.Leaftide.AutoChunkAetheria.Value;
                        UpdateAutoChunkTimer();
                        UpdateAetheriaChunkButton();
                    };
                    Logger.Debug("Aetheria Chunk toggle button handler attached");
                    UB.Leaftide.AutoChunkAetheria.Changed += (s, e) => {
                        UpdateAutoChunkTimer();
                        UpdateAetheriaChunkButton();
                    };
                } else {
                    Logger.Debug("Aetheria Chunk button not found in view");
                }

                // Chunk interval input
                var aetheriaChunkIntervalInput = (HudTextBox)view["AetheriaChunkIntervalInput"];
                if (aetheriaChunkIntervalInput != null) {
                    aetheriaChunkIntervalInput.Text = UB.Leaftide.AetheriaChunkIntervalMs.Value.ToString();
                    aetheriaChunkIntervalInput.Change += (s, e) => {
                        if (int.TryParse(aetheriaChunkIntervalInput.Text, out int ms) && ms >= 0) {
                            UB.Leaftide.AetheriaChunkIntervalMs.Value = ms;
                            UpdateAutoChunkTimer();
                        }
                    };
                    UB.Leaftide.AetheriaChunkIntervalMs.Changed += (s, e) => {
                        aetheriaChunkIntervalInput.Text = UB.Leaftide.AetheriaChunkIntervalMs.Value.ToString();
                        UpdateAutoChunkTimer();
                    };
                }

                // Setup timer for auto chunk
                // autoChunkTimer = new System.Windows.Forms.Timer();
                // autoChunkTimer.Interval = 7000; // 7 seconds
                // autoChunkTimer.Tick += (s, e) => {
                //     if (UB.Leaftide.AutoChunkAetheria.Value && !autoChunkImmediateMode) RunAetheriaChunkLogic();
                // };
                // UpdateAutoChunkTimer();

                // Setup Tracking page controls
                SetupTrackingPage();
            }
            catch (Exception ex) {
                Logger.Debug($"SetupCustomButtons FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void SetupTrackingPage() {
            try {
                // Get UI controls for adding conversions
                var itemNameInput = (VirindiViewService.Controls.HudTextBox)view["ItemNameInput"];
                var conversionItemsInput = (VirindiViewService.Controls.HudTextBox)view["ConversionItemsInput"];
                var conversionCoinsInput = (VirindiViewService.Controls.HudTextBox)view["ConversionCoinsInput"];
                var addConversionButton = (VirindiViewService.Controls.HudButton)view["AddConversionButton"];
                
                // Get UI controls for display
                var autoTrackingInfo = (VirindiViewService.Controls.HudStaticText)view["AutoTrackingInfo"];
                
                // Get display controls
                var conversionRatesList = (VirindiViewService.Controls.HudList)view["ConversionRatesList"];
                var removeConversionButton = (VirindiViewService.Controls.HudButton)view["RemoveConversionButton"];
                var sessionSummary = (VirindiViewService.Controls.HudStaticText)view["SessionSummary"];

                if (itemNameInput == null || conversionItemsInput == null || conversionCoinsInput == null || addConversionButton == null || 
                    conversionRatesList == null || removeConversionButton == null || sessionSummary == null) {
                    Logger.Debug("Some tracking UI controls not found");
                    Logger.Debug($"Controls found: ItemNameInput={itemNameInput != null}, ItemsInput={conversionItemsInput != null}, CoinsInput={conversionCoinsInput != null}, AddButton={addConversionButton != null}, List={conversionRatesList != null}, RemoveButton={removeConversionButton != null}, Summary={sessionSummary != null}");
                    return;
                }

                // Add conversion button handler
                Logger.Debug("Setting up Add Conversion button handler");
                addConversionButton.Hit += (s, e) => {
                    try {
                        Logger.Debug("Add conversion button clicked");
                        
                        var itemName = itemNameInput.Text?.Trim();
                        var itemsText = conversionItemsInput.Text?.Trim();
                        var coinsText = conversionCoinsInput.Text?.Trim();
                        
                        Logger.Debug($"Input values: Item='{itemName}', Items='{itemsText}', Coins='{coinsText}'");
                        
                        if (string.IsNullOrEmpty(itemName) || string.IsNullOrEmpty(itemsText) || string.IsNullOrEmpty(coinsText)) {
                            Logger.WriteToChat("Please enter item name, items count, and coins reward");
                            return;
                        }
                        
                        if (int.TryParse(itemsText, out int items) && int.TryParse(coinsText, out int coins) && items > 0 && coins > 0) {
                            Logger.Debug($"Parsed values: Items={items}, Coins={coins}");
                            
                            // Add to StatusHUD conversions
                            if (UB.StatusHUD != null) {
                                UB.StatusHUD.AddItemConversion(itemName, items, coins);
                                Logger.WriteToChat($"Added conversion: {items} {itemName} = {coins} coins");
                                
                                // Clear inputs
                                itemNameInput.Text = "";
                                conversionItemsInput.Text = "100";
                                conversionCoinsInput.Text = "10";
                                
                                // Refresh displays
                                UpdateConversionRatesList();
                            }
                            else {
                                Logger.WriteToChat("StatusHUD is not available");
                            }
                        }
                        else {
                            Logger.WriteToChat("Please enter valid positive numbers for items and coins");
                        }
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"Failed to add conversion: {ex.Message}");
                        Logger.Debug($"Exception details: {ex}");
                    }
                };

                // Add click handler to track selection and highlight
                conversionRatesList.Click += (s, row, col) => {
                    try {
                        // Clear previous selection highlight
                        if (selectedConversionRow >= 0 && selectedConversionRow < conversionRatesList.RowCount) {
                            var previousRow = conversionRatesList[selectedConversionRow];
                            ((VirindiViewService.Controls.HudStaticText)previousRow[0]).TextColor = System.Drawing.Color.White;
                            ((VirindiViewService.Controls.HudStaticText)previousRow[1]).TextColor = System.Drawing.Color.White;
                            ((VirindiViewService.Controls.HudStaticText)previousRow[2]).TextColor = System.Drawing.Color.White;
                        }
                        
                        // Set new selection
                        selectedConversionRow = row;
                        
                        // Highlight selected row
                        var selectedRow = conversionRatesList[row];
                        ((VirindiViewService.Controls.HudStaticText)selectedRow[0]).TextColor = System.Drawing.Color.Yellow;
                        ((VirindiViewService.Controls.HudStaticText)selectedRow[1]).TextColor = System.Drawing.Color.Yellow;
                        ((VirindiViewService.Controls.HudStaticText)selectedRow[2]).TextColor = System.Drawing.Color.Yellow;
                        
                        Logger.Debug($"Selected conversion row: {row}");
                    }
                    catch (Exception ex) {
                        Logger.Debug($"Error highlighting row: {ex.Message}");
                    }
                };
                
                // Remove conversion button handler
                removeConversionButton.Hit += (s, e) => {
                    try {
                        Logger.Debug("Remove conversion button clicked");
                        
                        if (selectedConversionRow >= 0 && selectedConversionRow < conversionRatesList.RowCount) {
                            var selectedRow = conversionRatesList[selectedConversionRow];
                            var itemName = ((VirindiViewService.Controls.HudStaticText)selectedRow[0]).Text;
                            
                            if (UB.StatusHUD != null) {
                                UB.StatusHUD.RemoveItemConversion(itemName);
                                Logger.WriteToChat($"Removed conversion for: {itemName}");
                                
                                // Reset selection and refresh displays
                                selectedConversionRow = -1;
                                UpdateConversionRatesList();
                            }
                        }
                        else {
                            Logger.WriteToChat("Please select an item from the list to remove");
                        }
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"Failed to remove conversion: {ex.Message}");
                        Logger.Debug($"Exception details: {ex}");
                    }
                };

                // Initial population and updates
                UpdateConversionRatesList();
                UpdateTrackingSummary();
                Logger.Debug("Tracking page setup completed");
            }
            catch (Exception ex) {
                Logger.Debug($"SetupTrackingPage FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }



        private void UpdateConversionRatesList() {
            try {
                var conversionRatesList = (VirindiViewService.Controls.HudList)view["ConversionRatesList"];
                if (conversionRatesList != null && UB.StatusHUD != null) {
                    // Store current selection before clearing
                    int currentSelectedRow = selectedConversionRow;
                    string selectedItemName = "";
                    
                    if (currentSelectedRow >= 0 && currentSelectedRow < conversionRatesList.RowCount) {
                        var selectedRow = conversionRatesList[currentSelectedRow];
                        selectedItemName = ((VirindiViewService.Controls.HudStaticText)selectedRow[0]).Text;
                    }
                    
                    conversionRatesList.ClearRows();
                    var conversions = UB.StatusHUD.GetItemConversions();
                    
                    int newSelectedRow = -1;
                    int rowIndex = 0;
                    
                    foreach (var conversion in conversions) {
                        var row = conversionRatesList.AddRow();
                        ((VirindiViewService.Controls.HudStaticText)row[0]).Text = conversion.Key;
                        ((VirindiViewService.Controls.HudStaticText)row[1]).Text = $"{conversion.Value.ItemsPerConversion} → {conversion.Value.CoinsPerConversion} coins";
                        ((VirindiViewService.Controls.HudStaticText)row[2]).Text = $"{conversion.Value.CoinsPerItem:F2} coins/item";
                        
                        // Restore highlighting if this was the previously selected item
                        if (conversion.Key == selectedItemName) {
                            ((VirindiViewService.Controls.HudStaticText)row[0]).TextColor = System.Drawing.Color.Yellow;
                            ((VirindiViewService.Controls.HudStaticText)row[1]).TextColor = System.Drawing.Color.Yellow;
                            ((VirindiViewService.Controls.HudStaticText)row[2]).TextColor = System.Drawing.Color.Yellow;
                            newSelectedRow = rowIndex;
                        }
                        
                        rowIndex++;
                    }
                    
                    // Update the selected row index
                    selectedConversionRow = newSelectedRow;
                }
            }
            catch (Exception ex) {
                Logger.Debug($"Error updating conversion rates list: {ex.Message}");
            }
        }

        private void UpdateTrackingSummary() {
            try {
                var sessionSummary = (VirindiViewService.Controls.HudStaticText)view["SessionSummary"];
                if (sessionSummary != null && UB.StatusHUD != null) {
                    var summary = UB.StatusHUD.GetTrackingSummary();
                    sessionSummary.Text = summary;
                }
            }
            catch (Exception ex) {
                Logger.Debug($"UpdateTrackingSummary FAILED: {ex.Message}");
            }
        }

        private void UpdateButton(KeyValuePair<string, string> kv) {
            try {
                var hudButton = (HudButton)view[kv.Key];
                if (hudButton == null)
                    return;

                hudButton.OverlayImageRectangle = new Rectangle(3, 4, 16, 16);
                if ((bool)GetSettingPropFromText(kv.Value).Setting.GetValue()) {
                    hudButton.OverlayImage = 0x060069A1; // Green checkmark
                }
                else {
                    hudButton.OverlayImage = 0x060011F8; // Red X
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private OptionResult GetSettingPropFromText(string setting) {
            if (setting.StartsWith("Global."))
                return UBLoader.FilterCore.SettingsGlobal.Get(setting);
            else if (UB.Settings.Exists(setting))
                return UB.Settings.Get(setting);
            else
                return UB.State.Get(setting);
        }

        public void Show() {
            if (view != null) {
                view.Visible = true;
            }
        }

        public void Hide() {
            if (view != null) {
                view.Visible = false;
            }
        }

        public void ShowInBar() {
            try {
                if (view != null) {
                    Logger.Debug("LeaftideView.ShowInBar() called");
                    view.ShowInBar = true;
                    Logger.Debug($"ShowInBar set to: {view.ShowInBar}");
                }
                else {
                    Logger.Debug("ERROR: view is null in ShowInBar");
                }
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR in ShowInBar: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        public void HideFromBar() {
            try {
                if (view != null) {
                    Logger.Debug("LeaftideView.HideFromBar() called");
                    view.ShowInBar = false;
                    Logger.Debug($"ShowInBar set to: {view.ShowInBar}");
                }
                else {
                    Logger.Debug("ERROR: view is null in HideFromBar");
                }
            }
            catch (Exception ex) {
                Logger.Debug($"ERROR in HideFromBar: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        public bool IsVisible => view?.Visible ?? false;

        public bool IsShownInBar => view?.ShowInBar ?? false;

        public void ToggleVisibility() {
            if (view != null) {
                if (view.Visible) {
                    Hide();
                }
                else {
                    Show();
                }
            }
        }

        // Add this method to show/hide the view based on any enabled tool
        public void UpdateToolVisibility() {
            try {
                // Show LeaftideView in bar if any tool is enabled
                bool anyToolEnabled = false;

                //// Check if DispelTool is enabled
                //try {
                //    var dispelSetting = GetSettingPropFromText("DispelTool.Enabled");
                //    if (dispelSetting != null && (bool)dispelSetting.Setting.GetValue()) {
                //        anyToolEnabled = true;
                //    }
                //}
                //catch (Exception ex) {
                //    Logger.Debug($"Error checking DispelTool.Enabled: {ex.Message}");
                //}

                // Add checks for other IL tools here as they're added

                if (anyToolEnabled) {
                    ShowInBar();
                }
                else {
                    HideFromBar();
                }

                Logger.Debug($"LeaftideView visibility updated: {anyToolEnabled}");
            }
            catch (Exception ex) {
                Logger.Debug($"UpdateToolVisibility FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        internal override ACImage GetIcon() {
            return GetIcon("UtilityBelt.Resources.icons.infiniteleaftide.png");
        }

        public new void Dispose() {
            try {
                // Unsubscribe from all event handlers
                if (view != null) {
                    // Note: ControlGroup doesn't support enumeration, so we can't iterate through controls
                    // The base class Dispose will handle view disposal properly
                    view.Dispose();
                    view = null;
                }
                // Unsubscribe from RenderFrame if needed
                if (renderFrameSubscribed) {
                    UB.Core.RenderFrame -= Core_RenderFrame_AutoChunk;
                    renderFrameSubscribed = false;
                }
                // Clear collections
                buttons?.Clear();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
            finally {
                base.Dispose();
            }
        }

        private void UpdateAutoChunkTimer() {
            int interval = UB.Leaftide.AetheriaChunkIntervalMs.Value;
            if (UB.Leaftide.AutoChunkAetheria.Value) {
                if (interval > 0) {
                    autoChunkImmediateMode = false;
                    // autoChunkTimer.Interval = interval;
                    // if (!autoChunkTimer.Enabled) autoChunkTimer.Start();
                    // Use RenderFrame for interval logic
                } else {
                    // Immediate mode: stop timer, start immediate loop
                    autoChunkImmediateMode = true;
                    // if (autoChunkTimer.Enabled) autoChunkTimer.Stop();
                    // RunImmediateChunkLoop();
                    // Immediate mode handled in RenderFrame

                }
            } else {
                autoChunkImmediateMode = false;
                // if (autoChunkTimer.Enabled) autoChunkTimer.Stop();
            }
        }

        private void UpdateRenderFrameSubscription() {
            if (UB.Leaftide.AutoChunkAetheria.Value && !renderFrameSubscribed) {
                UB.Core.RenderFrame += Core_RenderFrame_AutoChunk;
                renderFrameSubscribed = true;
                Logger.Debug("Subscribed to RenderFrame for Aetheria chunking");
            } else if (!UB.Leaftide.AutoChunkAetheria.Value && renderFrameSubscribed) {
                UB.Core.RenderFrame -= Core_RenderFrame_AutoChunk;
                renderFrameSubscribed = false;
                Logger.Debug("Unsubscribed from RenderFrame for Aetheria chunking");
            }
        }

        private void Core_RenderFrame_AutoChunk(object sender, EventArgs e) {
            // Throttle chunk logic to every 500ms
            double now = Environment.TickCount;
            if (now - lastChunkCheckTime < ChunkCheckIntervalMs) return;
            lastChunkCheckTime = now;

            string currentMode = UB.Core.Actions.CombatMode.ToString().ToLower();
            // Detect entering combat
            if (lastCombatMode == "peace" && currentMode != "peace") {
                Logger.Debug($"[AetheriaChunk] Transition: peace -> {currentMode}");
                if (waitingForChunkResult) {
                    Logger.WriteToChat("[AetheriaChunk] Entered combat while waiting for chunk result. Resetting waitingForChunkResult.");
                    Logger.Debug("Entered combat while waiting for chunk result. Resetting waitingForChunkResult.");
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
            if (lastCombatMode != currentMode) {
                Logger.Debug($"Combat mode changed: {lastCombatMode} -> {currentMode}");
            }
            lastCombatMode = currentMode;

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

            if (!UB.Leaftide.AutoChunkAetheria.Value) return;
            int interval = UB.Leaftide.AetheriaChunkIntervalMs.Value;
            if (interval > 0) {
                // Interval mode
                autoChunkImmediateMode = false;
                double intervalNow = Environment.TickCount;
                if (intervalNow - lastChunkTime >= interval) {
                    if (!waitingForChunkResult && UB.Core.Actions.BusyState == 0) {
                        var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
                        var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");
                        var eligibleAetheria = allAetheria.FirstOrDefault(a => a.ObjectClass == ObjectClass.Gem && a.Values((LongValueKey)319, 0) < 3);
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
                        string skipReason = null;
                        if (waitingForChunkResult) skipReason = "[AetheriaChunk] Skipping: waitingForChunkResult is true";
                        else if (UB.Core.Actions.BusyState != 0) skipReason = $"[AetheriaChunk] Skipping: BusyState={UB.Core.Actions.BusyState}";
                        if (skipReason != null && (lastSkipReason != skipReason || Environment.TickCount - lastSkipLogTime > 1000)) {
                            Logger.Debug(skipReason);
                            lastSkipReason = skipReason;
                            lastSkipLogTime = Environment.TickCount;
                        }
                    }
                    lastChunkTime = intervalNow;
                }
            } else {
                // Immediate mode
                autoChunkImmediateMode = true;
                if (!waitingForChunkResult && UB.Core.Actions.BusyState == 0) {
                    var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
                    var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");
                    var eligibleAetheria = allAetheria.FirstOrDefault(a => a.ObjectClass == ObjectClass.Gem && a.Values((LongValueKey)319, 0) < 3);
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
                    string skipReason = null;
                    if (waitingForChunkResult) skipReason = "[AetheriaChunk] Skipping: waitingForChunkResult is true";
                    else if (UB.Core.Actions.BusyState != 0) skipReason = $"[AetheriaChunk] Skipping: BusyState={UB.Core.Actions.BusyState}";
                    if (skipReason != null && (lastSkipReason != skipReason || Environment.TickCount - lastSkipLogTime > 1000)) {
                        Logger.Debug(skipReason);
                        lastSkipReason = skipReason;
                        lastSkipLogTime = Environment.TickCount;
                    }
                }
            }
        }

        private bool RunAetheriaChunkLogic(WorldObject hammer, WorldObject aetheria) {
            try {
                // Check if auto-chunking is still enabled
                if (!UB.Leaftide.AutoChunkAetheria.Value) {
                    Logger.Debug("[AetheriaChunk] Skipped: AutoChunkAetheria is disabled.");
                    return false;
                }
                // Check peace mode using UB.Core.Actions.CombatMode
                if (UB.Core.Actions.CombatMode.ToString().ToLower() != "peace") {
                    Logger.Debug("[AetheriaChunk] Skipped: Not in peace mode.");
                    return false;
                }
                if (hammer == null) {
                    Logger.Debug("[AetheriaChunk] Skipped: No Lugian Aetheria Hammer found.");
                    return false;
                }
                if (aetheria == null || aetheria.ObjectClass != ObjectClass.Gem || aetheria.Values((LongValueKey)319, 0) >= 3) {
                    //Logger.WriteToChat("[AetheriaChunk] Skipped: No eligible Coalesced Aetheria found.");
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

        private void UpdateAetheriaChunkButton() {
            if (aetheriaChunkButton == null) return;
            aetheriaChunkButton.OverlayImageRectangle = new Rectangle(3, 4, 16, 16);
            if (UB.Leaftide.AutoChunkAetheria.Value) {
                aetheriaChunkButton.Text = "Aetheria Chunk";
                aetheriaChunkButton.OverlayImage = 0x060069A1; // Green checkmark
            } else {
                aetheriaChunkButton.Text = "Aetheria Chunk";
                aetheriaChunkButton.OverlayImage = 0x060011F8; // Red X
            }
        }

        private void Core_ChatBoxMessage_AetheriaChunk(object sender, Decal.Adapter.ChatTextInterceptEventArgs e) {
            // Look for the chunk success message
            if (e.Text != null && e.Text.Contains("Counter: Item Count:")) {
                if (waitingForChunkResult) {
                    Logger.WriteToChat("[AetheriaChunk] Chat: Resetting waitingForChunkResult on chunk success message.");
                    Logger.Debug("Chat: Resetting waitingForChunkResult on chunk success message.");
                    waitingForChunkResult = false;
                    // In immediate mode, will trigger again on next RenderFrame if not busy
                } else {
                    Logger.Debug("Chat: waitingForChunkResult was already false on chunk success message.");
                }
            }
        }

        // Add command to output chunking state
        public void DoChunkStatusCommand(string command) {
            var hammer = Util.FindInventoryObjectByName("Lugian Aetheria Hammer", false);
            var allAetheria = UB.Core.WorldFilter.GetInventory().Where(item => item.Name == "Coalesced Aetheria");
            var eligibleAetheria = allAetheria.FirstOrDefault(a => a.ObjectClass == ObjectClass.Gem && a.Values((LongValueKey)319, 0) < 3);
            Logger.WriteToChat($"[AetheriaChunk] waitingForChunkResult={waitingForChunkResult}, autoChunkImmediateMode={autoChunkImmediateMode}, lastCombatMode={lastCombatMode}, chunkInterruptedByCombat={chunkInterruptedByCombat}, BusyState={UB.Core.Actions.BusyState}, hammer found={hammer != null}, eligibleAetheria found={eligibleAetheria != null}");
        }
    }
}