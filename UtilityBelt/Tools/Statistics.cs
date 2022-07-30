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
using System.Collections.ObjectModel;
using UtilityBelt.Lib.GameEvents;

namespace UtilityBelt.Tools {
    [Name("Statistics")]
    [Summary("todo")]
    [FullDescription(@"todo")]
    unsafe public class Statistics : ToolBase {
        private int HUD_WIDTH = 450;
        private int HUD_HEIGHT = 432;
        private const int HUD_REFRESH_RATE = 1000 * 5;
        private const int SAMPLE_RATE = 1500;   //Should be slower than radar update if that's what I'm using
        private const float AVERAGING_PERIOD = 1000 * 60 * 60;

        #region Config
        [Summary("Enabled")]
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        [Summary("Statistics HUD Position X")]
        public readonly CharacterState<int> HudX = new CharacterState<int>(415);

        [Summary("Statistics HUD Position Y")]
        public readonly CharacterState<int> HudY = new CharacterState<int>(5);

        [Summary("Display HUD")]
        public readonly Setting<bool> ShowHUD = new Setting<bool>(true);

        [Summary("Show the average experience in the HUD")]
        public readonly Setting<bool> ShowXp = new Setting<bool>(true);

        [Summary("Show the average luminance in the HUD")]
        public readonly Setting<bool> ShowLum = new Setting<bool>(true);

        //[Summary("Sample rate in ms")]
        //public readonly Setting<int> SampleRate = new Setting<int>(2000);

        [Summary("Sample period #1 in minutes (1-720)")]
        public readonly Setting<float> SamplePeriod1 = new Setting<float>(5.0f);

        [Summary("Sample period #2 in minutes (1-720)")]
        public readonly Setting<float> SamplePeriod2 = new Setting<float>(60.0f);

        [Summary("Defined aliases")]
        public readonly GameEvent<ObservableCollection<UBGameEvent>> GameEventHandlers = new GameEvent<ObservableCollection<UBGameEvent>>(new ObservableCollection<UBGameEvent>());
        #endregion // Config


        //[Summary("Sample period #3 in minutes (1-720)")]
        //public readonly Setting<float> SamplePeriod3 = new Setting<float>(0.0f);


        //Todo: interval / sample rate
        //Todo: possibly split into different labels
#endregion

        #region Commands
        [Summary("Dumps information from the currently collected statistics.")]
        [Usage("/ub stats")]
        //[Example("/ub autosalvage", "Adds all matching items to your salvage window")]
        [CommandPattern("stats", @"")]
        public void DoAutoSalvage(string command, Match args) {
            //Start(!string.IsNullOrEmpty(args.Groups["Force"].Value));
            Logger.WriteToChat($"Samples taken every {SAMPLE_RATE} ms.\r\n" +
                $"Period averaged over {AVERAGING_PERIOD} ms." +
                $"There are {trackedStats.Count} stats being tracked:");

            foreach (var stat in trackedStats) {
                Logger.WriteToChat($"Samples: {stat.SamplesTaken} - Slots: {stat.SampleSlots} - {stat.HourlyAverage():0,000} / hour");
            }
        }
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

        private List<RollingStatisticCollection> trackedStats;
        private DateTime lastUpdate = DateTime.Now;
        //private DxTexture daynightIcon = null;
        //private DxTexture pointerIcon;
        private string fontFace;
        private int fontWeight;
        private UBHud hud;
        private int LabelFontSize = 10;

        private TimerClass drawTimer;

        public Statistics(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        #region Statistics Code
        //Todo: rethink this for other types of statistics that might be of interest
        private interface IStatisticCollection {
            public void Init();
            public void Dispose();
            public void Update();
            public string Display();
        }

        protected abstract class RollingStatisticCollection : IStatisticCollection {
            const int MIN_SAMPLES = 10;     //Min samples taken before a non-zero average
            const int MIN_SLOTS = 2;

            //Todo: ask about using time lapse of radar/render frame vs DateTime
            //private DateTime lastUpdate = DateTime.Now;

            //Poll interval
            protected int sampleRate;
            //Period in minutes
            protected float samplePeriod;
            //Number of samples @ rate per period
            public int SampleSlots => (int)(60.0 * 1000 * samplePeriod / sampleRate);
            //Holds samples, loops around
            protected long[] samples;
            //Used to keep track of the next sample slot
            public long SamplesTaken { get; set; } = 0;
            //Index/Previous in the samples
            protected long Index => SamplesTaken % SampleSlots;
            protected long LastIndex => (SampleSlots - 1 + SamplesTaken) % SampleSlots;
            protected long NextIndex => (1 + SamplesTaken) % SampleSlots;

            public RollingStatisticCollection(int sampleRate, float samplePeriod) {
                this.sampleRate = sampleRate;
                this.samplePeriod = samplePeriod;
                Init();
            }

            public float HourlyAverage() {
                if (samples.Length < MIN_SLOTS || SamplesTaken < MIN_SAMPLES)  //todo: decide on constants / disabling the statistic
                    return 0;

                //long xpChange = SamplesTaken >= SampleSlots ? samples[Index] - samples[NextIndex] : samples[Index] - samples[0];
                //long msLapsed = SamplesTaken >= SampleSlots ? SAMPLE_RATE * SampleSlots : SAMPLE_RATE * SamplesTaken;
                //Logger.WriteToChat($"{Index} set to {samples[Index]} @ {SamplesTaken} for change of {xpChange} over {msLapsed}ms");
                //Logger.WriteToChat($"{(msLapsed / AVERAGING_PERIOD)}%  - {xpChange / (msLapsed / AVERAGING_PERIOD):n} xp/hr");

                //Adjust for whether a full cycle has been completed.  Todo: maybe split this up later
                long xpChange = SamplesTaken >= SampleSlots ? samples[Index] - samples[NextIndex] : samples[Index] - samples[0];
                long msLapsed = SamplesTaken >= SampleSlots ? SAMPLE_RATE * SampleSlots : SAMPLE_RATE * SamplesTaken;
                //Logger.WriteToChat($"{Index} set to {samples[Index]} @ {SamplesTaken} for change of {xpChange} over {msLapsed}ms");
                //Logger.WriteToChat($"{(msLapsed / AVERAGING_PERIOD)}%  - {xpChange / (msLapsed / AVERAGING_PERIOD):n} xp/hr");

                return xpChange / (msLapsed / AVERAGING_PERIOD);
            }

            public void Init() {
                samples = new long[SampleSlots];
            }

            public void Dispose() { }

            public abstract void TakeSample();
            public abstract string Display();

            public void Update() {
                TakeSample();
            }
        }

        private class ExperienceStatistics : RollingStatisticCollection {
            public ExperienceStatistics(int sampleRate, float samplePeriod) : base(sampleRate, samplePeriod) { }

            public override string Display() {
                //return $"Rate={sampleRate} Period={samplePeriod} {Index}/{SampleSlots} samples, {SamplesTaken} total\r\nCurrent={samples[Index]} Last={samples[LastIndex]}\r\nAverage={HourlyAverage()}\r\n";
                return $"XP/Hr ({(int)this.samplePeriod}m) : {HourlyAverage()} xp/h\r\n";
            }

            public override void TakeSample() {
                samples[Index] = CoreManager.Current.CharacterFilter.TotalXP;

                //long xpChange = SamplesTaken >= SampleSlots ? samples[Index] - samples[NextIndex] : samples[Index] - samples[0];
                //long msLapsed = SamplesTaken >= SampleSlots ? SAMPLE_RATE * SampleSlots : SAMPLE_RATE * SamplesTaken;
                //Logger.WriteToChat($"{Index} set to {samples[Index]} @ {SamplesTaken} for change of {xpChange} over {msLapsed}ms");
                //Logger.WriteToChat($"{(msLapsed / AVERAGING_PERIOD)}%  - {xpChange / (msLapsed / AVERAGING_PERIOD):n} xp/hr");
                SamplesTaken++;
            }
        }
        #endregion

        public override void Init() {
            base.Init();
            try {
                fontFace = UB.LandscapeMapView.view.MainControl.Theme.GetVal<string>("DefaultTextFontFace");
                fontWeight = UB.LandscapeMapView.view.MainControl.Theme.GetVal<int>("ViewTextFontWeight");

                UBHelper.Core.RadarUpdate += UpdateStatistics;  //Todo: decide if it makes sense to check for enabled in radar or add/remove event on enable toggle
                //UB.Core.RenderFrame += UpdateStatisticsRenderFrame; 

                Enabled.Changed += Statistics_PropertyChanged;
                ShowHUD.Changed += Statistics_PropertyChanged;
                SamplePeriod1.Changed += Statistics_PropertyChanged;
                SamplePeriod2.Changed += Statistics_PropertyChanged;
                //SamplePeriod3.Changed += Statistics_PropertyChanged;
                //SampleRate.Changed += Statistics_PropertyChanged;

                trackedStats = new List<IStatisticCollection>();

                if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                    UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
                else
                    TryEnable();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void UpdateStatisticsRenderFrame(object sender, EventArgs e) {
            UpdateStatistics(0);
        }

        private void UpdateStatistics(double uptime) {
            //Logger.WriteToChat($"{Enabled} - {trackedStats.Count} - {(lastUpdate - DateTime.Now).TotalMilliseconds}");
            if (!Enabled)
                return;

            //if ((DateTime.Now - lastUpdate).TotalMilliseconds < this.SampleRate.Value)
            if ((DateTime.Now - lastUpdate).TotalMilliseconds < SAMPLE_RATE)
                return;

            lastUpdate = DateTime.Now;

            foreach (var stat in trackedStats)
                stat.TakeSample();
        }

        private void SetupTrackedStatistics() {
            trackedStats = new List<RollingStatisticCollection>();
            if (SamplePeriod1.Value > 0)
                trackedStats.Add(new ExperienceStatistics(SAMPLE_RATE, SamplePeriod1.Value));
            if (SamplePeriod2.Value > 0)
                trackedStats.Add(new ExperienceStatistics(SAMPLE_RATE, SamplePeriod2.Value));
            //    if (SamplePeriod3.Value > 0)
            //        trackedStats.Add(new ExperienceStatistics(SAMPLE_RATE, SamplePeriod3.Value));
        }

        private void TryEnable() {
            if (Enabled) {
                //Enabled tracks stats but doesn't require a HUD to be displayed
                SetupTrackedStatistics();

                //Only show HUD if enabled and HUD toggled
                if (ShowHUD) {
                    CreateHud();
                    if (drawTimer == null) {
                        drawTimer = new TimerClass();
                        drawTimer.Timeout += DrawTimer_Timeout;
                        drawTimer.Start(HUD_REFRESH_RATE); // 0.2 fps max
                    }
                    hud.Render();

                    return;
                }
            }
            trackedStats = null;

            if (drawTimer != null)
                drawTimer.Stop();
            ClearHud();
            drawTimer = null;
        }

        #region Event Handlers
        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
            TryEnable();
        }

        private void Statistics_PropertyChanged(object sender, SettingChangedEventArgs e) {
            if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                return;

            //Clamp values?

            TryEnable();
            //switch (e.PropertyName) {
            //    case "Enabled":
            //        TryEnable();
            //        break;
            //    case "ShowLabel":
            //        hud?.Resize(ShowHUD ? HUD_WIDTH : HUD_HEIGHT, HUD_HEIGHT);
            //        hud?.Render();
            //        break;
            //}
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
                    //hud = UB.Huds.CreateHud(HudX, HudY, ShowHUD ? HUD_WIDTH : HUD_HEIGHT, HUD_HEIGHT);
                    hud = UB.Huds.CreateHud(HudX, HudY, HUD_WIDTH, HUD_HEIGHT);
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
            if (!Enabled || hud == null || !ShowHUD)
                //|| hud.Texture == null || hud.Texture.IsDisposed)
                return;

            try {
                hud.Texture.BeginRender();
                hud.Texture.Clear();
                hud.Texture.Fill(new Rectangle(0, 0, hud.Texture.Width, hud.Texture.Height), Color.FromArgb(0, 0, 0, 0));

                //var rot = ((((GameHour + 4) * HourLength) % (HourLength * 16)) + (GameMinute * MinuteLength)) / (HourLength * 16) * 360f;

                //hud.Texture.DrawTextureRotated(daynightIcon, new Rectangle(0, 0, daynightIcon.Width, daynightIcon.Height), new Point(16, 16), Color.White.ToArgb(), (float)((360 - rot) * Math.PI / 180));

                //var arrowSize = 8;
                //hud.Texture.DrawTextureRotated(pointerIcon, new Rectangle(0, 0, 32, arrowSize), new Point(16, arrowSize / 2), Color.White.ToArgb(), (float)(180 * Math.PI / 180));

                //if (ShowHUD) {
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

                foreach (var stat in trackedStats) {
                    text += stat.Display();
                }
                hud.Texture.BeginText(fontFace, LabelFontSize, 200, false);
                //hud.DrawShadowText(text, 34, 8, hud.Width - 32, hud.Height - 32, labelColor, Color.Black);
                hud.DrawShadowText(text, 34, 8, 500, 500, labelColor, Color.Black);
                hud.Texture.EndText();
                //}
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
            ShowHUD.Changed -= Statistics_PropertyChanged;

            UBHelper.Core.RadarUpdate -= UpdateStatistics;
            SamplePeriod1.Changed -= Statistics_PropertyChanged;
            SamplePeriod2.Changed -= Statistics_PropertyChanged;
            //SamplePeriod3.Changed -= Statistics_PropertyChanged;
            //SampleRate.Changed -= Statistics_PropertyChanged;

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
