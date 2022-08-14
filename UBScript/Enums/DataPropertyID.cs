using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    /// <summary>
    /// The DataPropertyId identifies a specific Character or Object data property.
    /// </summary>
    public enum DataPropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        Setup = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        MotionTable = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        SoundTable = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        CombatTable = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        QualityFilter = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        PaletteBase = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        ClothingBase = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        Icon = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        EyesTexture = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        NoseTexture = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        MouthTexture = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultEyesTexture = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultNoseTexture = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        DefaultMouthTexture = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        HairPalette = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        EyesPalette = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        SkinPalette = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        HeadObject = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationAnimation = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        InitMotion = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationSound = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        PhysicsEffectTable = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        UseSound = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        UseTargetAnimation = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        UseTargetSuccessAnimation = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        UseTargetFailureAnimation = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        UseUserAnimation = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        Spell = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        SpellComponent = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        PhysicsScript = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        LinkedPortalOne = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        WieldedTreasureType = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        UnknownGuessedname = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        UnknownGuessedname2 = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        DeathTreasureType = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        MutateFilter = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        ItemSkillLimit = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        UseCreateItem = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        DeathSpell = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        VendorsClassId = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        ItemSpecializedOnly = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        HouseId = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        AccountHouseId = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        RestrictionEffect = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        CreationMutationFilter = 0x002D,

        /// <summary>
        /// TODO
        /// </summary>
        TsysMutationFilter = 0x002E,

        /// <summary>
        /// TODO
        /// </summary>
        LastPortal = 0x002F,

        /// <summary>
        /// TODO
        /// </summary>
        LinkedPortalTwo = 0x0030,

        /// <summary>
        /// TODO
        /// </summary>
        OriginalPortal = 0x0031,

        /// <summary>
        /// TODO
        /// </summary>
        IconOverlay = 0x0032,

        /// <summary>
        /// TODO
        /// </summary>
        IconOverlaySecondary = 0x0033,

        /// <summary>
        /// TODO
        /// </summary>
        IconUnderlay = 0x0034,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationMutationFilter = 0x0035,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationEffect = 0x0036,

        /// <summary>
        /// TODO
        /// </summary>
        ProcSpell = 0x0037,

        /// <summary>
        /// TODO
        /// </summary>
        AugmentationCreateItem = 0x0038,

        /// <summary>
        /// TODO
        /// </summary>
        AlternateCurrency = 0x0039,

        /// <summary>
        /// TODO
        /// </summary>
        BlueSurgeSpell = 0x003A,

        /// <summary>
        /// TODO
        /// </summary>
        YellowSurgeSpell = 0x003B,

        /// <summary>
        /// TODO
        /// </summary>
        RedSurgeSpell = 0x003C,

        /// <summary>
        /// TODO
        /// </summary>
        OlthoiDeathTreasureType = 0x003D,

    }
}
