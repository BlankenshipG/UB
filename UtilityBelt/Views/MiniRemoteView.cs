using System;
using VirindiViewService.Controls;
using UtilityBelt.Lib;
using VirindiViewService;
using System.Collections.Generic;
using System.Drawing;
using UtilityBelt.Service.Lib.Settings;
using System.Linq;
using ObjectClass = Decal.Adapter.Wrappers.ObjectClass;
using Decal.Adapter.Wrappers;
using UtilityBelt.Lib.Expressions;

namespace UtilityBelt.Views {
    public class MiniRemoteView : BaseView {
        // Dictionary for button mappings (only portal gem buttons remain)
        private readonly Dictionary<string, string> buttons = new Dictionary<string, string>() {
            // Portal gem buttons are handled separately in SetupCustomButtons()
        };

        // Statistics display controls - Column 1: Pyreals/hr, XP/hr, Lum/hr
        private HudStaticText PyrealsText;
        private HudStaticText XPText;
        private HudStaticText LumText;
        private HudStaticText Lum5Text;
        
        // Statistics display controls - Column 2: Coins/hr, Converted Coins/hr, Session Time
        private HudStaticText CoinText;
        private HudStaticText ConvertedCoinsText;
        private HudStaticText SessionTimeText;
        private HudStaticText BankText;
        private HudStaticText BankLumText;
        private HudStaticText BankLKText;
        private HudStaticText BankMKText;
        private HudStaticText BankCoinText;
        private HudStaticText BankWEText;
        private System.Windows.Forms.Timer updateStatsTimer;

        // Lum history tracking for 5-minute rolling average (like StatusHUD)
        private List<(DateTime time, long lum)> lumHistory = new List<(DateTime, long)>();
        private const int RollingWindowMinutes = 5;

        public MiniRemoteView(UtilityBeltPlugin ub) : base(ub) {
            CreateFromXMLResource("UtilityBelt.Views.MiniRemoteView.xml");
        }

        public void Init() {
            try {
                Logger.WriteToChat("MiniRemote: Init() called - starting view initialization");
                
                if (view == null) {
                    Logger.WriteToChat("MiniRemote: ERROR - view is null!");
                    return;
                }

                try {
                    Logger.WriteToChat("MiniRemote: View exists, setting up properties");
                    
                    // Make window resizable and movable
                    view.UserResizeable = true;
                    view.Visible = false;
                    view.ShowInBar = false;

                    // Set initial size and position
                    view.Width = 660;
                    view.Height = 120;
                    view.Location = new Point(100, 100);

                    try {
                        view.Icon = GetIcon();
                        Logger.WriteToChat("MiniRemote: Icon set successfully");
                    }
                    catch (Exception ex) {
                        Logger.WriteToChat($"MiniRemote: Could not set icon: {ex.Message}");
                        // Use default icon from XML
                    }

                    Logger.WriteToChat("MiniRemote: About to call SetupToggleButtons()");
                    SetupToggleButtons();
                    
                    Logger.WriteToChat("MiniRemote: About to call SetupCustomButtons()");
                    SetupCustomButtons();
                    
                    Logger.WriteToChat("MiniRemote: About to call SetupStatistics()");
                    SetupStatistics();
                    
                    Logger.WriteToChat("MiniRemote: View initialized successfully");
                }
                catch (Exception ex) {
                    Logger.WriteToChat($"MiniRemote: Error initializing view: {ex.Message}");
                    Logger.LogException(ex);
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"MiniRemote: Error in Init(): {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void SetupToggleButtons() {
            foreach (var kv in buttons) {
                try {
                    var hudButton = (HudButton)view[kv.Key];
                    if (hudButton == null) {
                        continue;
                    }

                    var setting = GetSettingPropFromText(kv.Value);
                    if (setting == null) {
                        continue;
                    }

                    // Set initial button text
                    hudButton.Text = GetButtonText(kv.Key);

                    UpdateButton(kv);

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
                                //Logger.WriteToChat(capturedSetting.Setting.FullDisplayValue());
                            }
                        }
                        catch (Exception ex) { Logger.LogException(ex); }
                    };
                }
                catch (Exception ex) {
                    Logger.LogException(ex);
                }
            }
        }


        private void SetupStatistics() {
            try {
                // Initialize statistics text controls
                try { XPText = (HudStaticText)view["XPText"]; } catch { XPText = null; }
                try { LumText = (HudStaticText)view["LumText"]; } catch { LumText = null; }
                try { Lum5Text = (HudStaticText)view["Lum5Text"]; } catch { Lum5Text = null; }
                try { CoinText = (HudStaticText)view["CoinText"]; } catch { CoinText = null; }
                try { PyrealsText = (HudStaticText)view["PyrealsText"]; } catch { PyrealsText = null; }
                try { ConvertedCoinsText = (HudStaticText)view["ConvertedCoinsText"]; } catch { ConvertedCoinsText = null; }
                try { SessionTimeText = (HudStaticText)view["SessionTimeText"]; } catch { SessionTimeText = null; }
                
                // Initialize bank balance controls
                try { BankText = (HudStaticText)view["BankText"]; } catch { BankText = null; }
                try { BankLumText = (HudStaticText)view["BankLumText"]; } catch { BankLumText = null; }
                try { BankLKText = (HudStaticText)view["BankLKText"]; } catch { BankLKText = null; }
                try { BankMKText = (HudStaticText)view["BankMKText"]; } catch { BankMKText = null; }
                try { BankCoinText = (HudStaticText)view["BankCoinText"]; } catch { BankCoinText = null; }
                try { BankWEText = (HudStaticText)view["BankWEText"]; } catch { BankWEText = null; }

                // Check if StatusHUD is available
                if (UB.StatusHUD == null) {
                    Logger.WriteToChat("MiniRemote: StatusHUD not available - statistics will show basic values");
                    // Set fallback text for all statistics
                    SetFallbackStatistics();
                } else {
                    Logger.Debug("MiniRemote: StatusHUD available - full statistics enabled");
                }

                // Initialize and start the update timer for statistics
                updateStatsTimer = new System.Windows.Forms.Timer();
                updateStatsTimer.Interval = 1000; // Update every 1 second
                updateStatsTimer.Tick += UpdateStatsTimer_Tick;
                updateStatsTimer.Start();

                // Initial update
                UpdateStats();
                
                Logger.Debug("MiniRemote: Statistics setup completed");
            }
            catch (Exception ex) {
                Logger.LogException(ex);
                Logger.WriteToChat($"MiniRemote: Error setting up statistics: {ex.Message}");
            }
        }

        private void SetFallbackStatistics() {
            try {
                if (XPText != null) XPText.Text = "XP: StatusHUD Required";
                if (LumText != null) LumText.Text = "Lum: StatusHUD Required";
                if (Lum5Text != null) Lum5Text.Text = "Lum5: StatusHUD Required";
                if (CoinText != null) CoinText.Text = "Coins: StatusHUD Required";
                if (PyrealsText != null) PyrealsText.Text = "Pyr: StatusHUD Required";
                if (ConvertedCoinsText != null) ConvertedCoinsText.Text = "Conv: StatusHUD Required";
                if (SessionTimeText != null) SessionTimeText.Text = "Time: StatusHUD Required";
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void UpdateStatsTimer_Tick(object sender, EventArgs e) {
            UpdateStats();
        }

        private void UpdateStats() {
            try {
                // Get per-hour statistics from StatusHUD if available
                var elapsed = DateTime.Now - (UB.StatusHUD?.SessionStartTime ?? DateTime.Now);
                
                // Debug logging
                if (UB.StatusHUD != null) {
                    Logger.Debug($"StatusHUD available - HasSetBankBaseline: {UB.StatusHUD.HasSetBankBaseline}, Elapsed: {elapsed.TotalSeconds:F1}s");
                    Logger.Debug($"StatusHUD SessionStartTime: {UB.StatusHUD.SessionStartTime}, StartingXP: {UB.StatusHUD.StartingXP}");
                } else {
                    Logger.Debug("StatusHUD is null");
                }
                
                if (XPText != null) {
                    try {
                        if (UB.StatusHUD != null && UB.StatusHUD.HasSetBankBaseline && elapsed.TotalSeconds >= 1) {
                            var currentXP = UB.Core.CharacterFilter.TotalXP;
                            var xpGained = currentXP - UB.StatusHUD.StartingXP;
                            var xpPerHour = xpGained / elapsed.TotalHours;
                            XPText.Text = $"XP: {FormatPerHour(xpPerHour)}";
                            Logger.Debug($"XP per hour: {FormatPerHour(xpPerHour)} (gained: {xpGained}, elapsed: {elapsed.TotalSeconds:F1}s)");
                        } else {
                            var currentXP = UB.Core.CharacterFilter.TotalXP;
                            XPText.Text = $"XP: {currentXP:N0}";
                            Logger.Debug($"XP total: {currentXP:N0} (StatusHUD: {UB.StatusHUD != null}, HasBaseline: {UB.StatusHUD?.HasSetBankBaseline}, Elapsed: {elapsed.TotalSeconds:F1}s)");
                        }
                    }
                    catch (System.Runtime.InteropServices.COMException) {
                        // COM component not ready yet - skip this update
                        // This is expected during login/logout or when character data isn't loaded
                    }
                }
                if (LumText != null) {
                    if (UB.StatusHUD != null && UB.StatusHUD.HasSetBankBaseline && elapsed.TotalSeconds >= 1) {
                        long currentLum = 0;
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            currentLum = bankData.Luminance;
                            var lumGained = currentLum - UB.StatusHUD.BaselineBankLuminance;
                            var lumPerHour = lumGained / elapsed.TotalHours;
                            LumText.Text = $"L: {FormatPerHour(lumPerHour)}";
                            Logger.Debug($"Lum per hour: {FormatPerHour(lumPerHour)} (gained: {lumGained}, elapsed: {elapsed.TotalSeconds:F1}s)");
                            
                            // Update Lum5Text with rolling 5-minute average (like StatusHUD)
                            UpdateLumHistory(currentLum);
                            var rollingLumPerHour = GetRollingLumPerHour();
                            if (Lum5Text != null) {
                                if (rollingLumPerHour >= 0) {
                                    Lum5Text.Text = $"Lum5: {FormatPerHour(rollingLumPerHour)}";
                                } else {
                                    Lum5Text.Text = "Lum5: 0/h";
                                }
                            }
                        } else {
                            LumText.Text = $"L: 0";
                            Logger.Debug("Bank data unavailable for Lum");
                            if (Lum5Text != null) {
                                Lum5Text.Text = "Lum5: 0/h";
                            }
                        }
                    } else {
                        long currentLum = 0;
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            currentLum = bankData.Luminance;
                        }
                        LumText.Text = $"L: {currentLum:N0}";
                        Logger.Debug($"Lum total: {currentLum:N0}");
                        if (Lum5Text != null) {
                            Lum5Text.Text = "Lum5: 0/h";
                        }
                    }
                }
                if (CoinText != null) {
                    if (UB.StatusHUD != null && UB.StatusHUD.HasSetBankBaseline && elapsed.TotalSeconds >= 1) {
                        int currentCoins = 0;
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            currentCoins = bankData.EnlightenedCoins;
                            var coinsGained = currentCoins - UB.StatusHUD.BaselineBankEnlightenedCoins;
                            var coinsPerHour = coinsGained / elapsed.TotalHours;
                            CoinText.Text = $"C: {FormatPerHour(coinsPerHour)}";
                            Logger.Debug($"Coins per hour: {FormatPerHour(coinsPerHour)} (gained: {coinsGained}, elapsed: {elapsed.TotalSeconds:F1}s)");
                        } else {
                            CoinText.Text = $"C: 0";
                            Logger.Debug("Bank data unavailable for Coins");
                        }
                    } else {
                        int currentCoins = 0;
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            currentCoins = bankData.EnlightenedCoins;
                        }
                        CoinText.Text = $"C: {currentCoins:N0}";
                        Logger.Debug($"Coins total: {currentCoins:N0}");
                    }
                }
                
                // Session Time
                if (SessionTimeText != null) {
                    if (UB.StatusHUD != null && elapsed.TotalSeconds >= 1) {
                        var sessionTime = FormatElapsedTime(elapsed);
                        SessionTimeText.Text = $"Time: {sessionTime}";
                    } else {
                        SessionTimeText.Text = "Time: 0s";
                    }
                }
                
                // Converted Coins Per Hour
                if (ConvertedCoinsText != null) {
                    if (UB.StatusHUD != null && elapsed.TotalSeconds >= 1) {
                        var convertedCoins = UB.StatusHUD.GetConvertedCoins();
                        var convertedCoinsPerHour = convertedCoins / elapsed.TotalHours;
                        ConvertedCoinsText.Text = $"Conv: {FormatPerHour(convertedCoinsPerHour)}";
                    } else {
                        ConvertedCoinsText.Text = "Conv: 0/h";
                    }
                }
                
                // Pyreals Per Hour
                if (PyrealsText != null) {
                    if (UB.StatusHUD != null && UB.StatusHUD.HasSetBankBaseline && elapsed.TotalSeconds >= 1) {
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            var currentTotalPyreals = bankData.Pyreals + GetInventoryPyreals();
                            var pyrealsGained = currentTotalPyreals - UB.StatusHUD.BaselineTotalPyreals;
                            var pyrealsPerHour = pyrealsGained / elapsed.TotalHours;
                            PyrealsText.Text = $"Pyr: {FormatPerHour(pyrealsPerHour)}";
                        } else {
                            PyrealsText.Text = "Pyr: 0/h";
                        }
                    } else {
                        PyrealsText.Text = "Pyr: 0/h";
                    }
                }
                
                // Update Column 1: Pyreals/hr, XP/hr, Lum/hr
                if (PyrealsText != null) {
                    if (UB.StatusHUD != null && UB.StatusHUD.HasSetBankBaseline && elapsed.TotalSeconds >= 1) {
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            var currentTotalPyreals = bankData.Pyreals + GetInventoryPyreals();
                            var pyrealsGained = currentTotalPyreals - UB.StatusHUD.BaselineTotalPyreals;
                            var pyrealsPerHour = pyrealsGained / elapsed.TotalHours;
                            PyrealsText.Text = $"Pyr: {FormatPerHour(pyrealsPerHour)}";
                        } else {
                            PyrealsText.Text = "Pyr: 0/h";
                        }
                    } else {
                        PyrealsText.Text = "Pyr: 0/h";
                    }
                }
                
                if (XPText != null) {
                    try {
                        if (UB.StatusHUD != null && elapsed.TotalSeconds >= 1) {
                            var currentXP = UB.Core.CharacterFilter.TotalXP;
                            var xpGained = currentXP - UB.StatusHUD.StartingXP;
                            var xpPerHour = xpGained / elapsed.TotalHours;
                            XPText.Text = $"XP: {FormatPerHour(xpPerHour)}";
                        } else {
                            XPText.Text = "XP: 0/h";
                        }
                    }
                    catch (System.Runtime.InteropServices.COMException) {
                        // COM component not ready yet - skip this update
                        // This is expected during login/logout or when character data isn't loaded
                    }
                }
                
                if (LumText != null) {
                    if (UB.StatusHUD != null && UB.StatusHUD.HasSetBankBaseline && elapsed.TotalSeconds >= 1) {
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            var lumGained = bankData.Luminance - UB.StatusHUD.BaselineBankLuminance;
                            var lumPerHour = lumGained / elapsed.TotalHours;
                            LumText.Text = $"Lum: {FormatPerHour(lumPerHour)}";
                        } else {
                            LumText.Text = "Lum: 0/h";
                        }
                    } else {
                        LumText.Text = "Lum: 0/h";
                    }
                }
                
                // Update Column 2: Coins/hr, Converted Coins/hr, Session Time
                if (CoinText != null) {
                    if (UB.StatusHUD != null && UB.StatusHUD.HasSetBankBaseline && elapsed.TotalSeconds >= 1) {
                        if (UB.BankBalances != null) {
                            var bankData = UB.BankBalances.GetBankData();
                            var coinsGained = bankData.EnlightenedCoins - UB.StatusHUD.BaselineBankEnlightenedCoins;
                            var coinsPerHour = coinsGained / elapsed.TotalHours;
                            CoinText.Text = $"Coins: {FormatPerHour(coinsPerHour)}";
                        } else {
                            CoinText.Text = "Coins: 0/h";
                        }
                    } else {
                        CoinText.Text = "Coins: 0/h";
                    }
                }
                
                if (ConvertedCoinsText != null) {
                    if (UB.StatusHUD != null && elapsed.TotalSeconds >= 1) {
                        var convertedCoins = UB.StatusHUD.GetConvertedCoins();
                        var convertedCoinsPerHour = convertedCoins / elapsed.TotalHours;
                        ConvertedCoinsText.Text = $"Conv: {FormatPerHour(convertedCoinsPerHour)}";
                    } else {
                        ConvertedCoinsText.Text = "Conv: 0/h";
                    }
                }
                
                if (SessionTimeText != null) {
                    if (UB.StatusHUD != null && elapsed.TotalSeconds >= 1) {
                        var sessionTime = FormatElapsedTime(elapsed);
                        SessionTimeText.Text = $"Time: {sessionTime}";
                    } else {
                        SessionTimeText.Text = "Time: 0s";
                    }
                }
                
                // Update bank balance fields
                if (BankText != null) {
                    long bankPyreals = 0;
                    if (UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();
                        bankPyreals = bankData.Pyreals;
                    }
                    BankText.Text = $"P: {FormatNumber(bankPyreals)}";
                }
                if (BankLumText != null) {
                    long bankLum = 0;
                    if (UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();
                        bankLum = bankData.Luminance;
                    }
                    BankLumText.Text = $"Lum: {FormatNumber(bankLum)}";
                }
                if (BankLKText != null) {
                    int bankLK = 0;
                    if (UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();
                        bankLK = bankData.LegendaryKeys;
                    }
                    BankLKText.Text = $"LK: {FormatNumber(bankLK)}";
                }
                if (BankMKText != null) {
                    int bankMK = 0;
                    if (UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();
                        bankMK = bankData.MythicalKeys;
                    }
                    BankMKText.Text = $"MK: {FormatNumber(bankMK)}";
                }
                if (BankCoinText != null) {
                    int bankCoins = 0;
                    if (UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();
                        bankCoins = bankData.EnlightenedCoins;
                    }
                    BankCoinText.Text = $"EC: {FormatNumber(bankCoins)}";
                }
                if (BankWEText != null) {
                    int bankWE = 0;
                    if (UB.BankBalances != null) {
                        var bankData = UB.BankBalances.GetBankData();
                        bankWE = bankData.WeaklyEnlightenedCoins;
                    }
                    BankWEText.Text = $"WE: {FormatNumber(bankWE)}";
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void SetupCustomButtons() {
            try {
                Logger.WriteToChat("SetupCustomButtons: Starting setup of custom buttons");
                
                // Debug: List all available controls in the view
                try {
                    var allControls = new List<string>();
                    // Try to access some known controls to see what's available
                    var testControls = new[] { "StatusHUDResetButton", "PortalGemEFacButton", "PortalGemAMButton", "PortalGemTNButton" };
                    foreach (var controlName in testControls) {
                        try {
                            var control = view[controlName];
                            if (control != null) {
                                allControls.Add($"{controlName} (found)");
                            } else {
                                allControls.Add($"{controlName} (null)");
                            }
                        } catch (Exception ex) {
                            allControls.Add($"{controlName} (error: {ex.Message})");
                        }
                    }
                    Logger.WriteToChat($"SetupCustomButtons: Control availability test: {string.Join(", ", allControls)}");
                } catch (Exception ex) {
                    Logger.WriteToChat($"SetupCustomButtons: Could not test controls: {ex.Message}");
                }
                
                // StatusHUD Reset Button
                var statusHUDResetButton = (HudButton)view["StatusHUDResetButton"];
                if (statusHUDResetButton != null) {
                    Logger.WriteToChat("SetupCustomButtons: Found StatusHUDResetButton, setting up click handler");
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
                    Logger.WriteToChat("StatusHUD reset button handler attached");
                }
                else {
                    Logger.WriteToChat("SetupCustomButtons: StatusHUD reset button not found in view");
                }

                // Report Button
                var reportButton = (HudButton)view["ReportButton"];
                if (reportButton != null) {
                    Logger.WriteToChat("SetupCustomButtons: Found ReportButton, setting up click handler");
                    reportButton.Hit += (s, e) => {
                        try {
                            GenerateReport();
                        }
                        catch (Exception ex) {
                            Logger.WriteToChat($"Report generation failed: {ex.Message}");
                        }
                    };
                    Logger.WriteToChat("Report button handler attached");
                }
                else {
                    Logger.WriteToChat("SetupCustomButtons: Report button not found in view");
                }

                // Layout Toggle Button
                var layoutToggleButton = (HudButton)view["LayoutToggleButton"];
                if (layoutToggleButton != null) {
                    Logger.WriteToChat("SetupCustomButtons: Found LayoutToggleButton, setting up click handler");
                    layoutToggleButton.Hit += (s, e) => {
                        try {
                            if (UB.MiniRemote != null) {
                                UB.MiniRemote.ToggleLayout();
                            } else {
                                Logger.WriteToChat("MiniRemote tool not found");
                            }
                        }
                        catch (Exception ex) {
                            Logger.WriteToChat($"Layout toggle failed: {ex.Message}");
                        }
                    };
                    Logger.WriteToChat("Layout toggle button handler attached");
                }
                else {
                    Logger.WriteToChat("SetupCustomButtons: Layout toggle button not found in view");
                }
                
                Logger.WriteToChat("SetupCustomButtons: About to setup portal gem buttons");
                
                // Portal Gem Buttons
                SetupPortalGemButton(view, "PortalGemEFacButton", "Enlightened Facility Hub Portal Gem");
                SetupPortalGemButton(view, "PortalGemFacButton", "Facility Hub Portal Gem");
                SetupPortalGemButton(view, "PortalGemAMButton", "Abandoned Mines Portal Sending Gem");
                SetupPortalGemButton(view, "PortalGemTNButton", "Infinite Town Network Portal Gem");
                SetupPortalGemButton(view, "PortalGemVODButton", "Valley of Death Encampment Gem");
                SetupPortalGemButton(view, "PortalGemMPButton", "Marketplace Recall Gem");
                SetupPortalGemButton(view, "PortalGemPRButton", "Portal Recall Gem");
                SetupPortalGemButton(view, "PortalGem1PRButton", "Primary Portal Recall Gem");
                SetupPortalGemButton(view, "PortalGem2PRButton", "Secondary Portal Recall Gem");
                SetupPortalGemButton(view, "PortalGemLSRButton", "Lifestone Recall Portal Gem");
                SetupPortalGemButton(view, "PortalGemLSSButton", "Lifestone Sending Gem");
                SetupPortalGemButton(view, "PortalGemTLButton", "Thaelaryn Lassel Recall Gem");
                SetupPortalGemButton(view, "PortalGemWWButton", "Wicked Wares Gem");
                SetupPortalGemButton(view, "PortalGemTN2Button", "Town Network Sending Gem");
                SetupPortalGemButton(view, "PortalGemFVButton", "Frozen Valley Everlasting Portal Gem");
                SetupPortalGemButton(view, "PortalGemHoshButton", "Hoshino Tent Sending Gem");
                SetupPortalGemButton(view, "PortalGemGYButton", "Mhoire Castle Portal Sending Gem");
                SetupPortalGemButton(view, "PortalGemQBButton", "Penthouse Penthouse Recall Gem");
                
                Logger.WriteToChat("SetupCustomButtons: Portal gem buttons setup complete");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"SetupCustomButtons FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void UpdateButton(KeyValuePair<string, string> kv) {
            try {
                var hudButton = (HudButton)view[kv.Key];
                if (hudButton == null)
                    return;

                // Set overlay image based on enabled/disabled state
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

        private string GetButtonText(string buttonKey) {
            switch (buttonKey) {
                case "StatusHUDResetButton":
                    return "ResetXP";
                case "OpenSettingsButton":
                    return "Settings";
                default:
                    return buttonKey;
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

        public event EventHandler ViewVisibleChanged;

        public void Show() {
            if (view != null) {
                view.Visible = true;
                view.ShowInBar = true;
                ViewVisibleChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Hide() {
            if (view != null) {
                view.Visible = false;
                view.ShowInBar = false;
                ViewVisibleChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public bool IsVisible => view?.Visible ?? false;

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


        private string FormatPerHour(double value) {
            if (value < 0) return "0/h";
            if (value >= 1000000000000) {
                return (value / 1000000000000).ToString("N1") + "t/h";
            }
            else if (value >= 1000000000) {
                return (value / 1000000000).ToString("N1") + "b/h";
            }
            else if (value >= 1000000) {
                return (value / 1000000).ToString("N1") + "m/h";
            }
            else if (value >= 1000) {
                return (value / 1000).ToString("N1") + "k/h";
            }
            else {
                return value.ToString("N0") + "/h";
            }
        }

        private string FormatNumber(double value) {
            if (value < 0) return "0";
            if (value >= 1000000000000) {
                return (value / 1000000000000).ToString("N1") + "t";
            }
            else if (value >= 1000000000) {
                return (value / 1000000000).ToString("N1") + "b";
            }
            else if (value >= 1000000) {
                return (value / 1000000).ToString("N1") + "m";
            }
            else if (value >= 1000) {
                return (value / 1000).ToString("N1") + "k";
            }
            else {
                return value.ToString("N0");
            }
        }

        private string FormatElapsedTime(TimeSpan elapsed) {
            if (elapsed.TotalDays >= 1) {
                return $"{elapsed.Days}d {elapsed.Hours}h {elapsed.Minutes}m";
            }
            else if (elapsed.TotalHours >= 1) {
                return $"{elapsed.Hours}h {elapsed.Minutes}m";
            }
            else if (elapsed.TotalMinutes >= 1) {
                return $"{elapsed.Minutes}m {elapsed.Seconds}s";
            }
            else {
                return $"{elapsed.Seconds}s";
            }
        }

        private long GetInventoryPyreals() {
            long total = 0;
            try {
                var inv = new List<int>();
                UBHelper.InventoryManager.GetInventory(ref inv, UBHelper.InventoryManager.GetInventoryType.AllItems);
                foreach (int i in inv) {
                    UBHelper.Weenie w = new UBHelper.Weenie(i);
                    // Pyreal stack WCID is 273
                    if (w.WCID == 273)
                        total += w.StackCount;
                }
            } catch {}
            return total;
        }

        private void GenerateReport() {
            try {
                if (UB.StatusHUD == null || !UB.StatusHUD.HasSetBankBaseline) {
                    Logger.WriteToChat("No active session. Use /ub statushud reset to start tracking.");
                    return;
                }

                var elapsed = DateTime.Now - UB.StatusHUD.SessionStartTime;
                if (elapsed.TotalSeconds < 1) {
                    Logger.WriteToChat("Session too short to generate report.");
                    return;
                }

                // Calculate all per-hour stats
                long currentXP = 0;
                try {
                    currentXP = UB.Core.CharacterFilter.TotalXP;
                }
                catch (System.Runtime.InteropServices.COMException) {
                    Logger.WriteToChat("Cannot generate report - character data not available.");
                    return;
                }
                var xpGained = currentXP - UB.StatusHUD.StartingXP;
                var xpPerHour = xpGained / elapsed.TotalHours;

                var lumGained = 0L;
                var lumPerHour = 0.0;
                var coinsGained = 0;
                var coinsPerHour = 0.0;
                var pyrealsGained = 0L;
                var pyrealsPerHour = 0.0;
                var convertedCoins = 0.0;
                var convertedCoinsPerHour = 0.0;

                if (UB.BankBalances != null) {
                    var bankData = UB.BankBalances.GetBankData();
                    lumGained = bankData.Luminance - UB.StatusHUD.BaselineBankLuminance;
                    lumPerHour = lumGained / elapsed.TotalHours;
                    coinsGained = bankData.EnlightenedCoins - UB.StatusHUD.BaselineBankEnlightenedCoins;
                    coinsPerHour = coinsGained / elapsed.TotalHours;
                    
                    var currentTotalPyreals = bankData.Pyreals + GetInventoryPyreals();
                    pyrealsGained = currentTotalPyreals - UB.StatusHUD.BaselineTotalPyreals;
                    pyrealsPerHour = pyrealsGained / elapsed.TotalHours;
                }

                convertedCoins = UB.StatusHUD.GetConvertedCoins();
                convertedCoinsPerHour = convertedCoins / elapsed.TotalHours;

                var report = $"Session Report ({FormatElapsedTime(elapsed)}): XP: {FormatPerHour(xpPerHour)}, Lum: {FormatPerHour(lumPerHour)}, Coins: {FormatPerHour(coinsPerHour)}, Pyr: {FormatPerHour(pyrealsPerHour)}, Conv: {FormatPerHour(convertedCoinsPerHour)}";
                
                Logger.WriteToChat($"[VR] {report}");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Report generation failed: {ex.Message}");
            }
        }

        private long GetXPForLevel(int level) {
            // Simple XP calculation - you might want to use a more accurate formula
            return (long)(Math.Pow(level, 3) * 1000000);
        }

        private void CopyBankBalances() {
            try {
                if (UB.BankBalances != null) {
                    var bankData = UB.BankBalances.GetBankData();
                    var clipboardText = $"P: {FormatNumber(bankData.Pyreals)}, Lum: {FormatNumber(bankData.Luminance)}, LK: {FormatNumber(bankData.LegendaryKeys)}, MK: {FormatNumber(bankData.MythicalKeys)}, EC: {FormatNumber(bankData.EnlightenedCoins)}, WE: {FormatNumber(bankData.WeaklyEnlightenedCoins)}";
                    System.Windows.Forms.Clipboard.SetText(clipboardText);
                    Logger.WriteToChat("Bank balances copied to clipboard");
                } else {
                    Logger.WriteToChat("Bank data unavailable");
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Copy bank balances failed: {ex.Message}");
            }
        }

        private void CopyAllBalances() {
            try {
                var clipboardText = "";
                
                // Add bank balances
                if (UB.BankBalances != null) {
                    var bankData = UB.BankBalances.GetBankData();
                    clipboardText += $"Bank - P: {FormatNumber(bankData.Pyreals)}, Lum: {FormatNumber(bankData.Luminance)}, LK: {FormatNumber(bankData.LegendaryKeys)}, MK: {FormatNumber(bankData.MythicalKeys)}, EC: {FormatNumber(bankData.EnlightenedCoins)}, WE: {FormatNumber(bankData.WeaklyEnlightenedCoins)}";
                }
                
                // Add inventory pyreals
                var inventoryPyreals = GetInventoryPyreals();
                clipboardText += $"\nInventory - P: {FormatNumber(inventoryPyreals)}";
                
                // Add total pyreals
                if (UB.BankBalances != null) {
                    var bankData = UB.BankBalances.GetBankData();
                    var totalPyreals = bankData.Pyreals + inventoryPyreals;
                    clipboardText += $"\nTotal - P: {FormatNumber(totalPyreals)}";
                }
                
                System.Windows.Forms.Clipboard.SetText(clipboardText);
                Logger.WriteToChat("All balances copied to clipboard");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Copy all balances failed: {ex.Message}");
            }
        }

        private void SetupPortalGemButton(VirindiViewService.HudView view, string buttonName, string gemName) {
            try {
                //Logger.WriteToChat($"SetupPortalGemButton: Setting up {buttonName} for gem '{gemName}'");
                
                // Try to access the button - if it doesn't exist, this will throw an exception
                var button = (HudButton)view[buttonName];
                if (button != null) {
                    //Logger.WriteToChat($"SetupPortalGemButton: Found button {buttonName}, attaching click handler");
                    
                    button.Hit += (s, e) => {
                        try {
                            Logger.WriteToChat($"SetupPortalGemButton: Button {buttonName} clicked! Calling UsePortalGem('{gemName}')");
                            UsePortalGem(gemName);
                        }
                        catch (Exception ex) {
                            Logger.WriteToChat($"Portal gem use failed: {ex.Message}");
                            Logger.LogException(ex);
                        }
                    };
                    
                    //Logger.WriteToChat($"SetupPortalGemButton: Successfully attached click handler to {buttonName}");
                } else {
                    Logger.WriteToChat($"SetupPortalGemButton: Button {buttonName} is null after casting");
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"SetupPortalGemButton: Failed to setup portal gem button {buttonName}: {ex.Message}");
                // Don't log the full exception here to avoid spam, just the message
            }
        }

        private void UsePortalGem(string gemName) {
            try {
                Logger.Debug($"UsePortalGem: Looking for '{gemName}' in inventory");
                
                // Find the portal gem in inventory
                var gem = Util.FindObjectByName(gemName, Util.WOSearchFlags.Inventory, false, null);
                if (gem != null) {
                    Logger.WriteToChat($"Using {gemName} (ID: {gem.Id})");
                    UB.Core.Actions.UseItem(gem.Id, 0);
                } else {
                    Logger.WriteToChat($"Portal gem '{gemName}' not found in inventory");
                    Logger.Debug($"UsePortalGem: No item found matching '{gemName}'");
                    
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"Failed to use portal gem {gemName}: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        internal override ACImage GetIcon() {
            return GetIcon("UtilityBelt.Resources.icons.mini_remote.png");
        }
        public new void Dispose() {
            if (updateStatsTimer != null) {
                updateStatsTimer.Stop();
                updateStatsTimer.Dispose();
                updateStatsTimer = null;
            }
            base.Dispose();
        }

        private void UpdateLumHistory(long currentLum) {
            lumHistory.Add((DateTime.Now, currentLum));
            // Keep only the last RollingWindowMinutes worth osf data
            lumHistory.RemoveAll(item => DateTime.Now - item.time > TimeSpan.FromMinutes(RollingWindowMinutes));
        }

        private double GetRollingLumPerHour() {
            if (lumHistory.Count < 2) return 0;

            var oldest = lumHistory.First();
            var newest = lumHistory.Last();
            var lumGained = newest.lum - oldest.lum;
            var timeSpan = newest.time - oldest.time;
            var hours = timeSpan.TotalHours;
            
            if (hours <= 0) return 0; // Avoid division by zero
            
            return lumGained / hours;
        }

        public void SwitchToHorizontalLayout() {
            // This method is no longer used - we now use separate view instances
            // Keeping for compatibility but it does nothing
        }
        
        public void SwitchToVerticalLayout() {
            // This method is no longer used - we now use separate view instances
            // Keeping for compatibility but it does nothing
        }
    }
} 