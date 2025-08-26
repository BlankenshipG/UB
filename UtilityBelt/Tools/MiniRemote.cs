using System;
using System.Text.RegularExpressions;
using UtilityBelt.Lib;
using UtilityBelt.Service.Lib.Settings;
using UtilityBelt.Views;
using VirindiViewService;
using System.Drawing;
using System.Linq;
using System.Collections.Generic;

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
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        // Layout mode setting
        public Setting<bool> IsHorizontalLayout = new Setting<bool>(false);
        
        // Vertical layout window persistence settings
        public Setting<int> VerticalWindowX = new Setting<int>(100);
        public Setting<int> VerticalWindowY = new Setting<int>(100);
        public Setting<int> VerticalWindowWidth = new Setting<int>(75);
        public Setting<int> VerticalWindowHeight = new Setting<int>(400);
        
        // Horizontal layout window persistence settings
        public Setting<int> HorizontalWindowX = new Setting<int>(100);
        public Setting<int> HorizontalWindowY = new Setting<int>(100);
        public Setting<int> HorizontalWindowWidth = new Setting<int>(400);
        public Setting<int> HorizontalWindowHeight = new Setting<int>(60);
        
        // Legacy settings for backward compatibility (will be migrated)
        public Setting<int> WindowX = new Setting<int>(100);
        public Setting<int> WindowY = new Setting<int>(100);
        public Setting<int> WindowWidth = new Setting<int>(75);
        public Setting<int> WindowHeight = new Setting<int>(400);
        #endregion

        // View
        private MiniRemoteView verticalView;
        private MiniRemoteViewH horizontalView;
        private MiniRemoteView currentView;
        
        // Timer for checking window changes (since Moved event isn't working)
        private System.Windows.Forms.Timer windowCheckTimer;
        private Point lastKnownLocation;
        private Size lastKnownSize;

        public MiniRemote(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            try {
                // Migrate legacy settings if needed
                MigrateLegacySettings();
                
                // Clean up existing view if it exists (for hot reloads)
                if (currentView != null) {
                    try {
                        Logger.WriteToChat($"{Name}: HOT RELOAD - Cleaning up existing view");
                        
                        // Save current position and size before cleanup (for hot reload)
                        if (currentView != null) {
                            var currentX = currentView.view.Location.X;
                            var currentY = currentView.view.Location.Y;
                            var currentWidth = currentView.view.Width;
                            var currentHeight = currentView.view.Height;
                            
                            Logger.WriteToChat($"{Name}: HOT RELOAD - Current window state: X={currentX}, Y={currentY}, W={currentWidth}, H={currentHeight}");
                            
                            // Save to the appropriate layout-specific settings
                            if (IsHorizontalLayout.Value) {
                                Logger.WriteToChat($"{Name}: HOT RELOAD - Previous horizontal state: X={HorizontalWindowX.Value}, Y={HorizontalWindowY.Value}, W={HorizontalWindowWidth.Value}, H={HorizontalWindowHeight.Value}");
                                HorizontalWindowX.Value = currentX;
                                HorizontalWindowY.Value = currentY;
                                HorizontalWindowWidth.Value = currentWidth;
                                HorizontalWindowHeight.Value = currentHeight;
                                Logger.WriteToChat($"{Name}: HOT RELOAD - Saved new horizontal state: X={HorizontalWindowX.Value}, Y={HorizontalWindowY.Value}, W={HorizontalWindowWidth.Value}, H={HorizontalWindowHeight.Value}");
                            } else {
                                Logger.WriteToChat($"{Name}: HOT RELOAD - Previous vertical state: X={VerticalWindowX.Value}, Y={VerticalWindowY.Value}, W={VerticalWindowWidth.Value}, H={VerticalWindowHeight.Value}");
                                VerticalWindowX.Value = currentX;
                                VerticalWindowY.Value = currentY;
                                VerticalWindowWidth.Value = currentWidth;
                                VerticalWindowHeight.Value = currentHeight;
                                Logger.WriteToChat($"{Name}: HOT RELOAD - Saved new vertical state: X={VerticalWindowX.Value}, Y={VerticalWindowY.Value}, W={VerticalWindowWidth.Value}, H={VerticalWindowHeight.Value}");
                            }
                        }
                        
                        if (currentView != null) {
                            currentView.view.Moved -= View_Moved;
                        }
                        currentView.Dispose();
                        currentView = null;
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"{Name}: HOT RELOAD - Error cleaning up existing view: {ex.Message}");
                    }
                }

                // Create both views
                verticalView = new MiniRemoteView(UB);
                horizontalView = new MiniRemoteViewH(UB);

                // Initialize both views
                verticalView.Init();
                horizontalView.Init();
                
                // Set the current view based on the saved layout mode
                currentView = IsHorizontalLayout.Value ? horizontalView : verticalView;

                Logger.WriteToChat($"{Name}: INIT - Both views created and initialized, current view set to {(IsHorizontalLayout.Value ? "horizontal" : "vertical")}");

                // Set appropriate default dimensions if this is the first time or if dimensions are at defaults
                if (IsHorizontalLayout.Value) {
                    Logger.WriteToChat($"{Name}: INIT - Using horizontal layout dimensions: {HorizontalWindowWidth.Value}x{HorizontalWindowHeight.Value}");
                } else {
                    Logger.WriteToChat($"{Name}: INIT - Using vertical layout dimensions: {VerticalWindowWidth.Value}x{VerticalWindowHeight.Value}");
                }

                // Apply the saved layout mode if it's horizontal
                if (IsHorizontalLayout.Value) {
                    // Horizontal view is already set as currentView
                }

                Logger.WriteToChat($"{Name}: INIT - View created and initialized, about to restore window position");

                // Restore window position and size
                RestoreWindowPosition();

                Logger.WriteToChat($"{Name}: INIT - Window position restored, setting up Moved event handler");

                // Setup position change tracking using Moved event
                if (currentView != null && currentView.view != null) {
                    Logger.WriteToChat($"{Name}: INIT - Setting up event handlers for window changes");
                    
                    // Initialize last known position and size
                    lastKnownLocation = currentView.view.Location;
                    lastKnownSize = new Size(currentView.view.Width, currentView.view.Height);
                    Logger.WriteToChat($"{Name}: INIT - Initial position: {lastKnownLocation}, size: {lastKnownSize}");
                    
                    // Try to connect to the Moved event
                    try {
                        currentView.view.Moved += View_Moved;
                        Logger.WriteToChat($"{Name}: INIT - Moved event handler connected successfully");
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"{Name}: INIT - Failed to connect Moved event: {ex.Message}");
                    }
                    
                    // Also try to connect to other potential events
                    try {
                        if (currentView.view.GetType().GetEvent("Resized") != null) {
                            Logger.WriteToChat($"{Name}: INIT - Resized event is available");
                        }
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"{Name}: INIT - Error checking Resized event: {ex.Message}");
                    }
                    
                    Logger.WriteToChat($"{Name}: INIT - Available events on view: {string.Join(", ", currentView.view.GetType().GetEvents().Select(e => e.Name))}");
                    
                    // Setup timer-based window change detection (fallback since events aren't working)
                    SetupWindowChangeTimer();
                }

                Enabled.Changed += (s, e) => {
                    if (Enabled.Value) {
                        currentView.Show();
                        RestoreWindowPosition(); // Ensure position is restored when enabled
                    } else {
                        currentView.Hide();
                    }
                };

                if (Enabled.Value) {
                    currentView.Show();
                }

                Logger.Debug($"{Name}: Initialization complete. View created: {currentView != null}, View visible: {currentView?.IsVisible}, Underlying view visible: {currentView?.view?.Visible}");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"{Name}: Error initializing MiniRemote: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void RestoreWindowPosition() {
            try {
                Logger.WriteToChat("MiniRemote: RESTORE - About to restore window position and size");
                
                if (currentView?.view == null) return;
                
                // Get the appropriate settings based on current layout
                int x, y, width, height;
                if (IsHorizontalLayout.Value) {
                    x = HorizontalWindowX.Value;
                    y = HorizontalWindowY.Value;
                    width = HorizontalWindowWidth.Value;
                    height = HorizontalWindowHeight.Value;
                    Logger.WriteToChat($"MiniRemote: RESTORE - Using horizontal layout settings: {width}x{height} at ({x}, {y})");
                } else {
                    x = VerticalWindowX.Value;
                    y = VerticalWindowY.Value;
                    width = VerticalWindowWidth.Value;
                    height = VerticalWindowHeight.Value;
                    Logger.WriteToChat($"MiniRemote: RESTORE - Using vertical layout settings: {width}x{height} at ({x}, {y})");
                }
                
                Logger.WriteToChat($"MiniRemote: RESTORE - Saved values: X={x}, Y={y}, W={width}, H={height}");
                
                currentView.view.Location = new Point(x, y);
                currentView.view.Width = width;
                currentView.view.Height = height;
                
                Logger.WriteToChat($"MiniRemote: RESTORE - Window position restored to ({x}, {y}), size ({width}, {height})");
                
                Logger.WriteToChat($"MiniRemote: RESTORE - Actual window state after restore: X={currentView.view.Location.X}, Y={currentView.view.Location.Y}, W={currentView.view.Width}, H={currentView.view.Height}");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"MiniRemote: Failed to restore window position: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void View_Moved(object sender, EventArgs e) {
            Logger.WriteToChat($"{Name}: MOVED - Event fired! Sender: {sender?.GetType().Name}, EventArgs: {e?.GetType().Name}");
            
            try {
                if (currentView?.view != null) {
                    var newX = currentView.view.Location.X;
                    var newY = currentView.view.Location.Y;
                    var newWidth = currentView.view.Width;
                    var newHeight = currentView.view.Height;
                    
                    Logger.WriteToChat($"{Name}: MOVED - Window moved/resized to: X={newX}, Y={newY}, W={newWidth}, H={newHeight}");
                    
                    // Save to the appropriate layout-specific settings
                    if (IsHorizontalLayout.Value) {
                        Logger.WriteToChat($"{Name}: MOVED - Previous horizontal state: X={HorizontalWindowX.Value}, Y={HorizontalWindowY.Value}, W={HorizontalWindowWidth.Value}, H={HorizontalWindowHeight.Value}");
                        
                        HorizontalWindowX.Value = newX;
                        HorizontalWindowY.Value = newY;
                        HorizontalWindowWidth.Value = newWidth;
                        HorizontalWindowHeight.Value = newHeight;
                        
                        Logger.WriteToChat($"{Name}: MOVED - New horizontal state saved: X={HorizontalWindowX.Value}, Y={HorizontalWindowY.Value}, W={HorizontalWindowWidth.Value}, H={HorizontalWindowHeight.Value}");
                    } else {
                        Logger.WriteToChat($"{Name}: MOVED - Previous vertical state: X={VerticalWindowX.Value}, Y={VerticalWindowY.Value}, W={VerticalWindowWidth.Value}, H={VerticalWindowHeight.Value}");
                        
                        VerticalWindowX.Value = newX;
                        VerticalWindowY.Value = newY;
                        VerticalWindowWidth.Value = newWidth;
                        VerticalWindowHeight.Value = newHeight;
                        
                        Logger.WriteToChat($"{Name}: MOVED - New vertical state saved: X={VerticalWindowX.Value}, Y={VerticalWindowY.Value}, W={VerticalWindowWidth.Value}, H={VerticalWindowHeight.Value}");
                    }
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"{Name}: MOVED - Error saving position: {ex.Message}");
            }
        }

        private void SetupWindowChangeTimer() {
            try {
                windowCheckTimer = new System.Windows.Forms.Timer();
                windowCheckTimer.Interval = 500; // Check every 500ms
                windowCheckTimer.Tick += WindowCheckTimer_Tick;
                windowCheckTimer.Start();
                //Logger.WriteToChat($"{Name}: INIT - Window change timer started (500ms interval)");
            }
            catch (Exception ex) {
                //Logger.WriteToChat($"{Name}: INIT - Failed to setup window change timer: {ex.Message}");
            }
        }

        private void WindowCheckTimer_Tick(object sender, EventArgs e) {
            try {
                if (currentView?.view != null) {
                    var currentLocation = currentView.view.Location;
                    var currentSize = new Size(currentView.view.Width, currentView.view.Height);
                    
                    // Check if position or size has changed
                    if (currentLocation != lastKnownLocation || currentSize != lastKnownSize) {
                        //Logger.WriteToChat($"{Name}: TIMER - Window changed! Old: {lastKnownLocation}, {lastKnownSize} -> New: {currentLocation}, {currentSize}");
                        
                        // Save to the appropriate layout-specific settings
                        if (IsHorizontalLayout.Value) {
                            HorizontalWindowX.Value = currentLocation.X;
                            HorizontalWindowY.Value = currentLocation.Y;
                            HorizontalWindowWidth.Value = currentSize.Width;
                            HorizontalWindowHeight.Value = currentSize.Height;
                        } else {
                            VerticalWindowX.Value = currentLocation.X;
                            VerticalWindowY.Value = currentLocation.Y;
                            VerticalWindowWidth.Value = currentSize.Width;
                            VerticalWindowHeight.Value = currentSize.Height;
                        }
                        
                        //Logger.WriteToChat($"{Name}: TIMER - New values saved to {(IsHorizontalLayout.Value ? "horizontal" : "vertical")} layout settings");
                        
                        // Update our tracking variables
                        lastKnownLocation = currentLocation;
                        lastKnownSize = currentSize;
                    }
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"{Name}: TIMER - Error checking window changes: {ex.Message}");
            }
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    try {
                        Logger.Debug($"{Name}: Disposing MiniRemote tool...");
                        
                        // Stop and dispose the window check timer
                        if (windowCheckTimer != null) {
                            windowCheckTimer.Stop();
                            windowCheckTimer.Dispose();
                            windowCheckTimer = null;
                        }
                        
                        // Save final position before disposing
                        if (currentView?.view != null) {
                            if (IsHorizontalLayout.Value) {
                                HorizontalWindowX.Value = currentView.view.Location.X;
                                HorizontalWindowY.Value = currentView.view.Location.Y;
                                HorizontalWindowWidth.Value = currentView.view.Width;
                                HorizontalWindowHeight.Value = currentView.view.Height;
                            } else {
                                VerticalWindowX.Value = currentView.view.Location.X;
                                VerticalWindowY.Value = currentView.view.Location.Y;
                                VerticalWindowWidth.Value = currentView.view.Width;
                                VerticalWindowHeight.Value = currentView.view.Height;
                            }
                        }
                        
                        // Clean up event handlers
                        if (currentView?.view != null) {
                            currentView.view.Moved -= View_Moved;
                        }
                        
                        // Clean up views
                        if (verticalView != null) {
                            verticalView.Dispose();
                            verticalView = null;
                        }
                        if (horizontalView != null) {
                            horizontalView.Dispose();
                            horizontalView = null;
                        }
                        currentView = null;
                        
                        Logger.Debug($"{Name}: MiniRemote tool disposed successfully");
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                        Logger.WriteToChat($"{Name}: Error during disposal: {ex.Message}");
                    }
                }
                disposedValue = true;
            }
            base.Dispose(disposing);
        }

        #region Commands
        [Summary("Opens the MiniRemote interface")]
        [Usage("/ub miniremote [show|hide|toggle|resetpos|status|settings|layout]")]
        [Example("/ub miniremote show", "Shows the MiniRemote interface")]
        [Example("/ub miniremote hide", "Hides the MiniRemote interface")]
        [Example("/ub miniremote toggle", "Toggles the MiniRemote interface visibility")]
        [Example("/ub miniremote resetpos", "Resets MiniRemote window to default position")]
        [Example("/ub miniremote status", "Shows MiniRemote status and tool dependencies")]
        [Example("/ub miniremote settings", "Opens the main UtilityBelt settings window")]
        [Example("/ub miniremote layout", "Toggles between vertical and horizontal layouts")]
        [CommandPattern("miniremote", @"^(show|hide|toggle|resetpos|status|settings|layout)$")]
        public void DoMiniRemote(string command, Match args) {
            try {
                var action = args.Groups[1].Value.ToLower();

                switch (action) {
                    case "show":
                        currentView?.Show();
                        RestoreWindowPosition();
                        Logger.WriteToChat($"{Name}: MiniRemote shown");
                        break;
                    case "hide":
                        currentView?.Hide();
                        Logger.WriteToChat($"{Name}: MiniRemote hidden");
                        break;
                    case "toggle":
                        Logger.Debug($"{Name}: Toggle command. Current Enabled.Value: {Enabled.Value}");
                        Enabled.Value = !Enabled.Value;
                        Logger.Debug($"{Name}: Toggle command changed Enabled.Value to: {Enabled.Value}");
                        Logger.WriteToChat($"{Name}: MiniRemote toggled to {Enabled.Value}");
                        break;
                    case "resetpos":
                        ResetWindowPosition();
                        Logger.WriteToChat($"{Name}: Window position reset to default");
                        break;
                    case "status":
                        ShowStatus();
                        break;
                    case "settings":
                        OpenSettings();
                        break;
                    case "layout":
                        ToggleLayout();
                        break;
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"{Name}: Error in command: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void OpenSettings() {
            try {
                UB.MainView.view.Visible = true;
                Logger.WriteToChat($"{Name}: Settings opened");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"{Name}: Error opening settings: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void ResetWindowPosition() {
            try {
                // Set default dimensions based on current layout mode
                if (IsHorizontalLayout.Value) {
                    HorizontalWindowWidth.Value = 400;
                    HorizontalWindowHeight.Value = 60;
                    HorizontalWindowX.Value = 100;
                    HorizontalWindowY.Value = 100;
                } else {
                    VerticalWindowWidth.Value = 75;
                    VerticalWindowHeight.Value = 400;
                    VerticalWindowX.Value = 100;
                    VerticalWindowY.Value = 100;
                }
                
                if (currentView?.view != null) {
                    if (IsHorizontalLayout.Value) {
                        currentView.view.Location = new Point(HorizontalWindowX.Value, HorizontalWindowY.Value);
                        currentView.view.Width = HorizontalWindowWidth.Value;
                        currentView.view.Height = HorizontalWindowHeight.Value;
                    } else {
                        currentView.view.Location = new Point(VerticalWindowX.Value, VerticalWindowY.Value);
                        currentView.view.Width = VerticalWindowWidth.Value;
                        currentView.view.Height = VerticalWindowHeight.Value;
                    }
                }
                
                Logger.WriteToChat($"{Name}: Window position reset to default {(IsHorizontalLayout.Value ? "horizontal" : "vertical")} layout: {(IsHorizontalLayout.Value ? HorizontalWindowWidth.Value : VerticalWindowWidth.Value)}x{(IsHorizontalLayout.Value ? HorizontalWindowHeight.Value : VerticalWindowHeight.Value)} at ({(IsHorizontalLayout.Value ? HorizontalWindowX.Value : VerticalWindowX.Value)}, {(IsHorizontalLayout.Value ? HorizontalWindowY.Value : VerticalWindowY.Value)})");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ShowStatus() {
            try {
                Logger.WriteToChat($"{Name}: Status Report");
                Logger.WriteToChat($"  Enabled: {Enabled.Value}");
                Logger.WriteToChat($"  Layout Mode: {(IsHorizontalLayout.Value ? "Horizontal" : "Vertical")}");
                Logger.WriteToChat($"  View Created: {currentView != null}");
                Logger.WriteToChat($"  View Visible: {currentView?.IsVisible ?? false}");
                
                // Show layout-specific settings
                if (IsHorizontalLayout.Value) {
                    Logger.WriteToChat($"  Horizontal Layout Settings:");
                    Logger.WriteToChat($"    Position: ({HorizontalWindowX.Value}, {HorizontalWindowY.Value})");
                    Logger.WriteToChat($"    Size: {HorizontalWindowWidth.Value} x {HorizontalWindowHeight.Value}");
                } else {
                    Logger.WriteToChat($"  Vertical Layout Settings:");
                    Logger.WriteToChat($"    Position: ({VerticalWindowX.Value}, {VerticalWindowY.Value})");
                    Logger.WriteToChat($"    Size: {VerticalWindowWidth.Value} x {VerticalWindowHeight.Value}");
                }
                
                // Check tool dependencies
                Logger.WriteToChat($"  Tool Dependencies:");
                Logger.WriteToChat($"    StatusHUD: {(UB.StatusHUD != null ? "Available" : "Missing")}");
                Logger.WriteToChat($"    BankBalances: {(UB.BankBalances != null ? "Available" : "Missing")}");
                Logger.WriteToChat($"    Leaftide: {(UB.Leaftide != null ? "Available" : "Missing")}");
                Logger.WriteToChat($"    AutoDispel: {(UB.DispelTool != null ? "Available" : "Missing")}");
                Logger.WriteToChat($"    SurgingStrength: {(UB.SurgingStrength != null ? "Available" : "Missing")}");
                Logger.WriteToChat($"    HealingBuddy: {(UB.HealingBuddy != null ? "Available" : "Missing")}");
                Logger.WriteToChat($"    XPCalculator: {(UB.XPCalculator != null ? "Available" : "Missing")}");
                
                if (currentView?.view != null) {
                    Logger.WriteToChat($"  Current Window Position: ({currentView.view.Location.X}, {currentView.view.Location.Y})");
                    Logger.WriteToChat($"  Current Window Size: {currentView.view.Width} x {currentView.view.Height}");
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"{Name}: Error showing status: {ex.Message}");
            }
        }

        public void ToggleLayout() {
            try {
                Logger.WriteToChat("MiniRemote: Toggling layout mode...");
                
                // Toggle the layout mode
                IsHorizontalLayout.SetValue(!IsHorizontalLayout.Value);
                
                // Apply the new layout
                ApplyLayout(IsHorizontalLayout.Value);
                
                // Save the new layout preference
                Logger.WriteToChat($"MiniRemote: Layout changed to {(IsHorizontalLayout.Value ? "Horizontal" : "Vertical")} mode");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"MiniRemote: Failed to toggle layout: {ex.Message}");
                Logger.LogException(ex);
            }
        }
        
        private void ApplyLayout(bool isHorizontal) {
            try {
                Logger.WriteToChat($"MiniRemote: ApplyLayout called with isHorizontal={isHorizontal}");
                
                if (currentView == null) {
                    Logger.WriteToChat("MiniRemote: ApplyLayout - currentView is null, cannot proceed");
                    return;
                }
                
                Logger.WriteToChat($"MiniRemote: ApplyLayout - Current view state: IsVisible={currentView.IsVisible}, view.Visible={currentView.view?.Visible}");
                
                // Save current position and size to the layout that's about to be hidden
                var currentX = currentView.view.Location.X;
                var currentY = currentView.view.Location.Y;
                var currentWidth = currentView.view.Width;
                var currentHeight = currentView.view.Height;
                
                // Save to the layout that's currently active (opposite of what we're switching to)
                if (!isHorizontal) {
                    // Switching to vertical, so save current state to horizontal settings
                    HorizontalWindowX.Value = currentX;
                    HorizontalWindowY.Value = currentY;
                    HorizontalWindowWidth.Value = currentWidth;
                    HorizontalWindowHeight.Value = currentHeight;
                    Logger.WriteToChat($"MiniRemote: ApplyLayout - Saved horizontal state before switching: X={currentX}, Y={currentY}, W={currentWidth}, H={currentHeight}");
                } else {
                    // Switching to horizontal, so save current state to vertical settings
                    VerticalWindowX.Value = currentX;
                    VerticalWindowY.Value = currentY;
                    VerticalWindowWidth.Value = currentWidth;
                    VerticalWindowHeight.Value = currentHeight;
                    Logger.WriteToChat($"MiniRemote: ApplyLayout - Saved vertical state before switching: X={currentX}, Y={currentY}, W={currentWidth}, H={currentHeight}");
                }
                
                // Hide the current view
                Logger.WriteToChat("MiniRemote: ApplyLayout - Hiding current view");
                currentView.Hide();
                
                Logger.WriteToChat($"MiniRemote: ApplyLayout - View hidden. IsVisible={currentView.IsVisible}, view.Visible={currentView.view?.Visible}");

                // Switch to the appropriate view
                if (isHorizontal) {
                    Logger.WriteToChat("MiniRemote: ApplyLayout - Switching to horizontal view");
                    currentView = horizontalView;
                } else {
                    Logger.WriteToChat("MiniRemote: ApplyLayout - Switching to vertical view");
                    currentView = verticalView;
                }
                
                Logger.WriteToChat($"MiniRemote: ApplyLayout - View switched. New view state: IsVisible={currentView.IsVisible}, view.Visible={currentView.view?.Visible}");

                // Get the settings for the new layout
                int newX, newY, newWidth, newHeight;
                if (isHorizontal) {
                    newX = HorizontalWindowX.Value;
                    newY = HorizontalWindowY.Value;
                    newWidth = HorizontalWindowWidth.Value;
                    newHeight = HorizontalWindowHeight.Value;
                    Logger.WriteToChat($"MiniRemote: ApplyLayout - Using horizontal settings: {newWidth}x{newHeight} at ({newX}, {newY})");
                } else {
                    newX = VerticalWindowX.Value;
                    newY = VerticalWindowY.Value;
                    newWidth = VerticalWindowWidth.Value;
                    newHeight = VerticalWindowHeight.Value;
                    Logger.WriteToChat($"MiniRemote: ApplyLayout - Using vertical settings: {newWidth}x{newHeight} at ({newX}, {newY})");
                }

                // Restore window position for the new layout
                Logger.WriteToChat($"MiniRemote: ApplyLayout - Restoring window position to ({newX}, {newY}) size ({newWidth}, {newHeight})");
                currentView.view.Location = new Point(newX, newY);
                currentView.view.Width = newWidth;
                currentView.view.Height = newHeight;
                
                Logger.WriteToChat($"MiniRemote: ApplyLayout - Window position restored. Actual: ({currentView.view.Location.X}, {currentView.view.Location.Y}) size ({currentView.view.Width}, {currentView.view.Height})");
                
                // Show the view with new layout
                Logger.WriteToChat("MiniRemote: ApplyLayout - Showing view with new layout");
                currentView.Show();
                
                Logger.WriteToChat($"MiniRemote: ApplyLayout - View shown. Final state: IsVisible={currentView.IsVisible}, view.Visible={currentView.view?.Visible}");
                
                Logger.WriteToChat($"MiniRemote: Layout applied successfully - Size: {currentView.view.Width}x{currentView.view.Height}");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"MiniRemote: Failed to apply layout: {ex.Message}");
                Logger.LogException(ex);
            }
        }
        
        private void MigrateLegacySettings() {
            try {
                // Check if we need to migrate from legacy settings
                if (WindowWidth.Value != 75 || WindowHeight.Value != 400) {
                    Logger.WriteToChat($"{Name}: MIGRATION - Migrating legacy window settings to layout-specific settings");
                    
                    // If the legacy settings don't match defaults, they were customized
                    if (IsHorizontalLayout.Value) {
                        // Legacy settings were for horizontal layout
                        HorizontalWindowX.Value = WindowX.Value;
                        HorizontalWindowY.Value = WindowY.Value;
                        HorizontalWindowWidth.Value = WindowWidth.Value;
                        HorizontalWindowHeight.Value = WindowHeight.Value;
                        Logger.WriteToChat($"{Name}: MIGRATION - Migrated horizontal layout settings: {HorizontalWindowWidth.Value}x{HorizontalWindowHeight.Value} at ({HorizontalWindowX.Value}, {HorizontalWindowY.Value})");
                    } else {
                        // Legacy settings were for vertical layout
                        VerticalWindowX.Value = WindowX.Value;
                        VerticalWindowY.Value = WindowY.Value;
                        VerticalWindowWidth.Value = WindowWidth.Value;
                        VerticalWindowHeight.Value = WindowHeight.Value;
                        Logger.WriteToChat($"{Name}: MIGRATION - Migrated vertical layout settings: {VerticalWindowWidth.Value}x{VerticalWindowHeight.Value} at ({VerticalWindowX.Value}, {VerticalWindowY.Value})");
                    }
                    
                    // Reset legacy settings to defaults
                    WindowX.Value = 100;
                    WindowY.Value = 100;
                    WindowWidth.Value = 75;
                    WindowHeight.Value = 400;
                    Logger.WriteToChat($"{Name}: MIGRATION - Legacy settings reset to defaults");
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"{Name}: MIGRATION - Error during migration: {ex.Message}");
            }
        }
        #endregion
    }
} 