using System;
using UtilityBelt.Lib;
using UBLoader.Lib.Settings;
using AcClient;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;
using System.Windows;
using ImGuiNET;

namespace UtilityBelt.Tools {
    [Name("XPMeter")]
    [Summary("Provides an XP Meter overlay that works past 275")]
    [FullDescription(@"TODO: Write this. This is still under development.")]
    public class XPMeter : ToolBase {

        /// <summary>
        /// "current" totals
        /// </summary>
        public Int64 lastXP = 0;
        public Int64 lastLUM = 0;

        /// <summary>
        /// amount accumulated since `start_time`
        /// </summary>
        public Int64 accum_XP = 0;
        public Int64 accum_LUM = 0;

        /// <summary>
        /// client timestamp of last reset
        /// </summary>
        public Double start_time = 0;

        public bool hasLuminance = false;

        /// <summary>
        ///  XP/hr
        /// </summary>
        public Double XP() => (accum_XP / RunTime()) * 3600;

        /// <summary>
        ///  LUM/hr
        /// </summary>
        public Double LUM() => (accum_LUM / RunTime()) * 3600;

        /// <summary>
        ///  # of seconds since reset
        /// </summary>
        public unsafe Double RunTime() => *Timer.cur_time - start_time;

        private UBService.Hud hud;

        private const short WM_MOUSEMOVE = 0x0200;
        private const short WM_LBUTTONDOWN = 0x0201;
        private const short WM_LBUTTONUP = 0x0202;

        #region Config
        [Summary("Enabled")]
        public Setting<bool> Enabled = new Setting<bool>(true);

        //todo- detach Enabled from hud visibility
        //[Summary("Wether the hud is visible or not.")]
        //public readonly CharacterState<bool> Visible = new CharacterState<bool>(true);

        private void XPMeter_Enabled_Changed(object sender, SettingChangedEventArgs e) {
            if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                return;
            TryEnable();
        }
        #endregion // Config

        #region Expressions

        #region xpreset[]
        [ExpressionMethod("xpreset")]
        [ExpressionReturn(typeof(double), "Returns 1.")]
        [Summary("Resets the XP Meter")]
        [Example("xpreset[]", "1")]
        public object resetxp() {
            ResetMeter();
            return (double)1;
        }
        #endregion //resetxp[]

        #region xpduration[]
        [ExpressionMethod("xpduration")]
        [ExpressionReturn(typeof(double), "Number of seconds the xp meter has been running.")]
        [Summary("Returns the number of seconds the xp meter has been running.")]
        [Example("xpduration[]", "420.69")]
        public unsafe object xpduration() => *Timer.cur_time - start_time;
        #endregion //xpduration[]

        #region xptotal[]
        [ExpressionMethod("xptotal")]
        [ExpressionReturn(typeof(double), "Total XP accumulated")]
        [Summary("Returns the total XP accumulated since last reset.")]
        [Example("xptotal[]", "42")]
        public unsafe object xptotal() => (double)accum_XP;
        #endregion //xptotal[]

        #region lumtotal[]
        [ExpressionMethod("lumtotal")]
        [ExpressionReturn(typeof(double), "Total LUM accumulated")]
        [Summary("Returns the total LUM accumulated since last reset.")]
        [Example("lumtotal[]", "212")]
        public unsafe object lumtotal() => (double)accum_LUM;
        #endregion //lumtotal[]

        #region xpavg[]
        [ExpressionMethod("xpavg")]
        [ExpressionReturn(typeof(double), "Average XP/hr")]
        [Summary("Returns the average XP/hr, since the last reset.")]
        [Example("xpavg[]", "234567890")]
        public unsafe object xpavg() => XP();
        #endregion //xpavg[]

        #region lumavg[]
        [ExpressionMethod("lumavg")]
        [ExpressionReturn(typeof(double), "Average LUM/hr")]
        [Summary("Returns the average LUM/hr, since the last reset.")]
        [Example("lumavg[]", "420")]
        public unsafe object lumavg() => LUM();
        #endregion //lumavg[]

        #endregion //Expressions

        public XPMeter(UtilityBeltPlugin ub, string name) : base(ub, name) { }

        #region Common Interface
        private unsafe void ResetMeter() {
            Logger.WriteToChat($"Resetting XP Meter after {*Timer.cur_time - start_time:n0} seconds, {accum_XP:n0} XP, and {accum_LUM:n0} LUM");
            accum_XP = 0;
            accum_LUM = 0;
            start_time = *Timer.cur_time;
        }
        #endregion

        #region Initialization
        public override void Init() {
            base.Init();
            Enabled.Changed += XPMeter_Enabled_Changed;
            if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
            else
                TryEnable();
        }
        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
            TryEnable();
        }
        private void TryEnable() {
            if (Enabled) EnableMeter();
            else ClearHud();
        }
        #endregion

        #region overall enable/disable
        public unsafe void EnableMeter() {
            CreateHud();
            ClientObjMaintSystem__Handle_Qualities__PrivateUpdateInt64_hook.Setup(new ClientObjMaintSystem__Handle_Qualities__PrivateUpdateInt64_def(ClientObjMaintSystem__Handle_Qualities__PrivateUpdateInt64));
            if ((*CPhysicsObj.player_object)! != null && (*CPhysicsObj.player_object)->weenie_obj != null && (*CPhysicsObj.player_object)->weenie_obj->m_pQualities != null) {
                CBaseQualities* playerQualities = &(*CPhysicsObj.player_object)->weenie_obj->m_pQualities->a0.a1;
                lastXP = playerQualities->Get(STypeInt64.AVAILABLE_EXPERIENCE);
                lastLUM = playerQualities->Get(STypeInt64.AVAILABLE_LUMINANCE);
                hasLuminance = playerQualities->Get(STypeInt64.MAXIMUM_LUMINANCE) != 0 && playerQualities->Get(STypeInt.LEVEL) >= 200;
            }
            else {
                LogError($"Error accessing player qualities");
            }
            accum_XP = 0;
            accum_LUM = 0;
            start_time = *Timer.cur_time;

        }
        public void DisableMeter() {
            ClientObjMaintSystem__Handle_Qualities__PrivateUpdateInt64_hook.Remove();
            ClearHud();
        }
        #endregion

        #region HOOK ClientObjMaintSystem::Handle_Qualities__PrivateUpdateInt64(ClientObjMaintSystem* This, char wts, UInt32 stype, Int64 val);
        internal Hook ClientObjMaintSystem__Handle_Qualities__PrivateUpdateInt64_hook = new AcClient.Hook(0x00559C40, 0x006AF9DB);
        // .text:00559C40 ; public: unsigned long __thiscall ClientObjMaintSystem::Handle_Qualities__PrivateUpdateInt64(unsigned char,unsigned long,__int64)
        // .text:006AF9DB                 call    ?Handle_Qualities__PrivateUpdateInt64@ClientObjMaintSystem@@QAEKEK_J@Z ; ClientObjMaintSystem::Handle_Qualities__PrivateUpdateInt64(uchar,ulong,__int64)
        [UnmanagedFunctionPointer(CallingConvention.ThisCall)] internal unsafe delegate UInt32 ClientObjMaintSystem__Handle_Qualities__PrivateUpdateInt64_def(ClientObjMaintSystem* This, char wts, UInt32 stype, Int64 val);
        private unsafe UInt32 ClientObjMaintSystem__Handle_Qualities__PrivateUpdateInt64(ClientObjMaintSystem* This, char wts, UInt32 stype, Int64 val) {
            switch (stype) {
                case 2:
                    if (val - lastXP > 0) accum_XP += val - lastXP;
                    lastXP = val;
                    break;
                case 6:
                    if (val - lastLUM > 0) accum_LUM += val - lastLUM;
                    lastLUM = val;
                    break;
            }
            return This->Handle_Qualities__PrivateUpdateInt64(wts, stype, val);
        }
        #endregion

        internal void CreateHud() {
            ClearHud();
            hud = UBService.HudManager.CreateHud("XP Meter");
            hud.ShowInBar = false;
            hud.ShouldHide += Hud_ShouldHide;
            hud.Render += Hud_Render;
            hud.PreRender += Hud_PreRender;

            hud.WindowSettings |= ImGuiWindowFlags.AlwaysAutoResize;
            hud.WindowSettings |= ImGuiWindowFlags.NoResize;
            hud.WindowSettings |= ImGuiWindowFlags.NoScrollbar;
        }
        public void ClearHud() {
            if (hud != null) {
                hud.ShouldHide -= Hud_ShouldHide;
                hud.Render -= Hud_Render;
                hud.PreRender -= Hud_PreRender;
                hud.Dispose();
                hud = null;
            }
        }

        private string hudText = "";
        private bool showButtons = false;
        private float currentHeight = 0;
        private void Hud_PreRender(object sender, EventArgs e) {
            try {
                if (hasLuminance)
                    hudText = $"Gained {Util.formatExperience(accum_XP):n0} XP and {Util.formatExperience(accum_LUM):n0} LUM over {Util.formatDuration(RunTime()):n0}, for {Util.formatExperience(XP()):n0} XP/hr and {Util.formatExperience(LUM()):n0} LUM/hr";
                else
                    hudText = $"Gained {accum_XP:n0} XP over {RunTime():n0} seconds, for {XP():n0} XP/hr";

                showButtons = ImGui.GetIO().KeyShift > 0;

                if (showButtons && currentHeight < 32) {
                    currentHeight += 0.3f;
                }
                else if (currentHeight > 0) {
                    currentHeight -= 0.3f;
                }

                hud.Title = hudText;
                var size = new Vector2(-1, 20 + currentHeight);
                ImGui.SetNextWindowCollapsed(currentHeight == 0, ImGuiCond.Always);
                ImGui.SetNextWindowSize(size, ImGuiCond.Always);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private unsafe void Hud_Render(object sender, EventArgs e) {
            try {
                // since we are after the title, we add a little padding to the body to get the window
                // to auto resize correctly... kinda hacky
                var paddedText = $"{hudText} +++";
                var size = new Vector2(100, 20);
                if (ImGui.Button("Reset", size)) {
                    ResetMeter();
                }
                ImGui.Text(paddedText);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Hud_ShouldHide(object sender, EventArgs e) {
            WriteToChat("XP Meter closed. It can be re-opened in the UtilityBelt Settings, under XPMeter, or with the command:  /ub opt set XPMeter.Enabled true");
            Enabled.Value = false;
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    DisableMeter();
                    Enabled.Changed -= XPMeter_Enabled_Changed;
                    UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
                }
                disposedValue = true;
            }
        }
    }
}
