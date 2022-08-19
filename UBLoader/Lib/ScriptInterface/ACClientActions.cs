using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.AttributeAlreadyMaxed, false, attribute));
                return false;
            }

            // me sure we aren't trying to spend more exp than the skill can take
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
    }
}
