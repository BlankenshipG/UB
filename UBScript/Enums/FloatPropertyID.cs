using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    /// <summary>
    /// The FloatPropertyID identifies a specific Character or Object float property.
    /// </summary>
    public enum FloatPropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        HeartbeatInterval = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        HeartbeatTimestamp = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        HealthRate = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        StaminaRate = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        ManaRate = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        HealthUponResurrection = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        StaminaUponResurrection = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        ManaUponResurrection = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        StartTime = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        StopTime = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        ResetInterval = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        Shade = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsSlash = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsPierce = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsBludgeon = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsCold = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsFire = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsAcid = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsElectric = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        CombatSpeed = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponLength = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        DamageVariance = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentPowerMod = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        AccuracyMod = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        StrengthMod = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        MaximumVelocity = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        RotationSpeed = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        MotionTimestamp = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponDefense = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        WimpyLevel = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        VisualAwarenessRange = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        AuralAwarenessRange = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        PerceptionLevel = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        PowerupTime = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        MaxChargeDistance = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        ChargeSpeed = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        BuyPrice = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        SellPrice = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultScale = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        LockpickMod = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        RegenerationInterval = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        RegenerationTimestamp = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorRadius = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        TimeToRot = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        DeathTimestamp = 0x002D,

        /// <summary>
        /// TODO
        /// </summary>
        PkTimestamp = 0x002E,

        /// <summary>
        /// TODO
        /// </summary>
        VictimTimestamp = 0x002F,

        /// <summary>
        /// TODO
        /// </summary>
        LoginTimestamp = 0x0030,

        /// <summary>
        /// TODO
        /// </summary>
        CreationTimestamp = 0x0031,

        /// <summary>
        /// TODO
        /// </summary>
        MinimumTimeSincePk = 0x0032,

        /// <summary>
        /// TODO
        /// </summary>
        DeprecatedHousekeepingPriority = 0x0033,

        /// <summary>
        /// TODO
        /// </summary>
        AbuseLoggingTimestamp = 0x0034,

        /// <summary>
        /// TODO
        /// </summary>
        LastPortalTeleportTimestamp = 0x0035,

        /// <summary>
        /// TODO
        /// </summary>
        UseRadius = 0x0036,

        /// <summary>
        /// TODO
        /// </summary>
        HomeRadius = 0x0037,

        /// <summary>
        /// TODO
        /// </summary>
        ReleasedTimestamp = 0x0038,

        /// <summary>
        /// TODO
        /// </summary>
        MinHomeRadius = 0x0039,

        /// <summary>
        /// TODO
        /// </summary>
        Facing = 0x003A,

        /// <summary>
        /// TODO
        /// </summary>
        ResetTimestamp = 0x003B,

        /// <summary>
        /// TODO
        /// </summary>
        LogoffTimestamp = 0x003C,

        /// <summary>
        /// TODO
        /// </summary>
        EconRecoveryInterval = 0x003D,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponOffense = 0x003E,

        /// <summary>
        /// TODO
        /// </summary>
        DamageMod = 0x003F,

        /// <summary>
        /// TODO
        /// </summary>
        ResistSlash = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        ResistPierce = 0x0041,

        /// <summary>
        /// TODO
        /// </summary>
        ResistBludgeon = 0x0042,

        /// <summary>
        /// TODO
        /// </summary>
        ResistFire = 0x0043,

        /// <summary>
        /// TODO
        /// </summary>
        ResistCold = 0x0044,

        /// <summary>
        /// TODO
        /// </summary>
        ResistAcid = 0x0045,

        /// <summary>
        /// TODO
        /// </summary>
        ResistElectric = 0x0046,

        /// <summary>
        /// TODO
        /// </summary>
        ResistHealthBoost = 0x0047,

        /// <summary>
        /// TODO
        /// </summary>
        ResistStaminaDrain = 0x0048,

        /// <summary>
        /// TODO
        /// </summary>
        ResistStaminaBoost = 0x0049,

        /// <summary>
        /// TODO
        /// </summary>
        ResistManaDrain = 0x004A,

        /// <summary>
        /// TODO
        /// </summary>
        ResistManaBoost = 0x004B,

        /// <summary>
        /// TODO
        /// </summary>
        Translucency = 0x004C,

        /// <summary>
        /// TODO
        /// </summary>
        PhysicsScriptIntensity = 0x004D,

        /// <summary>
        /// TODO
        /// </summary>
        Friction = 0x004E,

        /// <summary>
        /// TODO
        /// </summary>
        Elasticity = 0x004F,

        /// <summary>
        /// TODO
        /// </summary>
        AiUseMagicDelay = 0x0050,

        /// <summary>
        /// TODO
        /// </summary>
        ItemMinSpellcraftMod = 0x0051,

        /// <summary>
        /// TODO
        /// </summary>
        ItemMaxSpellcraftMod = 0x0052,

        /// <summary>
        /// TODO
        /// </summary>
        ItemRankProbability = 0x0053,

        /// <summary>
        /// TODO
        /// </summary>
        Shade2 = 0x0054,

        /// <summary>
        /// TODO
        /// </summary>
        Shade3 = 0x0055,

        /// <summary>
        /// TODO
        /// </summary>
        Shade4 = 0x0056,

        /// <summary>
        /// TODO
        /// </summary>
        ItemEfficiency = 0x0057,

        /// <summary>
        /// TODO
        /// </summary>
        ItemManaUpdateTimestamp = 0x0058,

        /// <summary>
        /// TODO
        /// </summary>
        SpellGestureSpeedMod = 0x0059,

        /// <summary>
        /// TODO
        /// </summary>
        SpellStanceSpeedMod = 0x005A,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceAppraisalTimestamp = 0x005B,

        /// <summary>
        /// TODO
        /// </summary>
        PowerLevel = 0x005C,

        /// <summary>
        /// TODO
        /// </summary>
        AccuracyLevel = 0x005D,

        /// <summary>
        /// TODO
        /// </summary>
        AttackAngle = 0x005E,

        /// <summary>
        /// TODO
        /// </summary>
        AttackTimestamp = 0x005F,

        /// <summary>
        /// TODO
        /// </summary>
        CheckpointTimestamp = 0x0060,

        /// <summary>
        /// TODO
        /// </summary>
        SoldTimestamp = 0x0061,

        /// <summary>
        /// TODO
        /// </summary>
        UseTimestamp = 0x0062,

        /// <summary>
        /// TODO
        /// </summary>
        UseLockTimestamp = 0x0063,

        /// <summary>
        /// TODO
        /// </summary>
        HealkitMod = 0x0064,

        /// <summary>
        /// TODO
        /// </summary>
        FrozenTimestamp = 0x0065,

        /// <summary>
        /// TODO
        /// </summary>
        HealthRateMod = 0x0066,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceSwearTimestamp = 0x0067,

        /// <summary>
        /// TODO
        /// </summary>
        ObviousRadarRange = 0x0068,

        /// <summary>
        /// TODO
        /// </summary>
        HotspotCycleTime = 0x0069,

        /// <summary>
        /// TODO
        /// </summary>
        HotspotCycleTimeVariance = 0x006A,

        /// <summary>
        /// TODO
        /// </summary>
        SpamTimestamp = 0x006B,

        /// <summary>
        /// TODO
        /// </summary>
        SpamRate = 0x006C,

        /// <summary>
        /// TODO
        /// </summary>
        BondWieldedTreasure = 0x006D,

        /// <summary>
        /// TODO
        /// </summary>
        BulkMod = 0x006E,

        /// <summary>
        /// TODO
        /// </summary>
        SizeMod = 0x006F,

        /// <summary>
        /// TODO
        /// </summary>
        GagTimestamp = 0x0070,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorUpdateTimestamp = 0x0071,

        /// <summary>
        /// TODO
        /// </summary>
        DeathSpamTimestamp = 0x0072,

        /// <summary>
        /// TODO
        /// </summary>
        DeathSpamRate = 0x0073,

        /// <summary>
        /// TODO
        /// </summary>
        WildAttackProbability = 0x0074,

        /// <summary>
        /// TODO
        /// </summary>
        FocusedProbability = 0x0075,

        /// <summary>
        /// TODO
        /// </summary>
        CrashAndTurnProbability = 0x0076,

        /// <summary>
        /// TODO
        /// </summary>
        CrashAndTurnRadius = 0x0077,

        /// <summary>
        /// TODO
        /// </summary>
        CrashAndTurnBias = 0x0078,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorInitialDelay = 0x0079,

        /// <summary>
        /// TODO
        /// </summary>
        AiAcquireHealth = 0x007A,

        /// <summary>
        /// TODO
        /// </summary>
        AiAcquireStamina = 0x007B,

        /// <summary>
        /// TODO
        /// </summary>
        AiAcquireMana = 0x007C,

        /// <summary>
        /// TODO
        /// </summary>
        ResistHealthDrain = 0x007D,

        /// <summary>
        /// TODO
        /// </summary>
        LifestoneProtectionTimestamp = 0x007E,

        /// <summary>
        /// TODO
        /// </summary>
        AiCounteractEnchantment = 0x007F,

        /// <summary>
        /// TODO
        /// </summary>
        AiDispelEnchantment = 0x0080,

        /// <summary>
        /// TODO
        /// </summary>
        TradeTimestamp = 0x0081,

        /// <summary>
        /// TODO
        /// </summary>
        AiTargetedDetectionRadius = 0x0082,

        /// <summary>
        /// TODO
        /// </summary>
        EmotePriority = 0x0083,

        /// <summary>
        /// TODO
        /// </summary>
        LastTeleportStartTimestamp = 0x0084,

        /// <summary>
        /// TODO
        /// </summary>
        EventSpamTimestamp = 0x0085,

        /// <summary>
        /// TODO
        /// </summary>
        EventSpamRate = 0x0086,

        /// <summary>
        /// TODO
        /// </summary>
        InventoryOffset = 0x0087,

        /// <summary>
        /// TODO
        /// </summary>
        CriticalMultiplier = 0x0088,

        /// <summary>
        /// TODO
        /// </summary>
        ManaStoneDestroyChance = 0x0089,

        /// <summary>
        /// TODO
        /// </summary>
        SlayerDamageBonus = 0x008A,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceInfoSpamTimestamp = 0x008B,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceInfoSpamRate = 0x008C,

        /// <summary>
        /// TODO
        /// </summary>
        NextSpellcastTimestamp = 0x008D,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalRequestedTimestamp = 0x008E,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalHeartbeatDueTimestamp = 0x008F,

        /// <summary>
        /// TODO
        /// </summary>
        ManaConversionMod = 0x0090,

        /// <summary>
        /// TODO
        /// </summary>
        LastPkAttackTimestamp = 0x0091,

        /// <summary>
        /// TODO
        /// </summary>
        FellowshipUpdateTimestamp = 0x0092,

        /// <summary>
        /// TODO
        /// </summary>
        CriticalFrequency = 0x0093,

        /// <summary>
        /// TODO
        /// </summary>
        LimboStartTimestamp = 0x0094,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponMissileDefense = 0x0095,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponMagicDefense = 0x0096,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreShield = 0x0097,

        /// <summary>
        /// TODO
        /// </summary>
        ElementalDamageMod = 0x0098,

        /// <summary>
        /// TODO
        /// </summary>
        StartMissileAttackTimestamp = 0x0099,

        /// <summary>
        /// TODO
        /// </summary>
        LastRareUsedTimestamp = 0x009A,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreArmor = 0x009B,

        /// <summary>
        /// TODO
        /// </summary>
        ProcSpellRate = 0x009C,

        /// <summary>
        /// TODO
        /// </summary>
        ResistanceModifier = 0x009D,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceGagTimestamp = 0x009E,

        /// <summary>
        /// TODO
        /// </summary>
        AbsorbMagicDamage = 0x009F,

        /// <summary>
        /// TODO
        /// </summary>
        CachedMaxAbsorbMagicDamage = 0x00A0,

        /// <summary>
        /// TODO
        /// </summary>
        GagDuration = 0x00A1,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceGagDuration = 0x00A2,

        /// <summary>
        /// TODO
        /// </summary>
        GlobalXpMod = 0x00A3,

        /// <summary>
        /// TODO
        /// </summary>
        HealingModifier = 0x00A4,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorModVsNether = 0x00A5,

        /// <summary>
        /// TODO
        /// </summary>
        ResistNether = 0x00A6,

        /// <summary>
        /// TODO
        /// </summary>
        CooldownDuration = 0x00A7,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraOffense = 0x00A8,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraDefense = 0x00A9,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraElemental = 0x00AA,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraManaConv = 0x00AB,

    }
}
