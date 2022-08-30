using System;
using System.Collections.Generic;
using System.Linq;
using UBScript.Enums;
using UBScript.Interfaces;
using UBCommon.Enums;
using UBCommon.DataTypes;
using UBLoader.Lib.ScriptInterface;
using Skill = UBScript.Interfaces.Skill;
using Attribute = UBScript.Interfaces.Attribute;
using UBScript.EventArgs;

namespace UBScript.Lib {
    public class Weenie {
        private static uint __i = 0;

        /// <summary>
        /// Fired when this weenie's position is updated by the server
        /// </summary>
        public event EventHandler<PositionChangedEventArgs> OnPositionChanged;

        public uint IntId { get; } = ++__i;

        public uint Id { get; set; }

        public string Name => Value(StringPropertyID.Name);

        public ObjectDesc _ObjectDesc { get; } = new ObjectDesc();
        public IObjectDesc ObjectDesc => _ObjectDesc;

        public PhysicsDescription _PhysicsDesc { get; } = new PhysicsDescription();

        public WeenieDescription _WeenieDesc { get; } = new WeenieDescription();

        public Dictionary<IntPropertyID, int> IntValues { get; } = new Dictionary<IntPropertyID, int>();
        public Dictionary<Int64PropertyID, long> Int64Values { get; } = new Dictionary<Int64PropertyID, long>();
        public Dictionary<StringPropertyID, string> StringValues { get; } = new Dictionary<StringPropertyID, string>();
        public Dictionary<BoolPropertyID, bool> BoolValues { get; } = new Dictionary<BoolPropertyID, bool>();
        public Dictionary<FloatPropertyID, float> FloatValues { get; } = new Dictionary<FloatPropertyID, float>();
        public Dictionary<InstancePropertyID, uint> InstanceValues { get; } = new Dictionary<InstancePropertyID, uint>();
        public Dictionary<DataPropertyID, uint> DataValues { get; } = new Dictionary<DataPropertyID, uint>();

        public Dictionary<SkillID, Skill> Skills { get; } = new Dictionary<SkillID, Skill>();

        public Dictionary<AttributeID, Interfaces.Attribute> Attributes { get; } = new Dictionary<AttributeID, Interfaces.Attribute>();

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
        public ObjectDescriptionFlag ObjectDescription { get; internal set; }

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

        public bool HasAppraisalData { get; internal set; }

        public DateTime LastAppraisalResponse { get; internal set; } = DateTime.MinValue;

        private static readonly InstancePropertyID[] _parentInstanceIds = {
            InstancePropertyID.Container,
            InstancePropertyID.Wielder
        };
        private ILogger _log;
        private ScriptManager _manager;
        private GameState _gameState;

        public Position Position { get; } = new Position();

        public Weenie(ILogger logger, ScriptManager manager, GameState gameState) {
            _log = logger;
            _manager = manager;
            _gameState = gameState;
        }

        #region Public API

        public Weenie GetFinalParent() {
            var finalParent = this;

            while (true) {
                var foundInstance = false;
                foreach (var instancePropertyID in _parentInstanceIds) {
                    var instanceId = finalParent.Value(instancePropertyID);
                    if (instanceId != 0) {
                        if (_gameState.WorldState.Weenies.TryGetValue(instanceId, out Weenie instance)) {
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
        public float DistanceTo(uint otherId) {
            var other = _manager.GameState.WorldState.GetWeenie(otherId);

            if (other == null)
                return -1f;

            return DistanceTo(other);
        }

        /// <summary>
        /// Get the 3d distance from one weenie to another weenie
        /// </summary>
        /// <param name="other">The weenie to get the distance to from this one</param>
        /// <returns>The distance</returns>
        public float DistanceTo(Weenie other) {
            return Position.DistanceTo2D(other.Position);
        }

        #endregion // Public API

        #region Property Methods
        public bool HasValue(IntPropertyID key) {
            return IntValues.ContainsKey(key);
        }

        public bool HasValue(Int64PropertyID key) {
            return Int64Values.ContainsKey(key);
        }

        public bool HasValue(StringPropertyID key) {
            return StringValues.ContainsKey(key);
        }

        public bool HasValue(BoolPropertyID key) {
            return BoolValues.ContainsKey(key);
        }

        public bool HasValue(FloatPropertyID key) {
            return FloatValues.ContainsKey(key);
        }

        public bool HasValue(InstancePropertyID key) {
            return InstanceValues.ContainsKey(key);
        }

        public bool HasValue(DataPropertyID key) {
            return DataValues.ContainsKey(key);
        }

        public int Value(IntPropertyID key, int @default = 0) {
            if (IntValues.TryGetValue(key, out int value)) {
                return value;
            }

            return @default;
        }

        public long Value(Int64PropertyID key, long @default = 0) {
            if (Int64Values.TryGetValue(key, out long value)) {
                return value;
            }

            return @default;
        }

        public string Value(StringPropertyID key, string @default = "") {
            if (StringValues.TryGetValue(key, out string value)) {
                return value;
            }

            return @default;
        }

        public bool Value(BoolPropertyID key, bool @default = false) {
            if (BoolValues.TryGetValue(key, out bool value)) {
                return value;
            }

            return @default;
        }

        public float Value(FloatPropertyID key, float @default = 0f) {
            if (FloatValues.TryGetValue(key, out float value)) {
                return value;
            }

            return @default;
        }

        public uint Value(InstancePropertyID key, uint @default = 0) {
            if (InstanceValues.TryGetValue(key, out uint value)) {
                return value;
            }

            return @default;
        }

        public uint Value(DataPropertyID key, uint @default = 0) {
            if (DataValues.TryGetValue(key, out uint value)) {
                return value;
            }

            return @default;
        }

        public void AddOrUpdateValue(IntPropertyID key, int value) {
            if (IntValues.ContainsKey(key)) {
                IntValues[key] = value;
            }
            else {
                IntValues.Add(key, value);
            }
        }

        public void AddOrUpdateValue(Int64PropertyID key, long value) {
            if (Int64Values.ContainsKey(key)) {
                Int64Values[key] = value;
            }
            else {
                Int64Values.Add(key, value);
            }
        }

        public void AddOrUpdateValue(FloatPropertyID key, float value) {
            if (FloatValues.ContainsKey(key)) {
                FloatValues[key] = value;
            }
            else {
                FloatValues.Add(key, value);
            }
        }

        public void AddOrUpdateValue(StringPropertyID key, string value) {
            if (StringValues.ContainsKey(key)) {
                StringValues[key] = value;
            }
            else {
                StringValues.Add(key, value);
            }
        }

        public void AddOrUpdateValue(BoolPropertyID key, bool value) {
            if (BoolValues.ContainsKey(key)) {
                BoolValues[key] = value;
            }
            else {
                BoolValues.Add(key, value);
            }
        }

        public void AddOrUpdateValue(InstancePropertyID key, uint value) {
            if (InstanceValues.TryGetValue(key, out uint oldValue) && oldValue == value) {
                return;
            }

            //_log.Log($"Setting 0x{Id:X8} {Name} {key} to 0x{value:X8} (was: 0x{Value(key):X8})");

            // not sure we should be doing this here... this should probably be in WorldState?
            switch (key) {
                case InstancePropertyID.Container:
                    // check for old container
                    if (InstanceValues.TryGetValue(key, out uint oldContainerId)) {
                        // try and remove this from old container
                        if(_gameState.WorldState.Weenies.TryGetValue(oldContainerId, out Weenie oldContainer)) {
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
                    if (value != 0 && _gameState.WorldState.Weenies.TryGetValue(value, out Weenie newContainer)) {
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
                        if(_gameState.WorldState.Weenies.TryGetValue(oldWielderId, out Weenie oldWielder)) {
                            oldWielder.EquipmentIds.Remove(Id);
                        }
                    }
                    // check for new wielder
                    if (value != 0 && _gameState.WorldState.Weenies.TryGetValue(value, out Weenie newWielder)) {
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

        public void AddOrUpdateValue(DataPropertyID key, uint value) {
            if (DataValues.ContainsKey(key)) {
                DataValues[key] = value;
            }
            else {
                DataValues.Add(key, value);
            }
        }

        public void RemoveValue(BoolPropertyID key) {
            BoolValues.Remove(key);
        }

        public void RemoveValue(FloatPropertyID key) {
            FloatValues.Remove(key);
        }

        public void RemoveValue(IntPropertyID key) {
            IntValues.Remove(key);
        }

        public void RemoveValue(Int64PropertyID key) {
            Int64Values.Remove(key);
        }

        public void RemoveValue(InstancePropertyID key) {
            InstanceValues.Remove(key);
        }

        public void RemoveValue(StringPropertyID key) {
            StringValues.Remove(key);
        }

        public void RemoveValue(DataPropertyID key) {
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
                    { typeof(CharacterState), _gameState.CharacterState }
                });
                Vitals.Add(key, vital);
            }

            return vital;
        }

        public void UpdateVital(VitalID key, SecondaryAttribute value) {
            if (value == null)
                return;
            Vital vital = AddOrCreateVital(key);
            vital.InitLevel = value.attribute.initLevel;
            vital.PointsRaised = value.attribute.levelFromCp;
            vital.XP = value.attribute.cpSpent;
            vital.Current = (int)value.currentLevel;
        }

        public void UpdateVitalPointsRaised(VitalID key, uint value) {
            Vital vital = AddOrCreateVital(key);
            vital.PointsRaised = value;
        }

        public void UpdateVitalCurrent(VitalID vitalID, uint value) {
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
                    { typeof(CharacterState), _gameState.CharacterState }
                });
                Attributes.Add(key, attribute);
            }

            return attribute;
        }

        public void UpdateAttribute(AttributeID key, UBCommon.DataTypes.Attribute value) {
            if (value == null)
                return;
            Attribute attribute = AddOrCreateAttribute(key);
            attribute.InitLevel = value.initLevel;
            attribute.PointsRaised = value.levelFromCp;
            attribute.XP = value.cpSpent;
        }

        public void UpdateAttributePointsRaised(AttributeID key, uint value) {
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
                    { typeof(CharacterState), _gameState.CharacterState }
                });
                Skills.Add(key, skill);
            }

            return skill;
        }

        public void UpdateSkillTraining(SkillID key, SkillState value) {
            Skill skill = AddOrCreateSkill(key);

            skill.Training = (SkillTrainingType)value;
        }

        public void UpdateSkillPointsRaised(SkillID key, uint value) {
            Skill skill = AddOrCreateSkill(key);

            skill.PointsRaised = value;
        }

        public void UpdateSkill(SkillID key, UBCommon.DataTypes.Skill value) {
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
            skill.XP = value.pp;
        }

        public void UpdateObjDesc(ObjDesc objDesc) {
            if (objDesc == null)
                return;
            _ObjectDesc._APChanges.Clear();
            _ObjectDesc._APChanges.AddRange(objDesc.apChanges.Select(a => new AnimPartChange() {
                //PartID = a.partID,
                //PartIndex = a.partIndex
            }));
            _ObjectDesc.ModelCount = objDesc.modelCount;
            _ObjectDesc.Palette = objDesc.palette;
            _ObjectDesc.PaletteCount = objDesc.paletteCount;
            _ObjectDesc._Subpallettes.Clear();
            _ObjectDesc._Subpallettes.AddRange(objDesc.subpalettes.Select(s => new Subpalette() {
                //NumColors = s.numColors,
                //Offset = s.offset,
                //Palette = s.palette
            }));
            _ObjectDesc.TextureCount = objDesc.textureCount;
            _ObjectDesc._TMChanges.Clear();
            _ObjectDesc._TMChanges.AddRange(objDesc.tmChanges.Select(t => new TextureMapChange() {
                //NewTexID = t.newTexID,
                //OldTexID = t.oldTexID,
                //PartIndex = t.partIndex
            }));
            _ObjectDesc.Version = objDesc.version;
        }

        public void UpdatePhysicsDesc(PhysicsDesc physicsDesc) {
            if (physicsDesc == null)
                return;

            // todo: flags

            //_PhysicsDesc._Acceleration.X = physicsDesc.accelerationX;
            //_PhysicsDesc._Acceleration.Y = physicsDesc.accelerationY;
            //_PhysicsDesc._Acceleration.Z = physicsDesc.accelerationZ;
            _PhysicsDesc.AnimationFrame = physicsDesc.animationFrame;
            _PhysicsDesc.Autonomous = physicsDesc.autonomous;
            ((List<byte>)_PhysicsDesc.Bytes).Clear();
            if (physicsDesc.bytes != null) {
                ((List<byte>)_PhysicsDesc.Bytes).AddRange(physicsDesc.bytes);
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
            _PhysicsDesc.DefaultScript = physicsDesc.defaultScript;
            _PhysicsDesc.DefaultScriptIntensity = physicsDesc.defaultScriptIntensity;
            _PhysicsDesc.Elasticity = physicsDesc.elasticity;
            _PhysicsDesc.Flags = (PhysicsDescriptionFlag)physicsDesc.flags;
            _PhysicsDesc.Friction = physicsDesc.friction;
            _PhysicsDesc.LocationID = physicsDesc.locationID;
            _PhysicsDesc.MotionTableID = physicsDesc.motionTableID;
            _PhysicsDesc.MovementByteCount = physicsDesc.movementByteCount;
            _PhysicsDesc.NumChildren = physicsDesc.numChildren;
            _PhysicsDesc.ObjectForcePositionSequence = physicsDesc.objectForcePositionSequence;
            _PhysicsDesc.ObjectId = Id;
            _PhysicsDesc.ObjectInstanceSequence = physicsDesc.objectInstanceSequence;
            _PhysicsDesc.ObjectMovementSequence = physicsDesc.objectMovementSequence;
            _PhysicsDesc.ObjectPositionSequence = physicsDesc.objectPositionSequence;
            _PhysicsDesc.ObjectServerControlSequence = physicsDesc.objectServerControlSequence;
            _PhysicsDesc.ObjectStateSequence = physicsDesc.objectStateSequence;
            _PhysicsDesc.ObjectTeleportSequence = physicsDesc.objectTeleportSequence;
            _PhysicsDesc.ObjectVectorSequence = physicsDesc.objectVectorSequence;
            _PhysicsDesc.ObjectVisualDescSequence = physicsDesc.objectVisualDescSequence;
            //_PhysicsDesc._Omega.X = physicsDesc.omegaX;
           //_PhysicsDesc._Omega.Y = physicsDesc.omegaY;
            //_PhysicsDesc._Omega.Z = physicsDesc.omegaZ;
            _PhysicsDesc.Parent = physicsDesc.parent;
            _PhysicsDesc.PhysicsScriptTableID = physicsDesc.physicsScriptTableID;
            _PhysicsDesc.Scale = physicsDesc.scale;
            _PhysicsDesc.SetupTableID = physicsDesc.setupTableID;
            _PhysicsDesc.SoundTableID = physicsDesc.soundTableID;
            _PhysicsDesc.State = (PhysicsState)physicsDesc.state;
            _PhysicsDesc.Translucency = physicsDesc.translucency;
            //_PhysicsDesc._Velocity.X = physicsDesc.velocityX;
            //_PhysicsDesc._Velocity.Y = physicsDesc.velocityY;
            //_PhysicsDesc._Velocity.Z = physicsDesc.velocityZ;

            if ((physicsDesc.flags & 0x00000020) != 0)
                AddOrUpdateValue(InstancePropertyID.Wielder, physicsDesc.parent);
        }

        public void UpdateWeenieDesc(PublicWeenieDesc wdesc) {
            if (wdesc == null)
                return;

            AddOrUpdateValue(StringPropertyID.Name, wdesc.name);
            AddOrUpdateValue(DataPropertyID.Icon, wdesc.icon);
            AddOrUpdateValue(IntPropertyID.ItemType, (int)wdesc.type);
            ObjectDescription = wdesc.bitfield;
            ClassId = wdesc.weenieClassID;
            SpellId = wdesc.spell;

            _WeenieDesc.Header = wdesc.header;
            _WeenieDesc.Header2 = wdesc.header2;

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

        public void UpdateStatsTable(PackableHashTable<InstancePropertyID, uint> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        public void UpdateStatsTable(PackableHashTable<PositionPropertyID, UBCommon.DataTypes.Position> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                UpdatePosition(kv.Key, kv.Value);
            }
        }

        public void UpdateStatsTable(PackableHashTable<BoolPropertyID, bool> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        public void UpdateStatsTable(PackableHashTable<FloatPropertyID, double> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, (float)kv.Value);
            }
        }

        public void UpdateStatsTable(PackableHashTable<IntPropertyID, int> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        public void UpdateStatsTable(PackableHashTable<Int64PropertyID, long> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        public void UpdateStatsTable(PackableHashTable<StringPropertyID, string> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        public void UpdateStatsTable(PackableHashTable<DataPropertyID, uint> didStatsTable) {
            if (didStatsTable == null || didStatsTable.table == null)
                return;
            foreach (var kv in didStatsTable.table) {
                AddOrUpdateValue(kv.Key, kv.Value);
            }
        }

        internal void UpdatePosition(PositionPropertyID key, MovementData movementData) {
            switch (key) {
                case PositionPropertyID.Location:
                    Position.Landcell = movementData.origin.landcell;
                    Position.Frame.Origin.X = movementData.origin.origin.x;
                    Position.Frame.Origin.Y = movementData.origin.origin.y;
                    Position.Frame.Origin.Z = movementData.origin.origin.z;

                    //_log.Log($"0x{Id:X8} {Name}: Update position 1: {key} to {Position}");

                    OnPositionChanged?.Invoke(this, new PositionChangedEventArgs(this, Position));
                    break;
                default:
                    _log.Log($"Attempted to update unknown location: {key}");
                    break;
            }
        }

        internal void UpdatePosition(PositionPropertyID key, PositionPack position) {
            switch (key) {
                case PositionPropertyID.Location:
                    Position.Landcell = position.origin.landcell;
                    Position.Frame.Origin.X = position.origin.origin.x;
                    Position.Frame.Origin.Y = position.origin.origin.y;
                    Position.Frame.Origin.Z = position.origin.origin.z;
                    Position.Frame.Orientation.X = position.xQuat;
                    Position.Frame.Orientation.Y = position.yQuat;
                    Position.Frame.Orientation.Z = position.zQuat;
                    Position.Frame.Orientation.W = position.wQuat;

                    //_log.Log($"0x{Id:X8} {Name}: Update position 2: {key} to {Position}");

                    OnPositionChanged?.Invoke(this, new PositionChangedEventArgs(this, Position));
                    break;
                default:
                    _log.Log($"Attempted to update unknown location: {key}");
                    break;
            }
        }

        internal void UpdatePosition(PositionPropertyID key, UBCommon.DataTypes.Position position) {
            switch (key) {
                case PositionPropertyID.Location:
                    Position.Landcell = position.landcell;
                    Position.Frame.Origin.X = position.frame.origin.x;
                    Position.Frame.Origin.Y = position.frame.origin.y;
                    Position.Frame.Origin.Z = position.frame.origin.z;
                    Position.Frame.Orientation.X = position.frame.orientation.x;
                    Position.Frame.Orientation.Y = position.frame.orientation.y;
                    Position.Frame.Orientation.Z = position.frame.orientation.z;
                    Position.Frame.Orientation.W = position.frame.orientation.w;
                    //_log.Log($"0x{Id:X8} {Name}: Update position 3: {key} to {Position}");

                    OnPositionChanged?.Invoke(this, new PositionChangedEventArgs(this, Position));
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