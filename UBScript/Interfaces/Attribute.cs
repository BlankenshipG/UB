using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBCommon.Enums;
using ACE.DatLoader;
using UBScript.Lib;

namespace UBScript.Interfaces {
    public class Attribute {
        private WeakReference _weenieRef;
        private WeakReference _characterStateRef;
        private WeakReference _portalDatRef;
        private ScriptManager _manager;

        private Weenie _weenie => (Weenie)_weenieRef.Target;
        private CharacterState _characterState => (CharacterState)_characterStateRef.Target;

        /// <summary>
        /// Attribute type
        /// </summary>
        public virtual AttributeID Type { get; }

        /// <summary>
        /// The amount of times this attribute has been raised
        /// </summary>
        public virtual uint PointsRaised { get; internal set; }

        /// <summary>
        /// starting point for advancement of the attribute (eg bonus points)
        /// </summary>
        public virtual uint InitLevel { get; internal set; }

        /// <summary>
        /// Total XP spent on this attribute
        /// </summary>
        public virtual uint XP { get; internal set; }

        public virtual int Base => (int)(InitLevel + PointsRaised);

        public virtual int Current {
            get {
                var multiplier = _characterState.GetEnchantmentsMultiplierModifier(Type);
                var additives = _characterState.GetEnchantmentsAdditiveModifier(Type);

                var effective = (int)Math.Round(Base * multiplier + additives);
                return Math.Max(effective, Base >= 10 ? 10 : 1);
            }
        }

        public Attribute(AttributeID attributeId, Weenie weenie, PortalDatDatabase portalDat, CharacterState characterState) {
            Type = attributeId;
            _weenieRef = new WeakReference(weenie);
            _characterStateRef = new WeakReference(characterState);
        }
    }
}
