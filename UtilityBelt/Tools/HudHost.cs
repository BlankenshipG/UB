using Decal.Interop.Input;
using System;
using System.Drawing;
using System.Text.RegularExpressions;
using UtilityBelt.Lib;
using UBLoader.Lib.Settings;
using System.Collections.ObjectModel;
using System.Text;
using System.Linq;
using ObservableChange = System.Collections.Specialized.NotifyCollectionChangedAction;

namespace UtilityBelt.Tools {
    [Name("HudHost")]
    [Summary("HudHost creates and manages HUDs")]
    [FullDescription(@"todo")]
    public class HudHost : ToolBase {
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

        [Summary("Hud Components")]
        public readonly Setting<ObservableCollection<IHudComponent>> HudComponents = new Setting<ObservableCollection<IHudComponent>>(new ObservableCollection<IHudComponent>());
        #endregion // Config

        #region Commands
        const string CommandPattern = $@"^(?<command>add|clear|list|hide|show|toggle)(?<args>.+)?$";  //Should match HudHostCommand enum
        static string HostCommands = String.Join("|", Enum.GetNames(typeof(HudHostCommand)).OrderBy(x => x).ToArray()).ToLower();
        public static string ComponentTypes = String.Join("|", Enum.GetNames(typeof(HudComponentType)).OrderBy(x => x).ToArray()).ToLower();
        static string AddComponentPattern = $@"(?<type>{ComponentTypes})(\.(?<name>\w+))?(\s+(?<args>.+))?";

        [Summary("Manages HUD components.")]
        [Example("/ub hud add", "Lists the types of HUDs that may be added")]
        [Example("/ub hud ex getplayercoordinates[]", "Creates a HUD that displays the result of the getplayercoordinates[] expression")]
        [Example("/ub hud ex 60000 ustopen[]", "Opens your ust the first time the HUD renders every 60 seconds")]
        [Example("/ub hud ex.ust ustopen[]", "Opens your ust the first time the HUD renders every 60 seconds")]
        [Example("/ub hud list", "Lists all HUDs")]
        [Example("/ub hud hide", "Makes all HUDs hidden")]
        [Example("/ub hud show", "Makes all HUDs visible")]
        [Example("/ub hud toggle", "Toggles visibility of all HUDs")]
        [Example("/ub hud clear", "Clears all HUDs")]
        [Usage($"/ub hud <{CommandPattern}> [args]")]
        [CommandPattern("hud", CommandPattern)]
        public void HandleHudHostCommand(string command, Match args) {
            if (!args.Groups["command"].Value.EnumTryParse<HudHostCommand>(out var cmd)) {
                Logger.Debug("Error occured parsing command type for the HudHost.  CommandPattern should match the HudHostCommand enum.");
                Logger.WriteToChat($"Available /ub hud commands are: {HostCommands}");
                return;
            }

            var argsText = args.Groups["args"].Value.Trim();
            bool noArgs = String.IsNullOrEmpty(argsText);

            //Create filtered (IHudComp,index) based on args used by most commands
            var filter = HudComponents.Value.Select((c, index) => new { c, index })
                .Where(x => x.c.FriendlyName is null || x.c.FriendlyName.Contains(argsText, StringComparison.InvariantCultureIgnoreCase));
            if (cmd != HudHostCommand.Add) { 
                //Early quit if there aren't any HudComponents and one isn't being added
                if (filter.Count() == 0) {
                    Logger.WriteToChat($"There are currently no HUD components to {cmd}.");
                    return;
                }
            }
            
            switch (cmd) {
                case HudHostCommand.Add:
                    if (noArgs) {
                        Logger.WriteToChat($"Specify type of HUD component to add:\n/ub hud add {ComponentTypes} [args]");
                        return;
                    }

                    if (TryCreateHudComponentFromCommand(argsText, out var component)) {
                        HudComponents.Value.Add(component);  
                    }
                    break;
                case HudHostCommand.List:
                    Logger.WriteToChat($"Components {(String.IsNullOrEmpty(argsText) ? "" : " matching " + argsText)}:");
                    foreach (var comp in filter) {
                        Logger.WriteToChat($"Index {comp.index}\n  {comp.c.FriendlyName}\n  {HudComponents.Value[comp.index]}");
                    }
                    break;
                case HudHostCommand.Clear:
                    Logger.WriteToChat($"Clearing {filter.Count()} HUD components.");
                    foreach (var comp in filter.ToList()) {
                        RemoveHudComponent(comp.c);
                    }
                    break;

                case HudHostCommand.Hide:
                    Logger.WriteToChat($"Hiding {filter.Count()} HUD components.");
                    foreach (var comp in filter) {
                        HudComponents.Value[comp.index].Visible = false;
                    }
                    break;
                case HudHostCommand.Show:
                    Logger.WriteToChat($"Showing {filter.Count()} HUD components.");
                    foreach (var comp in filter) {
                        HudComponents.Value[comp.index].Visible = true;
                    }
                    break;
                case HudHostCommand.Enable:
                    Logger.WriteToChat($"Enabling {filter.Count()} HUD components.");
                    foreach (var comp in filter) {
                        HudComponents.Value[comp.index].Enabled= true;
                    }
                    break;
                case HudHostCommand.Disable:
                    Logger.WriteToChat($"Disabling {filter.Count()} HUD components.");
                    foreach (var comp in filter) {
                        HudComponents.Value[comp.index].Enabled = false;
                    }
                    break;
                case HudHostCommand.Toggle:
                    Logger.WriteToChat($"Toggling {filter.Count()} HUD components.");
                    foreach (var comp in filter) {
                        HudComponents.Value[comp.index].Visible = !HudComponents.Value[comp.index].Visible;
                        HudComponents.Value[comp.index].Enabled = !HudComponents.Value[comp.index].Enabled;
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

        public HudHost(UtilityBeltPlugin ub, string name) : base(ub, name) { }

        #region Enums
        //Enums used in regex and parsing commands
        enum HudHostCommand {
            List,
            Add,
            Clear,
            Toggle,
            Hide,
            Show,
            Enable,
            Disable,
        }
        #endregion

        #region HudHost Code
        //The command line creates components with a missing header and a different delimeter: <type> <bodyArgs>
        public bool TryCreateHudComponentFromCommand(string commandString, out IHudComponent component) {
            var match = Regex.Match(commandString, AddComponentPattern, RegexOptions.IgnoreCase);
            component = null;

            //Logger.WriteToChat("Trying to create component from command: " + commandString);
            if (!match.Groups["type"].Value.EnumTryParse<HudComponentType>(out var componentType)) {
                Logger.WriteToChat("Malformed HudComponentType in command: " + commandString);
                return false;
            }
            Logger.WriteToChat("Name found? " + match.Groups["name"].Value);
            Logger.WriteToChat($"Header:\n{IHudComponent.CreateHeader(componentType, name: match.Groups["name"].Value)}");
            var componentString = IHudComponent.CreateHeader(componentType, name: match.Groups["name"].Value) + match.Groups["args"].Value;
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

        //Find the first Component that matches the body of the HudComponent
        private void RemoveHudComponent(IHudComponent comp) {
            comp?.Dispose();
            HudComponents.Value.Remove(comp);
        }

        public override void Init() {
            base.Init();
            try {
                fontFace = UB.LandscapeMapView.view.MainControl.Theme.GetVal<string>("DefaultTextFontFace");
                fontWeight = UB.LandscapeMapView.view.MainControl.Theme.GetVal<int>("ViewTextFontWeight");
                font = new Font(fontFace, fontWeight);

                Enabled.Changed += HudHost_PropertyChanged;
                HudTextScale.Changed += HudHost_PropertyChanged;
                UB.Core.CharacterFilter.Logoff += CharacterFilter_Logoff;

                HudComponents.Value.CollectionChanged += HudComponents_CollectionChanged;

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

                RecreateComponents();
                Render();
                return;
            }

            if (drawTimer != null)
                drawTimer.Stop();
            ClearHud();
            drawTimer = null;
        }

        //Recreate components from a stored component string?  Hack for serialization issues
        private void RecreateComponents() {
            for (var i = 0; i < HudComponents.Value.Count; i++) {
                var comp = HudComponents.Value[i];
                if (TryCreateHudComponent(comp.ComponentString, out var newComp)) {
                    HudComponents.Value[i] = newComp;
                    comp.Dispose();
                }
                else {
                    Logger.WriteToChat($"Failed to create component:\n  {comp}");
                }
            }
        }
        #endregion

        #region Event Handlers
        private void CharacterFilter_Logoff(object sender, Decal.Adapter.Wrappers.LogoffEventArgs e) {
            //Make sure rendering isn't done?  Was getting occasional DX9 errors
            loggingOff = true;
            hud.Dispose();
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
        #endregion // Event Handlers

        #region Hud Rendering
        internal void CreateHud() {
            try {
                if (hud == null) {
                    hud = UB.Huds.CreateHud(HudX, HudY, MIN_HUD_WIDTH, MIN_HUD_HEIGHT);
                    hud.OnRender += Hud_OnRender;
                    hud.OnMove += Hud_OnMove;
                    hud.OnClose += Hud_OnClose;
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
            hud.Dispose();
            hud = null;
        }

        //Used by other tools/components to request rendering
        public void RequestRender() {
            Render();
        }
        private void HudComponents_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            try {
                //string componentString = e.Action switch {
                //    ObservableChange.Add => e.NewItems[0].ToString(),
                //    ObservableChange.Remove => e.OldItems[0].ToString(),
                //    ObservableChange.Replace => e.OldItems[0].ToString() + "\n-->" +
                //                   e.NewItems is null ? "<null>" : e.NewItems[0].ToString(),
                //    ObservableChange.Reset => e.OldItems is null ? "<null>" : e.OldItems[0].ToString() + "\n-->" +
                //                   e.NewItems is null ? "<null>" : e.NewItems[0].ToString(),
                //    _ => null
                //};
                //int index = e.Action switch {
                //    ObservableChange.Add => e.NewStartingIndex,
                //    ObservableChange.Remove => e.OldStartingIndex,
                //    ObservableChange.Replace => e.OldStartingIndex,// * 1000000 + e.NewStartingIndex,  //Just used for debug.
                //    ObservableChange.Reset => e.OldStartingIndex,// * 1000000 + e.NewStartingIndex,
                //    _ => -1
                //};
                //Logger.WriteToChat($"Observable Change {e.Action}:\n  {index} - {componentString}");
                return;
                switch (e.Action) {
                    case ObservableChange.Replace:
                    case ObservableChange.Remove:
                        ((IHudComponent)e.OldItems[0])?.Dispose();
                        break;
                    case ObservableChange.Reset:
                        break;
                }
                Render();
            }
            catch (Exception ex) { Logger.LogException(ex); }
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
                var size = font.MeasureString(text);
                int width = (int)(size.Width * HudTextScale.Value);
                int height = (int)(size.Height * HudTextScale.Value);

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

            HudComponents.Value.CollectionChanged -= HudComponents_CollectionChanged;

            foreach (var component in HudComponents.Value) {
                component.Dispose();
            }

            if (drawTimer != null) drawTimer.Stop();
            if (hud != null) {
                hud.OnRender -= Hud_OnRender;
                hud.OnMove -= Hud_OnMove;
                hud.OnClose -= Hud_OnClose;
                hud.Dispose();
            }
        }
    }
}
