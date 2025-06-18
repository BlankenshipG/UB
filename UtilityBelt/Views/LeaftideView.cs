using System;
using VirindiViewService.Controls;
using UtilityBelt.Lib;
using VirindiViewService;

namespace UtilityBelt.Views {
    public class LeaftideView : BaseView {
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
                catch {
                    Logger.Debug("Using default icon from XML");
                }

                Logger.Debug("LeaftideView.Init() completed successfully - ShowInBar = false");
            }
            catch (Exception ex) {
                Logger.Debug($"LeaftideView.Init() FAILED: {ex.Message}");
                Logger.LogException(ex);
            }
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