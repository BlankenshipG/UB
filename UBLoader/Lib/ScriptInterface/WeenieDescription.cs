using UBScript.Enums;
using UBScript.Interfaces;
using UBCommon.Enums;

namespace UBLoader.Lib.ScriptInterface {
    internal class WeenieDescription : IWeenieDescription {
        public uint Header { get; internal set; }

        public CoverageMask Priority { get; internal set; }

        public RadarColor BlipColor { get; internal set; }

        public RadarBehavior RadarBehavior { get; internal set; }

        public ushort PhysicsScript { get; internal set; }

        public float Workmanship { get; internal set; }

        public ushort Burden { get; internal set; }

        public ushort Spell { get; internal set; }

        public uint Owner { get; internal set; }

        public EquipMask Location { get; internal set; }

        internal RestrictionDB _Restrictions { get; } = new RestrictionDB();
        public IRestrictionDB Restrictions => _Restrictions;

        public uint Monarch { get; internal set; }

        public HookType HookType { get; internal set; }

        public uint IconOverlay { get; internal set; }

        public uint IconUnderlay { get; internal set; }

        public MaterialType Material { get; internal set; }

        public uint CooldownID { get; internal set; }

        public ulong CooldownDuration { get; internal set; }

        public uint PetOwner { get; internal set; }

        public HookType HookItemTypes { get; internal set; }

        public EquipMask ValidLocations { get; internal set; }

        public uint WielderID { get; internal set; }

        public AmmoType AmmunitionType { get; internal set; }

        public uint Icon { get; internal set; }

        public ObjectType Type { get; internal set; }

        public ObjectDescriptionFlag Bitfield { get; internal set; }

        public uint Header2 { get; internal set; }

        public string PluralName { get; internal set; }

        public byte ItemsCapacity { get; internal set; }

        public byte ContainerCapacity { get; internal set; }

        public uint ContainerID { get; internal set; }

        public uint WeenieClassID { get; internal set; }

        public uint Value { get; internal set; }

        public float UseRadius { get; internal set; }

        public ObjectType TargetType { get; internal set; }

        public IconHighlight Effects { get; internal set; }

        public WieldType CombatUse { get; internal set; }

        public ushort Structure { get; internal set; }

        public ushort MaxStructure { get; internal set; }

        public ushort StackSize { get; internal set; }

        public ushort MaxStackSize { get; internal set; }

        public UsableType Useability { get; internal set; }

        public string Name { get; internal set; }
    }
}