using ACE.DatLoader;
using ACE.DatLoader.Entity;
using System;
using System.Collections.Generic;
using UBCommon.Enums;

namespace UBScript.Lib {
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

        public SpellFlags Flags { get; private set; }

        /// <summary>
        /// Mana cost
        /// </summary>
        public uint BaseMana { get; private set; }

        public float BaseRangeConstant { get; private set; }

        public float BaseRangeMod { get; private set; }

        public uint Power { get; private set; }

        public float SpellEconomyMod { get; private set; }

        /// <summary>
        /// What formula version to use when calculating spell components
        /// </summary>
        public uint FormulaVersion { get; private set; }

        public float ComponentLoss { get; private set; }

        public SpellType MetaSpellType { get; private set; }

        public uint MetaSpellId { get; private set; }

        /// <summary>
        /// Duration in seconds?
        /// </summary>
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
        /// A list of component ids for the spell formula. This is the formula to use if you have the proper foci.
        /// </summary>
        public List<uint> FociFormula { get; private set; }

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

        internal static Spell FromSpellBase(SpellBase spellBase) {
            if (spellBase == null)
                return null;

            var spell = new Spell();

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
    }
}