using System;
using System.Drawing;
using UtilityBelt.Lib;
using UBLoader.Lib.Settings;
using AcClient;
using ImGuiNET;

namespace UtilityBelt.Tools {
    [Name("Qualities")]
    [Summary("Weenie Qualities panel")]
    [FullDescription(@"TODO: Write this.")]
    public class Qualities : ToolBase {
        private UBService.Hud hud;
        #region Commands
        #region /ub qualities
        [Summary("Open Weenie Qualities panel")]
        [Usage("/ub qualities")]
        [CommandPattern("qualities", @"^$", false)]
        public unsafe void DoQualities(string _, System.Text.RegularExpressions.Match _2) {
            // EnablePanel();
            var ItemList = (*CObjectMaint.s_pcInstance)->weenie_object_table.a0.GetIDList();
            WriteToChat($"first weenie {ItemList.Count} your id {*CPhysicsPart.player_iid:X8}");
            WriteToChat($"your weenie: {*CObjectMaint.GetWeenieObject(*CPhysicsPart.player_iid)}");
        }
        #endregion
        #endregion
        #region Initialization
        public Qualities(UtilityBeltPlugin ub, string name) : base(ub, name) { }
        public override void Init() {
            base.Init();
        }
        #endregion
        #region Overall Enable/Disable
        public unsafe void EnablePanel() {
            Hud_Show();
        }
        public void DisablePanel() {
            Hud_Hide();
        }
        #endregion
        #region Hud Show/Hide
        internal void Hud_Show() {
            Hud_Hide();



            hud = UBService.HudManager.CreateHud("Weenie Qualities");
            hud.ShowInBar = false;
            hud.Render += Hud_Render;
            hud.WindowSettings |= ImGuiWindowFlags.AlwaysAutoResize;
            hud.WindowSettings |= ImGuiWindowFlags.NoResize;
        }
        public void Hud_Hide() {
            if (hud != null) {
                hud.Render -= Hud_Render;
                hud.Dispose();
                hud = null;
            }
        }
        #endregion
        #region Hud Events
        private unsafe void Hud_Render(object sender, EventArgs e) {
            //ImGui.Combo()
            //    if (ImGui.Button("Reset", new Vector2(100, 20))) {
            //        ResetMeter();
            //    }
            //    ImGui.SameLine();
            //    if (ImGui.Button("/say", new Vector2(50, 20))) {
            //        AC1Legacy.PStringBase<char> text = Gloat();
            //        CM_Communication.Event_Talk(&text);
            //    }
        }

        #endregion
        #region IDisposable Support
        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    DisablePanel();
                }
                disposedValue = true;
            }
        }
        #endregion

    }


}

