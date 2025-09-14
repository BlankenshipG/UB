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
using System.Linq;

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

        [Summary("Monster range bubble display options")]
        public readonly BubbleRenderOption DrawMonsterRangeBubbles = new BubbleRenderOption(false, 0x64FF0000, true, true, true, 8.0f, 0, 4.0f, 32);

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

        // Monster range bubble buffers
        private VertexBuffer sphereBubbleVertexBuffer;
        private IndexBuffer sphereBubbleIndexBuffer;
        private VertexBuffer groundCircleBubbleVertexBuffer;
        private IndexBuffer groundCircleBubbleIndexBuffer;
        private CustomVertex.PositionColored[] sphereBubbleVertices;
        private int[] sphereBubbleIndices;
        private CustomVertex.PositionColored[] groundCircleBubbleVertices;
        private int[] groundCircleBubbleIndices;
        private Dictionary<int, (Vector3 center, float radius)> monsterGroupBubbles = new Dictionary<int, (Vector3 center, float radius)>();
        private HashSet<int> renderedBubblesThisFrame = new HashSet<int>();

        private uint LoadedLandblock;

        private struct TrackedObject {
            public int SetupId;
            public ObjectClass ObjectClass;
        }

        private Dictionary<long, IndexBuffer> _objectGeometryIndexBuffers = new Dictionary<long, IndexBuffer>();
        private Dictionary<long, VertexBuffer> _objectGeometryVertexBuffers = new Dictionary<long, VertexBuffer>();
        private Dictionary<int, TrackedObject> _trackedObjects = new Dictionary<int, TrackedObject>();
        private List<int> _objectsToTryTrack = new List<int>();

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

        private void TrackExistingObjects() {
            _trackedObjects.Clear();
            using (var wos = CoreManager.Current.WorldFilter.GetLandscape()) {
                foreach (var wo in wos) {
                    TryTrackObject(wo);
                }
            }
        }

        private void TryTrackObject(WorldObject wo) {
            if (ShouldTrack(wo) && !_trackedObjects.ContainsKey(wo.Id)) {
                _trackedObjects.Add(wo.Id, new TrackedObject() {
                    ObjectClass = wo.ObjectClass,
                    SetupId = wo.Values(LongValueKey.Model)
                });
            }
        }

        private bool ShouldTrack(WorldObject wo) {
            if (!UB.Core.Actions.IsValidObject(wo.Id))
                return false;

            switch (wo.ObjectClass) {
                case ObjectClass.Player:
                    return DrawPlayers.Enabled && wo.Id != UB.Core.CharacterFilter.Id;

                    case ObjectClass.Monster:
                        // Track monsters if either monster rendering OR range bubbles are enabled
                        return DrawMonsters.Enabled || DrawMonsterRangeBubbles.Enabled;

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
            renderedBubblesThisFrame.Clear(); // Reset bubble tracking each frame
            D3Ddevice.VertexFormat = CustomVertex.PositionColored.Format;

            // For range bubbles: filter monsters to avoid overlap and check distance
            var playerPos = PhysicsObject.GetPosition(UB.Core.CharacterFilter.Id);
            var monstersToRenderBubbles = new List<int>();
            var allMonstersInRange = new List<int>(); // Track all monsters that should show bubbles

            if (DrawMonsterRangeBubbles.Enabled.Value && playerPos != null) {
                var monsters = _trackedObjects.Where(kv => kv.Value.ObjectClass == ObjectClass.Monster && UB.Core.Actions.IsValidObject(kv.Key)).ToList();
                var filteredMonsters = new List<int>();

                foreach (var monster in monsters) {
                    var monsterPos = PhysicsObject.GetPosition(monster.Key);
                    if (monsterPos == null) continue;

                    // Check if player is outside the range (only show bubble if player is outside aggro range)
                    float distanceToPlayer = (float)Math.Sqrt(
                        Math.Pow(monsterPos.X - playerPos.X, 2) +
                        Math.Pow(monsterPos.Y - playerPos.Y, 2) +
                        Math.Pow(monsterPos.Z - playerPos.Z, 2));

                    WorldObject MonsterWO = UB.Core.WorldFilter[monster.Key];
                    uint weenieId = (uint)MonsterWO.Values(LongValueKey.Type);
                    float aggroRange = MobRanges.GetAggroRange(weenieId);
                    if (distanceToPlayer > aggroRange) {
                        filteredMonsters.Add(monster.Key);
                    }
                }

                // Group nearby monsters and create combined bubbles
                var monsterGroups = new List<List<int>>();
                var processedMonsters = new HashSet<int>();
                float GROUPING_DISTANCE = DrawMonsterRangeBubbles.MonsterGroupingDistance.Value;

                // Create groups of nearby monsters
                foreach (var monsterId in filteredMonsters) {
                    if (processedMonsters.Contains(monsterId)) continue;

                    var group = new List<int> { monsterId };
                    processedMonsters.Add(monsterId);
                    var monsterPos = PhysicsObject.GetPosition(monsterId);
                    if (monsterPos == null) continue;

                    // Find all other monsters within grouping distance
                    foreach (var otherMonsterId in filteredMonsters) {
                        if (processedMonsters.Contains(otherMonsterId)) continue;

                        var otherPos = PhysicsObject.GetPosition(otherMonsterId);
                        if (otherPos == null) continue;

                        float distance = (float)Math.Sqrt(
                            Math.Pow(monsterPos.X - otherPos.X, 2) +
                            Math.Pow(monsterPos.Y - otherPos.Y, 2) +
                            Math.Pow(monsterPos.Z - otherPos.Z, 2));

                        if (distance <= GROUPING_DISTANCE) {
                            group.Add(otherMonsterId);
                            processedMonsters.Add(otherMonsterId);
                        }
                    }

                    monsterGroups.Add(group);
                }

                // Store group information for rendering
                monsterGroupBubbles = new Dictionary<int, (Vector3 center, float radius)>();

                // Collect all monsters that should show bubbles (both grouped and individual)
                foreach (var group in monsterGroups) {
                    allMonstersInRange.AddRange(group);
                }
                foreach (var group in monsterGroups) {
                    if (group.Count == 1) {
                        // Single monster - use original behavior
                        monstersToRenderBubbles.Add(group[0]);
                    }
                    else {
                        // Multiple monsters - calculate combined bubble
                        var positions = new List<Vector3>();
                        var ranges = new List<float>();

                        foreach (var monsterId in group) {
                            var pos = PhysicsObject.GetPosition(monsterId);
                            if (pos != null) {
                                positions.Add(new Vector3(pos.X, pos.Y, pos.Z));

                                var monster = UB.Core.WorldFilter[monsterId];
                                uint weenieId = (uint)monster.Values(LongValueKey.Type);
                                float aggroRange = MobRanges.GetAggroRange(weenieId);
                                ranges.Add(aggroRange);
                            }
                        }

                        if (positions.Count > 1) {
                            // Calculate centroid (center point of group)
                            Vector3 centroid = new Vector3(
                                positions.Average(p => p.X),
                                positions.Average(p => p.Y),
                                positions.Average(p => p.Z)
                            );

                            // Calculate required radius to cover all monsters' ranges from centroid
                            float maxRadius = 0f;
                            for (int i = 0; i < positions.Count; i++) {
                                float distanceFromCentroid = (float)Math.Sqrt(
                                    Math.Pow(positions[i].X - centroid.X, 2) +
                                    Math.Pow(positions[i].Y - centroid.Y, 2) +
                                    Math.Pow(positions[i].Z - centroid.Z, 2));

                                float requiredRadius = distanceFromCentroid + ranges[i];
                                maxRadius = Math.Max(maxRadius, requiredRadius);
                            }

                            // Use the first monster in group as the representative, store the group data
                            int representativeMonsterId = group[0];
                            monsterGroupBubbles[representativeMonsterId] = (centroid, maxRadius);
                            monstersToRenderBubbles.Add(representativeMonsterId);
                        }
                    }
                }
            }

            if (_objectsToTryTrack.Count > 0) {
                foreach (var objToTrack in _objectsToTryTrack) {
                    TryTrackObject(UB.Core.WorldFilter[objToTrack]);
                }
                _objectsToTryTrack.Clear();
            }

            foreach (var kv in _trackedObjects) {
                if (!UB.Core.Actions.IsValidObject(kv.Key))
                    continue;

                IndexBuffer woIndexBuffer;
                VertexBuffer woVertexBuffer;
                ColorToggleRenderOption setting = null;
                Cull cullMode = Cull.CounterClockwise;
                switch (kv.Value.ObjectClass) {
                    case ObjectClass.Player:
                        setting = DrawPlayers;
                        break;
                    
                    case ObjectClass.Monster:
                        setting = DrawMonsters;

                        // Hide monsters when within aggro range if setting is enabled
                        if (DrawMonsterRangeBubbles.HideMonstersWithinAggroRange.Value && playerPos != null) {
                            var monsterPos = PhysicsObject.GetPosition(kv.Key);
                            if (monsterPos != null) {
                                float distanceToPlayer = (float)Math.Sqrt(
                                    Math.Pow(monsterPos.X - playerPos.X, 2) +
                                    Math.Pow(monsterPos.Y - playerPos.Y, 2) +
                                    Math.Pow(monsterPos.Z - playerPos.Z, 2));
                                WorldObject MonsterWO = UB.Core.WorldFilter[kv.Key];
                                uint weenieId = (uint)MonsterWO.Values(LongValueKey.Type);
                                float aggroRange = MobRanges.GetAggroRange(weenieId);
                                if (distanceToPlayer <= aggroRange) {
                                    continue; // Skip drawing this monster
                                }
                            }
                        }

                        // Render range bubble only for representative monsters
                        if (monstersToRenderBubbles.Contains(kv.Key)) {
                            RenderMonsterRangeBubble(kv.Key);
                        }
                        break;

                    case ObjectClass.Portal:
                    case ObjectClass.Lifestone:
                        setting = DrawPortals;
                        cullMode = Cull.None;
                        break;

                    case ObjectClass.Npc:
                    case ObjectClass.Vendor:
                        setting = DrawNpcs;
                        break;
                }

                EnsureTrackedObjectBuffers(kv.Value.SetupId, setting.Color);
                var key = (kv.Value.SetupId << 32) + setting.Color;
                var hasIndexBuffer = _objectGeometryIndexBuffers.TryGetValue(key, out woIndexBuffer);
                var hasVertexBuffer = _objectGeometryVertexBuffers.TryGetValue(key, out woVertexBuffer);

                if (hasIndexBuffer && hasVertexBuffer) {
                    RenderDynamicObject(setting, kv.Key, woIndexBuffer, woVertexBuffer, cullMode);
                }
            }
        }

        private void RenderMonsterRangeBubble(int monsterId) {
            // Check if we've already rendered this monster's bubble this frame
            if (renderedBubblesThisFrame.Contains(monsterId)) {
                return; // Skip - already rendered
            }
            renderedBubblesThisFrame.Add(monsterId);

            Vector3 renderPos;
            float aggroRange;

            // Check if this is a group bubble
            if (monsterGroupBubbles.TryGetValue(monsterId, out var groupData)) {
                // Use group center and radius
                renderPos = new Vector3(groupData.center.X, groupData.center.Z, groupData.center.Y);
                aggroRange = groupData.radius;
            }
            else {
                // Single monster - use original behavior
                var pos = PhysicsObject.GetPosition(monsterId);
                if (pos == null) return;

                // Basic position validation
                if (pos.X == 0 && pos.Y == 0 && pos.Z == 0) return;
                if (float.IsNaN(pos.X) || float.IsNaN(pos.Y) || float.IsNaN(pos.Z)) return;
                if (float.IsInfinity(pos.X) || float.IsInfinity(pos.Y) || float.IsInfinity(pos.Z)) return;

                renderPos = new Vector3(pos.X, pos.Z, pos.Y);

                // Get individual monster range
                var monster = UB.Core.WorldFilter[monsterId];
                uint weenieId = (uint)monster.Values(LongValueKey.Type);
                aggroRange = MobRanges.GetAggroRange(weenieId);
            }

            // Render the appropriate bubble type using line rendering
            if (DrawMonsterRangeBubbles.MonsterRangeDisplayType.Value == 0) {
                // Use the aggro range we calculated above (either individual or group)
                float scale = aggroRange;
                var scaleMatrix = Matrix.Scaling(scale, scale, scale);
                var translateMatrix = Matrix.Translation(renderPos);
                var world = scaleMatrix * translateMatrix;
                D3Ddevice.SetTransform(TransformType.World, world);

                UpdateBubbleColors();
                RenderBubbleLines(DrawMonsterRangeBubbles, sphereBubbleVertexBuffer, sphereBubbleIndexBuffer);
            }
            else {
                // Use standard flat ground circle with the aggro range we calculated above
                float scale = aggroRange;
                var scaleMatrix = Matrix.Scaling(scale, scale, scale);
                var translateMatrix = Matrix.Translation(renderPos);
                var world = scaleMatrix * translateMatrix;
                D3Ddevice.SetTransform(TransformType.World, world);

                UpdateBubbleColors();
                RenderBubbleLines(DrawMonsterRangeBubbles, groundCircleBubbleVertexBuffer, groundCircleBubbleIndexBuffer);
            }
        }

        private void RenderDynamicObject(ColorToggleRenderOption setting, int id, IndexBuffer woIndexBuffer, VertexBuffer woVertexBuffer, Cull cullMode) {
            if (setting.Enabled.Value) {
                var pos = PhysicsObject.GetPosition(id);
                if (pos == null)
                    return;
                var rot = (float)Geometry.QuaternionToHeading(PhysicsObject.GetRot(id));
                var world = Matrix.Identity;
                var rotWorld = Matrix.Identity;
                rotWorld.RotateY(rot - (float)Math.PI);
                world.Translate(new Vector3(pos.X, pos.Z, pos.Y));

                D3Ddevice.SetTransform(TransformType.World, rotWorld * world);
                RenderWithSettings(setting, woVertexBuffer, woIndexBuffer, cullMode);
            }
        }

        private void UpdateBubbleColors() {
            // Update sphere bubble colors
            if (sphereBubbleVertices != null && sphereBubbleVertexBuffer != null) {
                for (int i = 0; i < sphereBubbleVertices.Length; i++) {
                    sphereBubbleVertices[i].Color = DrawMonsterRangeBubbles.Color;
                }
                sphereBubbleVertexBuffer.SetData(sphereBubbleVertices, 0, LockFlags.None);
            }

            // Update ground circle bubble colors
            if (groundCircleBubbleVertices != null && groundCircleBubbleVertexBuffer != null) {
                for (int i = 0; i < groundCircleBubbleVertices.Length; i++) {
                    groundCircleBubbleVertices[i].Color = DrawMonsterRangeBubbles.Color;
                }
                groundCircleBubbleVertexBuffer.SetData(groundCircleBubbleVertices, 0, LockFlags.None);
            }
        }

        private void RenderBubbleLines(ColorToggleRenderOption setting, VertexBuffer vertexBuffer, IndexBuffer indexBuffer) {
            if (setting.Enabled.Value && indexBuffer != null && indexBuffer.SizeInBytes / sizeof(int) > 0) {
                // Save current render states to avoid affecting other rendering
                var previousZFunc = D3Ddevice.RenderState.ZBufferFunction;
                var previousZWriteEnable = D3Ddevice.RenderState.ZBufferWriteEnable;

                try {
                    // Set proper depth testing for range bubbles to be occluded by objects
                    D3Ddevice.RenderState.ZBufferFunction = Compare.LessEqual;
                    D3Ddevice.RenderState.ZBufferWriteEnable = false; // Don't write to depth buffer

                    D3Ddevice.SetStreamSource(0, vertexBuffer, 0);
                    D3Ddevice.RenderState.CullMode = Cull.None;
                    D3Ddevice.Indices = indexBuffer;

                    // For range bubbles, we only want wireframe (lines)
                    if (setting.DrawWireFrame) {
                        D3Ddevice.RenderState.FillMode = FillMode.WireFrame;
                        D3Ddevice.DrawIndexedPrimitives(PrimitiveType.LineList, 0, 0,
                            indexBuffer.SizeInBytes / sizeof(int), 0, indexBuffer.SizeInBytes / sizeof(int) / 2);
                    }

                    // For solid mode, we can draw the lines with wider appearance
                    if (setting.DrawSolid) {
                        D3Ddevice.RenderState.FillMode = FillMode.Solid;
                        D3Ddevice.DrawIndexedPrimitives(PrimitiveType.LineList, 0, 0,
                            indexBuffer.SizeInBytes / sizeof(int), 0, indexBuffer.SizeInBytes / sizeof(int) / 2);
                    }
                }
                finally {
                    // Restore previous render states to avoid affecting other rendering
                    D3Ddevice.RenderState.ZBufferFunction = previousZFunc;
                    D3Ddevice.RenderState.ZBufferWriteEnable = previousZWriteEnable;
                }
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

        private void RenderWithSettings(ColorToggleRenderOption setting, VertexBuffer vertexBuffer, IndexBuffer indexBuffer, Cull cullMode=Cull.CounterClockwise) {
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

            // Create range bubble geometry if enabled
            if (DrawMonsterRangeBubbles.Enabled) {
                CreateRangeBubbleGeometry();
            }
        }

        private void DestroyBuffers() {
            walkableTriIndexBuffer?.Dispose();
            otherTriIndexBuffer?.Dispose();
            staticTriIndexBuffer?.Dispose();
            vertexBuffer?.Dispose();
            playerIndexBuffer?.Dispose();
            playerVertexBuffer?.Dispose();

            // Dispose range bubble buffers
            sphereBubbleVertexBuffer?.Dispose();
            sphereBubbleIndexBuffer?.Dispose();
            groundCircleBubbleVertexBuffer?.Dispose();
            groundCircleBubbleIndexBuffer?.Dispose();

            foreach (var indexBuffer in _objectGeometryIndexBuffers.Values) {
                indexBuffer.Dispose();
            }

            foreach (var vertexBuffer in _objectGeometryVertexBuffers.Values) {
                vertexBuffer.Dispose();
            }

            _objectGeometryIndexBuffers.Clear();
            _objectGeometryVertexBuffers.Clear();
        }

        private void CreateRangeBubbleGeometry() {
            CreateSphereRangeBubbleGeometry();
            CreateGroundCircleRangeBubbleGeometry();
        }

        private void CreateSphereRangeBubbleGeometry() {
            int density = Math.Max(4, Math.Min(16, 8)); // Use fixed density for now
            int latLines = density;
            int lonLines = density * 2;

            List<CustomVertex.PositionColored> vertices = new List<CustomVertex.PositionColored>();
            List<int> indices = new List<int>();

            // Create latitude lines (horizontal circles)
            for (int lat = 1; lat < latLines; lat++) {
                float phi = (float)(Math.PI * lat / latLines);
                float y = (float)Math.Cos(phi);
                float radius = (float)Math.Sin(phi);

                int startVertex = vertices.Count;
                for (int lon = 0; lon <= lonLines; lon++) {
                    float theta = (float)(2 * Math.PI * lon / lonLines);
                    float x = radius * (float)Math.Cos(theta);
                    float z = radius * (float)Math.Sin(theta);

                    vertices.Add(new CustomVertex.PositionColored(x, y, z, DrawMonsterRangeBubbles.Color));

                    if (lon < lonLines) {
                        indices.Add(startVertex + lon);
                        indices.Add(startVertex + lon + 1);
                    }
                }
            }

            // Create longitude lines (vertical meridians)
            for (int lon = 0; lon < lonLines; lon++) {
                float theta = (float)(2 * Math.PI * lon / lonLines);

                int startVertex = vertices.Count;
                for (int lat = 0; lat <= latLines; lat++) {
                    float phi = (float)(Math.PI * lat / latLines);
                    float y = (float)Math.Cos(phi);
                    float radius = (float)Math.Sin(phi);
                    float x = radius * (float)Math.Cos(theta);
                    float z = radius * (float)Math.Sin(theta);

                    vertices.Add(new CustomVertex.PositionColored(x, y, z, DrawMonsterRangeBubbles.Color));

                    if (lat < latLines) {
                        indices.Add(startVertex + lat);
                        indices.Add(startVertex + lat + 1);
                    }
                }
            }

            sphereBubbleVertices = vertices.ToArray();
            sphereBubbleIndices = indices.ToArray();

            if (sphereBubbleVertices.Length > 0) {
                sphereBubbleVertexBuffer = new VertexBuffer(typeof(CustomVertex.PositionColored), sphereBubbleVertices.Length,
                    D3Ddevice, Usage.Dynamic | Usage.WriteOnly, CustomVertex.PositionColored.Format, Pool.Default);
                sphereBubbleVertexBuffer.SetData(sphereBubbleVertices, 0, LockFlags.None);
            }

            if (sphereBubbleIndices.Length > 0) {
                sphereBubbleIndexBuffer = new IndexBuffer(typeof(int), sphereBubbleIndices.Length, 
                    D3Ddevice, Usage.WriteOnly, Pool.Default);
                sphereBubbleIndexBuffer.SetData(sphereBubbleIndices, 0, LockFlags.None);
            }
        }

        private void CreateGroundCircleRangeBubbleGeometry() {
            int density = Math.Max(4, Math.Min(16, 8)); // Use fixed density for now
            List<CustomVertex.PositionColored> vertices = new List<CustomVertex.PositionColored>();
            List<int> indices = new List<int>();

            // Create concentric circles
            for (int ring = 1; ring <= 4; ring++) {
                float radius = (float)ring / 4.0f;
                int segments = 32;

                int startVertex = vertices.Count;
                for (int i = 0; i <= segments; i++) {
                    float angle = (float)(2 * Math.PI * i / segments);
                    float x = radius * (float)Math.Cos(angle);
                    float z = radius * (float)Math.Sin(angle);

                    vertices.Add(new CustomVertex.PositionColored(x, 0, z, DrawMonsterRangeBubbles.Color));

                    if (i < segments) {
                        indices.Add(startVertex + i);
                        indices.Add(startVertex + i + 1);
                    }
                }
            }

            // Create radial lines
            for (int line = 0; line < density; line++) {
                float angle = (float)(2 * Math.PI * line / density);
                float cosAngle = (float)Math.Cos(angle);
                float sinAngle = (float)Math.Sin(angle);

                int startVertex = vertices.Count;
                for (int step = 0; step <= 10; step++) {
                    float radius = (float)step / 10.0f;
                    float x = radius * cosAngle;
                    float z = radius * sinAngle;

                    vertices.Add(new CustomVertex.PositionColored(x, 0, z, DrawMonsterRangeBubbles.Color));

                    if (step < 10) {
                        indices.Add(startVertex + step);
                        indices.Add(startVertex + step + 1);
                    }
                }
            }

            groundCircleBubbleVertices = vertices.ToArray();
            groundCircleBubbleIndices = indices.ToArray();

            if (groundCircleBubbleVertices.Length > 0) {
                groundCircleBubbleVertexBuffer = new VertexBuffer(typeof(CustomVertex.PositionColored), groundCircleBubbleVertices.Length,
                    D3Ddevice, Usage.WriteOnly, CustomVertex.PositionColored.Format, Pool.Managed);
                groundCircleBubbleVertexBuffer.SetData(groundCircleBubbleVertices, 0, LockFlags.None);
            }

            if (groundCircleBubbleIndices.Length > 0) {
                groundCircleBubbleIndexBuffer = new IndexBuffer(typeof(int), groundCircleBubbleIndices.Length, 
                    D3Ddevice, Usage.None, Pool.Managed);
                groundCircleBubbleIndexBuffer.SetData(groundCircleBubbleIndices, 0, LockFlags.None);
            }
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
