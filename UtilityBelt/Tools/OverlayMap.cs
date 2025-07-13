using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Decal.Interop.Input;
using Microsoft.DirectX;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Dungeon;
using UtilityBelt.Lib.Maps.Markers;
using UtilityBelt.Lib.Settings;
using VirindiViewService;
using static UtilityBelt.Tools.VTankControl;
using UtilityBelt.Service.Lib.Settings;
using Microsoft.DirectX.Direct3D;
using System.Collections.Generic;
using ACE.DatLoader.FileTypes;
using ACE.DatLoader.Entity;
using Geometry = UtilityBelt.Lib.Geometry;

namespace UtilityBelt.Tools {
    [Name("OverlayMap")]
    [Summary("Provides ingame 3d map overlay.")]
    [FullDescription(@"You can use this tool to provide a custom 3d renderer in place of the default game 3d renderer.  Combining it with the video patch option allows you to lower cpu usage while still seeing what's going on in the game world.")]
    public class OverlayMap : ToolBase {
        #region Config
        [Summary("Enabled")]
        [Hotkey("OverlayMapToggle", "Toggle overlay map display")]
        public Setting<bool> Enabled = new Setting<bool>(false);

        [Summary("Only draw the map overlay when video patched")]
        public Setting<bool> OnlyDrawWhenVideoPatched = new Setting<bool>(true);

        [Summary("Environment Walls / Ceilings display options")]
        public readonly ColorToggleRenderOption DrawEnvironmentWallsCeilings = new ColorToggleRenderOption(true, 0x41FFFFFF, true, true);

        [Summary("Floor display options")]
        public readonly ColorToggleRenderOption DrawFloors = new ColorToggleRenderOption(true, 0x64F5F5F5, true, true);

        [Summary("Static Objects display options")]
        public readonly ColorToggleRenderOption DrawStaticObjects = new ColorToggleRenderOption(true, 0x1EF500F5, true, true);

        [Summary("Monster display options")]
        public readonly ColorToggleRenderOption DrawMonsters = new ColorToggleRenderOption(true, 0x30BB0000, true, true);

        [Summary("Other Character display options")]
        public readonly ColorToggleRenderOption DrawPlayers = new ColorToggleRenderOption(true, 0x3000FE99, true, true);

        [Summary("Your Character display options")]
        public readonly ColorToggleRenderOption DrawCharacter = new ColorToggleRenderOption(true, 0x3000FF00, true, true);

        [Summary("NPC display options")]
        public readonly ColorToggleRenderOption DrawNpcs = new ColorToggleRenderOption(true, 0x30404090, true, true);

        [Summary("Portal display options")]
        public readonly ColorToggleRenderOption DrawPortals = new ColorToggleRenderOption(true, 0x60AA00FE, true, true);
        #endregion // Config

        private Device D3Ddevice { get => UtilityBeltPlugin.Instance.D3Ddevice; }
        private bool isRunning = false;
        private bool forceReload = false;

        public int[] OtherTriIndexes { get; private set; }
        public int[] StaticTriIndexes { get; private set; }

        private IndexBuffer staticTriIndexBuffer;
        private IndexBuffer otherTriIndexBuffer;
        private IndexBuffer walkableTriIndexBuffer;
        private VertexBuffer vertexBuffer;
        private CustomVertex.PositionColored[] vertices;
        private IndexBuffer playerIndexBuffer;
        private VertexBuffer playerVertexBuffer;
        private int[] WalkableTriIndexes;

        private uint LoadedLandblock;

        private struct TrackedObject {
            public int SetupId;
            public ObjectClass ObjectClass;
        }

        private Dictionary<long, IndexBuffer> _objectGeometryIndexBuffers = new Dictionary<long, IndexBuffer>();
        private Dictionary<long, VertexBuffer> _objectGeometryVertexBuffers = new Dictionary<long, VertexBuffer>();
        private Dictionary<int, TrackedObject> _trackedObjects = new Dictionary<int, TrackedObject>();
        private List<int> _objectsToTryTrack = new List<int>();

        private HashSet<int> renderedThisFrame = new HashSet<int>();


        public LandblockGeometry LoadedLandblockGeometry { get; private set; }

        public OverlayMap(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();

            if (UBHelper.Core.GameState == UBHelper.GameState.In_Game) {
                TryStart();
            }
            else {
                UBHelper.Core.GameStateChanged += Core_GameStateChanged;
            }
            Changed += OverlayMapSettings_Changed;
        }

        private void Core_GameStateChanged(UBHelper.GameState previous, UBHelper.GameState new_state) {
            UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
            TryStart();
        }

        private void TryStart() {
            if (Enabled && !isRunning) {
                UB.Core.RenderFrame += Core_RenderFrame;
                UB.Core.WorldFilter.CreateObject += WorldFilter_CreateObject;
                UB.Core.WorldFilter.ReleaseObject += WorldFilter_ReleaseObject;
                isRunning = true;
            }
            else if (!Enabled && isRunning) {
                UB.Core.RenderFrame -= Core_RenderFrame;
                UB.Core.WorldFilter.CreateObject -= WorldFilter_CreateObject;
                UB.Core.WorldFilter.ReleaseObject -= WorldFilter_ReleaseObject;
                isRunning = false;
            }
        }
        private Vector3? GetCameraPosition() {
            try {
                var viewTransform = Camera.GetD3DViewTransform();

                // Extract camera position from view matrix
                // The camera position is the inverse translation of the view matrix
                var inverseView = Matrix.Invert(viewTransform);

                // Swap Y and Z to match world coordinate system
                return new Vector3(inverseView.M41, inverseView.M43, inverseView.M42);
            }
            catch (Exception) {
                return null;
            }
        }

        private Vector3 ConvertToWorldCoordinates(Vector3 objectPos) {
            try {
                const float LANDBLOCK_SIZE = 192.0f;

                // Get current camera landblock coordinates
                var cameraLandcell = CoreManager.Current.Actions.Landcell;
                var cameraLBX = (int)((cameraLandcell >> 24) & 0xFF);
                var cameraLBY = (int)((cameraLandcell >> 16) & 0xFF);

                // Calculate object's landblock from its position
                var objectLBX = (int)Math.Floor(objectPos.X / LANDBLOCK_SIZE);
                var objectLBY = (int)Math.Floor(objectPos.Y / LANDBLOCK_SIZE);

                // Convert to world coordinates with landblock offset
                var worldX = (objectPos.X % LANDBLOCK_SIZE) + (objectLBX - cameraLBX) * LANDBLOCK_SIZE;
                var worldY = (objectPos.Y % LANDBLOCK_SIZE) + (objectLBY - cameraLBY) * LANDBLOCK_SIZE;

                // Handle negative modulo
                if (worldX < 0) worldX += LANDBLOCK_SIZE;
                if (worldY < 0) worldY += LANDBLOCK_SIZE;

                return new Vector3(worldX, objectPos.Z, worldY);
            }
            catch {
                // Fall back to simple Y/Z swap
                return new Vector3(objectPos.X, objectPos.Z, objectPos.Y);
            }
        }

        private void TrackExistingObjects() {
            _trackedObjects.Clear();

            var cameraPos = GetCameraPosition();
            if (cameraPos == null) return;

            const float LANDBLOCK_SIZE = 192.0f;
            int currentLBX = (int)Math.Floor(cameraPos.Value.X / LANDBLOCK_SIZE);
            int currentLBY = (int)Math.Floor(cameraPos.Value.Y / LANDBLOCK_SIZE);

            using (var wos = CoreManager.Current.WorldFilter.GetLandscape()) {
                foreach (var wo in wos) {
                    // For monsters, only track if they're in our current landblock or immediately adjacent
                    if (wo.ObjectClass == ObjectClass.Monster) {
                        var pos = PhysicsObject.GetPosition(wo.Id);
                        if (pos != null) {
                            int monsterLBX = (int)Math.Floor(pos.X / LANDBLOCK_SIZE);
                            int monsterLBY = (int)Math.Floor(pos.Y / LANDBLOCK_SIZE);

                            int deltaLBX = Math.Abs(monsterLBX - currentLBX);
                            int deltaLBY = Math.Abs(monsterLBY - currentLBY);

                            // Only track monsters in current or immediately adjacent landblocks
                            if (deltaLBX <= 1 && deltaLBY <= 1) {
                                TryTrackObject(wo);
                                Logger.WriteToChat($"[OverlayMap] Tracking monster {wo.Name} from LB({monsterLBX},{monsterLBY})");
                            }
                            else {
                                Logger.WriteToChat($"[OverlayMap] Skipping distant monster {wo.Name} from LB({monsterLBX},{monsterLBY})");
                            }
                        }
                    }
                    else {
                        // Track all non-monsters normally
                        TryTrackObject(wo);
                    }
                }
            }
        }

        private bool TryTrackObject(WorldObject wo) {
            if (ShouldTrack(wo) && !_trackedObjects.ContainsKey(wo.Id)) {
                _trackedObjects.Add(wo.Id, new TrackedObject() {
                    ObjectClass = wo.ObjectClass,
                    SetupId = wo.Values(LongValueKey.Model)
                });
                return true;
            }
            return false;
        }

        private bool ShouldTrack(WorldObject wo) {
            if (!UB.Core.Actions.IsValidObject(wo.Id))
                return false;

            switch (wo.ObjectClass) {
                case ObjectClass.Player:
                    return DrawPlayers.Enabled && wo.Id != UB.Core.CharacterFilter.Id;

                case ObjectClass.Monster:
                    return DrawMonsters.Enabled;

                case ObjectClass.Portal:
                case ObjectClass.Lifestone:
                    return DrawPortals.Enabled;

                case ObjectClass.Npc:
                case ObjectClass.Vendor:
                    return DrawNpcs.Enabled;

                default:
                    return false;
            }
        }

        private void WorldFilter_CreateObject(object sender, CreateObjectEventArgs e) {
            try {
                _objectsToTryTrack.Add(e.New.Id);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void WorldFilter_ReleaseObject(object sender, ReleaseObjectEventArgs e) {
            try {
                _trackedObjects.Remove(e.Released.Id);
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void OverlayMapSettings_Changed(object sender, SettingChangedEventArgs e) {
            forceReload = true;
            TryStart();
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            try {
                CheckCurrentLandblock();
                Render();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        internal void Render() {
            if (OnlyDrawWhenVideoPatched.Value && !UB.Plugin.VideoPatch)
                return;

            D3Ddevice.Transform.View = Camera.GetD3DViewTransform();

            using (var stateBlock = new StateBlock(D3Ddevice, StateBlockType.All)) {
                stateBlock.Capture();

                D3Ddevice.Transform.World = Matrix.Identity;

                // set offset based on character position vs camera position
                Vector2 cameraVsPlayerOffset = Camera.GetCameraOffsetFromObj(CoreManager.Current.CharacterFilter.Id);
                D3Ddevice.Transform.World = Matrix.Translation(cameraVsPlayerOffset.X, 0, cameraVsPlayerOffset.Y);

                D3Ddevice.RenderState.CullMode = Cull.CounterClockwise;
                D3Ddevice.RenderState.Lighting = false;
                D3Ddevice.RenderState.DepthBias = 1;
                D3Ddevice.RenderState.DestinationBlend = Blend.InvSourceAlpha;
                D3Ddevice.RenderState.DiffuseMaterialSource = ColorSource.Color1;
                D3Ddevice.RenderState.AlphaTestEnable = false;
                D3Ddevice.SetTexture(0, null);

                D3Ddevice.RenderState.ZBufferEnable = true;
                D3Ddevice.RenderState.ZBufferWriteEnable = true;
                D3Ddevice.RenderState.ZBufferFunction = Compare.Always;

                D3Ddevice.RenderState.DestinationBlend = Blend.One;
                D3Ddevice.RenderState.SourceBlend = Blend.SourceAlpha;

                D3Ddevice.RenderState.FogEnable = true;
                D3Ddevice.RenderState.FogStart = 0;
                D3Ddevice.RenderState.FogEnd = 90;
                D3Ddevice.RenderState.FogColor = Color.FromArgb(255, 0, 20, 20);
                D3Ddevice.RenderState.FogDensity = 0.2f;

                RenderCurrentLandblock();
                RenderDynamicObjects();
                RenderPlayer();

                stateBlock.Apply();
            }

        }

        private void RenderPlayer() {
            if (!DrawCharacter.Enabled)
                return;

            RenderDynamicObject(DrawCharacter, UB.Core.CharacterFilter.Id, playerIndexBuffer, playerVertexBuffer, Cull.None);
        }

        private void RenderDynamicObjects() {
            renderedThisFrame.Clear(); // Reset each frame


            D3Ddevice.VertexFormat = CustomVertex.PositionColored.Format;

            if (_objectsToTryTrack.Count > 0) {
                foreach (var objToTrack in _objectsToTryTrack) {
                    TryTrackObject(UB.Core.WorldFilter[objToTrack]);
                }
                _objectsToTryTrack.Clear();
            }

            Logger.WriteToChat($"[OverlayMap] RenderDynamicObjects called with {_trackedObjects.Count} tracked objects");

            foreach (var kv in _trackedObjects) {
                if (!UB.Core.Actions.IsValidObject(kv.Key))
                    continue;

                var wo = UB.Core.WorldFilter[kv.Key];
                Logger.WriteToChat($"[OverlayMap] Processing object {kv.Key}: {wo?.Name} ({kv.Value.ObjectClass})");

                IndexBuffer woIndexBuffer;
                VertexBuffer woVertexBuffer;
                ColorToggleRenderOption setting = null;
                Cull cullMode = Cull.CounterClockwise;

                switch (kv.Value.ObjectClass) {
                    case ObjectClass.Player:
                        setting = DrawPlayers;
                        Logger.WriteToChat($"[OverlayMap] Player setting enabled: {setting.Enabled.Value}");
                        break;

                    case ObjectClass.Monster:
                        setting = DrawMonsters;
                        Logger.WriteToChat($"[OverlayMap] Monster setting enabled: {setting.Enabled.Value}");
                        break;

                    case ObjectClass.Portal:
                    case ObjectClass.Lifestone:
                        setting = DrawPortals;
                        Logger.WriteToChat($"[OverlayMap] Portal setting enabled: {setting.Enabled.Value}");
                        cullMode = Cull.None;
                        break;

                    case ObjectClass.Npc:
                    case ObjectClass.Vendor:
                        setting = DrawNpcs;
                        Logger.WriteToChat($"[OverlayMap] NPC setting enabled: {setting.Enabled.Value}");
                        break;
                }

                EnsureTrackedObjectBuffers(kv.Value.SetupId, setting.Color);
                var key = (kv.Value.SetupId << 32) + setting.Color;
                var hasIndexBuffer = _objectGeometryIndexBuffers.TryGetValue(key, out woIndexBuffer);
                var hasVertexBuffer = _objectGeometryVertexBuffers.TryGetValue(key, out woVertexBuffer);

                Logger.WriteToChat($"[OverlayMap] Buffers for {wo?.Name}: Index={hasIndexBuffer}, Vertex={hasVertexBuffer}");

                if (hasIndexBuffer && hasVertexBuffer) {
                    Logger.WriteToChat($"[OverlayMap] About to call RenderDynamicObject for {wo?.Name}");
                    RenderDynamicObject(setting, kv.Key, woIndexBuffer, woVertexBuffer, cullMode);
                }
                else {
                    Logger.WriteToChat($"[OverlayMap] Missing buffers for {wo?.Name}");
                }
            }
        }

        private Vector3 ConvertToWorldCoordinates(int objectId, Vector3 objectPos) {
            try {
                // Get camera landblock coordinates
                var cameraLandcell = CoreManager.Current.Actions.Landcell;
                var cameraLBX = (int)((cameraLandcell >> 24) & 0xFF);
                var cameraLBY = (int)((cameraLandcell >> 16) & 0xFF);

                // Get object landblock coordinates (estimate from position)
                var objectLBX = (int)(objectPos.X / 192.0f);
                var objectLBY = (int)(objectPos.Y / 192.0f);

                // Convert to world coordinates with landblock offset
                return new Vector3(
                    (objectPos.X % 192.0f) + (objectLBX - cameraLBX) * 192.0f,
                    objectPos.Z,
                    (objectPos.Y % 192.0f) + (objectLBY - cameraLBY) * 192.0f
                );
            }
            catch {
                // Fall back to simple Y/Z swap
                return new Vector3(objectPos.X, objectPos.Z, objectPos.Y);
            }
        }

        private void RenderDynamicObject(ColorToggleRenderOption setting, int id, IndexBuffer woIndexBuffer, VertexBuffer woVertexBuffer, Cull cullMode) {
            if (setting.Enabled.Value) {
                // Check if we've already rendered this monster this frame
                if (renderedThisFrame.Contains(id)) {
                    return; // Skip - already rendered
                }
                renderedThisFrame.Add(id);
                var pos = PhysicsObject.GetPosition(id);
                if (pos == null)
                    return;
                // Basic position validation only
                if (pos.X == 0 && pos.Y == 0 && pos.Z == 0) return;
                if (float.IsNaN(pos.X) || float.IsNaN(pos.Y) || float.IsNaN(pos.Z)) return;
                if (float.IsInfinity(pos.X) || float.IsInfinity(pos.Y) || float.IsInfinity(pos.Z)) return;

                var wo = UB.Core.WorldFilter[id];
                Vector3 renderPos = new Vector3(pos.X, pos.Z, pos.Y);

                // Apply camera offset from object
                var offset = Camera.GetCameraOffsetFromObj(id);
                renderPos.X += offset.X;
                renderPos.Z += offset.Y;

                // Apply cross-landblock offset for monsters
                if (wo != null && wo.ObjectClass == ObjectClass.Monster) {
                    var cameraPos = GetCameraPosition();
                    if (cameraPos != null) {
                        float distanceX = Math.Abs(pos.X - cameraPos.Value.X);
                        float distanceY = Math.Abs(pos.Y - cameraPos.Value.Y);

                        if (distanceX > 100 || distanceY > 100) {
                            // This is a cross-landblock monster

                            // FIRST: Check if it's in an adjacent landblock (not distant)
                            const float LANDBLOCK_SIZE = 192.0f;
                            int cameraLBX = (int)Math.Floor(cameraPos.Value.X / LANDBLOCK_SIZE);
                            int cameraLBY = (int)Math.Floor(cameraPos.Value.Y / LANDBLOCK_SIZE);
                            int monsterLBX = (int)Math.Floor(pos.X / LANDBLOCK_SIZE);
                            int monsterLBY = (int)Math.Floor(pos.Y / LANDBLOCK_SIZE);

                            int deltaLBX = Math.Abs(monsterLBX - cameraLBX);
                            int deltaLBY = Math.Abs(monsterLBY - cameraLBY);

                            // Only render if monster is in immediately adjacent landblock
                            if (deltaLBX > 1 || deltaLBY > 1) {
                                Logger.WriteToChat($"[OverlayMap] Skipping distant {wo.Name} - too far (delta {deltaLBX},{deltaLBY})");
                                return; // Skip monsters from distant landblocks
                            }

                            // Apply offset logic only for adjacent landblocks
                            float offsetX = 0, offsetY = 0;
                            if (pos.X < 50 && cameraPos.Value.X > 150) {
                                offsetX = 192;
                            }
                            else if (pos.X > 150 && cameraPos.Value.X < 50) {
                                offsetX = -192;
                            }
                            if (pos.Y < 50 && cameraPos.Value.Y > 150) {
                                offsetY = 192;
                            }
                            else if (pos.Y > 150 && cameraPos.Value.Y < 50) {
                                offsetY = -192;
                            }

                            // Only render if we have a valid offset
                            if (offsetX == 0 && offsetY == 0) {
                                Logger.WriteToChat($"[OverlayMap] Skipping {wo.Name} - no valid offset");
                                return;
                            }

                            renderPos = new Vector3(pos.X + offsetX, pos.Z, pos.Y + offsetY);
                            Logger.WriteToChat($"[OverlayMap] Adjacent landblock {wo.Name}: Applied offset ({offsetX}, {offsetY})");
                        }
                    }
                }

                var rot = (float)Geometry.QuaternionToHeading(PhysicsObject.GetRot(id));
                var world = Matrix.Identity;
                var rotWorld = Matrix.Identity;
                rotWorld.RotateY(rot - (float)Math.PI);
                world.Translate(renderPos);
                D3Ddevice.SetTransform(TransformType.World, rotWorld * world);
                RenderWithSettings(setting, woVertexBuffer, woIndexBuffer, cullMode);
            }
        }

        private void EnsureTrackedObjectBuffers(int setupId, int color) {
            var key = (setupId << 32) + color;
            if (!_objectGeometryIndexBuffers.ContainsKey(key)) {
                var geometry = new DynamicObjectGeometry((uint)setupId);
                var geometryVertices = new CustomVertex.PositionColored[geometry.Vertices.Count];
                for (var i = 0; i < geometry.Vertices.Count; i++) {
                    geometryVertices[i] = new CustomVertex.PositionColored(new Vector3(
                        geometry.Vertices[i].X,
                        geometry.Vertices[i].Z,
                        geometry.Vertices[i].Y
                    ), color);
                }
                var geometryVertexBuffer = new VertexBuffer(geometryVertices[0].GetType(), geometryVertices.Length, D3Ddevice, Usage.WriteOnly, CustomVertex.PositionColored.Format, Pool.Managed);
                geometryVertexBuffer.SetData(geometryVertices, 0, LockFlags.None);

                var triIndexes = new List<int>();
                foreach (var triIndex in geometry.Triangles) {
                    triIndexes.AddRange(triIndex);
                }

                if (triIndexes.Count > 0) {
                    var geometryTriIndexBuffer = new IndexBuffer(triIndexes[0].GetType(), triIndexes.Count, D3Ddevice, Usage.None, Pool.Managed);
                    geometryTriIndexBuffer.SetData(triIndexes.ToArray(), 0, LockFlags.None);
                    _objectGeometryIndexBuffers.Add(key, geometryTriIndexBuffer);
                    _objectGeometryVertexBuffers.Add(key, geometryVertexBuffer);
                }
            }
        }

        private void RenderCurrentLandblock() {
            D3Ddevice.VertexFormat = CustomVertex.PositionColored.Format;

            RenderWithSettings(DrawEnvironmentWallsCeilings, vertexBuffer, otherTriIndexBuffer);
            RenderWithSettings(DrawFloors, vertexBuffer, walkableTriIndexBuffer, Cull.None);
            RenderWithSettings(DrawStaticObjects, vertexBuffer, staticTriIndexBuffer);
        }

        private void RenderWithSettings(ColorToggleRenderOption setting, VertexBuffer vertexBuffer, IndexBuffer indexBuffer, Cull cullMode = Cull.CounterClockwise) {
            if (setting.Enabled.Value && indexBuffer != null && indexBuffer.SizeInBytes / sizeof(int) > 0) {
                D3Ddevice.SetStreamSource(0, vertexBuffer, 0);
                D3Ddevice.RenderState.CullMode = cullMode;
                D3Ddevice.Indices = indexBuffer;
                if (setting.DrawWireFrame) {
                    D3Ddevice.RenderState.FillMode = FillMode.WireFrame;
                    D3Ddevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, 0, 0, indexBuffer.SizeInBytes / sizeof(int), 0, indexBuffer.SizeInBytes / sizeof(int) / 3);
                }
                if (setting.DrawSolid) {
                    D3Ddevice.RenderState.FillMode = FillMode.Solid;
                    D3Ddevice.DrawIndexedPrimitives(PrimitiveType.TriangleList, 0, 0, indexBuffer.SizeInBytes / sizeof(int), 0, indexBuffer.SizeInBytes / sizeof(int) / 3);
                }
            }
        }

        private void CheckCurrentLandblock() {
            var currentLb = (uint)(CoreManager.Current.Actions.Landcell & 0xFFFF0000);
            if (forceReload || currentLb != LoadedLandblock) {
                LoadedLandblockGeometry = new LandblockGeometry(currentLb);
                LoadedLandblock = currentLb;
                TrackExistingObjects();
                MakeBuffers();
            }

            forceReload = false;
        }

        private void MakeBuffers() {
            DestroyBuffers();

            vertices = new CustomVertex.PositionColored[LoadedLandblockGeometry.Vertices.Count];
            int color;
            for (var i = 0; i < LoadedLandblockGeometry.Vertices.Count; i++) {
                switch (LoadedLandblockGeometry.VerticesTypes[i]) {
                    case LandblockGeometry.GeometryType.Floor:
                        color = DrawFloors.Color;
                        break;
                    case LandblockGeometry.GeometryType.StaticObject:
                        color = DrawStaticObjects.Color;
                        break;
                    default:
                        color = DrawEnvironmentWallsCeilings.Color;
                        break;
                }

                vertices[i] = new CustomVertex.PositionColored(new Vector3(
                    LoadedLandblockGeometry.Vertices[i].X,
                    LoadedLandblockGeometry.Vertices[i].Z,
                    LoadedLandblockGeometry.Vertices[i].Y
                ), color);
            }

            vertexBuffer = new VertexBuffer(vertices[0].GetType(), vertices.Length, D3Ddevice, Usage.WriteOnly, CustomVertex.PositionColored.Format, Pool.Managed);
            vertexBuffer.SetData(vertices, 0, LockFlags.None);

            if (DrawFloors.Enabled) {
                var walkableTriIndexes = new List<int>();
                foreach (var triIndexes in LoadedLandblockGeometry.WalkableTriangles) {
                    walkableTriIndexes.AddRange(triIndexes);
                }

                this.WalkableTriIndexes = walkableTriIndexes.ToArray();
                if (WalkableTriIndexes.Length > 0) {
                    walkableTriIndexBuffer = new IndexBuffer(walkableTriIndexes[0].GetType(), walkableTriIndexes.Count, D3Ddevice, Usage.None, Pool.Managed);
                    walkableTriIndexBuffer.SetData(this.WalkableTriIndexes, 0, LockFlags.None);
                }
            }

            if (DrawEnvironmentWallsCeilings.Enabled) {
                var otherTriIndexes = new List<int>();
                foreach (var triIndexes in LoadedLandblockGeometry.OtherTriangles) {
                    otherTriIndexes.AddRange(triIndexes);
                }

                this.OtherTriIndexes = otherTriIndexes.ToArray();
                if (OtherTriIndexes.Length > 0) {
                    otherTriIndexBuffer = new IndexBuffer(otherTriIndexes[0].GetType(), otherTriIndexes.Count, D3Ddevice, Usage.None, Pool.Managed);
                    otherTriIndexBuffer.SetData(this.OtherTriIndexes, 0, LockFlags.None);
                }
            }

            if (DrawStaticObjects.Enabled) {
                var staticTriIndexes = new List<int>();
                foreach (var triIndexes in LoadedLandblockGeometry.StaticTriangles) {
                    staticTriIndexes.AddRange(triIndexes);
                }

                this.StaticTriIndexes = staticTriIndexes.ToArray();
                if (StaticTriIndexes.Length > 0) {
                    staticTriIndexBuffer = new IndexBuffer(staticTriIndexes[0].GetType(), staticTriIndexes.Count, D3Ddevice, Usage.None, Pool.Managed);
                    staticTriIndexBuffer.SetData(this.StaticTriIndexes, 0, LockFlags.None);
                }
            }

            var setupId = (uint)UB.Core.WorldFilter[UB.Core.CharacterFilter.Id].Values(LongValueKey.Model);
            var playerGeometry = new DynamicObjectGeometry(setupId);

            var playerVertices = new CustomVertex.PositionColored[playerGeometry.Vertices.Count];
            for (var i = 0; i < playerGeometry.Vertices.Count; i++) {
                playerVertices[i] = new CustomVertex.PositionColored(new Vector3(
                    playerGeometry.Vertices[i].X,
                    playerGeometry.Vertices[i].Z,
                    playerGeometry.Vertices[i].Y
                ), DrawCharacter.Color);
            }

            playerVertexBuffer = new VertexBuffer(playerVertices[0].GetType(), playerVertices.Length, D3Ddevice, Usage.WriteOnly, CustomVertex.PositionColored.Format, Pool.Managed);
            playerVertexBuffer.SetData(playerVertices, 0, LockFlags.None);

            var playerTriIndexes = new List<int>();
            foreach (var triIndex in playerGeometry.Triangles) {
                playerTriIndexes.AddRange(triIndex);
            }

            if (playerTriIndexes.Count > 0) {
                playerIndexBuffer = new IndexBuffer(playerTriIndexes[0].GetType(), playerTriIndexes.Count, D3Ddevice, Usage.None, Pool.Managed);
                playerIndexBuffer.SetData(playerTriIndexes.ToArray(), 0, LockFlags.None);
            }
        }

        private void DestroyBuffers() {
            walkableTriIndexBuffer?.Dispose();
            otherTriIndexBuffer?.Dispose();
            staticTriIndexBuffer?.Dispose();
            vertexBuffer?.Dispose();
            playerIndexBuffer?.Dispose();
            playerVertexBuffer?.Dispose();

            foreach (var indexBuffer in _objectGeometryIndexBuffers.Values) {
                indexBuffer.Dispose();
            }

            foreach (var vertexBuffer in _objectGeometryVertexBuffers.Values) {
                vertexBuffer.Dispose();
            }

            _objectGeometryIndexBuffers.Clear();
            _objectGeometryVertexBuffers.Clear();
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    Changed -= OverlayMapSettings_Changed;
                    UB.Core.WorldFilter.CreateObject -= WorldFilter_CreateObject;
                    UB.Core.WorldFilter.ReleaseObject -= WorldFilter_ReleaseObject;
                    DestroyBuffers();
                }
                disposedValue = true;
            }
        }
    }
}