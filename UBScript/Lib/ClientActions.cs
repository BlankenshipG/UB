using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;
using UBScript.EventArgs;
using UBScript.Interfaces;

namespace UBScript.Lib {
    public class ClientActions : IClientActions {
        public void Dispose() {
            //throw new NotImplementedException();
        }

        public bool OpenTrade(uint playerId) {
            throw new NotImplementedException();
        }

        public bool AddAttributeExperience(AttributeID attribute, uint experienceToSpend, Action<AddAttributeExperienceResult> callback = null) {
            throw new NotImplementedException();
        }

        public bool IsBusy() {
            throw new NotImplementedException();
        }

        public bool AddSkillExperience(SkillID skill, uint experienceToSpend, Action<AddSkillExperienceResult> callback = null) {
            throw new NotImplementedException();
        }

        public bool AddVitalExperience(VitalID vital, uint experienceToSpend, Action<AddVitalExperienceResult> callback = null) {
            throw new NotImplementedException();
        }

        public bool ApplyItem(uint sourceObjectId, uint targetObjectId, Action<ApplyItemResult> callback = null) {
            throw new NotImplementedException();
        }

        public FakePromise<AutoWieldItemResult> AutoWield(uint objectId) {
            throw new NotImplementedException();
        }

        public bool AutoWield(uint objectId, Action<AutoWieldItemResult> callback = null) {
            throw new NotImplementedException();
        }

        public bool CastSpell(uint spellId, Action<CastSpellResult> callback) {
            throw new NotImplementedException();
        }

        public FakePromise<CastSpellResult> CastSpell(uint spellId) {
            throw new NotImplementedException();
        }

        public FakePromise<SetCombatModeResult> SetCombatMode(CombatMode mode) {
            throw new NotImplementedException();
        }

        public bool SetCombatMode(CombatMode combatMode, Action<SetCombatModeResult> callback) {
            throw new NotImplementedException();
        }
    }
}
