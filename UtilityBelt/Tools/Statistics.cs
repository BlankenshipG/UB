using Decal.Adapter;
using Decal.Interop.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Dungeon;
using UBLoader.Lib.Settings;
using VirindiViewService;

namespace UtilityBelt.Tools {
    [Name("Statistics")]
    [Summary("todo")]
    [FullDescription(@"todo")]
    unsafe public class Statistics : ToolBase {


        #region Config
        [Summary("Enabled")]
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        [Summary("Statistics HUD Position X")]
        public readonly CharacterState<int> HudX = new CharacterState<int>(415);

        [Summary("Statistics HUD Position Y")]
        public readonly CharacterState<int> HudY = new CharacterState<int>(5);

        [Summary("Display HUD")]
        public readonly Setting<bool> ShowLabel = new Setting<bool>(true);

        [Summary("Show the average experience in the HUD")]
        public readonly Setting<bool> ShowXp = new Setting<bool>(true);

        [Summary("Show the average luminance in the HUD")]
        public readonly Setting<bool> ShowLum = new Setting<bool>(true);

        [Summary("Sample period #1 in minutes")]
        public readonly Setting<float> SamplePeriod1 = new Setting<float>(5.0f);

        [Summary("Sample period #2 in minutes")]
        public readonly Setting<float> SamplePeriod2 = new Setting<float>(60.0f);

        [Summary("Sample period #3 in minutes")]
        public readonly Setting<float> SamplePeriod3 = new Setting<float>(0.0f);

        [Summary("Sample rate in ms")]
        public readonly Setting<int> SampleRate = new Setting<int>(2000);


        //Todo: interval / sample rate
        //Todo: possibly split into different labels
        #endregion

        #region Expressions
        //Todo: add expressions
        //#region getgameyear[]
        //[ExpressionMethod("getgameyear")]
        //[ExpressionReturn(typeof(double), "Returns the current ingame year. Years have 360 days.")]
        //[Summary("Gets the current ingame year")]
        //[Example("getgameyear[]", "Returns the current ingame year, ie 249")]
        //public object Getgameyear() {
        //    return GameYear;
        //}
        //#endregion //getgameyear[]

        #endregion //Expressions

        //private DxTexture daynightIcon = null;
        //private DxTexture pointerIcon;
        private string fontFace;
        private int fontWeight;
        private UBHud hud;
        private int LabelFontSize = 10;

        private TimerClass drawTimer;

        public Statistics(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        //Todo: rethink this for other types of statistics that might be of interest
        public interface IStatistic {
            //public string Display();
            //public void PollSample();
        }

        public class AccumulatorStatistic : IStatistic {
            private long[] samples;
            private long samplesTaken = 0;
            private int sampleRate;
            private float samplePeriod;

            //private int SampleSlots { get { return Math.Floor((60.0 * samplePeriod) / sampleRate); } }


            public double Average() {
                if (samplesTaken < 10)  //todo: decide on constants
                    return 0;
                

                //if(samplesTaken < SampleSlots)
                return 1;
            }

            string Display() {
                throw new NotImplementedException();
            }

            void PollSample() {
                throw new NotImplementedException();
            }
        }


        public override void Init() {
            base.Init();
            try {
                fontFace = UB.LandscapeMapView.view.MainControl.Theme.GetVal<string>("DefaultTextFontFace");
                fontWeight = UB.LandscapeMapView.view.MainControl.Theme.GetVal<int>("ViewTextFontWeight");

                Enabled.Changed += Statistics_PropertyChanged;
                ShowLabel.Changed += Statistics_PropertyChanged; //todo?

                if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                    UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
                else
                    TryEnable();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void TryEnable() {
            if (Enabled) {
                CreateHud();
                if (drawTimer == null) {
                    drawTimer = new TimerClass();
                    drawTimer.Timeout += DrawTimer_Timeout;
                    drawTimer.Start(1000 * 5); // 0.2 fps max
                }
                hud.Render();
            }
            else {
                if (drawTimer != null)
                    drawTimer.Stop();
                ClearHud();
                drawTimer = null;
            }
        }

        #region Event Handlers
        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
            TryEnable();
        }

        private void Statistics_PropertyChanged(object sender, SettingChangedEventArgs e) {
            if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                return;

            switch (e.PropertyName) {
                case "Enabled":
                    TryEnable();
                    break;
                case "ShowLabel":
                    hud?.Resize(ShowLabel ? 150 : 32, 32);
                    hud?.Render();
                    break;
            }
        }

        private void DrawTimer_Timeout(Decal.Interop.Input.Timer Source) {
            hud.Render();
        }

        private void Hud_OnMove(object sender, EventArgs e) {
            HudX.Value = hud.X;
            HudY.Value = hud.Y;
        }

        private void Hud_OnClose(object sender, EventArgs e) {
            Enabled.Value = false;
        }

        private void Hud_OnReMake(object sender, EventArgs e) {
            //CreateTextures();
        }
        #endregion // Event Handlers

        #region Hud Rendering
        internal void CreateHud() {
            try {
                //CreateTextures();

                if (hud == null) {
                    hud = UB.Huds.CreateHud(HudX, HudY, ShowLabel ? 150 : 32, 32);
                    hud.OnRender += Hud_OnRender;
                    hud.OnMove += Hud_OnMove;
                    hud.OnClose += Hud_OnClose;
                    hud.OnReMake += Hud_OnReMake;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        //private void CreateTextures() {
        //    if (daynightIcon != null)
        //        daynightIcon.Dispose();

        //    daynightIcon = TextureCache.TextureFromBitmapResource("UtilityBelt.Resources.icons.daynight.png");

        //    if (pointerIcon != null)
        //        pointerIcon.Dispose();

        //    pointerIcon = TextureCache.TextureFromBitmapResource("UtilityBelt.Resources.icons.arrow.png");
        //}

        public void ClearHud() {
            if (hud == null)
                return;
            hud.OnRender -= Hud_OnRender;
            hud.OnMove -= Hud_OnMove;
            hud.OnClose -= Hud_OnClose;
            hud.OnReMake -= Hud_OnReMake;
            hud.Dispose();
            hud = null;
        }


        private void Hud_OnRender(object sender, EventArgs e) {
            if (!Enabled || hud == null || hud.Texture == null || hud.Texture.IsDisposed)
                return;

            try {
                hud.Texture.BeginRender();
                hud.Texture.Clear();
                hud.Texture.Fill(new Rectangle(0, 0, hud.Texture.Width, hud.Texture.Height), Color.FromArgb(0, 0, 0, 0));

                //var rot = ((((GameHour + 4) * HourLength) % (HourLength * 16)) + (GameMinute * MinuteLength)) / (HourLength * 16) * 360f;

                //hud.Texture.DrawTextureRotated(daynightIcon, new Rectangle(0, 0, daynightIcon.Width, daynightIcon.Height), new Point(16, 16), Color.White.ToArgb(), (float)((360 - rot) * Math.PI / 180));

                //var arrowSize = 8;
                //hud.Texture.DrawTextureRotated(pointerIcon, new Rectangle(0, 0, 32, arrowSize), new Point(16, arrowSize / 2), Color.White.ToArgb(), (float)(180 * Math.PI / 180));

                if (ShowLabel) {
                    string text = "";
                    //int minutesLeft = 0;
                    //if (IsDay) {
                    //    minutesLeft = TicksUntilNight / 60;
                    //    text = $"{minutesLeft:N0}m until night";
                    //}
                    //else {
                    //    minutesLeft = TicksUntilDay / 60;
                    //    text = $"{minutesLeft:N0}m until day";
                    //}

                    Color labelColor = Color.White;
                    //if (minutesLeft <= 1)
                    //    labelColor = Color.Red;
                    //else if (minutesLeft <= 3)
                    //    labelColor = Color.DarkOrange;
                    //else if (minutesLeft <= 5)
                    //    labelColor = Color.Orange;
                    text = "Statistics go here...";
                    hud.Texture.BeginText(fontFace, LabelFontSize, 200, false);
                    hud.DrawShadowText(text, 34, 8, hud.Width - 32, hud.Height - 32, labelColor, Color.Black);
                    hud.Texture.EndText();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
            finally {
                hud.Texture.EndRender();
            }
        }
        #endregion

        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
            Enabled.Changed -= Statistics_PropertyChanged;
            ShowLabel.Changed -= Statistics_PropertyChanged;
            if (drawTimer != null) drawTimer.Stop();
            if (hud != null) {
                hud.OnRender -= Hud_OnRender;
                hud.OnMove -= Hud_OnMove;
                hud.OnClose -= Hud_OnClose;
                hud.Dispose();
            }
            //if (daynightIcon != null) daynightIcon.Dispose();
            //if (pointerIcon != null) pointerIcon.Dispose();
        }
    }
}
