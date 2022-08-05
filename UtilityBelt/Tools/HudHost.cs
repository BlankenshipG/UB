using Decal.Adapter;
using Decal.Interop.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using UtilityBelt.Lib;
using UBLoader.Lib.Settings;
using System.Collections.ObjectModel;
using System.Text;
using UtilityBelt.Lib.Expressions;
using System.Linq;
using Decal.Filters;
using Antlr4.Runtime.Misc;
using ObservableChange = System.Collections.Specialized.NotifyCollectionChangedAction;
using System.ComponentModel;

namespace UtilityBelt.Tools {
    [Name("HudHost")]
    [Summary("todo")]
    [FullDescription(@"todo")]
    unsafe public class HudHost : ToolBase {
        #region Locals / Constants
        private const int MIN_HUD_WIDTH = 50;               //Min dimensions to keep Hud.Resize in expected range and allow moving a HUD without components on it
        private const int MIN_HUD_HEIGHT = 50;
        private const int HUD_REFRESH_RATE = 1000 * 5;      //Rate HUD calls Render
        private static int MIN_REFRESH_RATE = 100;          //Used to gate re-rendering requested from components.  Min of .2 fps?
        private DateTime lastRender = DateTime.MinValue;
        private bool loggingOff = false;
        private string fontFace;
        private int fontWeight;
        private Font font;
        private int LabelFontSize = 10;

        private UBHud hud;
        private TimerClass drawTimer;
        readonly List<IHudComponent> Components = new List<IHudComponent>();
        #endregion

        #region Config
        [Summary("Enabled")]
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        //Conversion to px with * 16 and a constant ratio I fudged.  No luck measuring text properly (with large space formatting
        [Summary("HudHost Scale")]
        public readonly Setting<float> HudTextScale = new Setting<float>(16f);

        [Summary("HudHost HUD Position X")]
        public readonly CharacterState<int> HudX = new CharacterState<int>(415);

        [Summary("HudHost HUD Position Y")]
        public readonly CharacterState<int> HudY = new CharacterState<int>(5);

        //[Summary("Persistent Components?")]
        //public readonly HudComponent<ObservableCollection<IHudComponent>> Components = new HudComponent<ObservableCollection<IHudComponent>>(new ObservableCollection<IHudComponent>());

        [Summary("String representation of HUD Components used for serialization")]
        public readonly Setting<ObservableCollection<string>> HudComponents = new Setting<ObservableCollection<string>>(new ObservableCollection<string>());
        private void HudComponents_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            try {
                string componentString;
                switch (e.Action) {
                    case ObservableChange.Add:
                        componentString = HudComponents.Value[e.NewStartingIndex];
                        if (TryCreateHudComponent(componentString, out IHudComponent component))
                            AddHudComponent(component);
                        Logger.WriteToChat($"Added item?\n  {componentString}\n  {component.Name}");
                        Render();
                        return;

                    case ObservableChange.Remove:
                        Logger.WriteToChat($"Trying to remove item at {e.OldStartingIndex}:\n  {(string)sender}");
                        //componentString = HudComponents.Value[e.OldStartingIndex];
                        //Logger.WriteToChat($"Remove item? {componentString}");
                        //RemoveHudComponent(componentString);
                        Components.RemoveAt(e.OldStartingIndex);
                        Render();
                        return;

                    case ObservableChange.Reset:
                        //Logger.WriteToChat("Disposing of all components.");
                        foreach (var comp in Components)
                            comp.Dispose();
                        Components.Clear();
                        return;

                    case ObservableChange.Replace:
                        //Logger.WriteToChat("Changed HudComponent");
                        return;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion // Config

        #region Commands
        const string CommandPattern = $@"^(?<command>add|clear|list|hide|show|toggle|tc|a)(?<args>.+)?$";  //Should match HudHostCommand enum
        static string HostCommands = String.Join("|", Enum.GetNames(typeof(HudHostCommand)).OrderBy(x => x).ToArray()).ToLower();
        static string ComponentTypes = String.Join("|", Enum.GetNames(typeof(HudComponentType)).OrderBy(x => x).ToArray()).ToLower();
        static string AddComponentPattern = $@"(?<type>{ComponentTypes})(\s+(?<args>.+))?";

        [Summary("Manages HUD components.")]
        [Usage($"/ub hud <{CommandPattern}> [args]")]
        //[Example("/ub hud", "")]
        [CommandPattern("hud", CommandPattern)]
        public void HandleHudHostCommand(string command, Match args) {
            if (!args.Groups["command"].Value.EnumTryParse<HudHostCommand>(out var cmd)) {
                Logger.Debug("Error occured parsing command type for the HudHost.  CommandPattern should match the HudHostCommand enum.");
                Logger.WriteToChat($"Available /ub hud commands are: {HostCommands}");
                return;
            }

            var argsText = args.Groups["args"].Value.Trim();
            bool noArgs = String.IsNullOrEmpty(argsText);

            //Todo: decide how to indices?  IHudComponent.Name?
            //Create filtered (IHudComp,index) based on args
            var filter = Components.Select((c, index) => new { c, index }).Where(x => x.c.Name is null || x.c.Name.Contains(argsText));

            //Early quit if there aren't any HudComponents and one isn't being added
            if (cmd != HudHostCommand.tc && 
                cmd != HudHostCommand.Add && filter.Count() == 0) {
                Logger.WriteToChat($"There are currently no HUD components to {cmd}.");
                return;
            }

            switch (cmd) {
                case HudHostCommand.tc:
                    HudComponents.Value.Clear();
                    Components.Clear();
                    break;

                case HudHostCommand.Add:
                    if (noArgs) {
                        Logger.WriteToChat($"Specify type of HUD component to add:\n/ub hud add {ComponentTypes} [args]");
                        return;
                    }
                    //Use args of add command to make a component
                    //AddHudComponent(args.Groups["args"].Value);
                    if (TryCreateHudComponentFromCommand(argsText, out var component)) {
                        HudComponents.Value.Add(component.ToString());  //Adding/removing components is handled by the persistent HudComponents
                    }
                    break;

                case HudHostCommand.List:
                    Logger.WriteToChat($"Components {(String.IsNullOrEmpty(argsText) ? "" : " matching " + argsText)}:");

                    foreach (var comp in filter) {
                        Logger.WriteToChat($"Index {comp.index}\n  {comp.c.Name}\n  {HudComponents.Value[comp.index]}");
                    }
                    break;

                case HudHostCommand.Clear:
                    Logger.WriteToChat($"Clearing {filter.Count()} HUD components.");

                    foreach (var comp in filter) {
                        RemoveHudComponent(comp.index);
                    }
                    break;

                case HudHostCommand.Hide:
                    Logger.WriteToChat($"Hiding {filter.Count()} HUD components.");

                    foreach (var comp in filter) {
                        Components[comp.index].Visible = false;
                        HudComponents.Value[comp.index] = Components[comp.index].ToString();
                    }
                    break;

                case HudHostCommand.Show:
                    Logger.WriteToChat($"Showing {filter.Count()} HUD components.");

                    foreach (var comp in filter) {
                        Components[comp.index].Visible = true;
                        HudComponents.Value[comp.index] = Components[comp.index].ToString();
                    }
                    break;

                case HudHostCommand.Toggle:
                    Logger.WriteToChat($"Toggling visibility of {filter.Count()} HUD components.");

                    foreach (var comp in filter) {
                        Components[comp.index].Visible = !Components[comp.index].Visible;
                        HudComponents.Value[comp.index] = Components[comp.index].ToString();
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
            tc,
            //Enable,
            //Disable,
        }
        public enum HudComponentType {
            Ex, Expression = Ex,
            Xp,
            EventCounter, Ec = EventCounter,
            //ClientFilter,
            //ServerFilter,
        }

        public class HudComponentFactory {
            public static bool TryParseFromString(string argsWithType, out IHudComponent component, bool silent = false) {
                component = null;
                var match = IHudComponent.ComponentRegex.Match(argsWithType);

                if (!match.Groups["type"].Value.EnumTryParse<HudComponentType>(out var componentType)) {
                    if (!silent)
                        Logger.WriteToChat($"Invalid type of HUD component:\n/ub hud add <{ComponentTypes}> [args]");
                    return false;
                }

                var header = IHudComponent.CreateHeader(componentType);

                return TryParseFromString(componentType, header + match.Groups["body"].Value, out component);
            }

            public static bool TryParseFromString(HudComponentType componentType, string args, out IHudComponent component, bool silent = false) {
                component = null;

                switch (componentType) {
                    case HudComponentType.Expression or HudComponentType.Ex:
                        component = new ExpressionHudComponent();
                        break;
                        //case HudComponentType.Xp:
                        //    component = new ExperienceStatistics();
                        //    break;
                        //case HudComponentType.EventCounter or HudComponentType.Ec:
                        //    component = new EventCounter();
                        //    break;
                }

                //Logger.WriteToChat($"Trying to init {componentType} from {args}");
                if (component.TryInitFromString(args)) {
                    //Logger.WriteToChat($"Created {componentType}{(String.IsNullOrEmpty(args) ? "" : $" from: {args}")}");
                    return true;
                }

                return false;
            }
        }
        #endregion

        #region HudHost Classes
        public abstract class IHudComponent {
            const string HeaderDelimeter = "::";
            const string HeaderPattern = $@"^\s*(?<header>v(?<visible>[10]){HeaderDelimeter}(?<type>.+){HeaderDelimeter})(?<body>.*)?$";
            public static readonly Regex ComponentRegex = new Regex(HeaderPattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            public string Header => ComponentRegex.Match(ToString()).Groups["header"].Value;
            public string Body => ComponentRegex.Match(ToString()).Groups["body"].Value;

            private HudComponentType Type { get; set; }
            public virtual string Name { get; set; }       //Names used for querying components
            public virtual bool Init(string argsBody) { return true; }
            public virtual void Dispose() { }
            //public void Update();
            public abstract string Display();
            public bool Visible { get; set; } = true;   //Todo: decide is changes in things like visibility should call Render on their own

            //Todo: really don't love this, but not sure of a less clumsy way of checking if a string works to make a component without an instance?
            //public virtual
            public bool TryInitFromString(string args) {
                var matches = ComponentRegex.Match(args);

                if (!matches.Success) {
                    Logger.WriteToChat($"Malformed header: {args}");
                    return false;
                }

                //Set header properties
                Visible = matches.Groups["visible"].Value == "0" ? false : true;    //bool.Parse doesn't work and I'm ashamed of the half hour I spent not realizing that

                //Check for valid component
                if (!matches.Groups["type"].Value.EnumTryParse<HudComponentType>(out var componentType)) {
                    Logger.WriteToChat($"Invalid type of HUD component:\n/ub hud add <{ComponentTypes}> [args]");
                    return false;
                }
                //Logger.WriteToChat("Component found?");// + componentType);
                Type = componentType;
                Name = $"<unknown {Type}>"; //Default

                //Logger.WriteToChat($"Initializing body of {componentType} with {matches.Groups["body"].Value}");
                return Init(matches.Groups["body"].Value);
            }

            public override string ToString() {
                return CreateHeader(Type, Visible);
            }

            public static string CreateHeader(HudComponentType type, bool visible = true) {
                return $"v{(visible ? "1" : "0")}{HeaderDelimeter}" +
                    $"{type}{HeaderDelimeter}";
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

            public override bool Init(string args) {
                if (args is null) {
                    Logger.WriteToChat("Missing expression for ExpressionHudComponent");
                    return false;
                }
                //Parse args
                var match = Regex.Match(args, ArgsPattern, RegexOptions.IgnoreCase);

                //Check failure
                if (!match.Success) {
                    Logger.WriteToChat($"Malformed string to create {this.GetType().Name}{(String.IsNullOrEmpty(args) ? $" from:\n  " + args : ".")}");
                    return false;
                }

                //Initialize
                if (match.Groups["interval"].Success)
                    this.updateInterval = float.Parse(match.Groups["interval"].Value);
                this.expression = match.Groups["expression"].Value;
                this.Name = $"{this.GetType().Name}: {expression}";

                //Silently run expression to test.
                //Todo: decide if this results in a failure to initialize vs just being a potentially temp invalid expression?
                try { UtilityBeltPlugin.Instance.VTank.EvaluateExpression(expression); }
                catch (Exception ex) {
                    Logger.WriteToChat($"Component not added due to failure to run expression:\n{expression}");
                    return false;
                }

                return true;
            }

            public override string ToString() {
                return base.ToString() + $" {updateInterval} {expression}";
            }
        }

        //protected abstract class RollingStatisticsCollector : IHudComponent {
        //    private const int MIN_SAMPLES = 2;          //Min samples taken before a non-zero average
        //    private const int SAMPLE_RATE = 1500;       //Should be slower than radar update if that's what is used
        //    private const float AVERAGING_PERIOD_IN_MS = 60 * 60 * 1000;  //In ms
        //    private DateTime lastUpdate = DateTime.MinValue;

        //    // Period over which a statistic is collected in minutes
        //    protected float samplingPeriod;

        //    //Number of samples @ rate per period
        //    public int SampleSlots => (int)(60.0 * 1000 * samplingPeriod / SAMPLE_RATE);
        //    //Holds samples, loops around
        //    protected long[] samples;
        //    //Used to keep track of the next sample slot
        //    public int SamplesTaken { get; set; } = 0;
        //    //Index/Previous in the samples
        //    protected int Index => SamplesTaken % SampleSlots;
        //    //Most recent sample index available
        //    protected int LastIndex => (SamplesTaken - 1 + SampleSlots) % SampleSlots;
        //    //Least recent index available
        //    protected int ComparedIndex => PeriodCompletion < 1 ? 0 : (SamplesTaken + 1) % SampleSlots;
        //    //Fraction of a full period completed
        //    protected float PeriodCompletion => SamplesTaken > SampleSlots ? 1 : (float)SamplesTaken / SampleSlots;
        //    //Time in ms sampled
        //    protected float TimeSampledInMs => PeriodCompletion * SAMPLE_RATE * SampleSlots;
        //    protected float Delta => samples[LastIndex] - samples[ComparedIndex];

        //    public RollingStatisticsCollector(float samplePeriod = 5) {
        //        this.samplingPeriod = samplePeriod;
        //        Init();
        //    }

        //    public float AverageForPeriod() {
        //        if (SamplesTaken < MIN_SAMPLES || samples is null)
        //            return 0;

        //        return (Delta / PeriodCompletion) * (AVERAGING_PERIOD_IN_MS / TimeSampledInMs);
        //    }

        //    private void Core_RadarUpdate(double uptime) {
        //        Update();
        //    }

        //    public void Update() {
        //        if ((DateTime.Now - lastUpdate).TotalMilliseconds < SAMPLE_RATE)
        //            return;

        //        lastUpdate = DateTime.Now;
        //        TakeSample();
        //    }
        //    public abstract void TakeSample();

        //    public override void Init() {
        //        UBHelper.Core.RadarUpdate += Core_RadarUpdate;
        //    }

        //    public override void Dispose() {
        //        UBHelper.Core.RadarUpdate -= Core_RadarUpdate;
        //    }
        //}

        //private class ExperienceStatistics : RollingStatisticsCollector {
        //    const string ArgsPattern = @"^\s*(?<period>[+-]?([0-9]*[.])?[0-9]+)\s*$";  //Match floats

        //    public ExperienceStatistics(float samplePeriod = 5) : base(samplePeriod) {
        //        this.Name = $"{this.GetType().Name}: {(int)samplePeriod}m";
        //    }

        //    public override bool TryInitFromString(string args, out string error) {
        //        //Parse args
        //        var match = Regex.Match(args, ArgsPattern);

        //        //Check failure
        //        if (!match.Success) {
        //            error = $"Failed to create {this.GetType().Name} from: {args}";
        //            return false;
        //        }

        //        //Initialize
        //        if (!float.TryParse(match.Groups["period"].Value, out float period)) {
        //            error = $"No sample period provided.";
        //            return false;
        //        }
        //        if (period < 1 || period > 720) {
        //            error = $"Sample period must be between 1-720 minutes.";
        //            return false;
        //        }

        //        samplingPeriod = period;
        //        Name = $"{this.GetType().Name}: {(int)samplingPeriod}m";
        //        samples = new long[SampleSlots];

        //        error = "";
        //        return true;
        //    }

        //    public override string Display() {
        //        if (samples is null)
        //            return "XP Hud not initialized";

        //        //return $"Period={samplingPeriod} {Index}/{SampleSlots} samples, {SamplesTaken} total Time Sampled(ms)={TimeSampledInMs}\r\n" +
        //        //    $"Current({LastIndex})={samples[LastIndex]} Comparison({ComparedIndex})={samples[ComparedIndex]}\r\n" +
        //        //    $"Average={AverageForPeriod()} Difference={Delta} Completion={PeriodCompletion}";
        //        return $"XP/Hr ({(int)this.samplingPeriod + "m)",-5} : {AverageForPeriod():0,000}";
        //    }

        //    public override void TakeSample() {
        //        if (samples is null)
        //            samples = new long[SampleSlots];

        //        samples[Index] = CoreManager.Current.CharacterFilter.TotalXP;
        //        SamplesTaken++;
        //    }
        //}

        ////Example of component that calls render by itself/uses some alternative trigger
        //protected class EventCounter : IHudComponent {
        //    int namesClicked, vendorsApproached, timesHit;
        //    string afk = "", dropped = "";

        //    public override void Init() {
        //        CoreManager.Current.ChatNameClicked += Current_ChatNameClicked;
        //        CoreManager.Current.WorldFilter.ApproachVendor += WorldFilter_ApproachVendor;
        //        CoreManager.Current.CharacterFilter.ChangeVital += CharacterFilter_ChangeVital;
        //        CoreManager.Current.EchoFilter.ClientDispatch += EchoFilter_ClientDispatch;
        //        CoreManager.Current.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;
        //    }

        //    public override void Dispose() {
        //        CoreManager.Current.ChatNameClicked -= Current_ChatNameClicked;
        //        CoreManager.Current.WorldFilter.ApproachVendor -= WorldFilter_ApproachVendor;
        //        CoreManager.Current.CharacterFilter.ChangeVital -= CharacterFilter_ChangeVital;
        //        CoreManager.Current.EchoFilter.ClientDispatch -= EchoFilter_ClientDispatch;
        //        CoreManager.Current.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
        //    }

        //    private void EchoFilter_ClientDispatch(object sender, Decal.Adapter.NetworkMessageEventArgs e) {
        //        try {
        //            switch (e.Message.Type) {
        //                case 0xF7B1:    //GameAction
        //                    switch (e.Message.Value<int>("action")) {
        //                        case 0x0010:
        //                            afk = e.Message.Value<string>("text");
        //                            UtilityBeltPlugin.Instance.HudHost.RequestRender();
        //                            break;
        //                    }
        //                    break;
        //            }
        //        }
        //        catch (Exception ex) {
        //            Logger.LogException(ex);
        //        }
        //    }

        //    private void EchoFilter_ServerDispatch(object sender, Decal.Adapter.NetworkMessageEventArgs e) {
        //        try {
        //            switch (e.Message.Type) {
        //                case 0xF7B0:    //Game event	
        //                    switch (e.Message.Value<int>("event")) {
        //                        case 0x019A: //Dropped from inventory
        //                            afk = e.Message.Value<string>("text");
        //                            var itemId = e.Message.Value<int>("item");
        //                            var item = CoreManager.Current.WorldFilter[itemId];
        //                            dropped = item is null ? $"{itemId} not found?" : item.Name;
        //                            UtilityBeltPlugin.Instance.HudHost.RequestRender();
        //                            break;
        //                    }
        //                    break;
        //            }
        //        }
        //        catch (Exception ex) {
        //            Logger.LogException(ex);
        //        }
        //    }

        //    private void WorldFilter_ApproachVendor(object sender, Decal.Adapter.Wrappers.ApproachVendorEventArgs e) => vendorsApproached++;

        //    public override string Display() => $"Names={namesClicked,-10} Vendors={vendorsApproached,-10} Hit={timesHit}\r\nAFK Message={afk,-10}Dropped a {dropped}";
        //    private void Current_ChatNameClicked(object sender, ChatClickInterceptEventArgs e) => namesClicked++;
        //    //Renders when health lost
        //    private void CharacterFilter_ChangeVital(object sender, Decal.Adapter.Wrappers.ChangeVitalEventArgs e) {
        //        if (e.Amount < 0 && e.Type == Decal.Adapter.Wrappers.CharFilterVitalType.Health)
        //            timesHit++;
        //        UtilityBeltPlugin.Instance.HudHost.RequestRender();
        //    }
        //}
        #endregion

        #region HudHost Code
        public void AddHudComponent(IHudComponent component) {
            Logger.WriteToChat($"Adding new {component.GetType().Name}.");
            //component.Init();
            Components.Add(component);
            Render();   //Todo: Decide on rendering on add/remove?
        }

        //public void AddHudComponent(string componentString) {
        //    Logger.WriteToChat("Trying to add component string: " + componentString);
        //    if (!HudComponentFactory.TryParseFromString(componentString, out IHudComponent component))
        //        return;

        //    AddHudComponent(component);
        //}

        //The command line creates components with a missing header and a different delimeter: <type> <args>
        //This maps command line to component string
        public bool TryCreateHudComponentFromCommand(string commandString, out IHudComponent component) {
            var match = Regex.Match(commandString, AddComponentPattern, RegexOptions.IgnoreCase);
            component = null;

            //Logger.WriteToChat("Trying to create component from command: " + commandString);
            if (!match.Groups["type"].Value.EnumTryParse<HudComponentType>(out var componentType)) {
                Logger.WriteToChat("Malformed HudComponentType in command: " + commandString);
                return false;
            }

            var componentString = IHudComponent.CreateHeader(componentType) + match.Groups["args"].Value;
            //Logger.WriteToChat($"Trying to create {componentType} with body {match.Groups["args"].Value} from command:\n{commandString} -->\n{componentString}");
            return HudComponentFactory.TryParseFromString(componentString, out component);
        }

        public bool TryCreateHudComponent(string componentString, out IHudComponent component) {
            //Logger.WriteToChat("Trying to create component from: " + componentString);
            component = null;
            if (!HudComponentFactory.TryParseFromString(componentString, out component))
                return false;

            return true;
        }

        //Components are changed when HudComponents changes.  Translate removal by name / IHudComponent to removing the corresponding Component
        public void RemoveHudComponent(string name) {
            var comp = Components.Select((c, i) => new { c, i }).FirstOrDefault(x => x.c.Name == name);

            if (comp is null) {
                Logger.WriteToChat($"No HUD component found matching {name}.");
                return;
            }

            Logger.WriteToChat($"Removing {comp.c.GetType().Name} at index {comp.i}:\n  {comp.c.Name}\n  {comp.c.ToString()}");
            RemoveHudComponent(comp.i);
        }
        public void RemoveHudComponent(IHudComponent comp) {
            int index = Components.IndexOf(comp);
            if (index < 0) { 
                Logger.WriteToChat($"Component {comp.GetType().Name} not found in Hud :\n  {comp.Name}\n  {comp.ToString()}.");
                return;
            }

            Logger.WriteToChat($"Removing {comp.GetType().Name} at index {index}:\n  {comp.Name}\n  {comp.ToString()}");
            RemoveHudComponent(index);
        }
        public void RemoveHudComponent(int index) {
            if(index < 0 || index >= HudComponents.Value.Count) {
                Logger.WriteToChat($"Trying to remove out of range HudComponent: {index}/{HudComponents.Value.Count}");
                return;
            }
            HudComponents.Value.RemoveAt(index);
        }

        public override void Init() {
            base.Init();
            try {
                fontFace = UB.LandscapeMapView.view.MainControl.Theme.GetVal<string>("DefaultTextFontFace");
                fontWeight = UB.LandscapeMapView.view.MainControl.Theme.GetVal<int>("ViewTextFontWeight");
                font = new Font(fontFace, fontWeight);

                Enabled.Changed += HudHost_PropertyChanged;
                HudTextScale.Changed += HudHost_PropertyChanged;
                //Components.CollectionChanged += HudComponentsChanged;
                UB.Core.CharacterFilter.Logoff += CharacterFilter_Logoff;

                HudComponents.Value.CollectionChanged += HudComponents_CollectionChanged;

                //Load c components?
                foreach (var componentString in HudComponents.Value) {
                    if (TryCreateHudComponent(componentString, out var component))
                        AddHudComponent(component);
                    else {
                        Logger.WriteToChat($"Unable to load component: {componentString}");
                    }
                }

                if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                    UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;
                else
                    TryEnable();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void TryEnable() {
            if (Enabled && Components is not null) {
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
            foreach (var comp in Components)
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

        //Used by other tools/components to request rendering
        public void RequestRender() {
            Render();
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

                foreach (var component in Components.Where(x => x.Visible)) {
                    sb.AppendLine(component.Display());
                }
                string text = sb.ToString();

                //Get the display size and resize
                var size = font.GetStringDimensions(text);
                int width = (int)(size.Width * HudTextScale.Value);
                int height = (int)(size.Height * HudTextScale.Value);
                //var size = font.GetStringDimensions(text.Replace(' ','.'));
                hud?.Resize(Math.Max(MIN_HUD_WIDTH, width), Math.Max(MIN_HUD_HEIGHT, height));

                //Draw the needful
                hud.Texture.BeginRender();
                hud.Texture.Clear();
                hud.Texture.Fill(new Rectangle(0, 0, hud.Texture.Width, hud.Texture.Height), Color.FromArgb(0, 0, 0, 0));

                Color labelColor = Color.White;
                hud.Texture.BeginText(fontFace, LabelFontSize, fontWeight, false);
                hud.DrawShadowText(text, 0, 0, width, height, labelColor, Color.Black);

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
            HudTextScale.Changed -= HudHost_PropertyChanged;

            //foreach (var component in hudComponents)
            foreach (var component in Components)
                component.Dispose();

            HudComponents.Value.CollectionChanged -= HudComponents_CollectionChanged;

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
        //Alternative approach.  Above failed with spaces.  Both give the same value when tested.
        static Graphics fontGraphics = Graphics.FromImage(new Bitmap(1, 1));
        public static SizeF MeasureString(this Font font, string text) => fontGraphics.MeasureString(text, font);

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

        public static bool TryParse<TEnum>(this string value, out TEnum result)
    where TEnum : struct, IConvertible {
            var retValue = value == null ?
                        false :
                        Enum.IsDefined(typeof(TEnum), value);
            result = retValue ?
                        (TEnum)Enum.Parse(typeof(TEnum), value) :
                        default(TEnum);
            return retValue;
        }
    }
    #endregion
}
