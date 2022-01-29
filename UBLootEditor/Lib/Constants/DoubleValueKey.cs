using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Lib.Constants {
    public enum DoubleValueKey {
        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        ManaRateOfChange = 5,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        [HasBuffedValue]
        [RequiresServerData]
        MeleeDefenseBonus = 29,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        ManaTransferEfficiency = 87,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        HealingKitRestoreBonus = 100,

        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        ManaStoneChanceDestruct = 137,

        [ConditionFilter(RuleConditionFilter.Wand)]
        [RequiresServerData]
        [HasBuffedValue]
        ManaCBonus = 144,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        [RequiresServerData]
        MissileDBonus = 149,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        [RequiresServerData]
        MagicDBonus = 150,

        [ConditionFilter(RuleConditionFilter.Weapons)]
        [HasBuffedValue]
        [RequiresServerData]
        ElementalDamageVersusMonsters = 152,

        [ConditionFilter(RuleConditionFilter.Armor)]
        [RequiresServerData]
        SlashProt = 167772160,

        [ConditionFilter(RuleConditionFilter.Armor)]
        [RequiresServerData]
        PierceProt = 167772161,

        [ConditionFilter(RuleConditionFilter.Armor)]
        [RequiresServerData]
        BludgeonProt = 167772162,

        [ConditionFilter(RuleConditionFilter.Armor)]
        [RequiresServerData]
        AcidProt = 167772163,

        [ConditionFilter(RuleConditionFilter.Armor)]
        [RequiresServerData]
        LightningProt = 167772164,

        [ConditionFilter(RuleConditionFilter.Armor)]
        [RequiresServerData]
        FireProt = 167772165,

        [ConditionFilter(RuleConditionFilter.Armor)]
        [RequiresServerData]
        ColdProt = 167772166,

        [ConditionFilter(RuleConditionFilter.Creature)]
        Heading = 167772167,

        [ConditionFilter(RuleConditionFilter.All)]
        ApproachDistance = 167772168,

        [ConditionFilter(RuleConditionFilter.Salvage)]
        SalvageWorkmanship = 167772169,

        [ConditionFilter(RuleConditionFilter.All)]
        Scale = 167772170,

        [ConditionFilter(RuleConditionFilter.MeleeWeapon)]
        [RequiresServerData]
        Variance = 167772171,

        [ConditionFilter(RuleConditionFilter.Weapons)]
        [HasBuffedValue]
        [RequiresServerData]
        AttackBonus = 167772172,

        [ConditionFilter(RuleConditionFilter.Wand | RuleConditionFilter.MissileWeapon)]
        [RequiresServerData]
        Range = 167772173,

        [ConditionFilter(RuleConditionFilter.Weapons)]
        [RequiresServerData]
        DamageBonus = 167772174,
    }
}
