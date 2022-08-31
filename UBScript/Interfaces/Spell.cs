using ACE.DatLoader;
using ACE.DatLoader.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UBCommon.Enums;
using UBCommon.Lib;
using UBScript.Lib;

namespace UBScript.Interfaces {
    public class Spell {
        /// <summary>
        /// Spell name
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Spell description
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// The school of magic this spell belongs to
        /// </summary>
        public MagicSchool School { get; private set; }

        /// <summary>
        /// Icon id
        /// </summary>
        public uint Icon { get; private set; }

        /// <summary>
        /// Spell category
        /// </summary>
        public SpellCategory Category { get; private set; }

        /// <summary>
        /// Spell flags
        /// </summary>
        public SpellFlags Flags { get; private set; }

        /// <summary>
        /// Mana cost
        /// </summary>
        public uint BaseMana { get; private set; }

        public float BaseRangeConstant { get; private set; }

        public float BaseRangeMod { get; private set; }

        /// <summary>
        /// Spell power / difficulty
        /// </summary>
        public uint Power { get; private set; }

        public float SpellEconomyMod { get; private set; }

        /// <summary>
        /// What formula version to use when calculating spell components
        /// </summary>
        public uint FormulaVersion { get; private set; }

        public float ComponentLoss { get; private set; }

        public SpellType MetaSpellType { get; private set; }

        public uint MetaSpellId { get; private set; }

        public double Duration { get; private set; }

        public float DegradeModifier { get; private set; }

        public float DegradeLimit { get; private set; }

        /// <summary>
        /// Portal duration for spells of type SpellType.PortalSummon
        /// </summary>
        public double PortalLifetime { get; private set; }

        /// <summary>
        /// A list of component ids for the spell formula. This is the old non-Foci formula.
        /// </summary>
        public List<uint> Formula { get; private set; }

        /// <summary>
        /// The scripting effect to play on the caster
        /// </summary>
        public PlayScript CasterEffect { get; private set; }

        /// <summary>
        /// The scripting effect to play on the target
        /// </summary>
        public PlayScript TargetEffect { get; private set; }

        /// <summary>
        /// The scripting effect to play on the caster when the spell fizzles
        /// </summary>
        public PlayScript FizzleEffect { get; private set; }

        public double RecoveryInterval { get; private set; }

        public float RecoveryAmount { get; private set; }

        public uint DisplayOrder { get; private set; }

        public uint NonComponentTargetType { get; private set; }

        public uint ManaMod { get; private set; }

        /// <summary>
        /// Uses the client spell level formula, which is used for things like spell filtering
        /// a 'rough heuristic' based on the first component of the spell, which is expected to be a scarab
        /// </summary>
        public uint Level {
            get {
                if (Components == null || Components.Count() == 0)
                    return 0;

                var firstComp = Components.First();
                if (firstComp.Category != 0)
                    return 0;

                return ScarabLevel[(Scarab)firstComp.Id];
            }
        }

        /// <summary>
        /// Spell Id
        /// </summary>
        public uint Id { get; }

        private readonly GameState _gameState;
        private readonly PortalDatDatabase _portalDat;

        internal static Spell FromSpellBase(uint spellId, SpellBase spellBase, ScriptManager manager) {
            if (spellBase == null)
                return null;

            var spell = manager.Resolve<Spell>(new Dictionary<object, object>() {
                { "id", spellId }
            });

            spell.BaseMana = spellBase.BaseMana;
            spell.BaseRangeConstant = spellBase.BaseRangeConstant;
            spell.BaseRangeMod = spellBase.BaseRangeMod;
            spell.Flags = (SpellFlags)spellBase.Bitfield;
            spell.CasterEffect = (PlayScript)spellBase.CasterEffect;
            spell.Category = (SpellCategory)spellBase.Category;
            spell.ComponentLoss = spellBase.ComponentLoss;
            spell.DegradeLimit = spellBase.DegradeLimit;
            spell.DegradeModifier = spellBase.DegradeModifier;
            spell.Description = spell.Description;
            spell.DisplayOrder = spellBase.DisplayOrder;
            spell.Duration = spellBase.Duration;
            spell.FizzleEffect = (PlayScript)spellBase.FizzleEffect;
            spell.FormulaVersion = spellBase.FormulaVersion;
            spell.Formula = spellBase.Formula;
            spell.Icon = spellBase.Icon;
            spell.ManaMod = spellBase.ManaMod;
            spell.MetaSpellId = spellBase.MetaSpellId;
            spell.Name = spellBase.Name;
            spell.NonComponentTargetType = spellBase.NonComponentTargetType;
            spell.PortalLifetime = spellBase.PortalLifetime;
            spell.Power = spellBase.Power;
            spell.RecoveryAmount = spellBase.RecoveryAmount;
            spell.RecoveryInterval = spellBase.RecoveryInterval;
            spell.School = (MagicSchool)spellBase.School;
            spell.SpellEconomyMod = spellBase.SpellEconomyMod;
            spell.TargetEffect = (PlayScript)spellBase.TargetEffect;

            return spell;
        }

        public Spell(uint id, GameState gameState, PortalDatDatabase portalDat) {
            Id = id;
            _gameState = gameState;
            _portalDat = portalDat;
        }

        /// <summary>
        /// Check if this spell is known to the current player
        /// </summary>
        /// <returns>true if current character knows this spell</returns>
        public bool IsKnown() {
            var isKnown = _gameState.CharacterState?.SpellBook?.IsKnown(Id);
            return !isKnown.HasValue ? false : isKnown.Value;
        }

        private List<SpellComponent> _oldschoolComponents = null;
        private List<SpellComponent> _fociComponents = null;

        /// <summary>
        /// List of old school (non-foci) spell components this spell requires
        /// </summary>
        public IEnumerable<SpellComponent> OldSchoolComponents {
            get {
                if (_oldschoolComponents == null) {
                    _oldschoolComponents = Formula.Select(cId => SpellComponent.FromSpellComponentBase(cId, _portalDat.SpellComponentsTable.SpellComponents[cId], _portalDat)).ToList();
                }
                return _oldschoolComponents;
            }
        }

        public enum Scarab {
            Lead = 1,
            Iron = 2,
            Copper = 3,
            Silver = 4,
            Gold = 5,
            Pyreal = 6,
            Diamond = 110,
            Platinum = 112,
            Dark = 192,
            Mana = 193
        }

        /// <summary>
        /// A mapping of scarabs => their spell levels
        /// If the first component in a spell is a scarab,
        /// the client uses this to determine the spell level,
        /// for things like the spellbook filters.
        /// </summary>
        public static Dictionary<Scarab, uint> ScarabLevel = new Dictionary<Scarab, uint>()
        {
            { Scarab.Lead,     1 },
            { Scarab.Iron,     2 },
            { Scarab.Copper,   3 },
            { Scarab.Silver,   4 },
            { Scarab.Gold,     5 },
            { Scarab.Pyreal,   6 },
            { Scarab.Diamond,  6 },
            { Scarab.Platinum, 7 },
            { Scarab.Dark,     7 },
            { Scarab.Mana,     8 }
        };

        /// <summary>
        /// A mapping of scarabs => their power levels
        /// </summary>
        public static Dictionary<Scarab, uint> ScarabPower = new Dictionary<Scarab, uint>()
        {
            { Scarab.Lead,     1 },
            { Scarab.Iron,     2 },
            { Scarab.Copper,   3 },
            { Scarab.Silver,   4 },
            { Scarab.Gold,     5 },
            { Scarab.Pyreal,   6 },
            { Scarab.Diamond,  7 },
            { Scarab.Platinum, 8 },
            { Scarab.Dark,     9 },
            { Scarab.Mana,    10 }
        };

        /// <summary>
        /// List of spell components this spell requires assuming the current character has the required
        /// foci / infused magic augmentation.
        /// </summary>
        public IEnumerable<SpellComponent> FociComponents {
            get {
                if (_fociComponents == null) {
                    _fociComponents = OldSchoolComponents.Where(c => c.Id == 111 /* chorizite */ || c.Category == 0 /* scarab */).ToList();
                    var numTapers = 0;
                    var scarabs = _fociComponents.Where(c => Enum.IsDefined(typeof(Scarab), (int)c.Id));
                    if (scarabs.Count() > 0) {
                        switch (ScarabPower[(Scarab)scarabs.First().Id]) {
                            case 1:
                                numTapers = 1;
                                break;
                            case 2:
                                numTapers = 2;
                                break;
                            case 3:
                            case 4:
                            case 7:
                                numTapers = 3;
                                break;
                            case 5:
                            case 6:
                            case 8:
                            case 9:
                            case 10:
                                numTapers = 4;
                                break;
                        }
                    }

                    var prismaticTaper = SpellComponent.FromSpellComponentBase(188, _portalDat.SpellComponentsTable.SpellComponents[188], _portalDat);

                    for (var i = 0; i < numTapers; i++)
                        _fociComponents.Add(prismaticTaper);
                }
                return _fociComponents;
            }
        }

        /// <summary>
        /// List of SpellComponents this spell requires. This looks at your character's inventory and chooses between
        /// foci / oldschool formulas depending on if you have the required foci / infused magic augmentation.
        /// </summary>
        public IEnumerable<SpellComponent> Components {
            get {
                return HasFociOrInfusedAugmentation() ? FociComponents : OldSchoolComponents;
            }
        }

        /// <summary>
        /// Check if the current character has the needed foci or infused magic augmentation
        /// </summary>
        /// <returns>true if character has required foci / infused magic augmentation</returns>
        public bool HasFociOrInfusedAugmentation() {
            uint fociWcid = 0;
            bool hasInfusedAugmentation = false;
            switch (School) {
                case MagicSchool.WarMagic:
                    fociWcid = 15271;
                    hasInfusedAugmentation = _gameState.CharacterState.Weenie.Value(IntPropertyID.AugmentationInfusedWarMagic) > 0;
                    break;
                case MagicSchool.LifeMagic:
                    fociWcid = 15270;
                    hasInfusedAugmentation = _gameState.CharacterState.Weenie.Value(IntPropertyID.AugmentationInfusedLifeMagic) > 0;
                    break;
                case MagicSchool.CreatureEnchantment:
                    fociWcid = 15270;
                    hasInfusedAugmentation = _gameState.CharacterState.Weenie.Value(IntPropertyID.AugmentationInfusedCreatureMagic) > 0;
                    break;
                case MagicSchool.ItemEnchantment:
                    fociWcid = 15269;
                    hasInfusedAugmentation = _gameState.CharacterState.Weenie.Value(IntPropertyID.AugmentationInfusedItemMagic) > 0;
                    break;
                case MagicSchool.VoidMagic:
                    fociWcid = 43173;
                    hasInfusedAugmentation = _gameState.CharacterState.Weenie.Value(IntPropertyID.AugmentationInfusedVoidMagic) > 0;
                    break;
                default:
                    fociWcid = 0;
                    break;
            }

            if (hasInfusedAugmentation)
                return true;

            return _gameState.CharacterState.Weenie.Containers.Any(w => w.ContainerProperties == ContainerProperties.Foci && w.ClassId == fociWcid);
        }

        /// <summary>
        /// Check if the current character has the required spell components to cast this spell. It
        /// automatically chooses between OldSchoolComponents and FociComponents depending on if the
        /// current character has the required foci / infused magic augmentation.
        /// </summary>
        /// <param name="missingComponents">A list of missing SpellComponents</param>
        /// <returns></returns>
        public bool HasComponents(out IEnumerable<SpellComponent> missingComponents) {
            // todo: optimize this...
            var missingComponentsList = new List<SpellComponent>();
            var allCharacterComponents = _gameState.CharacterState.Weenie.AllItems.Where(w => w.ObjectType == ObjectType.SpellComponents);

            Dictionary<SpellComponent, uint> requiredComponents = new Dictionary<SpellComponent, uint>();
            foreach (var component in Components) {
                if (requiredComponents.ContainsKey(component)) {
                    requiredComponents[component] = requiredComponents[component] + 1;
                }
                else {
                    requiredComponents.Add(component, 1);
                }
            }

            foreach (var kv in requiredComponents) {
                var compCount = allCharacterComponents.Where(c => c.ClassId == kv.Key.ClassId).Sum(c => c.Value(IntPropertyID.StackSize));
                if (compCount < kv.Value) {
                    for (var i = compCount; i < kv.Value; i++)
                        missingComponentsList.Add(kv.Key);
                }
            }

            missingComponents = missingComponentsList;

            return missingComponentsList.Count == 0;
        }
    }
}