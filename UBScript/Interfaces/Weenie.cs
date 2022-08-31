using System;
using System.Collections.Generic;
using System.Linq;
using UBCommon.Enums;
using UBCommon.DataTypes;
using UBScript.EventArgs;
using UBScript.Lib;

namespace UBScript.Interfaces {
    /// <summary>
    /// Represents an ingame weenie object.  All selectable (and some non-selectable) objects are weenies.
    /// </summary>
    public class Weenie {
        private static readonly InstancePropertyID[] _parentInstanceIds = {
            InstancePropertyID.Container,
            InstancePropertyID.Wielder
        };
        private ILogger _log;
        private ScriptManager _manager;
        private GameState _gameState;
        private ClientActions _actions => _gameState.Actions;

        /// <summary>
        /// Fired when this weenie's position is updated by the server
        /// </summary>
        public event EventHandler<ServerPositionChangedEventArgs> OnPositionChanged;

        /// <summary>
        /// The id of this weenie object
        /// </summary>
        public uint Id { get; set; }

        /// <summary>
        /// The name of this weenie object.
        /// </summary>
        public string Name => Value(StringPropertyID.Name);

        public ObjectDescription ObjectDescription { get; } = new ObjectDescription();

        public PhysicsDescription PhysicsDesc { get; } = new PhysicsDescription();

        public Dictionary<IntPropertyID, int> IntValues { get; } = new Dictionary<IntPropertyID, int>();
        public Dictionary<Int64PropertyID, long> Int64Values { get; } = new Dictionary<Int64PropertyID, long>();
        public Dictionary<StringPropertyID, string> StringValues { get; } = new Dictionary<StringPropertyID, string>();
        public Dictionary<BoolPropertyID, bool> BoolValues { get; } = new Dictionary<BoolPropertyID, bool>();
        public Dictionary<FloatPropertyID, float> FloatValues { get; } = new Dictionary<FloatPropertyID, float>();
        public Dictionary<InstancePropertyID, uint> InstanceValues { get; } = new Dictionary<InstancePropertyID, uint>();
        public Dictionary<DataPropertyID, uint> DataValues { get; } = new Dictionary<DataPropertyID, uint>();

        public Dictionary<SkillID, Skill> Skills { get; } = new Dictionary<SkillID, Skill>();

        public Dictionary<AttributeID, Attribute> Attributes { get; } = new Dictionary<AttributeID, Attribute>();

        public Dictionary<VitalID, Vital> Vitals { get; } = new Dictionary<VitalID, Vital>();

        /// <summary>
        /// List of layered spell ids this item has. (this is not active spells, these are spells that the item contains)
        /// </summary>
        public List<LayeredSpellID> SpellIds { get; } = new List<LayeredSpellID>();

        /// <summary>
        /// List of layered spell ids of active enchantments this item has.
        /// </summary>
        public List<LayeredSpellID> EnchantmentIds { get; } = new List<LayeredSpellID>();

        /// <summary>
        /// The spell id of this item, like for built-in wand spells
        /// </summary>
        public uint SpellId { get; private set; }

        private DateTime _lastAccessTime = DateTime.UtcNow;

        /// <summary>
        /// Last time this weenie received data from the server
        /// </summary>
        public DateTime LastAccessTime {
            get => _lastAccessTime;
            set {
                _lastAccessTime = value;

                foreach (var child in Equipment) {
                    child.LastAccessTime = value;
                }
                foreach (var child in Containers) {
                    child.LastAccessTime = value;
                }
            }
        }

        /// <summary>
        /// The date this weenie was created at, in memory.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// child item ids, excluding containers // equipped (assuming this item is a container) (not recursive,
        /// meaning it doesn't include child container items, just non-container items contained directly in this container)
        /// </summary>
        public List<uint> ItemIds { get; } = new List<uint>();

        /// <summary>
        /// child item weenies, excluding containers // equipped (assuming this item is a container) (not recursive,
        /// meaning it doesn't include child container items, just non-container items contained directly in this container)
        /// </summary>
        public IEnumerable<Weenie> Items => ItemIds.Select(id => _gameState.WorldState.GetWeenie(id));

        /// <summary>
        /// List of weenie ids contained with this item. It also returns item ids contained within containers within this container.
        /// </summary>
        public IEnumerable<uint> AllItemIds {
            get {
                var itemIds = new List<uint>();

                itemIds.AddRange(ItemIds);
                foreach (var container in Containers) {
                    itemIds.AddRange(container.ItemIds);
                }

                return itemIds;
            }
        }

        /// <summary>
        /// List of weenies contained with this item. It also returns items contained within containers within this container.
        /// </summary>
        public IEnumerable<Weenie> AllItems => AllItemIds.Select(id => _gameState.WorldState.GetWeenie(id));

        /// <summary>
        /// child container ids, including foci (assuming this item is a container)
        /// </summary>
        public List<uint> ContainerIds { get; } = new List<uint>();

        /// <summary>
        /// List of child container weenies, including foci
        /// </summary>
        public IEnumerable<Weenie> Containers => ContainerIds.Select(id => _gameState.WorldState.GetWeenie(id));

        /// <summary>
        /// item ids equipped to this weenie
        /// </summary>
        public List<uint> EquipmentIds { get; } = new List<uint>();

        /// <summary>
        /// List of weenies equipped to this weenie.
        /// </summary>
        public IEnumerable<Weenie> Equipment => EquipmentIds.Select(id => _gameState.WorldState.GetWeenie(id));

        /// <summary>
        /// the container id this is inside, 0 if none.
        /// </summary>
        public uint ContainerId => Value(InstancePropertyID.Container);

        /// <summary>
        /// The container weenie this weenie is inside. null if none
        /// </summary>
        public Weenie Container => _gameState.WorldState.GetWeenie(ContainerId);

        /// <summary>
        /// the id of the object wielding this item, 0 if none
        /// </summary>
        public uint WielderId => Value(InstancePropertyID.Wielder);

        /// <summary>
        /// The weenie wielding this weenie, null if none
        /// </summary>
        public Weenie Wielder => _gameState.WorldState.GetWeenie(WielderId);

        /// <summary>
        /// Equipment coverage priority
        /// </summary>
        public CoverageMask ClothingPriority => (CoverageMask)Value(IntPropertyID.ClothingPriority);

        /// <summary>
        /// Radar blip color
        /// </summary>
        public RadarColor RadarColor => (RadarColor)Value(IntPropertyID.RadarBlipColor);

        /// <summary>
        /// Radar Behavior
        /// </summary>
        public RadarBehavior RadarBehavior => (RadarBehavior)Value(IntPropertyID.ShowableOnRadar);

        /// <summary>
        /// Material
        /// </summary>
        public MaterialType Material => (MaterialType)Value(IntPropertyID.MaterialType);

        /// <summary>
        /// If this item is wielded, the slots it currently covers
        /// </summary>
        public EquipMask CurrentWieldedLocation => (EquipMask)Value(IntPropertyID.CurrentWieldedLocation);

        /// <summary>
        /// The valid locations this item can be wielded to
        /// </summary>
        public EquipMask ValidWieldedLocations => (EquipMask)Value(IntPropertyID.ValidLocations);

        /// <summary>
        /// The type of ammo this is, only applicable if its projectile ammo
        /// todo: what defines something being projectile ammo?
        /// </summary>
        public AmmoType AmmoType => (AmmoType)Value(IntPropertyID.AmmoType);

        /// <summary>
        /// Type of object this is
        /// </summary>
        public ObjectType ObjectType => (ObjectType)Value(IntPropertyID.ItemType);

        /// <summary>
        /// Type of items that this can be used on?
        /// </summary>
        public ObjectType TargetType => (ObjectType)Value(IntPropertyID.TargetType);

        /// <summary>
        /// Icon effects, like border highlights
        /// </summary>
        public IconHighlight IconEffects => (IconHighlight)Value(DataPropertyID.IconOverlaySecondary);

        /// <summary>
        /// The type of wieldable item this is
        /// </summary>
        public WieldType CombatUse => (WieldType)Value(IntPropertyID.CombatUse);

        /// <summary>
        /// Object description
        /// </summary>
        public ObjectDescriptionFlag ObjectDescriptionFlag { get; internal set; }

        /// <summary>
        /// Burden
        /// </summary>
        public ushort Burden { get; internal set; }

        /// <summary>
        /// Weenie ClassId
        /// </summary>
        public uint ClassId { get; internal set; }

        /// <summary>
        /// Type of container
        /// </summary>
        public ContainerProperties ContainerProperties { get; internal set; }

        /// <summary>
        /// Physics State
        /// </summary>
        public PhysicsState PhysicsState => (PhysicsState)Value(IntPropertyID.PhysicsState);

        /// <summary>
        /// Wether or not this weenie has appraisal data from the server.
        /// </summary>
        public bool HasAppraisalData { get; internal set; }

        /// <summary>
        /// The last time we got appraisal data from the server
        /// </summary>
        public DateTime LastAppraisalResponse { get; internal set; } = DateTime.MinValue;

        /// <summary>
        /// Last position the server reported this weenie at, only applies to items in the landscape
        /// </summary>
        public Position ServerPosition { get; } = new Position();

        /// <summary>
        /// The stance the weenie is in, only applies to creatures.
        /// </summary>
        public StanceMode Stance { get; private set; } = StanceMode.NonCombat;

        /// <summary>
        /// The combat mode the weenie is in, only applies to creatures.
        /// </summary>
        public CombatMode CombatMode {
            get {
                switch (Stance) {
                    case StanceMode.HandCombat:
                    case StanceMode.DualWieldCombat:
                    case StanceMode.SwordCombat:
                    case StanceMode.SwordShieldCombat:
                    case StanceMode.TwoHandedStaffCombat:
                    case StanceMode.TwoHandedSwordCombat:
                        return CombatMode.Melee;
                    case StanceMode.BowCombat:
                    case StanceMode.AtlatlCombat:
                    case StanceMode.CrossbowCombat:
                    case StanceMode.CrossBowNoAmmo:
                    case StanceMode.ThrownShieldCombat:
                    case StanceMode.ThrownWeaponCombat:
                        return CombatMode.Missle;
                    case StanceMode.MagicCombat:
                        return CombatMode.Magic;
                    default:
                        return CombatMode.NonCombat;
                }
            }
        }

        public int ContainerID { get; internal set; }

        public Weenie(ILogger logger, ScriptManager manager, GameState gameState) {
            _log = logger;
            _manager = manager;
            _gameState = gameState;
        }

        #region Public API
        /// <summary>
        /// Gets the topmost parent of a weenie. (ie, the wielder / container, recursively).
        /// This can return the same weenie if there is no parent.
        /// </summary>
        /// <returns>The topmost weenie this weenie belongs to</returns>
        public Weenie GetTopmostParent() {
            var finalParent = this;

            while (true) {
                var foundInstance = false;
                foreach (var instancePropertyID in _parentInstanceIds) {
                    var instanceId = finalParent.Value(instancePropertyID);
                    if (instanceId != 0) {
                        if (_gameState.WorldState.TryGetWeenie(instanceId, out Weenie instance)) {
                            finalParent = instance;
                            foundInstance = true;
                            continue;
                        }
                    }
                }

                if (!foundInstance)
                    break;
            }

            return finalParent;
        }

        /// <summary>
        /// Get the 3d distance from one weenie to another weenie Id
        /// </summary>
        /// <param name="otherId">The id of the other weenie to get the distance to from this one</param>
        /// <returns>The distance</returns>
        public float DistanceTo3D(uint otherId) {
            var other = _manager.GameState.WorldState.GetWeenie(otherId);

            if (other == null)
                return -1f;

            return DistanceTo3D(other);
        }

        /// <summary>
        /// Get the 3d distance from one weenie to another weenie
        /// </summary>
        /// <param name="other">The weenie to get the distance to from this one</param>
        /// <returns>The distance</returns>
        public float DistanceTo3D(Weenie other) {
            return ServerPosition.DistanceTo3D(other.ServerPosition);
        }

        /// <summary>
        /// Get the 2d distance from one weenie to another weenie Id
        /// </summary>
        /// <param name="otherId">The id of the other weenie to get the distance to from this one</param>
        /// <returns>The distance</returns>
        public float DistanceTo2d(uint otherId) {
            var other = _manager.GameState.WorldState.GetWeenie(otherId);

            if (other == null)
                return -1f;

            return DistanceTo2D(other);
        }

        /// <summary>
        /// Get the 2d distance from one weenie to another weenie
        /// </summary>
        /// <param name="other">The weenie to get the distance to from this one</param>
        /// <returns>The distance</returns>
        public float DistanceTo2D(Weenie other) {
            return ServerPosition.DistanceTo2D(other.ServerPosition);
        }

        /// <summary>
        /// Attempt to give this weenie to another player/npc
        /// </summary>
        /// <param name="targetWeenie">The weenie of the target</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool GiveTo(Weenie targetWeenie, Action<GiveWeenieResult> callback) {
            return _actions.GiveWeenie(Id, targetWeenie.Id, callback);
        }

        /// <summary>
        /// Attempt to give this weenie to another player/npc
        /// </summary>
        /// <param name="targetWeenie">The weenie of the target</param>
        /// <returns>A promise</returns>
        public Promise<GiveWeenieResult> GiveTo(Weenie targetWeenie) {
            return _actions.GiveWeenie(Id, targetWeenie.Id);
        }

        /// <summary>
        /// Attempt to use this weenie on another.
        /// </summary>
        /// <param name="targetWeenie">target weenie<param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool ApplyTo(Weenie targetWeenie, Action<ApplyWeenieResult> callback) {
            return _actions.ApplyWeenie(Id, targetWeenie.Id, callback);
        }

        /// <summary>
        /// Attempt to use this weenie on another.
        /// </summary>
        /// <param name="targetWeenie">target weenie</param>
        /// <returns>A promise</returns>
        public Promise<ApplyWeenieResult> ApplyTo(Weenie targetWeenie) {
            return _actions.ApplyWeenie(Id, targetWeenie.Id);
        }

        /// <summary>
        /// Attempt to wield this weenie (weapons / armor). The weenie must be in your inventory or the landscape.
        /// </summary>
        /// <param name="slot">The slot to place this item in. -1 for auto</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool AutoWield(int slot, Action<AutoWieldResult> callback) {
            return _actions.AutoWield(Id, slot, callback);
        }

        /// <summary>
        /// Attempt to wield this weenie (weapons / armor). The weenie must be in your inventory or the landscape.
        /// </summary>
        /// <param name="slot">The slot to place this weenie in. -1 for auto</param>
        /// <returns>A promise</returns>
        public Promise<AutoWieldResult> AutoWield(int slot) {
            return _actions.AutoWield(Id, slot);
        }

        /// <summary>
        /// Try and drop this weenie. It must be in your inventory.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool Drop(Action<DropWeenieResult> callback) {
            return _actions.DropWeenie(Id, callback);
        }

        /// <summary>
        /// Try and drop this weenie. It must be in your inventory.
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<DropWeenieResult> Drop() {
            return _actions.DropWeenie(Id);
        }

        /// <summary>
        /// Attempt to move this weenie to a weenie container.
        /// </summary>
        /// <param name="containerWeenie">The weenie of the container to move this weenie to</param>
        /// <param name="slot">The slot in the container to place the item. Slot 0 is the first slot.</param>
        /// <param name="stack">Wether or not to attempt to merge a stacked item with an existing stack in the container</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool MoveTo(Weenie containerWeenie, uint slot, bool stack, Action<MoveWeenieResult> callback) {
            return _actions.MoveWeenie(Id, containerWeenie.Id, slot, stack, callback);
        }

        /// <summary>
        /// Attempt to move this weenie to a weenie container.
        /// </summary>
        /// <param name="containerWeenie">The weenie of the container to move this weenie to</param>
        /// <param name="slot">The slot in the container to place the item. Slot 0 is the first slot.</param>
        /// <param name="stack">Wether or not to attempt to merge a stacked item with an existing stack in the container</param>
        /// <returns>A promise</returns>
        public Promise<MoveWeenieResult> MoveTo(Weenie containerWeenie, uint slot, bool stack) {
            return _actions.MoveWeenie(Id, containerWeenie.Id, slot, stack);
        }

        /// <summary>
        /// Request assessment data for this weenie
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool Appraise(Action<AppraiseResult> callback) {
            return _actions.Appraise(Id, callback);
        }

        /// <summary>
        /// Request assessment data for this weenie
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<AppraiseResult> Appraise() {
            return _actions.Appraise(Id);
        }

        /// <summary>
        /// Adds this weenie to the salvage panel.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool AddToSalvagePanel(Action<SalvagePanelAddResult> callback) {
            return _actions.SalvagePanelAdd(Id, callback);
        }

        /// <summary>
        /// Adds this weenie to the salvage panel.
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<SalvagePanelAddResult> AddToSalvagePanel() {
            return _actions.SalvagePanelAdd(Id);
        }

        /// <summary>
        /// Select this weenie. This call is client side, nothing gets sent to the server.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool Select(Action<SelectWeenieResult> callback) {
            return _actions.SelectWeenie(Id, callback);
        }

        /// <summary>
        /// Select this weenie. This call is client side, nothing gets sent to the server.
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<SelectWeenieResult> Select() {
            return _actions.SelectWeenie(Id);
        }

        /// <summary>
        /// Attempt to use this weenie
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool Use(Action<UseWeenietResult> callback) {
            return _actions.UseWeenie(Id, callback);
        }

        /// <summary>
        /// Attempt to use this weenie
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<UseWeenietResult> Use() {
            return _actions.UseWeenie(Id);
        }

        /// <summary>
        /// Adds this weenie to your side of the trade window
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool AddToTrade(Action<TradeAddResult> callback) {
            return _actions.TradeAdd(Id, callback);
        }

        /// <summary>
        /// Adds this weenie to your side of the trade window
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<TradeAddResult> AddToTrade() {
            return _actions.TradeAdd(Id);
        }

        /// <summary>
        /// Check if this weenie has the specified IntPropertyID defined.
        /// </summary>
        /// <param name="key">The IntPropertyID to check</param>
        /// <returns>true if set, false if not set</returns>
        public bool HasValue(IntPropertyID key) {
            return IntValues.ContainsKey(key);
        }

        /// <summary>
        /// Check if this weenie has the specified Int64PropertyID defined.
        /// </summary>
        /// <param name="key">The Int64PropertyID to check</param>
        /// <returns>true if set, false if not set</returns>
        public bool HasValue(Int64PropertyID key) {
            return Int64Values.ContainsKey(key);
        }

        /// <summary>
        /// Check if this weenie has the specified StringPropertyID defined.
        /// </summary>
        /// <param name="key">The StringPropertyID to check</param>
        /// <returns>true if set, false if not set</returns>
        public bool HasValue(StringPropertyID key) {
            return StringValues.ContainsKey(key);
        }

        /// <summary>
        /// Check if this weenie has the specified BoolPropertyID defined.
        /// </summary>
        /// <param name="key">The BoolPropertyID to check</param>
        /// <returns>true if set, false if not set</returns>
        public bool HasValue(BoolPropertyID key) {
            return BoolValues.ContainsKey(key);
        }

        /// <summary>
        /// Check if this weenie has the specified FloatPropertyID defined.
        /// </summary>
        /// <param name="key">The FloatPropertyID to check</param>
        /// <returns>true if set, false if not set</returns>
        public bool HasValue(FloatPropertyID key) {
            return FloatValues.ContainsKey(key);
        }

        /// <summary>
        /// Check if this weenie has the specified InstancePropertyID defined.
        /// </summary>
        /// <param name="key">The InstancePropertyID to check</param>
        /// <returns>true if set, false if not set</returns>
        public bool HasValue(InstancePropertyID key) {
            return InstanceValues.ContainsKey(key);
        }

        /// <summary>
        /// Check if this weenie has the specified DataPropertyID defined.
        /// </summary>
        /// <param name="key">The DataPropertyID to check</param>
        /// <returns>true if set, false if not set</returns>
        public bool HasValue(DataPropertyID key) {
            return DataValues.ContainsKey(key);
        }

        /// <summary>
        /// Gets the value of the specified IntPropertyID if it exists, or returns a default value.
        /// </summary>
        /// <param name="key">The IntPropertyID value to get</param>
        /// <param name="default">The default value to return if no IntPropertyID is defined</param>
        /// <returns>The value of the specified IntPropertyID key, otherwise returns the specified default</returns>
        public int Value(IntPropertyID key, int @default = 0) {
            if (IntValues.TryGetValue(key, out int value)) {
                return value;
            }

            return @default;
        }

        /// <summary>
        /// Gets the value of the specified Int64PropertyID if it exists, or returns a default value.
        /// </summary>
        /// <param name="key">The Int64PropertyID value to get</param>
        /// <param name="default">The default value to return if no Int64PropertyID is defined</param>
        /// <returns>The value of the specified Int64PropertyID key, otherwise returns the specified default</returns>
        public long Value(Int64PropertyID key, long @default = 0) {
            if (Int64Values.TryGetValue(key, out long value)) {
                return value;
            }

            return @default;
        }

        /// <summary>
        /// Gets the value of the specified StringPropertyID if it exists, or returns a default value.
        /// </summary>
        /// <param name="key">The StringPropertyID value to get</param>
        /// <param name="default">The default value to return if no StringPropertyID is defined</param>
        /// <returns>The value of the specified StringPropertyID key, otherwise returns the specified default</returns>
        public string Value(StringPropertyID key, string @default = "") {
            if (StringValues.TryGetValue(key, out string value)) {
                return value;
            }

            return @default;
        }

        /// <summary>
        /// Gets the value of the specified BoolPropertyID if it exists, or returns a default value.
        /// </summary>
        /// <param name="key">The BoolPropertyID value to get</param>
        /// <param name="default">The default value to return if no BoolPropertyID is defined</param>
        /// <returns>The value of the specified BoolPropertyID key, otherwise returns the specified default</returns>
        public bool Value(BoolPropertyID key, bool @default = false) {
            if (BoolValues.TryGetValue(key, out bool value)) {
                return value;
            }

            return @default;
        }

        /// <summary>
        /// Gets the value of the specified FloatPropertyID if it exists, or returns a default value.
        /// </summary>
        /// <param name="key">The FloatPropertyID value to get</param>
        /// <param name="default">The default value to return if no FloatPropertyID is defined</param>
        /// <returns>The value of the specified FloatPropertyID key, otherwise returns the specified default</returns>
        public float Value(FloatPropertyID key, float @default = 0f) {
            if (FloatValues.TryGetValue(key, out float value)) {
                return value;
            }

            return @default;
        }

        /// <summary>
        /// Gets the value of the specified InstancePropertyID if it exists, or returns a default value.
        /// </summary>
        /// <param name="key">The InstancePropertyID value to get</param>
        /// <param name="default">The default value to return if no InstancePropertyID is defined</param>
        /// <returns>The value of the specified InstancePropertyID key, otherwise returns the specified default</returns>
        public uint Value(InstancePropertyID key, uint @default = 0) {
            if (InstanceValues.TryGetValue(key, out uint value)) {
                return value;
            }

            return @default;
        }

        /// <summary>
        /// Gets the value of the specified DataPropertyID if it exists, or returns a default value.
        /// </summary>
        /// <param name="key">The DataPropertyID value to get</param>
        /// <param name="default">The default value to return if no DataPropertyID is defined</param>
        /// <returns>The value of the specified DataPropertyID key, otherwise returns the specified default</returns>
        public uint Value(DataPropertyID key, uint @default = 0) {
            if (DataValues.TryGetValue(key, out uint value)) {
                return value;
            }

            return @default;
        }
        #endregion // Public API

        #region Property Methods
        internal void AddOrUpdateValue(IntPropertyID key, int value) {
            if (IntValues.ContainsKey(key)) {
                IntValues[key] = value;
            }
            else {
                IntValues.Add(key, value);
            }
        }

        internal void AddOrUpdateValue(Int64PropertyID key, long value) {
            if (Int64Values.ContainsKey(key)) {
                Int64Values[key] = value;
            }
            else {
                Int64Values.Add(key, value);
            }
        }

        internal void AddOrUpdateValue(FloatPropertyID key, float value) {
            if (FloatValues.ContainsKey(key)) {
                FloatValues[key] = value;
            }
            else {
                FloatValues.Add(key, value);
            }
        }

        internal void AddOrUpdateValue(StringPropertyID key, string value) {
            if (StringValues.ContainsKey(key)) {
                StringValues[key] = value;
            }
            else {
                StringValues.Add(key, value);
            }
        }

        internal void AddOrUpdateValue(BoolPropertyID key, bool value) {
            if (BoolValues.ContainsKey(key)) {
                BoolValues[key] = value;
            }
            else {
                BoolValues.Add(key, value);
            }
        }

        internal void AddOrUpdateValue(InstancePropertyID key, uint value) {
            if (InstanceValues.TryGetValue(key, out uint oldValue) && oldValue == value) {
                return;
            }

            //_log.Log($"Setting 0x{Id:X8} {Name} {key} to 0x{value:X8} (was: 0x{Value(key):X8})");

            // not sure we should be doing this here... this should probably be in WorldState?
            // its just convenient to do it here so we know we will catch when certain properties
            // are updated...
            switch (key) {
                case InstancePropertyID.Container:
                    // check for old container
                    if (InstanceValues.TryGetValue(key, out uint oldContainerId)) {
                        // try and remove this from old container
                        if(_gameState.WorldState.TryGetWeenie(oldContainerId, out Weenie oldContainer)) {
                            switch (ContainerProperties) {
                                case ContainerProperties.None:
                                    oldContainer.ItemIds.Remove(Id);
                                    break;
                                case ContainerProperties.Foci:
                                case ContainerProperties.Container:
                                    oldContainer.ContainerIds.Remove(Id);
                                    break;
                            }
                        }
                    }
                    // check for new container
                    if (value != 0 && _gameState.WorldState.TryGetWeenie(value, out Weenie newContainer)) {
                        // add to parent container items
                        switch (ContainerProperties) {
                            case ContainerProperties.None:
                                newContainer.ItemIds.Add(Id);
                                break;
                            case ContainerProperties.Foci:
                            case ContainerProperties.Container:
                                newContainer.ContainerIds.Add(Id);
                                break;
                        }
                    }
                    break;
                case InstancePropertyID.Wielder:
                    //_log.Log($"Setting {Name} 0x{Id:X8} wielder to 0x{value:X8}");

                    // check for old wielder
                    if (InstanceValues.TryGetValue(key, out uint oldWielderId)) {
                        // try and remove this from old wielder equipment
                        if(_gameState.WorldState.TryGetWeenie(oldWielderId, out Weenie oldWielder)) {
                            oldWielder.EquipmentIds.Remove(Id);
                        }
                    }
                    // check for new wielder
                    if (value != 0 && _gameState.WorldState.TryGetWeenie(value, out Weenie newWielder)) {
                        // add to parent equipment
                        newWielder.EquipmentIds.Add(Id);
                    }
                    break;
            }


            if (InstanceValues.ContainsKey(key)) {
                InstanceValues[key] = value;
            }
            else {
                InstanceValues.Add(key, value);
            }
        }

        internal void AddOrUpdateValue(DataPropertyID key, uint value) {
            if (DataValues.ContainsKey(key)) {
                DataValues[key] = value;
            }
            else {
                DataValues.Add(key, value);
            }
        }

        internal void RemoveValue(BoolPropertyID key) {
            BoolValues.Remove(key);
        }

        internal void RemoveValue(FloatPropertyID key) {
            FloatValues.Remove(key);
        }

        internal void RemoveValue(IntPropertyID key) {
            IntValues.Remove(key);
        }

        internal void RemoveValue(Int64PropertyID key) {
            Int64Values.Remove(key);
        }

        internal void RemoveValue(InstancePropertyID key) {
            InstanceValues.Remove(key);
        }

        internal void RemoveValue(StringPropertyID key) {
            StringValues.Remove(key);
        }

        internal void RemoveValue(DataPropertyID key) {
            DataValues.Remove(key);
        }
        #endregion Property Methods

        #region MessageDef converters
        private Vital AddOrCreateVital(VitalID key) {
            Vital vital = null;
            if (((int)key % 2) == 0)
                key -= 1;

            if (Vitals.TryGetValue(key, out Vital iVital)) {
                vital = (Vital)iVital;
            }
            else {
                vital = _manager.Resolve<Vital>(new Dictionary<object, object>() {
                    { typeof(VitalID), key },
                    { typeof(Weenie), this },
                    { typeof(CharacterState), _gameState.Character }
                });
                Vitals.Add(key, vital);
            }

            return vital;
        }

        internal void UpdateVital(VitalID key, SecondaryAttribute value) {
            if (value == null)
                return;
            Vital vital = AddOrCreateVital(key);
            vital.InitLevel = value.attribute.initLevel;
            vital.PointsRaised = value.attribute.levelFromCp;
            vital.Experience = value.attribute.cpSpent;
            vital.Current = (int)value.currentLevel;
        }

        internal void UpdateVitalPointsRaised(VitalID key, uint value) {
            Vital vital = AddOrCreateVital(key);
            vital.PointsRaised = value;
        }

        internal void UpdateVitalCurrent(VitalID vitalID, uint value) {
            Vital vital = AddOrCreateVital(vitalID);
            vital.Current = (int)value;
        }

        private Attribute AddOrCreateAttribute(AttributeID key) {
            Attribute attribute = null;
            if (Attributes.TryGetValue(key, out Interfaces.Attribute iAttribute)) {
                attribute = (Attribute)iAttribute;
            }
            else {
                attribute = _manager.Resolve<Attribute>(new Dictionary<object, object>() {
                    { typeof(AttributeID), key },
                    { typeof(Weenie), this },
                    { typeof(CharacterState), _gameState.Character }
                });
                Attributes.Add(key, attribute);
            }

            return attribute;
        }

        internal void UpdateAttribute(AttributeID key, UBCommon.DataTypes.Attribute value) {
            if (value == null)
                return;
            Attribute attribute = AddOrCreateAttribute(key);
            attribute.InitLevel = value.initLevel;
            attribute.PointsRaised = value.levelFromCp;
            attribute.Experience = value.cpSpent;
        }

        internal void UpdateAttributePointsRaised(AttributeID key, uint value) {
            Attribute attribute = AddOrCreateAttribute(key);

            attribute.PointsRaised = value;
        }

        private Skill AddOrCreateSkill(SkillID key) {
            Skill skill = null;
            if (Skills.TryGetValue(key, out Skill iSkill)) {
                skill = (Skill)iSkill;
            }
            else {
                skill = _manager.Resolve<Skill>(new Dictionary<object, object>() {
                    { typeof(SkillID), key },
                    { typeof(Weenie), this },
                    { typeof(CharacterState), _gameState.Character }
                });
                Skills.Add(key, skill);
            }

            return skill;
        }

        internal void UpdateSkillTraining(SkillID key, SkillState value) {
            Skill skill = AddOrCreateSkill(key);

            skill.Training = (SkillTrainingType)value;
        }

        internal void UpdateSkillPointsRaised(SkillID key, uint value) {
            Skill skill = AddOrCreateSkill(key);

            skill.PointsRaised = value;
        }

        internal void UpdateSkill(SkillID key, UBCommon.DataTypes.Skill value) {
            if (value == null)
                return;
            Skill skill = AddOrCreateSkill(key);

            skill.AdjustXP = value.adjustPP;
            skill.InitLevel = value.initLevel;
            skill.LastUsedTime = (float)value.lastUsedTime;
            skill.PointsRaised = value.levelFromPP;
            skill.ResistanceOfLastCheck = value.resistanceOfLastCheck;
            skill.Training = (SkillTrainingType)value.sac;
            skill.Type = key;
            skill.Experience = value.pp;
        }

        internal void UpdateObjDesc(ObjDesc objDesc) {
            if (objDesc == null)
                return;

            ObjectDescription.Version = objDesc.version;
            ObjectDescription.APChanges.Clear();
            ObjectDescription.APChanges.AddRange(objDesc.apChanges.Select(a => new Interfaces.AnimPartChange() {
                PartID = a.partID,
                PartIndex = a.partIndex
            }));
            ObjectDescription.ModelCount = objDesc.modelCount;
            ObjectDescription.Palette = objDesc.palette;
            ObjectDescription.PaletteCount = objDesc.paletteCount;
            ObjectDescription.Subpallettes.Clear();
            ObjectDescription.Subpallettes.AddRange(objDesc.subpalettes.Select(s => new Interfaces.Subpalette() {
                NumColors = s.numColors,
                Offset = s.offset,
                Palette = s.palette
            }));
            ObjectDescription.TextureCount = objDesc.textureCount;
            ObjectDescription.TMChanges.Clear();
            ObjectDescription.TMChanges.AddRange(objDesc.tmChanges.Select(t => new Interfaces.TextureMapChange() {
                NewTexID = t.newTexID,
                OldTexID = t.oldTexID,
                PartIndex = t.partIndex
            }));
        }

        internal void UpdatePhysicsDesc(PhysicsDesc physicsDesc) {
            if (physicsDesc == null)
                return;

            // todo: flags

            PhysicsDesc.Acceleration.X = physicsDesc.accelerationX;
            PhysicsDesc.Acceleration.Y = physicsDesc.accelerationY;
            PhysicsDesc.Acceleration.Z = physicsDesc.accelerationZ;
            PhysicsDesc.AnimationFrame = physicsDesc.animationFrame;
            PhysicsDesc.Autonomous = physicsDesc.autonomous;
            ((List<byte>)PhysicsDesc.Bytes).Clear();
            if (physicsDesc.bytes != null) {
                ((List<byte>)PhysicsDesc.Bytes).AddRange(physicsDesc.bytes);
            }
            /*
            _PhysicsDesc._Children.Clear();
            if (physicsDesc.children != null) {
                _PhysicsDesc._Children.AddRange(physicsDesc.children.Select(c => new PhysicsChild() {
                    ItemID = c.itemID,
                    LocationID = c.locationID
                }));
            }
            */
            if (physicsDesc.position != null) {
                UpdatePosition(PositionPropertyID.Location, physicsDesc.position);
            }
            PhysicsDesc.DefaultScript = physicsDesc.defaultScript;
            PhysicsDesc.DefaultScriptIntensity = physicsDesc.defaultScriptIntensity;
            PhysicsDesc.Elasticity = physicsDesc.elasticity;
            PhysicsDesc.Flags = (PhysicsDescriptionFlag)physicsDesc.flags;
            PhysicsDesc.Friction = physicsDesc.friction;
            PhysicsDesc.LocationID = physicsDesc.locationID;
            PhysicsDesc.MotionTableID = physicsDesc.motionTableID;
            PhysicsDesc.MovementByteCount = physicsDesc.movementByteCount;
            PhysicsDesc.NumChildren = physicsDesc.numChildren;
            PhysicsDesc.ObjectForcePositionSequence = physicsDesc.objectForcePositionSequence;
            PhysicsDesc.ObjectId = Id;
            PhysicsDesc.ObjectInstanceSequence = physicsDesc.objectInstanceSequence;
            PhysicsDesc.ObjectMovementSequence = physicsDesc.objectMovementSequence;
            PhysicsDesc.ObjectPositionSequence = physicsDesc.objectPositionSequence;
            PhysicsDesc.ObjectServerControlSequence = physicsDesc.objectServerControlSequence;
            PhysicsDesc.ObjectStateSequence = physicsDesc.objectStateSequence;
            PhysicsDesc.ObjectTeleportSequence = physicsDesc.objectTeleportSequence;
            PhysicsDesc.ObjectVectorSequence = physicsDesc.objectVectorSequence;
            PhysicsDesc.ObjectVisualDescSequence = physicsDesc.objectVisualDescSequence;
            PhysicsDesc.Omega.X = physicsDesc.omegaX;
            PhysicsDesc.Omega.Y = physicsDesc.omegaY;
            PhysicsDesc.Omega.Z = physicsDesc.omegaZ;
            PhysicsDesc.Parent = physicsDesc.parent;
            PhysicsDesc.PhysicsScriptTableID = physicsDesc.physicsScriptTableID;
            PhysicsDesc.Scale = physicsDesc.scale;
            PhysicsDesc.SetupTableID = physicsDesc.setupTableID;
            PhysicsDesc.SoundTableID = physicsDesc.soundTableID;
            PhysicsDesc.State = (PhysicsState)physicsDesc.state;
            PhysicsDesc.Translucency = physicsDesc.translucency;
            PhysicsDesc.Velocity.X = physicsDesc.velocityX;
            PhysicsDesc.Velocity.Y = physicsDesc.velocityY;
            PhysicsDesc.Velocity.Z = physicsDesc.velocityZ;

            if ((physicsDesc.flags & 0x00000020) != 0)
                AddOrUpdateValue(InstancePropertyID.Wielder, physicsDesc.parent);
        }

        internal void UpdateWeenieDesc(PublicWeenieDesc wdesc) {
            if (wdesc == null)
                return;

            AddOrUpdateValue(StringPropertyID.Name, wdesc.name);
            AddOrUpdateValue(DataPropertyID.Icon, wdesc.icon);
            AddOrUpdateValue(IntPropertyID.ItemType, (int)wdesc.type);
            ObjectDescriptionFlag = wdesc.bitfield;
            ClassId = wdesc.weenieClassID;
            SpellId = wdesc.spell;

            var flag1 = (WeenieHeaderFlag)wdesc.header;
            var flag2 = (WeenieHeaderFlag2)wdesc.header2;

            if ((flag1 & WeenieHeaderFlag.AmmoType) != 0)
                AddOrUpdateValue(IntPropertyID.AmmoType, (int)wdesc.ammunitionType);

            if ((flag1 & WeenieHeaderFlag.RadarBlipColor) != 0)
                AddOrUpdateValue(IntPropertyID.RadarBlipColor, wdesc.blipColor);

            if ((flag1 & WeenieHeaderFlag.CombatUse) != 0)
                AddOrUpdateValue(IntPropertyID.CombatUse, (int)wdesc.combatUse);

            if ((flag1 & WeenieHeaderFlag.ContainersCapacity) != 0)
                AddOrUpdateValue(IntPropertyID.ContainersCapacity, wdesc.containerCapacity);

            if ((flag1 & WeenieHeaderFlag.Container) != 0)
                AddOrUpdateValue(InstancePropertyID.Container, wdesc.containerID);

            if ((flag2 & WeenieHeaderFlag2.CooldownDuration) != 0)
                AddOrUpdateValue(FloatPropertyID.CooldownDuration, wdesc.cooldownDuration);

            if ((flag2 & WeenieHeaderFlag2.Cooldown) != 0)
                AddOrUpdateValue(IntPropertyID.SharedCooldown, (int)wdesc.cooldownID);

            if ((flag1 & WeenieHeaderFlag.HookType) != 0)
                AddOrUpdateValue(IntPropertyID.HookType, (int)wdesc.hookType);

            if ((flag1 & WeenieHeaderFlag.HookableOn) != 0)
                AddOrUpdateValue(IntPropertyID.HookItemType, (int)wdesc.hookItemTypes);

            if ((flag1 & WeenieHeaderFlag.IconOverlay) != 0)
                AddOrUpdateValue(DataPropertyID.IconOverlay, wdesc.iconOverlay);

            if ((flag2 & WeenieHeaderFlag2.IconUnderlay) != 0)
                AddOrUpdateValue(DataPropertyID.IconUnderlay, wdesc.iconUnderlay);

            if ((flag1 & WeenieHeaderFlag.ItemsCapacity) != 0)
                AddOrUpdateValue(IntPropertyID.ItemsCapacity, wdesc.itemsCapacity);

            if ((flag1 & WeenieHeaderFlag.CurrentlyWieldedLocation) != 0)
                AddOrUpdateValue(IntPropertyID.CurrentWieldedLocation, (int)wdesc.location);

            if ((flag1 & WeenieHeaderFlag.MaterialType) != 0)
                AddOrUpdateValue(IntPropertyID.MaterialType, (int)wdesc.material);

            if ((flag1 & WeenieHeaderFlag.MaxStackSize) != 0)
                AddOrUpdateValue(IntPropertyID.MaxStackSize, wdesc.maxStackSize);

            if ((flag1 & WeenieHeaderFlag.MaxUses) != 0)
                AddOrUpdateValue(IntPropertyID.MaxStructure, wdesc.maxStructure);

            if ((flag1 & WeenieHeaderFlag.Monarch) != 0)
                AddOrUpdateValue(InstancePropertyID.Monarch, wdesc.monarch);

            if ((flag1 & WeenieHeaderFlag.PluralName) != 0)
                AddOrUpdateValue(StringPropertyID.PluralName, wdesc.pluralName);

            if ((flag1 & WeenieHeaderFlag.Owner) != 0)
                AddOrUpdateValue(InstancePropertyID.Owner, wdesc.owner);

            if ((flag2 & WeenieHeaderFlag2.PetOwner) != 0)
                AddOrUpdateValue(InstancePropertyID.PetOwner, wdesc.petOwner);

            if ((flag1 & WeenieHeaderFlag.PhysicsScript) != 0)
                AddOrUpdateValue(DataPropertyID.PhysicsScript, wdesc.physicsScript);

            if ((flag1 & WeenieHeaderFlag.Coverage) != 0)
                AddOrUpdateValue(IntPropertyID.ClothingPriority, (int)wdesc.priority);

            if ((flag1 & WeenieHeaderFlag.RadarBehavior) != 0)
                AddOrUpdateValue(IntPropertyID.ShowableOnRadar, (int)wdesc.radarEnum);

            if ((flag1 & WeenieHeaderFlag.Spell) != 0)
                AddOrUpdateValue(DataPropertyID.Spell, wdesc.spell);

            if ((flag1 & WeenieHeaderFlag.StackSize) != 0)
                AddOrUpdateValue(IntPropertyID.StackSize, wdesc.stackSize);

            if ((flag1 & WeenieHeaderFlag.Uses) != 0)
                AddOrUpdateValue(IntPropertyID.Structure, wdesc.structure);

            if ((flag1 & WeenieHeaderFlag.TargetType) != 0)
                AddOrUpdateValue(IntPropertyID.TargetType, (int)wdesc.targetType);

            if ((flag1 & WeenieHeaderFlag.Usable) != 0)
                AddOrUpdateValue(IntPropertyID.ItemUseable, (int)wdesc.useability);

            if ((flag1 & WeenieHeaderFlag.UseRadius) != 0)
                AddOrUpdateValue(FloatPropertyID.UseRadius, wdesc.useRadius);

            if ((flag1 & WeenieHeaderFlag.ValidEquipLocations) != 0)
                AddOrUpdateValue(IntPropertyID.ValidLocations, (int)wdesc.validLocations);

            if ((flag1 & WeenieHeaderFlag.Value) != 0)
                AddOrUpdateValue(IntPropertyID.Value, (int)wdesc.value);

            if ((flag1 & WeenieHeaderFlag.Wielder) != 0)
                AddOrUpdateValue(InstancePropertyID.Wielder, wdesc.wielderID);

            if ((flag1 & WeenieHeaderFlag.Workmanship) != 0)
                AddOrUpdateValue(IntPropertyID.ItemWorkmanship, (int)wdesc.workmanship);

            if ((flag1 & WeenieHeaderFlag.Burden) != 0)
                Burden = wdesc.burden;

            if ((flag1 & WeenieHeaderFlag.UiEffects) != 0)
                AddOrUpdateValue(DataPropertyID.IconOverlaySecondary, (uint)wdesc.effects);


            /*
            if (wdesc.restrictions != null) {
                _WeenieDesc._Restrictions.Bitmask = wdesc.restrictions.bitmask;
                _WeenieDesc._Restrictions.MonarchID = wdesc.restrictions.monarchID;
                _WeenieDesc._Restrictions._Table.Clear();
                foreach (var entry in wdesc.restrictions.table.table) {
                    _WeenieDesc._Restrictions._Table.Add(entry.Key, entry.Value);
                }
                _WeenieDesc._Restrictions.Version = wdesc.restrictions.version;
            }
            */
        }

        internal void UpdateStatsTable(PackableHashTable<InstancePropertyID, uint> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        internal void UpdateStatsTable(PackableHashTable<PositionPropertyID, UBCommon.DataTypes.Position> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                UpdatePosition(kv.Key, kv.Value);
            }
        }

        internal void UpdateStatsTable(PackableHashTable<BoolPropertyID, bool> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        internal void UpdateStatsTable(PackableHashTable<FloatPropertyID, double> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, (float)kv.Value);
            }
        }

        internal void UpdateStatsTable(PackableHashTable<IntPropertyID, int> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        internal void UpdateStatsTable(PackableHashTable<Int64PropertyID, long> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        internal void UpdateStatsTable(PackableHashTable<StringPropertyID, string> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        internal void UpdateStatsTable(PackableHashTable<DataPropertyID, uint> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        internal void UpdatePosition(PositionPropertyID key, MovementData movementData) {
            Stance = movementData.stance;

            switch (key) {
                case PositionPropertyID.Location:
                    ServerPosition.Landcell = movementData.origin.landcell;
                    ServerPosition.Frame.Origin.X = movementData.origin.origin.x;
                    ServerPosition.Frame.Origin.Y = movementData.origin.origin.y;
                    ServerPosition.Frame.Origin.Z = movementData.origin.origin.z;

                    OnPositionChanged?.Invoke(this, new ServerPositionChangedEventArgs(this, ServerPosition));
                    break;
                default:
                    _log.Log($"Attempted to update unknown location: {key}");
                    break;
            }
        }

        internal void UpdatePosition(PositionPropertyID key, PositionPack position) {
            switch (key) {
                case PositionPropertyID.Location:
                    ServerPosition.Landcell = position.origin.landcell;
                    ServerPosition.Frame.Origin.X = position.origin.origin.x;
                    ServerPosition.Frame.Origin.Y = position.origin.origin.y;
                    ServerPosition.Frame.Origin.Z = position.origin.origin.z;
                    ServerPosition.Frame.Orientation.X = position.xQuat;
                    ServerPosition.Frame.Orientation.Y = position.yQuat;
                    ServerPosition.Frame.Orientation.Z = position.zQuat;
                    ServerPosition.Frame.Orientation.W = position.wQuat;

                    //_log.Log($"0x{Id:X8} {Name}: Update position 2: {key} to {Position}");

                    OnPositionChanged?.Invoke(this, new ServerPositionChangedEventArgs(this, ServerPosition));
                    break;
                default:
                    _log.Log($"Attempted to update unknown location: {key}");
                    break;
            }
        }

        internal void UpdatePosition(PositionPropertyID key, UBCommon.DataTypes.Position position) {
            switch (key) {
                case PositionPropertyID.Location:
                    ServerPosition.Landcell = position.landcell;
                    ServerPosition.Frame.Origin.X = position.frame.origin.x;
                    ServerPosition.Frame.Origin.Y = position.frame.origin.y;
                    ServerPosition.Frame.Origin.Z = position.frame.origin.z;
                    ServerPosition.Frame.Orientation.X = position.frame.orientation.x;
                    ServerPosition.Frame.Orientation.Y = position.frame.orientation.y;
                    ServerPosition.Frame.Orientation.Z = position.frame.orientation.z;
                    ServerPosition.Frame.Orientation.W = position.frame.orientation.w;
                    //_log.Log($"0x{Id:X8} {Name}: Update position 3: {key} to {Position}");

                    OnPositionChanged?.Invoke(this, new ServerPositionChangedEventArgs(this, ServerPosition));
                    break;
                default:
                    _log.Log($"Attempted to update unknown location: {key}");
                    break;
            }
        }

        internal void UpdateSpells(PSmartArray<LayeredSpellID> spellBook) {
            if (spellBook == null || spellBook.items == null)
                return;

            SpellIds.Clear();
            EnchantmentIds.Clear();

            foreach (var spellId in spellBook.items) {
                if (spellId.layer == 0x8000) {
                    EnchantmentIds.Add(spellId);
                }
                else {
                    SpellIds.Add(spellId);
                }
            }
        }
        #endregion // MessageDef converters
    }
}