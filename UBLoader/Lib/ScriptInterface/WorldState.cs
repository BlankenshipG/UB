using ACMessageDefs;
using ACMessageDefs.Enums;
using ACMessageDefs.HandlerEventArgs;
using System;
using System.Collections.Generic;
using System.Linq;
using UBScript;
using UBScript.Enums;

namespace UBLoader.Lib.ScriptInterface {
    public class WorldState : IDisposable {
        private const int FORGET_OBJECT_TIME_SECONDS = 25;
        private MessageHandler messageHandler;

        public Dictionary<uint, Weenie> Weenies { get; } = new Dictionary<uint, Weenie>();

        private GameState _gameState => FilterCore.GameState;
        internal Weenie CharacterWeenie => GetOrCreateWeenie(_gameState.CharacterId);

        public WorldState(MessageHandler messageHandler) {
            this.messageHandler = messageHandler;

            messageHandler.Item_CreateObject_S2C += MessageHandler_Item_CreateObject_S2C;
            messageHandler.Item_DeleteObject_S2C += MessageHandler_Item_DeleteObject_S2C;
            messageHandler.Item_ObjDescEvent_S2C += MessageHandler_Item_ObjDescEvent_S2C;
            messageHandler.Item_OnViewContents_S2C += MessageHandler_Item_OnViewContents_S2C;
            messageHandler.Item_ParentEvent_S2C += MessageHandler_Item_ParentEvent_S2C;
            messageHandler.Item_ServerSaysContainID_S2C += MessageHandler_Item_ServerSaysContainID_S2C;
            messageHandler.Item_ServerSaysMoveItem_S2C += MessageHandler_Item_ServerSaysMoveItem_S2C;
            messageHandler.Item_ServerSaysRemove_S2C += MessageHandler_Item_ServerSaysRemove_S2C;
            messageHandler.Item_SetAppraiseInfo_S2C += MessageHandler_Item_SetAppraiseInfo_S2C;
            messageHandler.Item_SetState_S2C += MessageHandler_Item_SetState_S2C;
            messageHandler.Item_StopViewingObjectContents_S2C += MessageHandler_Item_StopViewingObjectContents_S2C;
            messageHandler.Item_UpdateObject_S2C += MessageHandler_Item_UpdateObject_S2C;
            messageHandler.Item_UpdateStackSize_S2C += MessageHandler_Item_UpdateStackSize_S2C;
            messageHandler.Item_WearItem_S2C += MessageHandler_Item_WearItem_S2C;

            messageHandler.Qualities_RemoveBoolEvent_S2C += MessageHandler_Qualities_RemoveBoolEvent_S2C;
            messageHandler.Qualities_RemoveDataIDEvent_S2C += MessageHandler_Qualities_RemoveDataIDEvent_S2C;
            messageHandler.Qualities_RemoveFloatEvent_S2C += MessageHandler_Qualities_RemoveFloatEvent_S2C;
            messageHandler.Qualities_RemoveInstanceIDEvent_S2C += MessageHandler_Qualities_RemoveInstanceIDEvent_S2C;
            messageHandler.Qualities_RemoveInt64Event_S2C += MessageHandler_Qualities_RemoveInt64Event_S2C;
            messageHandler.Qualities_RemoveIntEvent_S2C += MessageHandler_Qualities_RemoveIntEvent_S2C;
            messageHandler.Qualities_RemovePositionEvent_S2C += MessageHandler_Qualities_RemovePositionEvent_S2C;
            messageHandler.Qualities_RemoveStringEvent_S2C += MessageHandler_Qualities_RemoveStringEvent_S2C;
            messageHandler.Qualities_UpdateAttribute2ndLevel_S2C += MessageHandler_Qualities_UpdateAttribute2ndLevel_S2C;
            messageHandler.Qualities_UpdateAttribute2nd_S2C += MessageHandler_Qualities_UpdateAttribute2nd_S2C;
            messageHandler.Qualities_UpdateAttributeLevel_S2C += MessageHandler_Qualities_UpdateAttributeLevel_S2C;
            messageHandler.Qualities_UpdateAttribute_S2C += MessageHandler_Qualities_UpdateAttribute_S2C;
            messageHandler.Qualities_UpdateBool_S2C += MessageHandler_Qualities_UpdateBool_S2C;
            messageHandler.Qualities_UpdateDataID_S2C += MessageHandler_Qualities_UpdateDataID_S2C;
            messageHandler.Qualities_UpdateFloat_S2C += MessageHandler_Qualities_UpdateFloat_S2C;
            messageHandler.Qualities_UpdateInstanceID_S2C += MessageHandler_Qualities_UpdateInstanceID_S2C;
            messageHandler.Qualities_UpdateInt64_S2C += MessageHandler_Qualities_UpdateInt64_S2C;
            messageHandler.Qualities_UpdateInt_S2C += MessageHandler_Qualities_UpdateInt_S2C;
            messageHandler.Qualities_UpdatePosition_S2C += MessageHandler_Qualities_UpdatePosition_S2C;
            messageHandler.Qualities_UpdateSkillAC_S2C += MessageHandler_Qualities_UpdateSkillAC_S2C;
            messageHandler.Qualities_UpdateSkillLevel_S2C += MessageHandler_Qualities_UpdateSkillLevel_S2C;
            messageHandler.Qualities_UpdateSkill_S2C += MessageHandler_Qualities_UpdateSkill_S2C;
            messageHandler.Qualities_UpdateString_S2C += MessageHandler_Qualities_UpdateString_S2C;

            messageHandler.Qualities_PrivateRemoveBoolEvent_S2C += MessageHandler_Qualities_PrivateRemoveBoolEvent_S2C;
            messageHandler.Qualities_PrivateUpdateBool_S2C += MessageHandler_Qualities_PrivateUpdateBool_S2C;
            messageHandler.Qualities_PrivateRemoveIntEvent_S2C += MessageHandler_Qualities_PrivateRemoveIntEvent_S2C;
            messageHandler.Qualities_PrivateUpdateInt_S2C += MessageHandler_Qualities_PrivateUpdateInt_S2C;
            messageHandler.Qualities_PrivateRemoveInt64Event_S2C += MessageHandler_Qualities_PrivateRemoveInt64Event_S2C;
            messageHandler.Qualities_PrivateUpdateInt64_S2C += MessageHandler_Qualities_PrivateUpdateInt64_S2C;
            messageHandler.Qualities_PrivateRemoveFloatEvent_S2C += MessageHandler_Qualities_PrivateRemoveFloatEvent_S2C;
            messageHandler.Qualities_PrivateUpdateFloat_S2C += MessageHandler_Qualities_PrivateUpdateFloat_S2C;
            messageHandler.Qualities_PrivateRemoveStringEvent_S2C += MessageHandler_Qualities_PrivateRemoveStringEvent_S2C;
            messageHandler.Qualities_PrivateUpdateString_S2C += MessageHandler_Qualities_PrivateUpdateString_S2C;
            messageHandler.Qualities_PrivateRemoveInstanceIDEvent_S2C += MessageHandler_Qualities_PrivateRemoveInstanceIDEvent_S2C;
            messageHandler.Qualities_PrivateUpdateInstanceID_S2C += MessageHandler_Qualities_PrivateUpdateInstanceID_S2C;
            messageHandler.Qualities_PrivateRemoveDataIDEvent_S2C += MessageHandler_Qualities_PrivateRemoveDataIDEvent_S2C;
            messageHandler.Qualities_PrivateUpdateDataID_S2C += MessageHandler_Qualities_PrivateUpdateDataID_S2C;
            messageHandler.Qualities_PrivateUpdateAttribute2ndLevel_S2C += MessageHandler_Qualities_PrivateUpdateAttribute2ndLevel_S2C;
            messageHandler.Qualities_PrivateUpdateAttribute2nd_S2C += MessageHandler_Qualities_PrivateUpdateAttribute2nd_S2C;
            messageHandler.Qualities_PrivateUpdateAttributeLevel_S2C += MessageHandler_Qualities_PrivateUpdateAttributeLevel_S2C;
            messageHandler.Qualities_PrivateUpdateAttribute_S2C += MessageHandler_Qualities_PrivateUpdateAttribute_S2C;
            messageHandler.Qualities_PrivateUpdateSkillAC_S2C += MessageHandler_Qualities_PrivateUpdateSkillAC_S2C;
            messageHandler.Qualities_PrivateUpdateSkillLevel_S2C += MessageHandler_Qualities_PrivateUpdateSkillLevel_S2C;
            messageHandler.Qualities_PrivateUpdateSkill_S2C += MessageHandler_Qualities_PrivateUpdateSkill_S2C;
            messageHandler.Qualities_PrivateRemovePositionEvent_S2C += MessageHandler_Qualities_PrivateRemovePositionEvent_S2C;
            messageHandler.Qualities_PrivateUpdatePosition_S2C += MessageHandler_Qualities_PrivateUpdatePosition_S2C;

            messageHandler.Login_PlayerDescription_S2C += MessageHandler_Login_PlayerDescription_S2C;

            messageHandler.Movement_PositionAndMovementEvent_S2C += MessageHandler_Movement_PositionAndMovementEvent_S2C;
            messageHandler.Movement_PositionEvent_S2C += MessageHandler_Movement_PositionEvent_S2C;
            messageHandler.Movement_SetObjectMovement_S2C += MessageHandler_Movement_SetObjectMovement_S2C;
            messageHandler.Movement_VectorUpdate_S2C += MessageHandler_Movement_VectorUpdate_S2C;

            messageHandler.Item_QueryItemManaResponse_S2C += MessageHandler_Item_QueryItemManaResponse_S2C;

            UBHelper.Core.RadarUpdate += Core_RadarUpdate;
        }

        private void Core_RadarUpdate(double uptime) {
            try {
                PruneOldWeenies();
            }
            catch (Exception ex) { FilterCore.LogException(ex); }
        }

        private void PruneOldWeenies() {
            var weenieIds = Weenies.Keys.ToList();

            foreach (var id in weenieIds) {
                if (Weenies.TryGetValue(id, out Weenie weenie)) {
                    // ignore weenies we can see
                    var distance = weenie.DistanceToParent();
                    if (distance < 92f)
                        continue;

                    if (DateTime.UtcNow - weenie.LastAccessTime > TimeSpan.FromSeconds(FORGET_OBJECT_TIME_SECONDS)) {
                        FilterCore.LogError($"Forgetting weenie: 0x{weenie.Id:X8}: {weenie.Value(UBScript.Enums.StringPropertyID.Name)} (dist: {distance})");
                        RemoveWeenie(id);
                    }
                }
            }
        }

        internal Weenie GetWeenie(uint id) {
            if (Weenies.TryGetValue(id, out Weenie result)) {
                return result;
            }

            return null;
        }

        internal Weenie GetOrCreateWeenie(uint id) {
            if (Weenies.TryGetValue(id, out Weenie result)) {
                result.LastAccessTime = DateTime.UtcNow;
                return result;
            }

            var weenie = new Weenie() {
                Id = id,
                LastAccessTime = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };
            Weenies.Add(id, weenie);

            return weenie;
        }

        internal void RemoveWeenie(uint itemGuid) {
            Weenies.Remove(itemGuid);
        }

        #region Message Handlers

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
            weenie._PhysicsDesc._Position.Landcell = e.Data.movementData.origin.landcell;
            weenie._PhysicsDesc._Position._Frame._Origin.X = e.Data.movementData.origin.origin.x;
            weenie._PhysicsDesc._Position._Frame._Origin.Y = e.Data.movementData.origin.origin.y;
            weenie._PhysicsDesc._Position._Frame._Origin.Z = e.Data.movementData.origin.origin.z;
        }

        private void MessageHandler_Movement_PositionEvent_S2C(object sender, Movement_PositionEvent_S2C_EventArgs e) {
            // todo: physics lol
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            if (e.Data.position == null || e.Data.position.origin == null)
                return;
            weenie._PhysicsDesc._Position.Landcell = e.Data.position.origin.landcell;
            weenie._PhysicsDesc._Position._Frame._Origin.X = e.Data.position.origin.origin.x;
            weenie._PhysicsDesc._Position._Frame._Origin.Y = e.Data.position.origin.origin.y;
            weenie._PhysicsDesc._Position._Frame._Origin.Z = e.Data.position.origin.origin.z;
        }

        private void MessageHandler_Movement_PositionAndMovementEvent_S2C(object sender, Movement_PositionAndMovementEvent_S2C_EventArgs e) {
            // todo: physics lol
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            if (e.Data.position == null || e.Data.position.origin == null)
                return;
            weenie._PhysicsDesc._Position.Landcell = e.Data.position.origin.landcell;
            weenie._PhysicsDesc._Position._Frame._Origin.X = e.Data.position.origin.origin.x;
            weenie._PhysicsDesc._Position._Frame._Origin.Y = e.Data.position.origin.origin.y;
            weenie._PhysicsDesc._Position._Frame._Origin.Z = e.Data.position.origin.origin.z;
        }

        private void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            foreach (var kv in e.Data.qualities.skillTable.table) {
                CharacterWeenie.UpdateSkill((UBScript.Enums.SkillID)kv.Key, kv.Value);
            }

            foreach (var contentProfile in e.Data.contentProfile.items) {
                var weenie = GetOrCreateWeenie(contentProfile.iid);
                weenie.AddOrUpdateValue(UBScript.Enums.InstancePropertyID.Container, _gameState.CharacterId);
            }

            foreach (var invPlacement in e.Data.inventoryPlacement.items) {
                var weenie = GetOrCreateWeenie(invPlacement.iid);
                weenie.AddOrUpdateValue(UBScript.Enums.InstancePropertyID.Container, _gameState.CharacterId);
            }
        }

        #region Private Update Handlers (for your character)
        private void MessageHandler_Qualities_PrivateRemovePositionEvent_S2C(object sender, Qualities_PrivateRemovePositionEvent_S2C_EventArgs e) {
            CharacterWeenie._PhysicsDesc._Position.Landcell = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.X = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.Y = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.Z = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.X = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.Y = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.Z = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.W = 0;
        }

        private void MessageHandler_Qualities_PrivateUpdateSkill_S2C(object sender, Qualities_PrivateUpdateSkill_S2C_EventArgs e) {
            CharacterWeenie.UpdateSkill((UBScript.Enums.SkillID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateSkillLevel_S2C(object sender, Qualities_PrivateUpdateSkillLevel_S2C_EventArgs e) {
            CharacterWeenie.UpdateSkillPointsRaised((UBScript.Enums.SkillID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateSkillAC_S2C(object sender, Qualities_PrivateUpdateSkillAC_S2C_EventArgs e) {
            CharacterWeenie.UpdateSkillTraining((UBScript.Enums.SkillID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateAttribute_S2C(object sender, Qualities_PrivateUpdateAttribute_S2C_EventArgs e) {
            CharacterWeenie.UpdateAttribute((UBScript.Enums.AttributeID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateAttributeLevel_S2C(object sender, Qualities_PrivateUpdateAttributeLevel_S2C_EventArgs e) {
            CharacterWeenie.UpdateAttributePointsRaised((UBScript.Enums.AttributeID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateAttribute2nd_S2C(object sender, Qualities_PrivateUpdateAttribute2nd_S2C_EventArgs e) {
            CharacterWeenie.UpdateVital((UBScript.Enums.VitalID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateAttribute2ndLevel_S2C(object sender, Qualities_PrivateUpdateAttribute2ndLevel_S2C_EventArgs e) {
            CharacterWeenie.UpdateVitalPointsRaised((UBScript.Enums.VitalID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateDataID_S2C(object sender, Qualities_PrivateUpdateDataID_S2C_EventArgs e) {
            CharacterWeenie.AddOrUpdateValue((UBScript.Enums.DataPropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveDataIDEvent_S2C(object sender, Qualities_PrivateRemoveDataIDEvent_S2C_EventArgs e) {
            CharacterWeenie.RemoveValue((UBScript.Enums.DataPropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateInstanceID_S2C(object sender, Qualities_PrivateUpdateInstanceID_S2C_EventArgs e) {
            CharacterWeenie.AddOrUpdateValue((UBScript.Enums.InstancePropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveInstanceIDEvent_S2C(object sender, Qualities_PrivateRemoveInstanceIDEvent_S2C_EventArgs e) {
            CharacterWeenie.RemoveValue((UBScript.Enums.InstancePropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateString_S2C(object sender, Qualities_PrivateUpdateString_S2C_EventArgs e) {
            CharacterWeenie.AddOrUpdateValue((UBScript.Enums.StringPropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveStringEvent_S2C(object sender, Qualities_PrivateRemoveStringEvent_S2C_EventArgs e) {
            CharacterWeenie.RemoveValue((UBScript.Enums.StringPropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateFloat_S2C(object sender, Qualities_PrivateUpdateFloat_S2C_EventArgs e) {
            CharacterWeenie.AddOrUpdateValue((UBScript.Enums.FloatPropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveFloatEvent_S2C(object sender, Qualities_PrivateRemoveFloatEvent_S2C_EventArgs e) {
            CharacterWeenie.RemoveValue((UBScript.Enums.FloatPropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateInt64_S2C(object sender, Qualities_PrivateUpdateInt64_S2C_EventArgs e) {
            CharacterWeenie.AddOrUpdateValue((UBScript.Enums.Int64PropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveInt64Event_S2C(object sender, Qualities_PrivateRemoveInt64Event_S2C_EventArgs e) {
            CharacterWeenie.RemoveValue((UBScript.Enums.Int64PropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateInt_S2C(object sender, Qualities_PrivateUpdateInt_S2C_EventArgs e) {
            CharacterWeenie.AddOrUpdateValue((UBScript.Enums.IntPropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveIntEvent_S2C(object sender, Qualities_PrivateRemoveIntEvent_S2C_EventArgs e) {
            CharacterWeenie.RemoveValue((UBScript.Enums.IntPropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateBool_S2C(object sender, Qualities_PrivateUpdateBool_S2C_EventArgs e) {
            CharacterWeenie.AddOrUpdateValue((UBScript.Enums.BoolPropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveBoolEvent_S2C(object sender, Qualities_PrivateRemoveBoolEvent_S2C_EventArgs e) {
            CharacterWeenie.RemoveValue((UBScript.Enums.BoolPropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdatePosition_S2C(object sender, Qualities_PrivateUpdatePosition_S2C_EventArgs e) {
            CharacterWeenie._PhysicsDesc._Position.Landcell = e.Data.value.landcell;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.X = e.Data.value.frame.origin.x;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.Y = e.Data.value.frame.origin.y;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.Z = e.Data.value.frame.origin.z;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.X = e.Data.value.frame.orientation.x;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.Y = e.Data.value.frame.orientation.y;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.Z = e.Data.value.frame.orientation.z;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.W = e.Data.value.frame.orientation.w;
        }
        #endregion // Private Update Handlers

        private void MessageHandler_Qualities_UpdateString_S2C(object sender, Qualities_UpdateString_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue((UBScript.Enums.StringPropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateSkill_S2C(object sender, Qualities_UpdateSkill_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateSkill((UBScript.Enums.SkillID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateSkillLevel_S2C(object sender, Qualities_UpdateSkillLevel_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            // todo: is this right?
            weenie.UpdateSkillPointsRaised((UBScript.Enums.SkillID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateSkillAC_S2C(object sender, Qualities_UpdateSkillAC_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateSkillTraining((UBScript.Enums.SkillID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdatePosition_S2C(object sender, Qualities_UpdatePosition_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);

            weenie._PhysicsDesc._Position.Landcell = e.Data.value.landcell;
            weenie._PhysicsDesc._Position._Frame._Origin.X = e.Data.value.frame.origin.x;
            weenie._PhysicsDesc._Position._Frame._Origin.Y = e.Data.value.frame.origin.y;
            weenie._PhysicsDesc._Position._Frame._Origin.Z = e.Data.value.frame.origin.z;
            weenie._PhysicsDesc._Position._Frame._Orientation.X = e.Data.value.frame.orientation.x;
            weenie._PhysicsDesc._Position._Frame._Orientation.Y = e.Data.value.frame.orientation.y;
            weenie._PhysicsDesc._Position._Frame._Orientation.Z = e.Data.value.frame.orientation.z;
            weenie._PhysicsDesc._Position._Frame._Orientation.W = e.Data.value.frame.orientation.w;
        }

        private void MessageHandler_Qualities_UpdateInt64_S2C(object sender, Qualities_UpdateInt64_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue((UBScript.Enums.Int64PropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateInstanceID_S2C(object sender, Qualities_UpdateInstanceID_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue((UBScript.Enums.InstancePropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateFloat_S2C(object sender, Qualities_UpdateFloat_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue((UBScript.Enums.FloatPropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateDataID_S2C(object sender, Qualities_UpdateDataID_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue((UBScript.Enums.DataPropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateBool_S2C(object sender, Qualities_UpdateBool_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue((UBScript.Enums.BoolPropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateAttribute_S2C(object sender, Qualities_UpdateAttribute_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateAttribute((UBScript.Enums.AttributeID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateAttributeLevel_S2C(object sender, Qualities_UpdateAttributeLevel_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            // todo: is this right?
            weenie.UpdateAttributePointsRaised((UBScript.Enums.AttributeID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateAttribute2nd_S2C(object sender, Qualities_UpdateAttribute2nd_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateVital((UBScript.Enums.VitalID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_UpdateAttribute2ndLevel_S2C(object sender, Qualities_UpdateAttribute2ndLevel_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            // todo: is this right?
            weenie.UpdateVitalPointsRaised((UBScript.Enums.VitalID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_RemoveStringEvent_S2C(object sender, Qualities_RemoveStringEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue((UBScript.Enums.StringPropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_RemovePositionEvent_S2C(object sender, Qualities_RemovePositionEvent_S2C_EventArgs e) {
            // todo position ?
        }

        private void MessageHandler_Qualities_RemoveIntEvent_S2C(object sender, Qualities_RemoveIntEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue((UBScript.Enums.IntPropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_RemoveInt64Event_S2C(object sender, Qualities_RemoveInt64Event_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue((UBScript.Enums.Int64PropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_RemoveInstanceIDEvent_S2C(object sender, Qualities_RemoveInstanceIDEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue((UBScript.Enums.InstancePropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_RemoveFloatEvent_S2C(object sender, Qualities_RemoveFloatEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue((UBScript.Enums.FloatPropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_RemoveDataIDEvent_S2C(object sender, Qualities_RemoveDataIDEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue((UBScript.Enums.DataPropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_RemoveBoolEvent_S2C(object sender, Qualities_RemoveBoolEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.sender);
            weenie.RemoveValue((UBScript.Enums.BoolPropertyID)e.Data.type);
        }

        private void MessageHandler_Qualities_UpdateInt_S2C(object sender, Qualities_UpdateInt_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.AddOrUpdateValue((UBScript.Enums.IntPropertyID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Item_WearItem_S2C(object sender, Item_WearItem_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.itemID);
            weenie._WeenieDesc.Location = (UBScript.Enums.EquipMask)e.Data.slot;
        }

        private void MessageHandler_Item_UpdateStackSize_S2C(object sender, Item_UpdateStackSize_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.itemID);
            weenie._WeenieDesc.StackSize = (ushort)e.Data.amount;
            weenie._WeenieDesc.Value = e.Data.newValue;
        }

        private void MessageHandler_Item_UpdateObject_S2C(object sender, Item_UpdateObject_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie.UpdateObjDesc(e.Data.objDesc);
            weenie.UpdatePhysicsDesc(e.Data.physicsDesc);
            weenie.UpdateWeenieDesc(e.Data.wdesc);
        }

        private void MessageHandler_Item_StopViewingObjectContents_S2C(object sender, Item_StopViewingObjectContents_S2C_EventArgs e) {
            // todo: handle open container
        }

        private void MessageHandler_Item_SetState_S2C(object sender, Item_SetState_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectId);
            weenie._PhysicsDesc.State = (UBScript.Enums.PhysicsState)e.Data.newState;
            weenie._PhysicsDesc.ObjectInstanceSequence = e.Data.objectInstanceSequence;
            weenie._PhysicsDesc.ObjectStateSequence = e.Data.objectStateSequence;
        }

        private void MessageHandler_Item_SetAppraiseInfo_S2C(object sender, Item_SetAppraiseInfo_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            weenie.UpdateStatsTable(e.Data.boolStatsTable);
            weenie.UpdateStatsTable(e.Data.floatStatsTable);
            weenie.UpdateStatsTable(e.Data.int64StatsTable);
            weenie.UpdateStatsTable(e.Data.intStatsTable);
            weenie.UpdateStatsTable(e.Data.strStatsTable);
            weenie.UpdateStatsTable(e.Data.didStatsTable);

            // todo: spells
        }

        private void MessageHandler_Item_ServerSaysRemove_S2C(object sender, Item_ServerSaysRemove_S2C_EventArgs e) {
            RemoveWeenie(e.Data.objectID);
        }

        private void MessageHandler_Item_ServerSaysMoveItem_S2C(object sender, Item_ServerSaysMoveItem_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.item);
            weenie._WeenieDesc.ContainerID = 0;
            // todo: better containers
        }

        private void MessageHandler_Item_ServerSaysContainID_S2C(object sender, Item_ServerSaysContainID_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.itemID);
            weenie._WeenieDesc.ContainerID = e.Data.containerID;
            // todo: better containers
        }

        private void MessageHandler_Item_ParentEvent_S2C(object sender, Item_ParentEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.childID);
            weenie._WeenieDesc.Owner = e.Data.parentID;
        }

        private void MessageHandler_Item_OnViewContents_S2C(object sender, Item_OnViewContents_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.containerID);
            // todo: update container contents
            // todo: handle open container
        }

        private void MessageHandler_Item_ObjDescEvent_S2C(object sender, Item_ObjDescEvent_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            weenie.UpdateObjDesc(e.Data.objDesc);
        }

        private void DecalCore_ItemDestroyed(object sender, Decal.Adapter.ItemDestroyedEventArgs e) {
            RemoveWeenie((uint)e.ItemGuid);
        }

        private void MessageHandler_Item_CreateObject_S2C(object sender, Item_CreateObject_S2C_EventArgs e) {
            var weenie = GetOrCreateWeenie(e.Data.objectID);
            weenie.UpdateObjDesc(e.Data.objDesc);
            weenie.UpdatePhysicsDesc(e.Data.physicsdesc);
            weenie.UpdateWeenieDesc(e.Data.wdesc);
        }

        private void MessageHandler_Item_DeleteObject_S2C(object sender, Item_DeleteObject_S2C_EventArgs e) {
            Weenies.Remove(e.Data.objectID);
        }
        #endregion // Message Handlers

        public void Dispose() {
            FilterCore.DecalCore.ItemDestroyed -= DecalCore_ItemDestroyed;

            messageHandler.Item_CreateObject_S2C -= MessageHandler_Item_CreateObject_S2C;
            messageHandler.Item_DeleteObject_S2C -= MessageHandler_Item_DeleteObject_S2C;
            messageHandler.Item_ObjDescEvent_S2C -= MessageHandler_Item_ObjDescEvent_S2C;
            messageHandler.Item_OnViewContents_S2C -= MessageHandler_Item_OnViewContents_S2C;
            messageHandler.Item_ParentEvent_S2C -= MessageHandler_Item_ParentEvent_S2C;
            messageHandler.Item_ServerSaysContainID_S2C -= MessageHandler_Item_ServerSaysContainID_S2C;
            messageHandler.Item_ServerSaysMoveItem_S2C -= MessageHandler_Item_ServerSaysMoveItem_S2C;
            messageHandler.Item_ServerSaysRemove_S2C -= MessageHandler_Item_ServerSaysRemove_S2C;
            messageHandler.Item_SetAppraiseInfo_S2C -= MessageHandler_Item_SetAppraiseInfo_S2C;
            messageHandler.Item_SetState_S2C -= MessageHandler_Item_SetState_S2C;
            messageHandler.Item_StopViewingObjectContents_S2C -= MessageHandler_Item_StopViewingObjectContents_S2C;
            messageHandler.Item_UpdateObject_S2C -= MessageHandler_Item_UpdateObject_S2C;
            messageHandler.Item_UpdateStackSize_S2C -= MessageHandler_Item_UpdateStackSize_S2C;
            messageHandler.Item_WearItem_S2C -= MessageHandler_Item_WearItem_S2C;
        }
    }
}