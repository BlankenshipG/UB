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

        public Promise<AutoWieldItemResult> AutoWield(uint objectId) {
            throw new NotImplementedException();
        }

        public bool AutoWield(uint objectId, Action<AutoWieldItemResult> callback = null) {
            throw new NotImplementedException();
        }

        public bool CastSpell(uint spellId, uint targetId, Action<CastSpellResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<CastSpellResult> CastSpell(uint spellId, uint targetId = 0) {
            throw new NotImplementedException();
        }

        public bool SetCombatMode(CombatMode combatMode, Action<SetCombatModeResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<SetCombatModeResult> SetCombatMode(CombatMode mode) {
            throw new NotImplementedException();
        }
    }
}
