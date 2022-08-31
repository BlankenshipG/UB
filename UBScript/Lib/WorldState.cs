using System;
using System.Collections.Generic;
using System.Linq;
using UBScript;
using UBScript.Enums;
using UBCommon;
using UBCommon.Enums;
using UBCommon.HandlerEventArgs;
using UBScript.Interfaces;
using UBCommon.DataTypes;
using System.ComponentModel;

namespace UBScript.Lib {
    public class WorldState : IDisposable {
        private const int FORGET_OBJECT_TIME_SECONDS = 25;

        public virtual PhysicsEnvironment PhysicsEnvironment { get; }
        public virtual Vendor Vendor { get; }
        public virtual Dictionary<uint, Weenie> Weenies { get; } = new Dictionary<uint, Weenie>();
        internal Weenie CharacterWeenie => GetOrCreateWeenie(_gameState.CharacterId);

        private ILogger _log;
        private MessageHandler _messageHandler;

        private readonly WeakReference _gameStateRef;
        private readonly WeakReference _managerRef;
        private GameState _gameState => (GameState)_gameStateRef.Target;
        private ScriptManager _manager => (ScriptManager)_managerRef.Target;


        public WorldState(MessageHandler messageHandler, GameState gameState, ScriptManager manager, ILogger logger) {
            _log = logger;
            _gameStateRef = new WeakReference(gameState);
            _messageHandler = messageHandler;
            _managerRef = new WeakReference(manager);

            PhysicsEnvironment = new PhysicsEnvironment(manager);
            Vendor = new Vendor(manager, logger);

            CharacterWeenie.OnPositionChanged += CharacterWeenie_OnPositionChanged;

            _messageHandler.Item_CreateObject_S2C += MessageHandler_Item_CreateObject_S2C;
            _messageHandler.Item_DeleteObject_S2C += MessageHandler_Item_DeleteObject_S2C;
            _messageHandler.Item_ObjDescEvent_S2C += MessageHandler_Item_ObjDescEvent_S2C;
            _messageHandler.Item_OnViewContents_S2C += MessageHandler_Item_OnViewContents_S2C;
            _messageHandler.Item_ParentEvent_S2C += MessageHandler_Item_ParentEvent_S2C;
            _messageHandler.Item_ServerSaysContainID_S2C += MessageHandler_Item_ServerSaysContainID_S2C;
            _messageHandler.Item_ServerSaysMoveItem_S2C += MessageHandler_Item_ServerSaysMoveItem_S2C;
            _messageHandler.Item_ServerSaysRemove_S2C += MessageHandler_Item_ServerSaysRemove_S2C;
            _messageHandler.Item_SetAppraiseInfo_S2C += MessageHandler_Item_SetAppraiseInfo_S2C;
            _messageHandler.Item_SetState_S2C += MessageHandler_Item_SetState_S2C;
            _messageHandler.Item_StopViewingObjectContents_S2C += MessageHandler_Item_StopViewingObjectContents_S2C;
            _messageHandler.Item_UpdateObject_S2C += MessageHandler_Item_UpdateObject_S2C;
            _messageHandler.Item_UpdateStackSize_S2C += MessageHandler_Item_UpdateStackSize_S2C;
            _messageHandler.Item_WearItem_S2C += MessageHandler_Item_WearItem_S2C;

            _messageHandler.Inventory_PickupEvent_S2C += _messageHandler_Inventory_PickupEvent_S2C;

            _messageHandler.Qualities_RemoveBoolEvent_S2C += MessageHandler_Qualities_RemoveBoolEvent_S2C;
            _messageHandler.Qualities_RemoveDataIDEvent_S2C += MessageHandler_Qualities_RemoveDataIDEvent_S2C;
            _messageHandler.Qualities_RemoveFloatEvent_S2C += MessageHandler_Qualities_RemoveFloatEvent_S2C;
            _messageHandler.Qualities_RemoveInstanceIDEvent_S2C += MessageHandler_Qualities_RemoveInstanceIDEvent_S2C;
            _messageHandler.Qualities_RemoveInt64Event_S2C += MessageHandler_Qualities_RemoveInt64Event_S2C;
            _messageHandler.Qualities_RemoveIntEvent_S2C += MessageHandler_Qualities_RemoveIntEvent_S2C;
            _messageHandler.Qualities_RemovePositionEvent_S2C += MessageHandler_Qualities_RemovePositionEvent_S2C;
            _messageHandler.Qualities_RemoveStringEvent_S2C += MessageHandler_Qualities_RemoveStringEvent_S2C;
            _messageHandler.Qualities_UpdateAttribute2ndLevel_S2C += MessageHandler_Qualities_UpdateAttribute2ndLevel_S2C;
            _messageHandler.Qualities_UpdateAttribute2nd_S2C += MessageHandler_Qualities_UpdateAttribute2nd_S2C;
            _messageHandler.Qualities_UpdateAttributeLevel_S2C += MessageHandler_Qualities_UpdateAttributeLevel_S2C;
            _messageHandler.Qualities_UpdateAttribute_S2C += MessageHandler_Qualities_UpdateAttribute_S2C;
            _messageHandler.Qualities_UpdateBool_S2C += MessageHandler_Qualities_UpdateBool_S2C;
            _messageHandler.Qualities_UpdateDataID_S2C += MessageHandler_Qualities_UpdateDataID_S2C;
            _messageHandler.Qualities_UpdateFloat_S2C += MessageHandler_Qualities_UpdateFloat_S2C;
            _messageHandler.Qualities_UpdateInstanceID_S2C += MessageHandler_Qualities_UpdateInstanceID_S2C;
            _messageHandler.Qualities_UpdateInt64_S2C += MessageHandler_Qualities_UpdateInt64_S2C;
            _messageHandler.Qualities_UpdateInt_S2C += MessageHandler_Qualities_UpdateInt_S2C;
            _messageHandler.Qualities_UpdatePosition_S2C += MessageHandler_Qualities_UpdatePosition_S2C;
            _messageHandler.Qualities_UpdateSkillAC_S2C += MessageHandler_Qualities_UpdateSkillAC_S2C;
            _messageHandler.Qualities_UpdateSkillLevel_S2C += MessageHandler_Qualities_UpdateSkillLevel_S2C;
            _messageHandler.Qualities_UpdateSkill_S2C += MessageHandler_Qualities_UpdateSkill_S2C;
            _messageHandler.Qualities_UpdateString_S2C += MessageHandler_Qualities_UpdateString_S2C;

            _messageHandler.Login_PlayerDescription_S2C += MessageHandler_Login_PlayerDescription_S2C;

            _messageHandler.Movement_PositionAndMovementEvent_S2C += MessageHandler_Movement_PositionAndMovementEvent_S2C;
            _messageHandler.Movement_PositionEvent_S2C += MessageHandler_Movement_PositionEvent_S2C;
            _messageHandler.Movement_SetObjectMovement_S2C += MessageHandler_Movement_SetObjectMovement_S2C;
            _messageHandler.Movement_VectorUpdate_S2C += MessageHandler_Movement_VectorUpdate_S2C;

            _messageHandler.Item_QueryItemManaResponse_S2C += MessageHandler_Item_QueryItemManaResponse_S2C;
        }

        public void Tick() {
            // todo: make a proper queue
            var allWeenies = Weenies.Values.ToList();
            foreach (var weenie in allWeenies) {
                if (weenie.WielderId == _gameState.CharacterId || weenie.ContainerId == _gameState.CharacterId)
                    continue;

                var parent = weenie.GetFinalParent();
                bool isVisible = false;

                if (PhysicsEnvironment.IsLandcellVisible(parent.ServerPosition.Landcell)) {
                    weenie.LastAccessTime = DateTime.UtcNow;
                    isVisible = true;
                }

                if (!isVisible && DateTime.UtcNow - weenie.LastAccessTime > TimeSpan.FromSeconds(FORGET_OBJECT_TIME_SECONDS)) {
                    //_log.Log($"Removing 0x{weenie.Id:X8} {weenie.Name} because LastSeenTime > 25s and parent: 0x{parent.Id:X8} {parent.Name}");
                    RemoveWeenie(weenie.Id);
                }
            }
        }

        public Weenie GetWeenie(uint id) {
            if (Weenies.TryGetValue(id, out Weenie result)) {
                return result;
            }

            return null;
        }

        public Weenie GetOrCreateWeenie(uint id) {
            if (Weenies.TryGetValue(id, out Weenie result)) {
                result.LastAccessTime = DateTime.UtcNow;
                return result;
            }

            var weenie = new Weenie(_log, _manager, _gameState);
            weenie.Id = id;
            weenie.LastAccessTime = DateTime.UtcNow;
            weenie.CreatedAt = DateTime.UtcNow;
            
            Weenies.Add(id, weenie);

            return weenie;
        }

        public void RemoveWeenie(uint itemGuid) {
            if (itemGuid == CharacterWeenie.Id)
                return;
            
            if (Weenies.TryGetValue(itemGuid, out Weenie weenieToRemove)) {
                var visibility = "";
                /*
                if (PhysicsEnvironment.IsDungeon) {
                    visibility = $"(landcell: {weenieToRemove.Position.Landcell:X8}, visible cells: {string.Join(", ", PhysicsEnvironment.VisibleLandcells.Select(lb => $"{lb:X8}").ToArray())})";
                }
                else {
                    visibility = $"(landblock: {weenieToRemove.Position.Landcell:X8}, adjacent: {string.Join(", ", PhysicsEnvironment.VisibleLandblocks.Select(lb => $"{lb:X8}").ToArray())})";
                }

                _log.Log($"Scripts_RemoveWeenie: 0x{weenieToRemove.Id:X8} {weenieToRemove.Name} // {visibility}");
                */

                // try update containers / equipment lists of parent
                if (weenieToRemove.ContainerId != 0 && Weenies.TryGetValue(weenieToRemove.ContainerId, out Weenie container)) {
                    switch (weenieToRemove.ContainerProperties) {
                        case ContainerProperties.None:
                            container.ItemIds.Remove(weenieToRemove.Id);
                        break;
                        case ContainerProperties.Container:
                        case ContainerProperties.Foci:
                            container.ContainerIds.Remove(weenieToRemove.Id);
                            break;
                    }
                }

                if (weenieToRemove.WielderId != 0 && Weenies.TryGetValue(weenieToRemove.WielderId, out Weenie wielder)) {
                    wielder.EquipmentIds.Remove(weenieToRemove.Id);
                }
            }

            Weenies.Remove(itemGuid);
        }

        private void CharacterWeenie_OnPositionChanged(object sender, EventArgs.ServerPositionChangedEventArgs e) {
            PhysicsEnvironment.SetLocation(e.Position);
        }

        #region Message Handlers

        private void _messageHandler_Inventory_PickupEvent_S2C(object sender, Inventory_PickupEvent_S2C_EventArgs e) {
            // todo: do we need this?
            //_log.Log($"Got : _messageHandler_Inventory_PickupEvent_S2C on 0x{e.Data.objectID:X8}");
        }

        private void MessageHandler_Item_QueryItemManaResponse_S2C(object sender, Item_QueryItemManaResponse_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.targetID);
            weenie.LastAccessTime = DateTime.UtcNow;
        }

        private void MessageHandler_Movement_VectorUpdate_S2C(object sender, Movement_VectorUpdate_S2C_EventArgs e) {
            // todo: what is omega
            // todo: physics lol
        }

        private void MessageHandler_Movement_SetObjectMovement_S2C(object sender, Movement_SetObjectMovement_S2C_EventArgs e) {
            // todo: physics lol
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            if (e.Data.movementData == null || e.Data.movementData.origin == null)
                return;

            weenie.UpdatePosition(PositionPropertyID.Location, e.Data.movementData);
        }

        private void MessageHandler_Movement_PositionEvent_S2C(object sender, Movement_PositionEvent_S2C_EventArgs e) {
            // todo: physics lol
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            if (e.Data.position == null || e.Data.position.origin == null)
                return;
            weenie.UpdatePosition(PositionPropertyID.Location, e.Data.position);
        }

        private void MessageHandler_Movement_PositionAndMovementEvent_S2C(object sender, Movement_PositionAndMovementEvent_S2C_EventArgs e) {
            // todo: physics lol
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            if (e.Data.position == null || e.Data.position.origin == null)
                return;
            weenie.UpdatePosition(PositionPropertyID.Location, e.Data.position);
        }

        private void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            // make sure parent exists
            GetOrCreateWeenie(_gameState.CharacterId);

            foreach (var contentProfile in e.Data.contentProfile.items) {
                var weenie = GetOrCreateWeenie(contentProfile.iid);
                weenie.ContainerProperties = contentProfile.containerProperties;
                weenie.AddOrUpdateValue(InstancePropertyID.Container, _gameState.CharacterId);
            }

            foreach (var invPlacement in e.Data.inventoryPlacement.items) {
                var weenie = GetOrCreateWeenie(invPlacement.iid);
                weenie.AddOrUpdateValue(InstancePropertyID.Wielder, _gameState.CharacterId);
                weenie.AddOrUpdateValue(IntPropertyID.CurrentWieldedLocation, (int)invPlacement.loc);
            }
        }

        private void MessageHandler_Qualities_UpdateString_S2C(object sender, Qualities_UpdateString_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateSkill_S2C(object sender, Qualities_UpdateSkill_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateSkill(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateSkillLevel_S2C(object sender, Qualities_UpdateSkillLevel_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            // todo: is this right?
            weenie.UpdateSkillPointsRaised(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateSkillAC_S2C(object sender, Qualities_UpdateSkillAC_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateSkillTraining(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdatePosition_S2C(object sender, Qualities_UpdatePosition_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);

            if (e.Data.value == null || e.Data.value.frame == null)
                return;

            weenie.UpdatePosition(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateInt64_S2C(object sender, Qualities_UpdateInt64_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateInstanceID_S2C(object sender, Qualities_UpdateInstanceID_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateFloat_S2C(object sender, Qualities_UpdateFloat_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateDataID_S2C(object sender, Qualities_UpdateDataID_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateBool_S2C(object sender, Qualities_UpdateBool_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateAttribute_S2C(object sender, Qualities_UpdateAttribute_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateAttribute(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateAttributeLevel_S2C(object sender, Qualities_UpdateAttributeLevel_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            // todo: is this right?
            weenie.UpdateAttributePointsRaised(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateAttribute2nd_S2C(object sender, Qualities_UpdateAttribute2nd_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateVital(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateAttribute2ndLevel_S2C(object sender, Qualities_UpdateAttribute2ndLevel_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateVitalCurrent((VitalID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_RemoveStringEvent_S2C(object sender, Qualities_RemoveStringEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_RemovePositionEvent_S2C(object sender, Qualities_RemovePositionEvent_S2C_EventArgs e) {
            // todo position ?
        }

        private void MessageHandler_Qualities_RemoveIntEvent_S2C(object sender, Qualities_RemoveIntEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_RemoveInt64Event_S2C(object sender, Qualities_RemoveInt64Event_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_RemoveInstanceIDEvent_S2C(object sender, Qualities_RemoveInstanceIDEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_RemoveFloatEvent_S2C(object sender, Qualities_RemoveFloatEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_RemoveDataIDEvent_S2C(object sender, Qualities_RemoveDataIDEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_RemoveBoolEvent_S2C(object sender, Qualities_RemoveBoolEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_UpdateInt_S2C(object sender, Qualities_UpdateInt_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Item_WearItem_S2C(object sender, Item_WearItem_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.itemID);
            weenie.AddOrUpdateValue(InstancePropertyID.Container, 0);
            weenie.AddOrUpdateValue(InstancePropertyID.Wielder, _gameState.CharacterId);
            weenie.AddOrUpdateValue(IntPropertyID.CurrentWieldedLocation, (int)e.Data.slot);
        }

        private void MessageHandler_Item_UpdateStackSize_S2C(object sender, Item_UpdateStackSize_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.itemID);
            weenie.AddOrUpdateValue(IntPropertyID.StackSize, (int)e.Data.amount);
            weenie.AddOrUpdateValue(IntPropertyID.Value, (int)e.Data.newValue);
        }

        private void MessageHandler_Item_UpdateObject_S2C(object sender, Item_UpdateObject_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateWeenieDesc(e.Data.wdesc);
            weenie.UpdateObjDesc(e.Data.objDesc);
            weenie.UpdatePhysicsDesc(e.Data.physicsDesc);
        }

        private void MessageHandler_Item_SetState_S2C(object sender, Item_SetState_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue(IntPropertyID.PhysicsState, (int)e.Data.newState);
        }

        private void MessageHandler_Item_SetAppraiseInfo_S2C(object sender, Item_SetAppraiseInfo_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            weenie.UpdateStatsTable(e.Data.boolStatsTable);
            weenie.UpdateStatsTable(e.Data.floatStatsTable);
            weenie.UpdateStatsTable(e.Data.int64StatsTable);
            weenie.UpdateStatsTable(e.Data.intStatsTable);
            weenie.UpdateStatsTable(e.Data.strStatsTable);
            weenie.UpdateStatsTable(e.Data.didStatsTable);
            weenie.UpdateSpells(e.Data.spellBook);
            weenie.LastAppraisalResponse = DateTime.UtcNow;
            weenie.HasAppraisalData = true;
        }

        private void MessageHandler_Item_ServerSaysRemove_S2C(object sender, Item_ServerSaysRemove_S2C_EventArgs e) {
            RemoveWeenie(e.Data.objectID);
        }

        private void MessageHandler_Item_ServerSaysMoveItem_S2C(object sender, Item_ServerSaysMoveItem_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.item);
            weenie.WeenieDesc.ContainerID = 0;
            weenie.AddOrUpdateValue(InstancePropertyID.Container, 0);
            // todo: better containers
        }

        private void MessageHandler_Item_ServerSaysContainID_S2C(object sender, Item_ServerSaysContainID_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.itemID);
            weenie.ContainerProperties = e.Data.containerProperties;
            weenie.AddOrUpdateValue(InstancePropertyID.Container, e.Data.containerID);

            if (_gameState.WorldState.Weenies.TryGetValue(e.Data.containerID, out Weenie newContainer)) {
                switch (e.Data.containerProperties) {
                    case ContainerProperties.None:
                        newContainer.ItemIds.Remove(weenie.Id);
                        newContainer.ItemIds.Insert((int)e.Data.slot, weenie.Id);
                        break;
                    case ContainerProperties.Foci:
                    case ContainerProperties.Container:
                        newContainer.ItemIds.Remove(weenie.Id);
                        newContainer.ContainerIds.Insert((int)e.Data.slot, weenie.Id);
                        break;
                }
            }
        }

        private void MessageHandler_Item_ParentEvent_S2C(object sender, Item_ParentEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.childID);
            weenie.AddOrUpdateValue(InstancePropertyID.Wielder, e.Data.parentID);
        }

        private void MessageHandler_Item_OnViewContents_S2C(object sender, Item_OnViewContents_S2C_EventArgs e) {
            var container = GetOrCreateWeenie(e.Data.containerID);

            container.ItemIds.Clear();
            container.ContainerIds.Clear();

            foreach (var contentProfile in e.Data.items.items) {
                var weenie = GetOrCreateWeenie(contentProfile.iid);
                weenie.ContainerProperties = contentProfile.containerProperties;
                weenie.AddOrUpdateValue(InstancePropertyID.Container, e.Data.containerID);
            }
            // todo: handle open container

            if (container.Container?.Id != _gameState.CharacterId) {
                _log.Log($"Handle open container: {container.Name}");
            }
        }

        private void MessageHandler_Item_StopViewingObjectContents_S2C(object sender, Item_StopViewingObjectContents_S2C_EventArgs e) {
            var container = GetOrCreateWeenie(e.Data.objectID);
            // todo: handle open container
            _log.Log($"Handle close container: {container.Name}");
        }

        private void MessageHandler_Item_ObjDescEvent_S2C(object sender, Item_ObjDescEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            weenie.UpdateObjDesc(e.Data.objDesc);
        }

        private void MessageHandler_Item_CreateObject_S2C(object sender, Item_CreateObject_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            weenie.UpdateObjDesc(e.Data.objDesc);
            weenie.UpdatePhysicsDesc(e.Data.physicsdesc);
            weenie.UpdateWeenieDesc(e.Data.wdesc);

            //_log.Log($"Updated 0x{weenie.Id:X8} {weenie.Name} // flags: {(PhysicsDescriptionFlag)e.Data.physicsdesc.flags} // wielder: {weenie.Wielder?.Name}");
        }

        private void MessageHandler_Item_DeleteObject_S2C(object sender, Item_DeleteObject_S2C_EventArgs e) {
            RemoveWeenie(e.Data.objectID);
        }
        #endregion // Message Handlers

        public virtual void Dispose() {
            CharacterWeenie.OnPositionChanged -= CharacterWeenie_OnPositionChanged;

            _messageHandler.Item_CreateObject_S2C -= MessageHandler_Item_CreateObject_S2C;
            _messageHandler.Item_DeleteObject_S2C -= MessageHandler_Item_DeleteObject_S2C;
            _messageHandler.Item_ObjDescEvent_S2C -= MessageHandler_Item_ObjDescEvent_S2C;
            _messageHandler.Item_OnViewContents_S2C -= MessageHandler_Item_OnViewContents_S2C;
            _messageHandler.Item_ParentEvent_S2C -= MessageHandler_Item_ParentEvent_S2C;
            _messageHandler.Item_ServerSaysContainID_S2C -= MessageHandler_Item_ServerSaysContainID_S2C;
            _messageHandler.Item_ServerSaysMoveItem_S2C -= MessageHandler_Item_ServerSaysMoveItem_S2C;
            _messageHandler.Item_ServerSaysRemove_S2C -= MessageHandler_Item_ServerSaysRemove_S2C;
            _messageHandler.Item_SetAppraiseInfo_S2C -= MessageHandler_Item_SetAppraiseInfo_S2C;
            _messageHandler.Item_SetState_S2C -= MessageHandler_Item_SetState_S2C;
            _messageHandler.Item_StopViewingObjectContents_S2C -= MessageHandler_Item_StopViewingObjectContents_S2C;
            _messageHandler.Item_UpdateObject_S2C -= MessageHandler_Item_UpdateObject_S2C;
            _messageHandler.Item_UpdateStackSize_S2C -= MessageHandler_Item_UpdateStackSize_S2C;
            _messageHandler.Item_WearItem_S2C -= MessageHandler_Item_WearItem_S2C;

            _messageHandler.Inventory_PickupEvent_S2C -= _messageHandler_Inventory_PickupEvent_S2C;

            _messageHandler.Qualities_RemoveBoolEvent_S2C -= MessageHandler_Qualities_RemoveBoolEvent_S2C;
            _messageHandler.Qualities_RemoveDataIDEvent_S2C -= MessageHandler_Qualities_RemoveDataIDEvent_S2C;
            _messageHandler.Qualities_RemoveFloatEvent_S2C -= MessageHandler_Qualities_RemoveFloatEvent_S2C;
            _messageHandler.Qualities_RemoveInstanceIDEvent_S2C -= MessageHandler_Qualities_RemoveInstanceIDEvent_S2C;
            _messageHandler.Qualities_RemoveInt64Event_S2C -= MessageHandler_Qualities_RemoveInt64Event_S2C;
            _messageHandler.Qualities_RemoveIntEvent_S2C -= MessageHandler_Qualities_RemoveIntEvent_S2C;
            _messageHandler.Qualities_RemovePositionEvent_S2C -= MessageHandler_Qualities_RemovePositionEvent_S2C;
            _messageHandler.Qualities_RemoveStringEvent_S2C -= MessageHandler_Qualities_RemoveStringEvent_S2C;
            _messageHandler.Qualities_UpdateAttribute2ndLevel_S2C -= MessageHandler_Qualities_UpdateAttribute2ndLevel_S2C;
            _messageHandler.Qualities_UpdateAttribute2nd_S2C -= MessageHandler_Qualities_UpdateAttribute2nd_S2C;
            _messageHandler.Qualities_UpdateAttributeLevel_S2C -= MessageHandler_Qualities_UpdateAttributeLevel_S2C;
            _messageHandler.Qualities_UpdateAttribute_S2C -= MessageHandler_Qualities_UpdateAttribute_S2C;
            _messageHandler.Qualities_UpdateBool_S2C -= MessageHandler_Qualities_UpdateBool_S2C;
            _messageHandler.Qualities_UpdateDataID_S2C -= MessageHandler_Qualities_UpdateDataID_S2C;
            _messageHandler.Qualities_UpdateFloat_S2C -= MessageHandler_Qualities_UpdateFloat_S2C;
            _messageHandler.Qualities_UpdateInstanceID_S2C -= MessageHandler_Qualities_UpdateInstanceID_S2C;
            _messageHandler.Qualities_UpdateInt64_S2C -= MessageHandler_Qualities_UpdateInt64_S2C;
            _messageHandler.Qualities_UpdateInt_S2C -= MessageHandler_Qualities_UpdateInt_S2C;
            _messageHandler.Qualities_UpdatePosition_S2C -= MessageHandler_Qualities_UpdatePosition_S2C;
            _messageHandler.Qualities_UpdateSkillAC_S2C -= MessageHandler_Qualities_UpdateSkillAC_S2C;
            _messageHandler.Qualities_UpdateSkillLevel_S2C -= MessageHandler_Qualities_UpdateSkillLevel_S2C;
            _messageHandler.Qualities_UpdateSkill_S2C -= MessageHandler_Qualities_UpdateSkill_S2C;
            _messageHandler.Qualities_UpdateString_S2C -= MessageHandler_Qualities_UpdateString_S2C;

            _messageHandler.Login_PlayerDescription_S2C -= MessageHandler_Login_PlayerDescription_S2C;

            _messageHandler.Movement_PositionAndMovementEvent_S2C -= MessageHandler_Movement_PositionAndMovementEvent_S2C;
            _messageHandler.Movement_PositionEvent_S2C -= MessageHandler_Movement_PositionEvent_S2C;
            _messageHandler.Movement_SetObjectMovement_S2C -= MessageHandler_Movement_SetObjectMovement_S2C;
            _messageHandler.Movement_VectorUpdate_S2C -= MessageHandler_Movement_VectorUpdate_S2C;

            _messageHandler.Item_QueryItemManaResponse_S2C -= MessageHandler_Item_QueryItemManaResponse_S2C;
        }
    }
}