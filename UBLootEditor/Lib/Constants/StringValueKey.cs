using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Lib.Constants {
    public enum StringValueKey {
        [Description("The basic name of the object. Note that material is not included in the name.")]
        [ConditionFilter(RuleConditionFilter.All)]
        Name = 1,

        [Description("The text inscribed on the item")]
        [ConditionFilter(RuleConditionFilter.Item)]
        Inscription = 7,

        [Description("The name of the player who inscribed the item")]
        [ConditionFilter(RuleConditionFilter.Item)]
        InscribedBy = 8,

        [Description("The name of the fellowship the character is in")]
        [ConditionFilter(RuleConditionFilter.Player)]
        FellowshipName = 10,

        [ConditionFilter(RuleConditionFilter.Trophy)]
        UsageInstructions = 14,

        [ConditionFilter(RuleConditionFilter.Trophy)]
        SimpleDescription = 15,

        [ConditionFilter(RuleConditionFilter.Trophy)]
        FullDescription = 16,

        [Description("The name of the monarch of the player")]
        [ConditionFilter(RuleConditionFilter.Player)]
        MonarchName = 21,

        [Description("The name of the player who is required to activate this item")]
        [ConditionFilter(RuleConditionFilter.Weapon | RuleConditionFilter.Armor)]
        OnlyActivatedBy = 25,

        [Description("The name of the patron of the player")]
        [ConditionFilter(RuleConditionFilter.Player)]
        Patron = 35,

        //[ConditionFilter(RuleConditionFilter.Item)]
        //PortalDestination = 38,

        [Description("The name of the player who last tinkered this item")]
        [ConditionFilter(RuleConditionFilter.Item)]
        LastTinkeredBy = 39,

        [Description("The name of the player who imbued this item")]
        [ConditionFilter(RuleConditionFilter.Item)]
        ImbuedBy = 40,

        [ConditionFilter(RuleConditionFilter.Player)]
        DateBorn = 43,

        [ConditionFilter(RuleConditionFilter.All)]
        SecondaryName = 184549376,
    }
}
