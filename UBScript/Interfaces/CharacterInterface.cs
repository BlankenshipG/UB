using System;
using System.Collections.Generic;
using UBCommon.Enums;
using UBScript.Enums;
using UBScript.EventArgs;

namespace UBScript.Interfaces {
    public class CharacterInterface : IDisposable {
        /// <summary>
        /// Raised when total / unassigned experience has changed
        /// </summary>
        public virtual event EventHandler<ExperienceChangedEventArgs> OnExperienceChanged;

        /// <summary>
        /// Raised when one of your character vitals changes
        /// </summary>
        public virtual event EventHandler<VitalsChangedEventArgs> OnVitalsChanged;

        /// <summary>
        /// Raised when your character enchantments change
        /// </summary>
        public virtual event EventHandler<EnchantmentsChangedEventArgs> OnEnchantmentsChanged;

        /// <summary>
        /// Raised when your fellowship changes. (created, quit, dismissed, new recruit, disbanded
        /// </summary>
        public virtual event EventHandler<FellowshipChangedEventArgs> OnFellowshipChanged;

        /// <summary>
        /// Raised when your character enters/exits portal mode
        /// </summary>
        public virtual event EventHandler<PortalModeChangedEventArgs> OnPortalModeChanged;

        /// <summary>
        /// Raised when your character dies
        /// </summary>
        public virtual event EventHandler<DeathEventArgs> OnDeath;

        /// <summary>
        /// Raised when your KnownSpells change
        /// </summary>
        public virtual event EventHandler<KnownSpellsChangedEventArgs> OnKnownSpellsChanged;

        /// <summary>
        /// Raised when your character casts a spell
        /// </summary>
        public virtual event EventHandler<SpellCastEventArgs> OnSpellCast;

        /// <summary>
        /// Id of the currently logged in character
        /// </summary>
        public virtual uint Id { get; protected set; }

        /// <summary>
        /// Name of the currently logged in character
        /// </summary>
        public virtual string Name { get; protected set; }

        /// <summary>
        /// Total XP on the current character (includes assigned + unassigned)
        /// </summary>
        public virtual long TotalXP { get; protected set; }

        /// <summary>
        /// Total unassigned XP on this character
        /// </summary>
        public virtual long UnassignedXP { get; protected set; }

        /// <summary>
        /// Amount of Vitae on this character (1 = 1%)
        /// </summary>
        public virtual int Vitae { get; protected set; }

        /// <summary>
        /// The number of allegiance followers this character has
        /// </summary>
        public virtual int Followers { get; protected set; }

        /// <summary>
        /// The number of total followers in the monarchy of this character
        /// </summary>
        public virtual int MonarchFollowers { get; protected set; }

        /// <summary>
        /// The number of available skill points this character has to spend
        /// </summary>
        public virtual int SkillPoints { get; protected set; }

        /// <summary>
        /// The amount of XP this character needs to level up
        /// </summary>
        public virtual long XPToNextLevel { get; protected set; }

        /// <summary>
        /// A list of spell ids known by this character
        /// </summary>
        public virtual IEnumerable<int> KnownSpells { get; protected set; }

        /// <summary>
        /// The allegiance rank of this character
        /// </summary>
        public virtual int Rank { get; protected set; }

        /// <summary>
        /// The race of this character
        /// </summary>
        public virtual string Race { get; protected set; }

        /// <summary>
        /// The age of this character, (in seconds?)
        /// </summary>
        public virtual int Age { get; protected set; }

        /// <summary>
        /// The date this character was created
        /// </summary>
        public virtual DateTime Birth { get; protected set; }

        /// <summary>
        /// The amount of burden units on this character.
        /// See: https://asheron.fandom.com/wiki/Burden
        /// </summary>
        public virtual int BurdenUnits { get; protected set; }

        /// <summary>
        /// Character burden percentage. 1.00 == 100%
        /// </summary>
        public virtual float BurdenPercent { get; protected set; }

        /// <summary>
        /// Character options 1
        /// </summary>
        public virtual CharacterOptions1 CharacterOptions1 { get; set; }

        /// <summary>
        /// Character option 2
        /// </summary>
        public virtual CharacterOptions2 CharacterOptions2 { get; protected set; }

        /// <summary>
        /// The class template used when creating this character
        /// </summary>
        public virtual string ClassTemplate { get; protected set; }

        /// <summary>
        /// The number of times this character has died
        /// </summary>
        public virtual int Deaths { get; protected set; }

        /// <summary>
        /// The gender of this character
        /// </summary>
        public virtual string Gender { get; protected set; }

        /// <summary>
        /// The level of this character
        /// </summary>
        public virtual int Level { get; protected set; }

        public CharacterInterface(uint characterId) {
            Id = characterId;
        }

        public virtual void Dispose() {
            
        }
    }
}