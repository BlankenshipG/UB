using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Lib.Constants {
    public enum IntValueKey {
        [ConditionFilter(RuleConditionFilter.Creature)]
        [RequiresServerData]
        Species = 2,

        [ConditionFilter(RuleConditionFilter.All)]
        [RequiresServerData]
        Burden = 5,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        EquippedSlots = 10,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        RareId = 17,

        [ConditionFilter(RuleConditionFilter.Item)]
        Value = 19,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        TotalValue = 20,

        [ConditionFilter(RuleConditionFilter.Me)]
        [RequiresServerData]
        SkillCreditsAvail = 24,

        [ConditionFilter(RuleConditionFilter.Creature)]
        [RequiresServerData]
        CreatureLevel = 25,

        [RequiresServerData]
        RestrictedToToD = 26,

        [ConditionFilter(RuleConditionFilter.Armor)]
        [RequiresServerData]
        [HasBuffedValue]
        ArmorLevel = 28,

        [ConditionFilter(RuleConditionFilter.Players)]
        [RequiresServerData]
        Rank = 30,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        Bonded = 33,

        [ConditionFilter(RuleConditionFilter.Players)]
        [RequiresServerData]
        NumberFollowers = 35,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        Unenchantable = 36,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        LockpickDifficulty = 38,

        [ConditionFilter(RuleConditionFilter.Players)]
        [RequiresServerData]
        Deaths = 43,

        [ConditionFilter(RuleConditionFilter.Weapons)]
        [RequiresServerData]
        WandElemDmgType = 45,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        MinLevelRestrict = 86,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        MaxLevelRestrict = 87,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        LockpickSkillBonus = 88,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        AffectsVitalId = 89,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        AffectsVitalAmt = 90,

        [ConditionFilter(RuleConditionFilter.Item)]
        UsesTotal = 91,

        [ConditionFilter(RuleConditionFilter.Item)]
        UsesRemaining = 92,

        [ConditionFilter(RuleConditionFilter.Players)]
        [RequiresServerData]
        DateOfBirth = 98,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        Workmanship = 105,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        Spellcraft = 106,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        CurrentMana = 107,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        MaximumMana = 108,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        [RequiresServerData]
        LoreRequirement = 109,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        [RequiresServerData]
        RankRequirement = 110,

        [ConditionFilter(RuleConditionFilter.All)]
        [RequiresServerData]
        PortalRestrictions = 111,

        [ConditionFilter(RuleConditionFilter.Creature)]
        [RequiresServerData]
        Gender = 113,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        Attuned = 114,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        [RequiresServerData]
        SkillLevelReq = 115,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        ManaCost = 117,

        [ConditionFilter(RuleConditionFilter.Players)]
        [RequiresServerData]
        Age = 125,

        [ConditionFilter(RuleConditionFilter.Me)]
        [RequiresServerData]
        XPForVPReduction = 129,

        [ConditionFilter(RuleConditionFilter.Weapons | RuleConditionFilter.Armor | RuleConditionFilter.Salvage)]
        Material = 131,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        [RequiresServerData]
        WieldReqType = 158,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        [RequiresServerData]
        WieldReqAttribute = 159,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        [RequiresServerData]
        WieldReqValue = 160,

        [ConditionFilter(RuleConditionFilter.Weapons)]
        [RequiresServerData]
        SlayerSpecies = 166,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        CooldownSeconds = 167,

        [ConditionFilter(RuleConditionFilter.Salvage)]
        [RequiresServerData]
        NumberItemsSalvagedFrom = 170,

        [ConditionFilter(RuleConditionFilter.Tinkerable)]
        [RequiresServerData]
        NumberTimesTinkered = 171,

        [ConditionFilter(RuleConditionFilter.Item)]
        DescriptionFormat = 172,

        [ConditionFilter(RuleConditionFilter.Item)]
        PagesUsed = 174,

        [ConditionFilter(RuleConditionFilter.Item)]
        PagesTotal = 175,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        ActivationReqSkillId = 176,

        [ConditionFilter(RuleConditionFilter.Item)]
        GemSettingQty = 177,

        [ConditionFilter(RuleConditionFilter.Item)]
        GemSettingType = 178,

        [ConditionFilter(RuleConditionFilter.Tinkerable)]
        Imbued = 179,

        [ConditionFilter(RuleConditionFilter.Players | RuleConditionFilter.NPC | RuleConditionFilter.Vendor)]
        Heritage = 188,

        [ConditionFilter(RuleConditionFilter.Players)]
        FishingSkill = 192,

        [ConditionFilter(RuleConditionFilter.Item)]
        KeysHeld = 193,

        [ConditionFilter(RuleConditionFilter.Item)]
        ElementalDmgBonus = 204,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        ArmorSetID = 265,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        ItemMaxLevel = 319,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        CloakChanceType = 352,

        [ConditionFilter(RuleConditionFilter.Weapons)]
        WeaponMasteryCategory = 353,

        [ConditionFilter(RuleConditionFilter.Item)]
        SummoningGemBuffedSkillReq = 367,

        [ConditionFilter(RuleConditionFilter.Item)]
        SummoningGemLevelReq = 369,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        DamRating = 370,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        DamResistRating = 371,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        CritRating = 372,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        CritResistRating = 373,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        CritDamRating = 374,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        CritDamResistRating = 375,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        HealBoostRating = 376,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        VitalityRating = 379,


        [ConditionFilter(RuleConditionFilter.All)]
        Type = 218103808,

        [ConditionFilter(RuleConditionFilter.All)]
        Icon = 218103809,

        [ConditionFilter(RuleConditionFilter.Item)]
        Container = 218103810,

        [ConditionFilter(RuleConditionFilter.All)]
        Landblock = 218103811,

        [ConditionFilter(RuleConditionFilter.All)]
        ItemSlots = 218103812,

        [ConditionFilter(RuleConditionFilter.All)]
        PackSlots = 218103813,

        [ConditionFilter(RuleConditionFilter.All)]
        StackCount = 218103814,

        [ConditionFilter(RuleConditionFilter.All)]
        StackMax = 218103815,

        [ConditionFilter(RuleConditionFilter.All)]
        AssociatedSpell = 218103816,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        Slot = 218103817,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        Wielder = 218103818,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        WieldingSlot = 218103819,

        [ConditionFilter(RuleConditionFilter.Players)]
        Monarch = 218103820,

        [ConditionFilter(RuleConditionFilter.Armor)]
        Coverage = 218103821,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        EquipableSlots = 218103822,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        EquipType = 218103823,

        [ConditionFilter(RuleConditionFilter.Item)]
        IconOutline = 218103824,

        [ConditionFilter(RuleConditionFilter.Item)]
        MissileType = 218103825,

        [ConditionFilter(RuleConditionFilter.Item)]
        UsageMask = 218103826,

        [ConditionFilter(RuleConditionFilter.Item)]
        HouseOwner = 218103827,

        [ConditionFilter(RuleConditionFilter.Item)]
        HookMask = 218103828,

        [ConditionFilter(RuleConditionFilter.Item)]
        HookType = 218103829,

        [ConditionFilter(RuleConditionFilter.All)]
        Model = 218103830,

        [ConditionFilter(RuleConditionFilter.All)]
        Flags = 218103831,

        [ConditionFilter(RuleConditionFilter.All)]
        CreateFlags1 = 218103832,

        [ConditionFilter(RuleConditionFilter.All)]
        CreateFlags2 = 218103833,

        [ConditionFilter(RuleConditionFilter.Item)]
        Category = 218103834,

        [ConditionFilter(RuleConditionFilter.All)]
        Behavior = 218103835,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        MagicDef = 218103836,

        [ConditionFilter(RuleConditionFilter.All)]
        SpecialProps = 218103837,

        [ConditionFilter(RuleConditionFilter.Item)]
        SpellCount = 218103838,

        [ConditionFilter(RuleConditionFilter.Weapons)]
        WeapSpeed = 218103839,

        [ConditionFilter(RuleConditionFilter.MeleeWeapon)]
        EquipSkill = 218103840,

        [ConditionFilter(RuleConditionFilter.MeleeWeapon | RuleConditionFilter.MissileWeapon)]
        DamageType = 218103841,

        [ConditionFilter(RuleConditionFilter.MeleeWeapon | RuleConditionFilter.MissileWeapon)]
        [HasBuffedValue]
        MaxDamage = 218103842,

        [ConditionFilter(RuleConditionFilter.All)]
        Unknown10 = 218103843,

        [ConditionFilter(RuleConditionFilter.All)]
        Unknown100000 = 218103844,

        [ConditionFilter(RuleConditionFilter.All)]
        Unknown800000 = 218103845,

        [ConditionFilter(RuleConditionFilter.All)]
        Unknown8000000 = 218103846,

        [ConditionFilter(RuleConditionFilter.All)]
        PhysicsDataFlags = 218103847,

        [ConditionFilter(RuleConditionFilter.Item)]
        ActiveSpellCount = 218103848,

        [ConditionFilter(RuleConditionFilter.All)]
        IconOverlay = 218103849,

        [ConditionFilter(RuleConditionFilter.All)]
        IconUnderlay = 218103850
    }
}
