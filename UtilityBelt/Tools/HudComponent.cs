using Decal.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBLoader.Lib.Settings;
using static UtilityBelt.Tools.HudHost;
using UtilityBelt.Lib.Expressions;
using UtilityBelt.Lib;
using System.Collections;

namespace UtilityBelt.Tools {
    //internal class HudComponent : ISetting {
    //    public HudComponent() {
    //    }
    //}
    #region HudHost Component Classes
    public  class IHudComponent : ISetting {
        const string HeaderDelimeter = ":";
        const string HeaderPattern = $@"^\s*(?<header>(?<visible>[Vv]){HeaderDelimeter}(?<type>.+){HeaderDelimeter})(?<body>.*)?$";
        public static readonly Regex ComponentRegex = new Regex(HeaderPattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
        public string Header => ComponentRegex.Match(ToString()).Groups["header"].Value;
        public string Body => ComponentRegex.Match(ToString()).Groups["body"].Value;

        #region ISetting
        public override object GetValue() {
            return this.ToString();
        }
        public override void SetValue(object newValue) {
            if (!TryInitFromString(newValue.ToString()))
                Logger.WriteToChat($"Error setting up IHudComponent from:\n  {newValue}");
        }
        public override object GetDefaultValue() {
            return base.GetDefaultValue();
        }
        #endregion
        public IHudComponent() { }
        private HudComponentType Type { get; set; }
        public virtual string FriendlyName { get; set; }            //Used for querying components.  Setting uses Name/FullName?
        public abstract string Display();                           //
        public virtual bool Init(string argsBody) { return true; }
        public virtual void Dispose() { }
        public bool Visible { get; set; } 
        //public void Update();

        //Todo: really don't love this, but not sure of a less clumsy way of checking if a string works to make a component without an instance?
        //public virtual
        public bool TryInitFromString(string args) {
            var matches = ComponentRegex.Match(args);

            if (!matches.Success) {
                Logger.WriteToChat($"Malformed header: {args}");
                return false;
            }

            //Set header properties
            Visible = matches.Groups["visible"].Value switch {
                "V" => true,
                "v" => false,
                _ => false,
            };
            Logger.WriteToChat($"Visible set to {Visible} from {matches.Groups["visible"].Value}");

            //Check for valid component
            if (!matches.Groups["type"].Value.EnumTryParse<HudComponentType>(out var componentType)) {
                Logger.WriteToChat($"Invalid type of HUD component:\n/ub hud add <{ComponentTypes}> [args]");
                return false;
            }
            //Logger.WriteToChat("Component found?");// + componentType);
            Type = componentType;
            FriendlyName = $"<unknown {Type}>"; //Default

            //Logger.WriteToChat($"Initializing body of {componentType} with {matches.Groups["body"].Value}");
            return Init(matches.Groups["body"].Value);
        }

        public override string ToString() {
            return CreateHeader(Type, Visible);
        }

        public static string CreateHeader(HudComponentType type, bool visible = true) {
            return $"{(visible ? "V" : "v")}{HeaderDelimeter}" +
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
            this.FriendlyName = $"{this.GetType().Name}: {expression}";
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
            this.FriendlyName = $"{this.GetType().Name}: {expression}";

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


    #region Factory
    public enum HudComponentType {
        Expression, Ex = Expression,
        ExperienceTracker, Xp = ExperienceTracker,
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

}
