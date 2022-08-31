using System.IO;
using System.Collections.Generic;
using UBCommon.Enums;
using UBCommon.Lib;

namespace UBCommon.DataTypes {
    public interface IACDataType {
        /// <summary>
        /// Populates this data type instance from a BinaryReader buffer
        /// </summary>
        /// <param name="buffer">BinaryReader instance to read from</param>
        void ReadFromBuffer(BinaryReader buffer);
    }

    public interface IACMessageType : IACDataType {

    }

    /// <summary>
    /// Full spell ID combining the spell id with the spell layer.
    /// </summary>
    public class LayeredSpellID : IACDataType {
        /// <summary>
        /// ID of the spell
        /// </summary>
        public ushort id;

        /// <summary>
        /// Layer of the spell, seperating multiple instances of the same spell
        /// </summary>
        public ushort layer;

        public uint fullId => ((uint)layer << 16) + id;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            id = BinaryHelpers.ReadUInt16(buffer);
            layer = BinaryHelpers.ReadUInt16(buffer);
        }

        public override bool Equals(object obj) {
            return (obj is LayeredSpellID layered && layered.fullId == fullId);
        }

        public override int GetHashCode() {
            return (fullId).GetHashCode();
        }
    }

    /// <summary>
    /// TODO
    /// </summary>
    public class Vector3 : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public float x;

        /// <summary>
        /// TODO
        /// </summary>
        public float y;

        /// <summary>
        /// TODO
        /// </summary>
        public float z;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            x = BinaryHelpers.ReadSingle(buffer);
            y = BinaryHelpers.ReadSingle(buffer);
            z = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class Quaternion : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public float w;

        /// <summary>
        /// TODO
        /// </summary>
        public float x;

        /// <summary>
        /// TODO
        /// </summary>
        public float y;

        /// <summary>
        /// TODO
        /// </summary>
        public float z;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            w = BinaryHelpers.ReadSingle(buffer);
            x = BinaryHelpers.ReadSingle(buffer);
            y = BinaryHelpers.ReadSingle(buffer);
            z = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Landcell location, without orientation
    /// </summary>
    public class Origin : IACDataType {
        /// <summary>
        /// the landcell in which the object is located
        /// </summary>
        public uint landcell;

        /// <summary>
        /// the location in the landcell for the object
        /// </summary>
        public Vector3 origin;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            landcell = BinaryHelpers.ReadUInt32(buffer);
            origin = new Vector3();
            origin.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Landcell location, including orientation
    /// </summary>
    public class Position : IACDataType {
        /// <summary>
        /// the landcell in which the object is located
        /// </summary>
        public uint landcell;

        /// <summary>
        /// the location and orientation in the landcell
        /// </summary>
        public Frame frame;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            landcell = BinaryHelpers.ReadUInt32(buffer);
            frame = new Frame();
            frame.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// A the location and orientation of an object within a landcell
    /// </summary>
    public class Frame : IACDataType {
        /// <summary>
        /// the location in a landcell in which the object is located
        /// </summary>
        public Vector3 origin;

        /// <summary>
        /// a quaternion describing the object&#39;s orientation
        /// </summary>
        public Quaternion orientation;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            origin = new Vector3();
            origin.ReadFromBuffer(buffer);
            orientation = new Quaternion();
            orientation.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Character properties.
    /// </summary>
    public class ACBaseQualities : IACDataType {
        /// <summary>
        /// determines which property types appear in the message
        /// </summary>
        public uint flags;

        /// <summary>
        /// Expect it always should be 0xA
        /// </summary>
        public ObjectType weenieType;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<IntPropertyID, int> intStatsTable;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<Int64PropertyID, long> int64StatsTable;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<BoolPropertyID, bool> boolStatsTable;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<FloatPropertyID, double> floatStatsTable;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<StringPropertyID, string> strStatsTable;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<DataPropertyID, uint> didStatsTable;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<InstancePropertyID, uint> iidStatsTable;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<PositionPropertyID, Position> posStatsTable;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            flags = BinaryHelpers.ReadUInt32(buffer);
            weenieType = (ObjectType)BinaryHelpers.ReadUInt32(buffer);
            if (((uint)flags & 0x00000001) != 0) {
                intStatsTable = new PackableHashTable<IntPropertyID, int>();
                intStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000080) != 0) {
                int64StatsTable = new PackableHashTable<Int64PropertyID, long>();
                int64StatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000002) != 0) {
                boolStatsTable = new PackableHashTable<BoolPropertyID, bool>();
                boolStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000004) != 0) {
                floatStatsTable = new PackableHashTable<FloatPropertyID, double>();
                floatStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000010) != 0) {
                strStatsTable = new PackableHashTable<StringPropertyID, string>();
                strStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000040) != 0) {
                didStatsTable = new PackableHashTable<DataPropertyID, uint>();
                didStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000008) != 0) {
                iidStatsTable = new PackableHashTable<InstancePropertyID, uint>();
                iidStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000020) != 0) {
                posStatsTable = new PackableHashTable<PositionPropertyID, Position>();
                posStatsTable.ReadFromBuffer(buffer);
            }
        }

    }

    /// <summary>
    /// The ACQualities structure contains character property lists.
    /// </summary>
    public class ACQualities : IACDataType {
        /// <summary>
        /// Contains basic data types (int, float bool, etc.)
        /// </summary>
        public ACBaseQualities baseQualities;

        /// <summary>
        /// determines which property vector types appear in the message
        /// </summary>
        public uint flags;

        /// <summary>
        /// seems to indicate this object has health attribute
        /// </summary>
        public bool hasHealth;

        /// <summary>
        /// The character attributes
        /// </summary>
        public AttributeCache attribCache;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<SkillID, Skill> skillTable;

        /// <summary>
        /// TODO
        /// </summary>
        public Body body;

        /// <summary>
        /// Spells in the characters spellbook
        /// </summary>
        public SpellBook spellBook;

        /// <summary>
        /// The enchantments active on the character
        /// </summary>
        public EnchantmentRegistry enchantmentRegistry;

        /// <summary>
        /// Some kind of event filter
        /// </summary>
        public EventFilter eventFilter;

        /// <summary>
        /// TODO
        /// </summary>
        public EmoteTable emoteTable;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<CreationProfile> creationProfile;

        /// <summary>
        /// TODO
        /// </summary>
        public PageDataList pageDataList;

        /// <summary>
        /// TODO
        /// </summary>
        public GeneratorTable generatorTable;

        /// <summary>
        /// TODO
        /// </summary>
        public GeneratorRegistry generatorRegistry;

        /// <summary>
        /// TODO
        /// </summary>
        public GeneratorQueue generatorQueue;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            baseQualities = new ACBaseQualities();
            baseQualities.ReadFromBuffer(buffer);
            flags = BinaryHelpers.ReadUInt32(buffer);
            hasHealth = BinaryHelpers.ReadBool(buffer);
            if (((uint)flags & 0x00000001) != 0) {
                attribCache = new AttributeCache();
                attribCache.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000002) != 0) {
                skillTable = new PackableHashTable<SkillID, Skill>();
                skillTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000004) != 0) {
                body = new Body();
                body.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000100) != 0) {
                spellBook = new SpellBook();
                spellBook.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000200) != 0) {
                enchantmentRegistry = new EnchantmentRegistry();
                enchantmentRegistry.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000008) != 0) {
                eventFilter = new EventFilter();
                eventFilter.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000010) != 0) {
                emoteTable = new EmoteTable();
                emoteTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000020) != 0) {
                creationProfile = new PackableList<CreationProfile>();
                creationProfile.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000040) != 0) {
                pageDataList = new PageDataList();
                pageDataList.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000080) != 0) {
                generatorTable = new GeneratorTable();
                generatorTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000400) != 0) {
                generatorRegistry = new GeneratorRegistry();
                generatorRegistry.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000800) != 0) {
                generatorQueue = new GeneratorQueue();
                generatorQueue.ReadFromBuffer(buffer);
            }
        }

    }

    /// <summary>
    /// The AttributeCache structure contains information about a character attributes.
    /// </summary>
    public class AttributeCache : IACDataType {
        /// <summary>
        /// The attributes included in the character description - this is always 0x1FF
        /// </summary>
        public uint attributeFlags;

        /// <summary>
        /// strength attribute information
        /// </summary>
        public Attribute strength;

        /// <summary>
        /// endurance attribute information
        /// </summary>
        public Attribute endurance;

        /// <summary>
        /// quickness attribute information
        /// </summary>
        public Attribute quickness;

        /// <summary>
        /// coordination attribute information
        /// </summary>
        public Attribute coordination;

        /// <summary>
        /// focus attribute information
        /// </summary>
        public Attribute focus;

        /// <summary>
        /// self attribute information
        /// </summary>
        public Attribute self;

        /// <summary>
        /// health vital information
        /// </summary>
        public SecondaryAttribute health;

        /// <summary>
        /// stamina vital information
        /// </summary>
        public SecondaryAttribute stamina;

        /// <summary>
        /// mana vital information
        /// </summary>
        public SecondaryAttribute mana;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            attributeFlags = BinaryHelpers.ReadUInt32(buffer);
            if (((uint)attributeFlags & 0x00000001) != 0) {
                strength = new Attribute();
                strength.ReadFromBuffer(buffer);
            }
            if (((uint)attributeFlags & 0x00000002) != 0) {
                endurance = new Attribute();
                endurance.ReadFromBuffer(buffer);
            }
            if (((uint)attributeFlags & 0x00000004) != 0) {
                quickness = new Attribute();
                quickness.ReadFromBuffer(buffer);
            }
            if (((uint)attributeFlags & 0x00000008) != 0) {
                coordination = new Attribute();
                coordination.ReadFromBuffer(buffer);
            }
            if (((uint)attributeFlags & 0x00000010) != 0) {
                focus = new Attribute();
                focus.ReadFromBuffer(buffer);
            }
            if (((uint)attributeFlags & 0x00000020) != 0) {
                self = new Attribute();
                self.ReadFromBuffer(buffer);
            }
            if (((uint)attributeFlags & 0x00000040) != 0) {
                health = new SecondaryAttribute();
                health.ReadFromBuffer(buffer);
            }
            if (((uint)attributeFlags & 0x00000080) != 0) {
                stamina = new SecondaryAttribute();
                stamina.ReadFromBuffer(buffer);
            }
            if (((uint)attributeFlags & 0x00000100) != 0) {
                mana = new SecondaryAttribute();
                mana.ReadFromBuffer(buffer);
            }
        }

    }

    /// <summary>
    /// The Attribute structure contains information about a character attribute.
    /// </summary>
    public class Attribute : IACDataType {
        /// <summary>
        /// points raised
        /// </summary>
        public uint levelFromCp;

        /// <summary>
        /// innate points
        /// </summary>
        public uint initLevel;

        /// <summary>
        /// XP spent on this attribute
        /// </summary>
        public uint cpSpent;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            levelFromCp = BinaryHelpers.ReadUInt32(buffer);
            initLevel = BinaryHelpers.ReadUInt32(buffer);
            cpSpent = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// The SecondaryAttribute structure contains information about a character vital.
    /// </summary>
    public class SecondaryAttribute : IACDataType {
        /// <summary>
        /// secondary attribute&#39;s data
        /// </summary>
        public Attribute attribute;

        /// <summary>
        /// current value of the vital
        /// </summary>
        public uint currentLevel;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            attribute = new Attribute();
            attribute.ReadFromBuffer(buffer);
            currentLevel = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// The Skill structure contains information about a character skill.
    /// </summary>
    public class Skill : IACDataType {
        /// <summary>
        /// points raised
        /// </summary>
        public ushort levelFromPP;

        /// <summary>
        /// If this is not 0, it appears to trigger the initLevel to be treated as extra XP applied to the skill
        /// </summary>
        public ushort adjustPP;

        /// <summary>
        /// skill state
        /// </summary>
        public SkillState sac;

        /// <summary>
        /// XP spent on this skill
        /// </summary>
        public uint pp;

        /// <summary>
        /// starting point for advancement of the skill (eg bonus points)
        /// </summary>
        public uint initLevel;

        /// <summary>
        /// last use difficulty
        /// </summary>
        public uint resistanceOfLastCheck;

        /// <summary>
        /// time skill was last used
        /// </summary>
        public double lastUsedTime;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            levelFromPP = BinaryHelpers.ReadUInt16(buffer);
            adjustPP = BinaryHelpers.ReadUInt16(buffer);
            sac = (SkillState)BinaryHelpers.ReadUInt32(buffer);
            pp = BinaryHelpers.ReadUInt32(buffer);
            initLevel = BinaryHelpers.ReadUInt32(buffer);
            resistanceOfLastCheck = BinaryHelpers.ReadUInt32(buffer);
            lastUsedTime = BinaryHelpers.ReadDouble(buffer);
        }

    }

    /// <summary>
    /// Contains body part table
    /// </summary>
    public class Body : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<uint, BodyPart> bodyPartTable;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            bodyPartTable = new PackableHashTable<uint, BodyPart>();
            bodyPartTable.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Information on individual body parts. (Needs to be confirmed if this was used in prod)
    /// </summary>
    public class BodyPart : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public int hasBpsd;

        /// <summary>
        /// TODO
        /// </summary>
        public int dType;

        /// <summary>
        /// TODO
        /// </summary>
        public int dVal;

        /// <summary>
        /// TODO
        /// </summary>
        public int dVar;

        /// <summary>
        /// Armor info
        /// </summary>
        public ArmorCache aCache;

        /// <summary>
        /// TODO
        /// </summary>
        public int bh;

        /// <summary>
        /// TODO
        /// </summary>
        public BodyPartSelectionData bpsd;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            hasBpsd = BinaryHelpers.ReadInt32(buffer);
            dType = BinaryHelpers.ReadInt32(buffer);
            dVal = BinaryHelpers.ReadInt32(buffer);
            dVar = BinaryHelpers.ReadInt32(buffer);
            aCache = new ArmorCache();
            aCache.ReadFromBuffer(buffer);
            bh = BinaryHelpers.ReadInt32(buffer);
            if (((uint)hasBpsd & 0x00000001) != 0) {
                bpsd = new BodyPartSelectionData();
                bpsd.ReadFromBuffer(buffer);
            }
        }

    }

    /// <summary>
    /// Information on armor levels
    /// </summary>
    public class ArmorCache : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public int baseArmor;

        /// <summary>
        /// TODO
        /// </summary>
        public int armorVsSlash;

        /// <summary>
        /// TODO
        /// </summary>
        public int armorVsPierce;

        /// <summary>
        /// TODO
        /// </summary>
        public int armorVsBludgeon;

        /// <summary>
        /// TODO
        /// </summary>
        public int armorVsCold;

        /// <summary>
        /// TODO
        /// </summary>
        public int armorVsFire;

        /// <summary>
        /// TODO
        /// </summary>
        public int armorVsAcid;

        /// <summary>
        /// TODO
        /// </summary>
        public int armorVsElectric;

        /// <summary>
        /// TODO
        /// </summary>
        public int armorVsNether;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            baseArmor = BinaryHelpers.ReadInt32(buffer);
            armorVsSlash = BinaryHelpers.ReadInt32(buffer);
            armorVsPierce = BinaryHelpers.ReadInt32(buffer);
            armorVsBludgeon = BinaryHelpers.ReadInt32(buffer);
            armorVsCold = BinaryHelpers.ReadInt32(buffer);
            armorVsFire = BinaryHelpers.ReadInt32(buffer);
            armorVsAcid = BinaryHelpers.ReadInt32(buffer);
            armorVsElectric = BinaryHelpers.ReadInt32(buffer);
            armorVsNether = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class BodyPartSelectionData : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public int HLF;

        /// <summary>
        /// TODO
        /// </summary>
        public int MLF;

        /// <summary>
        /// TODO
        /// </summary>
        public int LLF;

        /// <summary>
        /// TODO
        /// </summary>
        public int HRF;

        /// <summary>
        /// TODO
        /// </summary>
        public int MRF;

        /// <summary>
        /// TODO
        /// </summary>
        public int LRF;

        /// <summary>
        /// TODO
        /// </summary>
        public int HLB;

        /// <summary>
        /// TODO
        /// </summary>
        public int MLB;

        /// <summary>
        /// TODO
        /// </summary>
        public int LLB;

        /// <summary>
        /// TODO
        /// </summary>
        public int HRB;

        /// <summary>
        /// TODO
        /// </summary>
        public int MRB;

        /// <summary>
        /// TODO
        /// </summary>
        public int LRB;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            HLF = BinaryHelpers.ReadInt32(buffer);
            MLF = BinaryHelpers.ReadInt32(buffer);
            LLF = BinaryHelpers.ReadInt32(buffer);
            HRF = BinaryHelpers.ReadInt32(buffer);
            MRF = BinaryHelpers.ReadInt32(buffer);
            LRF = BinaryHelpers.ReadInt32(buffer);
            HLB = BinaryHelpers.ReadInt32(buffer);
            MLB = BinaryHelpers.ReadInt32(buffer);
            LLB = BinaryHelpers.ReadInt32(buffer);
            HRB = BinaryHelpers.ReadInt32(buffer);
            MRB = BinaryHelpers.ReadInt32(buffer);
            LRB = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Contains information related to your spellbook
    /// </summary>
    public class SpellBook : IACDataType {
        /// <summary>
        /// Spells in the characters spellbook
        /// </summary>
        public PackableHashTable<LayeredSpellID, SpellBookPage> spellBook;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            spellBook = new PackableHashTable<LayeredSpellID, SpellBookPage>();
            spellBook.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Contains information related to the spell in your spellbook
    /// </summary>
    public class SpellBookPage : IACDataType {
        /// <summary>
        /// Final value has 2.0 subtracted if network value &gt; 2.0.  Believe this is the charge of the spell which was unused later
        /// </summary>
        public float castingLikelihood;

        /// <summary>
        /// Client skips this value
        /// </summary>
        public int unknown;

        /// <summary>
        /// Replaces castingLikelihood
        /// </summary>
        public float castingLikelihood2;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            castingLikelihood = BinaryHelpers.ReadSingle(buffer);
            if (castingLikelihood < 2.0) {
                unknown = BinaryHelpers.ReadInt32(buffer);
                castingLikelihood2 = BinaryHelpers.ReadSingle(buffer);
            }
        }

    }

    /// <summary>
    /// Contains information related to the spells in effect on the character
    /// </summary>
    public class EnchantmentRegistry : IACDataType {
        /// <summary>
        /// Enchantment mask.
        /// </summary>
        public uint enchantmentMask;

        /// <summary>
        /// Life spells active on the player
        /// </summary>
        public PackableList<Enchantment> lifeSpells;

        /// <summary>
        /// Creature spells active on the player
        /// </summary>
        public PackableList<Enchantment> creatureSpells;

        /// <summary>
        /// Cooldown spells active on the player
        /// </summary>
        public PackableList<Enchantment> cooldowns;

        /// <summary>
        /// Vitae Penalty.
        /// </summary>
        public Enchantment vitae;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            enchantmentMask = BinaryHelpers.ReadUInt32(buffer);
            if (((uint)enchantmentMask & 0x0001) != 0) {
                lifeSpells = new PackableList<Enchantment>();
                lifeSpells.ReadFromBuffer(buffer);
            }
            if (((uint)enchantmentMask & 0x0002) != 0) {
                creatureSpells = new PackableList<Enchantment>();
                creatureSpells.ReadFromBuffer(buffer);
            }
            if (((uint)enchantmentMask & 0x0008) != 0) {
                cooldowns = new PackableList<Enchantment>();
                cooldowns.ReadFromBuffer(buffer);
            }
            if (((uint)enchantmentMask & 0x0004) != 0) {
                vitae = new Enchantment();
                vitae.ReadFromBuffer(buffer);
            }
        }

    }

    /// <summary>
    /// The Enchantment structure describes an active enchantment.
    /// </summary>
    public class Enchantment : IACDataType {
        /// <summary>
        /// the spell ID of the enchantment
        /// </summary>
        public LayeredSpellID id;

        /// <summary>
        /// the family of related spells this enchantment belongs to
        /// </summary>
        public ushort spellCategory;

        /// <summary>
        /// Value greater or equal to 1 means we read spellSetID
        /// </summary>
        public ushort hasSpellSetID;

        /// <summary>
        /// the difficulty of the spell
        /// </summary>
        public uint powerLevel;

        /// <summary>
        /// the amount of time this enchantment has been active
        /// </summary>
        public double startTime;

        /// <summary>
        /// the duration of the spell
        /// </summary>
        public double duration;

        /// <summary>
        /// the object ID of the creature or item that cast this enchantment
        /// </summary>
        public uint caster;

        /// <summary>
        /// unknown
        /// </summary>
        public float degradeModifier;

        /// <summary>
        /// unknown
        /// </summary>
        public float degradeLimit;

        /// <summary>
        /// the time when this enchantment was cast
        /// </summary>
        public double lastTimeDegraded;

        /// <summary>
        /// Stat modification information
        /// </summary>
        public StatMod smod;

        /// <summary>
        /// Related to armor sets somehow?
        /// </summary>
        public uint spellSetID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            id = new LayeredSpellID();
            id.ReadFromBuffer(buffer);
            spellCategory = BinaryHelpers.ReadUInt16(buffer);
            hasSpellSetID = BinaryHelpers.ReadUInt16(buffer);
            powerLevel = BinaryHelpers.ReadUInt32(buffer);
            startTime = BinaryHelpers.ReadDouble(buffer);
            duration = BinaryHelpers.ReadDouble(buffer);
            caster = BinaryHelpers.ReadUInt32(buffer);
            degradeModifier = BinaryHelpers.ReadSingle(buffer);
            degradeLimit = BinaryHelpers.ReadSingle(buffer);
            lastTimeDegraded = BinaryHelpers.ReadDouble(buffer);
            smod = new StatMod();
            smod.ReadFromBuffer(buffer);
            if (hasSpellSetID > 0) {
                spellSetID = BinaryHelpers.ReadUInt32(buffer);
            }
        }

    }

    /// <summary>
    /// Information on stat modification
    /// </summary>
    public class StatMod : IACDataType {
        /// <summary>
        /// flags that indicate the type of effect the spell has
        /// </summary>
        public EnchantmentFlags type;

        /// <summary>
        /// along with flags, indicates which attribute is affected by the spell
        /// </summary>
        public uint key;

        /// <summary>
        /// the effect value/amount
        /// </summary>
        public float value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            type = (EnchantmentFlags)BinaryHelpers.ReadUInt32(buffer);
            key = BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Contains a list of events to filter? Unknown what this does currently.
    /// </summary>
    public class EventFilter : IACDataType {
        /// <summary>
        /// List of events
        /// </summary>
        public PackableList<uint> eventFilter;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            eventFilter = new PackableList<uint>();
            eventFilter.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Contains a list of emotes for NPCs? Unknown what this does currently.
    /// </summary>
    public class EmoteTable : IACDataType {
        /// <summary>
        /// Key may be an EmoteCategory?
        /// </summary>
        public PackableHashTable<uint, EmoteSetList> emoteTable;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            emoteTable = new PackableHashTable<uint, EmoteSetList>();
            emoteTable.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class EmoteSetList : IACDataType {
        /// <summary>
        /// List of emote sets
        /// </summary>
        public PackableList<EmoteSet> emoteSetList;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            emoteSetList = new PackableList<EmoteSet>();
            emoteSetList.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class EmoteSet : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public EmoteCategory category;

        /// <summary>
        /// TODO
        /// </summary>
        public float probability;

        /// <summary>
        /// TODO
        /// </summary>
        public uint classID;

        /// <summary>
        /// TODO
        /// </summary>
        public uint style;

        /// <summary>
        /// TODO
        /// </summary>
        public uint substyle;

        /// <summary>
        /// TODO
        /// </summary>
        public string quest;

        /// <summary>
        /// TODO
        /// </summary>
        public uint vendorType;

        /// <summary>
        /// TODO
        /// </summary>
        public float minhealth;

        /// <summary>
        /// TODO
        /// </summary>
        public float maxhealth;

        /// <summary>
        /// List of emotes
        /// </summary>
        public PackableList<Emote> emotes;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            category = (EmoteCategory)BinaryHelpers.ReadUInt32(buffer);
            probability = BinaryHelpers.ReadSingle(buffer);
            switch ((int)category) {
                case 0x01:
                case 0x06:
                    classID = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x05:
                    style = BinaryHelpers.ReadUInt32(buffer);
                    substyle = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x0C:
                case 0x0D:
                case 0x16:
                case 0x17:
                case 0x1B:
                case 0x1C:
                case 0x1D:
                case 0x1E:
                case 0x1F:
                case 0x20:
                case 0x21:
                case 0x22:
                case 0x23:
                case 0x24:
                case 0x25:
                case 0x26:
                    quest = BinaryHelpers.ReadString(buffer);
                    break;
                case 0x02:
                    vendorType = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x0F:
                    minhealth = BinaryHelpers.ReadSingle(buffer);
                    maxhealth = BinaryHelpers.ReadSingle(buffer);
                    break;
            }
            emotes = new PackableList<Emote>();
            emotes.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class Emote : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public EmoteType type;

        /// <summary>
        /// TODO
        /// </summary>
        public float delay;

        /// <summary>
        /// TODO
        /// </summary>
        public float extent;

        /// <summary>
        /// TODO
        /// </summary>
        public string msg;

        /// <summary>
        /// TODO
        /// </summary>
        public uint amount;

        /// <summary>
        /// TODO
        /// </summary>
        public uint stat;

        /// <summary>
        /// TODO
        /// </summary>
        public double percent;

        /// <summary>
        /// TODO
        /// </summary>
        public uint min;

        /// <summary>
        /// TODO
        /// </summary>
        public uint max;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong amount64;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong heroxp64;

        /// <summary>
        /// TODO
        /// </summary>
        public uint spellID;

        /// <summary>
        /// TODO
        /// </summary>
        public CreationProfile cprof;

        /// <summary>
        /// Over 8 is invalid
        /// </summary>
        public int wealthRating;

        /// <summary>
        /// TODO
        /// </summary>
        public int treasureClass;

        /// <summary>
        /// Valid values are 0 to 3 
        /// </summary>
        public int treasureType;

        /// <summary>
        /// TODO
        /// </summary>
        public uint motion;

        /// <summary>
        /// TODO
        /// </summary>
        public Frame frame;

        /// <summary>
        /// TODO
        /// </summary>
        public uint pscript;

        /// <summary>
        /// TODO
        /// </summary>
        public uint sound;

        /// <summary>
        /// TODO
        /// </summary>
        public string teststring;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong min64;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong max64;

        /// <summary>
        /// TODO
        /// </summary>
        public double fmin;

        /// <summary>
        /// TODO
        /// </summary>
        public double fmax;

        /// <summary>
        /// TODO
        /// </summary>
        public bool display;

        /// <summary>
        /// TODO
        /// </summary>
        public Position position;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            type = (EmoteType)BinaryHelpers.ReadUInt32(buffer);
            delay = BinaryHelpers.ReadSingle(buffer);
            extent = BinaryHelpers.ReadSingle(buffer);
            switch ((int)type) {
                case 0x01:
                case 0x08:
                case 0x0A:
                case 0x0D:
                case 0x10:
                case 0x11:
                case 0x12:
                case 0x14:
                case 0x15:
                case 0x16:
                case 0x17:
                case 0x18:
                case 0x19:
                case 0x1A:
                case 0x1F:
                case 0x33:
                case 0x3A:
                case 0x3C:
                case 0x3D:
                case 0x40:
                case 0x41:
                case 0x43:
                case 0x44:
                case 0x4F:
                case 0x50:
                case 0x51:
                case 0x53:
                case 0x58:
                case 0x79:
                    msg = BinaryHelpers.ReadString(buffer);
                    break;
                case 0x20:
                case 0x21:
                case 0x46:
                case 0x54:
                case 0x55:
                case 0x56:
                case 0x59:
                case 0x66:
                case 0x67:
                case 0x68:
                case 0x69:
                case 0x6A:
                case 0x6B:
                case 0x6C:
                case 0x6D:
                    msg = BinaryHelpers.ReadString(buffer);
                    amount = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x35:
                case 0x36:
                case 0x37:
                case 0x45:
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    amount = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x73:
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x76:
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    percent = BinaryHelpers.ReadDouble(buffer);
                    break;
                case 0x1E:
                case 0x3B:
                case 0x47:
                case 0x52:
                    msg = BinaryHelpers.ReadString(buffer);
                    min = BinaryHelpers.ReadUInt32(buffer);
                    max = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x2:
                case 0x3E:
                    amount64 = BinaryHelpers.ReadUInt64(buffer);
                    heroxp64 = BinaryHelpers.ReadUInt64(buffer);
                    break;
                case 0x70:
                case 0x71:
                    amount64 = BinaryHelpers.ReadUInt64(buffer);
                    break;
                case 0x22:
                case 0x2F:
                case 0x30:
                case 0x5A:
                case 0x77:
                case 0x78:
                    amount = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0xE:
                case 0x13:
                case 0x1B:
                case 0x49:
                    spellID = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x3:
                case 0x4A:
                    cprof = new CreationProfile();
                    cprof.ReadFromBuffer(buffer);
                    break;
                case 0x4C:
                    msg = BinaryHelpers.ReadString(buffer);
                    cprof = new CreationProfile();
                    cprof.ReadFromBuffer(buffer);
                    break;
                case 0x38:
                    wealthRating = BinaryHelpers.ReadInt32(buffer);
                    treasureClass = BinaryHelpers.ReadInt32(buffer);
                    treasureType = BinaryHelpers.ReadInt32(buffer);
                    break;
                case 0x5:
                case 0x34:
                    motion = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x4:
                case 0x6:
                case 0xB:
                case 0x57:
                    frame = new Frame();
                    frame.ReadFromBuffer(buffer);
                    break;
                case 0x7:
                    pscript = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x9:
                    sound = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x1C:
                case 0x1D:
                    amount = BinaryHelpers.ReadUInt32(buffer);
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x6E:
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x6F:
                    amount = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x23:
                case 0x2D:
                case 0x2E:
                    msg = BinaryHelpers.ReadString(buffer);
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x26:
                case 0x4B:
                    msg = BinaryHelpers.ReadString(buffer);
                    teststring = BinaryHelpers.ReadString(buffer);
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x24:
                case 0x27:
                case 0x28:
                case 0x29:
                case 0x2A:
                case 0x2B:
                case 0x2C:
                    msg = BinaryHelpers.ReadString(buffer);
                    min = BinaryHelpers.ReadUInt32(buffer);
                    max = BinaryHelpers.ReadUInt32(buffer);
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x72:
                    msg = BinaryHelpers.ReadString(buffer);
                    min64 = BinaryHelpers.ReadUInt64(buffer);
                    max64 = BinaryHelpers.ReadUInt64(buffer);
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x25:
                    msg = BinaryHelpers.ReadString(buffer);
                    fmin = BinaryHelpers.ReadDouble(buffer);
                    fmax = BinaryHelpers.ReadDouble(buffer);
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    break;
                case 0x31:
                    percent = BinaryHelpers.ReadDouble(buffer);
                    min64 = BinaryHelpers.ReadUInt64(buffer);
                    max64 = BinaryHelpers.ReadUInt64(buffer);
                    break;
                case 0x32:
                    stat = BinaryHelpers.ReadUInt32(buffer);
                    percent = BinaryHelpers.ReadDouble(buffer);
                    min = BinaryHelpers.ReadUInt32(buffer);
                    max = BinaryHelpers.ReadUInt32(buffer);
                    display = BinaryHelpers.ReadBool(buffer);
                    break;
                case 0x3F:
                case 0x63:
                case 0x64:
                    position = new Position();
                    position.ReadFromBuffer(buffer);
                    break;
            }
        }

    }

    /// <summary>
    /// Set information about an item for creation
    /// </summary>
    public class CreationProfile : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint wcid;

        /// <summary>
        /// TODO
        /// </summary>
        public uint palette;

        /// <summary>
        /// TODO
        /// </summary>
        public float shade;

        /// <summary>
        /// TODO
        /// </summary>
        public uint destination;

        /// <summary>
        /// TODO
        /// </summary>
        public int stackSize;

        /// <summary>
        /// TODO
        /// </summary>
        public bool tryToBond;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            wcid = BinaryHelpers.ReadUInt32(buffer);
            palette = BinaryHelpers.ReadUInt32(buffer);
            shade = BinaryHelpers.ReadSingle(buffer);
            destination = BinaryHelpers.ReadUInt32(buffer);
            stackSize = BinaryHelpers.ReadInt32(buffer);
            tryToBond = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// List of pages in a book
    /// </summary>
    public class PageDataList : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint maxNumPages;

        /// <summary>
        /// TODO
        /// </summary>
        public uint maxNumCharsPerPage;

        /// <summary>
        /// List of pages
        /// </summary>
        public PackableList<PageData> pages;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            maxNumPages = BinaryHelpers.ReadUInt32(buffer);
            maxNumCharsPerPage = BinaryHelpers.ReadUInt32(buffer);
            pages = new PackableList<PageData>();
            pages.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Data for an individual page
    /// </summary>
    public class PageData : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint authorID;

        /// <summary>
        /// TODO
        /// </summary>
        public string authorName;

        /// <summary>
        /// TODO
        /// </summary>
        public string authorAccount;

        /// <summary>
        /// if HIWORD is not 0xFFFF, this is textIncluded. For our purpose this should always be 0xFFFF0002
        /// </summary>
        public uint version;

        /// <summary>
        /// TODO
        /// </summary>
        public bool textIncluded;

        /// <summary>
        /// TODO
        /// </summary>
        public bool ignoreAuthor;

        /// <summary>
        /// TODO
        /// </summary>
        public string pageText;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            authorID = BinaryHelpers.ReadUInt32(buffer);
            authorName = BinaryHelpers.ReadString(buffer);
            authorAccount = BinaryHelpers.ReadString(buffer);
            version = BinaryHelpers.ReadUInt32(buffer);
            textIncluded = BinaryHelpers.ReadBool(buffer);
            ignoreAuthor = BinaryHelpers.ReadBool(buffer);
            if (textIncluded) {
                pageText = BinaryHelpers.ReadString(buffer);
            }
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class GeneratorTable : IACDataType {
        /// <summary>
        /// List of generator profiles
        /// </summary>
        public PackableList<GeneratorProfile> generators;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            generators = new PackableList<GeneratorProfile>();
            generators.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class GeneratorProfile : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public float probability;

        /// <summary>
        /// TODO
        /// </summary>
        public uint typeID;

        /// <summary>
        /// TODO
        /// </summary>
        public double delay;

        /// <summary>
        /// TODO
        /// </summary>
        public uint initCreate;

        /// <summary>
        /// TODO
        /// </summary>
        public uint maxNum;

        /// <summary>
        /// TODO
        /// </summary>
        public uint whenCreate;

        /// <summary>
        /// TODO
        /// </summary>
        public uint whereCreate;

        /// <summary>
        /// TODO
        /// </summary>
        public uint stackSize;

        /// <summary>
        /// TODO
        /// </summary>
        public uint ptid;

        /// <summary>
        /// TODO
        /// </summary>
        public float shade;

        /// <summary>
        /// TODO
        /// </summary>
        public Position posVal;

        /// <summary>
        /// TODO
        /// </summary>
        public uint slot;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            probability = BinaryHelpers.ReadSingle(buffer);
            typeID = BinaryHelpers.ReadUInt32(buffer);
            delay = BinaryHelpers.ReadDouble(buffer);
            initCreate = BinaryHelpers.ReadUInt32(buffer);
            maxNum = BinaryHelpers.ReadUInt32(buffer);
            whenCreate = BinaryHelpers.ReadUInt32(buffer);
            whereCreate = BinaryHelpers.ReadUInt32(buffer);
            stackSize = BinaryHelpers.ReadUInt32(buffer);
            ptid = BinaryHelpers.ReadUInt32(buffer);
            shade = BinaryHelpers.ReadSingle(buffer);
            posVal = new Position();
            posVal.ReadFromBuffer(buffer);
            slot = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class GeneratorRegistry : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<uint, GeneratorRegistryNode> registry;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            registry = new PackableHashTable<uint, GeneratorRegistryNode>();
            registry.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class GeneratorRegistryNode : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint wcidOrTtype;

        /// <summary>
        /// TODO
        /// </summary>
        public double ts;

        /// <summary>
        /// TODO
        /// </summary>
        public uint treasureType;

        /// <summary>
        /// TODO
        /// </summary>
        public uint slot;

        /// <summary>
        /// TODO
        /// </summary>
        public uint checkpointed;

        /// <summary>
        /// TODO
        /// </summary>
        public uint shop;

        /// <summary>
        /// TODO
        /// </summary>
        public uint amount;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            wcidOrTtype = BinaryHelpers.ReadUInt32(buffer);
            ts = BinaryHelpers.ReadDouble(buffer);
            treasureType = BinaryHelpers.ReadUInt32(buffer);
            slot = BinaryHelpers.ReadUInt32(buffer);
            checkpointed = BinaryHelpers.ReadUInt32(buffer);
            shop = BinaryHelpers.ReadUInt32(buffer);
            amount = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set of inventory items
    /// </summary>
    public class GeneratorQueue : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<GeneratorQueueNode> queue;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            queue = new PackableList<GeneratorQueueNode>();
            queue.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class GeneratorQueueNode : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint slot;

        /// <summary>
        /// TODO
        /// </summary>
        public double when;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            slot = BinaryHelpers.ReadUInt32(buffer);
            when = BinaryHelpers.ReadDouble(buffer);
        }

    }

    /// <summary>
    /// The PlayerModule structure contains character options.
    /// </summary>
    public class PlayerModule : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint flags;

        /// <summary>
        /// TODO
        /// </summary>
        public CharacterOptions1 options;

        /// <summary>
        /// TODO
        /// </summary>
        public uint shortcutCount;

        /// <summary>
        /// Vector collection data for the shortcuts vector
        /// </summary>
        public class ShortcutsVItem {
            /// <summary>
            /// TODO
            /// </summary>
            public uint position;

            /// <summary>
            /// TODO
            /// </summary>
            public uint target;

            /// <summary>
            /// TODO
            /// </summary>
            public uint unknown3;

        }

        /// <summary>
        /// TODO
        /// </summary>
        public List<ShortcutsVItem> shortcuts = new List<ShortcutsVItem>();

        /// <summary>
        /// TODO
        /// </summary>
        public uint tab1Count;

        /// <summary>
        /// TODO
        /// </summary>
        public List<uint> tab1 = new List<uint>();

        /// <summary>
        /// TODO
        /// </summary>
        public uint tab2Count;

        /// <summary>
        /// TODO
        /// </summary>
        public List<uint> tab2 = new List<uint>();

        /// <summary>
        /// TODO
        /// </summary>
        public uint tab3Count;

        /// <summary>
        /// TODO
        /// </summary>
        public List<uint> tab3 = new List<uint>();

        /// <summary>
        /// TODO
        /// </summary>
        public uint tab4Count;

        /// <summary>
        /// TODO
        /// </summary>
        public List<uint> tab4 = new List<uint>();

        /// <summary>
        /// TODO
        /// </summary>
        public uint tab5Count;

        /// <summary>
        /// TODO
        /// </summary>
        public List<uint> tab5 = new List<uint>();

        /// <summary>
        /// TODO
        /// </summary>
        public uint tab6Count;

        /// <summary>
        /// TODO
        /// </summary>
        public List<uint> tab6 = new List<uint>();

        /// <summary>
        /// TODO
        /// </summary>
        public uint tab7Count;

        /// <summary>
        /// TODO
        /// </summary>
        public List<uint> tab7 = new List<uint>();

        /// <summary>
        /// TODO
        /// </summary>
        public uint tab8Count;

        /// <summary>
        /// TODO
        /// </summary>
        public List<uint> tab8 = new List<uint>();

        /// <summary>
        /// TODO
        /// </summary>
        public ushort fillcompsCount;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort fillcompsUnknown;

        /// <summary>
        /// Vector collection data for the fillcomps vector
        /// </summary>
        public class FillcompsVItem {
            /// <summary>
            /// TODO
            /// </summary>
            public uint component;

            /// <summary>
            /// TODO
            /// </summary>
            public uint count;

        }

        /// <summary>
        /// TODO
        /// </summary>
        public List<FillcompsVItem> fillcomps = new List<FillcompsVItem>();

        /// <summary>
        /// TODO
        /// </summary>
        public uint unk20mask3;

        /// <summary>
        /// TODO
        /// </summary>
        public uint optionFlags;

        /// <summary>
        /// TODO
        /// </summary>
        public uint unknown100_1;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort optionStringCount;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort optionStringUnknown;

        /// <summary>
        /// Vector collection data for the optionStrings vector
        /// </summary>
        public class OptionStringsVItem {
            /// <summary>
            /// TODO
            /// </summary>
            public uint key;

            /// <summary>
            /// TODO
            /// </summary>
            public string value;

        }

        /// <summary>
        /// TODO
        /// </summary>
        public List<OptionStringsVItem> optionStrings = new List<OptionStringsVItem>();

        /// <summary>
        /// TODO
        /// </summary>
        public uint unknown200_1;

        /// <summary>
        /// TODO
        /// </summary>
        public byte unknown200_2;

        /// <summary>
        /// TODO
        /// </summary>
        public byte optionPropertyCount;

        /// <summary>
        /// Vector collection data for the optionProperties vector
        /// </summary>
        public class OptionPropertiesVItem {
            /// <summary>
            /// TODO
            /// </summary>
            public uint type;

            /// <summary>
            /// TODO
            /// </summary>
            public uint unknown_a;

            /// <summary>
            /// TODO
            /// </summary>
            public uint windowCount;

            /// <summary>
            /// Vector collection data for the windows vector
            /// </summary>
            public class WindowsVItem {
                /// <summary>
                /// TODO
                /// </summary>
                public uint type_a;

                /// <summary>
                /// TODO
                /// </summary>
                public byte unknown_b;

                /// <summary>
                /// TODO
                /// </summary>
                public byte propertyCount;

                /// <summary>
                /// Vector collection data for the properties vector
                /// </summary>
                public class PropertiesVItem {
                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint key_a;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint unknown_c;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public byte titleSource;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint stringID;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint fileID;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public string value_a;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint unknown_1b;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public ushort unknown_1c;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint unknown_d;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public byte value_d;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint unknown_e;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint value_e;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint unknown_f;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint value_f;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint unknown_h;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint value_h;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint unknown_i;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint value_i;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public uint unknown_j;

                    /// <summary>
                    /// TODO
                    /// </summary>
                    public ulong value_j;

                }

                /// <summary>
                /// TODO
                /// </summary>
                public List<OptionPropertiesVItem.WindowsVItem.PropertiesVItem> properties = new List<OptionPropertiesVItem.WindowsVItem.PropertiesVItem>();

            }

            /// <summary>
            /// TODO
            /// </summary>
            public List<OptionPropertiesVItem.WindowsVItem> windows = new List<OptionPropertiesVItem.WindowsVItem>();

            /// <summary>
            /// TODO
            /// </summary>
            public uint unknown_k;

            /// <summary>
            /// TODO
            /// </summary>
            public float activeOpacity;

            /// <summary>
            /// TODO
            /// </summary>
            public uint unknown_l;

            /// <summary>
            /// TODO
            /// </summary>
            public float inactiveOpacity;

        }

        /// <summary>
        /// TODO
        /// </summary>
        public List<OptionPropertiesVItem> optionProperties = new List<OptionPropertiesVItem>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            flags = BinaryHelpers.ReadUInt32(buffer);
            options = (CharacterOptions1)BinaryHelpers.ReadUInt32(buffer);
            if (((uint)flags & 0x00000001) != 0) {
                shortcutCount = BinaryHelpers.ReadUInt32(buffer);
                for (var i = 0; i < shortcutCount; i++) {
                    var position = BinaryHelpers.ReadUInt32(buffer);
                    var target = BinaryHelpers.ReadUInt32(buffer);
                    var unknown3 = BinaryHelpers.ReadUInt32(buffer);
                    shortcuts.Add(new ShortcutsVItem() {
                        position = position,
                        target = target,
                        unknown3 = unknown3,
                    });
                }
            }
            tab1Count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < tab1Count; i++) {
                var spell = BinaryHelpers.ReadUInt32(buffer);
                tab1.Add(spell);
            }
            tab2Count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < tab2Count; i++) {
                var spell = BinaryHelpers.ReadUInt32(buffer);
                tab2.Add(spell);
            }
            tab3Count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < tab3Count; i++) {
                var spell = BinaryHelpers.ReadUInt32(buffer);
                tab3.Add(spell);
            }
            tab4Count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < tab4Count; i++) {
                var spell = BinaryHelpers.ReadUInt32(buffer);
                tab4.Add(spell);
            }
            tab5Count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < tab5Count; i++) {
                var spell = BinaryHelpers.ReadUInt32(buffer);
                tab5.Add(spell);
            }
            tab6Count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < tab6Count; i++) {
                var spell = BinaryHelpers.ReadUInt32(buffer);
                tab6.Add(spell);
            }
            tab7Count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < tab7Count; i++) {
                var spell = BinaryHelpers.ReadUInt32(buffer);
                tab7.Add(spell);
            }
            tab8Count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < tab8Count; i++) {
                var spell = BinaryHelpers.ReadUInt32(buffer);
                tab8.Add(spell);
            }
            if (((uint)flags & 0x00000008) != 0) {
                fillcompsCount = BinaryHelpers.ReadUInt16(buffer);
                fillcompsUnknown = BinaryHelpers.ReadUInt16(buffer);
                for (var i = 0; i < fillcompsCount; i++) {
                    var component = BinaryHelpers.ReadUInt32(buffer);
                    var count = BinaryHelpers.ReadUInt32(buffer);
                    fillcomps.Add(new FillcompsVItem() {
                        component = component,
                        count = count,
                    });
                }
            }
            if (((uint)flags & 0x00000020) != 0) {
                unk20mask3 = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000040) != 0) {
                optionFlags = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000100) != 0) {
                unknown100_1 = BinaryHelpers.ReadUInt32(buffer);
                optionStringCount = BinaryHelpers.ReadUInt16(buffer);
                optionStringUnknown = BinaryHelpers.ReadUInt16(buffer);
                for (var i = 0; i < optionStringCount; i++) {
                    var key = BinaryHelpers.ReadUInt32(buffer);
                    var value = BinaryHelpers.ReadString(buffer);
                    optionStrings.Add(new OptionStringsVItem() {
                        key = key,
                        value = value,
                    });
                }
            }
            if (((uint)flags & 0x00000200) != 0) {
                unknown200_1 = BinaryHelpers.ReadUInt32(buffer);
                unknown200_2 = BinaryHelpers.ReadByte(buffer);
                optionPropertyCount = BinaryHelpers.ReadByte(buffer);
                for (var i = 0; i < optionPropertyCount; i++) {
                    var type = BinaryHelpers.ReadUInt32(buffer);
                    uint unknown_a = 0;
                    uint windowCount = 0;
                    var windows = new List<OptionPropertiesVItem.WindowsVItem>();
                    uint unknown_k = 0;
                    float activeOpacity = 0;
                    uint unknown_l = 0;
                    float inactiveOpacity = 0;
                    switch ((int)type) {
                        case 0x1000008c:
                            unknown_a = BinaryHelpers.ReadUInt32(buffer);
                            windowCount = BinaryHelpers.ReadUInt32(buffer);
                            for (var x = 0; x < windowCount; x++) {
                                var type_a = BinaryHelpers.ReadUInt32(buffer);
                                byte unknown_b = 0;
                                byte propertyCount = 0;
                                var properties = new List<OptionPropertiesVItem.WindowsVItem.PropertiesVItem>();
                                switch ((int)type_a) {
                                    case 0x1000008b:
                                        unknown_b = BinaryHelpers.ReadByte(buffer);
                                        propertyCount = BinaryHelpers.ReadByte(buffer);
                                        for (var y = 0; y < propertyCount; y++) {
                                            var key_a = BinaryHelpers.ReadUInt32(buffer);
                                            uint unknown_c = 0;
                                            byte titleSource = 0;
                                            uint stringID = 0;
                                            uint fileID = 0;
                                            string value_a = null;
                                            uint unknown_1b = 0;
                                            ushort unknown_1c = 0;
                                            uint unknown_d = 0;
                                            byte value_d = 0;
                                            uint unknown_e = 0;
                                            uint value_e = 0;
                                            uint unknown_f = 0;
                                            uint value_f = 0;
                                            uint unknown_h = 0;
                                            uint value_h = 0;
                                            uint unknown_i = 0;
                                            uint value_i = 0;
                                            uint unknown_j = 0;
                                            ulong value_j = 0;
                                            switch ((int)key_a) {
                                                case 0x1000008d:
                                                    unknown_c = BinaryHelpers.ReadUInt32(buffer);
                                                    titleSource = BinaryHelpers.ReadByte(buffer);
                                                    switch ((int)titleSource) {
                                                        case 0x00:
                                                            stringID = BinaryHelpers.ReadUInt32(buffer);
                                                            fileID = BinaryHelpers.ReadUInt32(buffer);
                                                            break;
                                                        case 0x01:
                                                            value_a = BinaryHelpers.ReadWString(buffer);
                                                            break;
                                                    }
                                                    unknown_1b = BinaryHelpers.ReadUInt32(buffer);
                                                    unknown_1c = BinaryHelpers.ReadUInt16(buffer);
                                                    break;
                                                case 0x1000008a:
                                                    unknown_d = BinaryHelpers.ReadUInt32(buffer);
                                                    value_d = BinaryHelpers.ReadByte(buffer);
                                                    break;
                                                case 0x10000089:
                                                    unknown_e = BinaryHelpers.ReadUInt32(buffer);
                                                    value_e = BinaryHelpers.ReadUInt32(buffer);
                                                    break;
                                                case 0x10000088:
                                                    unknown_f = BinaryHelpers.ReadUInt32(buffer);
                                                    value_f = BinaryHelpers.ReadUInt32(buffer);
                                                    break;
                                                case 0x10000087:
                                                    unknown_h = BinaryHelpers.ReadUInt32(buffer);
                                                    value_h = BinaryHelpers.ReadUInt32(buffer);
                                                    break;
                                                case 0x10000086:
                                                    unknown_i = BinaryHelpers.ReadUInt32(buffer);
                                                    value_i = BinaryHelpers.ReadUInt32(buffer);
                                                    break;
                                                case 0x1000007F:
                                                    unknown_j = BinaryHelpers.ReadUInt32(buffer);
                                                    value_j = BinaryHelpers.ReadUInt64(buffer);
                                                    break;
                                            }
                                            properties.Add(new OptionPropertiesVItem.WindowsVItem.PropertiesVItem() {
                                                key_a = key_a,
                                                unknown_c = unknown_c,
                                                titleSource = titleSource,
                                                stringID = stringID,
                                                fileID = fileID,
                                                value_a = value_a,
                                                unknown_1b = unknown_1b,
                                                unknown_1c = unknown_1c,
                                                unknown_d = unknown_d,
                                                value_d = value_d,
                                                unknown_e = unknown_e,
                                                value_e = value_e,
                                                unknown_f = unknown_f,
                                                value_f = value_f,
                                                unknown_h = unknown_h,
                                                value_h = value_h,
                                                unknown_i = unknown_i,
                                                value_i = value_i,
                                                unknown_j = unknown_j,
                                                value_j = value_j,
                                            });
                                        }
                                        break;
                                }
                                windows.Add(new OptionPropertiesVItem.WindowsVItem() {
                                    type_a = type_a,
                                    unknown_b = unknown_b,
                                    propertyCount = propertyCount,
                                    properties = properties,
                                });
                            }
                            break;
                        case 0x10000081:
                            unknown_k = BinaryHelpers.ReadUInt32(buffer);
                            activeOpacity = BinaryHelpers.ReadSingle(buffer);
                            break;
                        case 0x10000080:
                            unknown_l = BinaryHelpers.ReadUInt32(buffer);
                            inactiveOpacity = BinaryHelpers.ReadSingle(buffer);
                            break;
                    }
                    optionProperties.Add(new OptionPropertiesVItem() {
                        type = type,
                        unknown_a = unknown_a,
                        windowCount = windowCount,
                        windows = windows,
                        unknown_k = unknown_k,
                        activeOpacity = activeOpacity,
                        unknown_l = unknown_l,
                        inactiveOpacity = inactiveOpacity,
                    });
                }
                if ((buffer.BaseStream.Position % 4) != 0) {
                    buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
                }
            }
        }

    }

    /// <summary>
    /// Set of shortcuts
    /// </summary>
    public class ShortCutManager : IACDataType {
        /// <summary>
        /// List of short cuts.
        /// </summary>
        public PackableList<ShortCutData> shortcuts;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            shortcuts = new PackableList<ShortCutData>();
            shortcuts.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Shortcut
    /// </summary>
    public class ShortCutData : IACDataType {
        /// <summary>
        /// Position
        /// </summary>
        public uint index;

        /// <summary>
        /// Object ID
        /// </summary>
        public uint objectID;

        /// <summary>
        /// May not have been used in prod?  Maybe a remnet of before spell tabs?  I don&#39;t think you could put spells in shortcut spot...
        /// </summary>
        public LayeredSpellID spellID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            index = BinaryHelpers.ReadUInt32(buffer);
            objectID = BinaryHelpers.ReadUInt32(buffer);
            spellID = new LayeredSpellID();
            spellID.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// List of spells in spell tab
    /// </summary>
    public class SpellTab : IACDataType {
        /// <summary>
        /// List of spells on tab.
        /// </summary>
        public PackableList<LayeredSpellID> spells;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            spells = new PackableList<LayeredSpellID>();
            spells.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class GenericQualitiesData : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint flags;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<uint, uint> optionInts;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<uint, bool> optionBools;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<uint, float> optionFloats;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<uint, string> optionStrings;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            flags = BinaryHelpers.ReadUInt32(buffer);
            if (((uint)flags & 0x00000001) != 0) {
                optionInts = new PackableHashTable<uint, uint>();
                optionInts.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000002) != 0) {
                optionBools = new PackableHashTable<uint, bool>();
                optionBools.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000004) != 0) {
                optionFloats = new PackableHashTable<uint, float>();
                optionFloats.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000008) != 0) {
                optionStrings = new PackableHashTable<uint, string>();
                optionStrings.ReadFromBuffer(buffer);
            }
        }

    }

    /// <summary>
    /// Set of inventory items
    /// </summary>
    public class ContentProfile : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint iid;

        /// <summary>
        /// Whether or not this object is a container.
        /// </summary>
        public ContainerProperties containerProperties;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            iid = BinaryHelpers.ReadUInt32(buffer);
            containerProperties = (ContainerProperties)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set of inventory items
    /// </summary>
    public class InventoryPlacement : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint iid;

        /// <summary>
        /// TODO
        /// </summary>
        public EquipMask loc;

        /// <summary>
        /// TODO
        /// </summary>
        public uint priority;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            iid = BinaryHelpers.ReadUInt32(buffer);
            loc = (EquipMask)BinaryHelpers.ReadUInt32(buffer);
            priority = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Allegience information
    /// </summary>
    public class AllegianceProfile : IACDataType {
        /// <summary>
        /// The number of allegiance members.
        /// </summary>
        public uint totalMembers;

        /// <summary>
        /// Your personal number of followers.
        /// </summary>
        public uint totalVassals;

        /// <summary>
        /// TODO
        /// </summary>
        public AllegianceHierarchy allegianceHierarchy;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            totalMembers = BinaryHelpers.ReadUInt32(buffer);
            totalVassals = BinaryHelpers.ReadUInt32(buffer);
            allegianceHierarchy = new AllegianceHierarchy();
            allegianceHierarchy.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Allegience hierarchy information
    /// </summary>
    public class AllegianceHierarchy : IACDataType {
        /// <summary>
        /// Number of character allegiance records.
        /// </summary>
        public ushort recordCount;

        /// <summary>
        /// Defines which properties are available. 0x0B seems to be the latest version which includes all properties.
        /// </summary>
        public ushort oldVersion;

        /// <summary>
        /// Taking a guess on these values.  Guessing they may only be valid on Monarchs.
        /// </summary>
        public PHashTable<uint, AllegianceOfficerLevel> officers;

        /// <summary>
        /// Believe these may pass in the current officer title list.  Guessing they may only be valid on Monarchs.
        /// </summary>
        public PSmartArray<string> officerTitles;

        /// <summary>
        /// May only be valid for Monarchs/Speakers?
        /// </summary>
        public uint monarchBroadcastTime;

        /// <summary>
        /// May only be valid for Monarchs/Speakers?
        /// </summary>
        public uint monarchBroadcastsToday;

        /// <summary>
        /// May only be valid for Monarchs/Speakers?
        /// </summary>
        public uint spokesBroadcastTime;

        /// <summary>
        /// May only be valid for Monarchs/Speakers?
        /// </summary>
        public uint spokesBroadcastsToday;

        /// <summary>
        /// Text for current motd. May only be valid for Monarchs/Speakers?
        /// </summary>
        public string motd;

        /// <summary>
        /// Who set the current motd. May only be valid for Monarchs/Speakers?
        /// </summary>
        public string motdSetBy;

        /// <summary>
        /// allegiance chat channel number
        /// </summary>
        public uint chatRoomID;

        /// <summary>
        /// Location of monarchy bindpoint
        /// </summary>
        public Position bindpoint;

        /// <summary>
        /// The name of the allegiance.
        /// </summary>
        public string allegianceName;

        /// <summary>
        /// Time name was last set.  Seems to count upward for some reason.
        /// </summary>
        public uint nameLastSetTime;

        /// <summary>
        /// Whether allegiance is locked.
        /// </summary>
        public bool isLocked;

        /// <summary>
        /// TODO
        /// </summary>
        public int approvedVassal;

        /// <summary>
        /// Monarch&#39;s data
        /// </summary>
        public AllegianceData monarchData;

        /// <summary>
        /// Vector collection data for the records vector
        /// </summary>
        public class RecordsVItem {
            /// <summary>
            /// The Object ID for the parent character to this character.  Used by the client to decide how to build the display in the Allegiance tab. 1 is the monarch.
            /// </summary>
            public uint treeParent;

            /// <summary>
            /// TODO
            /// </summary>
            public AllegianceData allegianceData;

        }

        /// <summary>
        /// Data for remaining people, which I believe should be your vassels.
        /// </summary>
        public List<RecordsVItem> records = new List<RecordsVItem>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            recordCount = BinaryHelpers.ReadUInt16(buffer);
            oldVersion = BinaryHelpers.ReadUInt16(buffer);
            officers = new PHashTable<uint, AllegianceOfficerLevel>();
            officers.ReadFromBuffer(buffer);
            officerTitles = new PSmartArray<string>();
            officerTitles.ReadFromBuffer(buffer);
            monarchBroadcastTime = BinaryHelpers.ReadUInt32(buffer);
            monarchBroadcastsToday = BinaryHelpers.ReadUInt32(buffer);
            spokesBroadcastTime = BinaryHelpers.ReadUInt32(buffer);
            spokesBroadcastsToday = BinaryHelpers.ReadUInt32(buffer);
            motd = BinaryHelpers.ReadString(buffer);
            motdSetBy = BinaryHelpers.ReadString(buffer);
            chatRoomID = BinaryHelpers.ReadUInt32(buffer);
            bindpoint = new Position();
            bindpoint.ReadFromBuffer(buffer);
            allegianceName = BinaryHelpers.ReadString(buffer);
            nameLastSetTime = BinaryHelpers.ReadUInt32(buffer);
            isLocked = BinaryHelpers.ReadBool(buffer);
            approvedVassal = BinaryHelpers.ReadInt32(buffer);

            if (recordCount == 0)
                return;

            monarchData = new AllegianceData();
            monarchData.ReadFromBuffer(buffer);
            for (var i = 0; i < recordCount - 1; i++) {
                var treeParent = BinaryHelpers.ReadUInt32(buffer);
                var allegianceData = new AllegianceData();
                allegianceData.ReadFromBuffer(buffer);
                records.Add(new RecordsVItem() {
                    treeParent = treeParent,
                    allegianceData = allegianceData,
                });
            }
        }

    }

    /// <summary>
    /// Set of allegiance data for a specific player
    /// </summary>
    public class AllegianceData : IACDataType {
        /// <summary>
        /// Character ID
        /// </summary>
        public uint characterID;

        /// <summary>
        /// XP gained while logged off
        /// </summary>
        public uint cpCached;

        /// <summary>
        /// Total allegiance XP contribution.
        /// </summary>
        public uint cpTithed;

        /// <summary>
        /// TODO
        /// </summary>
        public uint bitfield;

        /// <summary>
        /// The gender of the character (for determining title).
        /// </summary>
        public Gender gender;

        /// <summary>
        /// The heritage of the character (for determining title).
        /// </summary>
        public HeritageGroup hg;

        /// <summary>
        /// The numerical rank (1 is lowest).
        /// </summary>
        public ushort rank;

        /// <summary>
        /// TODO
        /// </summary>
        public uint level;

        /// <summary>
        /// Character loyalty.
        /// </summary>
        public ushort loyalty;

        /// <summary>
        /// Character leadership.
        /// </summary>
        public ushort leadership;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong timeOnline;

        /// <summary>
        /// TODO
        /// </summary>
        public uint allegianceAge;

        /// <summary>
        /// TODO
        /// </summary>
        public string name;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            characterID = BinaryHelpers.ReadUInt32(buffer);
            cpCached = BinaryHelpers.ReadUInt32(buffer);
            cpTithed = BinaryHelpers.ReadUInt32(buffer);
            bitfield = BinaryHelpers.ReadUInt32(buffer);
            gender = (Gender)BinaryHelpers.ReadByte(buffer);
            hg = (HeritageGroup)BinaryHelpers.ReadByte(buffer);
            rank = BinaryHelpers.ReadUInt16(buffer);
            if (((uint)bitfield & 0x8) != 0) {
                level = BinaryHelpers.ReadUInt32(buffer);
            }
            loyalty = BinaryHelpers.ReadUInt16(buffer);
            leadership = BinaryHelpers.ReadUInt16(buffer);
            if (bitfield == 0x4) {
                timeOnline = BinaryHelpers.ReadUInt64(buffer);
            }
            else {
                timeOnline = BinaryHelpers.ReadUInt32(buffer);
                allegianceAge = BinaryHelpers.ReadUInt32(buffer);
            }
            name = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class FriendData : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint friendsCount;

        /// <summary>
        /// Vector collection data for the friends vector
        /// </summary>
        public class FriendsVItem {
            /// <summary>
            /// TODO
            /// </summary>
            public uint friend;

            /// <summary>
            /// TODO
            /// </summary>
            public uint online;

            /// <summary>
            /// TODO
            /// </summary>
            public uint unknown1;

            /// <summary>
            /// TODO
            /// </summary>
            public string name;

            /// <summary>
            /// TODO
            /// </summary>
            public uint outFriendsCount;

            /// <summary>
            /// TODO
            /// </summary>
            public List<uint> outFriends = new List<uint>();

            /// <summary>
            /// TODO
            /// </summary>
            public uint inFriendsCount;

            /// <summary>
            /// TODO
            /// </summary>
            public List<uint> inFriends = new List<uint>();

        }

        /// <summary>
        /// TODO
        /// </summary>
        public List<FriendsVItem> friends = new List<FriendsVItem>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            friendsCount = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < friendsCount; i++) {
                var friend = BinaryHelpers.ReadUInt32(buffer);
                var online = BinaryHelpers.ReadUInt32(buffer);
                var unknown1 = BinaryHelpers.ReadUInt32(buffer);
                var name = BinaryHelpers.ReadString(buffer);
                var outFriendsCount = BinaryHelpers.ReadUInt32(buffer);
                var outFriends = new List<uint>();
                for (var x = 0; x < outFriendsCount; x++) {
                    var outFriend = BinaryHelpers.ReadUInt32(buffer);
                    outFriends.Add(outFriend);
                }
                var inFriendsCount = BinaryHelpers.ReadUInt32(buffer);
                var inFriends = new List<uint>();
                for (var x = 0; x < inFriendsCount; x++) {
                    var inFriend = BinaryHelpers.ReadUInt32(buffer);
                    inFriends.Add(inFriend);
                }
                friends.Add(new FriendsVItem() {
                    friend = friend,
                    online = online,
                    unknown1 = unknown1,
                    name = name,
                    outFriendsCount = outFriendsCount,
                    outFriends = outFriends,
                    inFriendsCount = inFriendsCount,
                    inFriends = inFriends,
                });
            }
        }

    }

    /// <summary>
    /// Data related to an item, namely the amount and description
    /// </summary>
    public class ItemProfile : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint packedAmount;

        /// <summary>
        /// Derived from packedAmount. the number of items for sale (-1 for an unlimited supply)
        /// </summary>
        public int amount { get => (int)(packedAmount & 0xFFFFFF); }

        /// <summary>
        /// Derived from packedAmount. flag indicating whether the new or old PublicWeenieDesc is used
        /// </summary>
        public int pwdType { get => (int)(packedAmount >> 24); }

        /// <summary>
        /// the object ID of the item
        /// </summary>
        public uint objectID;

        /// <summary>
        /// details about the item
        /// </summary>
        public PublicWeenieDesc pwd;

        /// <summary>
        /// details about the item
        /// </summary>
        public OldPublicWeenieDesc opwd;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            packedAmount = BinaryHelpers.ReadUInt32(buffer);
            objectID = BinaryHelpers.ReadUInt32(buffer);
            switch ((int)pwdType) {
                case -1:
                    pwd = new PublicWeenieDesc();
                    pwd.ReadFromBuffer(buffer);
                    break;
                case 1:
                    opwd = new OldPublicWeenieDesc();
                    opwd.ReadFromBuffer(buffer);
                    break;
            }
        }

    }

    /// <summary>
    /// The PublicWeenieDesc structure defines an object&#39;s game behavior.
    /// </summary>
    public class PublicWeenieDesc : IACDataType {
        /// <summary>
        /// game data flags
        /// </summary>
        public uint header;

        /// <summary>
        /// object name
        /// </summary>
        public string name;

        /// <summary>
        /// object weenie class id
        /// </summary>
        public uint weenieClassID;

        /// <summary>
        /// icon ResourceID (minus 0x06000000)
        /// </summary>
        public uint icon;

        /// <summary>
        /// object type
        /// </summary>
        public ObjectType type;

        /// <summary>
        /// object behaviors
        /// </summary>
        public ObjectDescriptionFlag bitfield;

        /// <summary>
        /// additional game data flags
        /// </summary>
        public uint header2;

        /// <summary>
        /// plural object name (if not specified, use &lt;name&gt; followed by &#39;s&#39; or &#39;es&#39;)
        /// </summary>
        public string pluralName;

        /// <summary>
        /// number of item slots
        /// </summary>
        public byte itemsCapacity;

        /// <summary>
        /// number of pack slots
        /// </summary>
        public byte containerCapacity;

        /// <summary>
        /// missile ammunition type
        /// </summary>
        public AmmoType ammunitionType;

        /// <summary>
        /// object value
        /// </summary>
        public uint value;

        /// <summary>
        /// TODO
        /// </summary>
        public UsableType useability;

        /// <summary>
        /// distance a player will walk to use an object
        /// </summary>
        public float useRadius;

        /// <summary>
        /// the object categories this object may be used on
        /// </summary>
        public ObjectType targetType;

        /// <summary>
        /// the type of highlight (outline) applied to the object&#39;s icon
        /// </summary>
        public IconHighlight effects;

        /// <summary>
        /// the type of wieldable item this is
        /// </summary>
        public WieldType combatUse;

        /// <summary>
        /// the number of uses remaining for this item (also salvage quantity)
        /// </summary>
        public ushort structure;

        /// <summary>
        /// the maximum number of uses possible for this item (also maximum salvage quantity)
        /// </summary>
        public ushort maxStructure;

        /// <summary>
        /// the number of items in this stack of objects
        /// </summary>
        public ushort stackSize;

        /// <summary>
        /// the maximum number of items possible in this stack of objects
        /// </summary>
        public ushort maxStackSize;

        /// <summary>
        /// the ID of the container holding this object
        /// </summary>
        public uint containerID;

        /// <summary>
        /// the ID of the creature equipping this object
        /// </summary>
        public uint wielderID;

        /// <summary>
        /// the potential equipment slots this object may be placed in
        /// </summary>
        public EquipMask validLocations;

        /// <summary>
        /// the actual equipment slots this object is currently placed in
        /// </summary>
        public EquipMask location;

        /// <summary>
        /// the parts of the body this object protects
        /// </summary>
        public CoverageMask priority;

        /// <summary>
        /// radar dot color
        /// </summary>
        public byte blipColor;

        /// <summary>
        /// radar type
        /// </summary>
        public byte radarEnum;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort physicsScript;

        /// <summary>
        /// object workmanship
        /// </summary>
        public float workmanship;

        /// <summary>
        /// total burden of this object
        /// </summary>
        public ushort burden;

        /// <summary>
        /// the spell cast by this object
        /// </summary>
        public ushort spell;

        /// <summary>
        /// the owner of this object
        /// </summary>
        public uint owner;

        /// <summary>
        /// the access control list for this dwelling object
        /// </summary>
        public RestrictionDB restrictions;

        /// <summary>
        /// what type of dwelling hook is this
        /// </summary>
        public HookType hookItemTypes;

        /// <summary>
        /// this player&#39;s monarch
        /// </summary>
        public uint monarch;

        /// <summary>
        /// the types of hooks this object may be placed on (-1 for hooks)
        /// </summary>
        public HookType hookType;

        /// <summary>
        /// icon overlay ResourceID (minus 0x06000000)
        /// </summary>
        public uint iconOverlay;

        /// <summary>
        /// icon underlay ResourceID (minus 0x06000000)
        /// </summary>
        public uint iconUnderlay;

        /// <summary>
        /// the type of material this object is made of
        /// </summary>
        public MaterialType material;

        /// <summary>
        /// TODO
        /// </summary>
        public uint cooldownID;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong cooldownDuration;

        /// <summary>
        /// TODO
        /// </summary>
        public uint petOwner;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            header = BinaryHelpers.ReadUInt32(buffer);
            name = BinaryHelpers.ReadString(buffer);
            weenieClassID = BinaryHelpers.ReadPackedDWORD(buffer);
            icon = BinaryHelpers.ReadPackedDWORD(buffer);
            type = (ObjectType)BinaryHelpers.ReadUInt32(buffer);
            bitfield = (ObjectDescriptionFlag)BinaryHelpers.ReadUInt32(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
            if (((uint)bitfield & 0x04000000) != 0) {
                header2 = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00000001) != 0) {
                pluralName = BinaryHelpers.ReadString(buffer);
            }
            if (((uint)header & 0x00000002) != 0) {
                itemsCapacity = BinaryHelpers.ReadByte(buffer);
            }
            if (((uint)header & 0x00000004) != 0) {
                containerCapacity = BinaryHelpers.ReadByte(buffer);
            }
            if (((uint)header & 0x00000100) != 0) {
                ammunitionType = (AmmoType)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00000008) != 0) {
                value = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00000010) != 0) {
                useability = (UsableType)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00000020) != 0) {
                useRadius = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)header & 0x00080000) != 0) {
                targetType = (ObjectType)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00000080) != 0) {
                effects = (IconHighlight)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00000200) != 0) {
                combatUse = (WieldType)BinaryHelpers.ReadByte(buffer);
            }
            if (((uint)header & 0x00000400) != 0) {
                structure = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00000800) != 0) {
                maxStructure = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00001000) != 0) {
                stackSize = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00002000) != 0) {
                maxStackSize = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00004000) != 0) {
                containerID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00008000) != 0) {
                wielderID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00010000) != 0) {
                validLocations = (EquipMask)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00020000) != 0) {
                location = (EquipMask)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00040000) != 0) {
                priority = (CoverageMask)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00100000) != 0) {
                blipColor = BinaryHelpers.ReadByte(buffer);
            }
            if (((uint)header & 0x00800000) != 0) {
                radarEnum = BinaryHelpers.ReadByte(buffer);
            }
            if (((uint)header & 0x08000000) != 0) {
                physicsScript = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x01000000) != 0) {
                workmanship = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)header & 0x00200000) != 0) {
                burden = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00400000) != 0) {
                spell = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x02000000) != 0) {
                owner = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x04000000) != 0) {
                restrictions = new RestrictionDB();
                restrictions.ReadFromBuffer(buffer);
            }
            if (((uint)header & 0x20000000) != 0) {
                hookItemTypes = (HookType)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00000040) != 0) {
                monarch = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x10000000) != 0) {
                hookType = (HookType)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x40000000) != 0) {
                iconOverlay = BinaryHelpers.ReadPackedDWORD(buffer);
            }
            if (((uint)header2 & 0x00000001) != 0) {
                iconUnderlay = BinaryHelpers.ReadPackedDWORD(buffer);
            }
            if (((uint)header & 0x80000000) != 0) {
                material = (MaterialType)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header2 & 0x00000002) != 0) {
                cooldownID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header2 & 0x00000004) != 0) {
                cooldownDuration = BinaryHelpers.ReadUInt64(buffer);
            }
            if (((uint)header2 & 0x00000008) != 0) {
                petOwner = BinaryHelpers.ReadUInt32(buffer);
            }
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// The RestrictionDB contains the access control list for a dwelling object.
    /// </summary>
    public class RestrictionDB : IACDataType {
        /// <summary>
        /// If high word is not 0, this value indicates the version of the message.
        /// </summary>
        public uint version;

        /// <summary>
        /// 0 = private dwelling, 1 = open to public
        /// </summary>
        public uint bitmask;

        /// <summary>
        /// allegiance monarch (if allegiance access granted)
        /// </summary>
        public uint monarchID;

        /// <summary>
        /// Set of permissions on a per user basis. Key is the character id, value is 0 = dwelling access only, 1 = storage access also
        /// </summary>
        public PHashTable<uint, uint> table;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            version = BinaryHelpers.ReadUInt32(buffer);
            bitmask = BinaryHelpers.ReadUInt32(buffer);
            monarchID = BinaryHelpers.ReadUInt32(buffer);
            table = new PHashTable<uint, uint>();
            table.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// The OldPublicWeenieDesc structure defines an object&#39;s game behavior.
    /// </summary>
    public class OldPublicWeenieDesc : IACDataType {
        /// <summary>
        /// game data flags
        /// </summary>
        public uint header;

        /// <summary>
        /// object name
        /// </summary>
        public string name;

        /// <summary>
        /// object weenie class id
        /// </summary>
        public uint weenieClassID;

        /// <summary>
        /// icon ResourceID (minus 0x06000000)
        /// </summary>
        public uint icon;

        /// <summary>
        /// object type
        /// </summary>
        public ObjectType type;

        /// <summary>
        /// object behaviors
        /// </summary>
        public ObjectDescriptionFlag bitfield;

        /// <summary>
        /// plural object name (if not specified, use &lt;name&gt; followed by &#39;s&#39; or &#39;es&#39;)
        /// </summary>
        public string pluralName;

        /// <summary>
        /// number of item slots
        /// </summary>
        public byte itemsCapacity;

        /// <summary>
        /// number of pack slots
        /// </summary>
        public byte containerCapacity;

        /// <summary>
        /// object value
        /// </summary>
        public uint value;

        /// <summary>
        /// TODO
        /// </summary>
        public UsableType useability;

        /// <summary>
        /// distance a player will walk to use an object
        /// </summary>
        public float useRadius;

        /// <summary>
        /// the object categories this object may be used on
        /// </summary>
        public ObjectType targetType;

        /// <summary>
        /// the type of highlight (outline) applied to the object&#39;s icon
        /// </summary>
        public IconHighlight effects;

        /// <summary>
        /// missile ammunition type
        /// </summary>
        public AmmoType ammunitionType;

        /// <summary>
        /// the type of wieldable item this is
        /// </summary>
        public WieldType combatUse;

        /// <summary>
        /// the number of uses remaining for this item (also salvage quantity)
        /// </summary>
        public ushort structure;

        /// <summary>
        /// the maximum number of uses possible for this item (also maximum salvage quantity)
        /// </summary>
        public ushort maxStructure;

        /// <summary>
        /// the number of items in this stack of objects
        /// </summary>
        public ushort stackSize;

        /// <summary>
        /// the maximum number of items possible in this stack of objects
        /// </summary>
        public ushort maxStackSize;

        /// <summary>
        /// the ID of the container holding this object
        /// </summary>
        public uint containerID;

        /// <summary>
        /// the ID of the creature equipping this object
        /// </summary>
        public uint wielderID;

        /// <summary>
        /// the potential equipment slots this object may be placed in
        /// </summary>
        public EquipMask validLocations;

        /// <summary>
        /// the actual equipment slots this object is currently placed in
        /// </summary>
        public EquipMask location;

        /// <summary>
        /// the parts of the body this object protects
        /// </summary>
        public CoverageMask priority;

        /// <summary>
        /// radar dot color
        /// </summary>
        public byte blipColor;

        /// <summary>
        /// radar type
        /// </summary>
        public byte radarEnum;

        /// <summary>
        /// TODO
        /// </summary>
        public float obviousDistance;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort vndwcid;

        /// <summary>
        /// the spell cast by this object
        /// </summary>
        public ushort spell;

        /// <summary>
        /// TODO
        /// </summary>
        public uint houseOwnerIID;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort physicsScript;

        /// <summary>
        /// the access control list for this dwelling object
        /// </summary>
        public RestrictionDB restrictions;

        /// <summary>
        /// the types of hooks this object may be placed on (-1 for hooks)
        /// </summary>
        public HookType hookType;

        /// <summary>
        /// what type of dwelling hook is this
        /// </summary>
        public HookType hookItemTypes;

        /// <summary>
        /// this player&#39;s monarch
        /// </summary>
        public uint monarch;

        /// <summary>
        /// icon overlay ResourceID (minus 0x06000000)
        /// </summary>
        public uint iconOverlay;

        /// <summary>
        /// the type of material this object is made of
        /// </summary>
        public MaterialType material;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            header = BinaryHelpers.ReadUInt32(buffer);
            name = BinaryHelpers.ReadString(buffer);
            weenieClassID = BinaryHelpers.ReadPackedDWORD(buffer);
            icon = BinaryHelpers.ReadPackedDWORD(buffer);
            type = (ObjectType)BinaryHelpers.ReadUInt32(buffer);
            bitfield = (ObjectDescriptionFlag)BinaryHelpers.ReadUInt32(buffer);
            if (((uint)header & 0x00000001) != 0) {
                pluralName = BinaryHelpers.ReadString(buffer);
            }
            if (((uint)header & 0x00000002) != 0) {
                itemsCapacity = BinaryHelpers.ReadByte(buffer);
            }
            if (((uint)header & 0x00000004) != 0) {
                containerCapacity = BinaryHelpers.ReadByte(buffer);
            }
            if (((uint)header & 0x00000008) != 0) {
                value = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00000010) != 0) {
                useability = (UsableType)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00000020) != 0) {
                useRadius = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)header & 0x00080000) != 0) {
                targetType = (ObjectType)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00000080) != 0) {
                effects = (IconHighlight)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00000100) != 0) {
                ammunitionType = (AmmoType)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00000200) != 0) {
                combatUse = (WieldType)BinaryHelpers.ReadByte(buffer);
            }
            if (((uint)header & 0x00000400) != 0) {
                structure = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00000800) != 0) {
                maxStructure = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00001000) != 0) {
                stackSize = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00002000) != 0) {
                maxStackSize = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00004000) != 0) {
                containerID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00008000) != 0) {
                wielderID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00010000) != 0) {
                validLocations = (EquipMask)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00020000) != 0) {
                location = (EquipMask)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00040000) != 0) {
                priority = (CoverageMask)BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x00100000) != 0) {
                blipColor = BinaryHelpers.ReadByte(buffer);
            }
            if (((uint)header & 0x00800000) != 0) {
                radarEnum = BinaryHelpers.ReadByte(buffer);
            }
            if (((uint)header & 0x01000000) != 0) {
                obviousDistance = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)header & 0x00200000) != 0) {
                vndwcid = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00400000) != 0) {
                spell = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x02000000) != 0) {
                houseOwnerIID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x08000000) != 0) {
                physicsScript = BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x04000000) != 0) {
                restrictions = new RestrictionDB();
                restrictions.ReadFromBuffer(buffer);
            }
            if (((uint)header & 0x10000000) != 0) {
                hookType = (HookType)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x20000000) != 0) {
                hookItemTypes = (HookType)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)header & 0x00000040) != 0) {
                monarch = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)header & 0x40000000) != 0) {
                iconOverlay = BinaryHelpers.ReadPackedDWORD(buffer);
            }
            if (((uint)header & 0x80000000) != 0) {
                material = (MaterialType)BinaryHelpers.ReadUInt32(buffer);
            }
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// Information related to a secure trade.
    /// </summary>
    public class Trade : IACDataType {
        /// <summary>
        /// ID of other participant in the trade
        /// </summary>
        public uint partner;

        /// <summary>
        /// Some kind of sequence
        /// </summary>
        public ulong stamp;

        /// <summary>
        /// Some kind of status for the trade TODO
        /// </summary>
        public uint status;

        /// <summary>
        /// ID of person who initiated the trade
        /// </summary>
        public uint initiator;

        /// <summary>
        /// Whether you accepted this trade
        /// </summary>
        public bool accepted;

        /// <summary>
        /// Whether the partner accepted this trade
        /// </summary>
        public bool pAccepted;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            partner = BinaryHelpers.ReadUInt32(buffer);
            stamp = BinaryHelpers.ReadUInt64(buffer);
            status = BinaryHelpers.ReadUInt32(buffer);
            initiator = BinaryHelpers.ReadUInt32(buffer);
            accepted = BinaryHelpers.ReadBool(buffer);
            pAccepted = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// A jump with sequences
    /// </summary>
    public class JumpPack : IACDataType {
        /// <summary>
        /// Power of jump?
        /// </summary>
        public float extent;

        /// <summary>
        /// Velocity data
        /// </summary>
        public Vector3 velocity;

        /// <summary>
        /// The instance sequence value for the object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// The server control sequence value for the object
        /// </summary>
        public ushort objectServerControlSequence;

        /// <summary>
        /// The teleport sequence value for the object
        /// </summary>
        public ushort objectTeleportSequence;

        /// <summary>
        /// The forced position sequence value for the object
        /// </summary>
        public ushort objectForcePositionSequence;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            extent = BinaryHelpers.ReadSingle(buffer);
            velocity = new Vector3();
            velocity.ReadFromBuffer(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            objectServerControlSequence = BinaryHelpers.ReadUInt16(buffer);
            objectTeleportSequence = BinaryHelpers.ReadUInt16(buffer);
            objectForcePositionSequence = BinaryHelpers.ReadUInt16(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// A set of data related to changing states with sequences
    /// </summary>
    public class MoveToStatePack : IACDataType {
        /// <summary>
        /// Raw motion data
        /// </summary>
        public RawMotionState rawMotionState;

        /// <summary>
        /// Position data
        /// </summary>
        public Position position;

        /// <summary>
        /// The instance sequence value for the object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// The server control sequence value for the object
        /// </summary>
        public ushort objectServerControlSequence;

        /// <summary>
        /// The teleport sequence value for the object
        /// </summary>
        public ushort objectTeleportSequence;

        /// <summary>
        /// The forced position sequence value for the object
        /// </summary>
        public ushort objectForcePositionSequence;

        /// <summary>
        /// Whether the player has contact with the ground, or if we are in longjump_mode(1 = contact, 2 = longjump_mode)
        /// </summary>
        public byte contact;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            rawMotionState = new RawMotionState();
            rawMotionState.ReadFromBuffer(buffer);
            position = new Position();
            position.ReadFromBuffer(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            objectServerControlSequence = BinaryHelpers.ReadUInt16(buffer);
            objectTeleportSequence = BinaryHelpers.ReadUInt16(buffer);
            objectForcePositionSequence = BinaryHelpers.ReadUInt16(buffer);
            contact = BinaryHelpers.ReadByte(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// Data related to the movement of the object sent from a client
    /// </summary>
    public class RawMotionState : IACDataType {
        /// <summary>
        /// Command ID
        /// </summary>
        public uint flags;

        /// <summary>
        /// Derived from flags. Sequence of the animation.
        /// </summary>
        public ushort commandListLength { get => (ushort)((flags >> 11) & 0xF8); }

        /// <summary>
        /// TODO
        /// </summary>
        public uint currentHoldkey;

        /// <summary>
        /// Current stance.  If not present, defaults to 0x3D (NonCombat)
        /// </summary>
        public StanceMode currentStyle;

        /// <summary>
        /// Command for our forward movement. If not present, defaults to 0x03 (Ready)
        /// </summary>
        public MovementCommand forwardCommand;

        /// <summary>
        /// Whether forward key is being held
        /// </summary>
        public uint forwardHoldkey;

        /// <summary>
        /// Forward movement speed. If not present, defaults to 1.0
        /// </summary>
        public float forwardSpeed;

        /// <summary>
        /// Command for our sidestep movememnt. If not present, defaults to 0x00
        /// </summary>
        public MovementCommand sidestepCommand;

        /// <summary>
        /// Whether sidestep key is being held
        /// </summary>
        public uint sidestepHoldkey;

        /// <summary>
        /// Sidestep movement speed. If not present, defaults to 1.0
        /// </summary>
        public float sidestepSpeed;

        /// <summary>
        /// Command for our turn movememnt. If not present, defaults to 0x00
        /// </summary>
        public MovementCommand turnCommand;

        /// <summary>
        /// Whether turn key is being held
        /// </summary>
        public uint turnHoldkey;

        /// <summary>
        /// Turn movement speed. If not present, defaults to 1.0
        /// </summary>
        public float turnSpeed;

        /// <summary>
        /// Vector collection data for the commands vector
        /// </summary>
        public class CommandsVItem {
            /// <summary>
            /// Command ID
            /// </summary>
            public Command commandID;

            /// <summary>
            /// Sequence of the animation.
            /// </summary>
            public ushort packedSequence;

            /// <summary>
            /// Derived from packedSequence. Sequence of the animation.
            /// </summary>
            public ushort serverActionSequence { get => (ushort)(packedSequence & 0x7FFF); }

            /// <summary>
            /// Derived from packedSequence. Whether command is autonomous
            /// </summary>
            public ushort autonomous { get => (ushort)((packedSequence >> 15) & 0x1); }

            /// <summary>
            /// Command speed
            /// </summary>
            public float speed;

        }

        /// <summary>
        /// TODO
        /// </summary>
        public List<CommandsVItem> commands = new List<CommandsVItem>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            flags = BinaryHelpers.ReadUInt32(buffer);
            if (((uint)flags & 0x00000001) != 0) {
                currentHoldkey = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000002) != 0) {
                currentStyle = (StanceMode)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x00000004) != 0) {
                forwardCommand = (MovementCommand)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x0000008) != 0) {
                forwardHoldkey = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000010) != 0) {
                forwardSpeed = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00000020) != 0) {
                sidestepCommand = (MovementCommand)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x00000040) != 0) {
                sidestepHoldkey = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000080) != 0) {
                sidestepSpeed = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00000100) != 0) {
                turnCommand = (MovementCommand)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x00000200) != 0) {
                turnHoldkey = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000400) != 0) {
                turnSpeed = BinaryHelpers.ReadSingle(buffer);
            }
            for (var i = 0; i < commandListLength; i++) {
                var commandID = (Command)BinaryHelpers.ReadUInt16(buffer);
                var packedSequence = BinaryHelpers.ReadUInt16(buffer);
                var speed = BinaryHelpers.ReadSingle(buffer);
                commands.Add(new CommandsVItem() {
                    commandID = commandID,
                    packedSequence = packedSequence,
                    speed = speed,
                });
            }
        }

    }

    /// <summary>
    /// An autonomous position with sequences
    /// </summary>
    public class AutonomousPositionPack : IACDataType {
        /// <summary>
        /// position
        /// </summary>
        public Position position;

        /// <summary>
        /// The instance sequence value for the object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// The server control sequence value for the object
        /// </summary>
        public ushort objectServerControlSequence;

        /// <summary>
        /// The teleport sequence value for the object
        /// </summary>
        public ushort objectTeleportSequence;

        /// <summary>
        /// The forced position sequence value for the object
        /// </summary>
        public ushort objectForcePositionSequence;

        /// <summary>
        /// Whether the player has contact with the ground
        /// </summary>
        public byte contact;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            position = new Position();
            position.ReadFromBuffer(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            objectServerControlSequence = BinaryHelpers.ReadUInt16(buffer);
            objectTeleportSequence = BinaryHelpers.ReadUInt16(buffer);
            objectForcePositionSequence = BinaryHelpers.ReadUInt16(buffer);
            contact = BinaryHelpers.ReadByte(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// A position with sequences
    /// </summary>
    public class PositionPack : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public PositionFlags flags;

        /// <summary>
        /// the location of the object in the world
        /// </summary>
        public Origin origin;

        /// <summary>
        /// TODO
        /// </summary>
        public float wQuat;

        /// <summary>
        /// TODO
        /// </summary>
        public float xQuat;

        /// <summary>
        /// TODO
        /// </summary>
        public float yQuat;

        /// <summary>
        /// TODO
        /// </summary>
        public float zQuat;

        /// <summary>
        /// TODO
        /// </summary>
        public Vector3 velocity;

        /// <summary>
        /// TODO
        /// </summary>
        public uint placementID;

        /// <summary>
        /// The instance sequence value for the object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// The position sequence value for the object
        /// </summary>
        public ushort objectPositionSequence;

        /// <summary>
        /// The teleport sequence value for the object
        /// </summary>
        public ushort objectTeleportSequence;

        /// <summary>
        /// The forced position sequence value for the object
        /// </summary>
        public ushort objectForcePositionSequence;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            flags = (PositionFlags)BinaryHelpers.ReadUInt32(buffer);
            origin = new Origin();
            origin.ReadFromBuffer(buffer);
            if ((((uint)flags ^ 0x00000078) & 0x00000008) != 0) {
                wQuat = BinaryHelpers.ReadSingle(buffer);
            }
            if ((((uint)flags ^ 0x00000078) & 0x00000010) != 0) {
                xQuat = BinaryHelpers.ReadSingle(buffer);
            }
            if ((((uint)flags ^ 0x00000078) & 0x00000020) != 0) {
                yQuat = BinaryHelpers.ReadSingle(buffer);
            }
            if ((((uint)flags ^ 0x00000078) & 0x00000040) != 0) {
                zQuat = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00000001) != 0) {
                velocity = new Vector3();
                velocity.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000002) != 0) {
                placementID = BinaryHelpers.ReadUInt32(buffer);
            }
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            objectPositionSequence = BinaryHelpers.ReadUInt16(buffer);
            objectTeleportSequence = BinaryHelpers.ReadUInt16(buffer);
            objectForcePositionSequence = BinaryHelpers.ReadUInt16(buffer);
        }

    }

    /// <summary>
    /// Data related to the movement and animation of the object
    /// </summary>
    public class MovementData : IACDataType {
        /// <summary>
        /// The movement sequence value for this object
        /// </summary>
        public ushort objectMovementSequence;

        /// <summary>
        /// The server control sequence value for the object
        /// </summary>
        public ushort objectServerControlSequence;

        /// <summary>
        /// 0x0 - server controlled, 0x1 - autonomous
        /// </summary>
        public ushort autonomous;

        /// <summary>
        /// Determines the type of movement that follows
        /// </summary>
        public MovementType movementType;

        /// <summary>
        /// Options for this movement (sticky, standing long jump)
        /// </summary>
        public MovementOption optionFlags;

        /// <summary>
        /// Current stance
        /// </summary>
        public StanceMode stance;

        /// <summary>
        /// Set of motion data
        /// </summary>
        public InterpertedMotionState state;

        /// <summary>
        /// object to stick to
        /// </summary>
        public uint stickyObject;

        /// <summary>
        /// The id of target that&#39;s being moved to
        /// </summary>
        public uint target;

        /// <summary>
        /// the location of the target in the world
        /// </summary>
        public Origin origin;

        /// <summary>
        /// Set of movement parameters
        /// </summary>
        public MoveToMovementParameters moveToParams;

        /// <summary>
        /// Run speed of the moving object
        /// </summary>
        public float myRunRate;

        /// <summary>
        /// Heading of the target to turn to, this is used instead of the desiredHeading in the parameters
        /// </summary>
        public float desiredHeading;

        /// <summary>
        /// Set of movement parameters
        /// </summary>
        public TurnToMovementParameters turnToParams;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectMovementSequence = BinaryHelpers.ReadUInt16(buffer);
            objectServerControlSequence = BinaryHelpers.ReadUInt16(buffer);
            autonomous = BinaryHelpers.ReadUInt16(buffer);
            movementType = (MovementType)BinaryHelpers.ReadByte(buffer);
            optionFlags = (MovementOption)BinaryHelpers.ReadByte(buffer);
            stance = (StanceMode)BinaryHelpers.ReadUInt16(buffer);
            switch ((int)movementType) {
                case 0x0000:
                    state = new InterpertedMotionState();
                    state.ReadFromBuffer(buffer);
                    if (((uint)optionFlags & 0x01) != 0) {
                        stickyObject = BinaryHelpers.ReadUInt32(buffer);
                    }
                    break;
                case 0x0006:
                    target = BinaryHelpers.ReadUInt32(buffer);
                    origin = new Origin();
                    origin.ReadFromBuffer(buffer);
                    moveToParams = new MoveToMovementParameters();
                    moveToParams.ReadFromBuffer(buffer);
                    myRunRate = BinaryHelpers.ReadSingle(buffer);
                    break;
                case 0x0007:
                    origin = new Origin();
                    origin.ReadFromBuffer(buffer);
                    moveToParams = new MoveToMovementParameters();
                    moveToParams.ReadFromBuffer(buffer);
                    myRunRate = BinaryHelpers.ReadSingle(buffer);
                    break;
                case 0x0008:
                    target = BinaryHelpers.ReadUInt32(buffer);
                    desiredHeading = BinaryHelpers.ReadSingle(buffer);
                    turnToParams = new TurnToMovementParameters();
                    turnToParams.ReadFromBuffer(buffer);
                    break;
                case 0x0009:
                    turnToParams = new TurnToMovementParameters();
                    turnToParams.ReadFromBuffer(buffer);
                    break;
            }
        }

    }

    /// <summary>
    /// Contains information for animations and general free motion
    /// </summary>
    public class InterpertedMotionState : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint flags;

        /// <summary>
        /// Derived from flags. 
        /// </summary>
        public uint commandListLength { get => (uint)((flags >> 7) & 0x7F); }

        /// <summary>
        /// Stance.  If not present, defaults to 0x3D (NonCombat)
        /// </summary>
        public StanceMode currentStyle;

        /// <summary>
        /// Command for our forward movement. If not present, defaults to 0x03 (Ready)
        /// </summary>
        public MovementCommand forwardCommand;

        /// <summary>
        /// Command for our sidestep movememnt. If not present, defaults to 0x00
        /// </summary>
        public MovementCommand sidestepCommand;

        /// <summary>
        /// Command for our turn movememnt. If not present, defaults to 0x00
        /// </summary>
        public MovementCommand turnCommand;

        /// <summary>
        /// Forward movement speed. If not present, defaults to 1.0
        /// </summary>
        public float forwardSpeed;

        /// <summary>
        /// Sidestep movement speed. If not present, defaults to 1.0
        /// </summary>
        public float sidestepSpeed;

        /// <summary>
        /// Turn movement speed. If not present, defaults to 1.0
        /// </summary>
        public float turnSpeed;

        /// <summary>
        /// Vector collection data for the commands vector
        /// </summary>
        public class CommandsVItem {
            /// <summary>
            /// Command ID
            /// </summary>
            public Command commandID;

            /// <summary>
            /// Sequence of the animation.  Note the MSB appears to be used for autonomous flag.  Therefore the max size of this member would be 1/2 a WORD.
            /// </summary>
            public ushort packedSequence;

            /// <summary>
            /// Derived from packedSequence. Sequence of the animation.
            /// </summary>
            public ushort serverActionSequence { get => (ushort)(packedSequence & 0x7FFF); }

            /// <summary>
            /// Derived from packedSequence. Seems to indicate the commmand is autonomous
            /// </summary>
            public ushort autonomous { get => (ushort)((packedSequence >> 15) & 0x1); }

            /// <summary>
            /// Command speed
            /// </summary>
            public float speed;

        }

        /// <summary>
        /// TODO
        /// </summary>
        public List<CommandsVItem> commands = new List<CommandsVItem>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            flags = BinaryHelpers.ReadUInt32(buffer);
            if (((uint)flags & 0x00000001) != 0) {
                currentStyle = (StanceMode)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x00000002) != 0) {
                forwardCommand = (MovementCommand)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x00000008) != 0) {
                sidestepCommand = (MovementCommand)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x00000020) != 0) {
                turnCommand = (MovementCommand)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x00000004) != 0) {
                forwardSpeed = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00000010) != 0) {
                sidestepSpeed = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00000040) != 0) {
                turnSpeed = BinaryHelpers.ReadSingle(buffer);
            }
            for (var i = 0; i < commandListLength; i++) {
                var commandID = (Command)BinaryHelpers.ReadUInt16(buffer);
                var packedSequence = BinaryHelpers.ReadUInt16(buffer);
                var speed = BinaryHelpers.ReadSingle(buffer);
                commands.Add(new CommandsVItem() {
                    commandID = commandID,
                    packedSequence = packedSequence,
                    speed = speed,
                });
            }
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// Set of movement parameters required for a MoveTo movement
    /// </summary>
    public class MoveToMovementParameters : IACDataType {
        /// <summary>
        /// bitmember of some options related to the motion (TODO needs further research)
        /// </summary>
        public uint bitmember;

        /// <summary>
        /// The distance to the given location
        /// </summary>
        public float distanceToObject;

        /// <summary>
        /// The minimum distance required for the movement
        /// </summary>
        public float minDistance;

        /// <summary>
        /// The distance at which the movement will fail
        /// </summary>
        public float failDistance;

        /// <summary>
        /// speed of animation
        /// </summary>
        public float animationSpeed;

        /// <summary>
        /// The distance from the location which determines whether you walk or run towards it.
        /// </summary>
        public float walkRunThreshold;

        /// <summary>
        /// Heading the object is turning to
        /// </summary>
        public float desiredHeading;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            bitmember = BinaryHelpers.ReadUInt32(buffer);
            distanceToObject = BinaryHelpers.ReadSingle(buffer);
            minDistance = BinaryHelpers.ReadSingle(buffer);
            failDistance = BinaryHelpers.ReadSingle(buffer);
            animationSpeed = BinaryHelpers.ReadSingle(buffer);
            walkRunThreshold = BinaryHelpers.ReadSingle(buffer);
            desiredHeading = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Set of movement parameters required for a TurnTo motion
    /// </summary>
    public class TurnToMovementParameters : IACDataType {
        /// <summary>
        /// bitmember of some options related to the motion (TODO needs further research)
        /// </summary>
        public uint bitmember;

        /// <summary>
        /// speed of animation
        /// </summary>
        public float animationSpeed;

        /// <summary>
        /// Heading the object is turning to
        /// </summary>
        public float desiredHeading;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            bitmember = BinaryHelpers.ReadUInt32(buffer);
            animationSpeed = BinaryHelpers.ReadSingle(buffer);
            desiredHeading = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// The ObjDesc structure defines an object&#39;s visual appearance.
    /// </summary>
    public class ObjDesc : IACDataType {
        /// <summary>
        /// always 0x11
        /// </summary>
        public byte version;

        /// <summary>
        /// the number of palettes associated with this object
        /// </summary>
        public byte paletteCount;

        /// <summary>
        /// the number of textures associated with this object
        /// </summary>
        public byte textureCount;

        /// <summary>
        /// the number of models associated with this object
        /// </summary>
        public byte modelCount;

        /// <summary>
        /// palette DataID (minus 0x04000000)
        /// </summary>
        public uint palette;

        /// <summary>
        /// TODO
        /// </summary>
        public List<Subpalette> subpalettes = new List<Subpalette>();

        /// <summary>
        /// TODO
        /// </summary>
        public List<TextureMapChange> tmChanges = new List<TextureMapChange>();

        /// <summary>
        /// TODO
        /// </summary>
        public List<AnimPartChange> apChanges = new List<AnimPartChange>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            version = BinaryHelpers.ReadByte(buffer);
            paletteCount = BinaryHelpers.ReadByte(buffer);
            textureCount = BinaryHelpers.ReadByte(buffer);
            modelCount = BinaryHelpers.ReadByte(buffer);
            if (paletteCount > 0) {
                palette = BinaryHelpers.ReadPackedDWORD(buffer);
            }
            for (var i = 0; i < paletteCount; i++) {
                var subpalette = new Subpalette();
                subpalette.ReadFromBuffer(buffer);
                subpalettes.Add(subpalette);
            }
            for (var i = 0; i < textureCount; i++) {
                var tmChange = new TextureMapChange();
                tmChange.ReadFromBuffer(buffer);
                tmChanges.Add(tmChange);
            }
            for (var i = 0; i < modelCount; i++) {
                var apChange = new AnimPartChange();
                apChange.ReadFromBuffer(buffer);
                apChanges.Add(apChange);
            }
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// Contains data for a subpalette
    /// </summary>
    public class Subpalette : IACDataType {
        /// <summary>
        /// palette DataID (minus 0x04000000)
        /// </summary>
        public uint palette;

        /// <summary>
        /// The number of palette entries to skip
        /// </summary>
        public byte offset;

        /// <summary>
        /// The number of palette entries to copy. This is multiplied by 8.  If it is 0, it defaults to 256*8.
        /// </summary>
        public byte numColors;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            palette = BinaryHelpers.ReadPackedDWORD(buffer);
            offset = BinaryHelpers.ReadByte(buffer);
            numColors = BinaryHelpers.ReadByte(buffer);
        }

    }

    /// <summary>
    /// Contains data for texture map changes
    /// </summary>
    public class TextureMapChange : IACDataType {
        /// <summary>
        /// the index of the model we are replacing the texture in
        /// </summary>
        public byte partIndex;

        /// <summary>
        /// texture DataID (minus 0x05000000)
        /// </summary>
        public uint oldTexID;

        /// <summary>
        /// texture DataID (minus 0x05000000)
        /// </summary>
        public uint newTexID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            partIndex = BinaryHelpers.ReadByte(buffer);
            oldTexID = BinaryHelpers.ReadPackedDWORD(buffer);
            newTexID = BinaryHelpers.ReadPackedDWORD(buffer);
        }

    }

    /// <summary>
    /// Contains data for animation part changes
    /// </summary>
    public class AnimPartChange : IACDataType {
        /// <summary>
        /// The index of the model
        /// </summary>
        public byte partIndex;

        /// <summary>
        /// model DataID (minus 0x01000000)
        /// </summary>
        public uint partID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            partIndex = BinaryHelpers.ReadByte(buffer);
            partID = BinaryHelpers.ReadPackedDWORD(buffer);
        }

    }

    /// <summary>
    /// Data for a character creation
    /// </summary>
    public class CharGenResult : IACDataType {
        /// <summary>
        /// Account name
        /// </summary>
        public string account;

        /// <summary>
        /// Always 1
        /// </summary>
        public uint one;

        /// <summary>
        /// TODO
        /// </summary>
        public HeritageGroup heritageGroup;

        /// <summary>
        /// TODO
        /// </summary>
        public Gender gender;

        /// <summary>
        /// TODO
        /// </summary>
        public uint eyesStrip;

        /// <summary>
        /// TODO
        /// </summary>
        public uint noseStrip;

        /// <summary>
        /// TODO
        /// </summary>
        public uint mouthStrip;

        /// <summary>
        /// TODO
        /// </summary>
        public uint hairColor;

        /// <summary>
        /// TODO
        /// </summary>
        public uint eyeColor;

        /// <summary>
        /// TODO
        /// </summary>
        public uint hairStyle;

        /// <summary>
        /// TODO
        /// </summary>
        public uint headgearStyle;

        /// <summary>
        /// TODO
        /// </summary>
        public uint headgearColor;

        /// <summary>
        /// TODO
        /// </summary>
        public uint shirtStyle;

        /// <summary>
        /// TODO
        /// </summary>
        public uint shirtColor;

        /// <summary>
        /// TODO
        /// </summary>
        public uint trousersStyle;

        /// <summary>
        /// TODO
        /// </summary>
        public uint trousersColor;

        /// <summary>
        /// TODO
        /// </summary>
        public uint footwearStyle;

        /// <summary>
        /// TODO
        /// </summary>
        public uint footwearColor;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong skinShade;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong hairShade;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong headgearShade;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong shirtShade;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong trousersShade;

        /// <summary>
        /// TODO
        /// </summary>
        public ulong footwearShade;

        /// <summary>
        /// TODO
        /// </summary>
        public uint templateNum;

        /// <summary>
        /// TODO
        /// </summary>
        public uint strength;

        /// <summary>
        /// TODO
        /// </summary>
        public uint endurance;

        /// <summary>
        /// TODO
        /// </summary>
        public uint coordination;

        /// <summary>
        /// TODO
        /// </summary>
        public uint quickness;

        /// <summary>
        /// TODO
        /// </summary>
        public uint focus;

        /// <summary>
        /// TODO
        /// </summary>
        public uint self;

        /// <summary>
        /// TODO
        /// </summary>
        public uint slot;

        /// <summary>
        /// TODO
        /// </summary>
        public uint classID;

        /// <summary>
        /// TODO
        /// </summary>
        public uint numSkills;

        /// <summary>
        /// TODO
        /// </summary>
        public List<SkillState> skills = new List<SkillState>();

        /// <summary>
        /// TODO
        /// </summary>
        public string name;

        /// <summary>
        /// TODO
        /// </summary>
        public uint startArea;

        /// <summary>
        /// TODO
        /// </summary>
        public uint isAdmin;

        /// <summary>
        /// TODO
        /// </summary>
        public uint isEnvoy;

        /// <summary>
        /// Seems to be the total of heritageGroup, gender, eyesStrip, noseStrip, mouthStrip, hairColor, eyeColor, hairStyle, headgearStyle, shirtStyle, trousersStyle, footwearStyle, templateNum, strength, endurance, coordination, quickness, focus, self. Perhaps used for some kind of validation?
        /// </summary>
        public uint validation;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            account = BinaryHelpers.ReadString(buffer);
            one = BinaryHelpers.ReadUInt32(buffer);
            heritageGroup = (HeritageGroup)BinaryHelpers.ReadByte(buffer);
            gender = (Gender)BinaryHelpers.ReadByte(buffer);
            eyesStrip = BinaryHelpers.ReadUInt32(buffer);
            noseStrip = BinaryHelpers.ReadUInt32(buffer);
            mouthStrip = BinaryHelpers.ReadUInt32(buffer);
            hairColor = BinaryHelpers.ReadUInt32(buffer);
            eyeColor = BinaryHelpers.ReadUInt32(buffer);
            hairStyle = BinaryHelpers.ReadUInt32(buffer);
            headgearStyle = BinaryHelpers.ReadUInt32(buffer);
            headgearColor = BinaryHelpers.ReadUInt32(buffer);
            shirtStyle = BinaryHelpers.ReadUInt32(buffer);
            shirtColor = BinaryHelpers.ReadUInt32(buffer);
            trousersStyle = BinaryHelpers.ReadUInt32(buffer);
            trousersColor = BinaryHelpers.ReadUInt32(buffer);
            footwearStyle = BinaryHelpers.ReadUInt32(buffer);
            footwearColor = BinaryHelpers.ReadUInt32(buffer);
            skinShade = BinaryHelpers.ReadUInt64(buffer);
            hairShade = BinaryHelpers.ReadUInt64(buffer);
            headgearShade = BinaryHelpers.ReadUInt64(buffer);
            shirtShade = BinaryHelpers.ReadUInt64(buffer);
            trousersShade = BinaryHelpers.ReadUInt64(buffer);
            footwearShade = BinaryHelpers.ReadUInt64(buffer);
            templateNum = BinaryHelpers.ReadUInt32(buffer);
            strength = BinaryHelpers.ReadUInt32(buffer);
            endurance = BinaryHelpers.ReadUInt32(buffer);
            coordination = BinaryHelpers.ReadUInt32(buffer);
            quickness = BinaryHelpers.ReadUInt32(buffer);
            focus = BinaryHelpers.ReadUInt32(buffer);
            self = BinaryHelpers.ReadUInt32(buffer);
            slot = BinaryHelpers.ReadUInt32(buffer);
            classID = BinaryHelpers.ReadUInt32(buffer);
            numSkills = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < numSkills; i++) {
                var skillAdvancementClass = (SkillState)BinaryHelpers.ReadUInt32(buffer);
                skills.Add(skillAdvancementClass);
            }
            name = BinaryHelpers.ReadString(buffer);
            startArea = BinaryHelpers.ReadUInt32(buffer);
            isAdmin = BinaryHelpers.ReadUInt32(buffer);
            isEnvoy = BinaryHelpers.ReadUInt32(buffer);
            validation = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Basic information for a character used at the Login screen
    /// </summary>
    public class CharacterIdentity : IACDataType {
        /// <summary>
        /// The character ID for this entry.
        /// </summary>
        public uint gid;

        /// <summary>
        /// The name of this character.
        /// </summary>
        public string name;

        /// <summary>
        /// When 0, this character is not being deleted (not shown crossed out). Otherwise, it&#39;s a countdown timer in the number of seconds until the character is submitted for deletion.
        /// </summary>
        public uint secondsGreyedOut;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            gid = BinaryHelpers.ReadUInt32(buffer);
            name = BinaryHelpers.ReadString(buffer);
            secondsGreyedOut = BinaryHelpers.ReadUInt32(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// The PhysicsDesc structure defines an object&#39;s physical behavior.
    /// </summary>
    public class PhysicsDesc : IACDataType {
        /// <summary>
        /// physics data flags
        /// </summary>
        public uint flags;

        /// <summary>
        /// The current physics state for the object
        /// </summary>
        public PhysicsState state;

        /// <summary>
        /// the number of BYTEs in the following movement buffer
        /// </summary>
        public uint movementByteCount;

        /// <summary>
        /// The movement buffer for this object defining its initial movement state
        /// </summary>
        public List<byte> bytes = new List<byte>();

        /// <summary>
        /// Whether the movement is autonomous (0 for no, 1 for yes).  NOTE that this is only present if movementByteCount &gt; 0
        /// </summary>
        public bool autonomous;

        /// <summary>
        /// The current animation frame.  NOTE this can only be present if 0x00010000 is not set
        /// </summary>
        public uint animationFrame;

        /// <summary>
        /// object position
        /// </summary>
        public Position position;

        /// <summary>
        /// motion table id for this object
        /// </summary>
        public uint motionTableID;

        /// <summary>
        /// sound table id for this object
        /// </summary>
        public uint soundTableID;

        /// <summary>
        /// physics script table id for this object
        /// </summary>
        public uint physicsScriptTableID;

        /// <summary>
        /// setup table id for this object
        /// </summary>
        public uint setupTableID;

        /// <summary>
        /// the creature equipping this object
        /// </summary>
        public uint parent;

        /// <summary>
        /// the slot in which this object is equipped, referenced in the Setup table of the dats
        /// </summary>
        public uint locationID;

        /// <summary>
        /// the number of items equipped by this creature
        /// </summary>
        public uint numChildren;

        /// <summary>
        /// Vector collection data for the children vector
        /// </summary>
        public class ChildrenVItem {
            /// <summary>
            /// TODO
            /// </summary>
            public uint itemID;

            /// <summary>
            /// the slot in which this object is equipped, referenced in the Setup table of the dats
            /// </summary>
            public uint locationID;

        }

        /// <summary>
        /// TODO
        /// </summary>
        public List<ChildrenVItem> children = new List<ChildrenVItem>();

        /// <summary>
        /// the size of this object
        /// </summary>
        public float scale;

        /// <summary>
        /// TODO
        /// </summary>
        public float friction;

        /// <summary>
        /// TODO
        /// </summary>
        public float elasticity;

        /// <summary>
        /// TODO
        /// </summary>
        public float translucency;

        /// <summary>
        /// velocity vector x component
        /// </summary>
        public float velocityX;

        /// <summary>
        /// velocity vector y component
        /// </summary>
        public float velocityY;

        /// <summary>
        /// velocity vector z component
        /// </summary>
        public float velocityZ;

        /// <summary>
        /// acceleration vector x component
        /// </summary>
        public float accelerationX;

        /// <summary>
        /// acceleration vector y component
        /// </summary>
        public float accelerationY;

        /// <summary>
        /// acceleration vector z component
        /// </summary>
        public float accelerationZ;

        /// <summary>
        /// omega vector x component (rotation)
        /// </summary>
        public float omegaX;

        /// <summary>
        /// omega vector y component (rotation)
        /// </summary>
        public float omegaY;

        /// <summary>
        /// omega vector z component (rotation)
        /// </summary>
        public float omegaZ;

        /// <summary>
        /// TODO
        /// </summary>
        public uint defaultScript;

        /// <summary>
        /// TODO
        /// </summary>
        public float defaultScriptIntensity;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort objectPositionSequence;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort objectMovementSequence;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort objectStateSequence;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort objectVectorSequence;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort objectTeleportSequence;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort objectServerControlSequence;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort objectForcePositionSequence;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort objectVisualDescSequence;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            flags = BinaryHelpers.ReadUInt32(buffer);
            state = (PhysicsState)BinaryHelpers.ReadUInt32(buffer);
            if (((uint)flags & 0x00010000) != 0) {
                movementByteCount = BinaryHelpers.ReadUInt32(buffer);
                if (movementByteCount > 0) {
                    for (var i = 0; i < movementByteCount; i++) {
                        var data = BinaryHelpers.ReadByte(buffer);
                        bytes.Add(data);
                    }
                }
                autonomous = BinaryHelpers.ReadBool(buffer);
            }
            if (((uint)flags & 0x00020000) != 0) {
                animationFrame = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00008000) != 0) {
                position = new Position();
                position.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000002) != 0) {
                motionTableID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000800) != 0) {
                soundTableID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00001000) != 0) {
                physicsScriptTableID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000001) != 0) {
                setupTableID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000020) != 0) {
                parent = BinaryHelpers.ReadUInt32(buffer);
                locationID = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000040) != 0) {
                numChildren = BinaryHelpers.ReadUInt32(buffer);
                for (var i = 0; i < numChildren; i++) {
                    var itemID = BinaryHelpers.ReadUInt32(buffer);
                    var locationID = BinaryHelpers.ReadUInt32(buffer);
                    children.Add(new ChildrenVItem() {
                        itemID = itemID,
                        locationID = locationID,
                    });
                }
            }
            if (((uint)flags & 0x00000080) != 0) {
                scale = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00000100) != 0) {
                friction = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00000200) != 0) {
                elasticity = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00040000) != 0) {
                translucency = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00000004) != 0) {
                velocityX = BinaryHelpers.ReadSingle(buffer);
                velocityY = BinaryHelpers.ReadSingle(buffer);
                velocityZ = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00000008) != 0) {
                accelerationX = BinaryHelpers.ReadSingle(buffer);
                accelerationY = BinaryHelpers.ReadSingle(buffer);
                accelerationZ = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00000010) != 0) {
                omegaX = BinaryHelpers.ReadSingle(buffer);
                omegaY = BinaryHelpers.ReadSingle(buffer);
                omegaZ = BinaryHelpers.ReadSingle(buffer);
            }
            if (((uint)flags & 0x00002000) != 0) {
                defaultScript = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00004000) != 0) {
                defaultScriptIntensity = BinaryHelpers.ReadSingle(buffer);
            }
            objectPositionSequence = BinaryHelpers.ReadUInt16(buffer);
            objectMovementSequence = BinaryHelpers.ReadUInt16(buffer);
            objectStateSequence = BinaryHelpers.ReadUInt16(buffer);
            objectVectorSequence = BinaryHelpers.ReadUInt16(buffer);
            objectTeleportSequence = BinaryHelpers.ReadUInt16(buffer);
            objectServerControlSequence = BinaryHelpers.ReadUInt16(buffer);
            objectForcePositionSequence = BinaryHelpers.ReadUInt16(buffer);
            objectVisualDescSequence = BinaryHelpers.ReadUInt16(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class AdminAccountData : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public string accountName;

        /// <summary>
        /// TODO
        /// </summary>
        public uint bookieID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            accountName = BinaryHelpers.ReadString(buffer);
            bookieID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class AdminPlayerData : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public string name;

        /// <summary>
        /// TODO
        /// </summary>
        public uint bookieID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            name = BinaryHelpers.ReadString(buffer);
            bookieID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class VendorProfile : IACDataType {
        /// <summary>
        /// the categories of items the merchant will buy
        /// </summary>
        public ObjectType itemTypes;

        /// <summary>
        /// the lowest value of an item the merchant will buy
        /// </summary>
        public uint minValue;

        /// <summary>
        /// the highest value of an item the merchant will buy
        /// </summary>
        public uint maxValue;

        /// <summary>
        /// TODO
        /// </summary>
        public uint magic;

        /// <summary>
        /// the merchant&#39;s buy rate
        /// </summary>
        public float buyPrice;

        /// <summary>
        /// the merchant&#39;s sell rate
        /// </summary>
        public float sellPrice;

        /// <summary>
        /// wcid of currency
        /// </summary>
        public uint tradeID;

        /// <summary>
        /// amount of currency player has
        /// </summary>
        public uint tradeNum;

        /// <summary>
        /// name of currency
        /// </summary>
        public string tradeName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            itemTypes = (ObjectType)BinaryHelpers.ReadUInt32(buffer);
            minValue = BinaryHelpers.ReadUInt32(buffer);
            maxValue = BinaryHelpers.ReadUInt32(buffer);
            magic = BinaryHelpers.ReadUInt32(buffer);
            buyPrice = BinaryHelpers.ReadSingle(buffer);
            sellPrice = BinaryHelpers.ReadSingle(buffer);
            tradeID = BinaryHelpers.ReadUInt32(buffer);
            tradeNum = BinaryHelpers.ReadUInt32(buffer);
            tradeName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class ArmorProfile : IACDataType {
        /// <summary>
        /// relative protection against slashing damage (multiply by AL for actual protection)
        /// </summary>
        public float protSlashing;

        /// <summary>
        /// relative protection against piercing damage (multiply by AL for actual protection)
        /// </summary>
        public float protPiercing;

        /// <summary>
        /// relative protection against bludgeoning damage (multiply by AL for actual protection)
        /// </summary>
        public float protBludgeoning;

        /// <summary>
        /// relative protection against cold damage (multiply by AL for actual protection)
        /// </summary>
        public float protCold;

        /// <summary>
        /// relative protection against fire damage (multiply by AL for actual protection)
        /// </summary>
        public float protFire;

        /// <summary>
        /// relative protection against acid damage (multiply by AL for actual protection)
        /// </summary>
        public float protAcid;

        /// <summary>
        /// relative protection against nether damage (multiply by AL for actual protection)
        /// </summary>
        public float protNether;

        /// <summary>
        /// relative protection against lightning damage (multiply by AL for actual protection)
        /// </summary>
        public float protLightning;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            protSlashing = BinaryHelpers.ReadSingle(buffer);
            protPiercing = BinaryHelpers.ReadSingle(buffer);
            protBludgeoning = BinaryHelpers.ReadSingle(buffer);
            protCold = BinaryHelpers.ReadSingle(buffer);
            protFire = BinaryHelpers.ReadSingle(buffer);
            protAcid = BinaryHelpers.ReadSingle(buffer);
            protNether = BinaryHelpers.ReadSingle(buffer);
            protLightning = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class CreatureAppraisalProfile : IACDataType {
        /// <summary>
        /// These Flags indication which members will be available for assess.
        /// </summary>
        public uint flags;

        /// <summary>
        /// current health
        /// </summary>
        public uint health;

        /// <summary>
        /// maximum health
        /// </summary>
        public uint healthMax;

        /// <summary>
        /// strength
        /// </summary>
        public uint strength;

        /// <summary>
        /// endurance
        /// </summary>
        public uint endurance;

        /// <summary>
        /// quickness
        /// </summary>
        public uint quickness;

        /// <summary>
        /// coordination
        /// </summary>
        public uint coordination;

        /// <summary>
        /// focus
        /// </summary>
        public uint focus;

        /// <summary>
        /// self
        /// </summary>
        public uint self;

        /// <summary>
        /// current stamina
        /// </summary>
        public uint stamina;

        /// <summary>
        /// current mana
        /// </summary>
        public uint mana;

        /// <summary>
        /// maximum stamina
        /// </summary>
        public uint staminaMax;

        /// <summary>
        /// maximum mana
        /// </summary>
        public uint manaMax;

        /// <summary>
        /// highlight enable bitmask: 0=no, 1=yes
        /// </summary>
        public AttributeMask attrHighlight;

        /// <summary>
        /// highlight color bitmask: 0=red, 1=green
        /// </summary>
        public AttributeMask attrColor;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            flags = BinaryHelpers.ReadUInt32(buffer);
            health = BinaryHelpers.ReadUInt32(buffer);
            healthMax = BinaryHelpers.ReadUInt32(buffer);
            if (((uint)flags & 0x00000008) != 0) {
                strength = BinaryHelpers.ReadUInt32(buffer);
                endurance = BinaryHelpers.ReadUInt32(buffer);
                quickness = BinaryHelpers.ReadUInt32(buffer);
                coordination = BinaryHelpers.ReadUInt32(buffer);
                focus = BinaryHelpers.ReadUInt32(buffer);
                self = BinaryHelpers.ReadUInt32(buffer);
                stamina = BinaryHelpers.ReadUInt32(buffer);
                mana = BinaryHelpers.ReadUInt32(buffer);
                staminaMax = BinaryHelpers.ReadUInt32(buffer);
                manaMax = BinaryHelpers.ReadUInt32(buffer);
            }
            if (((uint)flags & 0x00000001) != 0) {
                attrHighlight = (AttributeMask)BinaryHelpers.ReadUInt16(buffer);
                attrColor = (AttributeMask)BinaryHelpers.ReadUInt16(buffer);
            }
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class WeaponProfile : IACDataType {
        /// <summary>
        /// the type of damage done by the weapon
        /// </summary>
        public DamageType damageType;

        /// <summary>
        /// the speed of the weapon
        /// </summary>
        public uint weaponTime;

        /// <summary>
        /// the skill used by the weapon (-1 if none)
        /// </summary>
        public SkillID weaponSkill;

        /// <summary>
        /// the maximum damage done by the weapon
        /// </summary>
        public uint weaponDamage;

        /// <summary>
        /// the maximum damage variance of the weapon
        /// </summary>
        public double damageVariance;

        /// <summary>
        /// the damage modifier of the weapon
        /// </summary>
        public double damageMod;

        /// <summary>
        /// TODO
        /// </summary>
        public double weaponLength;

        /// <summary>
        /// the power of the weapon (this affects range)
        /// </summary>
        public double maxVelocity;

        /// <summary>
        /// the attack skill bonus of the weapon
        /// </summary>
        public double weaponOffense;

        /// <summary>
        /// TODO
        /// </summary>
        public uint weaponMaxVelocityEstimated;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            damageType = (DamageType)BinaryHelpers.ReadUInt32(buffer);
            weaponTime = BinaryHelpers.ReadUInt32(buffer);
            weaponSkill = (SkillID)BinaryHelpers.ReadUInt32(buffer);
            weaponDamage = BinaryHelpers.ReadUInt32(buffer);
            damageVariance = BinaryHelpers.ReadDouble(buffer);
            damageMod = BinaryHelpers.ReadDouble(buffer);
            weaponLength = BinaryHelpers.ReadDouble(buffer);
            maxVelocity = BinaryHelpers.ReadDouble(buffer);
            weaponOffense = BinaryHelpers.ReadDouble(buffer);
            weaponMaxVelocityEstimated = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class HookAppraisalProfile : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public HookAppraisalFlags hookBitfield;

        /// <summary>
        /// TODO
        /// </summary>
        public uint hookValidLocations;

        /// <summary>
        /// TODO
        /// </summary>
        public AmmoType hookAmmoType;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            hookBitfield = (HookAppraisalFlags)BinaryHelpers.ReadUInt32(buffer);
            hookValidLocations = BinaryHelpers.ReadUInt32(buffer);
            hookAmmoType = (AmmoType)BinaryHelpers.ReadUInt16(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class SquelchDB : IACDataType {
        /// <summary>
        /// Account name and 
        /// </summary>
        public PackableHashTable<string, uint> accountHash;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableHashTable<uint, SquelchInfo> characterHash;

        /// <summary>
        /// Global squelch information
        /// </summary>
        public SquelchInfo globalInfo;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            accountHash = new PackableHashTable<string, uint>();
            accountHash.ReadFromBuffer(buffer);
            characterHash = new PackableHashTable<uint, SquelchInfo>();
            characterHash.ReadFromBuffer(buffer);
            globalInfo = new SquelchInfo();
            globalInfo.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set of information related to a squelch entry
    /// </summary>
    public class SquelchInfo : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<LogTextType> filters;

        /// <summary>
        /// the name of the squelched player
        /// </summary>
        public string name;

        /// <summary>
        /// Whether this squelch applies to the entire account
        /// </summary>
        public bool account;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            filters = new PackableList<LogTextType>();
            filters.ReadFromBuffer(buffer);
            name = BinaryHelpers.ReadString(buffer);
            account = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Set of information related to purchasing a housing
    /// </summary>
    public class HouseProfile : IACDataType {
        /// <summary>
        /// the number associated with this dwelling
        /// </summary>
        public uint dwellingID;

        /// <summary>
        /// the object ID of the the current owner
        /// </summary>
        public uint ownerID;

        /// <summary>
        /// TODO
        /// </summary>
        public uint bitmask;

        /// <summary>
        /// the level requirement to purchase this dwelling (-1 if no requirement)
        /// </summary>
        public int minLevel;

        /// <summary>
        /// TODO
        /// </summary>
        public int maxLevel;

        /// <summary>
        /// the rank requirement to purchase this dwelling (-1 if no requirement)
        /// </summary>
        public int minAllegRank;

        /// <summary>
        /// TODO
        /// </summary>
        public int maxAllegRank;

        /// <summary>
        /// TODO
        /// </summary>
        public bool maintenanceFree;

        /// <summary>
        /// the type of dwelling (1=cottage, 2=villa, 3=mansion, 4=apartment)
        /// </summary>
        public HouseType type;

        /// <summary>
        /// the name of the current owner
        /// </summary>
        public string ownerName;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<HousePayment> buy;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<HousePayment> rent;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            dwellingID = BinaryHelpers.ReadUInt32(buffer);
            ownerID = BinaryHelpers.ReadUInt32(buffer);
            bitmask = BinaryHelpers.ReadUInt32(buffer);
            minLevel = BinaryHelpers.ReadInt32(buffer);
            maxLevel = BinaryHelpers.ReadInt32(buffer);
            minAllegRank = BinaryHelpers.ReadInt32(buffer);
            maxAllegRank = BinaryHelpers.ReadInt32(buffer);
            maintenanceFree = BinaryHelpers.ReadBool(buffer);
            type = (HouseType)BinaryHelpers.ReadUInt32(buffer);
            ownerName = BinaryHelpers.ReadString(buffer);
            buy = new PackableList<HousePayment>();
            buy.ReadFromBuffer(buffer);
            rent = new PackableList<HousePayment>();
            rent.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// The HousePayment structure contains information about a house purchase or maintenance item.
    /// </summary>
    public class HousePayment : IACDataType {
        /// <summary>
        /// the quantity required
        /// </summary>
        public uint num;

        /// <summary>
        /// the quantity paid
        /// </summary>
        public uint paid;

        /// <summary>
        /// the item&#39;s object type
        /// </summary>
        public uint wcid;

        /// <summary>
        /// the name of this item
        /// </summary>
        public string name;

        /// <summary>
        /// the plural name of this item (if not specified, use &lt;name&gt; followed by &#39;s&#39; or &#39;es&#39;)
        /// </summary>
        public string pname;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            num = BinaryHelpers.ReadUInt32(buffer);
            paid = BinaryHelpers.ReadUInt32(buffer);
            wcid = BinaryHelpers.ReadUInt32(buffer);
            name = BinaryHelpers.ReadString(buffer);
            pname = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Set of information related to owning a housing
    /// </summary>
    public class HouseData : IACDataType {
        /// <summary>
        /// when the house was purchased (Unix timestamp)
        /// </summary>
        public uint buyTime;

        /// <summary>
        /// when the current maintenance period began (Unix timestamp)
        /// </summary>
        public uint rentTime;

        /// <summary>
        /// the type of house (1=cottage, 2=villa, 3=mansion, 4=apartment)
        /// </summary>
        public HouseType type;

        /// <summary>
        /// indicates maintenance is free this period, I assume admin controlled
        /// </summary>
        public bool maintenanceFree;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<HousePayment> buy;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<HousePayment> rent;

        /// <summary>
        /// house position
        /// </summary>
        public Position position;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            buyTime = BinaryHelpers.ReadUInt32(buffer);
            rentTime = BinaryHelpers.ReadUInt32(buffer);
            type = (HouseType)BinaryHelpers.ReadUInt32(buffer);
            maintenanceFree = BinaryHelpers.ReadBool(buffer);
            buy = new PackableList<HousePayment>();
            buy.ReadFromBuffer(buffer);
            rent = new PackableList<HousePayment>();
            rent.ReadFromBuffer(buffer);
            position = new Position();
            position.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set of information related to house access
    /// </summary>
    public class HAR : IACDataType {
        /// <summary>
        /// 0x10000002, seems to be some kind of version. Older version started with bitmask, so starting with 0x10000000 allows them to determine if this is V1 or V2.  The latter half appears to indicate wheither there is a roommate list or not.
        /// </summary>
        public uint version;

        /// <summary>
        /// 0 is private house, 1 = open to public
        /// </summary>
        public uint bitmask;

        /// <summary>
        /// populated when any allegiance access is specified
        /// </summary>
        public uint monarchID;

        /// <summary>
        /// Set of guests with their ID as the key and some additional info for them
        /// </summary>
        public PackableHashTable<uint, GuestInfo> guestList;

        /// <summary>
        /// List that has the ID&#39;s of your roommates
        /// </summary>
        public PList<uint> roomMateList;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            version = BinaryHelpers.ReadUInt32(buffer);
            bitmask = BinaryHelpers.ReadUInt32(buffer);
            monarchID = BinaryHelpers.ReadUInt32(buffer);
            guestList = new PackableHashTable<uint, GuestInfo>();
            guestList.ReadFromBuffer(buffer);
            roomMateList = new PList<uint>();
            roomMateList.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set of information related to a house guest
    /// </summary>
    public class GuestInfo : IACDataType {
        /// <summary>
        /// 0 is just access to house, 1 = access to storage
        /// </summary>
        public bool itemStoragePermission;

        /// <summary>
        /// Name of the guest
        /// </summary>
        public string guestName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            itemStoragePermission = BinaryHelpers.ReadBool(buffer);
            guestName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Set of information related to a chess game move
    /// </summary>
    public class GameMoveData : IACDataType {
        /// <summary>
        /// Type of move
        /// </summary>
        public int type;

        /// <summary>
        /// Player making the move
        /// </summary>
        public uint playerID;

        /// <summary>
        /// Team making this move
        /// </summary>
        public int team;

        /// <summary>
        /// ID of piece being moved
        /// </summary>
        public int idPieceToMove;

        /// <summary>
        /// TODO
        /// </summary>
        public int yGrid;

        /// <summary>
        /// x position to move the piece
        /// </summary>
        public int xTo;

        /// <summary>
        /// y position to move the piece
        /// </summary>
        public int yTo;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            type = BinaryHelpers.ReadInt32(buffer);
            playerID = BinaryHelpers.ReadUInt32(buffer);
            team = BinaryHelpers.ReadInt32(buffer);
            switch ((int)type) {
                case 0x4:
                    idPieceToMove = BinaryHelpers.ReadInt32(buffer);
                    yGrid = BinaryHelpers.ReadInt32(buffer);
                    break;
                case 0x5:
                    idPieceToMove = BinaryHelpers.ReadInt32(buffer);
                    yGrid = BinaryHelpers.ReadInt32(buffer);
                    xTo = BinaryHelpers.ReadInt32(buffer);
                    yTo = BinaryHelpers.ReadInt32(buffer);
                    break;
                case 0x6:
                    idPieceToMove = BinaryHelpers.ReadInt32(buffer);
                    break;
            }
        }

    }

    /// <summary>
    /// Set of information related to a salvage operation
    /// </summary>
    public class SalvageOperationsResultData : IACDataType {
        /// <summary>
        /// Which skill was used for the salvaging action
        /// </summary>
        public SkillID skillUsed;

        /// <summary>
        /// Set of items that could not be salvaged
        /// </summary>
        public PackableList<uint> notSalvagable;

        /// <summary>
        /// Set of salvage returned
        /// </summary>
        public PackableList<SalvageResult> salvageResults;

        /// <summary>
        /// Amount of units due to your Ciandra&#39;s Fortune augmentation
        /// </summary>
        public int augBonus;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            skillUsed = (SkillID)BinaryHelpers.ReadUInt32(buffer);
            notSalvagable = new PackableList<uint>();
            notSalvagable.ReadFromBuffer(buffer);
            salvageResults = new PackableList<SalvageResult>();
            salvageResults.ReadFromBuffer(buffer);
            augBonus = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Set of information related to a salvage of an item
    /// </summary>
    public class SalvageResult : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public MaterialType material;

        /// <summary>
        /// TODO
        /// </summary>
        public double workmanship;

        /// <summary>
        /// TODO
        /// </summary>
        public uint units;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            material = (MaterialType)BinaryHelpers.ReadUInt32(buffer);
            workmanship = BinaryHelpers.ReadDouble(buffer);
            units = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set of information for a fellowship
    /// </summary>
    public class Fellowship : IACDataType {
        /// <summary>
        /// Set of fellowship members with their ID as the key and some additional info for them
        /// </summary>
        public PackableHashTable<uint, Fellow> fellowshipTable;

        /// <summary>
        /// the fellowship name
        /// </summary>
        public string name;

        /// <summary>
        /// the object ID of the fellowship leader
        /// </summary>
        public uint leader;

        /// <summary>
        /// XP sharing: 0=no, 1=yes
        /// </summary>
        public bool shareXp;

        /// <summary>
        /// Even XP sharing: 0=no, 1=yes
        /// </summary>
        public bool evenXpSplit;

        /// <summary>
        /// Open fellowship: 0=no, 1=yes
        /// </summary>
        public bool openFellow;

        /// <summary>
        /// Locked fellowship: 0=no, 1=yes
        /// </summary>
        public bool locked;

        /// <summary>
        /// I suspect this is a list of recently disconnected fellows which can be reinvited, even in locked fellowship
        /// </summary>
        public PackableHashTable<uint, int> fellowsDeparted;

        /// <summary>
        /// Some kind of additional table structure, it is not read by the client.  Appears to be related to some fellowship wide flag data, such as for Colloseum
        /// </summary>
        public ushort unknownCount;

        /// <summary>
        /// TODO
        /// </summary>
        public ushort unknownTableSize;

        /// <summary>
        /// Vector collection data for the unknownTable vector
        /// </summary>
        public class UnknownTableVItem {
            /// <summary>
            /// Identifies the quest/lock, such as AccessColosseum
            /// </summary>
            public string key;

            /// <summary>
            /// Always 0 in captures so far
            /// </summary>
            public uint unknownValue1;

            /// <summary>
            /// Value varies. May be 2 WORDs
            /// </summary>
            public uint unknownValue2;

            /// <summary>
            /// Appears to be some kind of timestamp
            /// </summary>
            public uint unknownValue3;

            /// <summary>
            /// Value stays constant at least for one occurence
            /// </summary>
            public uint unknownValue4;

            /// <summary>
            /// Always 1 in captures so far
            /// </summary>
            public uint unknownValue5;

        }

        /// <summary>
        /// TODO
        /// </summary>
        public List<UnknownTableVItem> unknownTable = new List<UnknownTableVItem>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            fellowshipTable = new PackableHashTable<uint, Fellow>();
            fellowshipTable.ReadFromBuffer(buffer);
            name = BinaryHelpers.ReadString(buffer);
            leader = BinaryHelpers.ReadUInt32(buffer);
            shareXp = BinaryHelpers.ReadBool(buffer);
            evenXpSplit = BinaryHelpers.ReadBool(buffer);
            openFellow = BinaryHelpers.ReadBool(buffer);
            locked = BinaryHelpers.ReadBool(buffer);
            fellowsDeparted = new PackableHashTable<uint, int>();
            fellowsDeparted.ReadFromBuffer(buffer);
            unknownCount = BinaryHelpers.ReadUInt16(buffer);
            unknownTableSize = BinaryHelpers.ReadUInt16(buffer);
            for (var i = 0; i < unknownCount; i++) {
                var key = BinaryHelpers.ReadString(buffer);
                var unknownValue1 = BinaryHelpers.ReadUInt32(buffer);
                var unknownValue2 = BinaryHelpers.ReadUInt32(buffer);
                var unknownValue3 = BinaryHelpers.ReadUInt32(buffer);
                var unknownValue4 = BinaryHelpers.ReadUInt32(buffer);
                var unknownValue5 = BinaryHelpers.ReadUInt32(buffer);
                unknownTable.Add(new UnknownTableVItem() {
                    key = key,
                    unknownValue1 = unknownValue1,
                    unknownValue2 = unknownValue2,
                    unknownValue3 = unknownValue3,
                    unknownValue4 = unknownValue4,
                    unknownValue5 = unknownValue5,
                });
            }
        }

    }

    /// <summary>
    /// The FellowInfo structure contains information about a fellowship member.
    /// </summary>
    public class Fellow : IACDataType {
        /// <summary>
        /// Perhaps cp stored up before distribution?
        /// </summary>
        public uint cpCached;

        /// <summary>
        /// Perhaps lum stored up before distribution?
        /// </summary>
        public uint lumCached;

        /// <summary>
        /// level of member
        /// </summary>
        public uint level;

        /// <summary>
        /// Maximum Health
        /// </summary>
        public uint maxHealth;

        /// <summary>
        /// Maximum Stamina
        /// </summary>
        public uint maxStamina;

        /// <summary>
        /// Maximum Mana
        /// </summary>
        public uint maxMana;

        /// <summary>
        /// Current Health
        /// </summary>
        public uint currentHealth;

        /// <summary>
        /// Current Stamina
        /// </summary>
        public uint currentStamina;

        /// <summary>
        /// Current Mana
        /// </summary>
        public uint currentMana;

        /// <summary>
        /// if 0 then noSharePhatLoot, if 16 (0x0010) then sharePhatLoot
        /// </summary>
        public uint shareLoot;

        /// <summary>
        /// Name of Member
        /// </summary>
        public string name;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            cpCached = BinaryHelpers.ReadUInt32(buffer);
            lumCached = BinaryHelpers.ReadUInt32(buffer);
            level = BinaryHelpers.ReadUInt32(buffer);
            maxHealth = BinaryHelpers.ReadUInt32(buffer);
            maxStamina = BinaryHelpers.ReadUInt32(buffer);
            maxMana = BinaryHelpers.ReadUInt32(buffer);
            currentHealth = BinaryHelpers.ReadUInt32(buffer);
            currentStamina = BinaryHelpers.ReadUInt32(buffer);
            currentMana = BinaryHelpers.ReadUInt32(buffer);
            shareLoot = BinaryHelpers.ReadUInt32(buffer);
            name = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Contains information about a contract.
    /// </summary>
    public class ContractTracker : IACDataType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint version;

        /// <summary>
        /// TODO
        /// </summary>
        public uint contractID;

        /// <summary>
        /// TODO
        /// </summary>
        public ContractStage contractStage;

        /// <summary>
        /// TODO
        /// </summary>
        public long timeWhenDone;

        /// <summary>
        /// TODO
        /// </summary>
        public long timeWhenRepeats;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            version = BinaryHelpers.ReadUInt32(buffer);
            contractID = BinaryHelpers.ReadUInt32(buffer);
            contractStage = (ContractStage)BinaryHelpers.ReadUInt32(buffer);
            timeWhenDone = BinaryHelpers.ReadInt64(buffer);
            timeWhenRepeats = BinaryHelpers.ReadInt64(buffer);
        }

    }

    /// <summary>
    /// Contains table of ContractTrackers
    /// </summary>
    public class ContractTrackerTable : IACDataType {
        /// <summary>
        /// Set of contract trackers  with the contractID as the key and some additional info for them
        /// </summary>
        public PackableHashTable<uint, ContractTracker> contactTrackers;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            contactTrackers = new PackableHashTable<uint, ContractTracker>();
            contactTrackers.ReadFromBuffer(buffer);
        }

    }

}