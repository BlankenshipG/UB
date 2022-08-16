using System;
using System.Collections.Generic;
using UBCommon.Enums;
using UBScript.Enums;
using UBScript.EventArgs;

namespace UBScript.Interfaces {
    public interface ICharacterInterface : IDisposable {
        /// <summary>
        /// Raised when total / unassigned experience has changed
        /// </summary>
        event EventHandler<ExperienceChangedEventArgs> OnExperienceChanged;

        /// <summary>
        /// Raised when one of your character vitals changes
        /// </summary>
        event EventHandler<VitalsChangedEventArgs> OnVitalsChanged;

        /// <summary>
        /// Raised when your character enchantments change
        /// </summary>
        event EventHandler<EnchantmentsChangedEventArgs> OnEnchantmentsChanged;

        /// <summary>
        /// Raised when your fellowship changes. (created, quit, dismissed, new recruit, disbanded
        /// </summary>
        event EventHandler<FellowshipChangedEventArgs> OnFellowshipChanged;

        /// <summary>
        /// Raised when your character enters/exits portal mode
        /// </summary>
        event EventHandler<PortalModeChangedEventArgs> OnPortalModeChanged;

        /// <summary>
        /// Raised when your character dies
        /// </summary>
        event EventHandler<DeathEventArgs> OnDeath;

        /// <summary>
        /// Raised when your KnownSpells change
        /// </summary>
        event EventHandler<KnownSpellsChangedEventArgs> OnKnownSpellsChanged;

        /// <summary>
        /// Raised when your character casts a spell
        /// </summary>
        event EventHandler<SpellCastEventArgs> OnSpellCast;

        /// <summary>
        /// Id of the currently logged in character
        /// </summary>
        uint Id { get; }

        /// <summary>
        /// Name of the currently logged in character
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Total XP on the current character (includes assigned + unassigned)
        /// </summary>
        long TotalXP { get; }

        /// <summary>
        /// Total unassigned XP on this character
        /// </summary>
        long UnassignedXP { get; }

        /// <summary>
        /// Amount of Vitae on this character (1 = 1%)
        /// </summary>
        int Vitae { get; }

        /// <summary>
        /// The number of allegiance followers this character has
        /// </summary>
        int Followers { get; }

        /// <summary>
        /// The number of total followers in the monarchy of this character
        /// </summary>
        int MonarchFollowers { get; }

        /// <summary>
        /// The number of available skill points this character has to spend
        /// </summary>
        int SkillPoints { get; }

        /// <summary>
        /// The amount of XP this character needs to level up
        /// </summary>
        long XPToNextLevel { get; }

        /// <summary>
        /// A list of spell ids known by this character
        /// </summary>
        IEnumerable<int> KnownSpells { get; }

        /// <summary>
        /// The allegiance rank of this character
        /// </summary>
        int Rank { get; }

        /// <summary>
        /// The race of this character
        /// </summary>
        string Race { get; }

        /// <summary>
        /// The age of this character, (in seconds?)
        /// </summary>
        int Age { get; }

        /// <summary>
        /// The date this character was created
        /// </summary>
        DateTime Birth { get; }

        /// <summary>
        /// The amount of burden units on this character.
        /// See: https://asheron.fandom.com/wiki/Burden
        /// </summary>
        int BurdenUnits { get; }

        /// <summary>
        /// Character burden percentage. 1.00 == 100%
        /// </summary>
        float BurdenPercent { get; }

        /// <summary>
        /// Character options 1
        /// </summary>
        CharacterOptions1 CharacterOptions1 { get; set; }

        /// <summary>
        /// Character option 2
        /// </summary>
        CharacterOptions2 CharacterOptions2 { get; }

        /// <summary>
        /// The class template used when creating this character
        /// </summary>
        string ClassTemplate { get; }

        /// <summary>
        /// The number of times this character has died
        /// </summary>
        int Deaths { get; }

        /// <summary>
        /// The gender of this character
        /// </summary>
        string Gender { get; }

        /// <summary>
        /// The level of this character
        /// </summary>
        int Level { get; }
    }
}