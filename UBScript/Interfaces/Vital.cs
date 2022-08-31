using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBScript.Interfaces;
using UBCommon.Enums;
using ACE.Entity.Enum.Properties;
using ACE.Entity.Enum;
using ACE.DatLoader;
using ACE.DatLoader.Entity;
using SkillFormula = UBScript.Interfaces.SkillFormula;
using UBScript.Lib;

namespace UBScript.Interfaces {
    public class Vital {
        private WeakReference _weenieRef;
        private WeakReference _characterStateRef;
        private ILogger _log;

        private Weenie _weenie => (Weenie)_weenieRef.Target;
        private CharacterState _characterState => (CharacterState)_characterStateRef.Target;

        /// <summary>
        /// The type of vital this represents
        /// </summary>
        public VitalID Type { get; set; }

        /// <summary>
        /// The amount of points this vital has been raised by
        /// </summary>
        public uint PointsRaised { get; set; }

        /// <summary>
        /// The initial level of this vital
        /// </summary>
        public uint InitLevel { get; set; }

        /// <summary>
        /// Total experience spent in this vital
        /// </summary>
        public uint Experience { get; set; }

        /// <summary>
        /// The formula to use when calculating this vital
        /// </summary>
        public virtual SkillFormula Formula { get; }

        /// <summary>
        /// The base value of this vital
        /// </summary>
        public virtual int Base {
            get {
                var _base = (int)(InitLevel + PointsRaised);
                // todo: health ratings from gear
                if (Type == VitalID.Health) {
                    _base += _weenie.Value(IntPropertyID.Enlightenment) * 2; // + player.GetGearMaxHealth();
                }
                /*
                if (Formula.UseFormula) {
                    var attrBonus = _weenie.Attributes[Formula.Attribute1].Base;
                    if (Formula.Attribute1 == AttributeID.Endurance) {
                        attrBonus += 1;
                    }
                    if (Formula.Attribute2 != 0) {
                        attrBonus += _weenie.Attributes[Formula.Attribute2].Base;
                    }

                    _base += (int)Math.Round(((float)attrBonus / Formula.Divisor));
                }
                */
                return _base;
            }
        }

        /// <summary>
        /// The max value for this vital. This includes enchantments/vitae
        /// </summary>
        public virtual int Max {
            get {
                // logic from ACE
                var max = (int)(InitLevel + PointsRaised);
                if (Type == VitalID.Health) {
                    if (_weenie.Value(IntPropertyID.Enlightenment) > 0)
                        max += _weenie.Value(IntPropertyID.Enlightenment) * 2;
                }

                if (Formula.UseFormula) {
                    var attrBonus = _weenie.Attributes[Formula.Attribute1].Current;
                    if (Formula.Attribute2 != 0) {
                        attrBonus += _weenie.Attributes[Formula.Attribute2].Current;
                    }

                    max += (int)Math.Floor(((float)attrBonus / Formula.Divisor) + 0.5f);
                }


                // todo: health ratings from gear GetGearMaxHealth()
                var multiplier = _characterState.GetEnchantmentsMultiplierModifier(Type);
                var fTotal = max * multiplier;

                if (_characterState.Vitae < 1.0f) {
                    fTotal *= _characterState.Vitae;
                }

                var additives = _characterState.GetEnchantmentsAdditiveModifier(Type);
                var iTotal = (int)Math.Round(fTotal + (float)additives);
                var minVital = max >= 5 ? 5 : 1;

                iTotal = Math.Max(minVital, iTotal);

                return iTotal;
            }
        }

        /// <summary>
        /// The current value of this vital
        /// </summary>
        public virtual int Current { get; set; }

        public Vital(VitalID vitalId, Weenie weenie, PortalDatDatabase portalDat, CharacterState characterState, ILogger logger) {
            Type = vitalId;
            _weenieRef = new WeakReference(weenie);
            _characterStateRef = new WeakReference(characterState);
            _log = logger;

            Attribute2ndBase attrBase = null;
            switch (vitalId) {
                case VitalID.Health:
                    attrBase = portalDat.SecondaryAttributeTable.MaxHealth;
                    break;
                case VitalID.Stamina:
                    attrBase = portalDat.SecondaryAttributeTable.MaxStamina;
                    break;
                case VitalID.Mana:
                    attrBase = portalDat.SecondaryAttributeTable.MaxMana;
                    break;
            }

            if (attrBase != null) {
                var formula = attrBase.Formula;
                Formula = new SkillFormula(formula.X > 0 ? true : false, formula.Z, (AttributeID)formula.Attr1, (AttributeID)formula.Attr2);
            }
            else {
                Formula = new SkillFormula(false, 1, 0, 0);
            }
        }
    }
}
