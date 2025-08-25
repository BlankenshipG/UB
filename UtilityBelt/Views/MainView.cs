using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Timers;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Settings;
using VirindiViewService;
using VirindiViewService.Controls;
using VirindiViewService.XMLParsers;
using UtilityBelt.Service.Lib.Settings;
using Hellosam.Net.Collections;

namespace UtilityBelt.Views {
    public class MainView : BaseView {
        private Timer timer;
        private FileSystemWatcher profilesWatcher;
        private ConfirmationDialog confirmationPopup;
        private TextEditPopup textEditPopup;

        private HudCombo SettingsProfilesCombo;
        private HudButton SettingsProfileCopyTo;
        private HudButton SettingsProfileReset;

        private HudCombo AliasesProfilesCombo;
        private HudButton AliasesProfileCopyTo;
        private HudButton AliasesProfileReset;

        private HudCombo GameEventsProfilesCombo;
        private HudButton GameEventsProfileCopyTo;
        private HudButton GameEventsProfileReset;

        private HudButton CheckForUpdate;
        internal HudButton ExportPCap;
        private ACImage icon;
        private SettingsView settingsView = null;
        private HudButton SettingsButton;

        private readonly Dictionary<string, string> buttons = new Dictionary<string, string>() {
                    { "AutoVendorEnable", "AutoVendor.Enabled" },
                    { "AutoVendorTestMode", "AutoVendor.TestMode" },
                    { "AutoTradeEnable", "AutoTrade.Enabled" },
                    { "AutoTradeTestMode", "AutoTrade.TestMode" },
                    { "DungeonMapsEnabled", "DungeonMaps.Enabled" },
                    { "NameTagsEnabled", "Nametags.Enabled" },
                    { "VideoPatchEnabled", "Plugin.VideoPatch" },
                    { "VideoPatchFocusEnabled", "Plugin.VideoPatchFocus" },
                    { "VisualNavEnabled", "VisualNav.Enabled" },
                    { "VitalSharingEnabled", "VTank.VitalSharing" },
                    { "ArrowEnabled", "Arrow.Enabled" },
                    { "DerethTimeEnabled", "DerethTime.Enabled" },
                    { "LandscapeMapsEnabled", "LandscapeMaps.Enabled" },
                    { "NetworkUIEnabled", "NetworkUI.Enabled" },
                    { "Debug", "Plugin.Debug" },
                    { "ChatFilterEnabled", "ChatFilter.Enabled" },
                };

        public MainView(UtilityBeltPlugin ub) : base(ub) {
            try {
                CreateFromXMLResource("UtilityBelt.Views.MainView.xml");
                if (view == null) {
                    Logger.WriteToChat("ERROR: MainView XML resource failed to create view");
                }
                else {
                    Logger.WriteToChat("MainView: XML resource loaded successfully");
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"ERROR: MainView XML loading failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        public void Init() {
            try {
                // Critical safety checks first
                if (view == null) {
                    Logger.WriteToChat("ERROR: MainView.view is null - XML failed to load");
                    return;
                }

                if (UB == null) {
                    Logger.WriteToChat("ERROR: UB is null in MainView.Init()");
                    return;
                }

                if (UB.Plugin == null) {
                    Logger.WriteToChat("ERROR: UB.Plugin is null in MainView.Init()");
                    return;
                }

                // Check window position settings exist
                if (UB.Plugin.WindowPositionX == null) {
                    Logger.WriteToChat("ERROR: UB.Plugin.WindowPositionX is null");
                    return;
                }

                if (UB.Plugin.WindowPositionY == null) {
                    Logger.WriteToChat("ERROR: UB.Plugin.WindowPositionY is null");
                    return;
                }

                Logger.Debug("MainView: All safety checks passed, setting window location...");

                view.Location = new Point(
                    UB.Plugin.WindowPositionX.Value,
                    UB.Plugin.WindowPositionY.Value
                );

                Logger.Debug("MainView: Window location set, creating timer...");

                timer = new Timer(2000);

                Logger.Debug("MainView: Timer created, setting up timer elapsed event...");

                timer.Elapsed += (s, e) => {
                    UB.Plugin.WindowPositionX.Value = view.Location.X;
                    UB.Plugin.WindowPositionY.Value = view.Location.Y;
                    timer.Stop();
                };

                Logger.Debug("MainView: Timer elapsed event set, setting up view moved event...");

                view.Moved += (s, e) => {
                    if (timer.Enabled) timer.Stop();
                    timer.Start();
                };

                Logger.Debug("MainView: View moved event set, setting up position changed events...");

                UB.Plugin.WindowPositionX.Changed += WindowPosition_Changed;

                Logger.Debug("MainView: WindowPositionX Changed event set...");

                UB.Plugin.WindowPositionY.Changed += WindowPosition_Changed;

                Logger.Debug("MainView: WindowPositionY Changed event set, getting UI controls...");

                Logger.Debug("MainView: Getting CheckForUpdate button...");
                CheckForUpdate = (HudButton)view["CheckForUpdate"];

                Logger.Debug("MainView: Getting ExportPCap button...");
                ExportPCap = (HudButton)view["ExportPCap"];

                Logger.Debug("MainView: Getting Settings button...");
                SettingsButton = (HudButton)view["Settings"];

                Logger.Debug("MainView: Getting SettingsProfilesCombo...");
                SettingsProfilesCombo = (HudCombo)view["SettingsProfilesCombo"];

                Logger.Debug("MainView: Getting SettingsProfileCopyTo button...");
                SettingsProfileCopyTo = (HudButton)view["SettingsProfileCopyTo"];

                Logger.Debug("MainView: Getting SettingsProfileReset button...");
                SettingsProfileReset = (HudButton)view["SettingsProfileReset"];

                Logger.Debug("MainView: Getting AliasesProfilesCombo...");
                AliasesProfilesCombo = (HudCombo)view["AliasesProfilesCombo"];

                Logger.Debug("MainView: Getting AliasesProfileCopyTo button...");
                AliasesProfileCopyTo = (HudButton)view["AliasesProfileCopyTo"];

                Logger.Debug("MainView: Getting AliasesProfileReset button...");
                AliasesProfileReset = (HudButton)view["AliasesProfileReset"];

                Logger.Debug("MainView: Getting GameEventsProfilesCombo...");
                GameEventsProfilesCombo = (HudCombo)view["GameEventsProfilesCombo"];

                Logger.Debug("MainView: Getting GameEventsProfileCopyTo button...");
                GameEventsProfileCopyTo = (HudButton)view["GameEventsProfileCopyTo"];

                Logger.Debug("MainView: Getting GameEventsProfileReset button...");
                GameEventsProfileReset = (HudButton)view["GameEventsProfileReset"];

                Logger.Debug("MainView: All UI controls retrieved successfully...");

                Logger.Debug("MainView: Setting up event handlers...");

                if (SettingsProfilesCombo != null) {
                    SettingsProfilesCombo.Change += SettingsProfilesCombo_Change;
                }
                else {
                    Logger.WriteToChat("ERROR: SettingsProfilesCombo is null!");
                }

                if (SettingsProfileCopyTo != null) {
                    SettingsProfileCopyTo.Hit += SettingsProfileCopyTo_Hit;
                }
                else {
                    Logger.WriteToChat("ERROR: SettingsProfileCopyTo is null!");
                }

                if (SettingsProfileReset != null) {
                    SettingsProfileReset.Hit += SettingsProfileReset_Hit;
                }
                else {
                    Logger.WriteToChat("ERROR: SettingsProfileReset is null!");
                }

                if (AliasesProfilesCombo != null) {
                    AliasesProfilesCombo.Change += AliasesProfilesCombo_Change;
                }
                else {
                    Logger.WriteToChat("ERROR: AliasesProfilesCombo is null!");
                }

                if (AliasesProfileCopyTo != null) {
                    AliasesProfileCopyTo.Hit += AliasesProfileCopyTo_Hit;
                }
                else {
                    Logger.WriteToChat("ERROR: AliasesProfileCopyTo is null!");
                }

                if (AliasesProfileReset != null) {
                    AliasesProfileReset.Hit += AliasesProfileReset_Hit;
                }
                else {
                    Logger.WriteToChat("ERROR: AliasesProfileReset is null!");
                }

                if (GameEventsProfilesCombo != null) {
                    GameEventsProfilesCombo.Change += GameEventsProfilesCombo_Change;
                }
                else {
                    Logger.WriteToChat("ERROR: GameEventsProfilesCombo is null!");
                }

                if (GameEventsProfileCopyTo != null) {
                    GameEventsProfileCopyTo.Hit += GameEventsProfileCopyTo_Hit;
                }
                else {
                    Logger.WriteToChat("ERROR: GameEventsProfileCopyTo is null!");
                }

                if (GameEventsProfileReset != null) {
                    GameEventsProfileReset.Hit += GameEventsProfileReset_Hit;
                }
                else {
                    Logger.WriteToChat("ERROR: GameEventsProfileReset is null!");
                }

                if (CheckForUpdate != null) {
                    CheckForUpdate.Hit += CheckForUpdate_Hit;
                }
                else {
                    Logger.WriteToChat("ERROR: CheckForUpdate is null!");
                }

                if (ExportPCap != null) {
                    ExportPCap.Hit += ExportPCap_Hit;
                }
                else {
                    Logger.WriteToChat("ERROR: ExportPCap is null!");
                }

                if (SettingsButton != null) {
                    SettingsButton.Hit += SettingsButton_Hit;
                }
                else {
                    Logger.WriteToChat("ERROR: SettingsButton is null!");
                }

                Logger.Debug("MainView: Event handlers setup complete...");

                Logger.Debug("MainView: Setting up Changed event handlers...");

                UB.Plugin.PCap.Changed += PCap_Changed;
                Logger.Debug("MainView: PCap.Changed event set...");

                UB.Plugin.SettingsProfile.Changed += SettingsProfile_Changed;
                Logger.Debug("MainView: SettingsProfile.Changed event set...");

                UB.Aliases.Profile.Changed += AliasesProfile_Changed;
                Logger.Debug("MainView: Aliases.Profile.Changed event set...");

                UB.GameEvents.Profile.Changed += GameEventsProfile_Changed;
                Logger.Debug("MainView: GameEvents.Profile.Changed event set...");

                Logger.Debug("MainView: Starting buttons dictionary processing...");


                // Null check critical UI elements
                if (CheckForUpdate == null) {
                    Logger.WriteToChat("ERROR: CheckForUpdate button not found in MainView XML");
                    return;
                }
                if (ExportPCap == null) {
                    Logger.WriteToChat("ERROR: ExportPCap button not found in MainView XML");
                    return;
                }
                if (SettingsButton == null) {
                    Logger.WriteToChat("ERROR: Settings button not found in MainView XML");
                    return;
                }
                if (SettingsProfilesCombo == null) {
                    Logger.WriteToChat("ERROR: SettingsProfilesCombo not found in MainView XML");
                    return;
                }

                foreach (var kv in buttons) {
                    try {
                        Logger.Debug($"Processing button: {kv.Key} -> {kv.Value}");

                        var hudButton = (HudButton)view[kv.Key];
                        if (hudButton == null) {
                            Logger.WriteToChat($"ERROR: Button {kv.Key} not found in view!");
                            continue;
                        }

                        Logger.Debug($"Button {kv.Key} found, getting setting...");

                        var setting = GetSettingPropFromText(kv.Value);
                        if (setting == null) {
                            Logger.WriteToChat($"ERROR: Setting {kv.Value} not found!");
                            continue;
                        }

                        Logger.Debug($"Setting {kv.Value} found successfully");

                        //Logger.WriteToChat($"SUCCESS: {kv.Key} button and setting found");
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
                        Logger.WriteToChat($"ERROR processing button {kv.Key}: {ex.Message}");
                        Logger.LogException(ex);
                    }
                }

                Logger.Debug("MainView: Buttons processing complete, setting ExportPCap visibility...");
                ExportPCap.Visible = UB.Plugin.PCap;

                Logger.Debug("MainView: ExportPCap visibility set, populating Settings profiles...");
                PopulateProfiles(Tools.Plugin.SettingsProfileExtension, SettingsProfilesCombo, UB.Plugin.SettingsProfile);

                Logger.Debug("MainView: Settings profiles populated, skipping ClientUI profiles for now (will be populated after Client UI initialization)...");

                Logger.Debug("MainView: Populating Aliases profiles...");
                PopulateProfiles(Tools.Aliases.AliasesProfileExtension, AliasesProfilesCombo, UB.Aliases.Profile);

                Logger.Debug("MainView: Aliases profiles populated, populating GameEvents profiles...");
                PopulateProfiles(Tools.GameEvents.GameEventsProfileExtension, GameEventsProfilesCombo, UB.GameEvents.Profile);

                Logger.Debug("MainView: GameEvents profiles populated, setting up file watcher...");
                SetupFileWatcher();

                Logger.Debug("MainView: File watcher setup complete, MainView initialization finished!");
                
                // Initialize Client UI controls now that MainView is ready
                if (UB.Client != null) {
                    Logger.Debug("MainView: Initializing Client UI controls...");
                    UB.Client.InitUI();
                }
                
            }
            catch (Exception ex) {
                Logger.WriteToChat($"MainView Init FAILED: {ex.Message}");
                Logger.LogException(ex);
            }

        }

        private void SettingsButton_Hit(object sender, EventArgs e) {
            if (settingsView == null) {
                settingsView = new SettingsView(UB);
                settingsView.Init();
                settingsView.view.VisibleChanged += (s, ee) => {
                    settingsView.view.ShowInBar = settingsView.view.Visible;
                };
            }
            settingsView.view.Visible = !settingsView.view.Visible;
        }

        private void PCap_Changed(object sender, SettingChangedEventArgs e) {
            ExportPCap.Visible = UB.Plugin.PCap;
        }

        private void SettingsProfile_Changed(object sender, SettingChangedEventArgs e) {
            UB.Settings.SettingsPath = UB.Plugin.SettingsProfilePath;
            PopulateProfiles(Tools.Plugin.SettingsProfileExtension, SettingsProfilesCombo, UB.Plugin.SettingsProfile);
        }

        private void AliasesProfile_Changed(object sender, SettingChangedEventArgs e) {
            UB.AliasSettings.SettingsPath = UB.Aliases.AliasesProfilePath;
            PopulateProfiles(Tools.Aliases.AliasesProfileExtension, AliasesProfilesCombo, UB.Aliases.Profile);
        }

        private void GameEventsProfile_Changed(object sender, SettingChangedEventArgs e) {
            UB.GameEventsSettings.SettingsPath = UB.GameEvents.GameEventsProfilePath;
            PopulateProfiles(Tools.GameEvents.GameEventsProfileExtension, GameEventsProfilesCombo, UB.GameEvents.Profile);
        }

        private void WindowPosition_Changed(object sender, SettingChangedEventArgs e) {
            if (!timer.Enabled)
                view.Location = new Point(UB.Plugin.WindowPositionX.Value, UB.Plugin.WindowPositionY.Value);
        }

        private void CheckForUpdate_Hit(object sender, EventArgs e) {
            try {
                UpdateChecker.CheckForUpdate();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void ExportPCap_Hit(object sender, EventArgs e) {
            try {
                string filename = $"{Util.GetPluginDirectory()}\\pkt_{DateTime.UtcNow:yyyy-M-d}_{(int)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds}_log.pcap";
                UBHelper.PCap.Print(filename);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void UpdateButton(KeyValuePair<string, string> kv) {
            try {
                var hudButton = (HudButton)view[kv.Key];
                if (hudButton == null)
                    return;

                hudButton.OverlayImageRectangle = new Rectangle(3, 4, 16, 16);
                if ((bool)GetSettingPropFromText(kv.Value).Setting.GetValue()) {
                    hudButton.OverlayImage = 0x060069A1;
                }
                else {
                    hudButton.OverlayImage = 0x060011F8;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex.ToString());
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

        internal void PopulateProfiles(string profileExtension, HudCombo profilesCombo, string selected) {
            profilesCombo.Clear();
            profilesCombo.AddItem("[character]", "[character]");
            profilesCombo.Current = 0;
            string[] profiles = Directory.GetFiles(Util.GetProfilesDirectory(), $"*.{profileExtension}");
            List<string> foundProfileNames = new List<string>();
            foreach (var profile in profiles) {
                var name = Path.GetFileName(profile).Replace("." + profileExtension, "");
                profilesCombo.AddItem(name, name);
                if (name == selected)
                    profilesCombo.Current = profilesCombo.Count - 1;
                foundProfileNames.Add(name);
            }
            if (selected != "[character]" && !foundProfileNames.Contains(selected)) {
                profilesCombo.AddItem(selected, selected);
                profilesCombo.Current = profilesCombo.Count - 1;
            }
        }

        private void SetupFileWatcher() {
            profilesWatcher = new FileSystemWatcher();
            profilesWatcher.Path = Util.GetProfilesDirectory();
            profilesWatcher.Filter = $"*.json";

            profilesWatcher.Created += ProfilesWatcher_Changed;
            profilesWatcher.Renamed += ProfilesWatcher_Changed;
            profilesWatcher.Deleted += ProfilesWatcher_Changed;

            profilesWatcher.EnableRaisingEvents = true;
        }

        private void ProfilesWatcher_Changed(object sender, FileSystemEventArgs e) {
            PopulateProfiles(Tools.Plugin.SettingsProfileExtension, SettingsProfilesCombo, UB.Plugin.SettingsProfile);
            
            // Only populate ClientUI profiles if the combo is ready
            if (UB.Client?.ClientUIProfilesCombo != null) {
                PopulateProfiles(Tools.Client.ClientUIProfileExtension, UB.Client.ClientUIProfilesCombo, UB.Client.UIProfile);
            }
            
            PopulateProfiles(Tools.Aliases.AliasesProfileExtension, AliasesProfilesCombo, UB.Aliases.Profile);
            PopulateProfiles(Tools.GameEvents.GameEventsProfileExtension, GameEventsProfilesCombo, UB.GameEvents.Profile);
        }

        private void SettingsProfileReset_Hit(object sender, EventArgs e) {
            ResetProfile(SettingType.Profile, UB.Settings, UB.Plugin.SettingsProfile);
        }


        private void SettingsProfileCopyTo_Hit(object sender, EventArgs e) {
            CopyProfile(UB.Plugin.SettingsProfile, UB.Plugin.SettingsProfilePath, (v) => {
                return Path.Combine(Util.GetProfilesDirectory(), $"{v}.{Tools.Plugin.SettingsProfileExtension}");
            });
        }

        private void SettingsProfilesCombo_Change(object sender, EventArgs e) {
            UB.Plugin.SettingsProfile.Value = ((HudStaticText)SettingsProfilesCombo[SettingsProfilesCombo.Current]).Text;
        }

        private void AliasesProfileReset_Hit(object sender, EventArgs e) {
            ResetProfile(SettingType.Alias, UB.AliasSettings, UB.Aliases.Profile);
        }

        private void AliasesProfileCopyTo_Hit(object sender, EventArgs e) {
            CopyProfile(UB.Aliases.Profile, UB.Aliases.AliasesProfilePath, (v) => {
                return Path.Combine(Util.GetProfilesDirectory(), $"{v}.{Tools.Aliases.AliasesProfileExtension}");
            });
        }

        private void AliasesProfilesCombo_Change(object sender, EventArgs e) {
            UB.Aliases.Profile.Value = ((HudStaticText)AliasesProfilesCombo[AliasesProfilesCombo.Current]).Text;
        }

        private void GameEventsProfileReset_Hit(object sender, EventArgs e) {
            ResetProfile(SettingType.GameEvent, UB.GameEventsSettings, UB.GameEvents.Profile);
        }

        private void GameEventsProfileCopyTo_Hit(object sender, EventArgs e) {
            CopyProfile(UB.GameEvents.Profile, UB.GameEvents.GameEventsProfilePath, (v) => {
                return Path.Combine(Util.GetProfilesDirectory(), $"{v}.{Tools.GameEvents.GameEventsProfileExtension}");
            });
        }

        private void GameEventsProfilesCombo_Change(object sender, EventArgs e) {
            UB.GameEvents.Profile.Value = ((HudStaticText)GameEventsProfilesCombo[GameEventsProfilesCombo.Current]).Text;
        }

        internal void CopyProfile(ISetting profileSetting, string profilePath, Func<string, string> calcNewProfilePath) {
            if (textEditPopup != null)
                textEditPopup.Dispose();

            textEditPopup = new TextEditPopup(UB.MainView.view, "", $"Copy profile '{profileSetting.GetValue()}' to:");
            textEditPopup.ClickedOK += (s, te) => {
                if (string.IsNullOrEmpty(textEditPopup.Value)) {
                    Logger.Error($"Profile name must not be empty");
                    return;
                }

                var newProfilePath = calcNewProfilePath(textEditPopup.Value);
                if (File.Exists(newProfilePath)) {
                    Logger.Error($"Profile already exists: {newProfilePath}");
                }
                else if (!File.Exists(profilePath)) {
                    Logger.Error($"Existing profile does not exist: {profilePath}");
                }
                else {
                    Logger.WriteToChat($"Copying profile '{profileSetting.GetValue()}' to new profile: {textEditPopup.Value}");
                    File.Copy(profilePath, newProfilePath);
                    profileSetting.SetValue(textEditPopup.Value);
                }
            };
        }

        internal void ResetProfile(SettingType settingType, Settings settings, string profileName) {
            if (confirmationPopup != null)
                confirmationPopup.Dispose();

            confirmationPopup = new ConfirmationDialog(UB.MainView.view, "Are you sure you want to clear this profile and set it to entirely default values?");
            confirmationPopup.ClickedOK += (s, ce) => {
                foreach (var setting in settings.GetAll()) {
                    if (setting.SettingType == settingType)
                        setting.SetValue(setting.GetDefaultValue());
                }
                Logger.WriteToChat($"Reset profile to defaults: {profileName}");
            };
        }

        internal void ImportProfile(Func<bool> ok) {
            if (confirmationPopup != null)
                confirmationPopup.Dispose();

            confirmationPopup = new ConfirmationDialog(UB.MainView.view, "Are you sure you want to clear this profile and import fresh values?");
            confirmationPopup.ClickedOK += (s, ce) => {
                ok();
            };
        }

        internal override ACImage GetIcon() {
            if (icon != null)
                return icon;
            icon = GetIcon("UtilityBelt.Resources.icons.utilitybelt.png");
            return icon;
        }

        new public void Dispose() {
            base.Dispose();
            if (icon != null) icon.Dispose();
            UB.Plugin.PCap.Changed -= PCap_Changed;
            UB.Plugin.WindowPositionX.Changed -= WindowPosition_Changed;
            UB.Plugin.WindowPositionY.Changed -= WindowPosition_Changed;
            if (settingsView != null) settingsView.Dispose();
            if (profilesWatcher != null) profilesWatcher.Dispose();
            if (textEditPopup != null) textEditPopup.Dispose();
            if (confirmationPopup != null) confirmationPopup.Dispose();
        }
    }
}
