using System;
using System.Collections.Generic;
using System.Linq;
using UBScript;
using UBScript.Enums;
using UBCommon;
using UBCommon.Enums;
using UBCommon.HandlerEventArgs;
using UBCommon.DataTypes;
using System.ComponentModel;
using UBScript.EventArgs;

namespace UBScript.Interfaces {
    /// <summary>
    /// Information about the world around your character
    /// </summary>
    public class WorldState : IDisposable {
        private const int FORGET_OBJECT_TIME_SECONDS = 25;
        private ILogger _log;
        private ScriptManager _manager;
        private MessageHandler _messageHandler => _manager.MessageHandler;
        private GameState _gameState => _manager.GameState;

        private List<uint> _createdWeenies = new List<uint>();
        private Dictionary<uint, Weenie> _weenies = new Dictionary<uint, Weenie>();
        internal Weenie CharacterWeenie { get; }

        /// <summary>
        /// Fired when the client learns about a new object.
        /// </summary>
        public event EventHandler<WeenieCreatedEventArgs> OnWeenieCreated;

        /// <summary>
        /// Fired when the client forgets about an object.
        /// </summary>
        public event EventHandler<WeenieReleasedEventArgs> OnWeenieReleased;

        /// <summary>
        /// Fired when your character opens a landscape container.
        /// </summary>
        public event EventHandler<ContainerOpenedEventArgs> OnContainerOpened;

        /// <summary>
        /// Fired when your character closes a landscape container.
        /// </summary>
        public event EventHandler<ContainerClosedEventArgs> OnContainerClosed;

        /// <summary>
        /// Fired once every second (ish).
        /// </summary>
        public event EventHandler<System.EventArgs> OnTick;

        /// <summary>
        /// Information about the physics environment around you
        /// </summary>
        public virtual PhysicsEnvironment PhysicsEnvironment { get; }

        /// <summary>
        /// Information about the current vendor
        /// </summary>
        public virtual Vendor Vendor { get; }

        /// <summary>
        /// The currently opened container, if any
        /// </summary>
        public virtual Weenie OpenContainer { get; private set; } = null;

        /// <summary>
        /// A list of all weenies that the client knows about.
        /// </summary>
        public virtual IEnumerable<Weenie> AllWeenies => _gameState.WorldState._weenies.Values.Select(w => (Weenie)w);

        /// <summary>
        /// A list of all landscape objects. (weenies that have no container)
        /// </summary>
        public virtual IEnumerable<Weenie> LandscapeWeenies => _weenies.Values.Where(w => w.ContainerId == 0);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="manager"></param>
        /// <param name="logger"></param>
        public WorldState(ScriptManager manager, ILogger logger) {
            _log = logger;
            _manager = manager;

            PhysicsEnvironment = new PhysicsEnvironment(manager);
            Vendor = new Vendor(manager, logger);

            CharacterWeenie = GetOrCreateWeenie(_manager.GameState.CharacterId);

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

        #region Public API
        /// <summary>
        /// Get a weenie by id
        /// </summary>
        /// <param name="weenieId">The weenie id to get</param>
        /// <returns>the weenie, or null if it doesnt exist</returns>
        public Weenie GetWeenie(uint weenieId) {
            if (_weenies.TryGetValue(weenieId, out Weenie result)) {
                return result;
            }

            return null;
        }

        /// <summary>
        /// Try to get a weenie
        /// </summary>
        /// <param name="weenieId">The weenie id to get</param>
        /// <param name="weenie">The found weenie (or null if not found)</param>
        /// <returns>true if the weenie was found, false otherwise</returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool TryGetWeenie(uint weenieId, out Weenie weenie) {
            weenie = GetWeenie(weenieId);
            return weenie != null;
        }

        /// <summary>
        /// Check if a weenie exists
        /// </summary>
        /// <param name="weenieId"></param>
        /// <returns></returns>
        public bool WeenieExists(uint weenieId) {
            return _weenies.ContainsKey(weenieId);
        }
        #endregion // Public API

        internal void Tick() {
            // todo: make a proper queue
            var allWeenies = _weenies.Values.ToList();
            foreach (var weenie in allWeenies) {
                if (weenie.WielderId == _gameState.CharacterId || weenie.ContainerId == _gameState.CharacterId)
                    continue;

                var parent = weenie.GetTopmostParent();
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

            OnTick?.Invoke(this, System.EventArgs.Empty);
        }

        internal Weenie GetOrCreateWeenie(uint weenieId) {
            if (_weenies.TryGetValue(weenieId, out Weenie result)) {
                result.LastAccessTime = DateTime.UtcNow;
                return result;
            }

            var weenie = new Weenie(_log, _manager, _gameState);
            weenie.Id = weenieId;
            weenie.LastAccessTime = DateTime.UtcNow;
            weenie.CreatedAt = DateTime.UtcNow;
            
            _weenies.Add(weenieId, weenie);
            OnWeenieCreated?.Invoke(this, new WeenieCreatedEventArgs(weenieId));

            return weenie;
        }

        protected void RemoveWeenie(uint weenieId) {
            if (weenieId == _gameState.Character.Weenie.Id)
                return;
            
            if (_weenies.TryGetValue(weenieId, out Weenie weenieToRemove)) {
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
                if (weenieToRemove.ContainerId != 0 && _weenies.TryGetValue(weenieToRemove.ContainerId, out Weenie container)) {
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

                if (weenieToRemove.WielderId != 0 && _weenies.TryGetValue(weenieToRemove.WielderId, out Weenie wielder)) {
                    wielder.EquipmentIds.Remove(weenieToRemove.Id);
                }
            }

            _weenies.Remove(weenieId);
            OnWeenieReleased?.Invoke(this, new WeenieReleasedEventArgs(weenieId));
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

            if (_gameState.WorldState._weenies.TryGetValue(e.Data.containerID, out Weenie newContainer)) {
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

            if (container.Container?.Id != _gameState.CharacterId) {
                OpenContainer = container;

                // todo: i think we should delay this until we recieve all createobject messages for the contents?
                OnContainerOpened?.Invoke(this, new ContainerOpenedEventArgs(container));
            }
        }

        private void MessageHandler_Item_StopViewingObjectContents_S2C(object sender, Item_StopViewingObjectContents_S2C_EventArgs e) {
            var container = GetOrCreateWeenie(e.Data.objectID);

            OpenContainer = null;

            OnContainerClosed?.Invoke(this, new ContainerClosedEventArgs(container));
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