using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBCommon.Enums;
using ACE.DatLoader;
using UBScript.Lib;

namespace UBScript.Interfaces {
    /// <summary>
    /// Represents a specific Attribute on a creature
    /// </summary>
    public class Attribute {
        private WeakReference _weenieRef;
        private WeakReference _characterStateRef;
        private WeakReference _managerRef;

        private Weenie _weenie => (Weenie)_weenieRef.Target;
        private ScriptManager _manager => (ScriptManager)_managerRef.Target;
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
        public virtual uint Experience { get; internal set; }

        /// <summary>
        /// Base (unbuffed) attribute level
        /// </summary>
        public virtual int Base => (int)(InitLevel + PointsRaised);

        /// <summary>
        /// Current attribute level. Includes buffs/debuffs/vitae
        /// </summary>
        public virtual int Current {
            get {
                var multiplier = _characterState.GetEnchantmentsMultiplierModifier(Type);
                var additives = _characterState.GetEnchantmentsAdditiveModifier(Type);

                var effective = (int)Math.Round(Base * multiplier + additives);
                return Math.Max(effective, Base >= 10 ? 10 : 1);
            }
        }

        public Attribute(AttributeID attributeId, Weenie weenie, ScriptManager manager, CharacterState characterState) {
            Type = attributeId;
            _weenieRef = new WeakReference(weenie);
            _characterStateRef = new WeakReference(characterState);
            _managerRef = new WeakReference(manager); ;
        }

        /// <summary>
        /// Adds experience towards raising this attribute. (Must be an attribute pointing to your character)
        /// </summary>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <param name="callback">Called when the action completes.</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        public bool AddExperience(uint experienceToSpend, Action<EventArgs.AddAttributeExperienceResult> callback) {
            if (_weenie.Id != _characterState.CharacterId) {
                var sCallback = _manager.Resolve<Callback>();
                sCallback.Invoke(new EventArgs.AddAttributeExperienceResult(AddAttributeExperienceError.NotYourCharacter, false, Type, experienceToSpend));
                return false;
            }

            return _manager.GameState.Actions.AddAttributeExperience(this.Type, experienceToSpend, callback);
        }

        /// <summary>
        /// Adds experience towards raising this attribute. (Must be an attribute pointing to your character)
        /// </summary>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <returns>A promise</returns>
        public Promise<EventArgs.AddAttributeExperienceResult> AddExperience(uint experienceToSpend) {
            if (_weenie.Id != _characterState.CharacterId) {
                return Promise<EventArgs.AddAttributeExperienceResult>.Rejected(new EventArgs.AddAttributeExperienceResult(AddAttributeExperienceError.NotYourCharacter, false, Type, experienceToSpend));
            }

            return _manager.GameState.Actions.AddAttributeExperience(Type, experienceToSpend);
        }
    }
}
