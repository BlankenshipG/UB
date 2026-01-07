using System;
using System.Collections.Generic;
using System.Linq;
using VirindiViewService.Controls;
using UtilityBelt.Lib;
using UtilityBelt.Tools;

namespace UtilityBelt.Views {
    public class PackSorterView : BaseView {
        private HudCombo profileCombo;
        private HudButton sortButton;
        private HudButton reloadButton;
        private HudCheckBox autoCramCheck;
        private HudList packSlotsListControl;
        private HudList rulesListControl;
        private HudButton refreshPacksButton;
        private HudCombo ruleTypeCombo;
        private HudTextBox rulePatternInput;
        private HudButton addRuleButton;
        private HudButton removeRuleButton;
        private HudButton moveRuleUpButton;
        private HudButton moveRuleDownButton;
        private HudButton saveProfileButton;
        private HudStaticText statusText;

        private int selectedPackSlot = -1;
        private int selectedRuleIndex = -1;

        public PackSorterView(UtilityBeltPlugin ub) : base(ub) {
            try {
                Logger.Debug("PackSorterView: Creating from XML...");
                CreateFromXMLResource("UtilityBelt.Views.PackSorterView.xml");
                Logger.Debug("PackSorterView: XML loaded successfully");
            } catch (Exception ex) {
                Logger.Error($"PackSorterView: Failed to load XML: {ex.Message}");
                Logger.LogException(ex);
                throw;
            }
        }

        public void Init() {
            try {
                Logger.Debug("PackSorterView.Init() starting...");
                
                if (view == null) {
                    Logger.Error("PackSorterView.view is null!");
                    return;
                }

                view.UserResizeable = true;
                view.Visible = false;
                view.ShowInBar = false;

                Logger.Debug("Getting controls from XML...");
                // Get controls from XML - use safe access with try-catch to avoid KeyNotFoundException
                try {
                    profileCombo = view["ProfileCombo"] as HudCombo;
                } catch { profileCombo = null; }
                
                try {
                    sortButton = view["SortButton"] as HudButton;
                } catch { sortButton = null; }
                
                try {
                    reloadButton = view["ReloadButton"] as HudButton;
                } catch { reloadButton = null; }
                
                try {
                    autoCramCheck = view["AutoCramCheck"] as HudCheckBox;
                } catch { autoCramCheck = null; }
                
                try {
                    packSlotsListControl = view["PackSlotsList"] as HudList;
                } catch { packSlotsListControl = null; }
                
                try {
                    rulesListControl = view["RulesList"] as HudList;
                } catch { rulesListControl = null; }
                
                try {
                    refreshPacksButton = view["RefreshPacksButton"] as HudButton;
                } catch { refreshPacksButton = null; }
                
                try {
                    ruleTypeCombo = view["RuleTypeCombo"] as HudCombo;
                } catch { ruleTypeCombo = null; }
                
                try {
                    rulePatternInput = view["RulePatternInput"] as HudTextBox;
                } catch { rulePatternInput = null; }
                
                try {
                    addRuleButton = view["AddRuleButton"] as HudButton;
                } catch { addRuleButton = null; }
                
                try {
                    removeRuleButton = view["RemoveRuleButton"] as HudButton;
                } catch { removeRuleButton = null; }
                
                try {
                    moveRuleUpButton = view["MoveRuleUpButton"] as HudButton;
                } catch { moveRuleUpButton = null; }
                
                try {
                    moveRuleDownButton = view["MoveRuleDownButton"] as HudButton;
                } catch { moveRuleDownButton = null; }
                
                try {
                    saveProfileButton = view["SaveProfileButton"] as HudButton;
                } catch { saveProfileButton = null; }
                
                try {
                    statusText = view["StatusText"] as HudStaticText;
                } catch { statusText = null; }
                
                // Log missing controls
                if (profileCombo == null) Logger.Debug("ProfileCombo not found in XML");
                if (sortButton == null) Logger.Debug("SortButton not found in XML");
                if (reloadButton == null) Logger.Debug("ReloadButton not found in XML");
                if (autoCramCheck == null) Logger.Debug("AutoCramCheck not found in XML");
                if (packSlotsListControl == null) Logger.Debug("PackSlotsList not found in XML");
                if (rulesListControl == null) Logger.Debug("RulesList not found in XML");
                if (refreshPacksButton == null) Logger.Debug("RefreshPacksButton not found in XML");
                if (ruleTypeCombo == null) Logger.Debug("RuleTypeCombo not found in XML");
                if (rulePatternInput == null) Logger.Debug("RulePatternInput not found in XML");
                if (addRuleButton == null) Logger.Debug("AddRuleButton not found in XML");
                if (removeRuleButton == null) Logger.Debug("RemoveRuleButton not found in XML");
                if (moveRuleUpButton == null) Logger.Debug("MoveRuleUpButton not found in XML");
                if (moveRuleDownButton == null) Logger.Debug("MoveRuleDownButton not found in XML");
                if (saveProfileButton == null) Logger.Debug("SaveProfileButton not found in XML");
                if (statusText == null) Logger.Debug("StatusText not found in XML");

                // Initialize controls
                InitializeControls();

                // Hook up events
                if (sortButton != null) sortButton.Hit += SortButton_Hit;
                if (reloadButton != null) reloadButton.Hit += ReloadButton_Hit;
                if (autoCramCheck != null) autoCramCheck.Change += AutoCramCheck_Change;
                if (packSlotsListControl != null) packSlotsListControl.Click += PackSlotsList_Click;
                if (rulesListControl != null) rulesListControl.Click += RulesList_Click;
                if (refreshPacksButton != null) refreshPacksButton.Hit += RefreshPacksButton_Hit;
                if (addRuleButton != null) addRuleButton.Hit += AddRuleButton_Hit;
                if (removeRuleButton != null) removeRuleButton.Hit += RemoveRuleButton_Hit;
                if (moveRuleUpButton != null) moveRuleUpButton.Hit += MoveRuleUpButton_Hit;
                if (moveRuleDownButton != null) moveRuleDownButton.Hit += MoveRuleDownButton_Hit;
                if (saveProfileButton != null) saveProfileButton.Hit += SaveProfileButton_Hit;

                Logger.Debug("Initializing data...");
                RefreshProfileList();
                RefreshPacksList();
                RefreshView();

                Logger.Debug("PackSorterView.Init() complete");
            } catch (Exception ex) {
                Logger.Error($"PackSorterView.Init() failed: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private void InitializeControls() {
            // Populate rule type combo
            if (ruleTypeCombo != null) {
                ruleTypeCombo.Clear();
                ruleTypeCombo.AddItem("NameContains", 0);
                ruleTypeCombo.AddItem("NameEquals", 1);
                ruleTypeCombo.AddItem("NameRegex", 2);
                ruleTypeCombo.AddItem("ObjectClass", 3);
                ruleTypeCombo.AddItem("VTankRule", 4);
                ruleTypeCombo.Current = 0;
            }

            // Initialize AutoCram checkbox
            if (autoCramCheck != null) {
                autoCramCheck.Checked = UB.PackSorter.AutoCramAfterSort.Value;
            }
        }

        private void RefreshPacksList() {
            if (packSlotsListControl == null) return;

            packSlotsListControl.ClearRows();

            var packs = UB.PackSorter.GetDetectedPacks();
            var profile = UB.PackSorter.GetCurrentProfile();

            foreach (var pack in packs) {
                var row = packSlotsListControl.AddRow();
                ((HudStaticText)row[0]).Text = $"Slot {pack.SlotIndex}";
                ((HudStaticText)row[1]).Text = pack.PackName;
                
                // Count rules for this slot
                int ruleCount = 0;
                if (profile != null && profile.PackSlots.ContainsKey(pack.SlotIndex)) {
                    ruleCount = profile.PackSlots[pack.SlotIndex].Rules.Count;
                }
                ((HudStaticText)row[2]).Text = ruleCount.ToString();
            }
        }

        private void RefreshProfileList() {
            if (profileCombo == null) {
                Logger.Debug("ProfileCombo is null, skipping refresh");
                return;
            }
            
            try {
                profileCombo.Clear();
                profileCombo.AddItem(UB.PackSorter.ActiveProfile.Value, 0);
                profileCombo.Current = 0;
            } catch (Exception ex) {
                Logger.Error($"RefreshProfileList error: {ex.Message}");
            }
        }

        private void RefreshView() {
            RefreshPacksList();

            // Clear rules list if no pack slot selected
            if (selectedPackSlot < 0 && rulesListControl != null) {
                rulesListControl.ClearRows();
            } else {
                RefreshRulesList();
            }
        }

        private void RefreshRulesList() {
            rulesListControl.ClearRows();

            var profile = UB.PackSorter.GetCurrentProfile();
            if (profile == null || !profile.PackSlots.ContainsKey(selectedPackSlot)) return;

            var rules = profile.PackSlots[selectedPackSlot].Rules;
            for (int i = 0; i < rules.Count; i++) {
                var rule = rules[i];
                var row = rulesListControl.AddRow();
                ((HudStaticText)row[0]).Text = (i + 1).ToString();
                ((HudStaticText)row[1]).Text = rule.MatchType.ToString();
                ((HudStaticText)row[2]).Text = rule.Pattern;
            }
        }

        #region Event Handlers
        private void SortButton_Hit(object sender, EventArgs e) {
            try {
                UB.Core.Actions.InvokeChatParser("/ub packsort");
                statusText.Text = "Sorting...";
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void ReloadButton_Hit(object sender, EventArgs e) {
            try {
                UB.PackSorter.LoadProfile(UB.PackSorter.ActiveProfile.Value);
                RefreshView();
                statusText.Text = "Profile reloaded";
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void AutoCramCheck_Change(object sender, EventArgs e) {
            try {
                UB.PackSorter.AutoCramAfterSort.Value = autoCramCheck.Checked;
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void PackSlotsList_Click(object sender, int row, int col) {
            try {
                if (row < 0 || row >= packSlotsListControl.RowCount) return;

                var packs = UB.PackSorter.GetDetectedPacks();
                if (row >= packs.Count) return;

                selectedPackSlot = packs[row].SlotIndex;
                RefreshRulesList();
                
                if (statusText != null) {
                    statusText.Text = $"Selected: {packs[row].PackName}";
                }
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void RulesList_Click(object sender, int row, int col) {
            try {
                selectedRuleIndex = row;
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void RefreshPacksButton_Hit(object sender, EventArgs e) {
            try {
                // Re-detect packs
                UB.Core.Actions.InvokeChatParser("/ub packsort show");
                RefreshPacksList();
                if (statusText != null) {
                    statusText.Text = "Packs refreshed";
                }
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void AddRuleButton_Hit(object sender, EventArgs e) {
            try {
                if (selectedPackSlot < 0) {
                    if (statusText != null) statusText.Text = "Select a pack slot first";
                    return;
                }

                if (rulePatternInput == null || string.IsNullOrWhiteSpace(rulePatternInput.Text)) {
                    if (statusText != null) statusText.Text = "Enter a pattern";
                    return;
                }

                var profile = UB.PackSorter.GetCurrentProfile();
                if (profile == null) return;

                // Create pack slot config if it doesn't exist
                if (!profile.PackSlots.ContainsKey(selectedPackSlot)) {
                    var packs = UB.PackSorter.GetDetectedPacks();
                    var pack = packs.FirstOrDefault(p => p.SlotIndex == selectedPackSlot);
                    string packName = pack != null ? pack.PackName : $"Pack {selectedPackSlot}";
                    
                    profile.PackSlots[selectedPackSlot] = new PackSlotConfig {
                        Name = packName,
                        Rules = new List<PackSortRule>()
                    };
                }

                var ruleType = (RuleMatchType)ruleTypeCombo.Current;
                var rule = new PackSortRule {
                    MatchType = ruleType,
                    Pattern = rulePatternInput.Text
                };

                profile.PackSlots[selectedPackSlot].Rules.Add(rule);
                RefreshRulesList();
                RefreshPacksList(); // Update rule counts
                rulePatternInput.Text = "";
                if (statusText != null) statusText.Text = "Rule added";
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void RemoveRuleButton_Hit(object sender, EventArgs e) {
            try {
                if (selectedPackSlot < 0 || selectedRuleIndex < 0) return;

                var profile = UB.PackSorter.GetCurrentProfile();
                if (profile == null || !profile.PackSlots.ContainsKey(selectedPackSlot)) return;

                var rules = profile.PackSlots[selectedPackSlot].Rules;
                if (selectedRuleIndex >= rules.Count) return;

                rules.RemoveAt(selectedRuleIndex);
                selectedRuleIndex = -1;
                RefreshRulesList();
                statusText.Text = "Rule removed";
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void MoveRuleUpButton_Hit(object sender, EventArgs e) {
            try {
                if (selectedPackSlot < 0 || selectedRuleIndex <= 0) return;

                var profile = UB.PackSorter.GetCurrentProfile();
                if (profile == null || !profile.PackSlots.ContainsKey(selectedPackSlot)) return;

                var rules = profile.PackSlots[selectedPackSlot].Rules;
                if (selectedRuleIndex >= rules.Count) return;

                var rule = rules[selectedRuleIndex];
                rules.RemoveAt(selectedRuleIndex);
                rules.Insert(selectedRuleIndex - 1, rule);
                selectedRuleIndex--;
                RefreshRulesList();
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void MoveRuleDownButton_Hit(object sender, EventArgs e) {
            try {
                if (selectedPackSlot < 0 || selectedRuleIndex < 0) return;

                var profile = UB.PackSorter.GetCurrentProfile();
                if (profile == null || !profile.PackSlots.ContainsKey(selectedPackSlot)) return;

                var rules = profile.PackSlots[selectedPackSlot].Rules;
                if (selectedRuleIndex >= rules.Count - 1) return;

                var rule = rules[selectedRuleIndex];
                rules.RemoveAt(selectedRuleIndex);
                rules.Insert(selectedRuleIndex + 1, rule);
                selectedRuleIndex++;
                RefreshRulesList();
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void SaveProfileButton_Hit(object sender, EventArgs e) {
            try {
                var profile = UB.PackSorter.GetCurrentProfile();
                if (profile == null) return;

                UB.PackSorter.SaveProfile(profile);
                statusText.Text = "Profile saved";
            } catch (Exception ex) {
                Logger.LogException(ex);
            }
        }
        #endregion

        protected override void Dispose(bool disposing) {
            if (disposing) {
                try {
                    if (sortButton != null) sortButton.Hit -= SortButton_Hit;
                    if (reloadButton != null) reloadButton.Hit -= ReloadButton_Hit;
                    if (autoCramCheck != null) autoCramCheck.Change -= AutoCramCheck_Change;
                    if (packSlotsListControl != null) packSlotsListControl.Click -= PackSlotsList_Click;
                    if (rulesListControl != null) rulesListControl.Click -= RulesList_Click;
                    if (refreshPacksButton != null) refreshPacksButton.Hit -= RefreshPacksButton_Hit;
                    if (addRuleButton != null) addRuleButton.Hit -= AddRuleButton_Hit;
                    if (removeRuleButton != null) removeRuleButton.Hit -= RemoveRuleButton_Hit;
                    if (moveRuleUpButton != null) moveRuleUpButton.Hit -= MoveRuleUpButton_Hit;
                    if (moveRuleDownButton != null) moveRuleDownButton.Hit -= MoveRuleDownButton_Hit;
                    if (saveProfileButton != null) saveProfileButton.Hit -= SaveProfileButton_Hit;
                } catch (Exception ex) {
                    Logger.LogException(ex);
                }
            }
            base.Dispose(disposing);
        }
    }
}

