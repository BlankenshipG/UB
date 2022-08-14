using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    /// <summary>
    /// The BooleanPropertyID identifies a specific Character or Object boolean property.
    /// </summary>
    public enum BoolPropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        Stuck = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        Open = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        Locked = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        RotProof = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        AllegianceUpdateRequest = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        AiUsesMana = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        AiUseHumanMagicAnimations = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        AllowGive = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentlyAttacking = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        AttackerAi = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreCollisions = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        ReportCollisions = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        Ethereal = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        GravityStatus = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        LightsStatus = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        ScriptedCollision = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        Inelastic = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        Visibility = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        Attackable = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        SafeSpellComponents = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        AdvocateState = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        Inscribable = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        DestroyOnSell = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        UiHidden = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreHouseBarriers = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        HiddenAdmin = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        PkWounder = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        PkKiller = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        NoCorpse = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        UnderLifestoneProtection = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        ItemManaUpdatePending = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorStatus = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        ResetMessagePending = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultOpen = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultLocked = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultOn = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        OpenForBusiness = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        IsFrozen = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        DealMagicalItems = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        LogoffImDead = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        ReportCollisionsAsEnvironment = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        AllowEdgeSlide = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        AdvocateQuest = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        IsAdmin = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        IsArch = 0x002D,

        /// <summary>
        /// TODO
        /// </summary>
        IsSentinel = 0x002E,

        /// <summary>
        /// TODO
        /// </summary>
        IsAdvocate = 0x002F,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentlyPoweringUp = 0x0030,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorEnteredWorld = 0x0031,

        /// <summary>
        /// TODO
        /// </summary>
        NeverFailCasting = 0x0032,

        /// <summary>
        /// TODO
        /// </summary>
        VendorService = 0x0033,

        /// <summary>
        /// TODO
        /// </summary>
        AiImmobile = 0x0034,

        /// <summary>
        /// TODO
        /// </summary>
        DamagedByCollisions = 0x0035,

        /// <summary>
        /// TODO
        /// </summary>
        IsDynamic = 0x0036,

        /// <summary>
        /// TODO
        /// </summary>
        IsHot = 0x0037,

        /// <summary>
        /// TODO
        /// </summary>
        IsAffecting = 0x0038,

        /// <summary>
        /// TODO
        /// </summary>
        AffectsAis = 0x0039,

        /// <summary>
        /// TODO
        /// </summary>
        SpellQueueActive = 0x003A,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorDisabled = 0x003B,

        /// <summary>
        /// TODO
        /// </summary>
        IsAcceptingTells = 0x003C,

        /// <summary>
        /// TODO
        /// </summary>
        LoggingChannel = 0x003D,

        /// <summary>
        /// TODO
        /// </summary>
        OpensAnyLock = 0x003E,

        /// <summary>
        /// TODO
        /// </summary>
        UnlimitedUse = 0x003F,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratedTreasureItem = 0x0040,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreMagicResist = 0x0041,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreMagicArmor = 0x0042,

        /// <summary>
        /// TODO
        /// </summary>
        AiAllowTrade = 0x0043,

        /// <summary>
        /// TODO
        /// </summary>
        SpellComponentsRequired = 0x0044,

        /// <summary>
        /// TODO
        /// </summary>
        IsSellable = 0x0045,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreShieldsBySkill = 0x0046,

        /// <summary>
        /// TODO
        /// </summary>
        NoDraw = 0x0047,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationUntargeted = 0x0048,

        /// <summary>
        /// TODO
        /// </summary>
        HouseHasGottenPriorityBootPos = 0x0049,

        /// <summary>
        /// TODO
        /// </summary>
        GeneratorAutomaticDestruction = 0x004A,

        /// <summary>
        /// TODO
        /// </summary>
        HouseHooksVisible = 0x004B,

        /// <summary>
        /// TODO
        /// </summary>
        HouseRequiresMonarch = 0x004C,

        /// <summary>
        /// TODO
        /// </summary>
        HouseHooksEnabled = 0x004D,

        /// <summary>
        /// TODO
        /// </summary>
        HouseNotifiedHudOfHookCount = 0x004E,

        /// <summary>
        /// TODO
        /// </summary>
        AiAcceptEverything = 0x004F,

        /// <summary>
        /// TODO
        /// </summary>
        IgnorePortalRestrictions = 0x0050,

        /// <summary>
        /// TODO
        /// </summary>
        RequiresBackpackSlot = 0x0051,

        /// <summary>
        /// TODO
        /// </summary>
        DontTurnOrMoveWhenGiving = 0x0052,

        /// <summary>
        /// TODO
        /// </summary>
        NpcLooksLikeObject = 0x0053,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreCloIcons = 0x0054,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalHasAllowedWielder = 0x0055,

        /// <summary>
        /// TODO
        /// </summary>
        ChestRegenOnClose = 0x0056,

        /// <summary>
        /// TODO
        /// </summary>
        LogoffInMinigame = 0x0057,

        /// <summary>
        /// TODO
        /// </summary>
        PortalShowDestination = 0x0058,

        /// <summary>
        /// TODO
        /// </summary>
        PortalIgnoresPkAttackTimer = 0x0059,

        /// <summary>
        /// TODO
        /// </summary>
        NpcInteractsSilently = 0x005A,

        /// <summary>
        /// TODO
        /// </summary>
        Retained = 0x005B,

        /// <summary>
        /// TODO
        /// </summary>
        IgnoreAuthor = 0x005C,

        /// <summary>
        /// TODO
        /// </summary>
        Limbo = 0x005D,

        /// <summary>
        /// TODO
        /// </summary>
        AppraisalHasAllowedActivator = 0x005E,

        /// <summary>
        /// TODO
        /// </summary>
        ExistedBeforeAllegianceXpChanges = 0x005F,

        /// <summary>
        /// TODO
        /// </summary>
        IsDeaf = 0x0060,

        /// <summary>
        /// TODO
        /// </summary>
        IsPsr = 0x0061,

        /// <summary>
        /// TODO
        /// </summary>
        Invincible = 0x0062,

        /// <summary>
        /// TODO
        /// </summary>
        Ivoryable = 0x0063,

        /// <summary>
        /// TODO
        /// </summary>
        Dyable = 0x0064,

        /// <summary>
        /// TODO
        /// </summary>
        CanGenerateRare = 0x0065,

        /// <summary>
        /// TODO
        /// </summary>
        CorpseGeneratedRare = 0x0066,

        /// <summary>
        /// TODO
        /// </summary>
        NonProjectileMagicImmune = 0x0067,

        /// <summary>
        /// TODO
        /// </summary>
        ActdReceivedItems = 0x0068,

        /// <summary>
        /// TODO
        /// </summary>
        Unknown105 = 0x0069,

        /// <summary>
        /// TODO
        /// </summary>
        FirstEnterWorldDone = 0x006A,

        /// <summary>
        /// TODO
        /// </summary>
        RecallsDisabled = 0x006B,

        /// <summary>
        /// TODO
        /// </summary>
        RareUsesTimer = 0x006C,

        /// <summary>
        /// TODO
        /// </summary>
        ActdPreorderReceivedItems = 0x006D,

        /// <summary>
        /// TODO
        /// </summary>
        Afk = 0x006E,

        /// <summary>
        /// TODO
        /// </summary>
        IsGagged = 0x006F,

        /// <summary>
        /// TODO
        /// </summary>
        ProcSpellSelfTargeted = 0x0070,

        /// <summary>
        /// TODO
        /// </summary>
        IsAllegianceGagged = 0x0071,

        /// <summary>
        /// TODO
        /// </summary>
        EquipmentSetTriggerPiece = 0x0072,

        /// <summary>
        /// TODO
        /// </summary>
        Uninscribe = 0x0073,

        /// <summary>
        /// TODO
        /// </summary>
        WieldOnUse = 0x0074,

        /// <summary>
        /// TODO
        /// </summary>
        ChestClearedWhenClosed = 0x0075,

        /// <summary>
        /// TODO
        /// </summary>
        NeverAttack = 0x0076,

        /// <summary>
        /// TODO
        /// </summary>
        SuppressGenerateEffect = 0x0077,

        /// <summary>
        /// TODO
        /// </summary>
        TreasureCorpse = 0x0078,

        /// <summary>
        /// TODO
        /// </summary>
        EquipmentSetAddLevel = 0x0079,

        /// <summary>
        /// TODO
        /// </summary>
        BarberActive = 0x007A,

        /// <summary>
        /// TODO
        /// </summary>
        TopLayerPriority = 0x007B,

        /// <summary>
        /// TODO
        /// </summary>
        NoHeldItemShown = 0x007C,

        /// <summary>
        /// TODO
        /// </summary>
        LoginAtLifestone = 0x007D,

        /// <summary>
        /// TODO
        /// </summary>
        OlthoiPk = 0x007E,

        /// <summary>
        /// TODO
        /// </summary>
        Account15Days = 0x007F,

        /// <summary>
        /// TODO
        /// </summary>
        HadNoVitae = 0x0080,

        /// <summary>
        /// TODO
        /// </summary>
        NoOlthoiTalk = 0x0081,

        /// <summary>
        /// TODO
        /// </summary>
        AutowieldLeft = 0x0082,

    }
}
