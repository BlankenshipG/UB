using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBCommon.DataTypes;
using UBCommon.Enums;
using UBCommon.HandlerEventArgs;
using UBScript;
using UBScript.Enums;
using UBScript.EventArgs;
using UBScript.Interfaces;
using UBScript.Lib;

namespace UBLoader.Lib.ScriptInterface {

    unsafe public class ACClientActions : IClientActions {
        private GameLogger _log;
        private readonly ScriptManager _manager;

        private Decal.Adapter.CoreManager Core => Decal.Adapter.CoreManager.Current;

        public ACClientActions(GameLogger logger, ScriptManager manager) {
            _log = logger;
            _manager = manager;
        }

        /// <summary>
        /// Checks if the character is busy performing an action.
        /// Actions include moving an item or casting a spell currently.
        /// </summary>
        /// <returns></returns>
        public bool IsBusy() {
            return Core.Actions.BusyState != 0;
        }

        /// <summary>
        /// Opens a trade window with another character. You must be nearby.
        /// TODO: how nearby?
        /// </summary>
        /// <param name="playerId"></param>
        /// <returns></returns>
        public bool OpenTrade(uint playerId) {
            if (!IsBusy()) {
                Core.Actions.UseItem((int)playerId, 0);
                return true;
            }
            return false;
        }

        public bool AddAttributeExperience(AttributeID attribute, uint experienceToSpend, Action<AddAttributeExperienceResult> callback = null) {
            // /ub lexec return game.actions.addAttributeExperience(AttributeID.Strength, 1, function(res) print("raise strength was: ", (res.success and "Success" or "Error: (" .. tostring(res.error) .. ") " .. res.errorString)) end);

            var sCallback = CreateCallback(callback);
            var dAttr = (Decal.Adapter.Wrappers.CharFilterAttributeType)attribute;
            
            // make sure we have enough unassigned experience
            if (experienceToSpend > Core.CharacterFilter.UnassignedXP) {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.NotEnoughUnassignedExperience, false, attribute));
                return false;
            }

            // make sure this attribute is not maxed out
            if (Core.CharacterFilter.Attributes[dAttr].Base - Core.CharacterFilter.Attributes[dAttr].Creation >= 190) {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.AlreadyMaxed, false, attribute));
                return false;
            }

            // make sure we aren't trying to spend more exp than the attribute can take
            var attributeXPTable = FilterCore.PortalDat.XpTable.AttributeXpList;
            var experienceLeft = attributeXPTable[attributeXPTable.Count - 1] - (uint)Core.CharacterFilter.Attributes[dAttr].Exp;
            if (experienceToSpend > experienceLeft) {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.TooMuchSpendExperience, false, attribute));
                return false;
            }
            
            EventHandler<Qualities_PrivateUpdateAttribute_S2C_EventArgs> handleAttributeUpdate = null;
            EventHandler<Communication_TextboxString_S2C_EventArgs> handleTextboxString = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Qualities_PrivateUpdateAttribute_S2C -= handleAttributeUpdate;
                FilterCore.Scripts.MessageHandler.Communication_TextboxString_S2C -= handleTextboxString;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.TimedOut, false, attribute) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleAttributeUpdate = (s, e) => {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.None, true, attribute));
            };
            handleTextboxString = (s, e) => {
                if (e.Data.type == ChatMessageType.Default && e.Data.text.Equals($"Your attempt to raise {attribute} has failed.")) {
                    sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.ServerError, false, attribute) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };

            FilterCore.Scripts.MessageHandler.Qualities_PrivateUpdateAttribute_S2C += handleAttributeUpdate;
            FilterCore.Scripts.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;

            Core.Actions.AddAttributeExperience((Decal.Adapter.Wrappers.AttributeType)attribute, (int)experienceToSpend);

            return true;
        }

        private Callback CreateCallback<T>(Action<T> callback) where T : ActionResult {
            return _manager.RegisterCallback(callback);
        }

        public void Dispose() {

        }

        public bool AddSkillExperience(SkillID skill, uint experienceToSpend, Action<AddSkillExperienceResult> callback = null) {
            // /ub lexec return game.actions.addSkillExperience(SkillID.WarMagic, 1, function(res) print("raise "..tostring(res.skill).." was: ", (res.success and "Success" or "Error: (" .. tostring(res.error) .. ") " .. res.errorString)) end);

            var sCallback = CreateCallback(callback);
            Decal.Adapter.Wrappers.SkillInfoWrapper dSkill = null;

            try {
                dSkill = Core.CharacterFilter.Skills[(Decal.Adapter.Wrappers.CharFilterSkillType)skill];
            }
            catch {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.NotTrained, false, skill));
                return false;
            }

            // make sure this skill is at least trained
            if (dSkill.Training < Decal.Adapter.Wrappers.TrainingType.Trained) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.NotTrained, false, skill));
                return false;
            }

            // make sure we have enough unassigned experience
            if (experienceToSpend > Core.CharacterFilter.UnassignedXP) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.NotEnoughUnassignedExperience, false, skill));
                return false;
            }

            // make sure this skill is not maxed out
            // Trained skills can be raised 208 points.
            // Specialized skills can be raised 226 points.
            // https://asheron.fandom.com/wiki/Skills
            var maxIncrement = dSkill.Training == Decal.Adapter.Wrappers.TrainingType.Trained ? 208 : 226;
            if (dSkill.Increment >= maxIncrement) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.AlreadyMaxed, false, skill));
                return false;
            }

            // make sure we aren't trying to spend more exp than the skill can take
            var skillXPTable = dSkill.Training == Decal.Adapter.Wrappers.TrainingType.Trained ? FilterCore.PortalDat.XpTable.TrainedSkillXpList : FilterCore.PortalDat.XpTable.SpecializedSkillXpList;
            if (experienceToSpend > skillXPTable[skillXPTable.Count - 1] - (uint)(dSkill.XP)) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.TooMuchSpendExperience, false, skill));
                return false;
            }

            EventHandler<Qualities_PrivateUpdateSkill_S2C_EventArgs> handleSkillUpdate = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Qualities_PrivateUpdateSkill_S2C -= handleSkillUpdate;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.TimedOut, false, skill) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleSkillUpdate = (s, e) => {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.None, true, skill));
            };

            FilterCore.Scripts.MessageHandler.Qualities_PrivateUpdateSkill_S2C += handleSkillUpdate;

            Core.Actions.AddSkillExperience((Decal.Adapter.Wrappers.SkillType)skill, (int)experienceToSpend);
            
            return true;
        }

        public bool AddVitalExperience(VitalID vital, uint experienceToSpend, Action<AddVitalExperienceResult> callback = null) {
            // /ub lexec return game.actions.addVitalExperience(VitalID.MaximumHealth, 1, function(res) print("raise "..tostring(res.vital).." was: ", (res.success and "Success" or "Error: (" .. tostring(res.error) .. ") " .. res.errorString)) end);

            var sCallback = CreateCallback(callback);
            var dVital = Core.CharacterFilter.Vitals[(Decal.Adapter.Wrappers.CharFilterVitalType)(vital + 1)];
            
            // make sure we have enough unassigned experience
            if (experienceToSpend > Core.CharacterFilter.UnassignedXP) {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.NotEnoughUnassignedExperience, false, vital));
                return false;
            }

            // make sure this vital is not maxed out
            if (dVital.Increment >= 196) {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.AlreadyMaxed, false, vital));
                return false;
            }

            // make sure we aren't trying to spend more exp than the vital can take
            var vitalXPTable = FilterCore.PortalDat.XpTable.VitalXpList;
            var experienceLeft = vitalXPTable[vitalXPTable.Count - 1] - (uint)dVital.XP;
            if (experienceToSpend > experienceLeft) {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.TooMuchSpendExperience, false, vital));
                return false;
            }

            EventHandler<Qualities_PrivateUpdateAttribute2nd_S2C_EventArgs> handleAttributeUpdate = null;
            EventHandler<Communication_TextboxString_S2C_EventArgs> handleTextboxString = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Qualities_PrivateUpdateAttribute2nd_S2C -= handleAttributeUpdate;
                FilterCore.Scripts.MessageHandler.Communication_TextboxString_S2C -= handleTextboxString;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.TimedOut, false, vital) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleAttributeUpdate = (s, e) => {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.None, true, vital));
            };
            handleTextboxString = (s, e) => {
                if (e.Data.type == ChatMessageType.Default && e.Data.text.Equals($"Your attempt to raise {Regex.Replace(vital.ToString(), "(\\B[A-Z])", " $1")} has failed.")) {
                    sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.ServerError, false, vital) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };

            FilterCore.Scripts.MessageHandler.Qualities_PrivateUpdateAttribute2nd_S2C += handleAttributeUpdate;
            FilterCore.Scripts.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;

            //Core.Actions.AddVitalExperience((Decal.Adapter.Wrappers.VitalType)vital, (int)experienceToSpend);

            return true;
        }
    }
}
