using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    /// <summary>
    /// The IntPropertyID identifies a specific Character or Object int property.
    /// </summary>
    public enum IntPropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        ItemType = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        CreatureType = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        PaletteTemplate = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        ClothingPriority = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        EncumbranceVal = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        ItemsCapacity = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        ContainersCapacity = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        Mass = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        ValidLocations = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentWieldedLocation = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        MaxStackSize = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        StackSize = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        StackUnitEncumbrance = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        StackUnitMass = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        StackUnitValue = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        ItemUseable = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        RareId = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        UiEffects = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        Value = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        CoinValue = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        TotalExperience = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        AvailableCharacter = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        TotalSkillCredits = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        AvailableSkillCredits = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        Level = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        AccountRequirements = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorType = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        ArmorLevel = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceCpPool = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceRank = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        ChannelsAllowed = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        ChannelsActive = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        Bonded = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        MonarchsRank = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceFollowers = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        ResistMagic = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        ResistItemAppraisal = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        ResistLockpick = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        DeprecatedResistRepair = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        CombatMode = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentAttackHeight = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        CombatCollisions = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        NumDeaths = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        Damage = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        DamageType = 0x002D,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultCombatStyle = 0x002E,

        /// <summary>
        /// TODO
        /// </summary>
        AttackType = 0x002F,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponSkill = 0x0030,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponTime = 0x0031,

        /// <summary>
        /// TODO
        /// </summary>
        AmmoType = 0x0032,

        /// <summary>
        /// TODO
        /// </summary>
        CombatUse = 0x0033,

        /// <summary>
        /// TODO
        /// </summary>
        ParentLocation = 0x0034,

        /// <summary>
        /// TODO
        /// </summary>
        PlacementPosition = 0x0035,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponEncumbrance = 0x0036,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponMass = 0x0037,

        /// <summary>
        /// TODO
        /// </summary>
        ShieldValue = 0x0038,

        /// <summary>
        /// TODO
        /// </summary>
        ShieldEncumbrance = 0x0039,

        /// <summary>
        /// TODO
        /// </summary>
        MissileInventoryLocation = 0x003A,

        /// <summary>
        /// TODO
        /// </summary>
        FullDamageType = 0x003B,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponRange = 0x003C,

        /// <summary>
        /// TODO
        /// </summary>
        AttackersSkill = 0x003D,

        /// <summary>
        /// TODO
        /// </summary>
        DefendersSkill = 0x003E,

        /// <summary>
        /// TODO
        /// </summary>
        AttackersSkillValue = 0x003F,

        /// <summary>
        /// TODO
        /// </summary>
        AttackersClass = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        Placement = 0x0041,

        /// <summary>
        /// TODO
        /// </summary>
        CheckpointStatus = 0x0042,

        /// <summary>
        /// TODO
        /// </summary>
        Tolerance = 0x0043,

        /// <summary>
        /// TODO
        /// </summary>
        TargetingTactic = 0x0044,

        /// <summary>
        /// TODO
        /// </summary>
        CombatTactic = 0x0045,

        /// <summary>
        /// TODO
        /// </summary>
        HomesickTargetingTactic = 0x0046,

        /// <summary>
        /// TODO
        /// </summary>
        NumFollowFailures = 0x0047,

        /// <summary>
        /// TODO
        /// </summary>
        FriendType = 0x0048,

        /// <summary>
        /// TODO
        /// </summary>
        FoeType = 0x0049,

        /// <summary>
        /// TODO
        /// </summary>
        MerchandiseItemTypes = 0x004A,

        /// <summary>
        /// TODO
        /// </summary>
        MerchandiseMinValue = 0x004B,

        /// <summary>
        /// TODO
        /// </summary>
        MerchandiseMaxValue = 0x004C,

        /// <summary>
        /// TODO
        /// </summary>
        NumItemsSold = 0x004D,

        /// <summary>
        /// TODO
        /// </summary>
        NumItemsBought = 0x004E,

        /// <summary>
        /// TODO
        /// </summary>
        MoneyIncome = 0x004F,

        /// <summary>
        /// TODO
        /// </summary>
        MoneyOutflow = 0x0050,

        /// <summary>
        /// TODO
        /// </summary>
        MaxGeneratedObjects = 0x0051,

        /// <summary>
        /// TODO
        /// </summary>
        InitGeneratedObjects = 0x0052,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationResponse = 0x0053,

        /// <summary>
        /// TODO
        /// </summary>
        OriginalValue = 0x0054,

        /// <summary>
        /// TODO
        /// </summary>
        NumMoveFailures = 0x0055,

        /// <summary>
        /// TODO
        /// </summary>
        MinLevel = 0x0056,

        /// <summary>
        /// TODO
        /// </summary>
        MaxLevel = 0x0057,

        /// <summary>
        /// TODO
        /// </summary>
        LockpickMod = 0x0058,

        /// <summary>
        /// TODO
        /// </summary>
        BoosterEnum = 0x0059,

        /// <summary>
        /// TODO
        /// </summary>
        BoostValue = 0x005A,

        /// <summary>
        /// TODO
        /// </summary>
        MaxStructure = 0x005B,

        /// <summary>
        /// TODO
        /// </summary>
        Structure = 0x005C,

        /// <summary>
        /// TODO
        /// </summary>
        PhysicsState = 0x005D,

        /// <summary>
        /// TODO
        /// </summary>
        TargetType = 0x005E,

        /// <summary>
        /// TODO
        /// </summary>
        RadarBlipColor = 0x005F,

        /// <summary>
        /// TODO
        /// </summary>
        EncumbranceCapacity = 0x0060,

        /// <summary>
        /// TODO
        /// </summary>
        LoginTimestamp = 0x0061,

        /// <summary>
        /// TODO
        /// </summary>
        CreationTimestamp = 0x0062,

        /// <summary>
        /// TODO
        /// </summary>
        PkLevelModifier = 0x0063,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorType = 0x0064,

        /// <summary>
        /// TODO
        /// </summary>
        AiAllowedCombatStyle = 0x0065,

        /// <summary>
        /// TODO
        /// </summary>
        LogoffTimestamp = 0x0066,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorDestructionType = 0x0067,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationCreateClass = 0x0068,

        /// <summary>
        /// TODO
        /// </summary>
        ItemWorkmanship = 0x0069,

        /// <summary>
        /// TODO
        /// </summary>
        ItemSpellcraft = 0x006A,

        /// <summary>
        /// TODO
        /// </summary>
        ItemCurMana = 0x006B,

        /// <summary>
        /// TODO
        /// </summary>
        ItemMaxMana = 0x006C,

        /// <summary>
        /// TODO
        /// </summary>
        ItemDifficulty = 0x006D,

        /// <summary>
        /// TODO
        /// </summary>
        ItemAllegianceRankLimit = 0x006E,

        /// <summary>
        /// TODO
        /// </summary>
        PortalBitmask = 0x006F,

        /// <summary>
        /// TODO
        /// </summary>
        AdvocateLevel = 0x0070,

        /// <summary>
        /// TODO
        /// </summary>
        Gender = 0x0071,

        /// <summary>
        /// TODO
        /// </summary>
        Attuned = 0x0072,

        /// <summary>
        /// TODO
        /// </summary>
        ItemSkillLevelLimit = 0x0073,

        /// <summary>
        /// TODO
        /// </summary>
        GateLogic = 0x0074,

        /// <summary>
        /// TODO
        /// </summary>
        ItemManaCost = 0x0075,

        /// <summary>
        /// TODO
        /// </summary>
        Logoff = 0x0076,

        /// <summary>
        /// TODO
        /// </summary>
        Active = 0x0077,

        /// <summary>
        /// TODO
        /// </summary>
        AttackHeight = 0x0078,

        /// <summary>
        /// TODO
        /// </summary>
        NumAttackFailures = 0x0079,

        /// <summary>
        /// TODO
        /// </summary>
        AiCpThreshold = 0x007A,

        /// <summary>
        /// TODO
        /// </summary>
        AiAdvancementStrategy = 0x007B,

        /// <summary>
        /// TODO
        /// </summary>
        Version = 0x007C,

        /// <summary>
        /// TODO
        /// </summary>
        Age = 0x007D,

        /// <summary>
        /// TODO
        /// </summary>
        VendorHappyMean = 0x007E,

        /// <summary>
        /// TODO
        /// </summary>
        VendorHappyVariance = 0x007F,

        /// <summary>
        /// TODO
        /// </summary>
        CloakStatus = 0x0080,

        /// <summary>
        /// TODO
        /// </summary>
        VitaeCpPool = 0x0081,

        /// <summary>
        /// TODO
        /// </summary>
        NumServicesSold = 0x0082,

        /// <summary>
        /// TODO
        /// </summary>
        MaterialType = 0x0083,

        /// <summary>
        /// TODO
        /// </summary>
        NumAllegianceBreaks = 0x0084,

        /// <summary>
        /// TODO
        /// </summary>
        ShowableOnRadar = 0x0085,

        /// <summary>
        /// TODO
        /// </summary>
        PlayerKillerStatus = 0x0086,

        /// <summary>
        /// TODO
        /// </summary>
        VendorHappyMaxItems = 0x0087,

        /// <summary>
        /// TODO
        /// </summary>
        ScorePageNum = 0x0088,

        /// <summary>
        /// TODO
        /// </summary>
        ScoreConfigNum = 0x0089,

        /// <summary>
        /// TODO
        /// </summary>
        ScoreNumScores = 0x008A,

        /// <summary>
        /// TODO
        /// </summary>
        DeathLevel = 0x008B,

        /// <summary>
        /// TODO
        /// </summary>
        AiOptions = 0x008C,

        /// <summary>
        /// TODO
        /// </summary>
        OpenToEveryone = 0x008D,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorTimeType = 0x008E,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorStartTime = 0x008F,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorEndTime = 0x0090,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorEndDestructionType = 0x0091,

        /// <summary>
        /// TODO
        /// </summary>
        XpOverride = 0x0092,

        /// <summary>
        /// TODO
        /// </summary>
        NumCrashAndTurns = 0x0093,

        /// <summary>
        /// TODO
        /// </summary>
        ComponentWarningThreshold = 0x0094,

        /// <summary>
        /// TODO
        /// </summary>
        HouseStatus = 0x0095,

        /// <summary>
        /// TODO
        /// </summary>
        HookPlacement = 0x0096,

        /// <summary>
        /// TODO
        /// </summary>
        HookType = 0x0097,

        /// <summary>
        /// TODO
        /// </summary>
        HookItemType = 0x0098,

        /// <summary>
        /// TODO
        /// </summary>
        AiPpThreshold = 0x0099,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorVersion = 0x009A,

        /// <summary>
        /// TODO
        /// </summary>
        HouseType = 0x009B,

        /// <summary>
        /// TODO
        /// </summary>
        PickupEmoteOffset = 0x009C,

        /// <summary>
        /// TODO
        /// </summary>
        WeenieIteration = 0x009D,

        /// <summary>
        /// TODO
        /// </summary>
        WieldRequirements = 0x009E,

        /// <summary>
        /// TODO
        /// </summary>
        WieldSkilltype = 0x009F,

        /// <summary>
        /// TODO
        /// </summary>
        WieldDifficulty = 0x00A0,

        /// <summary>
        /// TODO
        /// </summary>
        HouseMaxHooksUsable = 0x00A1,

        /// <summary>
        /// TODO
        /// </summary>
        HouseCurrentHooksUsable = 0x00A2,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceMinLevel = 0x00A3,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceMaxLevel = 0x00A4,

        /// <summary>
        /// TODO
        /// </summary>
        HouseRelinkHookCount = 0x00A5,

        /// <summary>
        /// TODO
        /// </summary>
        SlayerCreatureType = 0x00A6,

        /// <summary>
        /// TODO
        /// </summary>
        ConfirmationInProgress = 0x00A7,

        /// <summary>
        /// TODO
        /// </summary>
        ConfirmationTypeInProgress = 0x00A8,

        /// <summary>
        /// TODO
        /// </summary>
        TsysMutationData = 0x00A9,

        /// <summary>
        /// TODO
        /// </summary>
        NumItemsInMaterial = 0x00AA,

        /// <summary>
        /// TODO
        /// </summary>
        NumTimesTinkered = 0x00AB,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalLongDescDecoration = 0x00AC,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalLockpickSuccessPercent = 0x00AD,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalPages = 0x00AE,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalMaxPages = 0x00AF,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalItemSkill = 0x00B0,

        /// <summary>
        /// TODO
        /// </summary>
        GemCount = 0x00B1,

        /// <summary>
        /// TODO
        /// </summary>
        GemType = 0x00B2,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuedEffect = 0x00B3,

        /// <summary>
        /// TODO
        /// </summary>
        AttackersRawSkillValue = 0x00B4,

        /// <summary>
        /// TODO
        /// </summary>
        ChessRank = 0x00B5,

        /// <summary>
        /// TODO
        /// </summary>
        ChessTotalGames = 0x00B6,

        /// <summary>
        /// TODO
        /// </summary>
        ChessGamesWon = 0x00B7,

        /// <summary>
        /// TODO
        /// </summary>
        ChessGamesLost = 0x00B8,

        /// <summary>
        /// TODO
        /// </summary>
        TypeOfAlteration = 0x00B9,

        /// <summary>
        /// TODO
        /// </summary>
        SkillToBeAltered = 0x00BA,

        /// <summary>
        /// TODO
        /// </summary>
        SkillAlterationCount = 0x00BB,

        /// <summary>
        /// TODO
        /// </summary>
        HeritageGroup = 0x00BC,

        /// <summary>
        /// TODO
        /// </summary>
        TransferFromAttribute = 0x00BD,

        /// <summary>
        /// TODO
        /// </summary>
        TransferToAttribute = 0x00BE,

        /// <summary>
        /// TODO
        /// </summary>
        AttributeTransferCount = 0x00BF,

        /// <summary>
        /// TODO
        /// </summary>
        FakeFishingSkill = 0x00C0,

        /// <summary>
        /// TODO
        /// </summary>
        NumKeys = 0x00C1,

        /// <summary>
        /// TODO
        /// </summary>
        DeathTimestamp = 0x00C2,

        /// <summary>
        /// TODO
        /// </summary>
        PkTimestamp = 0x00C3,

        /// <summary>
        /// TODO
        /// </summary>
        VictimTimestamp = 0x00C4,

        /// <summary>
        /// TODO
        /// </summary>
        HookGroup = 0x00C5,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceSwearTimestamp = 0x00C6,

        /// <summary>
        /// TODO
        /// </summary>
        HousePurchaseTimestamp = 0x00C7,

        /// <summary>
        /// TODO
        /// </summary>
        RedirectableEquippedArmorCount = 0x00C8,

        /// <summary>
        /// TODO
        /// </summary>
        MeleedefenseImbuedEffectTypeCache = 0x00C9,

        /// <summary>
        /// TODO
        /// </summary>
        MissileDefenseImbuedEffectTypeCache = 0x00CA,

        /// <summary>
        /// TODO
        /// </summary>
        MagicDefenseImbuedEffectTypeCache = 0x00CB,

        /// <summary>
        /// TODO
        /// </summary>
        ElementalDamageBonus = 0x00CC,

        /// <summary>
        /// TODO
        /// </summary>
        ImbueAttempts = 0x00CD,

        /// <summary>
        /// TODO
        /// </summary>
        ImbueSuccesses = 0x00CE,

        /// <summary>
        /// TODO
        /// </summary>
        CreatureKills = 0x00CF,

        /// <summary>
        /// TODO
        /// </summary>
        PlayerKillsPk = 0x00D0,

        /// <summary>
        /// TODO
        /// </summary>
        PlayerKillsPkl = 0x00D1,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierOne = 0x00D2,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierTwo = 0x00D3,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierThree = 0x00D4,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierFour = 0x00D5,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierFive = 0x00D6,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationStat = 0x00D7,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationFamilyStat = 0x00D8,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateFamily = 0x00D9,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateStrength = 0x00DA,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateEndurance = 0x00DB,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateCoordination = 0x00DC,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateQuickness = 0x00DD,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateFocus = 0x00DE,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInnateSelf = 0x00DF,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeSalvaging = 0x00E0,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeItemTinkering = 0x00E1,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeArmorTinkering = 0x00E2,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeMagicItemTinkering = 0x00E3,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeWeaponTinkering = 0x00E4,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationExtraPackSlot = 0x00E5,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationIncreasedCarryingCapacity = 0x00E6,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationLessDeathItemLoss = 0x00E7,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpellsRemainPastDeath = 0x00E8,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationCriticalDefense = 0x00E9,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationBonusXp = 0x00EA,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationBonusSalvage = 0x00EB,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationBonusImbueChance = 0x00EC,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationFasterRegen = 0x00ED,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationIncreasedSpellDuration = 0x00EE,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceFamily = 0x00EF,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceSlash = 0x00F0,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistancePierce = 0x00F1,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceBlunt = 0x00F2,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceAcid = 0x00F3,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceFire = 0x00F4,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceFrost = 0x00F5,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceLightning = 0x00F6,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierOneLogin = 0x00F7,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierTwoLogin = 0x00F8,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierThreeLogin = 0x00F9,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierFourLogin = 0x00FA,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierFiveLogin = 0x00FB,

        /// <summary>
        /// TODO
        /// </summary>
        RaresLoginTimestamp = 0x00FC,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierSix = 0x00FD,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierSeven = 0x00FE,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierSixLogin = 0x00FF,

        /// <summary>
        /// TODO
        /// </summary>
        RaresTierSevenLogin = 0x0100,

        /// <summary>
        /// TODO
        /// </summary>
        ItemAttributeLimit = 0x0101,

        /// <summary>
        /// TODO
        /// </summary>
        ItemAttributeLevelLimit = 0x0102,

        /// <summary>
        /// TODO
        /// </summary>
        ItemAttribute2ndLimit = 0x0103,

        /// <summary>
        /// TODO
        /// </summary>
        ItemAttribute2ndLevelLimit = 0x0104,

        /// <summary>
        /// TODO
        /// </summary>
        CharacterTitleId = 0x0105,

        /// <summary>
        /// TODO
        /// </summary>
        NumCharacterTitles = 0x0106,

        /// <summary>
        /// TODO
        /// </summary>
        ResistanceModifierType = 0x0107,

        /// <summary>
        /// TODO
        /// </summary>
        FreeTinkersBitfield = 0x0108,

        /// <summary>
        /// TODO
        /// </summary>
        EquipmentSetId = 0x0109,

        /// <summary>
        /// TODO
        /// </summary>
        PetClass = 0x010A,

        /// <summary>
        /// TODO
        /// </summary>
        Lifespan = 0x010B,

        /// <summary>
        /// TODO
        /// </summary>
        RemainingLifespan = 0x010C,

        /// <summary>
        /// TODO
        /// </summary>
        UseCreateQuantity = 0x010D,

        /// <summary>
        /// TODO
        /// </summary>
        WieldRequirements2 = 0x010E,

        /// <summary>
        /// TODO
        /// </summary>
        WieldSkilltype2 = 0x010F,

        /// <summary>
        /// TODO
        /// </summary>
        WieldDifficulty2 = 0x0110,

        /// <summary>
        /// TODO
        /// </summary>
        WieldRequirements3 = 0x0111,

        /// <summary>
        /// TODO
        /// </summary>
        WieldSkilltype3 = 0x0112,

        /// <summary>
        /// TODO
        /// </summary>
        WieldDifficulty3 = 0x0113,

        /// <summary>
        /// TODO
        /// </summary>
        WieldRequirements4 = 0x0114,

        /// <summary>
        /// TODO
        /// </summary>
        WieldSkilltype4 = 0x0115,

        /// <summary>
        /// TODO
        /// </summary>
        WieldDifficulty4 = 0x0116,

        /// <summary>
        /// TODO
        /// </summary>
        Unique = 0x0117,

        /// <summary>
        /// TODO
        /// </summary>
        SharedCooldown = 0x0118,

        /// <summary>
        /// TODO
        /// </summary>
        Faction1Bits = 0x0119,

        /// <summary>
        /// TODO
        /// </summary>
        Faction2Bits = 0x011A,

        /// <summary>
        /// TODO
        /// </summary>
        Faction3Bits = 0x011B,

        /// <summary>
        /// TODO
        /// </summary>
        Hatred1Bits = 0x011C,

        /// <summary>
        /// TODO
        /// </summary>
        Hatred2Bits = 0x011D,

        /// <summary>
        /// TODO
        /// </summary>
        Hatred3Bits = 0x011E,

        /// <summary>
        /// TODO
        /// </summary>
        SocietyRankCelhan = 0x011F,

        /// <summary>
        /// TODO
        /// </summary>
        SocietyRankEldweb = 0x0120,

        /// <summary>
        /// TODO
        /// </summary>
        SocietyRankRadblo = 0x0121,

        /// <summary>
        /// TODO
        /// </summary>
        HearLocalSignals = 0x0122,

        /// <summary>
        /// TODO
        /// </summary>
        HearLocalSignalsRadius = 0x0123,

        /// <summary>
        /// TODO
        /// </summary>
        Cleaving = 0x0124,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSpecializeGearcraft = 0x0125,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInfusedCreatureMagic = 0x0126,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInfusedItemMagic = 0x0127,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInfusedLifeMagic = 0x0128,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInfusedWarMagic = 0x0129,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationCriticalExpertise = 0x012A,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationCriticalPower = 0x012B,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSkilledMelee = 0x012C,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSkilledMissile = 0x012D,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationSkilledMagic = 0x012E,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuedEffect2 = 0x012F,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuedEffect3 = 0x0130,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuedEffect4 = 0x0131,

        /// <summary>
        /// TODO
        /// </summary>
        ImbuedEffect5 = 0x0132,

        /// <summary>
        /// TODO
        /// </summary>
        DamageRating = 0x0133,

        /// <summary>
        /// TODO
        /// </summary>
        DamageResistRating = 0x0134,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationDamageBonus = 0x0135,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationDamageReduction = 0x0136,

        /// <summary>
        /// TODO
        /// </summary>
        ImbueStackingBits = 0x0137,

        /// <summary>
        /// TODO
        /// </summary>
        HealOverTime = 0x0138,

        /// <summary>
        /// TODO
        /// </summary>
        CritRating = 0x0139,

        /// <summary>
        /// TODO
        /// </summary>
        CritDamageRating = 0x013A,

        /// <summary>
        /// TODO
        /// </summary>
        CritResistRating = 0x013B,

        /// <summary>
        /// TODO
        /// </summary>
        CritDamageResistRating = 0x013C,

        /// <summary>
        /// TODO
        /// </summary>
        HealingResistRating = 0x013D,

        /// <summary>
        /// TODO
        /// </summary>
        DamageOverTime = 0x013E,

        /// <summary>
        /// TODO
        /// </summary>
        ItemMaxLevel = 0x013F,

        /// <summary>
        /// TODO
        /// </summary>
        ItemXpStyle = 0x0140,

        /// <summary>
        /// TODO
        /// </summary>
        EquipmentSetExtra = 0x0141,

        /// <summary>
        /// TODO
        /// </summary>
        AetheriaBitfield = 0x0142,

        /// <summary>
        /// TODO
        /// </summary>
        HealingBoostRating = 0x0143,

        /// <summary>
        /// TODO
        /// </summary>
        HeritageSpecificArmor = 0x0144,

        /// <summary>
        /// TODO
        /// </summary>
        AlternateRacialSkills = 0x0145,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationJackOfAllTrades = 0x0146,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationResistanceNether = 0x0147,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationInfusedVoidMagic = 0x0148,

        /// <summary>
        /// TODO
        /// </summary>
        WeaknessRating = 0x0149,

        /// <summary>
        /// TODO
        /// </summary>
        NetherOverTime = 0x014A,

        /// <summary>
        /// TODO
        /// </summary>
        NetherResistRating = 0x014B,

        /// <summary>
        /// TODO
        /// </summary>
        LuminanceAward = 0x014C,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugDamageRating = 0x014D,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugDamageReductionRating = 0x014E,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugCritDamageRating = 0x014F,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugCritReductionRating = 0x0150,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugSurgeEffectRating = 0x0151,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugSurgeChanceRating = 0x0152,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugItemManaUsage = 0x0153,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugItemManaGain = 0x0154,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugVitality = 0x0155,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugHealingRating = 0x0156,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugSkilledCraft = 0x0157,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugSkilledSpec = 0x0158,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugNoDestroyCraft = 0x0159,

        /// <summary>
        /// TODO
        /// </summary>
        RestrictInteraction = 0x015A,

        /// <summary>
        /// TODO
        /// </summary>
        OlthoiLootTimestamp = 0x015B,

        /// <summary>
        /// TODO
        /// </summary>
        OlthoiLootStep = 0x015C,

        /// <summary>
        /// TODO
        /// </summary>
        UseCreatesContractId = 0x015D,

        /// <summary>
        /// TODO
        /// </summary>
        DotResistRating = 0x015E,

        /// <summary>
        /// TODO
        /// </summary>
        LifeResistRating = 0x015F,

        /// <summary>
        /// TODO
        /// </summary>
        CloakWeaveProc = 0x0160,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponType = 0x0161,

        /// <summary>
        /// TODO
        /// </summary>
        MeleeMastery = 0x0162,

        /// <summary>
        /// TODO
        /// </summary>
        RangedMastery = 0x0163,

        /// <summary>
        /// TODO
        /// </summary>
        SneakAttackRating = 0x0164,

        /// <summary>
        /// TODO
        /// </summary>
        RecklessnessRating = 0x0165,

        /// <summary>
        /// TODO
        /// </summary>
        DeceptionRating = 0x0166,

        /// <summary>
        /// TODO
        /// </summary>
        CombatPetRange = 0x0167,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraDamage = 0x0168,

        /// <summary>
        /// TODO
        /// </summary>
        WeaponAuraSpeed = 0x0169,

        /// <summary>
        /// TODO
        /// </summary>
        SummoningMastery = 0x016A,

        /// <summary>
        /// TODO
        /// </summary>
        HeartbeatLifespan = 0x016B,

        /// <summary>
        /// TODO
        /// </summary>
        UseLevelRequirement = 0x016C,

        /// <summary>
        /// TODO
        /// </summary>
        LumAugAllSkills = 0x016D,

        /// <summary>
        /// TODO
        /// </summary>
        UseRequiresSkill = 0x016E,

        /// <summary>
        /// TODO
        /// </summary>
        UseRequiresSkillLevel = 0x016F,

        /// <summary>
        /// TODO
        /// </summary>
        UseRequiresSkillSpec = 0x0170,

        /// <summary>
        /// TODO
        /// </summary>
        UseRequiresLevel = 0x0171,

        /// <summary>
        /// TODO
        /// </summary>
        GearDamage = 0x0172,

        /// <summary>
        /// TODO
        /// </summary>
        GearDamageResist = 0x0173,

        /// <summary>
        /// TODO
        /// </summary>
        GearCrit = 0x0174,

        /// <summary>
        /// TODO
        /// </summary>
        GearCritResist = 0x0175,

        /// <summary>
        /// TODO
        /// </summary>
        GearCritDamage = 0x0176,

        /// <summary>
        /// TODO
        /// </summary>
        GearCritDamageResist = 0x0177,

        /// <summary>
        /// TODO
        /// </summary>
        GearHealingBoost = 0x0178,

        /// <summary>
        /// TODO
        /// </summary>
        GearNetherResist = 0x0179,

        /// <summary>
        /// TODO
        /// </summary>
        GearLifeResist = 0x017A,

        /// <summary>
        /// TODO
        /// </summary>
        GearMaxHealth = 0x017B,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown380 = 0x017C,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown381 = 0x017D,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown382 = 0x017E,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown383 = 0x017F,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown384 = 0x0180,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown385 = 0x0181,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown386 = 0x0182,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown387 = 0x0183,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown388 = 0x0184,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown389 = 0x0185,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown390 = 0x0186,

    }
}
