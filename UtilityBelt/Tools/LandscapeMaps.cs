using Decal.Adapter;
using Microsoft.DirectX;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Dungeon;
using UtilityBelt.Lib.Maps;
using UtilityBelt.Lib.Maps.Markers;
using UtilityBelt.Lib.Settings;
using VirindiViewService;
using VirindiViewService.Controls;
using UBLoader.Lib.Settings;
using ContextMenu = UtilityBelt.Lib.ContextMenu;
using UBCommon.Data;
using UBCommon.Lib.Data;
using UBNetworking.Messages;
using UBNetworking.Lib;
using UBCommon.Enums;
using UBCommon.Lib.UtilityBelt.Lib;
using UBCommon.Models;
using Vector3 = Microsoft.DirectX.Vector3;

namespace UtilityBelt.Tools {
    [Name("LandscapeMaps")]
    [Summary("Provides a landscape map with markers for points of interest")]
    [FullDescription(@"Click the map looking icon under the main utility belt icon in the VVS bar to show.  You can click the ""Follow"" button to make the map stick to your character position. Click and dragging on the map pans, and changes to manual positioning.  Scroll wheel changes the zoom level.")]
    public class LandscapeMaps : ToolBase {
        private DxTexture mapTexture = null;
        private DxTexture playerArrowTexture = null;
        private DxHud hud = null;

        private double maxCoord = 102.1;
        private bool needsRedraw = true;
        
        private bool isFollowingCharacter = false;
        private double mapTextureStartOffsetX;
        private double mapTextureStartOffsetY;
        private int dragStartX;
        private int dragStartY;
        private bool isPanning = false;
        private string fontFace;
        private int fontWeight;
        private bool hasContextMenuOpen = false;

        public Lib.ContextMenu OpenContextMenu { get; private set; }
        private Font contextMenuFont;

        private double mapTextureOffsetX;
        private double mapTextureOffsetY;

        private double scale {
            get { return Math.Pow(1.5, zoom * 12f) - 0.8f; }
        }

        private double _zoom = 0.04;
        private int lastMouseX;
        private int lastMouseY;
        private double zoomTarget;
        private HudButton followButton;
        private HudButton toHereButton;
        private HudButton fromHereButton;
        private HudTextBox toTextField;
        private HudTextBox fromTextField;
        private HudTabView mapNotebook;
        private HudTextBox searchTextField;
        private HudList searchResultsList;
        private HudList routeResultsList;
        private HudButton findRouteButton;
        private HudButton copyRouteButton;
        private double lastHeading;
        private int lastPlayerHudY;
        private int lastPlayerHudX;
        private DxTexture horizontalBorderTexture;
        private int coordinateBorderWidth;
        private DxTexture verticalBorderTexture;

        private Dictionary<string, DxTexture> _CoordsfontCache = new Dictionary<string, DxTexture>();
        private DateTime lastDraw;
        private TimeSpan mapUpdateInterval = TimeSpan.FromMilliseconds(1000 / 30);
        private LandscapeMarkers markerData = null;
        private Dictionary<LandscapeMarkers.MarkerType, DxTexture> markerCache = new Dictionary<LandscapeMarkers.MarkerType, DxTexture>();
        private EmuContentStore contentStore = null;

        private int StartLocationIcon = 0x060011F7;
        private int EndLocationIcon = 0x060011F9;

        private UBCommon.Models.Frame StartLocation = new UBCommon.Models.Frame();
        private UBCommon.Models.Frame EndLocation = new UBCommon.Models.Frame();

        private double centerX { get { return mapTextureOffsetX * scale; } }
        private double centerY { get { return mapTextureOffsetY * scale; } }

        private ContextMenu landscapeContextMenu;

        private double zoom {
            get { return _zoom; }
            set { _zoom = Math.Max(Math.Min(value, 1), 0); }
        }

        /// <summary>
        /// the left x value of the map texture, relative to the top left of the hud
        /// </summary>
        private double canvasLeft {
            get {
                if (hud == null || hud.Texture == null)
                    return 0;
                return -(centerX - (hud.Texture.Width / 2));
            }
        }

        /// <summary>
        /// the right x value of the map texture, relative to the top left of the hud
        /// </summary>
        private double canvasRight {
            get {
                if (hud == null || hud.Texture == null)
                    return 0;
                return canvasLeft + (mapTexture.Width * scale);
            }
        }

        /// <summary>
        /// the top y value of the map texture, relative to the top left of the hud
        /// </summary>
        private double canvasTop {
            get {
                if (hud == null || hud.Texture == null)
                    return 0;
                return -(centerY - (hud.Texture.Height / 2));
            }
        }

        /// <summary>
        /// the bottom y value of the map texture, relative to the top left of the hud
        /// </summary>
        private double canvasBottom {
            get {
                if (hud == null || hud.Texture == null)
                    return 0;
                return canvasTop + (mapTexture.Height * scale);
            }
        }
        
        private PointF minVisibleCoords { get { return HudToCoordinates(0, 0); } }
        private PointF maxVisibleCoords { get { return HudToCoordinates(hud.Texture.Width, hud.Texture.Height); } }

        public WaypointRoute CurrentRoute { get; private set; }

        #region Config
        [Summary("Enabled")]
        public readonly Setting<bool> Enabled = new Setting<bool>(true);

        [Summary("Map opacity")]
        public readonly Setting<int> Opacity = new Setting<int>(16);

        [Summary("Map Window X")]
        public readonly CharacterState<int> MapWindowX = new CharacterState<int>(40);

        [Summary("Map Window Y")]
        public readonly CharacterState<int> MapWindowY = new CharacterState<int>(200);

        [Summary("Map Window width")]
        public readonly CharacterState<int> MapWindowWidth = new CharacterState<int>(320);

        [Summary("Map Window height")]
        public readonly CharacterState<int> MapWindowHeight = new CharacterState<int>(280);
        #endregion // Config

        public LandscapeMaps(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();
            followButton = (HudButton)UB.LandscapeMapView.view["FollowCharacter"];
            toHereButton = (HudButton)UB.LandscapeMapView.view["ToHere"];
            fromHereButton = (HudButton)UB.LandscapeMapView.view["FromHere"];
            toTextField = (HudTextBox)UB.LandscapeMapView.view["ToText"];
            fromTextField = (HudTextBox)UB.LandscapeMapView.view["FromText"];
            mapNotebook = (HudTabView)UB.LandscapeMapView.view["MapNotebook"];
            searchTextField = (HudTextBox)UB.LandscapeMapView.view["SearchText"];
            searchResultsList = (HudList)UB.LandscapeMapView.view["SearchResultsList"];
            routeResultsList = (HudList)UB.LandscapeMapView.view["RouteResultsList"];
            findRouteButton = (HudButton)UB.LandscapeMapView.view["FindRoute"];
            copyRouteButton = (HudButton)UB.LandscapeMapView.view["CopyRoute"];

            landscapeContextMenu = new ContextMenu() {
                Title = "0.000s, 0.000w",
                MenuItems = new List<Lib.ContextMenu.ContextMenuItem>() {
                    new Lib.ContextMenu.ContextMenuItem() {
                        Text = "Point Arrow here",
                        Icon = 0x06002404,
                        ClickHandler = (UBCommon.Models.Frame coords) => {
                            UtilityBeltPlugin.Instance.Arrow.PointTo(coords.EW, coords.NS, "Map Target");
                            Logger.WriteToChat($"Point Arrow: {coords}");
                            return true;
                        }
                    },
                    new Lib.ContextMenu.ContextMenuItem() {
                        Text = "Start Route here",
                        Icon = 0x060011F7,
                        ClickHandler = (UBCommon.Models.Frame coords) => {
                            SetStartLocation(coords.ToCoordinatesString(4));
                            return true;
                        }
                    },
                    new Lib.ContextMenu.ContextMenuItem() {
                        Text = "End Route here",
                        Icon = 0x060011F9,
                        ClickHandler = (UBCommon.Models.Frame coords) => {
                            SetEndLocation(coords.ToCoordinatesString(4));
                            return true;
                        }
                    }
                }
            };

            followButton.Hit += FollowButton_Hit;
            toHereButton.Hit += ToHereButton_Hit;
            fromHereButton.Hit += FromHereButton_Hit;
            mapNotebook.OpenTabChange += MapNotebook_OpenTabChange;
            searchTextField.KeyEvent += SearchTextField_KeyEvent;
            findRouteButton.Hit += FindRouteButton_Hit;
            copyRouteButton.Hit += CopyRouteButton_Hit;

            fontFace = UB.LandscapeMapView.view.MainControl.Theme.GetVal<string>("DefaultTextFontFace");
            fontWeight = UB.LandscapeMapView.view.MainControl.Theme.GetVal<int>("ViewTextFontWeight");
            contextMenuFont = new Font(UtilityBeltPlugin.Instance.LandscapeMapView.view.MainControl.Theme.GetVal<string>("DefaultTextFontFace"), 9f);

            UB.LandscapeMapView.view.VisibleChanged += View_VisibleChanged;
            Enabled.Changed += LandscapeMaps_PropertyChanged;
            UB.LandscapeMapView.view.ShowInBar = Enabled;
        }

        #region event handlers
        private void LandscapeMaps_PropertyChanged(object sender, SettingChangedEventArgs e) {
            if (e.PropertyName == "Enabled") {
                if (!Enabled)
                    UB.LandscapeMapView.view.Visible = false;
                UB.LandscapeMapView.view.ShowInBar = Enabled;
            }
        }

        private void View_VisibleChanged(object sender, EventArgs e) {
            try {
                //var renderContainer = UB.LandscapeMapView.view["LandscapeMapsRenderContainer"];
                if (Enabled && UB.LandscapeMapView.view.Visible) {
                    LoadResources();

                    UB.LandscapeMaps.CreateHud();

                    //renderContainer.MouseEvent += LandscapeMaps_MouseEvent;
                    UB.Core.RenderFrame += Core_RenderFrame;

                    HudView.FocusChanged += HudView_FocusChanged;
                    UB.Core.RegionChange3D += Core_RegionChange3D;
                    CoreManager.Current.WindowMessage += Core_WindowMessage;
                    UB.Networking.AddMessageHandler<RouteResponse>(Handle_RouteResponse);
                }
                else {
                    //renderContainer.MouseEvent -= LandscapeMaps_MouseEvent;
                    UB.Core.RenderFrame -= Core_RenderFrame;

                    HudView.FocusChanged -= HudView_FocusChanged;
                    UB.Core.RegionChange3D -= Core_RegionChange3D;
                    CoreManager.Current.WindowMessage -= Core_WindowMessage;
                    UB.Networking.RemoveMessageHandler<RouteResponse>(Handle_RouteResponse);
                    UB.LandscapeMaps.ClearHud();
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void MapNotebook_OpenTabChange(object sender, EventArgs e) {
            try {
                CreateHud();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void FindRouteButton_Hit(object sender, EventArgs e) {
            try {
                waitingForRoute = true;
                FindRoute();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void CopyRouteButton_Hit(object sender, EventArgs e) {
            if (CurrentRoute != null) {
                Clipboard.SetText(RouteToString(CurrentRoute, true));
                Logger.WriteToChat($"Copied current route to clipboard");
            }
            else {
                Logger.Error($"No Route active!");
            }
        }

        private void FindRoute() {
            var start = UBCommon.Models.Frame.FromString(fromTextField.Text);
            var end = UBCommon.Models.Frame.FromString(toTextField.Text);
            UB.Networking.SendObject(new RouteRequest() {
                Id = __route_id++,
                StartFrame = start,
                EndFrame = end,
                Level = UB.Core.CharacterFilter.Level,
                QuestFlags = UB.QuestTracker.questFlags.Values.Select(f => f.Key).ToList()
            }, new MessageHeader() {
                Flags = MessageHeaderFlags.MessageToServer
            });
            Logger.WriteToChat($"Searching for route from {start} to {end}");
        }

        List<BaseMarker> pathmarkers = new List<BaseMarker>();

        public string RouteToString(WaypointRoute route, bool shortVersion = false) {
            var pathStrs = new List<string>();
            Waypoint prevNode = route.Waypoints.First();
            for (var i = 0; i < route.Waypoints.Count; i++) {
                var node = route.Waypoints[i];
                if (node.WaypointType == WaypointType.UseObject || node.WaypointType == WaypointType.UsePortal || node.WaypointType == WaypointType.UseNPC || node.WaypointType == WaypointType.UseVendor) {
                    if (shortVersion) {
                        pathStrs.Add($"Use: {node.Name} @ {node.Frame}");
                    }
                    else {
                        if (prevNode.Frame.LocationType == LocationType.Dungeon) {
                            pathStrs.Add($"- Run to: {node.Frame}");
                            pathStrs.Add($"- Use Portal: {node.Name}");
                        }
                        else {
                            pathStrs.Add($"- Run to: {node.Frame}");
                            pathStrs.Add($"- Use Portal: {node.Name}");
                        }
                    }
                }
                else if (node.Frame.LocationType == LocationType.Dungeon && prevNode.Frame.LocationType != LocationType.Dungeon) {
                    if (shortVersion)
                        continue;
                    else
                        pathStrs.Add($"- Enter Dungeon: {node.Frame.DungeonName}");
                }
                else if (node.Frame.LocationType == LocationType.Landscape) {
                    if (i != route.Waypoints.Count - 1 && route.Waypoints[i + 1].Frame.LocationType == LocationType.Landscape) {
                        prevNode = node;
                        continue;
                    }
                    if (shortVersion) {
                        pathStrs.Add($"{node.Frame}");
                    }
                    else {
                        pathStrs.Add($"- Run To: {node.Frame}");
                    }
                }
                prevNode = node;
            }

            return string.Join((shortVersion ? " -> " : "\n"), pathStrs.ToArray());
        }

        private void Handle_RouteResponse(MessageHeader header, RouteResponse res) {
            try {
                foreach (var m in pathmarkers)
                    m.Dispose();

                pathmarkers.Clear();
                CurrentRoute = res.Route;

                if (res.Route.Status != WaypointRouteStatus.Success) {
                    Logger.Error($"Routing Error: {res.Route.Status}");
                    return;
                }

                Waypoint prevNode = res.Route.Waypoints.First();
                for (var i = 1; i < res.Route.Waypoints.Count; i++) {
                    var node = res.Route.Waypoints[i];
                    var color = prevNode.WaypointType == WaypointType.UsePortal ? Color.Purple : Color.Red;
                    var m = new LineMarker(prevNode.Frame.EW, prevNode.Frame.NS, node.Frame.EW, node.Frame.NS, color, 3);
                    var q = new LineMarker(node.Frame.EW, node.Frame.NS, node.Frame.EW + 0.02, node.Frame.NS + 0.02, Color.Blue, 6);
                    pathmarkers.Add(m);
                    AddMarker(m);
                    pathmarkers.Add(q);
                    AddMarker(q);
                    prevNode = node;
                }

                routeResultsList.ClearRows();
                var routeString = RouteToString(res.Route, false);
                var pathStrs = routeString.Split('\n');
                foreach (var ps in pathStrs) {
                    var row = routeResultsList.AddRow();
                    ((HudStaticText)row[0]).Text = ps;
                }

                Logger.WriteToChat("Route: " + RouteToString(res.Route, true));
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void SearchTextField_KeyEvent(object sender, ControlKeyEventArgs e) {
            if (e.EventType == ControlKeyEventArgs.KeyEventType.KeyUp) {
                searchResultsList.ClearRows();
                foreach (var portal in contentStore.Portals) {
                    if (portal.TravelType != UBCommon.Enums.PortalTravelType.LandscapeToLandscape)
                        continue;

                    if (portal.Name.ToLower().Contains(searchTextField.Text.ToLower())) {
                        var insertIndex = 0;
                        for (var i = 0; i < searchResultsList.RowCount; i++) {
                            if (((HudStaticText)(((HudList.HudListRowAccessor)searchResultsList[i])[1])).Text.ToLower().CompareTo(portal.Name.ToLower()) >= 0) {
                                insertIndex = i;
                                break;
                            }
                        }
                        var row = searchResultsList.InsertRow(insertIndex);

                        ((HudPictureBox)row[0]).Image = 0x0600106B;
                        ((HudStaticText)row[1]).Text = portal.Name;
                        ((HudPictureBox)row[2]).Image = StartLocationIcon; // Start
                        ((HudPictureBox)row[3]).Image = EndLocationIcon; // End
                    }
                }
                foreach (var dungeonName in UBCommon.Data.DungeonsNames.DungeonNames.Values) {
                    if (dungeonName.ToLower().Contains(searchTextField.Text.ToLower())) {
                        var insertIndex = 0;
                        for (var i = 0; i < searchResultsList.RowCount; i++) {
                            if (((HudStaticText)(((HudList.HudListRowAccessor)searchResultsList[i])[1])).Text.ToLower().CompareTo(dungeonName.ToLower()) >= 0) {
                                insertIndex = i;
                                break;
                            }
                        }
                        var row = searchResultsList.InsertRow(insertIndex);

                        ((HudPictureBox)row[0]).Image = 0x06001412;
                        ((HudStaticText)row[1]).Text = dungeonName;
                        ((HudPictureBox)row[2]).Image = StartLocationIcon; // Start
                        ((HudPictureBox)row[3]).Image = EndLocationIcon; // End
                    }
                }
            }
        }

        private void FromHereButton_Hit(object sender, EventArgs e) {
            try {
                SetStartLocation(GetCurrentLocationString());
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void ToHereButton_Hit(object sender, EventArgs e) {
            try {
                SetEndLocation(GetCurrentLocationString());
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private string GetCurrentLocationString() {
            // todo: move this to ubcommon.Coordinates
            if (DungeonsNames.DungeonNames.ContainsKey((uint)UB.Core.Actions.Landcell >> 16)) {
                var phys = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
                return $"0x{(uint)UB.Core.Actions.Landcell:X8} [{phys.X}, {phys.Y}, {phys.Z}]";
            }
            else {
                var coords = Coordinates.Me;
                return coords.ToString(4);
            }
        }

        private void Core_WindowMessage(object sender, WindowMessageEventArgs e) {
            var mousePos = new Point(e.LParam);
            var relPos = new Point(mousePos.X - hud.Location.X, mousePos.Y - hud.Location.Y);

            switch (e.Msg) {
                case 0x0201: // WM_LBUTTONDOWN
                    if ((mousePos.X < hud.Location.X || mousePos.X > hud.Location.X + hud.Texture.Width || mousePos.Y < hud.Location.Y || mousePos.Y > hud.Location.Y + hud.Texture.Height))
                        return;
                    if (MouseIsOverContextMenu(relPos)) {
                        return;
                    }

                    CloseContextMenu();

                    mapTextureStartOffsetX = mapTextureOffsetX;
                    mapTextureStartOffsetY = mapTextureOffsetY;
                    dragStartX = relPos.X;
                    dragStartY = relPos.Y;
                    isFollowingCharacter = false;
                    hud.ZPriority = 1;

                    if ((Control.ModifierKeys & Keys.Shift) == Keys.Shift) {
                        //isRotating = true;
                        //rotationStart = mapRotation;
                    }
                    else {
                        isPanning = true;
                    }
                    needsRedraw = true;
                    break;

                case 0x0202: //WM_LBUTTONUP
                    if (MouseIsOverContextMenu(relPos)) {
                        if (OpenContextMenu.HandleClick(new Point(relPos.X - OpenContextMenu.X, relPos.Y - OpenContextMenu.Y))) {
                            CloseContextMenu();
                        }
                        return;
                    }
                    isPanning = false;
                    needsRedraw = true;
                    break;

                case 0x0204: //WM_RBUTTONDOWN
                    if (!MouseIsOverContextMenu(relPos)) {
                        CloseContextMenu();
                        return;
                    }

                    break;

                case 0x0205: // WM_RBUTTONUP
                    if ((mousePos.X < hud.Location.X || mousePos.X > hud.Location.X + hud.Texture.Width || mousePos.Y < hud.Location.Y || mousePos.Y > hud.Location.Y + hud.Texture.Height))
                        return;
                    if (MouseIsOverContextMenu(relPos)) {
                        return;
                    }

                    CloseContextMenu();

                    var hudCoords = HudToCoordinates(mousePos.X - hud.Location.X, mousePos.Y - hud.Location.Y);
                    landscapeContextMenu.Title = $"{Math.Abs(hudCoords.Y).ToString("F3")}{(hudCoords.Y >= 0 ? "N" : "S")}, {Math.Abs(hudCoords.X).ToString("F3")}{(hudCoords.X >= 0 ? "E" : "W")}";

                    landscapeContextMenu.Frame = UBCommon.Models.Frame.FromString($"{Math.Abs(hudCoords.Y).ToString("F5")}{(hudCoords.Y >= 0 ? "N" : "S")}, {Math.Abs(hudCoords.X).ToString("F5")}{(hudCoords.X >= 0 ? "E" : "W")}");
                    OpenContextWindow(relPos.X, relPos.Y, landscapeContextMenu);
                    break;

                case 0x0200: // WM_MOUSEMOVE 
                    lastMouseX = relPos.X;
                    lastMouseY = relPos.Y;
                    if (MouseIsOverContextMenu(relPos)) {
                        OpenContextMenu.HandleMouseOver(new Point(relPos.X - OpenContextMenu.X, relPos.Y - OpenContextMenu.Y));
                        return;
                    }
                    if (isPanning) {
                        var angle = -(Math.Atan2(relPos.Y - dragStartY, dragStartX - relPos.X) * 180.0 / Math.PI);
                        var distance = Math.Sqrt(Math.Pow(dragStartX - relPos.X, 2) + Math.Pow(dragStartY - relPos.Y, 2));
                        var np = Util.MovePoint(new PointF((float)mapTextureStartOffsetX, (float)mapTextureStartOffsetY), angle, distance / scale);

                        mapTextureOffsetX = np.X;
                        mapTextureOffsetY = np.Y;
                    }
                    needsRedraw = true;
                    break;
                case 0x020A: // WM_MOUSEWHEEL
                    if ((lastMouseX < 0 || lastMouseX > hud.Texture.Width || lastMouseY < 0 || lastMouseY > hud.Texture.Height))
                        return;
                    hud.ZPriority = 1;
                    if (e.WParam != 0) {
                        var originalMousePos = HudToCoordinates(lastMouseX, lastMouseY);
                        zoom += e.WParam < 0 ? -0.04f : 0.04f;
                        if (isFollowingCharacter == false) {
                            var newMousePos = HudToCoordinates(lastMouseX, lastMouseY);
                            var xo = CoordinatesToHud(originalMousePos.X, originalMousePos.Y).X - CoordinatesToHud(newMousePos.X, newMousePos.Y).X;
                            var yo = CoordinatesToHud(originalMousePos.X, originalMousePos.Y).Y - CoordinatesToHud(newMousePos.X, newMousePos.Y).Y;
                            mapTextureOffsetX += xo / scale;
                            mapTextureOffsetY += yo / scale;
                        }
                        CloseContextMenu();
                        needsRedraw = true;
                    }
                    break;
            }
        }

        private bool MouseIsOverContextMenu(Point mousePos) {
            if (hasContextMenuOpen && mousePos.X >= OpenContextMenu.X && mousePos.X <= OpenContextMenu.X + ContextMenu.MenuWidth && mousePos.Y >= OpenContextMenu.Y && mousePos.Y <= OpenContextMenu.Y + OpenContextMenu.Height) {
                return true;
            }
            return false;
        }

        private void Core_RegionChange3D(object sender, RegionChange3DEventArgs e) {
            if (hud != null && UB.LandscapeMapView.view.Visible)
                needsNewHud = true;

            mapTexture.Dispose();
            mapTexture = null;
            playerArrowTexture.Dispose();
            playerArrowTexture = null;
            markerCache.Clear();
            markerData = null;
            _CoordsfontCache.Clear();
            LoadResources();
        }

        private void HudView_FocusChanged(object sender, EventArgs e) {
            if (hud == null)
                return;

            if (!UB.LandscapeMapView.view.IsTopView)
                hud.ZPriority = 0;
            else
                hud.ZPriority = 1;
        }

        private void FollowButton_Hit(object sender, EventArgs e) {
            try {
                var me = UB.Core.WorldFilter[UB.Core.CharacterFilter.Id].Coordinates();
                AbsoluteZoomTo(me.EastWest, me.NorthSouth, zoom > 0.24 ? zoom : 0.24f);
                isFollowingCharacter = true;
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            if (DateTime.UtcNow - lastDraw < mapUpdateInterval)
                return;
            lastDraw = DateTime.UtcNow;

            if (needsNewHud) {
                CreateHud();
                needsNewHud = false;
            }

            if (lastHeading != UB.Core.Actions.Heading) {
                lastHeading = UB.Core.Actions.Heading;
                needsRedraw = true;
            }
            var me = UB.Core.CharacterFilter.Id;
            var ew = Geometry.LandblockToEW((uint)PhysicsObject.GetLandcell(me), PhysicsObject.GetPosition(me).X);
            var ns = Geometry.LandblockToNS((uint)PhysicsObject.GetLandcell(me), PhysicsObject.GetPosition(me).Y);
            var currentPlayerHudPos = CoordinatesToHud(ew, ns);
            if (lastPlayerHudY != currentPlayerHudPos.Y || lastPlayerHudX != currentPlayerHudPos.X) {
                lastPlayerHudY = currentPlayerHudPos.Y;
                lastPlayerHudX = currentPlayerHudPos.X;

                if (isFollowingCharacter) {
                    CenterMapOn(ew, ns);
                }

                if (HudContainsPoint(currentPlayerHudPos))
                    needsRedraw = true;
            }

            if (needsRedraw) {
                try {
                    RenderHud();
                    needsRedraw = false;
                }
                catch (Exception ex) { Logger.LogException(ex); }
            }

            if (hasContextMenuOpen && OpenContextMenu != null) {
                RenderContextMenu();
            }
        }
        #endregion

        #region context menus
        private void OpenContextWindow(int x, int y, ContextMenu menu) {
            hasContextMenuOpen = true;
            OpenContextMenu = menu;
            menu.X = x;
            menu.Y = y;
            needsRedraw = true;
        }

        private void CloseContextMenu() {
            hasContextMenuOpen = false;
            OpenContextMenu = null;
            needsRedraw = true;
        }
        #endregion context menus

        #region util
        private void LoadResources() {
            if (mapTexture == null) {
                mapTexture = TextureCache.TextureFromBitmapResource("UtilityBelt.Resources.acmap.png");

                // center map on first load
                mapTextureOffsetX = mapTexture.Width / 2;
                mapTextureOffsetY = mapTexture.Height / 2;
            }

            if (playerArrowTexture == null)
                playerArrowTexture = TextureCache.TextureFromBitmapResource("UtilityBelt.Resources.icons.arrow.png");

            if (contentStore == null) {
                contentStore = new EmuContentStore();
                UB.Plugin.RunOnWorkerThread(() => {
                    // TODO: unhardcode this
                    var contentDataPath = Path.Combine(Util.AssemblyDirectory, Path.Combine("data", "content_ace.ubd"));

                    contentStore.TryDeserialize(contentDataPath);
                    UB.Plugin.RunOnGameThread(() => {
                        markerData = new LandscapeMarkers();

                        foreach (var kv in markerData.DisplayOptions) {
                            var texture = new DxTexture(new Size(16, 16));
                            texture.BeginRender();
                            texture.Fill(new Rectangle(0, 0, texture.Width, texture.Height), Color.Transparent);
                            texture.DrawPortalImageNoBorder(kv.Value.Icon, new Rectangle(0, 0, 16, 16));
                            texture.EndRender();
                            markerCache.Add(kv.Key, texture);
                        }

                        var markers  = markerData.LoadFromContentStore(contentStore);
                        foreach (var marker in markers) {
                            var icon = new IconMarker(marker.EW, marker.NS, markerCache[marker.Type]) {
                                MinZoomLevel = markerData.DisplayOptions[marker.Type].MinMarkerZoomLevel,
                                MaxZoomLevel = markerData.DisplayOptions[marker.Type].MaxMarkerZoomLevel
                            };
                            var label = new LabelMarker(marker.Name, marker.EW, marker.NS) {
                                MinZoomLevel = markerData.DisplayOptions[marker.Type].MinLabelZoomLevel,
                                MaxZoomLevel = markerData.DisplayOptions[marker.Type].MaxLabelZoomLevel
                            };
                            label.SetParent(icon);
                            AddMarker(icon);
                        }
                    });
                });
            }
        }
        #endregion

        #region public interface
        /// <summary>
        /// Force the map to redraw
        /// </summary>
        public void Redraw() {
            needsRedraw = true;
        }

        public void SetStartLocation(string v) {
            StartLocation = UBCommon.Models.Frame.FromString(v);
            fromTextField.Text = v;
            Logger.WriteToChat($"Set Route Start: {StartLocation}");
            FindRoute();
        }

        public void SetEndLocation(string v) {
            EndLocation = UBCommon.Models.Frame.FromString(v);
            toTextField.Text = v;
            Logger.WriteToChat($"Set Route End: {EndLocation}");
            FindRoute();
        }

        /// <summary>
        /// Turns ingame coordinates into hud relative x/y point
        /// </summary>
        /// <param name="ew"></param>
        /// <param name="ns"></param>
        /// <returns></returns>
        public Point CoordinatesToHud(double ew, double ns) {
            var w = mapTexture == null ? 0 : mapTexture.Width;
            var h = mapTexture == null ? 0 : mapTexture.Height;
            var percentX = (ew + maxCoord) / (maxCoord * 2);
            var percentY = (ns + maxCoord) / (maxCoord * 2);
            var hudX = canvasLeft + (percentX * (w * scale));
            var hudY = canvasBottom - (percentY * (h * scale));
            return new Point(
                (int)hudX,
                (int)hudY
            );
        }

        /// <summary>
        /// converts hud relative x/y to ingame coordinates
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public PointF HudToCoordinates(int x, int y) {
            //if (x < 0 || x > hud.Texture.Width || y < 0 || y > hud.Texture.Height)
            //    return new PointF(0, 0);

            var hudOffsetLeft = -canvasLeft + x;
            var hudOffsetTop = -canvasTop + y;
            var ew = ((hudOffsetLeft / scale / mapTexture.Width) * maxCoord * 2) - maxCoord;
            var ns = ((hudOffsetTop / scale / mapTexture.Height) * maxCoord * 2) - maxCoord;
            return new PointF(
                (float)ew,
                (float)-ns
            );
        }

        /// <summary>
        /// Returns true if the hud x/y point is inside the hud render area
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public bool HudContainsPoint(Point point) {
            return Geometry.RectangleContainsPoint(new Rectangle(0, 0, hud?.Texture?.Width ?? 0, hud?.Texture?.Height ?? 0), point);
        }

        /// <summary>
        /// Returns true if the given coordinates are visible on the map
        /// </summary>
        /// <param name="ew"></param>
        /// <param name="ns"></param>
        /// <returns></returns>
        public bool CoordinatesVisible(double ew, double ns) {
            return HudContainsPoint(CoordinatesToHud(ew, ns));
        }

        /// <summary>
        /// Zoom into a coordinate location
        /// </summary>
        /// <param name="ew"></param>
        /// <param name="ns"></param>
        /// <param name="zoom">absolute zoom level</param>
        public void AbsoluteZoomTo(double ew, double ns, double zoom = 0.24f) {
            zoomTarget = zoom;
            this.zoom = zoom;
            CenterMapOn(ew, ns);
            needsRedraw = true;
        }

        /// <summary>
        /// Centers the map on the coordinates without changing zoom level
        /// </summary>
        /// <param name="ew"></param>
        /// <param name="ns"></param>
        public void CenterMapOn(double ew, double ns) {
            mapTextureOffsetX = (mapTexture.Width * ((ew + maxCoord) / (maxCoord * 2)));
            mapTextureOffsetY = (mapTexture.Height * ((-ns + maxCoord) / (maxCoord * 2)));
        }

        /// <summary>
        /// Adds a Marker to be drawn on the map
        /// </summary>
        /// <param name="marker"></param>
        public void AddMarker(BaseMarker marker) {
            if (markers.ContainsKey(marker.Id))
                return;
            markers.Add(marker.Id, marker);
            if (CoordinatesVisible(marker.EW, marker.NS))
                needsRedraw = true;
            needsMarkerSort = true;
        }
        #endregion //public interface

        #region Hud Rendering
        public void ClearHud() {
            if (horizontalBorderTexture != null) {
                horizontalBorderTexture.Dispose();
                horizontalBorderTexture = null;
            }
            if (verticalBorderTexture != null) {
                verticalBorderTexture.Dispose();
                verticalBorderTexture = null;
            }

            if (hud == null || hud.Texture == null || hud.Texture.IsDisposed)
                return;
            try {
                hud.Texture.BeginRender();
                hud.Texture.Fill(new Rectangle(0, 0, hud.Texture.Width, hud.Texture.Height), Color.Transparent);
            }
            catch (Exception ex) { Logger.LogException(ex); }
            finally { hud.Texture.EndRender(); }

            if (!Enabled) {
                hud.Dispose();
                hud = null;
            }

        }

        internal void CreateHud() {
            try {
                if (hud != null) {
                    ClearHud();
                    hud.Dispose();
                }
                if (!Enabled || !UB.LandscapeMapView.view.Visible)
                    return;

                var xOffset = 242;
                var yOffset = 40;

                if (mapNotebook.CurrentTab == 0) {
                    xOffset = 0;
                }
                else if (mapNotebook.CurrentTab == mapNotebook.TabCount - 1) {
                    xOffset = 0;
                    yOffset = 70;
                }

                int width = UB.LandscapeMapView.view.Width - xOffset;
                int height = UB.LandscapeMapView.view.Height - yOffset + 25;
                int x = UB.LandscapeMapView.view.Location.X + xOffset + 5;
                int y = UB.LandscapeMapView.view.Location.Y + yOffset;

                hud = new DxHud(new Point(x, y), new Size(width, height), 0);
                hud.Enabled = true;
                needsRedraw = true;
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        internal void RenderHud() {
            if (hud == null || hud.Texture == null)
                return;
            try {
                RenderCoordinateBorders();
                hud.Texture.BeginRender();
                hud.Texture.Fill(new Rectangle(0, 0, hud.Texture.Width, hud.Texture.Height), Color.FromArgb(255, 29, 33, 59));

                double sx, sy;
                var rotationCenter = new Vector3((float)centerX, (float)centerY, 0);
                Quaternion rotQuat = Geometry.HeadingToQuaternion(0f);
                Matrix transform = new Matrix();
                var tint = Color.White.ToArgb();
                rotQuat = Geometry.HeadingToQuaternion(0);
                sx = -(centerX - (hud.Texture.Width / 2));
                sy = -(centerY - (hud.Texture.Height / 2));

                transform.AffineTransformation((float)scale, rotationCenter, rotQuat, new Vector3((float)sx, (float)sy, 0));
                hud.Texture.DrawTextureWithTransform(mapTexture, transform, tint);

                RenderMarkers();

                // draw coordinate borders
                hud.Texture.DrawTexture(horizontalBorderTexture, new Rectangle(0, 0, horizontalBorderTexture.Width, coordinateBorderWidth));
                hud.Texture.DrawTexture(horizontalBorderTexture, new Rectangle(0, hud.Texture.Height - coordinateBorderWidth, horizontalBorderTexture.Width, coordinateBorderWidth));
                hud.Texture.DrawTexture(verticalBorderTexture, new Rectangle(0, coordinateBorderWidth, coordinateBorderWidth, verticalBorderTexture.Height));
                hud.Texture.DrawTexture(verticalBorderTexture, new Rectangle(hud.Texture.Width - coordinateBorderWidth, coordinateBorderWidth, coordinateBorderWidth, verticalBorderTexture.Height));

                RenderPlayerMarker();

                try {
                    hud.Texture.BeginText(fontFace, 10f, 150, false, 1, (int)byte.MaxValue);
                    var coords = HudToCoordinates(lastMouseX, lastMouseY);
                    var text = $"{Math.Abs(coords.Y).ToString("F2")}{(coords.Y > 0 ? "N" : "S")}, {Math.Abs(coords.X).ToString("F2")}{(coords.X > 0 ? "E" : "W")}";
                    hud.Texture.WriteText(text, Color.White, VirindiViewService.WriteTextFormats.Center, new Rectangle(0, hud.Texture.Height - 40, hud.Texture.Width, 20));
                }
                finally {
                    hud.Texture.EndText();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
            finally {
                hud.Texture.EndRender();
            }
        }
        private bool needsNewHud;
        private Dictionary<uint, BaseMarker> markers = new Dictionary<uint, BaseMarker>();
        private bool needsMarkerSort = true;
        private List<uint> sortedMarkerKeys = new List<uint>();
        private bool waitingForRoute;
        private uint __route_id = 0;

        private void RenderMarkers() {
            BaseMarker.ResetDraw();
            IconMarker.ResetDraw();
            LabelMarker.ResetDraw();
            uint mouseOverId = 0;

            if (needsMarkerSort) {
                sortedMarkerKeys = new List<uint>(markers.Keys);
                sortedMarkerKeys.Sort((x, y) => markers[x].ZOrder.CompareTo(markers[y].ZOrder)); ;
            }

            // draw markers
            foreach (var k in sortedMarkerKeys) {
                if (!markers.ContainsKey(k))
                    continue;
                var marker = markers[k];
                if (marker.IsDisposed) {
                    markers.Remove(k);
                    continue;
                }
                var pos = CoordinatesToHud(marker.EW, marker.NS);

                if (markers[k].Draw(hud.Texture, pos.X, pos.Y, zoom, false))
                    if (Geometry.RectangleContainsPoint(marker.MouseOverRect, new Point(lastMouseX - pos.X, lastMouseY - pos.Y)))
                        mouseOverId = marker.Id;
            }

            // draw labels
            foreach (var k in sortedMarkerKeys) {
                if (!markers.ContainsKey(k) || markers[k].Label == null)
                    continue;
                var pos = CoordinatesToHud(markers[k].EW, markers[k].NS);
                markers[k].Label.Draw(hud.Texture, pos.X, pos.Y, zoom, false);
            }


            // draw highlighted pair on top
            if (mouseOverId != 0 && markers.ContainsKey(mouseOverId)) {
                var pos = CoordinatesToHud(markers[mouseOverId].EW, markers[mouseOverId].NS);
                markers[mouseOverId].Draw(hud.Texture, pos.X, pos.Y, zoom, true);
                if (markers[mouseOverId].Label != null)
                    markers[mouseOverId].Label.Draw(hud.Texture, pos.X, pos.Y, zoom, true);
            }
        }

        private void RenderPlayerMarker() {
            var rotationCenter = new Vector3((float)playerArrowTexture.Width/4, (float)playerArrowTexture.Height/4, 0);
            Quaternion rotQuat = Geometry.HeadingToQuaternion(360f - (float)UB.Core.Actions.Heading);
            Matrix transform = new Matrix();
            var tint = Color.Magenta.ToArgb();
            var x = isFollowingCharacter ? hud.Texture.Width / 2 : lastPlayerHudX;
            var y = isFollowingCharacter ? hud.Texture.Height / 2 : lastPlayerHudY;

            transform.AffineTransformation(0.5f, rotationCenter, rotQuat, new Vector3(x - 8, y - 8, 0));
            hud.Texture.DrawTextureWithTransform(playerArrowTexture, transform, tint);
        }

        private void RenderContextMenu() {
            OpenContextMenu?.Draw(hud.Texture);
        }

        #region Coordinate borders

        private void RenderCoordinateBorders() {
            coordinateBorderWidth = 20;
            var borderBackgroundOpacity = 0.55f;
            var sx = -(centerX - (hud.Texture.Width / 2));
            var sy = -(centerY - (hud.Texture.Height / 2));
            var fontSize = 9f;

            if (horizontalBorderTexture == null)
                horizontalBorderTexture = new DxTexture(new Size(hud.Texture.Width, coordinateBorderWidth));
            try {
                horizontalBorderTexture.BeginRender();
                horizontalBorderTexture.Fill(new Rectangle(0, 0, horizontalBorderTexture.Width, horizontalBorderTexture.Height), Color.FromArgb((int)(255 * borderBackgroundOpacity), 0, 0, 0));

                double inc = GetCoordinateIncrement();

                var minX = minVisibleCoords.X;
                var maxX = maxVisibleCoords.X;
                var wantedMarkers = (maxX - minX) / inc;
                var offset = -((minX % inc)/inc) * (horizontalBorderTexture.Width / wantedMarkers);
                var current = minX - (minX % inc);

                // markers
                horizontalBorderTexture.BeginText(fontFace, fontSize, 150, false, 1, (int)byte.MaxValue);
                try {
                    for (var i = -1; i <= wantedMarkers; i++) {
                        var cx = offset + ((horizontalBorderTexture.Width/wantedMarkers) * i);
                        horizontalBorderTexture.DrawLine(new PointF((float)cx, 0), new PointF((float)cx, 4), Color.Gray, 1);
                        horizontalBorderTexture.DrawLine(new PointF((float)cx, coordinateBorderWidth - 3), new PointF((float)cx, coordinateBorderWidth), Color.Gray, 1);
                        var c = current + (i * inc);
                        var text = $"{Math.Abs(c).ToString("F1")}{(c > 0 ? "E" : "W")}";
                        horizontalBorderTexture.WriteText(text, Color.LightGray, WriteTextFormats.Center, new Rectangle((int)cx - 17, 2, 40, (int)2));
                    }
                }
                finally {
                    horizontalBorderTexture.EndText();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
            finally {
                horizontalBorderTexture.EndRender();
            }

            if (verticalBorderTexture == null)
                verticalBorderTexture = new DxTexture(new Size(coordinateBorderWidth, hud.Texture.Height - (coordinateBorderWidth * 2)));
            try {
                verticalBorderTexture.BeginRender();
                verticalBorderTexture.Fill(new Rectangle(0, 0, verticalBorderTexture.Width, verticalBorderTexture.Height), Color.FromArgb((int)(255 * borderBackgroundOpacity), 0, 0, 0));

                double inc = GetCoordinateIncrement();

                var minY = HudToCoordinates(0, coordinateBorderWidth).Y;
                var maxY = HudToCoordinates(hud.Texture.Width, verticalBorderTexture.Height + coordinateBorderWidth).Y;
                var wantedMarkers = (minY - maxY) / inc;
                var offset = -((maxY % inc) / inc) * (verticalBorderTexture.Height / wantedMarkers);
                var current = maxY - (maxY % inc);

                // markers
                for (var i = -1; i <= wantedMarkers; i++) {
                    var cy = offset + ((verticalBorderTexture.Height / wantedMarkers) * i);
                    cy = verticalBorderTexture.Height - cy;
                    verticalBorderTexture.DrawLine(new PointF(0, (float)cy), new PointF(4, (float)cy), Color.Gray, 1);
                    verticalBorderTexture.DrawLine(new PointF(coordinateBorderWidth - 3, (float)cy), new PointF(coordinateBorderWidth, (float)cy), Color.Gray, 1);
                    var c = current - (i * inc);
                    var text = $"{Math.Abs(c).ToString(inc < 1 ? "F1" : "F0")}{(c > 0 ? "N" : "S")}";

                    if (!_CoordsfontCache.ContainsKey(text)) {
                        var fontTexture = new DxTexture(new Size(50, 20));
                        verticalBorderTexture.EndRender();
                        fontTexture.BeginRender();
                        fontTexture.Fill(new Rectangle(0, 0, fontTexture.Width, fontTexture.Height), Color.Transparent);
                        fontTexture.BeginText(fontFace, fontSize, 150, false, 1, (int)byte.MaxValue);
                        fontTexture.WriteText(text, Color.LightGray, WriteTextFormats.Center | WriteTextFormats.VerticalCenter, new Rectangle(0, 0, fontTexture.Width, fontTexture.Height));
                        fontTexture.EndText();
                        fontTexture.EndRender();
                        verticalBorderTexture.BeginRender();
                        _CoordsfontCache.Add(text, fontTexture);
                    }
                    verticalBorderTexture.DrawTextureRotated(_CoordsfontCache[text], new Rectangle(0, 0, _CoordsfontCache[text].Width, _CoordsfontCache[text].Height), new Point(10, (int)cy), Color.White.ToArgb(), (float)(-90 * Math.PI / 180));
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
            finally {
                verticalBorderTexture.EndRender();
            }
        }

        private double GetCoordinateIncrement() {
            double inc = 1;
            if (zoom < 0.01)
                inc = 50;
            else if (zoom < 0.05)
                inc = 20;
            else if (zoom < 0.13)
                inc = 10;
            else if (zoom < 0.3)
                inc = 5;
            else if (zoom < 0.5)
                inc = 2;
            else if (zoom < 0.65)
                inc = 1;
            else if (zoom < 0.85)
                inc = 0.5;
            else if (zoom < 0.94)
                inc = 0.2;
            else
                inc = 0.1;
            return inc;
        }
        #endregion // Coordinate borders
        #endregion // Hud Rendering

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    Enabled.Changed -= LandscapeMaps_PropertyChanged;
                    UB.LandscapeMapView.view.VisibleChanged -= View_VisibleChanged;
                    UB.Core.RegionChange3D -= Core_RegionChange3D;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    VirindiViewService.HudView.FocusChanged -= HudView_FocusChanged;
                    CoreManager.Current.WindowMessage -= Core_WindowMessage;
                    if (mapTexture != null) mapTexture.Dispose();
                    if (hud != null) hud.Dispose();
                    if (horizontalBorderTexture != null) horizontalBorderTexture.Dispose();
                    if (verticalBorderTexture != null) verticalBorderTexture.Dispose();
                    foreach (var kv in _CoordsfontCache) {
                        kv.Value.Dispose();
                    }
                    foreach (var kv in markerCache) {
                        kv.Value.Dispose();
                    }
                    foreach (var kv in markers) {
                        kv.Value.Dispose();
                    }

                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}
