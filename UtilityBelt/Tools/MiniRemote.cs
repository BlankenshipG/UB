using System;
using System.Text.RegularExpressions;
using UtilityBelt.Lib;
using UtilityBelt.Service.Lib.Settings;
using UtilityBelt.Views;
using VirindiViewService;
using System.Drawing;
using System.Linq;

namespace UtilityBelt.Tools {
    [Name("MiniRemote")]
    [Summary("A compact remote control for quick access to common tools and StatusHUD statistics")]
    [FullDescription(@"This tool provides a compact interface showing per-hour statistics from StatusHUD 
    and quick toggle buttons for common tools like Auto-Dispel, Auto-Chunk, Auto-Clap, etc.
    
    Features:
    - Real-time per-hour statistics display
    - Quick toggle buttons for portal gem usage
    - Compact, always-on-top interface
    - Easy access to main settings
    - Window position persistence between sessions")]
    public class MiniRemote : ToolBase {

        #region Settings
        [Summary("Enabled")]
        [Hotkey("MiniRemote", "Toggle MiniRemote display")]
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        [Summary("Window X Position")]
        public readonly Setting<int> WindowX = new Setting<int>(100);

        [Summary("Window Y Position")]
        public readonly Setting<int> WindowY = new Setting<int>(100);

        [Summary("Window Width")]
        public readonly Setting<int> WindowWidth = new Setting<int>(660);

        [Summary("Window Height")]
        public readonly Setting<int> WindowHeight = new Setting<int>(120);
        #endregion

        // View
        private MiniRemoteView view;

        public MiniRemote(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            try {
                view = new MiniRemoteView(UB);
                view.Init();

                // Restore window position and size
                RestoreWindowPosition();

                // Setup position change tracking using Moved event
                if (view != null && view.view != null) {
                    view.view.Moved += View_Moved;
                }

                Enabled.Changed += (s, e) => {
                    if (Enabled.Value) {
                        view.Show();
                        RestoreWindowPosition(); // Ensure position is restored when enabled
                    } else {
                        view.Hide();
                    }
                };

                if (Enabled.Value) {
                    view.Show();
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"{Name}: Error initializing MiniRemote: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void RestoreWindowPosition() {
            try {
                if (view?.view != null) {
                    // Restore position
                    view.view.Location = new Point(WindowX.Value, WindowY.Value);
                    
                    // Restore size - set width and height separately
                    view.view.Width = WindowWidth.Value;
                    view.view.Height = WindowHeight.Value;
                    
                    Logger.Debug($"{Name}: Window position restored to ({WindowX.Value}, {WindowY.Value}), size ({WindowWidth.Value}, {WindowHeight.Value})");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void View_Moved(object sender, EventArgs e) {
            try {
                if (view?.view != null) {
                    // Save position
                    WindowX.Value = view.view.Location.X;
                    WindowY.Value = view.view.Location.Y;
                    
                    // Save size
                    WindowWidth.Value = view.view.Width;
                    WindowHeight.Value = view.view.Height;
                    
                    Logger.Debug($"{Name}: Position and size saved to ({WindowX.Value}, {WindowY.Value}), size ({WindowWidth.Value}, {WindowHeight.Value})");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    try {
                        // Save final position before disposing
                        if (view?.view != null) {
                            WindowX.Value = view.view.Location.X;
                            WindowY.Value = view.view.Location.Y;
                            WindowWidth.Value = view.view.Width;
                            WindowHeight.Value = view.view.Height;
                        }
                        
                        // Clean up event handlers
                        if (view?.view != null) {
                            view.view.Moved -= View_Moved;
                        }
                        
                        view?.Dispose();
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                }
                disposedValue = true;
            }
            base.Dispose(disposing);
        }

        #region Commands
        [Summary("Opens the MiniRemote interface")]
        [Usage("/ub miniremote [show|hide|toggle|resetpos|status]")]
        [Example("/ub miniremote show", "Shows the MiniRemote interface")]
        [Example("/ub miniremote hide", "Hides the MiniRemote interface")]
        [Example("/ub miniremote toggle", "Toggles the MiniRemote interface visibility")]
        [Example("/ub miniremote resetpos", "Resets MiniRemote window to default position")]
        [Example("/ub miniremote status", "Shows MiniRemote status and tool dependencies")]
        [CommandPattern("miniremote", @"^(show|hide|toggle|resetpos|status)$")]
        public void DoMiniRemote(string command, Match args) {
            try {
                var action = args.Groups[1].Value.ToLower();

                switch (action) {
                    case "show":
                        view?.Show();
                        RestoreWindowPosition();
                        Logger.WriteToChat($"{Name}: MiniRemote shown");
                        break;
                    case "hide":
                        view?.Hide();
                        Logger.WriteToChat($"{Name}: MiniRemote hidden");
                        break;
                    case "toggle":
                        view?.ToggleVisibility();
                        if (view?.IsVisible == true) {
                            RestoreWindowPosition();
                        }
                        Logger.WriteToChat($"{Name}: MiniRemote toggled to {(view?.IsVisible == true ? "visible" : "hidden")}");
                        break;
                    case "resetpos":
                        ResetWindowPosition();
                        Logger.WriteToChat($"{Name}: Window position reset to default");
                        break;
                    case "status":
                        ShowStatus();
                        break;
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"{Name}: Error in command: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void ResetWindowPosition() {
            try {
                WindowX.Value = 100;
                WindowY.Value = 100;
                WindowWidth.Value = 660;
                WindowHeight.Value = 120;
                
                if (view?.view != null) {
                    view.view.Location = new Point(WindowX.Value, WindowY.Value);
                    view.view.Width = WindowWidth.Value;
                    view.view.Height = WindowHeight.Value;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ShowStatus() {
            try {
                Logger.WriteToChat($"{Name}: Status Report");
                Logger.WriteToChat($"  Enabled: {Enabled.Value}");
                Logger.WriteToChat($"  View Created: {view != null}");
                Logger.WriteToChat($"  View Visible: {view?.IsVisible ?? false}");
                Logger.WriteToChat($"  Window Position: ({WindowX.Value}, {WindowY.Value})");
                Logger.WriteToChat($"  Window Size: {WindowWidth.Value} x {WindowHeight.Value}");
                
                // Check tool dependencies
                Logger.WriteToChat($"  Tool Dependencies:");
                Logger.WriteToChat($"    StatusHUD: {(UB.StatusHUD != null ? "Available" : "Missing")}");
                Logger.WriteToChat($"    BankBalances: {(UB.BankBalances != null ? "Available" : "Missing")}");
                Logger.WriteToChat($"    Leaftide: {(UB.Leaftide != null ? "Available" : "Missing")}");
                Logger.WriteToChat($"    AutoDispel: {(UB.DispelTool != null ? "Available" : "Missing")}");
                Logger.WriteToChat($"    DuleHealer: {(UB.DuleHealer != null ? "Available" : "Missing")}");
                
                if (view?.view != null) {
                    Logger.WriteToChat($"  Current Window Position: ({view.view.Location.X}, {view.view.Location.Y})");
                    Logger.WriteToChat($"  Current Window Size: {view.view.Width} x {view.view.Height}");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"{Name}: Error showing status: {ex.Message}");
            }
        }

        [Summary("Opens the main settings window")]
        [Usage("/ub miniremote settings")]
        [Example("/ub miniremote settings", "Opens the main UtilityBelt settings window")]
        [CommandPattern("miniremote", @"^settings$")]
        public void OpenSettings(string command, Match args) {
            try {
                UB.MainView.view.Visible = true;
                Logger.WriteToChat($"{Name}: Settings opened");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"{Name}: Error opening settings: {ex.Message}");
                Logger.LogException(ex);
            }
        }
        #endregion
    }
} 