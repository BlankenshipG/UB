using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBScript.Interfaces;
using UBCommon.Enums;
using UBScript.Lib;
using ACE.DatLoader;
using ACE.Entity.Enum.Properties;
using ACE.DatLoader.Entity;

namespace UBScript.Interfaces {
    public class Skill {
        private WeakReference _weenieRef;
        private WeakReference _portalDatRef;
        private WeakReference _characterStateRef;
        private ScriptManager _manager;

        private Weenie _weenie => (Weenie)_weenieRef.Target;
        private CharacterState _characterState => (CharacterState)_characterStateRef.Target;
        private PortalDatDatabase _portalDat => (PortalDatDatabase)_portalDatRef.Target;

        /// <summary>
        /// The skill type this is
        /// </summary>
        public virtual SkillID Type { get; set; }

        /// <summary>
        /// How many points this skill has been raised.
        /// </summary>
        public virtual uint PointsRaised { get; set; }

        public virtual uint AdjustXP { get; set; }

        /// <summary>
        /// Total experience already spent on this skill
        /// </summary>
        public virtual uint Experience { get; set; }

        /// <summary>
        /// The level this skill intialized at.
        /// </summary>
        public virtual uint InitLevel { get; set; }

        public virtual uint ResistanceOfLastCheck { get; set; }

        public virtual float LastUsedTime { get; set; }

        private SkillTrainingType _training = SkillTrainingType.Unusable;
        /// <summary>
        /// The training type of this skill.
        /// </summary>
        public virtual SkillTrainingType Training {
            get => _training;
            set {
                if (_portalDat.SkillTable.SkillBaseHash.TryGetValue((uint)Type, out SkillBase skillBase)) {
                    if ((uint)value >= skillBase.MinLevel) {
                        _training = value;
                    }
                    else {
                        _training = SkillTrainingType.Unusable;
                    }
                }
                else {
                    _training = SkillTrainingType.Unusable;
                }
            }
        }

        /// <summary>
        /// The formula for calculating this skill total
        /// </summary>
        public virtual SkillFormula Formula { get; }

        /// <summary>
        /// The base skill value. (no buffs, includes formula bonus ie missile weapons gets base coordination/2)
        /// </summary>
        public virtual int Base {
            get {
                // logic from ACE
                var _base = (int)(InitLevel + PointsRaised);

                if (Training > SkillTrainingType.Unusable && Formula.UseFormula) {
                    var attrBonus = _weenie.Attributes[Formula.Attribute1].Base;
                    if (Formula.Attribute2 != 0) {
                        attrBonus += _weenie.Attributes[Formula.Attribute2].Base;
                    }

                    _base += (int)Math.Round(((float)attrBonus / Formula.Divisor));
                }

                _base += _weenie.Value(IntPropertyID.LumAugAllSkills);

                if (MeleeSkills.Contains(Type))
                    _base += _weenie.Value(IntPropertyID.AugmentationSkilledMelee) * 10;
                else if (MissileSkills.Contains(Type))
                    _base += _weenie.Value(IntPropertyID.AugmentationSkilledMissile) * 10;
                else if (MagicSkills.Contains(Type))
                    _base += _weenie.Value(IntPropertyID.AugmentationSkilledMagic) * 10;

                if (Training >= SkillTrainingType.Trained)
                    _base += _weenie.Value(IntPropertyID.Enlightenment);
                return _base;
            }
        }

        /// <summary>
        /// Effective skill. Includes buffs/debuffs/vitae/augmentations.
        /// </summary>
        public virtual int Current {
            get {
                // logic from ACE
                var effectiveBase = (int)(InitLevel + PointsRaised);
                if (Training > SkillTrainingType.Unusable && Formula.UseFormula) {
                    var attrBonus = _weenie.Attributes[Formula.Attribute1].Current;
                    if (Formula.Attribute2 != 0) {
                        attrBonus += _weenie.Attributes[Formula.Attribute2].Current;
                    }

                    effectiveBase += (int)Math.Round(((float)attrBonus / Formula.Divisor));
                }

                effectiveBase += _weenie.Value(IntPropertyID.LumAugAllSkills);

                if (MeleeSkills.Contains(Type))
                    effectiveBase += _weenie.Value(IntPropertyID.AugmentationSkilledMelee) * 10;
                else if (MissileSkills.Contains(Type))
                    effectiveBase += _weenie.Value(IntPropertyID.AugmentationSkilledMissile) * 10;
                else if (MagicSkills.Contains(Type))
                    effectiveBase += _weenie.Value(IntPropertyID.AugmentationSkilledMagic) * 10;

                var multiplier = _characterState.GetEnchantmentsMultiplierModifier(Type);
                var fTotal = effectiveBase * multiplier;

                if (_characterState.Vitae < 1.0f) {
                    fTotal *= _characterState.Vitae;
                }

                fTotal += _weenie.Value(IntPropertyID.AugmentationJackOfAllTrades) * 5;

                if (Training == SkillTrainingType.Specialized)
                    fTotal += _weenie.Value(IntPropertyID.LumAugSkilledSpec) * 2;

                var additives = _characterState.GetEnchantmentsAdditiveModifier(Type);
                return (int)Math.Max(Math.Round(fTotal + additives), 0);
            }
        }

        public Skill(SkillID skillId, Weenie weenie, PortalDatDatabase portalDat, CharacterState characterState) {
            Type = skillId;
            _weenieRef = new WeakReference(weenie);
            _characterStateRef = new WeakReference(characterState);
            _portalDatRef = new WeakReference(portalDat);

            if (portalDat.SkillTable.SkillBaseHash.TryGetValue((uint)skillId, out SkillBase skillBase)) {
                var formula = skillBase.Formula;
                Formula = new SkillFormula(formula.X > 0 ? true : false, formula.Z, (AttributeID)formula.Attr1, (AttributeID)formula.Attr2);
            }
            else {
                Formula = new SkillFormula(false, 1, 0, 0);
            }
        }

        public static List<SkillID> MeleeSkills = new List<SkillID>()
        {
            SkillID.LightWeapons,
            SkillID.HeavyWeapons,
            SkillID.FinesseWeapons,
            SkillID.DualWield,
            SkillID.TwoHandedCombat,

            // legacy
            SkillID.Axe,
            SkillID.Dagger,
            SkillID.Mace,
            SkillID.Spear,
            SkillID.Staff,
            SkillID.Sword,
            SkillID.UnarmedCombat
        };

        public static List<SkillID> MissileSkills = new List<SkillID>()
        {
            SkillID.MissleWeapons,

            // legacy
            SkillID.Bow,
            SkillID.Crossbow,
            SkillID.Sling,
            SkillID.ThrownWeapons
        };

        public static List<SkillID> MagicSkills = new List<SkillID>()
        {
            SkillID.CreatureEnchantment,
            SkillID.ItemEnchantment,
            SkillID.LifeMagic,
            SkillID.VoidMagic,
            SkillID.WarMagic
        };

        public static List<SkillID> AlwaysTrained = new List<SkillID>()
        {
            SkillID.ArcaneLore,
            SkillID.Jump,
            SkillID.Loyalty,
            SkillID.MagicDefense,
            SkillID.Run,
            SkillID.Salvaging
        };

        public static List<SkillID> AugSpecSkills = new List<SkillID>()
        {
            SkillID.ArmorTinkering,
            SkillID.ItemTinkering,
            SkillID.MagicItemTinkering,
            SkillID.WeaponTinkering,
            SkillID.Salvaging
        };
    }
}
