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
using static UtilityBelt.Tools.HudHost;
using System.Reflection;

namespace UtilityBelt.Tools {
    [Name("HudHost")]
    [Summary("todo")]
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
        private bool _suppressHudObserve;                   //Prevents the observable collection from raising events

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

        [Summary("Custom")]
        public readonly Setting<ObservableCollection<IHudComponent>> Rules = new Setting<ObservableCollection<IHudComponent>>(new ObservableCollection<IHudComponent>());


        //[Summary("Persistent Components?")]
        //public readonly HudComponent<ObservableCollection<IHudComponent>> Components = new HudComponent<ObservableCollection<IHudComponent>>(new ObservableCollection<IHudComponent>());

        [Summary("String representation of HUD Components used for serialization")]
        public readonly Setting<ObservableCollection<string>> HudComponents = new Setting<ObservableCollection<string>>(new ObservableCollection<string>());
        private void HudComponents_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            if (_suppressHudObserve) {
                Logger.WriteToChat("Skipping change: " + e.Action);
                return;
            }

            try {
                string componentString = e.Action switch {
                    ObservableChange.Add => e.NewItems[0].ToString(),
                    ObservableChange.Remove => e.OldItems[0].ToString(),
                    ObservableChange.Replace => e.OldItems[0].ToString() + "\n-->" +
                                   e.NewItems is null ? "<null>" : e.NewItems[0].ToString(),
                    ObservableChange.Reset => e.OldItems is null ? "<null>" : e.OldItems[0].ToString() + "\n-->" +
                                   e.NewItems is null ? "<null>" : e.NewItems[0].ToString(),
                    _ => null
                };
                int index = e.Action switch {
                    ObservableChange.Add => e.NewStartingIndex,
                    ObservableChange.Remove => e.OldStartingIndex,
                    ObservableChange.Replace => e.OldStartingIndex,// * 1000000 + e.NewStartingIndex,  //Just used for debug.
                    ObservableChange.Reset => e.OldStartingIndex,// * 1000000 + e.NewStartingIndex,
                    _ => -1
                };
                Logger.WriteToChat($"Observable Change {e.Action}:\n  {index} - {componentString}");

                switch (e.Action) {
                    case ObservableChange.Add:
                        //Remove component added if it can't make a HudComponent
                        //Todo: make sure removal logic works
                        if (!TryCreateHudComponent(componentString, out IHudComponent component)) {
                            Logger.WriteToChat($"Failed to add item:\n  {componentString}\nRemoving:\n  {HudComponents.Value[index]}");
                            HudComponents.Value.RemoveAt(index);
                            return;
                        }
                        AddHudComponent(component);
                        break;

                    case ObservableChange.Remove:
                        Logger.WriteToChat($"Trying to remove item at {index} ({HudComponents.Value.Count} HC | {Components.Count} C):\n  {componentString}");
                        
                        //Being safe by removing component ToString instead of index
                        //TryCreateHudComponent(componentString, out C)
                        var comp = Components.Where(x => x.ToString() == componentString).FirstOrDefault();
                        Logger.WriteToChat($"--Component is {(comp is null ? "null" : comp.ToString())}");
                        if (!Components.Remove(comp)) {
                            Logger.WriteToChat($"Failed to find item to remove from {index} ({HudComponents.Value.Count} HC | {Components.Count} C):\n  {componentString}");

                            foreach(var c in Components) {
                                Logger.WriteToChat($"{(componentString == c.ToString() ? "==" : "!=")}  {c.ToString()}");
                            }
                            return;
                        }
                        //Dispose component if successfully removed
                        comp.Dispose();
                        break;

                    case ObservableChange.Replace:
                        //Todo: figure how changing hud components update themselves?
                        //For now, compare and ignore if they're the same, otherwise update based on the IHudComponent
                        Logger.WriteToChat($"Observable Change {e.Action}:\n  {index} - {componentString}");
                        if(e.OldItems[0].ToString() != e.NewItems[0].ToString()) {
                            Logger.WriteToChat($"Updated stored Component:\n  {e.OldItems[0].ToString()}\n-->{e.NewItems[0].ToString()}");
                            HudComponents.Value[index] = e.NewItems[0].ToString();
                        }
                        break;

                    case ObservableChange.Reset:
                        //Not used, but if HudComponents is cleared, clear/dispose all components
                        foreach (var c in Components)
                            c.Dispose();
                        Components.Clear();
                        break;
                }

                Render();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion // Config

        #region Commands
        const string CommandPattern = $@"^(?<command>add|clear|list|hide|show|toggle|tc|te)(?<args>.+)?$";  //Should match HudHostCommand enum
        static string HostCommands = String.Join("|", Enum.GetNames(typeof(HudHostCommand)).OrderBy(x => x).ToArray()).ToLower();
        public static string ComponentTypes = String.Join("|", Enum.GetNames(typeof(HudComponentType)).OrderBy(x => x).ToArray()).ToLower();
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

            //Create filtered (IHudComp,index) based on args used by most commands
            var filter = Components.Select((c, index) => new { c, index }).Where(x => x.c.Name is null || x.c.Name.Contains(argsText));
            if (cmd != HudHostCommand.TC && cmd != HudHostCommand.TE &&
                cmd != HudHostCommand.Add) {
                //Early quit if there aren't any HudComponents and one isn't being added
                if (filter.Count() == 0) {
                    Logger.WriteToChat($"There are currently no HUD components to {cmd}.");
                    return;
                }
            }
            //Check for issues between strings/comps
            if (Components.Count != HudComponents.Value.Count) {
                Logger.WriteToChat($"Components do not match HudComponents: {filter.Count()} -- {HudComponents.Value.Count}");
                //Todo: decide about reconstructing?
                RebuildHudComponents();
                return;
            }

            switch (cmd) {
                case HudHostCommand.TC:
                    //var sf = new Lib.Settings.SettingsForm(HudComponents, new VirindiViewService.Controls.HudFixedLayout());
                    //sf.draw
                    //UtilityBeltPlugin.Instance.MainView
                    HudComponents.Value.Clear();
                    Components.Clear();
                    break;
                case HudHostCommand.TE:
                    HudComponents.Value.Add("V:Ex:test");
                    HudComponents.Value.Add("V:Ex:testing");
                    HudComponents.Value.Remove("V:Ex:test");
                    HudComponents.Value.Clear();
                    break;

                case HudHostCommand.Add:
                    if (noArgs) {
                        Logger.WriteToChat($"Specify type of HUD component to add:\n/ub hud add {ComponentTypes} [args]");
                        return;
                    }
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
                    foreach (var comp in filter.ToList()) {
                        RemoveHudComponent(comp.c);
                    }
                    break;

                case HudHostCommand.Hide:
                    Logger.WriteToChat($"Hiding {filter.Count()} HUD components.");
                    foreach (var comp in filter) {
                        Components[comp.index].Visible = false;
                    }
                    break;
                case HudHostCommand.Show:
                    Logger.WriteToChat($"Showing {filter.Count()} HUD components.");
                    foreach (var comp in filter) {
                        Components[comp.index].Visible = true;
                    }
                    break;
                case HudHostCommand.Toggle:
                    Logger.WriteToChat($"Toggling visibility of {filter.Count()} HUD components.");
                    foreach (var comp in filter) {
                        Components[comp.index].Visible = !Components[comp.index].Visible;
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
            TC, TE,
            //Enable,
            //Disable,
        }

        #endregion

        #region HudHost Code
        public void AddHudComponent(IHudComponent component) {
            Logger.WriteToChat($"Adding new {component.GetType().Name}.");
            Components.Add(component);
            //Render();   //Todo: Decide on rendering on add/remove?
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
        private void RemoveHudComponentByName(string name) {
            var comp = Components.Select((c, i) => new { c, i }).FirstOrDefault(x => x.c.Name == name);

            if (comp is null) {
                Logger.WriteToChat($"No HUD component found matching {name}.");
                return;
            }

            Logger.WriteToChat($"Removing {comp.c.GetType().Name} at index {comp.i}:\n  {comp.c.Name}\n  {comp.c.ToString()}");
            RemoveHudComponent(comp.c);
        }
        //Find the first Component that matches the body of the HudComponent
        private void RemoveHudComponent(IHudComponent comp) {
            //int index = Components.IndexOf(comp);
            //if (index < 0) {
            //    Logger.WriteToChat($"Component {comp.GetType().Name} not found in Hud :\n  {comp.Name}\n  {comp.ToString()}.");
            //    return;
            //}
            //Logger.WriteToChat($"Removing {comp.GetType().Name} at index {index}:\n  {comp.Name}\n  {comp.ToString()}");
            ////RemoveHudComponent(index);

            var bodyMatch = HudComponents.Value.Where(x => x.Contains(comp.Body)).FirstOrDefault();
            _suppressHudObserve = true;
            comp.Dispose();
            Components.Remove(comp);
            if (!HudComponents.Value.Remove(bodyMatch)) 
                Logger.WriteToChat($"Failed to find match for component with body:\n  {comp.Body}");

            _suppressHudObserve = false;
        }
        //private void RemoveHudComponent(int index) {
        //    if (index < 0 || index >= HudComponents.Value.Count) {
        //        Logger.WriteToChat($"Trying to remove out of range HudComponent: {index}/{HudComponents.Value.Count}");
        //        return;
        //    }
        //    HudComponents.Value.RemoveAt(index);
        //}

        private void RebuildHudComponents() {
            //Clean up
            foreach (var comp in Components)
                comp.Dispose();
            Components.Clear();
            //Rebuild
            foreach (var compString in HudComponents.Value) {
                if (TryCreateHudComponent(compString, out var comp))
                    AddHudComponent(comp);
                else
                    Logger.WriteToChat($"Unable to load component: {compString}");
            }
            Render();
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

                RebuildHudComponents();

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

            //Stop mirroring and make sure all IHudComponents are serialized/disposed
            HudComponents.Value.CollectionChanged -= HudComponents_CollectionChanged;
            HudComponents.Value.Clear();
            foreach (var component in Components) {
                HudComponents.Value.Add(component.ToString());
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

    #region Extensions
    //public static class HudExtentions {
    //    //https://stackoverflow.com/questions/7714022/how-to-get-a-string-width
    //    public static Size GetStringDimensions(this Font font, string text) => TextRenderer.MeasureText(text, font);
    //    //Alternative approach.  Above failed with spaces.  Both give the same value when tested.
    //    static Graphics fontGraphics = Graphics.FromImage(new Bitmap(1, 1));
    //    public static SizeF MeasureString(this Font font, string text) => fontGraphics.MeasureString(text, font);

    //    //Enum conversion based on https://stackoverflow.com/questions/12828443/net-3-5-doesnt-have-enum-tryparse-how-to-safely-parse-string-to-enum-then?noredirect=1&lq=1
    //    public static bool EnumTryParse<T>(this string strType, out T result) {
    //        string strTypeFixed = strType.Replace(' ', '_');
    //        if (Enum.IsDefined(typeof(T), strTypeFixed)) {
    //            result = (T)Enum.Parse(typeof(T), strTypeFixed, true);
    //            return true;
    //        }
    //        else {
    //            foreach (string value in Enum.GetNames(typeof(T))) {
    //                if (value.Equals(strTypeFixed, StringComparison.OrdinalIgnoreCase)) {
    //                    result = (T)Enum.Parse(typeof(T), value);
    //                    return true;
    //                }
    //            }
    //            result = default(T);
    //            return false;
    //        }
    //    }

    //    public static bool TryParse<TEnum>(this string value, out TEnum result)
    //where TEnum : struct, IConvertible {
    //        var retValue = value == null ?
    //                    false :
    //                    Enum.IsDefined(typeof(TEnum), value);
    //        result = retValue ?
    //                    (TEnum)Enum.Parse(typeof(TEnum), value) :
    //                    default(TEnum);
    //        return retValue;
    //    }
    //}
    #endregion
}
