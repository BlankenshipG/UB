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

        public Promise<AddAttributeExperienceResult> AddAttributeExperience(AttributeID attribute, uint experienceToSpend) {
            throw new NotImplementedException();
        }

        public Promise<AddSkillExperienceResult> AddSkillExperience(SkillID skill, uint experienceToSpend) {
            throw new NotImplementedException();
        }

        public Promise<AddVitalExperienceResult> AddVitalExperience(VitalID vital, uint experienceToSpend) {
            throw new NotImplementedException();
        }

        public Promise<ApplyItemResult> ApplyItem(uint sourceObjectId, uint targetObjectId) {
            throw new NotImplementedException();
        }

        public bool AutoWield(uint objectId, int slot = -1, Action<AutoWieldItemResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<AutoWieldItemResult> AutoWield(uint objectId, int slot = -1) {
            throw new NotImplementedException();
        }

        public bool DropItem(uint objectId, Action<DropItemResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<DropItemResult> DropItem(uint objectId) {
            throw new NotImplementedException();
        }

        public bool FellowshipCreate(string name, bool shareExperience, Action<FellowshipCreateResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<FellowshipCreateResult> FellowshipCreate(string name, bool shareExperience) {
            throw new NotImplementedException();
        }

        public bool FellowshipDisband(Action<FellowshipDisbandResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<FellowshipDisbandResult> FellowshipDisband() {
            throw new NotImplementedException();
        }

        public bool FellowshipDismiss(uint objectId, Action<FellowshipDismissResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<FellowshipDismissResult> FellowshipDismiss(uint objectId) {
            throw new NotImplementedException();
        }

        public bool FellowshipGrantLeader(uint objectId, Action<FellowshipGrantLeaderResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<FellowshipGrantLeaderResult> FellowshipGrantLeader(uint objectId) {
            throw new NotImplementedException();
        }

        public bool FellowshipQuit(bool disband, Action<FellowshipQuitResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<FellowshipQuitResult> FellowshipQuit(bool disband) {
            throw new NotImplementedException();
        }

        public bool FellowshipRecruit(uint objectId, Action<FellowshipRecruitResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<FellowshipRecruitResult> FellowshipRecruit(uint objectId) {
            throw new NotImplementedException();
        }

        public bool FellowshipSetOpen(bool open, Action<FellowshipSetOpenResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<FellowshipSetOpenResult> FellowshipSetOpen(bool open) {
            throw new NotImplementedException();
        }

        public bool GiveItem(uint objectId, uint targetId, Action<GiveItemResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<GiveItemResult> GiveItem(uint objectId, uint targetId) {
            throw new NotImplementedException();
        }

        public bool InvokeChatParser(string text, Action<InvokeChatParserResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<InvokeChatParserResult> InvokeChatParser(string text) {
            throw new NotImplementedException();
        }

        public bool Logout(Action<LogoutResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<LogoutResult> Logout() {
            throw new NotImplementedException();
        }

        public bool MoveItem(uint objectId, uint containerId, uint slot, bool stack, Action<MoveItemResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<MoveItemResult> MoveItem(uint objectId, uint containerId, uint slot, bool stack) {
            throw new NotImplementedException();
        }

        public bool RequestId(uint objectId, Action<RequestIdResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<RequestIdResult> RequestId(uint objectId) {
            throw new NotImplementedException();
        }

        public bool SalvagePanelAdd(uint objectId, Action<SalvagePanelAddResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<SalvagePanelAddResult> SalvagePanelAdd(uint objectId) {
            throw new NotImplementedException();
        }

        public bool SalvagePanelSalvage(Action<SalvagePanelSalvageResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<SalvagePanelSalvageResult> SalvagePanelSalvage() {
            throw new NotImplementedException();
        }

        public bool SelectObject(uint objectId, Action<SelectObjectResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<SelectObjectResult> SelectObject(uint objectId) {
            throw new NotImplementedException();
        }

        public bool UseObject(uint objectId, Action<UseObjectResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<UseObjectResult> UseObject(uint objectId) {
            throw new NotImplementedException();
        }

        public bool SetAutorun(bool enabled, Action<SetAutorunResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<SetAutorunResult> SetAutorun(bool enabled) {
            throw new NotImplementedException();
        }

        public bool TradeAccept(Action<TradeAcceptResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<TradeAcceptResult> TradeAccept() {
            throw new NotImplementedException();
        }

        public bool TradeAdd(uint objectId, Action<TradeAddResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<TradeAddResult> TradeAdd(uint objectId) {
            throw new NotImplementedException();
        }

        public bool TradeDecline(Action<TradeDeclineResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<TradeDeclineResult> TradeDecline() {
            throw new NotImplementedException();
        }

        public bool TradeEnd(Action<TradeEndResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<TradeEndResult> TradeEnd() {
            throw new NotImplementedException();
        }

        public bool TradeReset(Action<TradeResetResult> callback = null) {
            throw new NotImplementedException();
        }

        public Promise<TradeResetResult> TradeReset() {
            throw new NotImplementedException();
        }
    }
}
