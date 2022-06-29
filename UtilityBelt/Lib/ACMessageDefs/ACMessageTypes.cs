//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!//
//                                                            //
//                          WARNING                           //
//                                                            //
//           DO NOT MAKE LOCAL CHANGES TO THIS FILE           //
//               EDIT THE .tt TEMPLATE INSTEAD                //
//                                                            //
//!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!//


using System.IO;
using System.Collections.Generic;
using ACMessageDefs.Lib;
using ACMessageDefs.Enums;
using ACMessageDefs.DataTypes;

namespace ACMessageDefs.MessageTypes {
    /// <summary>
    /// Allegiance update cancelled
    /// </summary>
    public class Allegiance_AllegianceUpdateAborted_S2C : IACMessageType {
        /// <summary>
        /// Failure type
        /// </summary>
        public StatusMessage failureType;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            failureType = (StatusMessage)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Display a message in a popup message window.
    /// </summary>
    public class Communication_PopUpString_S2C : IACMessageType {
        /// <summary>
        /// the message text
        /// </summary>
        public string message;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            message = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Set a single character option.
    /// </summary>
    public class Character_PlayerOptionChangedEvent_C2S : IACMessageType {
        /// <summary>
        /// the option being set
        /// </summary>
        public OptionPropertyID po;

        /// <summary>
        /// the value of the option
        /// </summary>
        public bool value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            po = (OptionPropertyID)BinaryHelpers.ReadInt32(buffer);
            value = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Starts a melee attack against a target
    /// </summary>
    public class Combat_TargetedMeleeAttack_C2S : IACMessageType {
        /// <summary>
        /// ID of creature being attacked
        /// </summary>
        public uint target;

        /// <summary>
        /// Height of the attack
        /// </summary>
        public AttackHeight attackHeight;

        /// <summary>
        /// Attack power level
        /// </summary>
        public float powerLevel;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
            attackHeight = (AttackHeight)BinaryHelpers.ReadUInt32(buffer);
            powerLevel = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Starts a missle attack against a target
    /// </summary>
    public class Combat_TargetedMissileAttack_C2S : IACMessageType {
        /// <summary>
        /// ID of creature being attacked
        /// </summary>
        public uint target;

        /// <summary>
        /// Height of the attack
        /// </summary>
        public AttackHeight attackHeight;

        /// <summary>
        /// Accuracy level
        /// </summary>
        public float accuracyLevel;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
            attackHeight = (AttackHeight)BinaryHelpers.ReadUInt32(buffer);
            accuracyLevel = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Set AFK mode.
    /// </summary>
    public class Communication_SetAFKMode_C2S : IACMessageType {
        /// <summary>
        /// Whether the user is AFK
        /// </summary>
        public bool afk;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            afk = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Set AFK message.
    /// </summary>
    public class Communication_SetAFKMessage_C2S : IACMessageType {
        /// <summary>
        /// The message text
        /// </summary>
        public string message;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            message = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Information describing your character.
    /// </summary>
    public class Login_PlayerDescription_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public ACQualities qualities;

        /// <summary>
        /// TODO
        /// </summary>
        public PlayerModule playerModule;

        /// <summary>
        /// Number of items in your main pack
        /// </summary>
        public PackableList<ContentProfile> contentProfile;

        /// <summary>
        /// Items being equipt.
        /// </summary>
        public PackableList<InventoryPlacement> inventoryPlacement;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            qualities = new ACQualities();
            qualities.ReadFromBuffer(buffer);
            playerModule = new PlayerModule();
            playerModule.ReadFromBuffer(buffer);
            contentProfile = new PackableList<ContentProfile>();
            contentProfile.ReadFromBuffer(buffer);
            inventoryPlacement = new PackableList<InventoryPlacement>();
            inventoryPlacement.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Talking
    /// </summary>
    public class Communication_Talk_C2S : IACMessageType {
        /// <summary>
        /// The message text
        /// </summary>
        public string msg;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Removes a friend
    /// </summary>
    public class Social_RemoveFriend_C2S : IACMessageType {
        /// <summary>
        /// The id of the friend to remove
        /// </summary>
        public uint friendID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            friendID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Adds a friend
    /// </summary>
    public class Social_AddFriend_C2S : IACMessageType {
        /// <summary>
        /// The name of the friend to add
        /// </summary>
        public string friendName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            friendName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Store an item in a container.
    /// </summary>
    public class Inventory_PutItemInContainer_C2S : IACMessageType {
        /// <summary>
        /// The item being stored
        /// </summary>
        public uint item;

        /// <summary>
        /// The container the item is being stored in
        /// </summary>
        public uint container;

        /// <summary>
        /// The position in the container where the item is being placed
        /// </summary>
        public uint loc;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            item = BinaryHelpers.ReadUInt32(buffer);
            container = BinaryHelpers.ReadUInt32(buffer);
            loc = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Gets and weilds an item.
    /// </summary>
    public class Inventory_GetAndWieldItem_C2S : IACMessageType {
        /// <summary>
        /// The item being equipped
        /// </summary>
        public uint item;

        /// <summary>
        /// The position in the container where the item is being placed
        /// </summary>
        public EquipMask slot;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            item = BinaryHelpers.ReadUInt32(buffer);
            slot = (EquipMask)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Drop an item.
    /// </summary>
    public class Inventory_DropItem_C2S : IACMessageType {
        /// <summary>
        /// The item being dropped
        /// </summary>
        public uint item;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            item = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Swear allegiance
    /// </summary>
    public class Allegiance_SwearAllegiance_C2S : IACMessageType {
        /// <summary>
        /// The person you are swearing allegiance to
        /// </summary>
        public uint target;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Break allegiance
    /// </summary>
    public class Allegiance_BreakAllegiance_C2S : IACMessageType {
        /// <summary>
        /// The person you are breaking allegiance from
        /// </summary>
        public uint target;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Allegiance update request
    /// </summary>
    public class Allegiance_UpdateRequest_C2S : IACMessageType {
        /// <summary>
        /// Whether the UI panel is open
        /// </summary>
        public bool on;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            on = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Returns info related to your monarch, patron and vassals.
    /// </summary>
    public class Allegiance_AllegianceUpdate_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint rank;

        /// <summary>
        /// TODO
        /// </summary>
        public AllegianceProfile prof;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            rank = BinaryHelpers.ReadUInt32(buffer);
            prof = new AllegianceProfile();
            prof.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Friends list update
    /// </summary>
    public class Social_FriendsUpdate_S2C : IACMessageType {
        /// <summary>
        /// The set of friend data for the player
        /// </summary>
        public FriendData friendData;

        /// <summary>
        /// The type of the update
        /// </summary>
        public FriendsUpdateType updateType;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            friendData = new FriendData();
            friendData.ReadFromBuffer(buffer);
            updateType = (FriendsUpdateType)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Store an item in a container.
    /// </summary>
    public class Item_ServerSaysContainID_S2C : IACMessageType {
        /// <summary>
        /// the object ID of the item being stored
        /// </summary>
        public uint itemID;

        /// <summary>
        /// the object ID of the container the item is being stored in
        /// </summary>
        public uint containerID;

        /// <summary>
        /// the item slot within the container where the item is being placed (0-based)
        /// </summary>
        public uint slot;

        /// <summary>
        /// the type of item being stored (pack, foci or regular item)
        /// </summary>
        public ContainerProperties containerProperties;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            itemID = BinaryHelpers.ReadUInt32(buffer);
            containerID = BinaryHelpers.ReadUInt32(buffer);
            slot = BinaryHelpers.ReadUInt32(buffer);
            containerProperties = (ContainerProperties)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Equip an item.
    /// </summary>
    public class Item_WearItem_S2C : IACMessageType {
        /// <summary>
        /// the object ID of the item being equipped
        /// </summary>
        public uint itemID;

        /// <summary>
        /// the slot(s) the item uses
        /// </summary>
        public EquipMask slot;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            itemID = BinaryHelpers.ReadUInt32(buffer);
            slot = (EquipMask)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Sent every time an object you are aware of ceases to exist. Merely running out of range does not generate this message - in that case, the client just automatically stops tracking it after receiving no updates for a while (which I presume is a very short while).
    /// </summary>
    public class Item_ServerSaysRemove_S2C : IACMessageType {
        /// <summary>
        /// The object that ceases to exist.
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Clears friend list
    /// </summary>
    public class Social_ClearFriends_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Teleport to the PKLite Arena
    /// </summary>
    public class Character_TeleToPKLArena_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Teleport to the PK Arena
    /// </summary>
    public class Character_TeleToPKArena_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Titles for the current character.
    /// </summary>
    public class Social_CharacterTitleTable_S2C : IACMessageType {
        /// <summary>
        /// the title ID of the currently active title
        /// </summary>
        public uint displayTitle;

        /// <summary>
        /// Titles character currently has.
        /// </summary>
        public PList<uint> titleList;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            displayTitle = BinaryHelpers.ReadUInt32(buffer);
            titleList = new PList<uint>();
            titleList.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set a title for the current character.
    /// </summary>
    public class Social_AddOrSetCharacterTitle_S2C : IACMessageType {
        /// <summary>
        /// the title ID of the new title
        /// </summary>
        public uint newTitle;

        /// <summary>
        /// true if the title should be made the current title, false if it should just be added to the title list
        /// </summary>
        public bool setAsDisplayTitle;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            newTitle = BinaryHelpers.ReadUInt32(buffer);
            setAsDisplayTitle = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Sets a character&#39;s display title
    /// </summary>
    public class Social_SetDisplayCharacterTitle_C2S : IACMessageType {
        /// <summary>
        /// Title id
        /// </summary>
        public uint titleID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            titleID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Query the allegiance name
    /// </summary>
    public class Allegiance_QueryAllegianceName_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Clears the allegiance name
    /// </summary>
    public class Allegiance_ClearAllegianceName_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Direct message by ID
    /// </summary>
    public class Communication_TalkDirect_C2S : IACMessageType {
        /// <summary>
        /// The message text
        /// </summary>
        public string msg;

        /// <summary>
        /// TODO
        /// </summary>
        public uint targetID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
            targetID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Sets the allegiance name
    /// </summary>
    public class Allegiance_SetAllegianceName_C2S : IACMessageType {
        /// <summary>
        /// The new allegiance name
        /// </summary>
        public string msg;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Attempt to use an item with a target.
    /// </summary>
    public class Inventory_UseWithTargetEvent_C2S : IACMessageType {
        /// <summary>
        /// The item being used
        /// </summary>
        public uint objectId;

        /// <summary>
        /// The target
        /// </summary>
        public uint target;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectId = BinaryHelpers.ReadUInt32(buffer);
            target = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Attempt to use an item.
    /// </summary>
    public class Inventory_UseEvent_C2S : IACMessageType {
        /// <summary>
        /// The item being used
        /// </summary>
        public uint objectId;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectId = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Sets an allegiance officer
    /// </summary>
    public class Allegiance_SetAllegianceOfficer_C2S : IACMessageType {
        /// <summary>
        /// The allegiance officer&#39;s name
        /// </summary>
        public string charName;

        /// <summary>
        /// Level of the officer
        /// </summary>
        public AllegianceOfficerLevel level;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            charName = BinaryHelpers.ReadString(buffer);
            level = (AllegianceOfficerLevel)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Sets an allegiance officer title for a given level
    /// </summary>
    public class Allegiance_SetAllegianceOfficerTitle_C2S : IACMessageType {
        /// <summary>
        /// The allegiance officer level
        /// </summary>
        public AllegianceOfficerLevel level;

        /// <summary>
        /// The new title for officers at that level
        /// </summary>
        public string title;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            level = (AllegianceOfficerLevel)BinaryHelpers.ReadUInt32(buffer);
            title = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// List the allegiance officer titles
    /// </summary>
    public class Allegiance_ListAllegianceOfficerTitles_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Clears the allegiance officer titles
    /// </summary>
    public class Allegiance_ClearAllegianceOfficerTitles_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Perform the allegiance lock action
    /// </summary>
    public class Allegiance_DoAllegianceLockAction_C2S : IACMessageType {
        /// <summary>
        /// Allegiance housing action to take
        /// </summary>
        public AllegianceLockAction action;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            action = (AllegianceLockAction)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Sets a person as an approved vassal
    /// </summary>
    public class Allegiance_SetAllegianceApprovedVassal_C2S : IACMessageType {
        /// <summary>
        /// Player who is being approved as a vassal
        /// </summary>
        public string charName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            charName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Gags a person in allegiance chat
    /// </summary>
    public class Allegiance_AllegianceChatGag_C2S : IACMessageType {
        /// <summary>
        /// Player who is being gagged or ungagged
        /// </summary>
        public string charName;

        /// <summary>
        /// Whether the gag is on
        /// </summary>
        public bool on;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            charName = BinaryHelpers.ReadString(buffer);
            on = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Perform the allegiance house action
    /// </summary>
    public class Allegiance_DoAllegianceHouseAction_C2S : IACMessageType {
        /// <summary>
        /// Allegiance housing action to take
        /// </summary>
        public AllegianceHouseAction action;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            action = (AllegianceHouseAction)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Spend XP to raise a vital.
    /// </summary>
    public class Train_TrainAttribute2nd_C2S : IACMessageType {
        /// <summary>
        /// The ID of the vital
        /// </summary>
        public VitalID atype;

        /// <summary>
        /// The amount of XP being spent
        /// </summary>
        public uint xpSpent;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            atype = (VitalID)BinaryHelpers.ReadUInt32(buffer);
            xpSpent = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Spend XP to raise an attribute.
    /// </summary>
    public class Train_TrainAttribute_C2S : IACMessageType {
        /// <summary>
        /// The ID of the attribute
        /// </summary>
        public AttributeID atype;

        /// <summary>
        /// The amount of XP being spent
        /// </summary>
        public uint xpSpent;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            atype = (AttributeID)BinaryHelpers.ReadUInt32(buffer);
            xpSpent = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Spend XP to raise a skill.
    /// </summary>
    public class Train_TrainSkill_C2S : IACMessageType {
        /// <summary>
        /// The ID of the skill
        /// </summary>
        public SkillID stype;

        /// <summary>
        /// The amount of XP being spent
        /// </summary>
        public uint xpSpent;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            stype = (SkillID)BinaryHelpers.ReadUInt32(buffer);
            xpSpent = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Spend skill credits to train a skill.
    /// </summary>
    public class Train_TrainSkillAdvancementClass_C2S : IACMessageType {
        /// <summary>
        /// The ID of the skill
        /// </summary>
        public SkillID stype;

        /// <summary>
        /// The number of skill credits being spent
        /// </summary>
        public uint creditsSpent;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            stype = (SkillID)BinaryHelpers.ReadUInt32(buffer);
            creditsSpent = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Cast a spell with no target.
    /// </summary>
    public class Magic_CastUntargetedSpell_C2S : IACMessageType {
        /// <summary>
        /// The ID of the spell
        /// </summary>
        public LayeredSpellID spellID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            spellID = new LayeredSpellID();
            spellID.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Cast a spell on a target
    /// </summary>
    public class Magic_CastTargetedSpell_C2S : IACMessageType {
        /// <summary>
        /// The target of the spell
        /// </summary>
        public uint target;

        /// <summary>
        /// The ID of the spell
        /// </summary>
        public LayeredSpellID spellID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
            spellID = new LayeredSpellID();
            spellID.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Close Container - Only sent when explicitly closed
    /// </summary>
    public class Item_StopViewingObjectContents_S2C : IACMessageType {
        /// <summary>
        /// Chest or corpse being closed
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Changes the combat mode
    /// </summary>
    public class Combat_ChangeCombatMode_C2S : IACMessageType {
        /// <summary>
        /// New combat mode for player
        /// </summary>
        public CombatMode mode;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            mode = (CombatMode)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Merges one stack with another
    /// </summary>
    public class Inventory_StackableMerge_C2S : IACMessageType {
        /// <summary>
        /// ID of object where items are being taken from
        /// </summary>
        public uint mergeFromID;

        /// <summary>
        /// ID of object where items are being merged into
        /// </summary>
        public uint mergeToID;

        /// <summary>
        /// Number of items from the source stack to be added to the destination stack
        /// </summary>
        public uint amount;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            mergeFromID = BinaryHelpers.ReadUInt32(buffer);
            mergeToID = BinaryHelpers.ReadUInt32(buffer);
            amount = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Split a stack and place it into a container
    /// </summary>
    public class Inventory_StackableSplitToContainer_C2S : IACMessageType {
        /// <summary>
        /// ID of object where items are being taken from
        /// </summary>
        public uint stackID;

        /// <summary>
        /// ID of container where items are being moved to
        /// </summary>
        public uint contianerID;

        /// <summary>
        /// Slot in container where items are being moved to
        /// </summary>
        public uint place;

        /// <summary>
        /// Number of items from the stack to placed into the container
        /// </summary>
        public uint amount;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            stackID = BinaryHelpers.ReadUInt32(buffer);
            contianerID = BinaryHelpers.ReadUInt32(buffer);
            place = BinaryHelpers.ReadUInt32(buffer);
            amount = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Split a stack and place it into the world
    /// </summary>
    public class Inventory_StackableSplitTo3D_C2S : IACMessageType {
        /// <summary>
        /// ID of object where items are being taken from
        /// </summary>
        public uint stackID;

        /// <summary>
        /// Number of items from the stack to placed into the world
        /// </summary>
        public uint amount;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            stackID = BinaryHelpers.ReadUInt32(buffer);
            amount = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Changes an account squelch
    /// </summary>
    public class Communication_ModifyCharacterSquelch_C2S : IACMessageType {
        /// <summary>
        /// 0 = unsquelch, 1 = squelch
        /// </summary>
        public bool add;

        /// <summary>
        /// The character id who&#39;s acount should be squelched
        /// </summary>
        public uint characterID;

        /// <summary>
        /// The character&#39;s name who&#39;s acount should be squelched
        /// </summary>
        public string characterName;

        /// <summary>
        /// The message type to squelch or unsquelch
        /// </summary>
        public ChatMessageType msgType;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            add = BinaryHelpers.ReadBool(buffer);
            characterID = BinaryHelpers.ReadUInt32(buffer);
            characterName = BinaryHelpers.ReadString(buffer);
            msgType = (ChatMessageType)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Changes an account squelch
    /// </summary>
    public class Communication_ModifyAccountSquelch_C2S : IACMessageType {
        /// <summary>
        /// 0 = unsquelch, 1 = squelch
        /// </summary>
        public bool add;

        /// <summary>
        /// The character who&#39;s acount should be squelched
        /// </summary>
        public string characterName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            add = BinaryHelpers.ReadBool(buffer);
            characterName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Changes the global filters, /filter -type as well as /chat and /notell
    /// </summary>
    public class Communication_ModifyGlobalSquelch_C2S : IACMessageType {
        /// <summary>
        /// 0 = unsquelch, 1 = squelch
        /// </summary>
        public bool add;

        /// <summary>
        /// The message type to squelch or unsquelch
        /// </summary>
        public ChatMessageType msgType;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            add = BinaryHelpers.ReadBool(buffer);
            msgType = (ChatMessageType)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Direct message by name
    /// </summary>
    public class Communication_TalkDirectByName_C2S : IACMessageType {
        /// <summary>
        /// The message text
        /// </summary>
        public string msg;

        /// <summary>
        /// Name of person you are sending a message to
        /// </summary>
        public string targetName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
            targetName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Buy from a vendor
    /// </summary>
    public class Vendor_Buy_C2S : IACMessageType {
        /// <summary>
        /// ID of vendor being bought from
        /// </summary>
        public uint vendorID;

        /// <summary>
        /// Items being purchased from the vendor
        /// </summary>
        public PackableList<ItemProfile> items;

        /// <summary>
        /// the type of alternate currency being used
        /// </summary>
        public uint alternateCurrencyID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            vendorID = BinaryHelpers.ReadUInt32(buffer);
            items = new PackableList<ItemProfile>();
            items.ReadFromBuffer(buffer);
            alternateCurrencyID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Sell to a vendor
    /// </summary>
    public class Vendor_Sell_C2S : IACMessageType {
        /// <summary>
        /// ID of vendor being sold to
        /// </summary>
        public uint vendorID;

        /// <summary>
        /// Items being sold to the vendor
        /// </summary>
        public PackableList<ItemProfile> items;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            vendorID = BinaryHelpers.ReadUInt32(buffer);
            items = new PackableList<ItemProfile>();
            items.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Open the buy/sell panel for a merchant.
    /// </summary>
    public class Vendor_VendorInfo_S2C : IACMessageType {
        /// <summary>
        /// the object ID of the merchant
        /// </summary>
        public uint merchantID;

        /// <summary>
        /// the object ID of the merchant
        /// </summary>
        public VendorProfile vendorProfile;

        /// <summary>
        /// Items available from the vendor
        /// </summary>
        public PackableList<ItemProfile> items;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            merchantID = BinaryHelpers.ReadUInt32(buffer);
            vendorProfile = new VendorProfile();
            vendorProfile.ReadFromBuffer(buffer);
            items = new PackableList<ItemProfile>();
            items.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Teleport to your lifestone. (/lifestone)
    /// </summary>
    public class Character_TeleToLifestone_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Opens barber UI
    /// </summary>
    public class Character_StartBarber_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint basePalette;

        /// <summary>
        /// TODO
        /// </summary>
        public uint headObject;

        /// <summary>
        /// TODO
        /// </summary>
        public uint headTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint defaultHeadTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint eyesTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint defaultEyesTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint noseTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint defaultNoseTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint mouthTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint defaultMouthTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint skinPalette;

        /// <summary>
        /// TODO
        /// </summary>
        public uint hairPalette;

        /// <summary>
        /// TODO
        /// </summary>
        public uint eyesPalette;

        /// <summary>
        /// TODO
        /// </summary>
        public uint setupID;

        /// <summary>
        /// Specifies the toggle option for some races, such as floating empyrean or flaming head on undead
        /// </summary>
        public int option1;

        /// <summary>
        /// Seems to be unused
        /// </summary>
        public int option2;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            basePalette = BinaryHelpers.ReadPackedDWORD(buffer);
            headObject = BinaryHelpers.ReadPackedDWORD(buffer);
            headTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            defaultHeadTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            eyesTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            defaultEyesTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            noseTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            defaultNoseTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            mouthTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            defaultMouthTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            skinPalette = BinaryHelpers.ReadPackedDWORD(buffer);
            hairPalette = BinaryHelpers.ReadPackedDWORD(buffer);
            eyesPalette = BinaryHelpers.ReadPackedDWORD(buffer);
            setupID = BinaryHelpers.ReadPackedDWORD(buffer);
            option1 = BinaryHelpers.ReadInt32(buffer);
            option2 = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Failure to give an item
    /// </summary>
    public class Character_ServerSaysAttemptFailed_S2C : IACMessageType {
        /// <summary>
        /// Item that could not be given
        /// </summary>
        public uint itemID;

        /// <summary>
        /// Failure reason code
        /// </summary>
        public StatusMessage reason;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            itemID = BinaryHelpers.ReadUInt32(buffer);
            reason = (StatusMessage)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// The client is ready for the character to materialize after portalling or logging on.
    /// </summary>
    public class Character_LoginCompleteNotification_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Create a fellowship
    /// </summary>
    public class Fellowship_Create_C2S : IACMessageType {
        /// <summary>
        /// Name of the fellowship
        /// </summary>
        public string name;

        /// <summary>
        /// Whether fellowship shares xp
        /// </summary>
        public bool shareXP;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            name = BinaryHelpers.ReadString(buffer);
            shareXP = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Member left fellowship
    /// </summary>
    public class Fellowship_Quit_S2C : IACMessageType {
        /// <summary>
        /// Whether to disband the fellowship while quiting
        /// </summary>
        public bool disband;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            disband = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Quit the fellowship
    /// </summary>
    public class Fellowship_Quit_C2S : IACMessageType {
        /// <summary>
        /// Whether to disband the fellowship while quiting
        /// </summary>
        public bool disband;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            disband = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Member dismissed from fellowship
    /// </summary>
    public class Fellowship_Dismiss_S2C : IACMessageType {
        /// <summary>
        /// ID of player being dismissed from the fellowship
        /// </summary>
        public uint target;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Dismiss a player from the fellowship
    /// </summary>
    public class Fellowship_Dismiss_C2S : IACMessageType {
        /// <summary>
        /// ID of player being dismissed from the fellowship
        /// </summary>
        public uint target;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Recruit a player to the fellowship
    /// </summary>
    public class Fellowship_Recruit_C2S : IACMessageType {
        /// <summary>
        /// ID of player being recruited to the fellowship
        /// </summary>
        public uint target;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Update request
    /// </summary>
    public class Fellowship_UpdateRequest_C2S : IACMessageType {
        /// <summary>
        /// Whether the fellowship UI is visible
        /// </summary>
        public bool on;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            on = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Request update to book data (seems to be sent after failed add page)
    /// </summary>
    public class Writing_BookAddPage_C2S : IACMessageType {
        /// <summary>
        /// Object id of book
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Updates a page in a book
    /// </summary>
    public class Writing_BookModifyPage_C2S : IACMessageType {
        /// <summary>
        /// ID of book
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Number of page being updated
        /// </summary>
        public int pageNum;

        /// <summary>
        /// New text for the page
        /// </summary>
        public string pageText;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            pageNum = BinaryHelpers.ReadInt32(buffer);
            pageText = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Add a page to a book
    /// </summary>
    public class Writing_BookData_C2S : IACMessageType {
        /// <summary>
        /// ID of book to add a page to
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Removes a page from a book
    /// </summary>
    public class Writing_BookDeletePage_C2S : IACMessageType {
        /// <summary>
        /// ID of book to remove a page from
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Number of page to remove
        /// </summary>
        public int pageNum;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            pageNum = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Requests data for a page in a book
    /// </summary>
    public class Writing_BookPageData_C2S : IACMessageType {
        /// <summary>
        /// ID of book
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Number of page to get data for
        /// </summary>
        public int pageNum;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            pageNum = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Sent when you first open a book, contains the entire table of contents.
    /// </summary>
    public class Writing_BookOpen_S2C : IACMessageType {
        /// <summary>
        /// The readable object you have just opened.
        /// </summary>
        public uint bookID;

        /// <summary>
        /// The total number of pages in the book.
        /// </summary>
        public uint maxNumPages;

        /// <summary>
        /// The set of page data
        /// </summary>
        public PageDataList pageData;

        /// <summary>
        /// The inscription comment and the book title.
        /// </summary>
        public string inscription;

        /// <summary>
        /// The author of the inscription (and not coincidentally, the book title).
        /// </summary>
        public uint scribeId;

        /// <summary>
        /// The name of the inscription author.
        /// </summary>
        public string scribeName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            bookID = BinaryHelpers.ReadUInt32(buffer);
            maxNumPages = BinaryHelpers.ReadUInt32(buffer);
            pageData = new PageDataList();
            pageData.ReadFromBuffer(buffer);
            inscription = BinaryHelpers.ReadString(buffer);
            scribeId = BinaryHelpers.ReadUInt32(buffer);
            scribeName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Response to an attempt to add a page to a book.
    /// </summary>
    public class Writing_BookAddPageResponse_S2C : IACMessageType {
        /// <summary>
        /// The readable object being changed.
        /// </summary>
        public uint bookID;

        /// <summary>
        /// The number the of page being added in the book.
        /// </summary>
        public uint pageNumber;

        /// <summary>
        /// Whether the request was successful
        /// </summary>
        public bool success;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            bookID = BinaryHelpers.ReadUInt32(buffer);
            pageNumber = BinaryHelpers.ReadUInt32(buffer);
            success = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Response to an attempt to delete a page from a book.
    /// </summary>
    public class Writing_BookDeletePageResponse_S2C : IACMessageType {
        /// <summary>
        /// The readable object being changed.
        /// </summary>
        public uint bookID;

        /// <summary>
        /// The number the of page being deleted in the book.
        /// </summary>
        public uint pageNumber;

        /// <summary>
        /// Whether the request was successful
        /// </summary>
        public bool success;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            bookID = BinaryHelpers.ReadUInt32(buffer);
            pageNumber = BinaryHelpers.ReadUInt32(buffer);
            success = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Contains the text of a single page of a book, parchment or sign.
    /// </summary>
    public class Writing_BookPageDataResponse_S2C : IACMessageType {
        /// <summary>
        /// The object id for the readable object.
        /// </summary>
        public uint objectID;

        /// <summary>
        /// The 0-based index of the page you are currently viewing.
        /// </summary>
        public uint page;

        /// <summary>
        /// TODO
        /// </summary>
        public PageData pageData;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            page = BinaryHelpers.ReadUInt32(buffer);
            pageData = new PageData();
            pageData.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Sets the inscription on an object
    /// </summary>
    public class Writing_SetInscription_C2S : IACMessageType {
        /// <summary>
        /// ID of object being inscribed
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Inscription text
        /// </summary>
        public string inscription;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            inscription = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Get Inscription Response, doesn&#39;t seem to be really used by client
    /// </summary>
    public class Item_GetInscriptionResponse_S2C : IACMessageType {
        /// <summary>
        /// The inscription comment
        /// </summary>
        public string inscription;

        /// <summary>
        /// The name of the inscription author.
        /// </summary>
        public string scribeName;

        /// <summary>
        /// TODO
        /// </summary>
        public string scribeAccount;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            inscription = BinaryHelpers.ReadString(buffer);
            scribeName = BinaryHelpers.ReadString(buffer);
            scribeAccount = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Appraise something
    /// </summary>
    public class Item_Appraise_C2S : IACMessageType {
        /// <summary>
        /// The object being appraised
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// The result of an attempt to assess an item or creature.
    /// </summary>
    public class Item_SetAppraiseInfo_S2C : IACMessageType {
        /// <summary>
        /// the object ID of the item or creature being assessed
        /// </summary>
        public uint objectID;

        /// <summary>
        /// TODO
        /// </summary>
        public uint flags;

        /// <summary>
        /// assessment successful: 0=no, 1=yes
        /// </summary>
        public bool success;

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
        public PackableHashTable<BooleanPropertyID, bool> boolStatsTable;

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
        public PSmartArray<LayeredSpellID> spellBook;

        /// <summary>
        /// TODO
        /// </summary>
        public ArmorProfile armorProfile;

        /// <summary>
        /// TODO
        /// </summary>
        public CreatureAppraisalProfile creatureProfile;

        /// <summary>
        /// TODO
        /// </summary>
        public WeaponProfile weaponProfile;

        /// <summary>
        /// TODO
        /// </summary>
        public HookAppraisalProfile hookAppraisalProfile;

        /// <summary>
        /// highlight enable bitmask: 0=no, 1=yes
        /// </summary>
        public ArmorHighlightMask protHighlight;

        /// <summary>
        /// highlight color bitmask: 0=red, 1=green
        /// </summary>
        public ArmorHighlightMask protColor;

        /// <summary>
        /// highlight enable bitmask: 0=no, 1=yes
        /// </summary>
        public WeaponHighlightMask weapHighlight;

        /// <summary>
        /// highlight color bitmask: 0=red, 1=green
        /// </summary>
        public WeaponHighlightMask weapColor;

        /// <summary>
        /// highlight enable bitmask: 0=no, 1=yes
        /// </summary>
        public ResistHighlightMask resistHighlight;

        /// <summary>
        /// highlight color bitmask: 0=red, 1=green
        /// </summary>
        public ResistHighlightMask resistColor;

        /// <summary>
        /// Armor level
        /// </summary>
        public uint baseArmorHead;

        /// <summary>
        /// Armor level
        /// </summary>
        public uint baseArmorChest;

        /// <summary>
        /// Armor level
        /// </summary>
        public uint baseArmorGroin;

        /// <summary>
        /// Armor level
        /// </summary>
        public uint baseArmorBicep;

        /// <summary>
        /// Armor level
        /// </summary>
        public uint baseArmorWrist;

        /// <summary>
        /// Armor level
        /// </summary>
        public uint baseArmorHand;

        /// <summary>
        /// Armor level
        /// </summary>
        public uint baseArmorThigh;

        /// <summary>
        /// Armor level
        /// </summary>
        public uint baseArmorShin;

        /// <summary>
        /// Armor level
        /// </summary>
        public uint baseArmorFoot;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            flags = BinaryHelpers.ReadUInt32(buffer);
            success = BinaryHelpers.ReadBool(buffer);
            if (((uint)flags & 0x00000001) != 0) {
                intStatsTable = new PackableHashTable<IntPropertyID, int>();
                intStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00002000) != 0) {
                int64StatsTable = new PackableHashTable<Int64PropertyID, long>();
                int64StatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000002) != 0) {
                boolStatsTable = new PackableHashTable<BooleanPropertyID, bool>();
                boolStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000004) != 0) {
                floatStatsTable = new PackableHashTable<FloatPropertyID, double>();
                floatStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000008) != 0) {
                strStatsTable = new PackableHashTable<StringPropertyID, string>();
                strStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00001000) != 0) {
                didStatsTable = new PackableHashTable<DataPropertyID, uint>();
                didStatsTable.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000010) != 0) {
                spellBook = new PSmartArray<LayeredSpellID>();
                spellBook.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000080) != 0) {
                armorProfile = new ArmorProfile();
                armorProfile.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000100) != 0) {
                creatureProfile = new CreatureAppraisalProfile();
                creatureProfile.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000020) != 0) {
                weaponProfile = new WeaponProfile();
                weaponProfile.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000040) != 0) {
                hookAppraisalProfile = new HookAppraisalProfile();
                hookAppraisalProfile.ReadFromBuffer(buffer);
            }
            if (((uint)flags & 0x00000200) != 0) {
                protHighlight = (ArmorHighlightMask)BinaryHelpers.ReadUInt16(buffer);
                protColor = (ArmorHighlightMask)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x00000800) != 0) {
                weapHighlight = (WeaponHighlightMask)BinaryHelpers.ReadUInt16(buffer);
                weapColor = (WeaponHighlightMask)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x00000400) != 0) {
                resistHighlight = (ResistHighlightMask)BinaryHelpers.ReadUInt16(buffer);
                resistColor = (ResistHighlightMask)BinaryHelpers.ReadUInt16(buffer);
            }
            if (((uint)flags & 0x00004000) != 0) {
                baseArmorHead = BinaryHelpers.ReadUInt32(buffer);
                baseArmorChest = BinaryHelpers.ReadUInt32(buffer);
                baseArmorGroin = BinaryHelpers.ReadUInt32(buffer);
                baseArmorBicep = BinaryHelpers.ReadUInt32(buffer);
                baseArmorWrist = BinaryHelpers.ReadUInt32(buffer);
                baseArmorHand = BinaryHelpers.ReadUInt32(buffer);
                baseArmorThigh = BinaryHelpers.ReadUInt32(buffer);
                baseArmorShin = BinaryHelpers.ReadUInt32(buffer);
                baseArmorFoot = BinaryHelpers.ReadUInt32(buffer);
            }
        }

    }

    /// <summary>
    /// Give an item to someone.
    /// </summary>
    public class Inventory_GiveObjectRequest_C2S : IACMessageType {
        /// <summary>
        /// The recipient of the item
        /// </summary>
        public uint targetID;

        /// <summary>
        /// The item being given
        /// </summary>
        public uint objectID;

        /// <summary>
        /// The amount from a stack being given
        /// </summary>
        public uint amount;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            targetID = BinaryHelpers.ReadUInt32(buffer);
            objectID = BinaryHelpers.ReadUInt32(buffer);
            amount = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Advocate Teleport
    /// </summary>
    public class Advocate_Teleport_C2S : IACMessageType {
        /// <summary>
        /// Person being teleported
        /// </summary>
        public string target;

        /// <summary>
        /// Destination to teleport target to
        /// </summary>
        public Position dest;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadString(buffer);
            dest = new Position();
            dest.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Sends an abuse report.
    /// </summary>
    public class Character_AbuseLogRequest_C2S : IACMessageType {
        /// <summary>
        /// Name of character
        /// </summary>
        public string target;

        /// <summary>
        /// 1
        /// </summary>
        public uint status;

        /// <summary>
        /// Description of complaint
        /// </summary>
        public string complaint;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadString(buffer);
            status = BinaryHelpers.ReadUInt32(buffer);
            complaint = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Joins a chat channel
    /// </summary>
    public class Communication_AddToChannel_C2S : IACMessageType {
        /// <summary>
        /// Channel id, TODO get enum
        /// </summary>
        public uint chan;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            chan = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Leaves a chat channel
    /// </summary>
    public class Communication_RemoveFromChannel_C2S : IACMessageType {
        /// <summary>
        /// Channel id, TODO get enum
        /// </summary>
        public uint chan;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            chan = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// ChannelBroadcast: Group Chat
    /// </summary>
    public class Communication_ChannelBroadcast_S2C : IACMessageType {
        /// <summary>
        /// Channel id, TODO get enum
        /// </summary>
        public uint chan;

        /// <summary>
        /// Message being sent
        /// </summary>
        public string msg;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            chan = BinaryHelpers.ReadUInt32(buffer);
            msg = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Sends a message to a chat channel
    /// </summary>
    public class Communication_ChannelBroadcast_C2S : IACMessageType {
        /// <summary>
        /// Channel id, TODO get enum
        /// </summary>
        public uint chan;

        /// <summary>
        /// the name of the player sending the message
        /// </summary>
        public string senderName;

        /// <summary>
        /// Message being sent
        /// </summary>
        public string msg;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            chan = BinaryHelpers.ReadUInt32(buffer);
            senderName = BinaryHelpers.ReadString(buffer);
            msg = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// ChannelList: Provides list of characters listening to a channel, I assume in response to a command
    /// </summary>
    public class Communication_ChannelList_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<string> characters;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            characters = new PackableList<string>();
            characters.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class Communication_ChannelList_C2S : IACMessageType {
        /// <summary>
        /// Channel id, TODO get enum
        /// </summary>
        public uint chan;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            chan = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// ChannelIndex: Provides list of channels available to the player, I assume in response to a command
    /// </summary>
    public class Communication_ChannelIndex_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<string> channels;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            channels = new PackableList<string>();
            channels.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Requests a channel index
    /// </summary>
    public class Communication_ChannelIndex_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Stop viewing the contents of a container
    /// </summary>
    public class Inventory_NoLongerViewingContents_C2S : IACMessageType {
        /// <summary>
        /// ID of the container
        /// </summary>
        public uint container;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            container = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set Pack Contents
    /// </summary>
    public class Item_OnViewContents_S2C : IACMessageType {
        /// <summary>
        /// The pack we are setting the contents of. This pack objects and the contained objects may be created before or after the message.
        /// </summary>
        public uint containerID;

        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<ContentProfile> items;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            containerID = BinaryHelpers.ReadUInt32(buffer);
            items = new PackableList<ContentProfile>();
            items.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// For stackable items, this changes the number of items in the stack.
    /// </summary>
    public class Item_UpdateStackSize_S2C : IACMessageType {
        /// <summary>
        /// Sequence number for this message
        /// </summary>
        public byte sequence;

        /// <summary>
        /// Item getting it&#39;s stack adjusted.
        /// </summary>
        public uint itemID;

        /// <summary>
        /// New number of items in the stack.
        /// </summary>
        public uint amount;

        /// <summary>
        /// New value for the item.
        /// </summary>
        public uint newValue;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            itemID = BinaryHelpers.ReadUInt32(buffer);
            amount = BinaryHelpers.ReadUInt32(buffer);
            newValue = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// ServerSaysMoveItem: Removes an item from inventory (when you place it on the ground or give it away)
    /// </summary>
    public class Item_ServerSaysMoveItem_S2C : IACMessageType {
        /// <summary>
        /// The item leaving your inventory.
        /// </summary>
        public uint item;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            item = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Splits an item to a wield location.
    /// </summary>
    public class Inventory_StackableSplitToWield_C2S : IACMessageType {
        /// <summary>
        /// ID of object being split
        /// </summary>
        public uint stackID;

        /// <summary>
        /// Equip location to place the stack
        /// </summary>
        public EquipMask loc;

        /// <summary>
        /// Amount of stack being split
        /// </summary>
        public int amount;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            stackID = BinaryHelpers.ReadUInt32(buffer);
            loc = (EquipMask)BinaryHelpers.ReadUInt32(buffer);
            amount = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Add an item to the shortcut bar.
    /// </summary>
    public class Character_AddShortCut_C2S : IACMessageType {
        /// <summary>
        /// Shortcut information
        /// </summary>
        public ShortCutData scData;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            scData = new ShortCutData();
            scData.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Remove an item from the shortcut bar.
    /// </summary>
    public class Character_RemoveShortCut_C2S : IACMessageType {
        /// <summary>
        /// Position on the shortcut bar (0-8) of the item to be removed
        /// </summary>
        public uint index;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            index = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// A Player Kill occurred nearby (also sent for suicides).
    /// </summary>
    public class Combat_HandlePlayerDeathEvent_S2C : IACMessageType {
        /// <summary>
        /// The death message
        /// </summary>
        public string msg;

        /// <summary>
        /// The ID of the departed.
        /// </summary>
        public uint killed;

        /// <summary>
        /// The ID of the character doing the killing.
        /// </summary>
        public uint killer;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
            killed = BinaryHelpers.ReadUInt32(buffer);
            killer = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set multiple character options.
    /// </summary>
    public class Character_CharacterOptionsEvent_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public PlayerModule options;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            options = new PlayerModule();
            options.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// HandleAttackDoneEvent: Melee attack completed
    /// </summary>
    public class Combat_HandleAttackDoneEvent_S2C : IACMessageType {
        /// <summary>
        /// Number of user attacks, doesn&#39;t appear to be used by client
        /// </summary>
        public uint number;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            number = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// RemoveSpell: Delete a spell from your spellbook.
    /// </summary>
    public class Magic_RemoveSpell_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public LayeredSpellID spellID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            spellID = new LayeredSpellID();
            spellID.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Removes a spell from the spell book
    /// </summary>
    public class Magic_RemoveSpell_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public LayeredSpellID spellID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            spellID = new LayeredSpellID();
            spellID.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// You just died.
    /// </summary>
    public class Combat_HandleVictimNotificationEventSelf_S2C : IACMessageType {
        /// <summary>
        /// Your (typically mocking) death message.
        /// </summary>
        public string msg;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Message for a death, something you killed or your own death message.
    /// </summary>
    public class Combat_HandleVictimNotificationEventOther_S2C : IACMessageType {
        /// <summary>
        /// The text of the nearby or present death message.
        /// </summary>
        public string msg;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// HandleAttackerNotificationEvent: You have hit your target with a melee attack.
    /// </summary>
    public class Combat_HandleAttackerNotificationEvent_S2C : IACMessageType {
        /// <summary>
        /// the name of your target
        /// </summary>
        public string defendersName;

        /// <summary>
        /// the type of damage done
        /// </summary>
        public DamageType dtype;

        /// <summary>
        /// percentage of targets hp removed by damage. 0.0 (low) to 1.0 (high)
        /// </summary>
        public float php;

        /// <summary>
        /// the amount of damage done
        /// </summary>
        public uint hp;

        /// <summary>
        /// critical hit: 0=no, 1=yes
        /// </summary>
        public bool critical;

        /// <summary>
        /// additional information about the attack, such as whether it was a Sneak Attack, etc
        /// </summary>
        public AttackConditionsMask attackConditions;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            defendersName = BinaryHelpers.ReadString(buffer);
            dtype = (DamageType)BinaryHelpers.ReadUInt32(buffer);
            php = BinaryHelpers.ReadSingle(buffer);
            hp = BinaryHelpers.ReadUInt32(buffer);
            critical = BinaryHelpers.ReadBool(buffer);
            attackConditions = (AttackConditionsMask)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// HandleDefenderNotificationEvent: You have been hit by a creature&#39;s melee attack.
    /// </summary>
    public class Combat_HandleDefenderNotificationEvent_S2C : IACMessageType {
        /// <summary>
        /// the name of the creature
        /// </summary>
        public string attackersName;

        /// <summary>
        /// the type of damage done
        /// </summary>
        public DamageType dtype;

        /// <summary>
        /// percentage of targets hp removed by damage. 0.0 (low) to 1.0 (high)
        /// </summary>
        public float php;

        /// <summary>
        /// the amount of damage done
        /// </summary>
        public uint hp;

        /// <summary>
        /// the location of the damage done
        /// </summary>
        public DamageLocation part;

        /// <summary>
        /// critical hit: 0=no, 1=yes
        /// </summary>
        public bool critical;

        /// <summary>
        /// additional information about the attack, such as whether it was a Sneak Attack, etc.
        /// </summary>
        public AttackConditionsMask attackConditions;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            attackersName = BinaryHelpers.ReadString(buffer);
            dtype = (DamageType)BinaryHelpers.ReadUInt32(buffer);
            php = BinaryHelpers.ReadSingle(buffer);
            hp = BinaryHelpers.ReadUInt32(buffer);
            part = (DamageLocation)BinaryHelpers.ReadUInt32(buffer);
            critical = BinaryHelpers.ReadBool(buffer);
            attackConditions = (AttackConditionsMask)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// HandleEvasionAttackerNotificationEvent: Your target has evaded your melee attack.
    /// </summary>
    public class Combat_HandleEvasionAttackerNotificationEvent_S2C : IACMessageType {
        /// <summary>
        /// the name of your target
        /// </summary>
        public string defendersName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            defendersName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// HandleEvasionDefenderNotificationEvent: You have evaded a creature&#39;s melee attack.
    /// </summary>
    public class Combat_HandleEvasionDefenderNotificationEvent_S2C : IACMessageType {
        /// <summary>
        /// the name of the creature
        /// </summary>
        public string attackersName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            attackersName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Cancels an attack
    /// </summary>
    public class Combat_CancelAttack_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// HandleCommenceAttackEvent: Start melee attack
    /// </summary>
    public class Combat_HandleCommenceAttackEvent_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Query&#39;s a creatures health
    /// </summary>
    public class Combat_QueryHealth_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint targetID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            targetID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// QueryHealthResponse: Update a creature&#39;s health bar.
    /// </summary>
    public class Combat_QueryHealthResponse_S2C : IACMessageType {
        /// <summary>
        /// the object ID of the creature
        /// </summary>
        public uint target;

        /// <summary>
        /// the amount of health remaining, scaled from 0.0 (none) to 1.0 (full)
        /// </summary>
        public float health;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
            health = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Query a character&#39;s age
    /// </summary>
    public class Character_QueryAge_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint targetID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            targetID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// QueryAgeResponse: happens when you do /age in the game
    /// </summary>
    public class Character_QueryAgeResponse_S2C : IACMessageType {
        /// <summary>
        /// Name of target, or empty if self
        /// </summary>
        public string targetName;

        /// <summary>
        /// Your age in the format 1mo 1d 1h 1m 1s
        /// </summary>
        public string age;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            targetName = BinaryHelpers.ReadString(buffer);
            age = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Query a character&#39;s birth day
    /// </summary>
    public class Character_QueryBirth_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint targetID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            targetID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// UseDone: Ready. Previous action complete
    /// </summary>
    public class Item_UseDone_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public StatusMessage failureType;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            failureType = (StatusMessage)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Fellow update is done
    /// </summary>
    public class Fellowship_FellowUpdateDone_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Fellow stats are done
    /// </summary>
    public class Fellowship_FellowStatsDone_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Close Assess Panel
    /// </summary>
    public class Item_AppraiseDone_S2C : IACMessageType {
        /// <summary>
        /// Seems to always be 0. Client does not use it.
        /// </summary>
        public uint Unknown;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            Unknown = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Private Remove Int Event
    /// </summary>
    public class Qualities_PrivateRemoveIntEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public IntPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            type = (IntPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Remove Int Event
    /// </summary>
    public class Qualities_RemoveIntEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public uint sender;

        /// <summary>
        /// TODO
        /// </summary>
        public IntPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            sender = BinaryHelpers.ReadUInt32(buffer);
            type = (IntPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Private Remove Bool Event
    /// </summary>
    public class Qualities_PrivateRemoveBoolEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public BooleanPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            type = (BooleanPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Remove Bool Event
    /// </summary>
    public class Qualities_RemoveBoolEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public uint sender;

        /// <summary>
        /// TODO
        /// </summary>
        public BooleanPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            sender = BinaryHelpers.ReadUInt32(buffer);
            type = (BooleanPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Private Remove Float Event
    /// </summary>
    public class Qualities_PrivateRemoveFloatEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public FloatPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            type = (FloatPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Remove Float Event
    /// </summary>
    public class Qualities_RemoveFloatEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public uint sender;

        /// <summary>
        /// TODO
        /// </summary>
        public FloatPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            sender = BinaryHelpers.ReadUInt32(buffer);
            type = (FloatPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Private Remove String Event
    /// </summary>
    public class Qualities_PrivateRemoveStringEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public StringPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            type = (StringPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Remove String Event
    /// </summary>
    public class Qualities_RemoveStringEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public uint sender;

        /// <summary>
        /// TODO
        /// </summary>
        public StringPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            sender = BinaryHelpers.ReadUInt32(buffer);
            type = (StringPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Private Remove DID Event
    /// </summary>
    public class Qualities_PrivateRemoveDataIDEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public DataPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            type = (DataPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Remove DID Event
    /// </summary>
    public class Qualities_RemoveDataIDEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public uint sender;

        /// <summary>
        /// TODO
        /// </summary>
        public DataPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            sender = BinaryHelpers.ReadUInt32(buffer);
            type = (DataPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Private Remove IID Event
    /// </summary>
    public class Qualities_PrivateRemoveInstanceIDEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public InstancePropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            type = (InstancePropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Remove IID Event
    /// </summary>
    public class Qualities_RemoveInstanceIDEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public uint sender;

        /// <summary>
        /// TODO
        /// </summary>
        public InstancePropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            sender = BinaryHelpers.ReadUInt32(buffer);
            type = (InstancePropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Private Remove Position Event
    /// </summary>
    public class Qualities_PrivateRemovePositionEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public PositionPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            type = (PositionPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Remove Position Event
    /// </summary>
    public class Qualities_RemovePositionEvent_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public uint sender;

        /// <summary>
        /// TODO
        /// </summary>
        public PositionPropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            sender = BinaryHelpers.ReadUInt32(buffer);
            type = (PositionPropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Emote message
    /// </summary>
    public class Communication_Emote_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public string msg;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Indirect &#39;/e&#39; text.
    /// </summary>
    public class Communication_HearEmote_S2C : IACMessageType {
        /// <summary>
        /// The ID of the character performing the emote - used for squelch/radar filtering.
        /// </summary>
        public uint sender;

        /// <summary>
        /// Name of the character performing the emote.
        /// </summary>
        public string senderName;

        /// <summary>
        /// Text representation of the emote.
        /// </summary>
        public string text;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sender = BinaryHelpers.ReadUInt32(buffer);
            senderName = BinaryHelpers.ReadString(buffer);
            text = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Soul emote message
    /// </summary>
    public class Communication_SoulEmote_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public string msg;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Contains the text associated with an emote action.
    /// </summary>
    public class Communication_HearSoulEmote_S2C : IACMessageType {
        /// <summary>
        /// The ID of the character performing the emote - used for squelch/radar filtering.
        /// </summary>
        public uint sender;

        /// <summary>
        /// Name of the character performing the emote.
        /// </summary>
        public string senderName;

        /// <summary>
        /// Text representation of the emote.
        /// </summary>
        public string text;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sender = BinaryHelpers.ReadUInt32(buffer);
            senderName = BinaryHelpers.ReadString(buffer);
            text = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Add a spell to a spell bar.
    /// </summary>
    public class Character_AddSpellFavorite_C2S : IACMessageType {
        /// <summary>
        /// The spell&#39;s ID
        /// </summary>
        public LayeredSpellID spid;

        /// <summary>
        /// Position on the spell bar where the spell is to be added
        /// </summary>
        public uint index;

        /// <summary>
        /// The spell bar number
        /// </summary>
        public uint list;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            spid = new LayeredSpellID();
            spid.ReadFromBuffer(buffer);
            index = BinaryHelpers.ReadUInt32(buffer);
            list = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Remove a spell from a spell bar.
    /// </summary>
    public class Character_RemoveSpellFavorite_C2S : IACMessageType {
        /// <summary>
        /// The spell&#39;s ID
        /// </summary>
        public LayeredSpellID spid;

        /// <summary>
        /// The spell bar number
        /// </summary>
        public uint list;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            spid = new LayeredSpellID();
            spid.ReadFromBuffer(buffer);
            list = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Request a ping
    /// </summary>
    public class Character_RequestPing_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Ping Reply
    /// </summary>
    public class Character_ReturnPing_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Squelch and Filter List
    /// </summary>
    public class Communication_SetSquelchDB_S2C : IACMessageType {
        /// <summary>
        /// The set of squelch information for the user
        /// </summary>
        public SquelchDB squelchDB;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            squelchDB = new SquelchDB();
            squelchDB.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Starts trading with another player.
    /// </summary>
    public class Trade_OpenTradeNegotiations_C2S : IACMessageType {
        /// <summary>
        /// ID of player to trade with
        /// </summary>
        public uint other;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            other = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Ends trading, when trade window is closed?
    /// </summary>
    public class Trade_CloseTradeNegotiations_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Adds an object to the trade.
    /// </summary>
    public class Trade_AddToTrade_C2S : IACMessageType {
        /// <summary>
        /// ID of object to add to the trade
        /// </summary>
        public uint item;

        /// <summary>
        /// Slot in trade window to add the object
        /// </summary>
        public uint loc;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            item = BinaryHelpers.ReadUInt32(buffer);
            loc = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Accepts a trade.
    /// </summary>
    public class Trade_AcceptTrade_C2S : IACMessageType {
        /// <summary>
        /// The contents of the trade
        /// </summary>
        public Trade stuff;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            stuff = new Trade();
            stuff.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Declines a trade, when cancel is clicked?
    /// </summary>
    public class Trade_DeclineTrade_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// RegisterTrade: Send to begin a trade and display the trade window
    /// </summary>
    public class Trade_RegisterTrade_S2C : IACMessageType {
        /// <summary>
        /// Person initiating the trade
        /// </summary>
        public uint initiator;

        /// <summary>
        /// Person receiving the trade
        /// </summary>
        public uint partner;

        /// <summary>
        /// Some kind of stamp
        /// </summary>
        public long stamp;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            initiator = BinaryHelpers.ReadUInt32(buffer);
            partner = BinaryHelpers.ReadUInt32(buffer);
            stamp = BinaryHelpers.ReadInt64(buffer);
        }

    }

    /// <summary>
    /// OpenTrade: Open trade window
    /// </summary>
    public class Trade_OpenTrade_S2C : IACMessageType {
        /// <summary>
        /// Person opening the trade
        /// </summary>
        public uint sourceID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sourceID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// CloseTrade: End trading
    /// </summary>
    public class Trade_CloseTrade_S2C : IACMessageType {
        /// <summary>
        /// Reason trade was cancelled
        /// </summary>
        public EndTradeReason reason;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            reason = (EndTradeReason)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// RemoveFromTrade: Item was removed from trade window
    /// </summary>
    public class Trade_AddToTrade_S2C : IACMessageType {
        /// <summary>
        /// The item being removed from trade window
        /// </summary>
        public uint itemID;

        /// <summary>
        /// Side of the trade window object was removed
        /// </summary>
        public TradeSide side;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            itemID = BinaryHelpers.ReadUInt32(buffer);
            side = (TradeSide)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Removes an item from the trade window, not sure if this is used still?
    /// </summary>
    public class Trade_RemoveFromTrade_S2C : IACMessageType {
        /// <summary>
        /// The item being removed from the trade window
        /// </summary>
        public uint itemID;

        /// <summary>
        /// Side of the trade window object was removed
        /// </summary>
        public TradeSide side;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            itemID = BinaryHelpers.ReadUInt32(buffer);
            side = (TradeSide)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// AcceptTrade: The trade was accepted
    /// </summary>
    public class Trade_AcceptTrade_S2C : IACMessageType {
        /// <summary>
        /// Person who accepted the trade
        /// </summary>
        public uint sourceID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sourceID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// DeclineTrade: The trade was declined
    /// </summary>
    public class Trade_DeclineTrade_S2C : IACMessageType {
        /// <summary>
        /// Person who declined the trade
        /// </summary>
        public uint sourceID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sourceID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Resets the trade, when clear all is clicked?
    /// </summary>
    public class Trade_ResetTrade_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// ResetTrade: The trade window was reset
    /// </summary>
    public class Trade_ResetTrade_S2C : IACMessageType {
        /// <summary>
        /// Person who cleared the window
        /// </summary>
        public uint sourceID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sourceID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// TradeFailure: Failure to add a trade item
    /// </summary>
    public class Trade_TradeFailure_S2C : IACMessageType {
        /// <summary>
        /// Item that could not be added to trade window
        /// </summary>
        public uint itemID;

        /// <summary>
        /// The numeric reason it couldn&#39;t be traded. Client does not appear to use this.
        /// </summary>
        public uint reason;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            itemID = BinaryHelpers.ReadUInt32(buffer);
            reason = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// ClearTradeAcceptance: Failure to complete a trade
    /// </summary>
    public class Trade_ClearTradeAcceptance_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Clears the player&#39;s corpse looting consent list, /consent clear
    /// </summary>
    public class Character_ClearPlayerConsentList_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Display the player&#39;s corpse looting consent list, /consent who 
    /// </summary>
    public class Character_DisplayPlayerConsentList_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Remove your corpse looting permission for the given player, /consent remove 
    /// </summary>
    public class Character_RemoveFromPlayerConsentList_C2S : IACMessageType {
        /// <summary>
        /// Name of player to remove permission to loot the playes corpses
        /// </summary>
        public string targetName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            targetName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Grants a player corpse looting permission, /permit add
    /// </summary>
    public class Character_AddPlayerPermission_C2S : IACMessageType {
        /// <summary>
        /// Name of player to grant permission to loot the playes corpses
        /// </summary>
        public string targetName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            targetName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Buy a house
    /// </summary>
    public class House_BuyHouse_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint slumlord;

        /// <summary>
        /// items being used to buy the house
        /// </summary>
        public PackableList<uint> items;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            slumlord = BinaryHelpers.ReadUInt32(buffer);
            items = new PackableList<uint>();
            items.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Buy a dwelling or pay maintenance
    /// </summary>
    public class House_HouseProfile_S2C : IACMessageType {
        /// <summary>
        /// the object ID of the dwelling&#39;s covenant crystal
        /// </summary>
        public uint objectID;

        /// <summary>
        /// TODO
        /// </summary>
        public HouseProfile houseProfile;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            houseProfile = new HouseProfile();
            houseProfile.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Query your house info, during signin
    /// </summary>
    public class House_QueryHouse_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Abandons your house
    /// </summary>
    public class House_AbandonHouse_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Revokes a player&#39;s corpse looting permission, /permit remove
    /// </summary>
    public class Character_RemovePlayerPermission_C2S : IACMessageType {
        /// <summary>
        /// Name of player to remove permission to loot the playes corpses
        /// </summary>
        public string targetName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            targetName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Pay rent for a house
    /// </summary>
    public class House_RentHouse_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint slumlord;

        /// <summary>
        /// items being used to pay the house rent
        /// </summary>
        public PackableList<uint> items;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            slumlord = BinaryHelpers.ReadUInt32(buffer);
            items = new PackableList<uint>();
            items.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Sets a new fill complevel for a component
    /// </summary>
    public class Character_SetDesiredComponentLevel_C2S : IACMessageType {
        /// <summary>
        /// class id of the component
        /// </summary>
        public uint wcid;

        /// <summary>
        /// TODO
        /// </summary>
        public uint amount;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            wcid = BinaryHelpers.ReadUInt32(buffer);
            amount = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// House panel information for owners.
    /// </summary>
    public class House_HouseData_S2C : IACMessageType {
        /// <summary>
        /// the house data
        /// </summary>
        public HouseData houseData;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            houseData = new HouseData();
            houseData.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// House Data
    /// </summary>
    public class House_HouseStatus_S2C : IACMessageType {
        /// <summary>
        /// Type of message to display
        /// </summary>
        public uint noticeType;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            noticeType = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Update Rent Time
    /// </summary>
    public class House_UpdateRentTime_S2C : IACMessageType {
        /// <summary>
        /// when the current maintenance period began (Unix timestamp)
        /// </summary>
        public uint rentTime;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            rentTime = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Update Rent Payment
    /// </summary>
    public class House_UpdateRentPayment_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public PackableList<HousePayment> rent;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            rent = new PackableList<HousePayment>();
            rent.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Adds a guest to your house guest list
    /// </summary>
    public class House_AddPermanentGuest_C2S : IACMessageType {
        /// <summary>
        /// Player name to add to your house guest list
        /// </summary>
        public string guestName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            guestName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Removes a specific player from your house guest list, /house guest remove
    /// </summary>
    public class House_RemovePermanentGuest_C2S : IACMessageType {
        /// <summary>
        /// Player name to remove from your house guest list
        /// </summary>
        public string guestName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            guestName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Sets your house open status
    /// </summary>
    public class House_SetOpenHouseStatus_C2S : IACMessageType {
        /// <summary>
        /// Whether the house is open or not
        /// </summary>
        public bool openHouse;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            openHouse = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Update Restrictions
    /// </summary>
    public class House_UpdateRestrictions_S2C : IACMessageType {
        /// <summary>
        /// Sequence value for restrictions list for this house
        /// </summary>
        public byte sequence;

        /// <summary>
        /// Object having restrictions updated
        /// </summary>
        public uint sender;

        /// <summary>
        /// Restrictions database
        /// </summary>
        public RestrictionDB db;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            sender = BinaryHelpers.ReadUInt32(buffer);
            db = new RestrictionDB();
            db.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Changes a specific players storage permission, /house storage add/remove
    /// </summary>
    public class House_ChangeStoragePermission_C2S : IACMessageType {
        /// <summary>
        /// Player name to boot from your house
        /// </summary>
        public string guestName;

        /// <summary>
        /// Whether the player has permission on your storage
        /// </summary>
        public bool hasPermission;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            guestName = BinaryHelpers.ReadString(buffer);
            hasPermission = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Boots a specific player from your house /house boot
    /// </summary>
    public class House_BootSpecificHouseGuest_C2S : IACMessageType {
        /// <summary>
        /// Player name to boot from your house
        /// </summary>
        public string guestName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            guestName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Removes all storage permissions, /house storage remove_all
    /// </summary>
    public class House_RemoveAllStoragePermission_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Requests your full guest list, /house guest list
    /// </summary>
    public class House_RequestFullGuestList_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Sets the allegiance message of the day, /allegiance motd set
    /// </summary>
    public class Allegiance_SetMotd_C2S : IACMessageType {
        /// <summary>
        /// Text motd to display
        /// </summary>
        public string msg;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Query the motd, /allegiance motd
    /// </summary>
    public class Allegiance_QueryMotd_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Clear the motd, /allegiance motd clear
    /// </summary>
    public class Allegiance_ClearMotd_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// House Guest List
    /// </summary>
    public class House_UpdateHAR_S2C : IACMessageType {
        /// <summary>
        /// Set of house access records
        /// </summary>
        public HAR har;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            har = new HAR();
            har.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Gets SlumLord info, sent after getting a failed house transaction
    /// </summary>
    public class House_QueryLord_C2S : IACMessageType {
        /// <summary>
        /// SlumLord ID to request info for
        /// </summary>
        public uint lord;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            lord = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// House Profile
    /// </summary>
    public class House_HouseTransaction_S2C : IACMessageType {
        /// <summary>
        /// Type of message to display
        /// </summary>
        public uint noticeType;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            noticeType = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Adds all to your storage permissions, /house storage add -all
    /// </summary>
    public class House_AddAllStoragePermission_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Removes all guests, /house guest remove_all
    /// </summary>
    public class House_RemoveAllPermanentGuests_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Boot everyone from your house, /house boot -all
    /// </summary>
    public class House_BootEveryone_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Teleports you to your house, /house recall
    /// </summary>
    public class House_TeleToHouse_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Queries an item&#39;s mana
    /// </summary>
    public class Item_QueryItemMana_C2S : IACMessageType {
        /// <summary>
        /// ID of object whos mana is being queried
        /// </summary>
        public uint target;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Update an item&#39;s mana bar.
    /// </summary>
    public class Item_QueryItemManaResponse_S2C : IACMessageType {
        /// <summary>
        /// the object ID of the item
        /// </summary>
        public uint targetID;

        /// <summary>
        /// the amount of mana remaining, scaled from 0.0 (none) to 1.0 (full)
        /// </summary>
        public float mana;

        /// <summary>
        /// show mana bar: 0=no, 1=yes
        /// </summary>
        public bool success;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            targetID = BinaryHelpers.ReadUInt32(buffer);
            mana = BinaryHelpers.ReadSingle(buffer);
            success = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Modify whether house hooks are visibile or not, /house hooks on/off
    /// </summary>
    public class House_SetHooksVisibility_C2S : IACMessageType {
        /// <summary>
        /// Whether hooks are visible or not
        /// </summary>
        public bool visible;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            visible = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Modify whether allegiance members are guests, /house guest add_allegiance/remove_allegiance
    /// </summary>
    public class House_ModifyAllegianceGuestPermission_C2S : IACMessageType {
        /// <summary>
        /// Whether we are adding or removing permissions
        /// </summary>
        public bool add;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            add = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Modify whether allegiance members can access storage, /house storage add_allegiance/remove_allegiance
    /// </summary>
    public class House_ModifyAllegianceStoragePermission_C2S : IACMessageType {
        /// <summary>
        /// Whether we are adding or removing permissions
        /// </summary>
        public bool add;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            add = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Joins a chess game
    /// </summary>
    public class Game_Join_C2S : IACMessageType {
        /// <summary>
        /// ID of the game the player is joining
        /// </summary>
        public uint gameID;

        /// <summary>
        /// Which team the player is joining as
        /// </summary>
        public uint whichTeam;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            gameID = BinaryHelpers.ReadUInt32(buffer);
            whichTeam = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Quits a chess game
    /// </summary>
    public class Game_Quit_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Makes a chess move
    /// </summary>
    public class Game_Move_C2S : IACMessageType {
        /// <summary>
        /// Current x location of piece being moved
        /// </summary>
        public int xFrom;

        /// <summary>
        /// Current y location of piece being moved
        /// </summary>
        public int yFrom;

        /// <summary>
        /// Destination x location of piece being moved
        /// </summary>
        public int xTo;

        /// <summary>
        /// Destination y location of piece being moved
        /// </summary>
        public int yTo;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            xFrom = BinaryHelpers.ReadInt32(buffer);
            yFrom = BinaryHelpers.ReadInt32(buffer);
            xTo = BinaryHelpers.ReadInt32(buffer);
            yTo = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Skip a move?
    /// </summary>
    public class Game_MovePass_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Offer or confirm stalemate
    /// </summary>
    public class Game_Stalemate_C2S : IACMessageType {
        /// <summary>
        /// Whether stalemate offer is active or not
        /// </summary>
        public bool on;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            on = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Lists available house /house available
    /// </summary>
    public class House_ListAvailableHouses_C2S : IACMessageType {
        /// <summary>
        /// Type of house being listed
        /// </summary>
        public HouseType houseType;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            houseType = (HouseType)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Display a list of available dwellings in the chat window.
    /// </summary>
    public class House_AvailableHouses_S2C : IACMessageType {
        /// <summary>
        /// The type of house (1=cottage, 2=villa, 3=mansion, 4=apartment)
        /// </summary>
        public HouseType houseType;

        /// <summary>
        /// Landcell location of the houses
        /// </summary>
        public PackableList<uint> houses;

        /// <summary>
        /// The total number of houses of this type available
        /// </summary>
        public int numHouses;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            houseType = (HouseType)BinaryHelpers.ReadUInt32(buffer);
            houses = new PackableList<uint>();
            houses.ReadFromBuffer(buffer);
            numHouses = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Display a confirmation panel.
    /// </summary>
    public class Character_ConfirmationRequest_S2C : IACMessageType {
        /// <summary>
        /// the type of confirmation panel to display
        /// </summary>
        public ConfirmationType confirmationType;

        /// <summary>
        /// sequence number
        /// </summary>
        public uint contextID;

        /// <summary>
        /// text to be included in the confirmation panel message
        /// </summary>
        public string text;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            confirmationType = (ConfirmationType)BinaryHelpers.ReadUInt32(buffer);
            contextID = BinaryHelpers.ReadUInt32(buffer);
            text = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Confirms a dialog
    /// </summary>
    public class Character_ConfirmationResponse_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public ConfirmationType confirmType;

        /// <summary>
        /// TODO
        /// </summary>
        public uint context;

        /// <summary>
        /// TODO
        /// </summary>
        public bool accepted;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            confirmType = (ConfirmationType)BinaryHelpers.ReadUInt32(buffer);
            context = BinaryHelpers.ReadUInt32(buffer);
            accepted = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Confirmation done
    /// </summary>
    public class Character_ConfirmationDone_S2C : IACMessageType {
        /// <summary>
        /// the type of confirmation panel being closed
        /// </summary>
        public ConfirmationType confirmationType;

        /// <summary>
        /// sequence number
        /// </summary>
        public uint contextID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            confirmationType = (ConfirmationType)BinaryHelpers.ReadUInt32(buffer);
            contextID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Boots a player from the allegiance, optionally all characters on their account
    /// </summary>
    public class Allegiance_BreakAllegianceBoot_C2S : IACMessageType {
        /// <summary>
        /// Name of character to boot
        /// </summary>
        public string booteeName;

        /// <summary>
        /// Whether to boot all characters on their account
        /// </summary>
        public bool accountBoot;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            booteeName = BinaryHelpers.ReadString(buffer);
            accountBoot = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Teleports player to their allegiance housing, /house mansion_recall
    /// </summary>
    public class House_TeleToMansion_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Player is commiting suicide
    /// </summary>
    public class Character_Suicide_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Display an allegiance login/logout message in the chat window.
    /// </summary>
    public class Allegiance_AllegianceLoginNotificationEvent_S2C : IACMessageType {
        /// <summary>
        /// the object ID of the player logging in or out
        /// </summary>
        public uint member;

        /// <summary>
        /// 0=logout, 1=login
        /// </summary>
        public bool nowLoggedIn;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            member = BinaryHelpers.ReadUInt32(buffer);
            nowLoggedIn = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Request allegiance info for a player
    /// </summary>
    public class Allegiance_AllegianceInfoRequest_C2S : IACMessageType {
        /// <summary>
        /// Name of player whom the request is targeting
        /// </summary>
        public string targetName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            targetName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Returns data for a player&#39;s allegiance information
    /// </summary>
    public class Allegiance_AllegianceInfoResponseEvent_S2C : IACMessageType {
        /// <summary>
        /// Target of the request
        /// </summary>
        public uint target;

        /// <summary>
        /// Allegiance Profile Data
        /// </summary>
        public AllegianceProfile prof;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
            prof = new AllegianceProfile();
            prof.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Salvages items
    /// </summary>
    public class Inventory_CreateTinkeringTool_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint toolID;

        /// <summary>
        /// Set of object ID&#39;s to be salvaged
        /// </summary>
        public PackableList<uint> items;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            toolID = BinaryHelpers.ReadUInt32(buffer);
            items = new PackableList<uint>();
            items.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Joining game response
    /// </summary>
    public class Game_JoinGameResponse_S2C : IACMessageType {
        /// <summary>
        /// Some kind of identifier for this game
        /// </summary>
        public uint idGame;

        /// <summary>
        /// -1 indicates failure, otherwise which team you are for this game
        /// </summary>
        public int team;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            idGame = BinaryHelpers.ReadUInt32(buffer);
            team = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Start game
    /// </summary>
    public class Game_StartGame_S2C : IACMessageType {
        /// <summary>
        /// Some kind of identifier for this game
        /// </summary>
        public uint idGame;

        /// <summary>
        /// Which team that should go first
        /// </summary>
        public int team;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            idGame = BinaryHelpers.ReadUInt32(buffer);
            team = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Move response
    /// </summary>
    public class Game_MoveResponse_S2C : IACMessageType {
        /// <summary>
        /// Some kind of identifier for this game
        /// </summary>
        public uint idGame;

        /// <summary>
        /// If less than or equal to 0, then failure
        /// </summary>
        public ChessMoveResult moveResult;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            idGame = BinaryHelpers.ReadUInt32(buffer);
            moveResult = (ChessMoveResult)BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Opponent Turn
    /// </summary>
    public class Game_OpponentTurn_S2C : IACMessageType {
        /// <summary>
        /// Some kind of identifier for this game
        /// </summary>
        public uint idGame;

        /// <summary>
        /// Team making this move
        /// </summary>
        public int team;

        /// <summary>
        /// Data related to the piece move
        /// </summary>
        public GameMoveData gameMoveData;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            idGame = BinaryHelpers.ReadUInt32(buffer);
            team = BinaryHelpers.ReadInt32(buffer);
            gameMoveData = new GameMoveData();
            gameMoveData.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Opponent Stalemate State
    /// </summary>
    public class Game_OpponentStalemateState_S2C : IACMessageType {
        /// <summary>
        /// Some kind of identifier for this game
        /// </summary>
        public uint idGame;

        /// <summary>
        /// Team
        /// </summary>
        public int team;

        /// <summary>
        /// 1 = offering stalemate, 0 = retracting stalemate
        /// </summary>
        public bool on;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            idGame = BinaryHelpers.ReadUInt32(buffer);
            team = BinaryHelpers.ReadInt32(buffer);
            on = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Changes the spell book filter
    /// </summary>
    public class Character_SpellbookFilterEvent_C2S : IACMessageType {
        /// <summary>
        /// Mask containing the different filters applied to the spellbook
        /// </summary>
        public SpellBookFilterOptions options;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            options = (SpellBookFilterOptions)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Display a status message in the chat window.
    /// </summary>
    public class Communication_WeenieError_S2C : IACMessageType {
        /// <summary>
        /// the type of status message to display
        /// </summary>
        public StatusMessage type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            type = (StatusMessage)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Display a parameterized status message in the chat window.
    /// </summary>
    public class Communication_WeenieErrorWithString_S2C : IACMessageType {
        /// <summary>
        /// the type of status message to display
        /// </summary>
        public StatusMessage type;

        /// <summary>
        /// text to be included in the status message
        /// </summary>
        public string text;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            type = (StatusMessage)BinaryHelpers.ReadUInt32(buffer);
            text = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// End of Chess game
    /// </summary>
    public class Game_GameOver_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint idGame;

        /// <summary>
        /// Which team was the winner for this game
        /// </summary>
        public int teamWinner;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            idGame = BinaryHelpers.ReadUInt32(buffer);
            teamWinner = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Teleport to the marketplace
    /// </summary>
    public class Character_TeleToMarketplace_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Enter PKLite mode
    /// </summary>
    public class Character_EnterPKLite_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Fellowship Assign a new leader
    /// </summary>
    public class Fellowship_AssignNewLeader_C2S : IACMessageType {
        /// <summary>
        /// ID of player to make the new leader of the fellowship
        /// </summary>
        public uint target;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            target = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Fellowship Change openness
    /// </summary>
    public class Fellowship_ChangeFellowOpeness_C2S : IACMessageType {
        /// <summary>
        /// Sets whether the fellowship is open or not
        /// </summary>
        public bool open;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            open = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Set Turbine Chat channel numbers.
    /// </summary>
    public class Communication_ChatRoomTracker_S2C : IACMessageType {
        /// <summary>
        /// the channel number of the allegiance channel
        /// </summary>
        public uint allegianceRoomID;

        /// <summary>
        /// the channel number of the general channel
        /// </summary>
        public uint generalChatRoomID;

        /// <summary>
        /// the channel number of the trade channel
        /// </summary>
        public uint tradeChatRoomID;

        /// <summary>
        /// the channel number of the looking-for-group channel
        /// </summary>
        public uint LFGChatRoomID;

        /// <summary>
        /// the channel number of the roleplay channel
        /// </summary>
        public uint roleplayChatRoomID;

        /// <summary>
        /// the channel number of the olthoi channel
        /// </summary>
        public uint olthoiChatRoomID;

        /// <summary>
        /// the channel number of the society channel
        /// </summary>
        public uint societyChatRoomID;

        /// <summary>
        /// the channel number of the Celestial Hand channel
        /// </summary>
        public uint societyCelHanChatRoomID;

        /// <summary>
        /// the channel number of the Eldrich Web channel
        /// </summary>
        public uint societyEldWebChatRoomID;

        /// <summary>
        /// the channel number of the Radiant Blood channel
        /// </summary>
        public uint societyRadBloChatRoomID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            allegianceRoomID = BinaryHelpers.ReadUInt32(buffer);
            generalChatRoomID = BinaryHelpers.ReadUInt32(buffer);
            tradeChatRoomID = BinaryHelpers.ReadUInt32(buffer);
            LFGChatRoomID = BinaryHelpers.ReadUInt32(buffer);
            roleplayChatRoomID = BinaryHelpers.ReadUInt32(buffer);
            olthoiChatRoomID = BinaryHelpers.ReadUInt32(buffer);
            societyChatRoomID = BinaryHelpers.ReadUInt32(buffer);
            societyCelHanChatRoomID = BinaryHelpers.ReadUInt32(buffer);
            societyEldWebChatRoomID = BinaryHelpers.ReadUInt32(buffer);
            societyRadBloChatRoomID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Boots a player from the allegiance chat
    /// </summary>
    public class Allegiance_AllegianceChatBoot_C2S : IACMessageType {
        /// <summary>
        /// Character name being booted
        /// </summary>
        public string charName;

        /// <summary>
        /// Reason for getting booted
        /// </summary>
        public string reason;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            charName = BinaryHelpers.ReadString(buffer);
            reason = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Bans a player from the allegiance
    /// </summary>
    public class Allegiance_AddAllegianceBan_C2S : IACMessageType {
        /// <summary>
        /// Character name being banned
        /// </summary>
        public string charName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            charName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Removes a player ban from the allegiance
    /// </summary>
    public class Allegiance_RemoveAllegianceBan_C2S : IACMessageType {
        /// <summary>
        /// Character name being unbanned
        /// </summary>
        public string charName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            charName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Display allegiance bans
    /// </summary>
    public class Allegiance_ListAllegianceBans_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Removes an allegiance officer
    /// </summary>
    public class Allegiance_RemoveAllegianceOfficer_C2S : IACMessageType {
        /// <summary>
        /// Character name being removed
        /// </summary>
        public string charName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            charName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// List allegiance officers
    /// </summary>
    public class Allegiance_ListAllegianceOfficers_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Clear allegiance officers
    /// </summary>
    public class Allegiance_ClearAllegianceOfficers_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Recalls to players allegiance hometown
    /// </summary>
    public class Allegiance_RecallAllegianceHometown_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// TODO: QueryPluginList
    /// </summary>
    public class Admin_QueryPluginList_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Admin Returns a plugin list response
    /// </summary>
    public class Admin_QueryPluginListResponse_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint context;

        /// <summary>
        /// TODO
        /// </summary>
        public string pluginList;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            context = BinaryHelpers.ReadUInt32(buffer);
            pluginList = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// TODO: QueryPlugin
    /// </summary>
    public class Admin_QueryPlugin_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Admin Returns plugin info
    /// </summary>
    public class Admin_QueryPluginResponse_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint context;

        /// <summary>
        /// TODO
        /// </summary>
        public bool success;

        /// <summary>
        /// TODO
        /// </summary>
        public string pluginName;

        /// <summary>
        /// TODO
        /// </summary>
        public string pluginAuthor;

        /// <summary>
        /// TODO
        /// </summary>
        public string pluginEmail;

        /// <summary>
        /// TODO
        /// </summary>
        public string pluginWebpage;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            context = BinaryHelpers.ReadUInt32(buffer);
            success = BinaryHelpers.ReadBool(buffer);
            pluginName = BinaryHelpers.ReadString(buffer);
            pluginAuthor = BinaryHelpers.ReadString(buffer);
            pluginEmail = BinaryHelpers.ReadString(buffer);
            pluginWebpage = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// TODO: QueryPluginResponse
    /// </summary>
    public class Admin_QueryPluginResponse2_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Salvage operation results
    /// </summary>
    public class Inventory_SalvageOperationsResultData_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public SalvageOperationsResultData operationsResultData;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            operationsResultData = new SalvageOperationsResultData();
            operationsResultData.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Private Remove Int Event
    /// </summary>
    public class Qualities_PrivateRemoveInt64Event_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// TODO
        /// </summary>
        public Int64PropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            type = (Int64PropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Private Remove Int Event
    /// </summary>
    public class Qualities_RemoveInt64Event_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public byte sequence;

        /// <summary>
        /// sender ID
        /// </summary>
        public uint sender;

        /// <summary>
        /// TODO
        /// </summary>
        public Int64PropertyID type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            sender = BinaryHelpers.ReadUInt32(buffer);
            type = (Int64PropertyID)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// A message to be displayed in the chat window, spoken by a nearby player, NPC or creature
    /// </summary>
    public class Communication_HearSpeech_S2C : IACMessageType {
        /// <summary>
        /// message text
        /// </summary>
        public string msg;

        /// <summary>
        /// sender name
        /// </summary>
        public string senderName;

        /// <summary>
        /// sender ID
        /// </summary>
        public uint senderID;

        /// <summary>
        /// message type
        /// </summary>
        public ChatMessageType type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
            senderName = BinaryHelpers.ReadString(buffer);
            senderID = BinaryHelpers.ReadUInt32(buffer);
            type = (ChatMessageType)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// A message to be displayed in the chat window, spoken by a nearby player, NPC or creature
    /// </summary>
    public class Communication_HearRangedSpeech_S2C : IACMessageType {
        /// <summary>
        /// message text
        /// </summary>
        public string msg;

        /// <summary>
        /// sender name
        /// </summary>
        public string senderName;

        /// <summary>
        /// sender ID, must be between 0x50000001 and 0x6FFFFFFF to appear as clickable
        /// </summary>
        public uint senderID;

        /// <summary>
        /// broadcast range
        /// </summary>
        public float range;

        /// <summary>
        /// message type
        /// </summary>
        public ChatMessageType type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
            senderName = BinaryHelpers.ReadString(buffer);
            senderID = BinaryHelpers.ReadUInt32(buffer);
            range = BinaryHelpers.ReadSingle(buffer);
            type = (ChatMessageType)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Someone has sent you a @tell.
    /// </summary>
    public class Communication_HearDirectSpeech_S2C : IACMessageType {
        /// <summary>
        /// the message text
        /// </summary>
        public string msg;

        /// <summary>
        /// the name of the creature sending you the message
        /// </summary>
        public string sender;

        /// <summary>
        /// the object ID of the creature sending you the message
        /// </summary>
        public uint senderID;

        /// <summary>
        /// the object ID of the recipient of the message (should be you)
        /// </summary>
        public uint targetID;

        /// <summary>
        /// the message type, controls color and @filter processing
        /// </summary>
        public ChatMessageType type;

        /// <summary>
        /// doesn&#39;t seem to be used by the client
        /// </summary>
        public uint secretFlags;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            msg = BinaryHelpers.ReadString(buffer);
            sender = BinaryHelpers.ReadString(buffer);
            senderID = BinaryHelpers.ReadUInt32(buffer);
            targetID = BinaryHelpers.ReadUInt32(buffer);
            type = (ChatMessageType)BinaryHelpers.ReadUInt32(buffer);
            secretFlags = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Create or join a fellowship
    /// </summary>
    public class Fellowship_FullUpdate_S2C : IACMessageType {
        /// <summary>
        /// Full set of fellowship information
        /// </summary>
        public Fellowship fellowship;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            fellowship = new Fellowship();
            fellowship.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Disband your fellowship.
    /// </summary>
    public class Fellowship_Disband_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Add/Update a member to your fellowship.
    /// </summary>
    public class Fellowship_UpdateFellow_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public Fellow fellow;

        /// <summary>
        /// TODO
        /// </summary>
        public FellowUpdateType updateType;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            fellow = new Fellow();
            fellow.ReadFromBuffer(buffer);
            updateType = (FellowUpdateType)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Add a spell to your spellbook.
    /// </summary>
    public class Magic_UpdateSpell_S2C : IACMessageType {
        /// <summary>
        /// the spell ID of the new spell
        /// </summary>
        public LayeredSpellID spell;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            spell = new LayeredSpellID();
            spell.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Apply an enchantment to your character.
    /// </summary>
    public class Magic_UpdateEnchantment_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public Enchantment enchantment;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            enchantment = new Enchantment();
            enchantment.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Remove an enchantment from your character.
    /// </summary>
    public class Magic_RemoveEnchantment_S2C : IACMessageType {
        /// <summary>
        /// the spell ID of the enchantment to be removed
        /// </summary>
        public LayeredSpellID spell;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            spell = new LayeredSpellID();
            spell.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Update multiple enchantments from your character.
    /// </summary>
    public class Magic_UpdateMultipleEnchantments_S2C : IACMessageType {
        /// <summary>
        /// List of enchantments getting updated
        /// </summary>
        public PackableList<Enchantment> enchantments;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            enchantments = new PackableList<Enchantment>();
            enchantments.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Remove multiple enchantments from your character.
    /// </summary>
    public class Magic_RemoveMultipleEnchantments_S2C : IACMessageType {
        /// <summary>
        /// List of enchantments getting removed
        /// </summary>
        public PackableList<LayeredSpellID> enchantments;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            enchantments = new PackableList<LayeredSpellID>();
            enchantments.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Silently remove all enchantments from your character, e.g. when you die (no message in the chat window).
    /// </summary>
    public class Magic_PurgeEnchantments_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Silently remove An enchantment from your character.
    /// </summary>
    public class Magic_DispelEnchantment_S2C : IACMessageType {
        /// <summary>
        /// the spell ID of the enchantment to be removed
        /// </summary>
        public LayeredSpellID spell;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            spell = new LayeredSpellID();
            spell.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Silently remove multiple enchantments from your character (no message in the chat window).
    /// </summary>
    public class Magic_DispelMultipleEnchantments_S2C : IACMessageType {
        /// <summary>
        /// List of enchantments getting removed
        /// </summary>
        public PackableList<LayeredSpellID> enchantments;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            enchantments = new PackableList<LayeredSpellID>();
            enchantments.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// A portal storm is brewing.
    /// </summary>
    public class Misc_PortalStormBrewing_S2C : IACMessageType {
        /// <summary>
        /// Less than or equal to 0.0 resets timer, otherwise sets timer
        /// </summary>
        public float extent;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            extent = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// A portal storm is imminent.
    /// </summary>
    public class Misc_PortalStormImminent_S2C : IACMessageType {
        /// <summary>
        /// Less than or equal to 0.0 resets timer, otherwise sets timer
        /// </summary>
        public float extent;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            extent = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// You have been portal stormed.
    /// </summary>
    public class Misc_PortalStorm_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// The portal storm has subsided.
    /// </summary>
    public class Misc_PortalStormSubsided_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Set or update a Character Int property value
    /// </summary>
    public class Qualities_PrivateUpdateInt_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// Int property ID
        /// </summary>
        public IntPropertyID key;

        /// <summary>
        /// Int property value
        /// </summary>
        public int value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (IntPropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update an Object Int property value
    /// </summary>
    public class Qualities_UpdateInt_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// Int property ID
        /// </summary>
        public IntPropertyID key;

        /// <summary>
        /// Int property value
        /// </summary>
        public int value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (IntPropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Int64 property value
    /// </summary>
    public class Qualities_PrivateUpdateInt64_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// Int64 property ID
        /// </summary>
        public Int64PropertyID key;

        /// <summary>
        /// Int64 property value
        /// </summary>
        public long value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (Int64PropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadInt64(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Int64 property value
    /// </summary>
    public class Qualities_UpdateInt64_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// Int64 property ID
        /// </summary>
        public Int64PropertyID key;

        /// <summary>
        /// Int64 property value
        /// </summary>
        public long value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (Int64PropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadInt64(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Boolean property value
    /// </summary>
    public class Qualities_PrivateUpdateBool_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// Boolean property ID
        /// </summary>
        public BooleanPropertyID key;

        /// <summary>
        /// Boolean property value (0=False, 1=True)
        /// </summary>
        public bool value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (BooleanPropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Set or update an Object Boolean property value
    /// </summary>
    public class Qualities_UpdateBool_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// Boolean property ID
        /// </summary>
        public BooleanPropertyID key;

        /// <summary>
        /// Boolean property value (0=False, 1=True)
        /// </summary>
        public bool value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (BooleanPropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Set or update an Object float property value
    /// </summary>
    public class Qualities_PrivateUpdateFloat_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// Float property ID
        /// </summary>
        public FloatPropertyID key;

        /// <summary>
        /// Float property value
        /// </summary>
        public float value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (FloatPropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Set or update an Object float property value
    /// </summary>
    public class Qualities_UpdateFloat_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// Float property ID
        /// </summary>
        public FloatPropertyID key;

        /// <summary>
        /// Float property value
        /// </summary>
        public float value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (FloatPropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Set or update an Object String property value
    /// </summary>
    public class Qualities_PrivateUpdateString_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// String property ID
        /// </summary>
        public StringPropertyID key;

        /// <summary>
        /// String property value
        /// </summary>
        public string value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (StringPropertyID)BinaryHelpers.ReadUInt32(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
            value = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Set or update an Object String property value
    /// </summary>
    public class Qualities_UpdateString_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// String property ID
        /// </summary>
        public StringPropertyID key;

        /// <summary>
        /// String property value
        /// </summary>
        public string value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (StringPropertyID)BinaryHelpers.ReadUInt32(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
            value = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Set or update an Object DID property value
    /// </summary>
    public class Qualities_PrivateUpdateDataID_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// Data property ID
        /// </summary>
        public DataPropertyID key;

        /// <summary>
        /// Resource property value
        /// </summary>
        public uint value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (DataPropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update an Object DID property value
    /// </summary>
    public class Qualities_UpdateDataID_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// Data property ID
        /// </summary>
        public DataPropertyID key;

        /// <summary>
        /// Resource property value
        /// </summary>
        public uint value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (DataPropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update a IID property value
    /// </summary>
    public class Qualities_PrivateUpdateInstanceID_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// Instance property ID
        /// </summary>
        public InstancePropertyID key;

        /// <summary>
        /// Link property value
        /// </summary>
        public uint value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (InstancePropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update an Object IID property value
    /// </summary>
    public class Qualities_UpdateInstanceID_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// Instance property ID
        /// </summary>
        public InstancePropertyID key;

        /// <summary>
        /// Link property value
        /// </summary>
        public uint value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (InstancePropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Position property value
    /// </summary>
    public class Qualities_PrivateUpdatePosition_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// Position property ID
        /// </summary>
        public PositionPropertyID key;

        /// <summary>
        /// Position property value
        /// </summary>
        public Position value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (PositionPropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = new Position();
            value.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Position property value
    /// </summary>
    public class Qualities_UpdatePosition_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// Position property ID
        /// </summary>
        public PositionPropertyID key;

        /// <summary>
        /// Position property value
        /// </summary>
        public Position value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (PositionPropertyID)BinaryHelpers.ReadUInt32(buffer);
            value = new Position();
            value.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Skill value
    /// </summary>
    public class Qualities_PrivateUpdateSkill_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// skill ID
        /// </summary>
        public SkillID key;

        /// <summary>
        /// skill information
        /// </summary>
        public Skill value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (SkillID)BinaryHelpers.ReadUInt32(buffer);
            value = new Skill();
            value.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Skill value
    /// </summary>
    public class Qualities_UpdateSkill_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// skill ID
        /// </summary>
        public SkillID key;

        /// <summary>
        /// skill information
        /// </summary>
        public Skill value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (SkillID)BinaryHelpers.ReadUInt32(buffer);
            value = new Skill();
            value.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Skill Level
    /// </summary>
    public class Qualities_PrivateUpdateSkillLevel_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// skill ID
        /// </summary>
        public SkillID key;

        /// <summary>
        /// skill level value
        /// </summary>
        public uint value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (SkillID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Skill Level
    /// </summary>
    public class Qualities_UpdateSkillLevel_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// skill ID
        /// </summary>
        public SkillID key;

        /// <summary>
        /// skill level value
        /// </summary>
        public uint value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (SkillID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Skill state
    /// </summary>
    public class Qualities_PrivateUpdateSkillAC_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// skill ID
        /// </summary>
        public SkillID key;

        /// <summary>
        /// skill state
        /// </summary>
        public SkillState value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (SkillID)BinaryHelpers.ReadUInt32(buffer);
            value = (SkillState)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Skill state
    /// </summary>
    public class Qualities_UpdateSkillAC_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// skill ID
        /// </summary>
        public SkillID key;

        /// <summary>
        /// skill state
        /// </summary>
        public SkillState value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (SkillID)BinaryHelpers.ReadUInt32(buffer);
            value = (SkillState)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Attribute value
    /// </summary>
    public class Qualities_PrivateUpdateAttribute_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// attribute ID
        /// </summary>
        public AttributeID key;

        /// <summary>
        /// attribute information
        /// </summary>
        public Attribute value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (AttributeID)BinaryHelpers.ReadUInt32(buffer);
            value = new Attribute();
            value.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Attribute value
    /// </summary>
    public class Qualities_UpdateAttribute_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// attribute ID
        /// </summary>
        public AttributeID key;

        /// <summary>
        /// attribute information
        /// </summary>
        public Attribute value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (AttributeID)BinaryHelpers.ReadUInt32(buffer);
            value = new Attribute();
            value.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Attribute Level
    /// </summary>
    public class Qualities_PrivateUpdateAttributeLevel_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// attribute ID
        /// </summary>
        public AttributeID key;

        /// <summary>
        /// current value
        /// </summary>
        public uint value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (AttributeID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Attribute Level
    /// </summary>
    public class Qualities_UpdateAttributeLevel_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// attribute ID
        /// </summary>
        public AttributeID key;

        /// <summary>
        /// current value
        /// </summary>
        public uint value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (AttributeID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Vital value
    /// </summary>
    public class Qualities_PrivateUpdateAttribute2nd_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// vital ID
        /// </summary>
        public VitalID key;

        /// <summary>
        /// vital information
        /// </summary>
        public SecondaryAttribute value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (VitalID)BinaryHelpers.ReadUInt32(buffer);
            value = new SecondaryAttribute();
            value.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Vital value
    /// </summary>
    public class Qualities_UpdateAttribute2nd_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// vital ID
        /// </summary>
        public VitalID key;

        /// <summary>
        /// vital information
        /// </summary>
        public SecondaryAttribute value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (VitalID)BinaryHelpers.ReadUInt32(buffer);
            value = new SecondaryAttribute();
            value.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Vital value
    /// </summary>
    public class Qualities_PrivateUpdateAttribute2ndLevel_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// vital ID
        /// </summary>
        public CurVitalID key;

        /// <summary>
        /// current value
        /// </summary>
        public uint value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            key = (CurVitalID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Set or update a Character Vital value
    /// </summary>
    public class Qualities_UpdateAttribute2ndLevel_S2C : IACMessageType {
        /// <summary>
        /// sequence number
        /// </summary>
        public byte sequence;

        /// <summary>
        /// object ID
        /// </summary>
        public uint objectId;

        /// <summary>
        /// vital ID
        /// </summary>
        public CurVitalID key;

        /// <summary>
        /// current value
        /// </summary>
        public uint value;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            sequence = BinaryHelpers.ReadByte(buffer);
            objectId = BinaryHelpers.ReadUInt32(buffer);
            key = (CurVitalID)BinaryHelpers.ReadUInt32(buffer);
            value = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Display a status message on the Action Viewscreen (the red text overlaid on the 3D area).
    /// </summary>
    public class Communication_TransientString_S2C : IACMessageType {
        /// <summary>
        /// the message text
        /// </summary>
        public string text;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            text = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Completes the barber interaction
    /// </summary>
    public class Character_FinishBarber_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint basePalette;

        /// <summary>
        /// TODO
        /// </summary>
        public uint headObject;

        /// <summary>
        /// TODO
        /// </summary>
        public uint headTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint defaultHeadTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint eyesTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint defaultEyesTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint noseTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint defaultNoseTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint mouthTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint defaultMouthTexture;

        /// <summary>
        /// TODO
        /// </summary>
        public uint skinPalette;

        /// <summary>
        /// TODO
        /// </summary>
        public uint hairPalette;

        /// <summary>
        /// TODO
        /// </summary>
        public uint eyesPalette;

        /// <summary>
        /// TODO
        /// </summary>
        public uint setupID;

        /// <summary>
        /// Specifies the toggle option for some races, such as floating empyrean or flaming head on undead
        /// </summary>
        public int option1;

        /// <summary>
        /// Seems to be unused
        /// </summary>
        public int option2;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            basePalette = BinaryHelpers.ReadPackedDWORD(buffer);
            headObject = BinaryHelpers.ReadPackedDWORD(buffer);
            headTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            defaultHeadTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            eyesTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            defaultEyesTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            noseTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            defaultNoseTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            mouthTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            defaultMouthTexture = BinaryHelpers.ReadPackedDWORD(buffer);
            skinPalette = BinaryHelpers.ReadPackedDWORD(buffer);
            hairPalette = BinaryHelpers.ReadPackedDWORD(buffer);
            eyesPalette = BinaryHelpers.ReadPackedDWORD(buffer);
            setupID = BinaryHelpers.ReadPackedDWORD(buffer);
            option1 = BinaryHelpers.ReadInt32(buffer);
            option2 = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// Remove all bad enchantments from your character.
    /// </summary>
    public class Magic_PurgeBadEnchantments_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Sends all contract data
    /// </summary>
    public class Social_SendClientContractTrackerTable_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public ContractTrackerTable contractTrackerTable;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            contractTrackerTable = new ContractTrackerTable();
            contractTrackerTable.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Updates a contract data
    /// </summary>
    public class Social_SendClientContractTracker_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public ContractTracker contractTracker;

        /// <summary>
        /// TODO
        /// </summary>
        public bool deleteContract;

        /// <summary>
        /// TODO
        /// </summary>
        public bool setAsDisplayContract;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            contractTracker = new ContractTracker();
            contractTracker.ReadFromBuffer(buffer);
            deleteContract = BinaryHelpers.ReadBool(buffer);
            setAsDisplayContract = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Abandons a contract
    /// </summary>
    public class Social_AbandonContract_C2S : IACMessageType {
        /// <summary>
        /// ID of contact being abandoned
        /// </summary>
        public uint contractID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            contractID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// This appears to be an admin command to change the environment (light, fog, sounds, colors)
    /// </summary>
    public class Admin_Environs_S2C : IACMessageType {
        /// <summary>
        /// ID of option set to change the environs
        /// </summary>
        public EnvrionChangeType envrionsOptions;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            envrionsOptions = (EnvrionChangeType)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Sets both the position and movement, such as when materializing at a lifestone
    /// </summary>
    public class Movement_PositionAndMovementEvent_S2C : IACMessageType {
        /// <summary>
        /// ObjectID of the character doing the animation
        /// </summary>
        public uint objectID;

        /// <summary>
        /// TODO
        /// </summary>
        public PositionPack position;

        /// <summary>
        /// Set of movement data
        /// </summary>
        public MovementData movementData;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            position = new PositionPack();
            position.ReadFromBuffer(buffer);
            movementData = new MovementData();
            movementData.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Performs a jump
    /// </summary>
    public class Movement_Jump_C2S : IACMessageType {
        /// <summary>
        /// set of jumping data
        /// </summary>
        public JumpPack jp;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            jp = new JumpPack();
            jp.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Move to state data
    /// </summary>
    public class Movement_MoveToState_C2S : IACMessageType {
        /// <summary>
        /// set of move to data, currently not in client, may not be used?
        /// </summary>
        public MoveToStatePack mtsp;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            mtsp = new MoveToStatePack();
            mtsp.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Performs a movement based on input
    /// </summary>
    public class Movement_DoMovementCommand_C2S : IACMessageType {
        /// <summary>
        /// motion command
        /// </summary>
        public uint motion;

        /// <summary>
        /// speed of movement
        /// </summary>
        public float speed;

        /// <summary>
        /// run key being held
        /// </summary>
        public uint holdKey;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            motion = BinaryHelpers.ReadUInt32(buffer);
            speed = BinaryHelpers.ReadSingle(buffer);
            holdKey = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Sent whenever a character changes their clothes. It contains the entire description of what their wearing (and possibly their facial features as well). This message is only sent for changes, when the character is first created, the body of this message is included inside the creation message.
    /// </summary>
    public class Item_ObjDescEvent_S2C : IACMessageType {
        /// <summary>
        /// The ID of character whose visual description is changing.
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Set of visual description information for the object
        /// </summary>
        public ObjDesc objDesc;

        /// <summary>
        /// The instance sequence value for the object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// The position sequence value for the object
        /// </summary>
        public ushort objectVisualDescSequence;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            objDesc = new ObjDesc();
            objDesc.ReadFromBuffer(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            objectVisualDescSequence = BinaryHelpers.ReadUInt16(buffer);
        }

    }

    /// <summary>
    /// Sets the player visual desc, TODO confirm this
    /// </summary>
    public class Character_SetPlayerVisualDesc_S2C : IACMessageType {
        /// <summary>
        /// Set of visual description information for the player
        /// </summary>
        public ObjDesc objDesc;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objDesc = new ObjDesc();
            objDesc.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Character creation screen initilised.
    /// </summary>
    public class Character_CharGenVerificationResponse_S2C : IACMessageType {
        /// <summary>
        /// Type of response
        /// </summary>
        public CharGenResponseType responseType;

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
            responseType = (CharGenResponseType)BinaryHelpers.ReadUInt32(buffer);
            switch ((int)responseType) {
                case 0x1:
                    gid = BinaryHelpers.ReadUInt32(buffer);
                    name = BinaryHelpers.ReadString(buffer);
                    secondsGreyedOut = BinaryHelpers.ReadUInt32(buffer);
                    if ((buffer.BaseStream.Position % 4) != 0) {
                        buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
                    }
                    break;
            }
        }

    }

    /// <summary>
    /// Sent when your subsciption is about to expire
    /// </summary>
    public class Login_AwaitingSubscriptionExpiration_S2C : IACMessageType {
        /// <summary>
        /// Time remaining before your subscription expires.
        /// </summary>
        public uint secondsRemaining;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            secondsRemaining = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Instructs the client to return to 2D mode - the character list.
    /// </summary>
    public class Login_LogOffCharacter_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Instructs the client to return to 2D mode - the character list.
    /// </summary>
    public class Login_LogOffCharacter_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Mark a character for deletetion.
    /// </summary>
    public class Character_CharacterDelete_C2S : IACMessageType {
        /// <summary>
        /// The account for the character
        /// </summary>
        public string account;

        /// <summary>
        /// Slot to delete
        /// </summary>
        public int slot;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            account = BinaryHelpers.ReadString(buffer);
            slot = BinaryHelpers.ReadInt32(buffer);
        }

    }

    /// <summary>
    /// A character was marked for deletetion.
    /// </summary>
    public class Character_CharacterDelete_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Character creation result
    /// </summary>
    public class Character_SendCharGenResult_C2S : IACMessageType {
        /// <summary>
        /// The account for the character
        /// </summary>
        public string account;

        /// <summary>
        /// The data for the character generation
        /// </summary>
        public CharGenResult charGenResult;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            account = BinaryHelpers.ReadString(buffer);
            charGenResult = new CharGenResult();
            charGenResult.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// The character to log in.
    /// </summary>
    public class Login_SendEnterWorld_C2S : IACMessageType {
        /// <summary>
        /// The character ID of the character to log in
        /// </summary>
        public uint gid;

        /// <summary>
        /// The account name associated with the character
        /// </summary>
        public string account;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            gid = BinaryHelpers.ReadUInt32(buffer);
            account = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// The list of characters on the current account.
    /// </summary>
    public class Login_LoginCharacterSet_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint status;

        /// <summary>
        /// The number of characters in the list.  Characters appear in the list ordered most-recently-used first, but are displayed alphabetically.
        /// </summary>
        public uint characterCount;

        /// <summary>
        /// TODO
        /// </summary>
        public List<CharacterIdentity> set = new List<CharacterIdentity>();

        /// <summary>
        /// This is a second list which goes into delSet, not sure what it is, deleted characters?
        /// </summary>
        public uint characterCount2;

        /// <summary>
        /// TODO
        /// </summary>
        public List<CharacterIdentity> delset = new List<CharacterIdentity>();

        /// <summary>
        /// The total count of character slots.
        /// </summary>
        public uint numAllowedCharacters;

        /// <summary>
        /// The name for this account.
        /// </summary>
        public string account;

        /// <summary>
        /// Whether or not Turbine Chat (Allegiance chat) enabled.
        /// </summary>
        public bool useTurbineChat;

        /// <summary>
        /// Whether or not this account has purchansed ToD
        /// </summary>
        public bool hasThroneofDestiny;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            status = BinaryHelpers.ReadUInt32(buffer);
            characterCount = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < characterCount; i++) {
                var id = new CharacterIdentity();
                id.ReadFromBuffer(buffer);
                set.Add(id);
            }
            characterCount2 = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < characterCount2; i++) {
                var id = new CharacterIdentity();
                id.ReadFromBuffer(buffer);
                delset.Add(id);
            }
            numAllowedCharacters = BinaryHelpers.ReadUInt32(buffer);
            account = BinaryHelpers.ReadString(buffer);
            useTurbineChat = BinaryHelpers.ReadBool(buffer);
            hasThroneofDestiny = BinaryHelpers.ReadBool(buffer);
        }

    }

    /// <summary>
    /// Failure to log in
    /// </summary>
    public class Character_CharacterError_S2C : IACMessageType {
        /// <summary>
        /// Identifies type of error
        /// </summary>
        public CharacterErrorType reason;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            reason = (CharacterErrorType)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Stops a movement
    /// </summary>
    public class Movement_StopMovementCommand_C2S : IACMessageType {
        /// <summary>
        /// Motion being stopped
        /// </summary>
        public uint motion;

        /// <summary>
        /// Key being held
        /// </summary>
        public uint holdKey;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            motion = BinaryHelpers.ReadUInt32(buffer);
            holdKey = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Asks server for a new object description
    /// </summary>
    public class Object_SendForceObjdesc_C2S : IACMessageType {
        /// <summary>
        /// Object to get new Obj Desc for
        /// </summary>
        public uint objectID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Create an object somewhere in the world
    /// </summary>
    public class Item_CreateObject_S2C : IACMessageType {
        /// <summary>
        /// object ID
        /// </summary>
        public uint objectID;

        /// <summary>
        /// TODO
        /// </summary>
        public ObjDesc objDesc;

        /// <summary>
        /// TODO
        /// </summary>
        public PhysicsDesc physicsdesc;

        /// <summary>
        /// TODO
        /// </summary>
        public PublicWeenieDesc wdesc;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            objDesc = new ObjDesc();
            objDesc.ReadFromBuffer(buffer);
            physicsdesc = new PhysicsDesc();
            physicsdesc.ReadFromBuffer(buffer);
            wdesc = new PublicWeenieDesc();
            wdesc.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Login of player
    /// </summary>
    public class Login_CreatePlayer_S2C : IACMessageType {
        /// <summary>
        /// ID of the character logging on - should be you.
        /// </summary>
        public uint character;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            character = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Sent whenever an object is being deleted from the scene.
    /// </summary>
    public class Item_DeleteObject_S2C : IACMessageType {
        /// <summary>
        /// The object that was recently erased.
        /// </summary>
        public uint objectID;

        /// <summary>
        /// The instance sequence value for the object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// Sets the position/motion of an object
    /// </summary>
    public class Movement_PositionEvent_S2C : IACMessageType {
        /// <summary>
        /// The object with the position changing.
        /// </summary>
        public uint objectID;

        /// <summary>
        /// The current or starting location.
        /// </summary>
        public PositionPack position;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            position = new PositionPack();
            position.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Sets the parent for an object, eg. equipting an object.
    /// </summary>
    public class Item_ParentEvent_S2C : IACMessageType {
        /// <summary>
        /// id of the parent object
        /// </summary>
        public uint parentID;

        /// <summary>
        /// id of the child object
        /// </summary>
        public uint childID;

        /// <summary>
        /// Location object is being equipt to (Read from CSetup table in dat)
        /// </summary>
        public uint childLocation;

        /// <summary>
        /// Placement frame id
        /// </summary>
        public uint placementID;

        /// <summary>
        /// The instance sequence value for the parent object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// The position sequence value for the child object
        /// </summary>
        public ushort childPositionSequence;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            parentID = BinaryHelpers.ReadUInt32(buffer);
            childID = BinaryHelpers.ReadUInt32(buffer);
            childLocation = BinaryHelpers.ReadUInt32(buffer);
            placementID = BinaryHelpers.ReadUInt32(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            childPositionSequence = BinaryHelpers.ReadUInt16(buffer);
        }

    }

    /// <summary>
    /// Sent when picking up an object
    /// </summary>
    public class Inventory_PickupEvent_S2C : IACMessageType {
        /// <summary>
        /// The object being picked up
        /// </summary>
        public uint objectID;

        /// <summary>
        /// The instance sequence value for the object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// The position sequence value for the object
        /// </summary>
        public ushort objectPositionSequence;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            objectPositionSequence = BinaryHelpers.ReadUInt16(buffer);
        }

    }

    /// <summary>
    /// Set&#39;s the current state of the object. Client appears to only process the following state changes post creation: NoDraw, LightingOn, Hidden
    /// </summary>
    public class Item_SetState_S2C : IACMessageType {
        /// <summary>
        /// The object being changed
        /// </summary>
        public uint objectId;

        /// <summary>
        /// The new state for the object
        /// </summary>
        public PhysicsState newState;

        /// <summary>
        /// The instance sequence value for this object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// The state sequence value for this object
        /// </summary>
        public ushort objectStateSequence;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectId = BinaryHelpers.ReadUInt32(buffer);
            newState = (PhysicsState)BinaryHelpers.ReadUInt32(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            objectStateSequence = BinaryHelpers.ReadUInt16(buffer);
        }

    }

    /// <summary>
    /// These are animations. Whenever a human, monster or object moves - one of these little messages is sent. Even idle emotes (like head scratching and nodding) are sent in this manner.
    /// </summary>
    public class Movement_SetObjectMovement_S2C : IACMessageType {
        /// <summary>
        /// ID of the character moving
        /// </summary>
        public uint objectID;

        /// <summary>
        /// The instance sequence value for this object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// Set of movement data
        /// </summary>
        public MovementData movementData;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            movementData = new MovementData();
            movementData.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Changes an objects vector, for things like jumping
    /// </summary>
    public class Movement_VectorUpdate_S2C : IACMessageType {
        /// <summary>
        /// ID of the object being updated
        /// </summary>
        public uint objectID;

        /// <summary>
        /// new velocity component
        /// </summary>
        public Vector3 Velocity;

        /// <summary>
        /// new omega component
        /// </summary>
        public Vector3 Omega;

        /// <summary>
        /// The instance sequence value for this object (number of logins for players)
        /// </summary>
        public ushort objectInstanceSequence;

        /// <summary>
        /// The vector sequence value for this object
        /// </summary>
        public ushort objectVectorSequence;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            Velocity = new Vector3();
            Velocity.ReadFromBuffer(buffer);
            Omega = new Vector3();
            Omega.ReadFromBuffer(buffer);
            objectInstanceSequence = BinaryHelpers.ReadUInt16(buffer);
            objectVectorSequence = BinaryHelpers.ReadUInt16(buffer);
        }

    }

    /// <summary>
    /// Applies a sound effect.
    /// </summary>
    public class Effects_SoundEvent_S2C : IACMessageType {
        /// <summary>
        /// ID of the object from which the effect originates. Can be you, another char/npc or an item.
        /// </summary>
        public uint objectID;

        /// <summary>
        /// The sound type ID, which is referenced in the Sound Table.
        /// </summary>
        public int soundType;

        /// <summary>
        /// Volume to play the sound
        /// </summary>
        public float volume;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            soundType = BinaryHelpers.ReadInt32(buffer);
            volume = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Instructs the client to show the portal graphic.
    /// </summary>
    public class Effects_PlayerTeleport_S2C : IACMessageType {
        /// <summary>
        /// The teleport sequence value for the object
        /// </summary>
        public ushort objectTeleportSequence;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectTeleportSequence = BinaryHelpers.ReadUInt16(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// Sets an autonomy level
    /// </summary>
    public class Movement_AutonomyLevel_C2S : IACMessageType {
        /// <summary>
        /// Seems to be 0, 1 or 2. I think 0/1 is server controlled, 2 is client controlled
        /// </summary>
        public uint autonomyLevel;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            autonomyLevel = BinaryHelpers.ReadUInt32(buffer);
            if ((buffer.BaseStream.Position % 4) != 0) {
                buffer.BaseStream.Position += 4 - (buffer.BaseStream.Position % 4);
            }
        }

    }

    /// <summary>
    /// Sends an autonomous position
    /// </summary>
    public class Movement_AutonomousPosition_C2S : IACMessageType {
        /// <summary>
        /// Set of autonomous position data
        /// </summary>
        public AutonomousPositionPack app;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            app = new AutonomousPositionPack();
            app.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Instructs the client to play a script. (Not seen so far, maybe prefered PlayScriptType)
    /// </summary>
    public class Effects_PlayScriptID_S2C : IACMessageType {
        /// <summary>
        /// ID of the object to play the script
        /// </summary>
        public uint objectID;

        /// <summary>
        /// ID of script to be played
        /// </summary>
        public uint scriptID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            scriptID = BinaryHelpers.ReadPackedDWORD(buffer);
        }

    }

    /// <summary>
    /// Applies an effect with visual and sound by providing the type to be looked up in the Physics Script Table
    /// </summary>
    public class Effects_PlayScriptType_S2C : IACMessageType {
        /// <summary>
        /// ID of the object from which the effect originates. Can be you, another char/npc or an item.
        /// </summary>
        public uint objectID;

        /// <summary>
        /// The script type id
        /// </summary>
        public int scriptType;

        /// <summary>
        /// Speed to play the particle effect at.  1.0 is default, lower for slower, higher for faster.
        /// </summary>
        public float speed;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectID = BinaryHelpers.ReadUInt32(buffer);
            scriptType = BinaryHelpers.ReadInt32(buffer);
            speed = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Account has been banned
    /// </summary>
    public class Login_AccountBanned_S2C : IACMessageType {
        /// <summary>
        /// Timestamp when ban expires, or 0 for permaban
        /// </summary>
        public uint bannedUntil;

        /// <summary>
        /// I believe this will be empty (len=1) in current version
        /// </summary>
        public string oldText;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            bannedUntil = BinaryHelpers.ReadUInt32(buffer);
            oldText = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// The user has clicked &#39;Enter&#39;. This message does not contain the ID of the character logging on; that comes later.
    /// </summary>
    public class Login_SendEnterWorldRequest_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Performs a non autonomous jump
    /// </summary>
    public class Movement_Jump_NonAutonomous_C2S : IACMessageType {
        /// <summary>
        /// Power of jump
        /// </summary>
        public float extent;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            extent = BinaryHelpers.ReadSingle(buffer);
        }

    }

    /// <summary>
    /// Admin Receive Account Data
    /// </summary>
    public class Admin_ReceiveAccountData_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint unknown;

        /// <summary>
        /// Set of account data
        /// </summary>
        public PackableList<AdminAccountData> adminAccountData;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            unknown = BinaryHelpers.ReadUInt32(buffer);
            adminAccountData = new PackableList<AdminAccountData>();
            adminAccountData.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Admin Receive Player Data
    /// </summary>
    public class Admin_ReceivePlayerData_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public int unknown;

        /// <summary>
        /// Set of player data
        /// </summary>
        public PackableList<AdminPlayerData> adminPlayerData;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            unknown = BinaryHelpers.ReadInt32(buffer);
            adminPlayerData = new PackableList<AdminPlayerData>();
            adminPlayerData.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Sent if player is an PSR, I assume it displays the server version number
    /// </summary>
    public class Admin_SendAdminGetServerVersion_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Seems to be a legacy friends command, /friends old, for when Jan 2006 event changed the friends list
    /// </summary>
    public class Social_SendFriendsCommand_C2S : IACMessageType {
        /// <summary>
        /// Only 0 is used in client, I suspect it is list/display
        /// </summary>
        public uint cmd;

        /// <summary>
        /// I assume it would be used to pass a friend to add/remove.  Display passes null string.
        /// </summary>
        public string player;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            cmd = BinaryHelpers.ReadUInt32(buffer);
            player = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Admin command to restore a character
    /// </summary>
    public class Admin_SendAdminRestoreCharacter_C2S : IACMessageType {
        /// <summary>
        /// ID of character to restore
        /// </summary>
        public uint iid;

        /// <summary>
        /// Name of character to restore
        /// </summary>
        public string restoredCharName;

        /// <summary>
        /// Account name to restore the character on
        /// </summary>
        public string acctToRestoreTo;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            iid = BinaryHelpers.ReadUInt32(buffer);
            restoredCharName = BinaryHelpers.ReadString(buffer);
            acctToRestoreTo = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Update an existing object&#39;s data.
    /// </summary>
    public class Item_UpdateObject_S2C : IACMessageType {
        /// <summary>
        /// the object being updated
        /// </summary>
        public uint objectId;

        /// <summary>
        /// updated model data
        /// </summary>
        public ObjDesc objDesc;

        /// <summary>
        /// updated physics data
        /// </summary>
        public PhysicsDesc physicsDesc;

        /// <summary>
        /// updated game data
        /// </summary>
        public PublicWeenieDesc wdesc;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            objectId = BinaryHelpers.ReadUInt32(buffer);
            objDesc = new ObjDesc();
            objDesc.ReadFromBuffer(buffer);
            physicsDesc = new PhysicsDesc();
            physicsDesc.ReadFromBuffer(buffer);
            wdesc = new PublicWeenieDesc();
            wdesc.ReadFromBuffer(buffer);
        }

    }

    /// <summary>
    /// Account has been booted
    /// </summary>
    public class Login_AccountBooted_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public string additionalReasonText;

        /// <summary>
        /// TODO
        /// </summary>
        public string reasonText;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            additionalReasonText = BinaryHelpers.ReadString(buffer);
            reasonText = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Send or receive a message using Turbine Chat.
    /// </summary>
    public class Communication_TurbineChat_S2C : IACMessageType {
        /// <summary>
        /// the number of bytes that follow after this DWORD
        /// </summary>
        public uint messageSize;

        /// <summary>
        /// the type of data contained in this message
        /// </summary>
        public TurbineChatType type;

        /// <summary>
        /// TODO
        /// </summary>
        public uint blobDispatchType;

        /// <summary>
        /// TODO
        /// </summary>
        public int targetType;

        /// <summary>
        /// TODO
        /// </summary>
        public int targetID;

        /// <summary>
        /// TODO
        /// </summary>
        public int transportType;

        /// <summary>
        /// TODO
        /// </summary>
        public int transportID;

        /// <summary>
        /// TODO
        /// </summary>
        public int cookie;

        /// <summary>
        /// the number of bytes that follow after this DWORD
        /// </summary>
        public uint payloadSize;

        /// <summary>
        /// the channel number of the message
        /// </summary>
        public uint roomID;

        /// <summary>
        /// the name of the player sending the message
        /// </summary>
        public string displayName;

        /// <summary>
        /// the message text
        /// </summary>
        public string text;

        /// <summary>
        /// the number of bytes that follow after this DWORD
        /// </summary>
        public uint extraDataSize;

        /// <summary>
        /// the object ID of the player sending the message
        /// </summary>
        public uint speakerID;

        /// <summary>
        /// TODO
        /// </summary>
        public int hResult;

        /// <summary>
        /// TODO
        /// </summary>
        public uint chatType;

        /// <summary>
        /// TODO
        /// </summary>
        public uint contextID;

        /// <summary>
        /// TODO
        /// </summary>
        public uint responseID;

        /// <summary>
        /// TODO
        /// </summary>
        public uint methodID;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            messageSize = BinaryHelpers.ReadUInt32(buffer);
            type = (TurbineChatType)BinaryHelpers.ReadUInt32(buffer);
            blobDispatchType = BinaryHelpers.ReadUInt32(buffer);
            targetType = BinaryHelpers.ReadInt32(buffer);
            targetID = BinaryHelpers.ReadInt32(buffer);
            transportType = BinaryHelpers.ReadInt32(buffer);
            transportID = BinaryHelpers.ReadInt32(buffer);
            cookie = BinaryHelpers.ReadInt32(buffer);
            payloadSize = BinaryHelpers.ReadUInt32(buffer);
            switch ((int)type) {
                case 0x01:
                    switch ((int)blobDispatchType) {
                        case 0x01:
                            roomID = BinaryHelpers.ReadUInt32(buffer);
                            displayName = BinaryHelpers.ReadWString(buffer);
                            text = BinaryHelpers.ReadWString(buffer);
                            extraDataSize = BinaryHelpers.ReadUInt32(buffer);
                            speakerID = BinaryHelpers.ReadUInt32(buffer);
                            hResult = BinaryHelpers.ReadInt32(buffer);
                            chatType = BinaryHelpers.ReadUInt32(buffer);
                            break;
                    }
                    break;
                case 0x03:
                    switch ((int)blobDispatchType) {
                        case 0x02:
                            contextID = BinaryHelpers.ReadUInt32(buffer);
                            responseID = BinaryHelpers.ReadUInt32(buffer);
                            methodID = BinaryHelpers.ReadUInt32(buffer);
                            roomID = BinaryHelpers.ReadUInt32(buffer);
                            text = BinaryHelpers.ReadWString(buffer);
                            extraDataSize = BinaryHelpers.ReadUInt32(buffer);
                            speakerID = BinaryHelpers.ReadUInt32(buffer);
                            hResult = BinaryHelpers.ReadInt32(buffer);
                            chatType = BinaryHelpers.ReadUInt32(buffer);
                            break;
                    }
                    break;
                case 0x05:
                    switch ((int)blobDispatchType) {
                        case 0x01:
                            contextID = BinaryHelpers.ReadUInt32(buffer);
                            responseID = BinaryHelpers.ReadUInt32(buffer);
                            methodID = BinaryHelpers.ReadUInt32(buffer);
                            hResult = BinaryHelpers.ReadInt32(buffer);
                            break;
                        case 0x02:
                            contextID = BinaryHelpers.ReadUInt32(buffer);
                            responseID = BinaryHelpers.ReadUInt32(buffer);
                            methodID = BinaryHelpers.ReadUInt32(buffer);
                            hResult = BinaryHelpers.ReadInt32(buffer);
                            break;
                    }
                    break;
            }
        }

    }

    /// <summary>
    /// Switch from the character display to the game display.
    /// </summary>
    public class Login_EnterGame_ServerReady_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Display a message in the chat window.
    /// </summary>
    public class Communication_TextboxString_S2C : IACMessageType {
        /// <summary>
        /// the message text
        /// </summary>
        public string text;

        /// <summary>
        /// the message type, controls color and @filter processing
        /// </summary>
        public ChatMessageType type;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            text = BinaryHelpers.ReadString(buffer);
            type = (ChatMessageType)BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// The name of the current world.
    /// </summary>
    public class Login_WorldInfo_S2C : IACMessageType {
        /// <summary>
        /// the number of players connected
        /// </summary>
        public uint connections;

        /// <summary>
        /// the max number of players allowed to connect
        /// </summary>
        public uint maxConnections;

        /// <summary>
        /// the name of the current world
        /// </summary>
        public string worldName;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            connections = BinaryHelpers.ReadUInt32(buffer);
            maxConnections = BinaryHelpers.ReadUInt32(buffer);
            worldName = BinaryHelpers.ReadString(buffer);
        }

    }

    /// <summary>
    /// Add or update a dat file Resource.
    /// </summary>
    public class DDD_DataMessage_S2C : IACMessageType {
        /// <summary>
        /// which dat file should store this resource
        /// </summary>
        public ResourceType idDatFile;

        /// <summary>
        /// the resource type
        /// </summary>
        public uint resourceType;

        /// <summary>
        /// the resource ID number
        /// </summary>
        public uint resourceId;

        /// <summary>
        /// the file version number
        /// </summary>
        public uint idIteration;

        /// <summary>
        /// the type of compression used
        /// </summary>
        public CompressionType compression;

        /// <summary>
        /// version of some sort
        /// </summary>
        public uint version;

        /// <summary>
        /// the number of bytes required for the remainder of this message, including this DWORD
        /// </summary>
        public uint dataSize;

        /// <summary>
        /// TODO
        /// </summary>
        public List<byte> data = new List<byte>();

        /// <summary>
        /// the size of the uncompressed file
        /// </summary>
        public uint fileSize;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            idDatFile = (ResourceType)BinaryHelpers.ReadInt64(buffer);
            resourceType = BinaryHelpers.ReadUInt32(buffer);
            resourceId = BinaryHelpers.ReadPackedDWORD(buffer);
            idIteration = BinaryHelpers.ReadUInt32(buffer);
            compression = (CompressionType)BinaryHelpers.ReadByte(buffer);
            version = BinaryHelpers.ReadUInt32(buffer);
            dataSize = BinaryHelpers.ReadUInt32(buffer);
            switch ((int)compression) {
                case 0x00:
                    for (var i = 0; i < dataSize; i++) {
                        var dbyte = BinaryHelpers.ReadByte(buffer);
                        data.Add(dbyte);
                    }
                    break;
                case 0x01:
                    fileSize = BinaryHelpers.ReadUInt32(buffer);
                    for (var i = 0; i < dataSize; i++) {
                        var dbyte = BinaryHelpers.ReadByte(buffer);
                        data.Add(dbyte);
                    }
                    break;
            }
        }

    }

    /// <summary>
    /// DDD request for data
    /// </summary>
    public class DDD_RequestDataMessage_C2S : IACMessageType {
        /// <summary>
        /// the resource type
        /// </summary>
        public uint resourceType;

        /// <summary>
        /// the resource ID number
        /// </summary>
        public uint resourceId;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            resourceType = BinaryHelpers.ReadUInt32(buffer);
            resourceId = BinaryHelpers.ReadPackedDWORD(buffer);
        }

    }

    /// <summary>
    /// DDD error
    /// </summary>
    public class DDD_ErrorMessage_S2C : IACMessageType {
        /// <summary>
        /// the resource type
        /// </summary>
        public uint resourceType;

        /// <summary>
        /// the resource ID number
        /// </summary>
        public uint resourceId;

        /// <summary>
        /// TODO
        /// </summary>
        public uint error;

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            resourceType = BinaryHelpers.ReadUInt32(buffer);
            resourceId = BinaryHelpers.ReadPackedDWORD(buffer);
            error = BinaryHelpers.ReadUInt32(buffer);
        }

    }

    /// <summary>
    /// Add or update a dat file Resource.
    /// </summary>
    public class DDD_InterrogationMessage_S2C : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint serversRegion;

        /// <summary>
        /// TODO
        /// </summary>
        public uint nameRuleLanguage;

        /// <summary>
        /// TODO
        /// </summary>
        public uint productID;

        /// <summary>
        /// Number of supported languanges
        /// </summary>
        public uint supportedLanguagesCount;

        /// <summary>
        /// TODO
        /// </summary>
        public List<uint> supportedLanguages = new List<uint>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            serversRegion = BinaryHelpers.ReadUInt32(buffer);
            nameRuleLanguage = BinaryHelpers.ReadUInt32(buffer);
            productID = BinaryHelpers.ReadUInt32(buffer);
            supportedLanguagesCount = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < supportedLanguagesCount; i++) {
                var language = BinaryHelpers.ReadUInt32(buffer);
                supportedLanguages.Add(language);
            }
        }

    }

    /// <summary>
    /// TODO
    /// </summary>
    public class DDD_InterrogationResponseMessage_C2S : IACMessageType {
        /// <summary>
        /// TODO
        /// </summary>
        public uint clientLanguage;

        /// <summary>
        /// TODO
        /// </summary>
        public uint count;

        /// <summary>
        /// TODO
        /// </summary>
        public List<long> files = new List<long>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            clientLanguage = BinaryHelpers.ReadUInt32(buffer);
            count = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < count; i++) {
                var idDataFile = BinaryHelpers.ReadInt64(buffer);
                files.Add(idDataFile);
            }
        }

    }

    /// <summary>
    /// A list of dat files that need to be patched
    /// </summary>
    public class DDD_BeginDDDMessage_S2C : IACMessageType {
        /// <summary>
        /// Amount of data expected
        /// </summary>
        public uint dataExpected;

        /// <summary>
        /// Total number of revisions to follow
        /// </summary>
        public uint revisionCount;

        /// <summary>
        /// Vector collection data for the revisions vector
        /// </summary>
        public class RevisionsVItem {
            /// <summary>
            /// Dat File header offset 0x0150, Dat File header offset 0x014C
            /// </summary>
            public ulong idDatFile;

            /// <summary>
            /// The corresponding Dat file revision for this patch set
            /// </summary>
            public uint idIteration;

            /// <summary>
            /// Number of resources to add in this revision
            /// </summary>
            public uint IDsToDownloadCount;

            /// <summary>
            /// TODO
            /// </summary>
            public List<uint> IDsToDownload = new List<uint>();

            /// <summary>
            /// Number of resources to purge in this revision
            /// </summary>
            public uint IDsToPurgeCount;

            /// <summary>
            /// TODO
            /// </summary>
            public List<uint> IDsToPurge = new List<uint>();

        }

        /// <summary>
        /// TODO
        /// </summary>
        public List<RevisionsVItem> revisions = new List<RevisionsVItem>();

        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
            dataExpected = BinaryHelpers.ReadUInt32(buffer);
            revisionCount = BinaryHelpers.ReadUInt32(buffer);
            for (var i = 0; i < revisionCount; i++) {
                var idDatFile = BinaryHelpers.ReadUInt64(buffer);
                var idIteration = BinaryHelpers.ReadUInt32(buffer);
                var IDsToDownloadCount = BinaryHelpers.ReadUInt32(buffer);
                var IDsToDownload = new List<uint>();
                for (var x = 0; x < IDsToDownloadCount; x++) {
                    var resource = BinaryHelpers.ReadPackedDWORD(buffer);
                    IDsToDownload.Add(resource);
                }
                var IDsToPurgeCount = BinaryHelpers.ReadUInt32(buffer);
                var IDsToPurge = new List<uint>();
                for (var x = 0; x < IDsToPurgeCount; x++) {
                    var resource = BinaryHelpers.ReadPackedDWORD(buffer);
                    IDsToPurge.Add(resource);
                }
                revisions.Add(new RevisionsVItem() {
                    idDatFile = idDatFile,
                    idIteration = idIteration,
                    IDsToDownloadCount = IDsToDownloadCount,
                    IDsToDownload = IDsToDownload,
                    IDsToPurgeCount = IDsToPurgeCount,
                    IDsToPurge = IDsToPurge,
                });
            }
        }

    }

    /// <summary>
    /// Ends DDD update
    /// </summary>
    public class DDD_OnEndDDD_S2C : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

    /// <summary>
    /// Ends DDD update
    /// </summary>
    public class DDD_EndDDDMessage_C2S : IACMessageType {
        /// <summary>
        /// Reads instance data from a binary reader
        /// </summary>
        public void ReadFromBuffer(BinaryReader buffer) {
        }

    }

}