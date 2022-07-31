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
using System.Text;
using Antlr4.Runtime.Misc;
using UtilityBelt.Lib.Expressions;
using System.Linq;
using static UtilityBelt.Tools.HudHost;

namespace UtilityBelt.Tools {
    [Name("HudHost")]
    [Summary("todo")]
    [FullDescription(@"todo")]
    unsafe public class HudHost : ToolBase {
        #region Locals / Constants
        private const int MIN_HUD_WIDTH = 50;               //Min dimensions to keep Hud.Resize in expected range and allow moving a HUD without components on it
        private const int MIN_HUD_HEIGHT = 50;
        private const int HUD_REFRESH_RATE = 1000 * 5;      //Rate HUD calls Render
        private const float WEIGHT_TO_EM_RATIO = 16 * 0.75f; //Conversion to px with * 16 and a constant ratio I fudged
        private static int MIN_REFRESH_RATE = 100;          //Used to gate re-rendering requested from components.  Min of .2 fps?
        private DateTime lastRender = DateTime.MinValue;
        private bool loggingOff = false;
        private string fontFace;
        private int fontWeight;
        private Font font;
        private int LabelFontSize = 10;

        private UBHud hud;
        private TimerClass drawTimer;
        #endregion

        #region Config
        [Summary("Enabled")]
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        [Summary("HudHost HUD Position X")]
        public readonly CharacterState<int> HudX = new CharacterState<int>(415);

        [Summary("HudHost HUD Position Y")]
        public readonly CharacterState<int> HudY = new CharacterState<int>(5);

        [Summary("Persistent HudComponents?")]
        public readonly HudComponent<ObservableCollection<IHudComponent>> HudComponents = new HudComponent<ObservableCollection<IHudComponent>>(new ObservableCollection<IHudComponent>());
        #endregion // Config

        #region Commands
        const string CommandPattern = $@"^(?<command>add|clear|list|hide|show|toggle)(?<args>.+)?$";  //Should match HudHostCommand enum
        static string HostCommands = String.Join("|", Enum.GetNames(typeof(HudHostCommand)).OrderBy(x => x).ToArray()).ToLower();
        static string ComponentTypes = String.Join("|", Enum.GetNames(typeof(HudComponentType)).OrderBy(x => x).ToArray()).ToLower();
        static string AddComponentPattern = $@"(?<component>{ComponentTypes})(\s+(?<args>.+))?";

        [Summary("Manages HUD components.")]
        [Usage($"/ub hud <{CommandPattern}> [args]")]
        //[Example("/ub autosalvage", "Adds all matching items to your salvage window")]
        [CommandPattern("hud", CommandPattern)]
        public void HandleHudHostCommand(string command, Match args) {
            if (!args.Groups["command"].Value.EnumTryParse<HudHostCommand>(out var cmd)) {
                Logger.Debug("Error occured parsing command type for the HudHost.  CommandPattern should match the HudHostCommand enum.");
                Logger.WriteToChat($"Available /ub hud commands are: {HostCommands}");
                return;
            }

            var argsText = args.Groups["args"].Value.Trim();
            bool noArgs = String.IsNullOrEmpty(argsText);

            IEnumerable<IHudComponent> filterMatches;
            switch (cmd) {
                case HudHostCommand.Add:
                    if (noArgs) {
                        Logger.WriteToChat($"Specify type of HUD component to add:\n/ub hud add {ComponentTypes} [parameters]");
                        return;
                    }
                    //Use args of add command to make a component
                    AddHudComponent(args.Groups["args"].Value);
                    break;

                case HudHostCommand.List:
                    if (HudComponents.Value.Count == 0) {
                        Logger.WriteToChat("There are currently no HUD components.");
                        return;
                    }

                    Logger.WriteToChat($"Components matching{(String.IsNullOrEmpty(argsText) ? "" : " " + argsText)}:");
                    //Todo: decide how to filter?  Name?
                    foreach (var comp in HudComponents.Value.Where(x => x.Name is null || x.Name.Contains(argsText))) {
                        Logger.WriteToChat($"{comp.Name}");
                    }
                    break;

                case HudHostCommand.Clear:
                    if (noArgs) {
                        Logger.WriteToChat($"Specify component to clear: /ub hud clear [name? index?].");
                        return;
                    }

                    if (argsText == "*" || argsText.ToLower() == "all") {     //todo: support something that may conflict with clearing by name/index?
                        Logger.WriteToChat($"Clearing {HudComponents.Value.Count} HUD components.");

                        foreach (var comp in HudComponents.Value)
                            comp.Dispose();

                        HudComponents.Value.Clear();
                        return;
                    }

                    //Todo: Clear with matching name? Could simplify clearing all by setting text to "" as done below
                    foreach (var comp in HudComponents.Value.Where(x => x.Name is null || x.Name.Contains(argsText))) {
                        Logger.WriteToChat($"Removing {comp.Name}...");
                        comp.Dispose();
                        HudComponents.Value.Remove(comp);
                    }
                    break;

                case HudHostCommand.Hide:
                    if (noArgs) {
                        Logger.WriteToChat($"Specify component to hide: /ub hud hide [name? index?].");
                        return;
                    }

                    if (argsText == "*" || argsText.ToLower() == "all")      //todo: support something that may conflict with clearing by name/index?
                        argsText = "";

                    filterMatches = HudComponents.Value.Where(x => x.Name is null || x.Name.Contains(argsText));

                    Logger.WriteToChat($"Hiding {filterMatches.Count()} HUD components.");

                    foreach (var comp in filterMatches) {
                        comp.Visible = !comp.Visible;
                        Logger.WriteToChat($"{comp.Name} now {(comp.Visible ? "visible" : "invisible")}");
                    }
                    break;

                case HudHostCommand.Show:
                    if (noArgs) {
                        Logger.WriteToChat($"Specify component to show: /ub hud toggle [name? index?].");
                        return;
                    }

                    if (argsText == "*" || argsText.ToLower() == "all")      //todo: support something that may conflict with clearing by name/index?
                        argsText = "";

                    filterMatches = HudComponents.Value.Where(x => x.Name is null || x.Name.Contains(argsText));

                    Logger.WriteToChat($"Toggling visibility of {filterMatches.Count()} HUD components.");

                    foreach (var comp in filterMatches) {
                        comp.Visible = !comp.Visible;
                        Logger.WriteToChat($"{comp.Name} now {(comp.Visible ? "visible" : "invisible")}");
                    }
                    break;

                case HudHostCommand.Toggle:
                    if (noArgs) {
                        Logger.WriteToChat($"Specify component to toggle visibility of: /ub hud toggle [name? index?].");
                        return;
                    }

                    if (argsText == "*" || argsText.ToLower() == "all")      //todo: support something that may conflict with clearing by name/index?
                        argsText = "";

                    filterMatches = HudComponents.Value.Where(x => x.Name is null || x.Name.Contains(argsText));

                    Logger.WriteToChat($"Toggling visibility of {filterMatches.Count()} HUD components.");

                    foreach (var comp in filterMatches) {
                        comp.Visible = !comp.Visible;
                        Logger.WriteToChat($"{comp.Name} now {(comp.Visible ? "visible" : "invisible")}");
                    }
                    break;
            }
            Render();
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

        public HudHost(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        #region Enums / Factory
        //Enums used in regex and parsing commands
        enum HudHostCommand {
            List,
            Add,
            Clear,
            Toggle,
            Hide,
            Show,
        }
        public enum HudComponentType {
            Ex,
            Expression = Ex,
        }

        public class HudComponentFactory {
            public static bool TryParseFromString(string argsWithType, out IHudComponent component, bool silent = false) {
                component = null;
                var match = Regex.Match(argsWithType, AddComponentPattern);

                //Logger.WriteToChat($"PARSING: {argsWithType}");
                //Logger.WriteToChat($"MATCH {match.Success}: {match.Groups["component"].Value} - {match.Groups["args"].Value}");

                if (!match.Groups["component"].Value.EnumTryParse<HudComponentType>(out var componentType)) {
                    if (!silent)
                        Logger.WriteToChat($"Invalid type of HUD component:\n/ub hud add <{ComponentTypes}> [args]");
                    return false;
                }

                //Logger.WriteToChat($"TYPE: {componentType}");

                return TryParseFromString(componentType, match.Groups["args"].Value, out component);
            }

            public static bool TryParseFromString(HudComponentType componentType, string args, out IHudComponent component, bool silent = false) {
                component = null;

                switch (componentType) {
                    case HudComponentType.Expression or HudComponentType.Ex:
                        component = new ExpressionHudComponent();
                        break;
                }

                if (component.TryInitFromString(args, out string error)) {
                    if (!silent)
                        Logger.WriteToChat($"Created {componentType} from: {args}");
                    return true;
                }

                if (!silent)
                    Logger.WriteToChat(error);

                return false;
            }
        }
        #endregion

        #region HudHost Classes

        public abstract class IHudComponent {
            public virtual string Name { get; set; } = "<unnamed>";    //Todo: Make this immutable?  Names used for querying components
            public virtual void Init() { }
            public virtual void Dispose() { }
            //public void Update();
            public abstract string Display();
            public bool Visible { get; set; } = true;   //Todo: decide is changes in things like visibility should call Render on their own

            //Todo: really don't love this, but not sure of a less clumsy way of checking if a string works to make a component without an instance?
            public virtual bool TryInitFromString(string args, out string error) {
                error = "";
                return true;
            }
        }

        public class ExpressionHudComponent : IHudComponent {
            const string ArgsPattern = @"^\s*((?<interval>\d+)\s+)?(?<expression>.+)$";
            string expression;
            string expressionResult;        //Cached expression result
            float updateInterval = 5000;    //Min time between updates in ms
            DateTime lastUpdate = DateTime.MinValue;

            public ExpressionHudComponent() { }
            public ExpressionHudComponent(string expression, float interval = 5000) {
                this.expression = expression;
                updateInterval = interval;
                this.Name = $"{this.GetType().Name}: {expression}";
            }

            public override string Display() {
                //Gate update
                if ((DateTime.Now - lastUpdate).TotalMilliseconds > updateInterval) {
                    lastUpdate = DateTime.Now;

                    try {
                        var watch = new System.Diagnostics.Stopwatch();
                        watch.Start();
                        var res = UtilityBeltPlugin.Instance.VTank.EvaluateExpression(expression, false);
                        watch.Stop();
                        expressionResult = $"Result: [{ExpressionVisitor.GetFriendlyType(res.GetType())}] {res} ({Math.Round(watch.ElapsedTicks / 10000.0, 3)}ms)";
                    }
                    catch (Exception ex) {
                        //Logger.LogException(ex, false);
                        expressionResult = $"Error: {ex.Message}";
                    }
                }

                return expressionResult;
            }

            public override bool TryInitFromString(string args, out string error) {
                //Parse args
                var match = Regex.Match(args, ArgsPattern);

                //Check failure
                if (!match.Success) {
                    error = $"Failed to create {this.GetType().Name} from: {args}";
                    return false;
                }

                //Initialize
                if (match.Groups["interval"].Success)
                    this.updateInterval = float.Parse(match.Groups["interval"].Value);
                this.expression = match.Groups["expression"].Value;
                this.Name = $"{this.GetType().Name}: {expression}";

                //Silently run expression to test.
                //Todo: decide if this results in a failure to initialize vs just being a potentially temp invalid expression
                error = "";
                try { UtilityBeltPlugin.Instance.VTank.EvaluateExpression(expression); }
                catch (Exception ex) {
                    error = ex.Message;
                    return false;
                }

                return true;
            }

        }

        //protected abstract class RollingStatisticsCollector : IHudComponent {
        //    private const int MIN_SAMPLES = 10;     //Min samples taken before a non-zero average
        //    private const int MIN_SLOTS = 2;
        //    private const int SAMPLE_RATE = 1500;   //Should be slower than radar update if that's what I'm using
        //    private const float AVERAGING_PERIOD = 1000 * 60 * 60;

        //    //Todo: ask about using time lapse of radar/render frame vs DateTime
        //    //private DateTime lastUpdate = DateTime.Now;

        //    //Poll interval
        //    protected int sampleRate;
        //    //Period in minutes
        //    protected float samplePeriod;
        //    //Number of samples @ rate per period
        //    public int SampleSlots => (int)(60.0 * 1000 * samplePeriod / sampleRate);
        //    //Holds samples, loops around
        //    protected long[] samples;
        //    //Used to keep track of the next sample slot
        //    public long SamplesTaken { get; set; } = 0;
        //    //Index/Previous in the samples
        //    protected long Index => SamplesTaken % SampleSlots;
        //    protected long LastIndex => (SampleSlots - 1 + SamplesTaken) % SampleSlots;
        //    protected long NextIndex => (1 + SamplesTaken) % SampleSlots;

        //    public bool Visible => throw new NotImplementedException();

        //    public string Name { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        //    public RollingStatisticsCollector(int sampleRate, float samplePeriod) {
        //        this.sampleRate = sampleRate;
        //        this.samplePeriod = samplePeriod;
        //        Init();
        //    }

        //    public float HourlyAverage() {
        //        if (samples.Length < MIN_SLOTS || SamplesTaken < MIN_SAMPLES)  //todo: decide on constants / disabling the statistic
        //            return 0;

        //        //long xpChange = SamplesTaken >= SampleSlots ? samples[Index] - samples[NextIndex] : samples[Index] - samples[0];
        //        //long msLapsed = SamplesTaken >= SampleSlots ? SAMPLE_RATE * SampleSlots : SAMPLE_RATE * SamplesTaken;
        //        //Logger.WriteToChat($"{Index} set to {samples[Index]} @ {SamplesTaken} for change of {xpChange} over {msLapsed}ms");
        //        //Logger.WriteToChat($"{(msLapsed / AVERAGING_PERIOD)}%  - {xpChange / (msLapsed / AVERAGING_PERIOD):n} xp/hr");

        //        //Adjust for whether a full cycle has been completed.  Todo: maybe split this up later
        //        long xpChange = SamplesTaken >= SampleSlots ? samples[Index] - samples[NextIndex] : samples[Index] - samples[0];
        //        long msLapsed = SamplesTaken >= SampleSlots ? SAMPLE_RATE * SampleSlots : SAMPLE_RATE * SamplesTaken;
        //        //Logger.WriteToChat($"{Index} set to {samples[Index]} @ {SamplesTaken} for change of {xpChange} over {msLapsed}ms");
        //        //Logger.WriteToChat($"{(msLapsed / AVERAGING_PERIOD)}%  - {xpChange / (msLapsed / AVERAGING_PERIOD):n} xp/hr");

        //        return xpChange / (msLapsed / AVERAGING_PERIOD);
        //    }

        //    public void Init() {
        //        samples = new long[SampleSlots];
        //        UBHelper.Core.RadarUpdate += Core_RadarUpdate;
        //    }

        //    private void Core_RadarUpdate(double uptime) {
        //        Update();
        //    }

        //    public void Dispose() {
        //        UBHelper.Core.RadarUpdate -= Core_RadarUpdate;
        //    }

        //    public abstract void TakeSample();
        //    public abstract string Display();

        //    public void Update() {


        //        TakeSample();
        //    }
        //}

        //public abstract class UpdatingHudComponent : IHudComponent {
        //    public bool Visible => true;

        //    public string Name { get; set; }

        //    public string Display() {
        //        return new string('O', new Random().Next(20, 100));
        //    }

        //    public void Dispose() {
        //        UBHelper.Core.RadarUpdate -= Core_RadarUpdate;
        //    }

        //    public void Init() {
        //        UBHelper.Core.RadarUpdate += Core_RadarUpdate;
        //    }

        //    private void Core_RadarUpdate(double uptime) {
        //        //counter = uptime;
        //    }
        //}

        //private class ExperienceStatistics : RollingStatisticsCollector {
        //    public ExperienceStatistics(int sampleRate, float samplePeriod) : base(sampleRate, samplePeriod) {
        //        Name = $"XP / {(int)samplePeriod}";
        //    }

        //    public override string Display() {
        //        //return $"Rate={sampleRate} Period={samplePeriod} {Index}/{SampleSlots} samples, {SamplesTaken} total\r\nCurrent={samples[Index]} Last={samples[LastIndex]}\r\nAverage={HourlyAverage()}\r\n";
        //        return $"XP/Hr ({(int)this.samplePeriod}m) : {HourlyAverage()} xp/h\r\n";
        //    }

        //    public override void TakeSample() {
        //        samples[Index] = CoreManager.Current.CharacterFilter.TotalXP;

        //        //long xpChange = SamplesTaken >= SampleSlots ? samples[Index] - samples[NextIndex] : samples[Index] - samples[0];
        //        //long msLapsed = SamplesTaken >= SampleSlots ? SAMPLE_RATE * SampleSlots : SAMPLE_RATE * SamplesTaken;
        //        //Logger.WriteToChat($"{Index} set to {samples[Index]} @ {SamplesTaken} for change of {xpChange} over {msLapsed}ms");
        //        //Logger.WriteToChat($"{(msLapsed / AVERAGING_PERIOD)}%  - {xpChange / (msLapsed / AVERAGING_PERIOD):n} xp/hr");
        //        SamplesTaken++;
        //    }
        //}
        #endregion

        #region HudHost Code
        public void AddHudComponent(IHudComponent component) {
            Logger.WriteToChat($"Adding new {component.GetType().Name}.");
            component.Init();
            HudComponents.Value.Add(component);
            Render();
        }

        public void AddHudComponent(string componentString) {
            if (!HudComponentFactory.TryParseFromString(componentString, out IHudComponent component))
                return;

            AddHudComponent(component);
            ////var match = Regex.Match(componentString, AddComponentPattern);

            ////if (!match.Groups["component"].Value.EnumTryParse<HudComponentType>(out var component)) {
            ////    Logger.WriteToChat($"Invalid type of HUD component:\n/ub hud add <{ComponentTypes}> [match]");
            ////    return;
            ////}

            //var args = match.Groups["args"].Value;
            //bool noArgs = String.IsNullOrEmpty(args);

            //IHudComponent createdComponent;
            ////Todo: maybe handle component creation/error handling in the component..?
            //switch (component) {
            //    case HudComponentType.Expression or HudComponentType.Ex:    //Example of an alias
            //        if (noArgs) {
            //            Logger.WriteToChat("Expression Components need args");   //todo: change
            //            return;
            //        }
            //        createdComponent = new ExpressionHudComponent(args, 5);
            //        break;

            //    //This shouldn't be reachable?  
            //    default:
            //        Logger.WriteToChat($"Invalid HUD component {component}:  /ub hud add <{ComponentTypes}> [args]");
            //        return;
            //}

        }

        public override void Init() {
            base.Init();
            try {
                fontFace = UB.LandscapeMapView.view.MainControl.Theme.GetVal<string>("DefaultTextFontFace");
                fontWeight = UB.LandscapeMapView.view.MainControl.Theme.GetVal<int>("ViewTextFontWeight");
                font = new Font(fontFace, fontWeight * WEIGHT_TO_EM_RATIO);

                Enabled.Changed += HudHost_PropertyChanged;
                HudComponents.Value.CollectionChanged += HudComponentsChanged;
                UB.Core.CharacterFilter.Logoff += CharacterFilter_Logoff;

                if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                    UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
                else
                    TryEnable();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void TryEnable() {
            if (Enabled && HudComponents.Value is not null) {
                CreateHud();
                if (drawTimer == null) {
                    drawTimer = new TimerClass();
                    drawTimer.Timeout += DrawTimer_Timeout;
                    drawTimer.Start(HUD_REFRESH_RATE); // 0.2 fps max
                }
                hud.Render();

                return;
            }

            if (drawTimer != null)
                drawTimer.Stop();
            ClearHud();
            drawTimer = null;
        }
        #endregion

        #region Event Handlers
        private void CharacterFilter_Logoff(object sender, Decal.Adapter.Wrappers.LogoffEventArgs e) {
            //Make sure rendering isn't done?  Was getting occasional DX9 errors
            loggingOff = true;
            hud.Dispose();
            foreach (var comp in HudComponents.Value)
                comp.Dispose();
        }

        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;
            TryEnable();
        }

        private void HudHost_PropertyChanged(object sender, SettingChangedEventArgs e) {
            if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                return;

            TryEnable();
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
                if (hud == null) {
                    //hud = UB.Huds.CreateHud(HudX, HudY, ShowHUD ? HUD_WIDTH : HUD_HEIGHT, HUD_HEIGHT);
                    hud = UB.Huds.CreateHud(HudX, HudY, MIN_HUD_WIDTH, MIN_HUD_HEIGHT);
                    hud.OnRender += Hud_OnRender;
                    hud.OnMove += Hud_OnMove;
                    hud.OnClose += Hud_OnClose;
                    hud.OnReMake += Hud_OnReMake;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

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

        private void HudComponentsChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            Render();
        }
        private void Hud_OnRender(object sender, EventArgs e) {
            Render();
        }

        //Anything re-rendering routed through this
        private void Render() {
            //Check for canvas
            if (!Enabled || hud is null || loggingOff)
                return;

            if ((DateTime.Now - lastRender).TotalMilliseconds < MIN_REFRESH_RATE)
                return;
            lastRender = DateTime.Now;

            try {
                //Get display string
                var sb = new StringBuilder();

                foreach (var component in HudComponents.Value.Where(x => x.Visible)) {
                    sb.AppendLine(component.Display());
                }
                string text = sb.ToString();

                //Get the display size and resize
                var size = font.GetStringDimensions(text);
                hud?.Resize(Math.Max(MIN_HUD_WIDTH, size.Width), Math.Max(MIN_HUD_HEIGHT, size.Height));

                //Draw the needful
                hud.Texture.BeginRender();
                hud.Texture.Clear();
                hud.Texture.Fill(new Rectangle(0, 0, hud.Texture.Width, hud.Texture.Height), Color.FromArgb(0, 0, 0, 0));

                Color labelColor = Color.White;
                hud.Texture.BeginText(fontFace, LabelFontSize, 200, false);
                hud.DrawShadowText(text, 0, 0, size.Width, size.Height, labelColor, Color.Black);

                hud.Texture.EndText();
            }
            catch (Exception ex) { Logger.LogException(ex); Logger.WriteToChat($"Exception: {ex.Message}"); }
            finally {
                hud.Texture.EndRender();
            }
        }
        #endregion

        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
            Enabled.Changed -= HudHost_PropertyChanged;

            //foreach (var component in hudComponents)
            foreach (var component in HudComponents.Value)
                component.Dispose();

            //UBHelper.Core.RadarUpdate -= UpdateStatistics;

            if (drawTimer != null) drawTimer.Stop();
            if (hud != null) {
                hud.OnRender -= Hud_OnRender;
                hud.OnMove -= Hud_OnMove;
                hud.OnClose -= Hud_OnClose;
                hud.Dispose();
            }
        }
    }

    #region Extensions
    public static class HudExtentions {
        //https://stackoverflow.com/questions/7714022/how-to-get-a-string-width
        public static Size GetStringDimensions(this Font font, string text) => TextRenderer.MeasureText(text, font);

        //Enum conversion based on https://stackoverflow.com/questions/12828443/net-3-5-doesnt-have-enum-tryparse-how-to-safely-parse-string-to-enum-then?noredirect=1&lq=1
        public static bool EnumTryParse<T>(this string strType, out T result) {
            string strTypeFixed = strType.Replace(' ', '_');
            if (Enum.IsDefined(typeof(T), strTypeFixed)) {
                result = (T)Enum.Parse(typeof(T), strTypeFixed, true);
                return true;
            }
            else {
                foreach (string value in Enum.GetNames(typeof(T))) {
                    if (value.Equals(strTypeFixed, StringComparison.OrdinalIgnoreCase)) {
                        result = (T)Enum.Parse(typeof(T), value);
                        return true;
                    }
                }
                result = default(T);
                return false;
            }
        }
    }
    #endregion
}
