using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Lib.Constants {
    public enum DoubleValueKey {
        [ConditionFilter(RuleConditionFilter.Item)]
        ManaRateOfChange = 5,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        [HasBuffedValue]
        MeleeDefenseBonus = 29,

        [ConditionFilter(RuleConditionFilter.Item)]
        ManaTransferEfficiency = 87,

        [ConditionFilter(RuleConditionFilter.Item)]
        HealingKitRestoreBonus = 100,

        [ConditionFilter(RuleConditionFilter.Item)]
        ManaStoneChanceDestruct = 137,

        [ConditionFilter(RuleConditionFilter.Wand)]
        [HasBuffedValue]
        ManaCBonus = 144,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        MissileDBonus = 149,

        [ConditionFilter(RuleConditionFilter.Equippable)]
        MagicDBonus = 150,

        [ConditionFilter(RuleConditionFilter.Weapons)]
        [HasBuffedValue]
        ElementalDamageVersusMonsters = 152,

        [ConditionFilter(RuleConditionFilter.Armor)]
        SlashProt = 167772160,

        [ConditionFilter(RuleConditionFilter.Armor)]
        PierceProt = 167772161,

        [ConditionFilter(RuleConditionFilter.Armor)]
        BludgeonProt = 167772162,

        [ConditionFilter(RuleConditionFilter.Armor)]
        AcidProt = 167772163,

        [ConditionFilter(RuleConditionFilter.Armor)]
        LightningProt = 167772164,

        [ConditionFilter(RuleConditionFilter.Armor)]
        FireProt = 167772165,

        [ConditionFilter(RuleConditionFilter.Armor)]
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
        Variance = 167772171,

        [ConditionFilter(RuleConditionFilter.Weapons)]
        [HasBuffedValue]
        AttackBonus = 167772172,

        [ConditionFilter(RuleConditionFilter.Wand | RuleConditionFilter.MissileWeapon)]
        Range = 167772173,

        [ConditionFilter(RuleConditionFilter.Weapons)]
        DamageBonus = 167772174,
    }
}
