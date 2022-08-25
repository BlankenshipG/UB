using System;
using System.Text.RegularExpressions;
using UBLoader.Lib.Settings;
using static UtilityBelt.Tools.HudHost;
using UtilityBelt.Lib.Expressions;
using UtilityBelt.Lib;
using Newtonsoft.Json;
using Decal.Adapter;

namespace UtilityBelt.Tools {
    #region HudHost Component Classes
    public class IHudComponent : ISetting {
        const string HeaderDelimeter = "::";
        const string HeaderPattern = $@"^\s*(?<header>(?<visible>[Vv])(?<enabled>[Ee]){HeaderDelimeter}(?<type>\w+){HeaderDelimeter}(?<name>.*)?{HeaderDelimeter})(?<body>.*)?$";
        public static readonly Regex ComponentRegex = new Regex(HeaderPattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
        [JsonIgnore]
        public string Header => ComponentRegex.Match(ToString()).Groups["header"].Value;
        [JsonIgnore]
        public string Body => ComponentRegex.Match(ToString()).Groups["body"].Value;
        public string ComponentString { get; set; }                 //Hack for serialization
        [JsonIgnore]
        public HudComponentType Type { get; set; }
        [JsonIgnore]
        public bool Visible { get; set; }                           //HudHost renders with Display if Visible
        [JsonIgnore]
        public bool Enabled { get; set; }                           //Used to run in background without requiring visibility
        [JsonIgnore]
        public virtual string FriendlyName { get; set; }            //Used for querying components.  Setting uses Name/FullName?

        public IHudComponent() { }
        public virtual string Display() => "";                      // What's shown by the hud
        //public void Update();

        //Really don't love this, but not sure of a less clumsy way of checking if a string works to make a component without an instance?
        public virtual bool TryInitFromString(string args) {
            var matches = ComponentRegex.Match(args);

            if (!matches.Success)
                return false;

            //Set header properties
            Visible = matches.Groups["visible"].Value switch {
                "V" => true,
                "v" => false,
                _ => false,
            };

            Enabled = matches.Groups["enabled"].Value switch {
                "E" => true,
                "e" => false,
                _ => false,
            };

            //Check for valid component
            if (!matches.Groups["type"].Value.EnumTryParse<HudComponentType>(out var componentType)) {
                Logger.WriteToChat($"Invalid type of HUD component:\n/ub hud add <{ComponentTypes}> [args]");
                return false;
            }

            Type = componentType;
            //Set friendly name if present, otherwise it gets overridden
            if (matches.Groups["name"].Success)
                FriendlyName = matches.Groups["name"].Value; //Default

            if (Init(matches.Groups["body"].Value)) {
                ComponentString = ToString();
                return true;
            }
            return false;
        }
        public virtual bool Init(string argsBody) { return true; }  // Overridden to try to parse the body of the component string
        public virtual void Dispose() { }
        public override string ToString() {
            return CreateHeader(Type, Visible, Enabled, FriendlyName);
        }
        public static string CreateHeader(HudComponentType type, bool visible = true, bool enabled = true, string name = "") {
            return $"{(visible ? "V" : "v")}{(enabled ? "E" : "e")}{HeaderDelimeter}" +
                $"{type}{HeaderDelimeter}" +
                $"{name}{HeaderDelimeter}";
        }

        #region ISetting?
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
    }

    public class ExpressionHudComponent : IHudComponent {
        const string ArgsPattern = @"^\s*((?<interval>\d+)\s+)?(?<expression>.+)$";
        string expression;
        string expressionResult;        //Cached expression result
        protected float updateInterval = 5000;    //Min time between updates in ms
        DateTime lastUpdate = DateTime.MinValue;

        public ExpressionHudComponent() { }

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
                //Logger.WriteToChat("Missing expression for ExpressionHudComponent");
                return false;
            }
            //Parse args
            var match = Regex.Match(args, ArgsPattern, RegexOptions.IgnoreCase);

            //Check failure
            if (!match.Success) {
                //Logger.WriteToChat($"Malformed string to create {this.GetType().Name}{(String.IsNullOrEmpty(args) ? $" from:\n  " + args : ".")}");
                return false;
            }

            //Initialize
            if (match.Groups["interval"].Success)
                this.updateInterval = float.Parse(match.Groups["interval"].Value);
            this.expression = match.Groups["expression"].Value;

            if (String.IsNullOrEmpty(FriendlyName))
                FriendlyName = $"Ex: {expression}";

            //Silently run expression to test.
            //Todo: decide if this results in a failure to initialize vs just being a potentially temp invalid expression?
            try { UtilityBeltPlugin.Instance.VTank.EvaluateExpression(expression); }
            catch (Exception ex) {
                //Logger.WriteToChat($"Component not added due to failure to run expression:\n{expression}");
                return false;
            }

            return true;
        }

        public override string ToString() {
            return base.ToString() + $" {updateInterval} {expression}";
        }
    }

    #region Statistics Component Example
    public class RollingStatisticsCollector : IHudComponent {
        private const int MIN_SAMPLES = 2;          //Min samples taken before a non-zero average
        private const int SAMPLE_RATE = 1500;       //Should be slower than radar update if that's what is used
        private const float AVERAGING_PERIOD_IN_MS = 60 * 60 * 1000;  //In ms
        private DateTime lastUpdate = DateTime.MinValue;

        // Period over which a statistic is collected in minutes
        protected float samplingPeriod;

        //Number of samples @ rate per period
        public int SampleSlots => (int)(60.0 * 1000 * samplingPeriod / SAMPLE_RATE);
        //Holds samples, loops around
        protected long[] samples;
        //Used to keep track of the next sample slot
        public int SamplesTaken { get; set; } = 0;
        //Index/Previous in the samples
        protected int Index => SamplesTaken % SampleSlots;
        //Most recent sample index available
        protected int LastIndex => (SamplesTaken - 1 + SampleSlots) % SampleSlots;
        //Least recent index available
        protected int ComparedIndex => PeriodCompletion < 1 ? 0 : (SamplesTaken + 1) % SampleSlots;
        //Fraction of a full period completed
        protected float PeriodCompletion => SamplesTaken > SampleSlots ? 1 : (float)SamplesTaken / SampleSlots;
        //Time in ms sampled
        protected float TimeSampledInMs => PeriodCompletion * SAMPLE_RATE * SampleSlots;
        protected float Delta => samples[LastIndex] - samples[ComparedIndex];

        public RollingStatisticsCollector() { }

        public float AverageForPeriod() {
            if (SamplesTaken < MIN_SAMPLES || samples is null)
                return 0;

            return (Delta / PeriodCompletion) * (AVERAGING_PERIOD_IN_MS / TimeSampledInMs);
        }

        private void Core_RadarUpdate(double uptime) {
            Update();
        }

        public void Update() {
            if ((DateTime.Now - lastUpdate).TotalMilliseconds < SAMPLE_RATE)
                return;

            lastUpdate = DateTime.Now;
            TakeSample();
        }
        public virtual void TakeSample() { }

        public override bool Init(string args) {
            UBHelper.Core.RadarUpdate += Core_RadarUpdate;
            return true;
        }

        public override void Dispose() {
            UBHelper.Core.RadarUpdate -= Core_RadarUpdate;
        }
    }

    public class ExperienceStatistics : RollingStatisticsCollector {
        const string ArgsPattern = @"^\s*(?<period>[+-]?([0-9]*[.])?[0-9]+)\s*$";  //Match floats

        public ExperienceStatistics() { }

        public override string Display() {
            if (samples is null)
                return "XP Hud not initialized";

            return $"XP/Hr ({(int)this.samplingPeriod + "m)",-5} : {AverageForPeriod():0,000}";
        }

        public override bool Init(string args) {
            base.Init(args);

            //Parse args
            var match = Regex.Match(args, ArgsPattern);

            //Check failure
            if (!match.Success) {
                return false;
            }

            //Initialize
            if (!float.TryParse(match.Groups["period"].Value, out float period)) {
                return false;
            }
            if (period < 1 || period > 720) {
                return false;
            }

            samplingPeriod = period;
            if (String.IsNullOrEmpty(FriendlyName))
                FriendlyName = $"XP: {(int)samplingPeriod}m";
            samples = new long[SampleSlots];

            return true;
        }
        public override string ToString() {
            return base.ToString() + $"{samplingPeriod}";
        }

        public override void TakeSample() {
            if (samples is null)
                samples = new long[SampleSlots];

            samples[Index] = CoreManager.Current.CharacterFilter.TotalXP;
            SamplesTaken++;
        }

    }
    #endregion

    #region Example of a component that calls render by itself/uses some alternative trigger like getting hit
    //public class EventCounter : IHudComponent {
    //    int namesClicked, vendorsApproached, timesHit;
    //    string afk = "", dropped = "";

    //    public override bool Init(string args) {
    //        CoreManager.Current.ChatNameClicked += Current_ChatNameClicked;
    //        CoreManager.Current.WorldFilter.ApproachVendor += WorldFilter_ApproachVendor;
    //        CoreManager.Current.CharacterFilter.ChangeVital += CharacterFilter_ChangeVital;
    //        CoreManager.Current.EchoFilter.ClientDispatch += EchoFilter_ClientDispatch;
    //        CoreManager.Current.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;
    //        if (String.IsNullOrEmpty(FriendlyName))
    //            FriendlyName = "EventCounter";
    //        return true;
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

    #region Untested expression that would request its own rendering
    /// <summary>
    /// Possible example of an expression that requests its own refreshes
    /// </summary>
    //public class RefreshingExpressionHudComponent : ExpressionHudComponent {
    //    DateTime lastRender = DateTime.MinValue;
    //    public override bool Init(string args) {
    //        CoreManager.Current.RenderFrame += Current_RenderFrame;
    //        return base.Init(args);
    //    }

    //    private void Current_RenderFrame(object sender, EventArgs e) {
    //        if ((DateTime.Now - lastRender).TotalMilliseconds < this.updateInterval)
    //            return;

    //        UtilityBeltPlugin.Instance.HudHost.RequestRender();
    //        lastRender = DateTime.Now;
    //    }

    //    public override void Dispose() {
    //        CoreManager.Current.RenderFrame -= Current_RenderFrame;
    //        base.Dispose();
    //    }
    //}

    #endregion
    #endregion

    public enum HudComponentType {
        Expression, Ex = Expression,
        ExperienceTracker, Xp = ExperienceTracker,
        //EventCounter, Ec = EventCounter,
        //RefreshingExpression, REx = Expression,
    }

    #region Factory
    public class HudComponentFactory {
        public static bool TryParseFromString(string argsWithType, out IHudComponent component, string name = "", bool silent = false) {
            component = null;
            var match = IHudComponent.ComponentRegex.Match(argsWithType);

            if (!match.Groups["type"].Value.EnumTryParse<HudComponentType>(out var componentType)) {
                if (!silent)
                    Logger.WriteToChat($"Invalid type of HUD component:\n/ub hud add <{ComponentTypes}> [args]");
                return false;
            }

            var header = IHudComponent.CreateHeader(componentType, name: name);

            return TryParseFromString(componentType, header + match.Groups["body"].Value, out component);
        }

        public static bool TryParseFromString(HudComponentType componentType, string args, out IHudComponent component, string name = "", bool silent = false) {
            component = null;

            switch (componentType) {
                case HudComponentType.Expression or HudComponentType.Ex:
                    component = new ExpressionHudComponent();
                    break;
                case HudComponentType.ExperienceTracker or HudComponentType.Xp:
                    component = new ExperienceStatistics();
                    break;
                //case HudComponentType.EventCounter or HudComponentType.Ec:
                //    component = new EventCounter();
                    break;
                //case HudComponentType or HudComponentType.REx:
                //    component = new RefreshingExpressionHudComponent();
                //    break;
            }

            return component.TryInitFromString(args);
        }
    }
    #endregion
}
