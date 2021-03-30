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
        [RequiresServerData]
        Inscription = 7,

        [Description("The name of the player who inscribed the item")]
        [ConditionFilter(RuleConditionFilter.Item)]
        [RequiresServerData]
        InscribedBy = 8,

        [Description("The name of the fellowship the character is in")]
        [ConditionFilter(RuleConditionFilter.Players)]
        [RequiresServerData]
        FellowshipName = 10,

        [ConditionFilter(RuleConditionFilter.Trophy)]
        [RequiresServerData]
        UsageInstructions = 14,

        [ConditionFilter(RuleConditionFilter.Trophy)]
        [RequiresServerData]
        SimpleDescription = 15,

        [ConditionFilter(RuleConditionFilter.Trophy)]
        [RequiresServerData]
        FullDescription = 16,

        [Description("The name of the monarch of the player")]
        [ConditionFilter(RuleConditionFilter.Players)]
        [RequiresServerData]
        MonarchName = 21,

        [Description("The name of the player who is required to activate this item")]
        [ConditionFilter(RuleConditionFilter.Equippable)]
        [RequiresServerData]
        OnlyActivatedBy = 25,

        [Description("The name of the patron of the player")]
        [ConditionFilter(RuleConditionFilter.Players)]
        [RequiresServerData]
        Patron = 35,

        //[ConditionFilter(RuleConditionFilter.Item)]
        //PortalDestination = 38,

        [Description("The name of the player who last tinkered this item")]
        [ConditionFilter(RuleConditionFilter.Tinkerable)]
        [RequiresServerData]
        LastTinkeredBy = 39,

        [Description("The name of the player who imbued this item")]
        [ConditionFilter(RuleConditionFilter.Tinkerable)]
        [RequiresServerData]
        ImbuedBy = 40,

        [ConditionFilter(RuleConditionFilter.Players)]
        [RequiresServerData]
        DateBorn = 43,

        [ConditionFilter(RuleConditionFilter.All)]
        SecondaryName = 184549376,
    }
}
