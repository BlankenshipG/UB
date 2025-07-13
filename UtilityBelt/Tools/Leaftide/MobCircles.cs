using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Microsoft.DirectX;
using Microsoft.DirectX.Direct3D;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Settings;
using UtilityBelt.Service.Lib.Settings;

namespace UtilityBelt.Tools {
    [Name("MobCircles")]
    [Summary("Displays circles around monsters, players, and other objects")]
    [FullDescription(@"
MobCircles displays configurable circles around monsters, players, NPCs, and portals to help with visibility and targeting. Features include:

- Individual toggles for different object types (monsters, players, NPCs, portals)
- Customizable colors, sizes, and heights for each object type
- Range filtering with min/max distance settings
- Removal delay to prevent flickering when objects go out of range
- DirectX rendering mode for better performance and reliability
- Enhanced ghost filtering to prevent fake objects from being displayed

The system automatically filters out 'ghost' objects that exist in WorldFilter but aren't actually visible in the game world.
")]
    public class MobCircles : ToolBase {
        #region Settings
        [Summary("Use DirectX rendering instead of D3DService")]
        public Setting<bool> UseDirectX = new Setting<bool>(false);

        [Summary("Enhanced ghost filtering to remove fake objects")]
        public Setting<bool> EnhancedGhostFiltering = new Setting<bool>(true);

        [Summary("Show circles around monsters")]
        public Setting<bool> ShowMonsters = new Setting<bool>(false);

        [Summary("Show circles around players")]
        public Setting<bool> ShowPlayers = new Setting<bool>(false);

        [Summary("Show circles around NPCs")]
        public Setting<bool> ShowNPCs = new Setting<bool>(false);

        [Summary("Show circles around portals")]
        public Setting<bool> ShowPortals = new Setting<bool>(false);

        [Summary("Maximum range to show circles")]
        public Setting<int> MaxRange = new Setting<int>(35);

        [Summary("Minimum range to show circles")]
        public Setting<int> MinRange = new Setting<int>(0);

        [Summary("Delay before removing circles when objects go out of range")]
        public Setting<float> RemovalDelay = new Setting<float>(2.0f);

        [Summary("Circle radius")]
        public Setting<float> CircleRadius = new Setting<float>(2.0f);

        [Summary("Circle height above ground")]
        public Setting<float> CircleHeight = new Setting<float>(0.1f);

        [Summary("Monster circle color")]
        public Setting<int> MonsterColor = new Setting<int>(Color.Red.ToArgb());

        [Summary("Player circle color")]
        public Setting<int> PlayerColor = new Setting<int>(Color.Blue.ToArgb());

        [Summary("NPC circle color")]
        public Setting<int> NPCColor = new Setting<int>(Color.Green.ToArgb());

        [Summary("Portal circle color")]
        public Setting<int> PortalColor = new Setting<int>(Color.Purple.ToArgb());

        [Summary("Monster circle size multiplier")]
        public Setting<float> MonsterSize = new Setting<float>(1.0f);

        [Summary("Player circle size multiplier")]
        public Setting<float> PlayerSize = new Setting<float>(1.0f);

        [Summary("NPC circle size multiplier")]
        public Setting<float> NPCSize = new Setting<float>(1.0f);

        [Summary("Portal circle size multiplier")]
        public Setting<float> PortalSize = new Setting<float>(1.0f);
        #endregion

        #region Private Fields
        private Dictionary<int, MobCircleRenderer> circles = new Dictionary<int, MobCircleRenderer>();
        public HashSet<int> destructionQueue = new HashSet<int>();
        private DateTime lastLandscapeCheck = DateTime.MinValue;

        // DirectX rendering fields
        private Device D3Ddevice { get => UtilityBeltPlugin.Instance.D3Ddevice; }
        private VertexBuffer circleVertexBuffer;
        private IndexBuffer circleIndexBuffer;
        private CustomVertex.PositionColored[] circleVertices;
        private short[] circleIndices;
        private bool directXInitialized = false;

        // Validation fields
        private HashSet<int> d3dValidatedObjects = new HashSet<int>();
        private DateTime lastD3DValidation = DateTime.MinValue;
        private bool validationInProgress = false;
        private bool hasRunInitialValidation = false;
        #endregion

        public MobCircles(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        #region Initialization
        public override void Init() {
            base.Init();
            try {
                UB.Core.WorldFilter.CreateObject += WorldFilter_CreateObject;
                UB.Core.WorldFilter.ReleaseObject += WorldFilter_ReleaseObject;
                UB.Core.RenderFrame += Core_RenderFrame;
                UB.Core.CharacterFilter.LoginComplete += CharacterFilter_LoginComplete;

                if (UseDirectX.Value) {
                    InitializeDirectX();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void CharacterFilter_LoginComplete(object sender, EventArgs e) {
            try {
                if (UseDirectX.Value) {
                    InitializeDirectX();
                }
                FullLandscapeCheck();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void InitializeDirectX() {
            try {
                if (directXInitialized) return;

                // Check if device is available through UtilityBeltPlugin instance
                if (D3Ddevice == null) {
                    Logger.WriteToChat("[MobCircles] Failed to access DirectX device from UtilityBeltPlugin");
                    directXInitialized = false;
                    return;
                }

                CreateCircleGeometry();
                directXInitialized = true;
                Logger.WriteToChat("[MobCircles] DirectX rendering initialized successfully");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"[MobCircles] DirectX initialization failed: {ex.Message}");
                directXInitialized = false;
            }
        }


        private void CreateCircleGeometry() {
            const int segments = 32;
            circleVertices = new CustomVertex.PositionColored[segments];
            circleIndices = new short[segments * 2];

            // Create circle vertices
            for (int i = 0; i < segments; i++) {
                float angle = (float)(2 * Math.PI * i / segments);
                circleVertices[i] = new CustomVertex.PositionColored(
                    (float)Math.Cos(angle), 0, (float)Math.Sin(angle), Color.White.ToArgb());
            }

            // Create line indices
            for (int i = 0; i < segments; i++) {
                circleIndices[i * 2] = (short)i;
                circleIndices[i * 2 + 1] = (short)((i + 1) % segments);
            }

            // Create vertex buffer
            circleVertexBuffer = new VertexBuffer(typeof(CustomVertex.PositionColored), segments,
                D3Ddevice, Usage.Dynamic | Usage.WriteOnly, CustomVertex.PositionColored.Format, Pool.Default);
            circleVertexBuffer.SetData(circleVertices, 0, LockFlags.None);

            // Create index buffer
            circleIndexBuffer = new IndexBuffer(typeof(short), segments * 2,
                D3Ddevice, Usage.WriteOnly, Pool.Default);
            circleIndexBuffer.SetData(circleIndices, 0, LockFlags.None);
        }
        #endregion

        #region Event Handlers
        private void WorldFilter_CreateObject(object sender, CreateObjectEventArgs e) {
            try {
                AddCircle(e.New);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void WorldFilter_ReleaseObject(object sender, ReleaseObjectEventArgs e) {
            try {
                if (circles.ContainsKey(e.Released.Id)) {
                    circles[e.Released.Id].Dispose();
                    circles.Remove(e.Released.Id);
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                ProcessDestructionQueue();

                if (DateTime.UtcNow - lastLandscapeCheck > TimeSpan.FromSeconds(5)) {
                    PartialLandscapeCheck();
                    lastLandscapeCheck = DateTime.UtcNow;
                }

                if (UseDirectX.Value && directXInitialized) {
                    RenderDirectXCircles();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion

        #region Object Management
        private void AddCircle(WorldObject wo) {
            if (circles.ContainsKey(wo.Id)) return;

            if (ShouldTrack(wo)) {
                circles.Add(wo.Id, new MobCircleRenderer(wo, UseDirectX.Value));
            }
        }

        private bool ShouldTrack(WorldObject wo) {
            if (!UB.Core.Actions.IsValidObject(wo.Id)) {
                return false;
            }

            if (wo.Id == CoreManager.Current.CharacterFilter.Id) {
                return false;
            }

            // Enhanced ghost filtering
            if (EnhancedGhostFiltering.Value) {
                try {
                    // Check if object has valid physics
                    int physics = CoreManager.Current.Actions.Underlying.GetPhysicsObjectPtr(wo.Id);
                    if (physics == 0) {
                        return false;
                    }

                    // Check position validity
                    var pos = PhysicsObject.GetPosition(wo.Id);
                    if (pos == null) {
                        return false;
                    }

                    // Don't track objects at origin
                    if (pos.X == 0 && pos.Y == 0 && pos.Z == 0) {
                        return false;
                    }

                    // Check for ghost behavior flags
                    if (wo.Values(LongValueKey.Behavior, 0) == 0x8000000) {
                        return false;
                    }

                    // Check if object name is accessible
                    string name = wo.Name;
                    if (string.IsNullOrEmpty(name) && wo.ObjectClass != ObjectClass.Portal) {
                        return false;
                    }

                    // Check if object appears to be display ready
                    if (string.IsNullOrEmpty(wo.Name?.Trim())) {
                        return false;
                    }

                    if (wo.Category == 0 && wo.ObjectClass != ObjectClass.Portal) {
                        return false;
                    }

                }
                catch (Exception) {
                    return false;
                }
            }

            bool enabled = GetMobTypeEnabled(wo.ObjectClass);
            return enabled;
        }

        private void ProcessDestructionQueue() {
            if (destructionQueue.Count == 0) return;

            foreach (int id in destructionQueue.ToList()) {
                if (circles.ContainsKey(id)) {
                    circles.Remove(id);
                }
            }
            destructionQueue.Clear();
        }

        private void PartialLandscapeCheck() {
            try {
                using (var landscape = UB.Core.WorldFilter.GetLandscape()) {
                    foreach (WorldObject wo in landscape) {
                        if (!circles.ContainsKey(wo.Id)) {
                            AddCircle(wo);
                        }
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void FullLandscapeCheck() {
            try {
                var existingIds = new HashSet<int>(circles.Keys);

                using (var landscape = UB.Core.WorldFilter.GetLandscape()) {
                    foreach (WorldObject wo in landscape) {
                        existingIds.Remove(wo.Id);
                        if (!circles.ContainsKey(wo.Id)) {
                            AddCircle(wo);
                        }
                    }
                }

                // Remove circles for objects that no longer exist
                foreach (int id in existingIds) {
                    if (circles.ContainsKey(id)) {
                        circles[id].Dispose();
                        circles.Remove(id);
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion

        #region DirectX Rendering
        private void RenderDirectXCircles() {
            if (!directXInitialized || circleVertexBuffer == null || circleIndexBuffer == null) return;

            try {
                // Set up rendering state
                D3Ddevice.SetTexture(0, null);
                D3Ddevice.VertexFormat = CustomVertex.PositionColored.Format;
                D3Ddevice.SetStreamSource(0, circleVertexBuffer, 0);
                D3Ddevice.Indices = circleIndexBuffer;

                // Render all circles that should be visible
                foreach (var circle in circles.Values) {
                    if (circle.shouldShowDirectX && circle.isVisible) {
                        RenderCircleAtPosition(circle);
                    }
                }
            }
            catch (Exception ex) {
                // Silent error handling to avoid spam
            }
        }

        private bool IsInCameraFrustum(Vector3 worldPos) {
            try {
                var viewProj = D3Ddevice.Transform.View * D3Ddevice.Transform.Projection;

                Vector4 clipPos = Vector3.Transform(worldPos, viewProj);

                if (Math.Abs(clipPos.W) < 0.001f) return false;

                float x = clipPos.X / clipPos.W;
                float y = clipPos.Y / clipPos.W;
                float z = clipPos.Z / clipPos.W;

                return x >= -1.0f && x <= 1.0f &&
                       y >= -1.0f && y <= 1.0f &&
                       z >= 0.0f && z <= 1.0f;
            }
            catch {
                return false;
            }
        }

        private void RenderCircleAtPosition(MobCircleRenderer circle) {
            var wo = CoreManager.Current.WorldFilter[circle.id];
            if (wo == null) return;

            try {
                var pos = PhysicsObject.GetPosition(circle.id);
                if (pos == null) return;

                // Check if object is in camera frustum
                if (!IsInCameraFrustum(new Vector3(pos.X, pos.Z, pos.Y))) {
                    return;
                }

                if (pos.X == 0 && pos.Y == 0 && pos.Z == 0) return;
                if (float.IsNaN(pos.X) || float.IsNaN(pos.Y) || float.IsNaN(pos.Z)) return;
                if (float.IsInfinity(pos.X) || float.IsInfinity(pos.Y) || float.IsInfinity(pos.Z)) return;

                var world = Matrix.Identity;
                float scale = CircleRadius.Value * GetMobTypeSize(circle.circleType);
                world.Scale(scale, 1.0f, scale);
                world.Translate(pos.X, pos.Z + CircleHeight.Value, pos.Y);

                D3Ddevice.Transform.World = world;

                int color = GetMobTypeColor(circle.circleType);
                for (int i = 0; i < circleVertices.Length; i++) {
                    circleVertices[i].Color = color;
                }
                circleVertexBuffer.SetData(circleVertices, 0, LockFlags.None);

                D3Ddevice.DrawIndexedPrimitives(PrimitiveType.LineList, 0, 0,
                    circleVertices.Length, 0, circleIndices.Length / 2);
            }
            catch (Exception) {
                // Silent error handling
            }
        }
        #endregion

        #region Helper Methods
        public void AddToDestructionQueue(int objectId) {
            destructionQueue.Add(objectId);
        }

        private bool GetMobTypeEnabled(ObjectClass oc) {
            switch (oc) {
                case ObjectClass.Monster: return ShowMonsters.Value;
                case ObjectClass.Player: return ShowPlayers.Value;
                case ObjectClass.Npc: return ShowNPCs.Value;
                case ObjectClass.Portal: return ShowPortals.Value;
                default: return false;
            }
        }

        public bool GetMobTypeEnabledByString(string type) {
            switch (type.ToLower()) {
                case "monster": return ShowMonsters.Value;
                case "player": return ShowPlayers.Value;
                case "npc": return ShowNPCs.Value;
                case "portal": return ShowPortals.Value;
                default: return false;
            }
        }

        private int GetMobTypeColor(string type) {
            switch (type.ToLower()) {
                case "monster": return MonsterColor.Value;
                case "player": return PlayerColor.Value;
                case "npc": return NPCColor.Value;
                case "portal": return PortalColor.Value;
                default: return Color.White.ToArgb();
            }
        }

        private float GetMobTypeSize(string type) {
            switch (type.ToLower()) {
                case "monster": return MonsterSize.Value;
                case "player": return PlayerSize.Value;
                case "npc": return NPCSize.Value;
                case "portal": return PortalSize.Value;
                default: return 1.0f;
            }
        }
        #endregion

        #region Debug Commands
        [Summary("Check DirectX initialization status")]
        [Usage("/ub dxstatus")]
        [CommandPattern("dxstatus", @"^$")]
        public void CheckDirectXStatus(string command, Match args) {
            try {
                Logger.WriteToChat("=== DIRECTX STATUS ===");
                Logger.WriteToChat($"UseDirectX setting: {UseDirectX.Value}");
                Logger.WriteToChat($"DirectX initialized: {directXInitialized}");
                Logger.WriteToChat($"D3D device available: {D3Ddevice != null}");
                Logger.WriteToChat($"Total circles: {circles.Count}");

                int visibleDirectX = 0;
                foreach (var circle in circles.Values) {
                    if (circle.shouldShowDirectX) visibleDirectX++;
                }

                Logger.WriteToChat($"DirectX should show: {visibleDirectX}");
                Logger.WriteToChat("=== END STATUS ===");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        [Summary("Check MobCircles settings")]
        [Usage("/ub checksettings")]
        [CommandPattern("checksettings", @"^$")]
        public void CheckSettings(string command, Match args) {
            try {
                Logger.WriteToChat("=== SETTINGS CHECK ===");
                Logger.WriteToChat($"ShowMonsters: {ShowMonsters.Value}");
                Logger.WriteToChat($"ShowPlayers: {ShowPlayers.Value}");
                Logger.WriteToChat($"ShowNPCs: {ShowNPCs.Value}");
                Logger.WriteToChat($"ShowPortals: {ShowPortals.Value}");
                Logger.WriteToChat($"MaxRange: {MaxRange.Value}");
                Logger.WriteToChat($"MinRange: {MinRange.Value}");
                Logger.WriteToChat($"RemovalDelay: {RemovalDelay.Value}");
                Logger.WriteToChat($"UseDirectX: {UseDirectX.Value}");
                Logger.WriteToChat($"EnhancedGhostFiltering: {EnhancedGhostFiltering.Value}");
                Logger.WriteToChat("=== END SETTINGS ===");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        [Summary("Check camera matrices")]
        [Usage("/ub cameratest")]
        [CommandPattern("cameratest", @"^$")]
        public void CameraTest(string command, Match args) {
            try {
                Logger.WriteToChat("=== CAMERA TEST ===");

                var view = D3Ddevice.Transform.View;
                var projection = D3Ddevice.Transform.Projection;

                Logger.WriteToChat($"View Matrix:");
                Logger.WriteToChat($"  [{view.M11:F2}, {view.M12:F2}, {view.M13:F2}, {view.M14:F2}]");
                Logger.WriteToChat($"  [{view.M21:F2}, {view.M22:F2}, {view.M23:F2}, {view.M24:F2}]");
                Logger.WriteToChat($"  [{view.M31:F2}, {view.M32:F2}, {view.M33:F2}, {view.M34:F2}]");
                Logger.WriteToChat($"  [{view.M41:F2}, {view.M42:F2}, {view.M43:F2}, {view.M44:F2}]");

                Logger.WriteToChat("=== END CAMERA TEST ===");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        [Summary("Toggle DirectX rendering mode")]
        [Usage("/ub mobcircles directx")]
        [CommandPattern("directx", @"^$")]
        public void ToggleDirectX(string command, Match args) {
            try {
                UseDirectX.Value = !UseDirectX.Value;
                Logger.WriteToChat($"[MobCircles] DirectX rendering: {(UseDirectX.Value ? "Enabled" : "Disabled")}");

                if (UseDirectX.Value) {
                    InitializeDirectX();

                    // Switch all circles to DirectX mode
                    foreach (var circle in circles.Values) {
                        circle.SwitchToDirectXMode();
                    }
                }
                else {
                    // Switch all circles back to D3D mode
                    foreach (var circle in circles.Values) {
                        circle.ForceD3DMode();
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        [Summary("Simple test - show what we can see vs track")]
        [Usage("/ub simpletest")]
        [CommandPattern("simpletest", @"^$")]
        public void SimpleTest(string command, Match args) {
            try {
                Logger.WriteToChat("=== SIMPLE TEST ===");
                Logger.WriteToChat($"We are tracking {circles.Count} total objects");

                int monsters = 0;
                foreach (var circle in circles.Values) {
                    var wo = CoreManager.Current.WorldFilter[circle.id];
                    if (wo?.ObjectClass == ObjectClass.Monster) {
                        monsters++;
                    }
                }

                Logger.WriteToChat($"Of those, {monsters} are monsters");
                Logger.WriteToChat("Now tell me: How many monsters do you SEE with your eyes?");
                Logger.WriteToChat("=== END TEST ===");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion

        #region Cleanup
        public void Dispose() {
            try {
                UB.Core.WorldFilter.CreateObject -= WorldFilter_CreateObject;
                UB.Core.WorldFilter.ReleaseObject -= WorldFilter_ReleaseObject;
                UB.Core.RenderFrame -= Core_RenderFrame;
                UB.Core.CharacterFilter.LoginComplete -= CharacterFilter_LoginComplete;

                foreach (var circle in circles.Values) {
                    circle.Dispose();
                }
                circles.Clear();

                circleVertexBuffer?.Dispose();
                circleIndexBuffer?.Dispose();
            }
            catch (Exception ex) { Logger.LogException(ex); }

            base.Dispose();
        }
        #endregion
    }

    #region MobCircleRenderer Class
    public class MobCircleRenderer {
        public int id;
        public string circleType;
        public ObjectClass oc;
        public D3DObj circleMarker;
        public bool markerVisible = false;
        public bool shouldShowDirectX = false;
        public bool isVisible = false;
        public bool useDirectX = false;
        public bool needsProcess = true;
        public bool wasVisible = false;
        public DateTime lastVisibleTime = DateTime.UtcNow;
        public DateTime lastThunk = DateTime.MinValue;

        public MobCircleRenderer(WorldObject wo, bool useDirectXMode) {
            try {
                id = wo.Id;
                oc = wo.ObjectClass;
                useDirectX = useDirectXMode;

                circleType = oc.ToString().ToLower();

                // Only create D3D marker if not using DirectX mode
                if (!useDirectX) {
                    try {
                        circleMarker = CoreManager.Current.D3DService.MarkObjectWith3DText(id, "", "Arial", 0);
                        if (circleMarker != null) {
                            circleMarker.Color = Color.Transparent.ToArgb();
                            circleMarker.Visible = false;
                        }
                    }
                    catch (Exception ex) {
                        // D3D marker creation failed - that's fine for DirectX mode
                        circleMarker = null;
                    }
                }
                else {
                    // DirectX mode - no D3D marker needed
                    circleMarker = null;
                }

                if (useDirectX) {
                    shouldShowDirectX = true;
                    isVisible = true;
                }
            }
            catch (Exception ex) {
                // Handle creation errors
            }
        }

        public void ForceD3DMode() {
            try {
                useDirectX = false;
                shouldShowDirectX = false;

                // Create D3D marker if it doesn't exist
                if (circleMarker == null) {
                    var wo = CoreManager.Current.WorldFilter[id];
                    if (wo != null) {
                        try {
                            circleMarker = CoreManager.Current.D3DService.MarkObjectWith3DText(id, "", "Arial", 0);
                            if (circleMarker != null) {
                                circleMarker.Color = Color.Transparent.ToArgb();
                                circleMarker.Visible = false;
                            }
                        }
                        catch {
                            circleMarker = null;
                        }
                    }
                }
            }
            catch (Exception) { }
        }

        public void SwitchToDirectXMode() {
            try {
                useDirectX = true;
                shouldShowDirectX = true;
                isVisible = true;

                // Hide D3D marker when using DirectX
                if (circleMarker != null) {
                    circleMarker.Visible = false;
                }
            }
            catch (Exception) { }
        }

        public unsafe void UpdateData(bool force = false) {
            if (DateTime.UtcNow - lastThunk < TimeSpan.FromMilliseconds(100)) return;
            lastThunk = DateTime.UtcNow;

            if (!UtilityBeltPlugin.Instance.Core.Actions.IsValidObject(id)) {
                Dispose();
                return;
            }

            WorldObject wo = CoreManager.Current.WorldFilter[id];
            if (wo == null) {
                Dispose();
                return;
            }

            // Enhanced ghost detection
            if (UtilityBeltPlugin.Instance.MobCircles.EnhancedGhostFiltering.Value) {
                try {
                    int physics = CoreManager.Current.Actions.Underlying.GetPhysicsObjectPtr(id);
                    if (physics == 0) {
                        Dispose();
                        return;
                    }

                    if (wo.Values(LongValueKey.Behavior, 0) == 0x8000000) {
                        Dispose();
                        return;
                    }

                    string name = wo.Name;
                    if (string.IsNullOrEmpty(name) && oc != ObjectClass.Portal) {
                        Dispose();
                        return;
                    }

                }
                catch (Exception) {
                    Dispose();
                    return;
                }
            }

            var pos = PhysicsObject.GetPosition(id);
            if (pos == null) {
                Dispose();
                return;
            }

            if (pos.X == 0 && pos.Y == 0 && pos.Z == 0) {
                Dispose();
                return;
            }

            if (float.IsNaN(pos.X) || float.IsNaN(pos.Y) || float.IsNaN(pos.Z) ||
                float.IsInfinity(pos.X) || float.IsInfinity(pos.Y) || float.IsInfinity(pos.Z)) {
                Dispose();
                return;
            }

            var cameraPos = PhysicsObject.GetPosition(CoreManager.Current.CharacterFilter.Id);
            if (cameraPos == null) return;

            float distance = (float)Math.Sqrt(
                Math.Pow(pos.X - cameraPos.X, 2) +
                Math.Pow(pos.Y - cameraPos.Y, 2) +
                Math.Pow(pos.Z - cameraPos.Z, 2));

            bool outOfRange = distance > UtilityBeltPlugin.Instance.MobCircles.MaxRange.Value;
            bool tooClose = distance < UtilityBeltPlugin.Instance.MobCircles.MinRange.Value;
            bool typeEnabled = UtilityBeltPlugin.Instance.MobCircles.GetMobTypeEnabledByString(circleType);

            bool shouldShow = !outOfRange && !tooClose && typeEnabled;

            // Handle visibility with delay logic
            if (shouldShow) {
                lastVisibleTime = DateTime.UtcNow;
                wasVisible = true;
            }
            else if (wasVisible) {
                float removalDelay = UtilityBeltPlugin.Instance.MobCircles.RemovalDelay.Value;
                TimeSpan timeSinceVisible = DateTime.UtcNow - lastVisibleTime;

                if (timeSinceVisible.TotalSeconds < removalDelay) {
                    shouldShow = true;
                }
                else {
                    wasVisible = false;
                }
            }

            // Update marker visibility (only if marker exists)
            if (circleMarker != null) {
                if (shouldShow && !markerVisible) {
                    markerVisible = true;
                    circleMarker.Visible = true;
                }
                else if (!shouldShow && markerVisible) {
                    markerVisible = false;
                    circleMarker.Visible = false;
                }
            }
            else {
                // No D3D marker available - just track the visibility state
                markerVisible = shouldShow;
            }

            // Update visibility based on rendering mode
            if (useDirectX) {
                shouldShowDirectX = markerVisible;
                isVisible = markerVisible;
                if (circleMarker != null) {
                    circleMarker.Visible = false; // Hide D3D marker when using DirectX
                }
            }

            // Handle monster type processing
            if (force || needsProcess) {
                if (needsProcess) {
                    switch (oc) {
                        case ObjectClass.Monster:
                            if (wo.Values(LongValueKey.CreatureLevel, -1) > 0) {
                                needsProcess = false;
                            }
                            break;
                        case ObjectClass.Player:
                            if (wo.Values(LongValueKey.CreatureLevel, -1) > 0) {
                                needsProcess = false;
                            }
                            break;
                        default:
                            needsProcess = false;
                            break;
                    }
                }

                if (shouldShow) {
                    UpdateDisplay();
                }
            }
        }

        private void UpdateDisplay() {
            // Display update logic if needed
        }

        public void Dispose() {
            try {
                if (circleMarker != null) {
                    circleMarker.Dispose();
                    circleMarker = null;
                }
            }
            catch (Exception ex) {
                Logger.WriteToChat($"[MobCircles] Error disposing marker {id}: {ex.Message}");
            }
            UtilityBeltPlugin.Instance.MobCircles.AddToDestructionQueue(id);
        }
    }
    #endregion
}