using UBScript.Enums;
using UBCommon.Enums;

namespace UBScript.Interfaces {
    public interface IWeenieDescription {
        /// <summary>
        /// game data flags
        /// </summary>
        uint Header { get; }

        /// <summary>
        /// the parts of the body this object protects
        /// </summary>
        CoverageMask Priority { get; }

        /// <summary>
        /// radar dot color
        /// </summary>
        RadarColor BlipColor { get; }

        /// <summary>
        /// radar type
        /// </summary>
        RadarBehavior RadarBehavior { get; }

        /// <summary>
        /// ??
        /// </summary>
        ushort PhysicsScript { get; }

        /// <summary>
        /// object workmanship
        /// </summary>
        float Workmanship { get; }

        /// <summary>
        /// total burden of this object (in burden units)
        /// </summary>
        ushort Burden { get; }

        /// <summary>
        /// the spell cast by this object
        /// </summary>
        ushort Spell { get; }

        /// <summary>
        /// the object id of the owner of this object
        /// </summary>
        uint Owner { get; }

        /// <summary>
        /// the actual equipment slots this object is currently placed in
        /// </summary>
        EquipMask Location { get; }

        /// <summary>
        /// the access control list for this dwelling object
        /// </summary>
        IRestrictionDB Restrictions { get; }

        /// <summary>
        /// this player's monarch
        /// </summary>
        uint Monarch { get; }

        /// <summary>
        /// the types of hooks this object may be placed on (-1 for hooks)
        /// </summary>
        HookType HookType { get; }

        /// <summary>
        /// icon overlay ResourceID (minus 0x06000000)
        /// </summary>
        uint IconOverlay { get; }

        /// <summary>
        /// icon underlay ResourceID (minus 0x06000000)
        /// </summary>
        uint IconUnderlay { get; }

        /// <summary>
        /// the type of material this object is made of
        /// </summary>
        MaterialType Material { get; }

        /// <summary>
        /// cooldownID
        /// </summary>
        uint CooldownID { get; }

        /// <summary>
        /// CooldownDuration
        /// </summary>
        ulong CooldownDuration { get; }

        /// <summary>
        /// Id of the object that owns this pet
        /// </summary>
        uint PetOwner { get; }

        /// <summary>
        /// what type of dwelling hook is this
        /// </summary>
        HookType HookItemTypes { get; }

        /// <summary>
        /// the potential equipment slots this object may be placed in
        /// </summary>
        EquipMask ValidLocations { get; }

        /// <summary>
        /// the ID of the creature equipping this object
        /// </summary>
        uint WielderID { get; }

        /// <summary>
        /// missile ammunition type
        /// </summary>
        AmmoType AmmunitionType { get; }

        /// <summary>
        /// icon ResourceID (minus 0x06000000)
        /// </summary>
        uint Icon { get; }

        /// <summary>
        /// object type
        /// </summary>
        ObjectType Type { get; }

        /// <summary>
        /// object behaviors
        /// </summary>
        ObjectDescriptionFlag Bitfield { get; }

        /// <summary>
        /// additional game data flags
        /// </summary>
        uint Header2 { get; }

        /// <summary>
        /// plural object name (if not specified, use name followed by 's' or 'es')
        /// </summary>
        string PluralName { get; }

        /// <summary>
        /// number of item slots
        /// </summary>
        byte ItemsCapacity { get; }

        /// <summary>
        /// number of pack slots
        /// </summary>
        byte ContainerCapacity { get; }

        /// <summary>
        /// the ID of the container holding this object
        /// </summary>
        uint ContainerID { get; }

        /// <summary>
        /// object weenie class id
        /// </summary>
        uint WeenieClassID { get; }

        /// <summary>
        /// object value (pyreals)
        /// </summary>
        uint Value { get; }

        /// <summary>
        /// distance a player will walk to use this object
        /// </summary>
        float UseRadius { get; }

        /// <summary>
        /// the object categories this object may be used on
        /// </summary>
        ObjectType TargetType { get; }

        /// <summary>
        /// the type of highlight (outline) applied to the object's icon
        /// </summary>
        IconHighlight Effects { get; }

        /// <summary>
        /// the type of wieldable item this is
        /// </summary>
        WieldType CombatUse { get; }

        /// <summary>
        /// the number of uses remaining for this item (also salvage quantity)
        /// </summary>
        ushort Structure { get; }

        /// <summary>
        /// the maximum number of uses possible for this item (also maximum salvage quantity)
        /// </summary>
        ushort MaxStructure { get; }

        /// <summary>
        /// the number of items in this stack of objects
        /// </summary>
        ushort StackSize { get; }

        /// <summary>
        /// the maximum number of items possible in this stack of objects
        /// </summary>
        ushort MaxStackSize { get; }

        /// <summary>
        /// useability
        /// </summary>
        UsableType Useability { get; }

        /// <summary>
        /// object name
        /// </summary>
        string Name { get; }
    }
}