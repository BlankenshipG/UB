using System;
using VirindiViewService.Controls;
using UtilityBelt.Lib;
using VirindiViewService;
using System.Collections.Generic;
using System.Drawing;
using UtilityBelt.Service.Lib.Settings;

namespace UtilityBelt.Views {
    public class LeaftideView : BaseView {
        // Dictionary for button mappings (similar to MainView)
        private readonly Dictionary<string, string> buttons = new Dictionary<string, string>() {
            { "AutoDispelEnable", "DispelTool.Enabled" },
            { "AutoEnlightenEnabled", "Enlightenment.AutoEnlightenEnabled" },
            // Add more IL-specific buttons here as needed
        };

        public LeaftideView(UtilityBeltPlugin ub) : base(ub) {
            try {
                if (UB.Plugin.Debug) {
                    Logger.Debug("Creating LeaftideView from XML...");
                }
                CreateFromXMLResource("UtilityBelt.Views.LeaftideView.xml");
                if (UB.Plugin.Debug) {
                    Logger.Debug("LeaftideView XML loaded successfully");
                }
            }
            catch (Exception ex) {
                if (UB.Plugin.Debug) {
                    Logger.Debug($"FAILED to load LeaftideView.xml: {ex.Message}");
                }
                Logger.LogException(ex);
                throw;
            }
        }

        public void Init() {
            try {
                if (UB.Plugin.Debug) {
                    Logger.Debug("LeaftideView.Init() starting...");
                }

                if (view == null) {
                    if (UB.Plugin.Debug) {
                        Logger.Debug("ERROR: LeaftideView.view is null!");
                    }
                    return;
                }

                if (UB.Plugin.Debug) {
                    Logger.Debug("Setting properties...");
                }
                view.UserResizeable = false;
                view.Visible = false;

                // Start with ShowInBar = false - only show when tool is enabled
                view.ShowInBar = false;

                // Try to set an icon - if this fails, XML icon will be used
                try {
                    view.Icon = GetIcon();
                    if (UB.Plugin.Debug) {
                        Logger.Debug("Icon set from GetIcon()");
                    }
                }
                catch {
                    if (UB.Plugin.Debug) {
                        Logger.Debug("Using default icon from XML");
                    }
                }

                // Set up toggle buttons (similar to MainView)
                SetupToggleButtons();

                if (UB.Plugin.Debug) {
                    Logger.Debug("LeaftideView.Init() completed successfully - ShowInBar = false");
                }
            }
            catch (Exception ex) {
                if (UB.Plugin.Debug) {
                    Logger.Debug($"LeaftideView.Init() FAILED: {ex.Message}");
                }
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

                Logger.Debug("LeaftideView toggle buttons setup complete");
            }
            catch (Exception ex) {
                Logger.Debug($"SetupToggleButtons FAILED: {ex.Message}");
                Logger.LogException(ex);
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
                base.Dispose();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
    }
}