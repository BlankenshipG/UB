using System;
using System.Collections.Generic;
using UBCommon.Enums;
using UBScript.Enums;
using UBScript.EventArgs;
using UBScript.Lib;

namespace UBScript.Interfaces {
    public class CharacterInterface : IDisposable {
        private GameState _gameState;
        private ILogger _log;

        /// <summary>
        /// Raised when total / unassigned experience has changed
        /// </summary>
        public event EventHandler<ExperienceChangedEventArgs> OnExperienceChanged;

        /// <summary>
        /// Raised when one of your character vitals changes
        /// </summary>
        public event EventHandler<VitalsChangedEventArgs> OnVitalsChanged;

        /// <summary>
        /// Raised when your character enchantments change
        /// </summary>
        public event EventHandler<EnchantmentsChangedEventArgs> OnEnchantmentsChanged;

        /// <summary>
        /// Raised when your fellowship changes. (created, quit, dismissed, new recruit, disbanded
        /// </summary>
        public event EventHandler<FellowshipChangedEventArgs> OnFellowshipChanged;

        /// <summary>
        /// Raised when your character enters/exits portal mode
        /// </summary>
        public event EventHandler<PortalModeChangedEventArgs> OnPortalModeChanged;

        /// <summary>
        /// Raised when your character dies
        /// </summary>
        public event EventHandler<DeathEventArgs> OnDeath;

        /// <summary>
        /// Raised when your KnownSpells change
        /// </summary>
        public event EventHandler<KnownSpellsChangedEventArgs> OnKnownSpellsChanged;

        /// <summary>
        /// Raised when your character casts a spell
        /// </summary>
        public event EventHandler<SpellCastEventArgs> OnSpellCast;

        /// <summary>
        /// Id of the currently logged in character
        /// </summary>
        public virtual uint Id { get; }

        /// <summary>
        /// Name of the currently logged in character
        /// </summary>
        public virtual string Name => _gameState.WorldState.CharacterWeenie.Value(StringPropertyID.Name);

        /// <summary>
        /// Total XP on the current character (includes assigned + unassigned). This is essentially the same as calling `characterWeenie.Value(Int64PropertyID.TotalExperience)`
        /// </summary>
        public virtual long TotalXP => _gameState.WorldState.CharacterWeenie.Value(Int64PropertyID.TotalExperience);

        /// <summary>
        /// Total unassigned XP on this character. This is essentially the same as calling `characterWeenie.Value(Int64PropertyID.AvailableExperience)`
        /// </summary>
        public virtual long UnassignedXP => _gameState.WorldState.CharacterWeenie.Value(Int64PropertyID.AvailableExperience);

        /// <summary>
        /// Amount of Vitae on this character (1 = 1%)
        /// </summary>
        public virtual int Vitae => throw new NotImplementedException();

        /// <summary>
        /// The number of available skill points this character has to spend
        /// </summary>
        public virtual int SkillPoints => throw new NotImplementedException();

        /// <summary>
        /// A list of spell ids known by this character
        /// </summary>
        public virtual IEnumerable<uint> KnownSpells => _gameState.CharacterState.SpellBook.KnownSpellsIds;

        /// <summary>
        /// The allegiance rank of this character. This is essentially the same as calling `characterWeenie.Value(IntPropertyID.AllegianceRank)`
        /// </summary>
        public virtual int Rank => _gameState.WorldState.CharacterWeenie.Value(IntPropertyID.AllegianceRank);

        /// <summary>
        /// The allegiance rank of this character's monarch. This is essentially the same as calling `characterWeenie.Value(IntPropertyID.MonarchsRank)`
        /// </summary>
        public virtual int MonarchRank => _gameState.WorldState.CharacterWeenie.Value(IntPropertyID.MonarchsRank);

        /// <summary>
        /// Character options 1
        /// </summary>
        public virtual CharacterOptions1 CharacterOptions1 {
            get => _gameState.CharacterState.CharacterOptions1;
        }

        /// <summary>
        /// The level of this character. This is essentially the same as calling `characterWeenie.Value(IntPropertyID.Level)`
        /// </summary>
        public virtual int Level => _gameState.WorldState.CharacterWeenie.Value(IntPropertyID.Level);

        public virtual SpellBook SpellBook => _gameState.CharacterState.SpellBook;

        public virtual IDictionary<SkillID, Skill> Skills => _gameState.WorldState.CharacterWeenie.Skills;

        public CharacterInterface(uint characterId, GameState gameState, ILogger logger) {
            _gameState = gameState;
            _log = logger;
            Id = characterId;
        }

        public virtual void Dispose() {
            
        }
    }
}