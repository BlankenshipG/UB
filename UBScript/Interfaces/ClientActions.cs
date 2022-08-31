using ACE.DatLoader;
using ACE.Entity;
using ACE.Entity.Enum;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using UBCommon.DataTypes;
using UBCommon.Enums;
using UBCommon.HandlerEventArgs;
using UBScript;
using UBScript.Enums;
using UBScript.EventArgs;
using UBScript.Interfaces;
using UBScript.Lib;
using static System.Net.Mime.MediaTypeNames;
using ChatMessageType = UBCommon.Enums.ChatMessageType;

namespace UBScript.Interfaces {
    /// <summary>
    /// Interface for performing client actions with async callbacks / promises. These actions do thier best to
    /// check for validity before sending the action to the server, and throwing specific error messages when 
    /// something goes wrong.
    /// </summary>
    public class ClientActions {
        private ILogger _log;
        private readonly ScriptManager _manager;
        private readonly IClientActionsRaw _rawClientActions;
        private readonly PortalDatDatabase _portalDat;

        private bool _isBusy = false;
        private BusyAction _busyAction = BusyAction.None;

        public ClientActions(ILogger logger, ScriptManager manager, IClientActionsRaw rawClientActions, PortalDatDatabase portalDat) {
            _log = logger;
            _manager = manager;
            _rawClientActions = rawClientActions;
            _portalDat = portalDat;
        }

        private Callback CreateCallback<T>(Action<T> callback) where T : ActionResult {
            if (callback == null)
                return null;
            return _manager.RegisterCallback(callback);
        }

        private void SetBusy(BusyAction busyAction) {
            _isBusy = true;
            _busyAction = busyAction;
        }

        private void ClearBusy() {
            _isBusy = false;
            _busyAction = BusyAction.None;
        }

        public void Dispose() {

        }

        /// <summary>
        /// Checks if the client is busy performing actions like spellcasting / using/moving an item, etc.
        /// </summary>
        /// <returns>true if your character is busy, false otherwise</returns>
        public bool IsBusy() {
            if (_rawClientActions.IsBusy())
                return true;

            return _isBusy;
        }

        /// <summary>
        /// Adds experience towards raising an attribute.
        /// </summary>
        /// <param name="attributeId">The attribute id to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool AddAttributeExperience(AttributeID attributeId, uint experienceToSpend, Action<AddAttributeExperienceResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.NotLoggedIn, false, attributeId, experienceToSpend));
                return false;
            }

            var attribute = _manager.GameState.Character.Weenie.Attributes[attributeId];
            var attributeXPTable = _portalDat.XpTable.AttributeXpList;

            // make sure we have enough unassigned experience
            if (experienceToSpend > _manager.GameState.Character.Weenie.Value(Int64PropertyID.AvailableExperience)) {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.NotEnoughUnassignedExperience, false, attributeId, experienceToSpend));
                return false;
            }

            // make sure this attribute is not maxed out
            if (attribute.PointsRaised >= attributeXPTable.Count) {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.AlreadyMaxed, false, attributeId, experienceToSpend));
                return false;
            }

            // make sure we aren't trying to spend more exp than the attribute can take
            var experienceLeft = attributeXPTable[attributeXPTable.Count - 1] - attribute.Experience;
            if (experienceToSpend > experienceLeft) {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.TooMuchSpendExperience, false, attributeId, experienceToSpend));
                return false;
            }

            EventHandler<Qualities_PrivateUpdateAttribute_S2C_EventArgs> handleAttributeUpdate = null;
            EventHandler<Communication_TextboxString_S2C_EventArgs> handleTextboxString = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Qualities_PrivateUpdateAttribute_S2C -= handleAttributeUpdate;
                _manager.MessageHandler.Communication_TextboxString_S2C -= handleTextboxString;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.TimedOut, false, attributeId, experienceToSpend) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleAttributeUpdate = (s, e) => {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.None, true, attributeId, experienceToSpend));
            };
            handleTextboxString = (s, e) => {
                if (e.Data.type == ChatMessageType.Default && e.Data.text.Equals($"Your attempt to raise {attributeId} has failed.")) {
                    sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.ServerError, false, attributeId, experienceToSpend) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };

            _manager.MessageHandler.Qualities_PrivateUpdateAttribute_S2C += handleAttributeUpdate;
            _manager.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;

            _rawClientActions.AddAttributeExperience(attributeId, experienceToSpend);

            return true;
        }

        /// <summary>
        /// Adds experience towards raising an attribute.
        /// </summary>
        /// <param name="attributeId">The attribute id to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <returns>A promise</returns>
        public Promise<AddAttributeExperienceResult> AddAttributeExperience(AttributeID attributeId, uint experienceToSpend) {
            var promise = new Promise<AddAttributeExperienceResult>(_log, _manager);
            promise.Name = $"AddAttributeExperience:{attributeId}:{experienceToSpend}";

            AddAttributeExperience(attributeId, experienceToSpend, (res) => {
                if (res.Success)
                    promise.Resolve(res);
                else
                    promise.Reject(res);
            });

            return promise;
        }

        /// <summary>
        /// Adds experience towards raising a skill.
        /// </summary>
        /// <param name="skillId">The skill to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool AddSkillExperience(SkillID skillId, uint experienceToSpend, Action<AddSkillExperienceResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.NotLoggedIn, false, skillId, experienceToSpend));
                return false;
            }

            var skill = _manager.GameState.Character.Weenie.Skills[skillId];

            // make sure this skill is at least trained
            if (skill.Training < SkillTrainingType.Trained) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.NotTrained, false, skillId, experienceToSpend));
                return false;
            }

            // make sure we have enough unassigned experience
            if (experienceToSpend > _manager.GameState.Character.Weenie.Value(Int64PropertyID.AvailableExperience)) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.NotEnoughUnassignedExperience, false, skillId, experienceToSpend));
                return false;
            }

            // make sure this skill is not maxed out
            // Trained skills can be raised 208 points.
            // Specialized skills can be raised 226 points.
            // https://asheron.fandom.com/wiki/Skills
            // todo: unhardcode this?
            var maxIncrement = skill.Training == SkillTrainingType.Trained ? 208 : 226;
            if (skill.PointsRaised >= maxIncrement) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.AlreadyMaxed, false, skillId, experienceToSpend));
                return false;
            }

            // make sure we aren't trying to spend more exp than the skill can take
            var skillXPTable = skill.Training == SkillTrainingType.Trained ? _portalDat.XpTable.TrainedSkillXpList : _portalDat.XpTable.SpecializedSkillXpList;
            if (experienceToSpend > skillXPTable[skillXPTable.Count - 1] - skill.Experience) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.TooMuchSpendExperience, false, skillId, experienceToSpend));
                return false;
            }

            EventHandler<Qualities_PrivateUpdateSkill_S2C_EventArgs> handleSkillUpdate = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Qualities_PrivateUpdateSkill_S2C -= handleSkillUpdate;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.TimedOut, false, skillId, experienceToSpend) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleSkillUpdate = (s, e) => {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.None, true, skillId, experienceToSpend));
            };

            _manager.MessageHandler.Qualities_PrivateUpdateSkill_S2C += handleSkillUpdate;

            _rawClientActions.AddSkillExperience(skillId, experienceToSpend);

            return true;
        }

        /// <summary>
        /// Adds experience towards raising a skill.
        /// </summary>
        /// <param name="skillId">The skill to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <returns>A promise</returns>
        public Promise<AddSkillExperienceResult> AddSkillExperience(SkillID skillId, uint experienceToSpend) {
            var promise = new Promise<AddSkillExperienceResult>(_log, _manager);
            promise.Name = $"AddSkillExperience:{skillId}:{experienceToSpend}";

            AddSkillExperience(skillId, experienceToSpend, (res) => {
                if (res.Success)
                    promise.Resolve(res);
                else
                    promise.Reject(res);
            });

            return promise;
        }

        /// <summary>
        /// Adds experience towards raising a vital.
        /// </summary>
        /// <param name="vitalId">The vital to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool AddVitalExperience(VitalID vitalId, uint experienceToSpend, Action<AddVitalExperienceResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.NotLoggedIn, false, vitalId, experienceToSpend));
                return false;
            }

            var vital = _manager.GameState.Character.Weenie.Vitals[vitalId];

            // make sure we have enough unassigned experience
            if (experienceToSpend > _manager.GameState.Character.Weenie.Value(Int64PropertyID.AvailableExperience)) {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.NotEnoughUnassignedExperience, false, vitalId, experienceToSpend));
                return false;
            }

            // make sure this vital is not maxed out
            // todo: can/should we unhardcode this max?
            if (vital.PointsRaised >= 196) {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.AlreadyMaxed, false, vitalId, experienceToSpend));
                return false;
            }

            // make sure we aren't trying to spend more exp than the vital can take
            var vitalXPTable = _portalDat.XpTable.VitalXpList;
            var experienceLeft = vitalXPTable[vitalXPTable.Count - 1] - (uint)vital.Experience;
            if (experienceToSpend > experienceLeft) {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.TooMuchSpendExperience, false, vitalId, experienceToSpend));
                return false;
            }

            EventHandler<Qualities_PrivateUpdateAttribute2nd_S2C_EventArgs> handleAttributeUpdate = null;
            EventHandler<Communication_TextboxString_S2C_EventArgs> handleTextboxString = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Qualities_PrivateUpdateAttribute2nd_S2C -= handleAttributeUpdate;
                _manager.MessageHandler.Communication_TextboxString_S2C -= handleTextboxString;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.TimedOut, false, vitalId, experienceToSpend) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleAttributeUpdate = (s, e) => {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.None, true, vitalId, experienceToSpend));
            };
            handleTextboxString = (s, e) => {
                if (e.Data.type == ChatMessageType.Default && e.Data.text.Equals($"Your attempt to raise {Regex.Replace(vitalId.ToString(), "(\\B[A-Z])", " $1")} has failed.")) {
                    sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.ServerError, false, vitalId, experienceToSpend) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };

            _manager.MessageHandler.Qualities_PrivateUpdateAttribute2nd_S2C += handleAttributeUpdate;
            _manager.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;

            _rawClientActions.AddVitalExperience(vitalId, experienceToSpend);

            return true;
        }

        /// <summary>
        /// Adds experience towards raising a vital.
        /// </summary>
        /// <param name="vitalId">The vital to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <returns>A promise</returns>
        public Promise<AddVitalExperienceResult> AddVitalExperience(VitalID vital, uint experienceToSpend) {
            var promise = new Promise<AddVitalExperienceResult>(_log, _manager);
            promise.Name = $"AddVitalExperience:{vital}:{experienceToSpend}";

            AddVitalExperience(vital, experienceToSpend, (res) => {
                if (res.Success)
                    promise.Resolve(res);
                else
                    promise.Reject(res);
            });

            return promise;
        }

        /// <summary>
        /// Attempt to use one weenie on another.
        /// </summary>
        /// <param name="sourceWeenieId">source weenie id</param>
        /// <param name="targetWeenieId">target weenie id</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool ApplyWeenie(uint sourceWeenieId, uint targetWeenieId, Action<ApplyWeenieResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.NotLoggedIn, false, sourceWeenieId, targetWeenieId));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.TooBusy, false, sourceWeenieId, targetWeenieId));
                return false;
            }

            // can't use item on itself
            if (sourceWeenieId == targetWeenieId) {
                sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.CantUseOnItself, false, sourceWeenieId, targetWeenieId));
                return false;
            }


            // source item must exist
            var sourceWeenie = _manager.GameState.WorldState.GetWeenie(sourceWeenieId);
            if (sourceWeenie == null) {
                sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.InvalidSourceItem, false, sourceWeenieId, targetWeenieId));
                return false;
            }

            // target item must exist
            var targetWeenie = _manager.GameState.WorldState.GetWeenie(targetWeenieId);
            if (targetWeenie == null) {
                sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.InvalidTargetItem, false, sourceWeenieId, targetWeenieId));
                return false;
            }

            // todo: check item use types so we can short circuit before we call to server if they are not compatible

            var inventoryIds = _manager.GameState.Character.Weenie.AllItemIds;

            // sourceItem must be in inventory
            var foundSourceInInventory = inventoryIds.Contains(sourceWeenieId);

            if (!foundSourceInInventory) {
                sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.SourceItemNotInInventory, false, sourceWeenieId, targetWeenieId));
                return false;
            }

            // target must be in inventory / landscape
            bool foundTargetInInventoryOrLandscape = inventoryIds.Contains(targetWeenieId) || _manager.GameState.WorldState.LandscapeWeenies.Any(w => w.Id == targetWeenieId);

            if (!foundTargetInInventoryOrLandscape) {
                sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.TargetItemNotInInventoryOrLandscape, false, sourceWeenieId, targetWeenieId));
                return false;
            }

            EventHandler<Item_UseDone_S2C_EventArgs> handleUseDone = null;
            EventHandler<Communication_TextboxString_S2C_EventArgs> handleTextboxString = null;
            EventHandler<Communication_TransientString_S2C_EventArgs> handleTransientString = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_UseDone_S2C -= handleUseDone;
                _manager.MessageHandler.Communication_TextboxString_S2C -= handleTextboxString;
                _manager.MessageHandler.Communication_TransientString_S2C -= handleTransientString;
                ClearBusy();
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.TimedOut, false, sourceWeenieId, targetWeenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleUseDone = (s, e) => {
                switch (e.Data.failureType) {
                    case StatusMessage.None:
                        sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.None, true, sourceWeenieId, targetWeenieId));
                        break;

                    case StatusMessage.YouHaveBeenInPKBattleTooRecently:
                        sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.YouHaveBeenInPKBattleTooRecently, false, sourceWeenieId, targetWeenieId));
                        break;

                    case StatusMessage.TradeItemBeingTraded:
                        sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.ItemBeingTraded, false, sourceWeenieId, targetWeenieId));
                        break;

                    case StatusMessage.YoureTooBusy:
                        sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.TooBusy, false, sourceWeenieId, targetWeenieId));
                        break;

                    case StatusMessage.YouDoNotPassCraftingRequirements:
                        sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.YouDoNotPassCraftingRequirements, false, sourceWeenieId, targetWeenieId));
                        break;

                    default:
                        sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.ServerError, false, sourceWeenieId, targetWeenieId) {
                            ErrorString = $"Server Said: {e.Data.failureType}"
                        });
                        break;
                }
            };

            handleTextboxString = (s, e) => {
                if (e.Data.type == ChatMessageType.Default && Regex.IsMatch(e.Data.text, $"You must (wield|contain) the .* to use it\\.")) {
                    sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.ServerError, false, sourceWeenieId, targetWeenieId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
                else if (e.Data.type == ChatMessageType.Craft && Regex.IsMatch(e.Data.text, $"The .* cannot be combined with itself\\.")) {
                    sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.CantUseOnItself, false, sourceWeenieId, targetWeenieId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
                else if (e.Data.type == ChatMessageType.Craft && Regex.IsMatch(e.Data.text, $"The .* cannot be used on the .*\\.")) {
                    sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.ServerError, false, sourceWeenieId, targetWeenieId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };

            handleTransientString = (s, e) => {
                if (Regex.IsMatch(e.Data.text, "Cannot use the .* with the .*")) {
                    sCallback?.Invoke(new ApplyWeenieResult(ApplyItemError.ServerError, false, sourceWeenieId, targetWeenieId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };

            _manager.MessageHandler.Item_UseDone_S2C += handleUseDone;
            _manager.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;
            _manager.MessageHandler.Communication_TransientString_S2C += handleTransientString;

            _rawClientActions.ApplyWeenie(sourceWeenieId, targetWeenieId);
            SetBusy(BusyAction.Crafting);

            return true;
        }

        /// <summary>
        /// Attempt to use one item on another.
        /// </summary>
        /// <param name="sourceWeenieId">source item id</param>
        /// <param name="targetWeenieId">target item id</param>
        /// <returns>A promise</returns>
        public Promise<ApplyWeenieResult> ApplyWeenie(uint sourceWeenieId, uint targetWeenieId) {
            var promise = new Promise<ApplyWeenieResult>(_log, _manager);
            promise.Name = $"ApplyItem:{sourceWeenieId:X8}:{targetWeenieId:X8}";

            ApplyWeenie(sourceWeenieId, targetWeenieId, (res) => {
                if (res.Success)
                    promise.Resolve(res);
                else
                    promise.Reject(res);
            });

            return promise;
        }

        /// <summary>
        /// Attempt to wield a weenie (weapons / armor). The weenie must be in your inventory or the landscape.
        /// </summary>
        /// <param name="weenieId">the weenie id to wield</param>
        /// <param name="slot">The slot to place this weenie in. -1 for auto</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool AutoWield(uint weenieId, int slot, Action<AutoWieldResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.NotLoggedIn, false, weenieId));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.TooBusy, false, weenieId));
                return false;
            }

            var weenie = _manager.GameState.WorldState.GetWeenie(weenieId);

            // object must exist
            if (weenie == null) {
                sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.InvalidItem, false, weenieId));
                return false;
            }

            // check if item is already wielded
            if (weenie.Value(IntPropertyID.CurrentWieldedLocation) != 0) {
                sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.ItemAlreadyWielded, false, weenieId));
                return false;
            }

            // objectId must be in inventory or landscape
            bool foundInInventory = _manager.GameState.Character.Weenie.AllItemIds.Contains(weenieId);
            bool foundInLandscape = _manager.GameState.WorldState.LandscapeWeenies.Any(w => w.Id == weenieId);

            if (!foundInInventory && !foundInLandscape) {
                sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.ItemNotInInventoryOrLandscape, false, weenieId));
                return false;
            }

            // must be in peace mode if object is in landscape
            if (foundInLandscape) {
                // update timeout so we have time to run over there
                sCallback.Timeout = TimeSpan.FromSeconds(10);
                if (_manager.GameState.Character.Weenie.CombatMode != UBCommon.Enums.CombatMode.NonCombat) {
                    sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.CannotPickThatUpWhileNotAtPeace, false, weenieId));
                    return false;
                }
            }

            EventHandler<Item_UseDone_S2C_EventArgs> handleUseDone = null;
            EventHandler<Communication_TransientString_S2C_EventArgs> handleTransientString = null;
            EventHandler<Item_WearItem_S2C_EventArgs> handleWearItem = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_UseDone_S2C -= handleUseDone;
                _manager.MessageHandler.Communication_TransientString_S2C -= handleTransientString;
                _manager.MessageHandler.Item_WearItem_S2C -= handleWearItem;
                ClearBusy();
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.TimedOut, false, weenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleWearItem = (s, e) => {
                if (e.Data.itemID == weenieId) {
                    sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.None, true, weenieId));
                }
            };

            handleUseDone = (s, e) => {
                switch (e.Data.failureType) {
                    case StatusMessage.None:
                        sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.ServerError, false, weenieId));
                        break;

                    case StatusMessage.Stuck:
                        sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.YouCantPickThatUp, false, weenieId));
                        break;

                    case StatusMessage.InvalidInventoryLocation:
                        sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.InvalidInventoryLocation, false, weenieId));
                        break;

                    default:
                        sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.ServerError, false, weenieId) {
                            ErrorString = $"Server Said: {e.Data.failureType}"
                        });
                        break;
                }
            };

            handleTransientString = (s, e) => {
                if (e.Data.text.Equals("Item not found!")) {
                    sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.InvalidItem, false, weenieId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
                else if (e.Data.text.Equals("You are too encumbered to carry that!")) {
                    sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.TooEncumbered, false, weenieId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
                else if (e.Data.text.Equals("Cannot pick that up and wield it while not at peace!")) {
                    sCallback?.Invoke(new AutoWieldResult(AutoWieldItemError.CannotPickThatUpWhileNotAtPeace, false, weenieId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };

            _manager.MessageHandler.Item_UseDone_S2C += handleUseDone;
            _manager.MessageHandler.Communication_TransientString_S2C += handleTransientString;
            _manager.MessageHandler.Item_WearItem_S2C += handleWearItem;

            _rawClientActions.AutoWield(weenieId, slot);
            SetBusy(BusyAction.Wielding);

            return true;
        }

        /// <summary>
        /// Attempt to wield a weenie (weapons / armor). The item must be in your inventory or the landscape.
        /// </summary>
        /// <param name="weenieId">the item id to wield</param>
        /// <param name="slot">The slot to place this item in. -1 for auto</param>
        /// <returns>A promise.</returns>
        public Promise<AutoWieldResult> AutoWield(uint weenieId, int slot = -1) {
            var promise = new Promise<AutoWieldResult>(_log, _manager);
            promise.Name = $"AutoWield:{weenieId:X8}:{slot}";

            AutoWield(weenieId, slot, (res) => {
                if (res.Success)
                    promise.Resolve(res);
                else
                    promise.Reject(res);
            });

            return promise;
        }

        /// <summary>
        /// Attempt to cast a spell by id. If this is an untargeted spell, set targetId to 0.
        /// </summary>
        /// <param name="spellId">SpellId to cast</param>
        /// <param name="targetWeenieId">Target weenie id to cast on (if none use 0)</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool CastSpell(uint spellId, uint targetWeenieId, Action<CastSpellResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new CastSpellResult(CastSpellError.NotLoggedIn, false, spellId, targetWeenieId));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new CastSpellResult(CastSpellError.TooBusy, false, spellId, targetWeenieId));
                return false;
            }

            // check combat mode
            if (_manager.GameState.Character.Weenie.CombatMode != UBCommon.Enums.CombatMode.Magic) {
                sCallback?.Invoke(new CastSpellResult(CastSpellError.NotInMagicCombatState, false, spellId, targetWeenieId));
                return false;
            }

            // todo: check if jumping

            // make sure this spell is valid // known // we have components
            if (!_manager.GameState.Character.SpellBook.TryGetSpell(spellId, out Spell spell)) {
                if (!spell.IsKnown()) {
                    sCallback?.Invoke(new CastSpellResult(CastSpellError.YouDontKnowThatSpell, false, spellId, targetWeenieId));
                    return false;
                }
                if (!spell.HasComponents(out IEnumerable<SpellComponent> missingComponents)) {
                    sCallback?.Invoke(new CastSpellResult(CastSpellError.MissingComponents, false, spellId, targetWeenieId) {
                        ErrorString = $"Missing Components: {string.Join(", ", missingComponents.Select(c => c.Name).ToArray())}"
                    });
                    return false;
                }
            }
            else {
                sCallback?.Invoke(new CastSpellResult(CastSpellError.UnknownSpellId, false, spellId, targetWeenieId));
                return false;
            }

            EventHandler<Item_UseDone_S2C_EventArgs> handleUseDone = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_UseDone_S2C -= handleUseDone;
                ClearBusy();
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new CastSpellResult(CastSpellError.TimedOut, false, spellId, targetWeenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleUseDone = (s, e) => {
                switch (e.Data.failureType) {
                    case StatusMessage.YoureTooBusy:
                        sCallback?.Invoke(new CastSpellResult(CastSpellError.TooBusy, false, spellId, targetWeenieId));
                        break;

                    case StatusMessage.YourSpellFizzled:
                        sCallback?.Invoke(new CastSpellResult(CastSpellError.Fizzled, false, spellId, targetWeenieId));
                        break;

                    case StatusMessage.None:
                        // todo: need animation queue to make sure we have finished the casting animation
                        sCallback?.InvokeAfter(TimeSpan.FromMilliseconds(350), new CastSpellResult(CastSpellError.None, true, spellId, targetWeenieId));
                        break;

                    default:
                        sCallback?.Invoke(new CastSpellResult(CastSpellError.ServerError, false, spellId, targetWeenieId) {
                            ErrorString = $"Server Said: {e.Data.failureType}"
                        });
                        break;
                }
            };

            _manager.MessageHandler.Item_UseDone_S2C += handleUseDone;

            _rawClientActions.CastSpell(spellId, targetWeenieId);
            SetBusy(BusyAction.SpellCasting);

            return true;
        }

        /// <summary>
        /// Attempt to cast a spell by id. If this is an untargeted spell, set targetId to 0.
        /// </summary>
        /// <param name="spellId">SpellId to cast</param>
        /// <param name="targetWeenieId">TargetId to cast on (if none use 0)</param>
        public Promise<CastSpellResult> CastSpell(uint spellId, uint targetWeenieId) {
            try {
                var promise = new Promise<CastSpellResult>(_log, _manager);
                promise.Name = $"CastSpell:{spellId:X8}:{targetWeenieId:X8}";

                CastSpell(spellId, targetWeenieId, (res) => {
                    try {
                        if (res.Success)
                            promise.Resolve(res);
                        else
                            promise.Reject(res);
                    }
                    catch (Exception ex) { _log.Log(ex); }
                });

                return promise;
            }
            catch (Exception ex) { _log.Log(ex); }

            return null;
        }

        /// <summary>
        /// Try to switch to the specified combat mode. You must have the appropriate weapon type equipped first.
        /// </summary>
        /// <param name="combatMode">CombatMode to switch to</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool SetCombatMode(UBCommon.Enums.CombatMode combatMode, Action<SetCombatModeResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new SetCombatModeResult(SetCombatModeError.NotLoggedIn, false, combatMode));
                return false;
            }

            // check if we are already in the requested combat mode
            if (_manager.GameState.Character.Weenie.CombatMode == combatMode) {
                sCallback?.InvokeAfter(TimeSpan.FromMilliseconds(10), new SetCombatModeResult(SetCombatModeError.None, true, combatMode));
                return true;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new SetCombatModeResult(SetCombatModeError.TooBusy, false, combatMode));
                return false;
            }

            EventHandler<Movement_SetObjectMovement_S2C_EventArgs> handleSetObjectMovement = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Movement_SetObjectMovement_S2C -= handleSetObjectMovement;
                ClearBusy();
            });

            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new SetCombatModeResult(SetCombatModeError.TimedOut, false, combatMode) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleSetObjectMovement = (s, e) => {
                if (e.Data.objectID == _manager.GameState.CharacterId) {
                    bool confirmed = false;
                    switch (e.Data.movementData.stance) {
                        case UBCommon.Enums.StanceMode.NonCombat:
                            confirmed = combatMode == UBCommon.Enums.CombatMode.NonCombat;
                            break;
                        case UBCommon.Enums.StanceMode.HandCombat:
                        case UBCommon.Enums.StanceMode.SwordCombat:
                        case UBCommon.Enums.StanceMode.SwordShieldCombat:
                        case UBCommon.Enums.StanceMode.TwoHandedSwordCombat:
                        case UBCommon.Enums.StanceMode.TwoHandedStaffCombat:
                        case UBCommon.Enums.StanceMode.DualWieldCombat:
                            confirmed = combatMode == UBCommon.Enums.CombatMode.Melee;
                            break;
                        case UBCommon.Enums.StanceMode.BowNoAmmo:
                        case UBCommon.Enums.StanceMode.BowCombat:
                        case UBCommon.Enums.StanceMode.CrossbowCombat:
                        case UBCommon.Enums.StanceMode.SlingCombat:
                        case UBCommon.Enums.StanceMode.ThrownShieldCombat:
                        case UBCommon.Enums.StanceMode.ThrownWeaponCombat:
                        case UBCommon.Enums.StanceMode.CrossBowNoAmmo:
                            confirmed = combatMode == UBCommon.Enums.CombatMode.Missle;
                            break;
                        case UBCommon.Enums.StanceMode.MagicCombat:
                            confirmed = combatMode == UBCommon.Enums.CombatMode.Magic;
                            break;
                        default:
                            _log.Log($"While confirming SetCombatState action, got Stance of unknown type: {e.Data.movementData.stance}");
                            break;
                    }

                    if (confirmed) {
                        sCallback?.InvokeAfter(TimeSpan.FromMilliseconds(300), new SetCombatModeResult(SetCombatModeError.None, true, combatMode));
                    }
                }
            };

            _manager.MessageHandler.Movement_SetObjectMovement_S2C += handleSetObjectMovement;

            _rawClientActions.SetCombatMode(combatMode);
            SetBusy(BusyAction.ChangingStance);

            return true;
        }

        /// <summary>
        /// Try to switch to the specified combat mode. You must have the appropriate weapon type equipped first.
        /// </summary>
        /// <param name="combatMode">CombatMode to switch to</param>
        /// <returns>A promise</returns>
        public Promise<SetCombatModeResult> SetCombatMode(UBCommon.Enums.CombatMode combatMode) {
            var promise = new Promise<SetCombatModeResult>(_log, _manager);
            promise.Name = $"SetCombatMode:{combatMode}";

            SetCombatMode(combatMode, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Try and drop the specified weenie id. It must be in your inventory.
        /// </summary>
        /// <param name="weenieId">The weenie id to attempt to drop</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool DropWeenie(uint weenieId, Action<DropWeenieResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new DropWeenieResult(DropItemError.NotLoggedIn, false, weenieId));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new DropWeenieResult(DropItemError.TooBusy, false, weenieId));
                return false;
            }

            var weenie = _manager.GameState.WorldState.GetWeenie(weenieId);

            // item must exist
            if (weenie == null) {
                sCallback?.Invoke(new DropWeenieResult(DropItemError.InvalidItem, false, weenieId));
                return false;
            }

            // item must be in inventory / equipped
            if (!(_manager.GameState.Character.Weenie.AllItemIds.Contains(weenieId) ||
                _manager.GameState.Character.Weenie.EquipmentIds.Contains(weenieId) ||
                _manager.GameState.Character.Weenie.ContainerIds.Contains(weenieId))) {
                sCallback?.Invoke(new DropWeenieResult(DropItemError.ItemMustBeInInventory, false, weenieId));
                return false;
            }

            EventHandler<Item_ServerSaysMoveItem_S2C_EventArgs> handleServerSaysMoveItem = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_ServerSaysMoveItem_S2C -= handleServerSaysMoveItem;
                ClearBusy();
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new DropWeenieResult(DropItemError.TimedOut, false, weenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleServerSaysMoveItem = (s, e) => {
                if (e.Data.item == weenieId) {
                    // todo: animation queue, need to wait for character to finish standing
                    sCallback?.InvokeAfter(TimeSpan.FromMilliseconds(350), new DropWeenieResult(DropItemError.None, true, weenieId));
                }
            };

            _manager.MessageHandler.Item_ServerSaysMoveItem_S2C += handleServerSaysMoveItem;

            _rawClientActions.DropWeenie(weenieId);
            SetBusy(BusyAction.DroppingObject);

            return true;
        }

        /// <summary>
        /// Try and drop the specified weenie id. It must be in your inventory.
        /// </summary>
        /// <param name="weenieId">The weenie id to attempt to drop</param>
        /// <returns>A promise</returns>
        public Promise<DropWeenieResult> DropWeenie(uint weenieId) {
            var promise = new Promise<DropWeenieResult>(_log, _manager);
            promise.Name = $"DropItem:{weenieId:X8}";

            DropWeenie(weenieId, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to create a fellowship.
        /// </summary>
        /// <param name="name">Name of the fellowship</param>
        /// <param name="shareExperience">Wether or not to share experience</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool FellowshipCreate(string name, bool shareExperience, Action<FellowshipCreateResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipCreateResult(FellowshipCreateError.NotLoggedIn, false, name, shareExperience));
                return false;
            }

            // check if we are already in a fellowship
            if (_manager.GameState.Character.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipCreateResult(FellowshipCreateError.AlreadyInFellow, false, name, shareExperience));
                return false;
            }

            EventHandler<Fellowship_FullUpdate_S2C_EventArgs> handleFellowshipFullUpdate = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Fellowship_FullUpdate_S2C -= handleFellowshipFullUpdate;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipCreateResult(FellowshipCreateError.TimedOut, false, name, shareExperience) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowshipFullUpdate = (s, e) => {
                if (e.Data.fellowship.name.Equals(name)) {
                    sCallback?.Invoke(new FellowshipCreateResult(FellowshipCreateError.None, true, name, shareExperience));
                }
            };

            _manager.MessageHandler.Fellowship_FullUpdate_S2C += handleFellowshipFullUpdate;

            _rawClientActions.FellowshipCreate(name, shareExperience);

            return true;
        }

        /// <summary>
        /// Attempt to create a fellowship.
        /// </summary>
        /// <param name="name">Name of the fellowship</param>
        /// <param name="shareExperience">Wether or not to share experience</param>
        /// <returns>A promise</returns>
        public Promise<FellowshipCreateResult> FellowshipCreate(string name, bool shareExperience) {
            var promise = new Promise<FellowshipCreateResult>(_log, _manager);
            promise.Name = $"FellowshipCreate:{name}:{shareExperience}";

            FellowshipCreate(name, shareExperience, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to disband your current fellowship. You must be the leader.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool FellowshipDisband(Action<FellowshipDisbandResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipDisbandResult(FellowshipDisbandError.NotLoggedIn, false));
                return false;
            }

            // check if we are in a fellowship
            if (!_manager.GameState.Character.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipDisbandResult(FellowshipDisbandError.NotInFellow, false));
                return false;
            }

            // check if we are the fellowship leader
            if (_manager.GameState.Character.Fellowship.LeaderId != _manager.GameState.CharacterId) {
                sCallback?.Invoke(new FellowshipDisbandResult(FellowshipDisbandError.NotTheLeader, false));
                return false;
            }

            EventHandler<Fellowship_Disband_S2C_EventArgs> handleFellowshipDisband = null;
            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Fellowship_Disband_S2C -= handleFellowshipDisband;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipDisbandResult(FellowshipDisbandError.TimedOut, false) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowshipDisband = (s, e) => {
                sCallback?.Invoke(new FellowshipDisbandResult(FellowshipDisbandError.None, true));
            };

            _manager.MessageHandler.Fellowship_Disband_S2C += handleFellowshipDisband;

            _rawClientActions.FellowshipDisband();
            return true;
        }

        /// <summary>
        /// Attempt to disband your current fellowship. You must be the leader.
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<FellowshipDisbandResult> FellowshipDisband() {
            var promise = new Promise<FellowshipDisbandResult>(_log, _manager);
            promise.Name = $"FellowshipDisband";

            FellowshipDisband((res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to dismiss a member from the fellowship. You must be the leader
        /// </summary>
        /// <param name="weenieId">The weenie id of the member you want to dismiss</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool FellowshipDismiss(uint weenieId, Action<FellowshipDismissResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.NotLoggedIn, false, weenieId));
                return false;
            }

            // check if we are in a fellowship
            if (!_manager.GameState.Character.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.NotInFellow, false, weenieId));
                return false;
            }

            // check if we are the fellowship leader
            if (_manager.GameState.Character.Fellowship.LeaderId != _manager.GameState.CharacterId) {
                sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.NotTheLeader, false, weenieId));
                return false;
            }

            // check if the fellow member exists
            if (!_manager.GameState.Character.Fellowship.Members.TryGetValue(weenieId, out FellowshipMember member)) {
                sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.MemberDoesntExist, false, weenieId));
                return false;
            }

            EventHandler<Fellowship_Dismiss_S2C_EventArgs> handleFellowshipDismiss = null;
            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Fellowship_Dismiss_S2C -= handleFellowshipDismiss;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.TimedOut, false, weenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowshipDismiss = (s, e) => {
                if (e.Data.target == weenieId) {
                    sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.None, true, weenieId));
                }
            };

            _manager.MessageHandler.Fellowship_Dismiss_S2C += handleFellowshipDismiss;

            _rawClientActions.FellowshipDismiss(weenieId);

            return true;
        }

        /// <summary>
        /// Attempt to dismiss a member from the fellowship. You must be the leader
        /// </summary>
        /// <param name="objectId">The objectId of the member you want to dismiss</param>
        /// <returns>A promise</returns>
        public Promise<FellowshipDismissResult> FellowshipDismiss(uint objectId) {
            var promise = new Promise<FellowshipDismissResult>(_log, _manager);
            promise.Name = $"FellowshipDismiss:{objectId:X8}";

            FellowshipDismiss(objectId, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to give leadership to another membership of the fellow. You must be the leader.
        /// </summary>
        /// <param name="weenieId">The weenid id of the member you want to give leadership to.</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool FellowshipGrantLeader(uint weenieId, Action<FellowshipGrantLeaderResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.NotLoggedIn, false, weenieId));
                return false;
            }

            // check if we are in a fellowship
            if (!_manager.GameState.Character.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.NotInFellow, false, weenieId));
                return false;
            }

            // check if we are the fellowship leader
            if (_manager.GameState.Character.Fellowship.LeaderId != _manager.GameState.CharacterId) {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.NotTheLeader, false, weenieId));
                return false;
            }

            // check if the fellow member exists
            if (!_manager.GameState.Character.Fellowship.Members.TryGetValue(weenieId, out FellowshipMember member)) {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.MemberDoesntExist, false, weenieId));
                return false;
            }

            EventHandler<Fellowship_FullUpdate_S2C_EventArgs> handleFellowFullUpdate = null;
            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Fellowship_FullUpdate_S2C -= handleFellowFullUpdate;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.TimedOut, false, weenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowFullUpdate = (s, e) => {
                if (e.Data.fellowship.leader == weenieId) {
                    sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.None, true, weenieId));
                }
            };

            _manager.MessageHandler.Fellowship_FullUpdate_S2C += handleFellowFullUpdate;

            _rawClientActions.FellowshipGrantLeader(weenieId);

            return true;
        }

        /// <summary>
        /// Attempt to give leadership to another membership of the fellow. You must be the leader.
        /// </summary>
        /// <param name="weenieId">The weenie id of the member you want to give leadership to.</param>
        /// <returns>A promise</returns>
        public Promise<FellowshipGrantLeaderResult> FellowshipGrantLeader(uint weenieId) {
            var promise = new Promise<FellowshipGrantLeaderResult>(_log, _manager);
            promise.Name = $"FellowshipGrantLeader:{weenieId:X8}";

            FellowshipGrantLeader(weenieId, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to quit your current fellowship.
        /// </summary>
        /// <param name="disband">Wether or not to disband the fellowship while quitting. If you specify true you must be the leader</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool FellowshipQuit(bool disband, Action<FellowshipQuitResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipQuitResult(FellowshipQuitError.NotLoggedIn, false, disband));
                return false;
            }

            // check if we are in a fellowship
            if (!_manager.GameState.Character.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipQuitResult(FellowshipQuitError.NotInFellow, false, disband));
                return false;
            }

            // if disbanding, check if we are the fellowship leader
            if (disband && _manager.GameState.Character.Fellowship.LeaderId != _manager.GameState.CharacterId) {
                sCallback?.Invoke(new FellowshipQuitResult(FellowshipQuitError.NotTheLeader, false, disband));
                return false;
            }

            EventHandler<Fellowship_Quit_S2C_EventArgs> handleFellowshipQuit = null;
            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Fellowship_Quit_S2C -= handleFellowshipQuit;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipQuitResult(FellowshipQuitError.TimedOut, false, disband) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowshipQuit = (s, e) => {
                sCallback?.Invoke(new FellowshipQuitResult(FellowshipQuitError.None, true, disband));
            };

            _manager.MessageHandler.Fellowship_Quit_S2C += handleFellowshipQuit;

            _rawClientActions.FellowshipQuit(disband);

            return true;
        }

        /// <summary>
        /// Attempt to quit your current fellowship.
        /// </summary>
        /// <param name="disband">Wether or not to disband the fellowship while quitting. If you specify true you must be the leader</param>
        /// <returns>A promise</returns>
        public Promise<FellowshipQuitResult> FellowshipQuit(bool disband) {
            var promise = new Promise<FellowshipQuitResult>(_log, _manager);
            promise.Name = $"FellowshipQuit:{disband}";

            FellowshipQuit(disband, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to recruit a member to the fellowship. The fellowship must be open (or you must be the leader).
        /// </summary>
        /// <param name="weenieId">The weenie id of the player to recruit</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool FellowshipRecruit(uint weenieId, Action<FellowshipRecruitResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.NotLoggedIn, false, weenieId));
                return false;
            }

            var fellowship = _manager.GameState.Character.Fellowship;

            var memberName = "";
            if (!_manager.GameState.WorldState.TryGetWeenie(weenieId, out Weenie foundWeenie)) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.InvalidObjectId, false, weenieId));
                return false;
            }
            else {
                memberName = foundWeenie.Name;
                // todo: check if object is within range.
            }

            // check if we are in a fellowship
            if (!fellowship.Exists) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.NotInFellow, false, weenieId));
                return false;
            }

            // check if fellowship is full
            if (fellowship.Members.Count >= Fellowship.MAX_FELLOW_COUNT) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.FellowshipIsFull, false, weenieId));
                return false;
            }

            // check if the fellow is open (or we are the leader)
            if (!(fellowship.IsOpen || fellowship.LeaderId == _manager.GameState.CharacterId)) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.NotTheLeaderOrFellowshipClosed, false, weenieId));
                return false;
            }

            // check that they aren't already a member of the fellowship
            if (fellowship.Members.TryGetValue(weenieId, out FellowshipMember value)) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.AlreadyRecruited, false, weenieId));
                return false;
            }

            // todo: this is a really long timeout... since users have up to 30s to manually respond to the recruit request...
            // not sure how we should handle this
            sCallback.Timeout = TimeSpan.FromSeconds(30);

            EventHandler<Fellowship_UpdateFellow_S2C_EventArgs> handleFellowshipUpdate = null;
            EventHandler<Communication_TextboxString_S2C_EventArgs> handleTextboxString = null;
            EventHandler<Communication_WeenieErrorWithString_S2C_EventArgs> handleWeenieErrorWithString = null;
            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Fellowship_UpdateFellow_S2C -= handleFellowshipUpdate;
                _manager.MessageHandler.Communication_TextboxString_S2C -= handleTextboxString;
                _manager.MessageHandler.Communication_WeenieErrorWithString_S2C -= handleWeenieErrorWithString;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.TimedOut, false, weenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowshipUpdate = (s, e) => {
                if (e.Data.objectId == weenieId) {
                    sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.None, true, weenieId));
                }
            };
            handleTextboxString = (s, e) => {
                if (e.Data.type == ChatMessageType.Default && (
                    e.Data.text.EndsWith($"{memberName} is already a member of a Fellowship.") ||
                    e.Data.text.EndsWith($"{memberName} is busy.") ||
                    e.Data.text.EndsWith($"{memberName} is not accepting fellowship requests.")
                )) {
                    sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.ServerError, false, weenieId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };
            handleWeenieErrorWithString = (s, e) => {
                switch (e.Data.type) {
                    case StatusMessage.FellowshipRecruitBusy:
                    case StatusMessage.FellowshipIllegalLevel:
                    case StatusMessage.YourFellowshipIsFull:
                    case StatusMessage.YouDoNotBelongToAFellowship:
                    case StatusMessage.FellowshipDeclined:
                    case StatusMessage.FellowshipIgnoringRequests:
                    case StatusMessage.FellowshipIsLocked:
                    case StatusMessage.FellowshipMaxDistanceExceeded:
                    case StatusMessage.OlthoiCannotJoinFellowship:
                    case StatusMessage.LockedFellowshipCannotRecruit:
                        sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.ServerError, false, weenieId) {
                            ErrorString = $"Server said: {e.Data.text}"
                        });
                        break;
                }
            };

            _manager.MessageHandler.Fellowship_UpdateFellow_S2C += handleFellowshipUpdate;
            _manager.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;
            _manager.MessageHandler.Communication_WeenieErrorWithString_S2C += handleWeenieErrorWithString;

            _rawClientActions.FellowshipRecruit(weenieId);

            return true;
        }

        /// <summary>
        /// Attempt to recruit a member to the fellowship. The fellowship must be open (or you must be the leader).
        /// </summary>
        /// <param name="weenieId">The weenie id of the player to recruit</param>
        /// <returns>A promise</returns>
        public Promise<FellowshipRecruitResult> FellowshipRecruit(uint weenieId) {
            var promise = new Promise<FellowshipRecruitResult>(_log, _manager);
            promise.Name = $"FellowshipRecruit:{weenieId:X8}";

            FellowshipRecruit(weenieId, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to set the openness of the fellowship. Must be the leader.
        /// </summary>
        /// <param name="open">The openness to set the fellowship to</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool FellowshipSetOpen(bool open, Action<FellowshipSetOpenResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipSetOpenResult(FellowshipSetOpenError.NotLoggedIn, false, open));
                return false;
            }

            // check if we are in a fellowship
            if (!_manager.GameState.Character.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipSetOpenResult(FellowshipSetOpenError.NotInFellow, false, open));
                return false;
            }

            // check if we are the fellowship leader
            if (_manager.GameState.Character.Fellowship.LeaderId != _manager.GameState.CharacterId) {
                sCallback?.Invoke(new FellowshipSetOpenResult(FellowshipSetOpenError.NotTheLeader, false, open));
                return false;
            }

            // check if fellowship is locked
            if (_manager.GameState.Character.Fellowship.Locked) {
                sCallback?.Invoke(new FellowshipSetOpenResult(FellowshipSetOpenError.FellowshipLocked, false, open));
                return false;
            }

            EventHandler<Communication_WeenieErrorWithString_S2C_EventArgs> handleWeenieErrorWithString = null;
            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Communication_WeenieErrorWithString_S2C -= handleWeenieErrorWithString;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipSetOpenResult(FellowshipSetOpenError.TimedOut, false, open) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleWeenieErrorWithString = (s, e) => {
                switch (e.Data.type) {
                    case StatusMessage.IsNowOpenFellowship:
                        if (open) {
                            sCallback?.Invoke(new FellowshipSetOpenResult(FellowshipSetOpenError.None, true, open));
                        }
                        break;
                    case StatusMessage.IsNowClosedFellowship:
                        if (!open) {
                            sCallback?.Invoke(new FellowshipSetOpenResult(FellowshipSetOpenError.None, true, open));
                        }
                        break;
                }
            };

            _manager.MessageHandler.Communication_WeenieErrorWithString_S2C += handleWeenieErrorWithString;

            _rawClientActions.FellowshipSetOpen(open);

            return true;
        }

        /// <summary>
        /// Attempt to set the openness of the fellowship. Must be the leader.
        /// </summary>
        /// <param name="open">The openness to set the fellowship to</param>
        /// <returns>A promise</returns>
        public Promise<FellowshipSetOpenResult> FellowshipSetOpen(bool open) {
            var promise = new Promise<FellowshipSetOpenResult>(_log, _manager);
            promise.Name = $"FellowshipSetOpen:{open}";

            FellowshipSetOpen(open, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to give a weenie to another player/npc
        /// </summary>
        /// <param name="weenieId">The weenie id of the item to give</param>
        /// <param name="targetWeenieId">The weenie id of the target</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool GiveWeenie(uint weenieId, uint targetWeenieId, Action<GiveWeenieResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new GiveWeenieResult(GiveItemError.NotLoggedIn, false, weenieId, targetWeenieId));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new GiveWeenieResult(GiveItemError.TooBusy, false, weenieId, targetWeenieId));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(weenieId);
            if (weenie == null) {
                sCallback?.Invoke(new GiveWeenieResult(GiveItemError.InvalidObject, false, weenieId, targetWeenieId));
                return false;
            }

            // target must exist
            var target = _manager.GameState.WorldState.GetWeenie(targetWeenieId);
            if (target == null) {
                sCallback?.Invoke(new GiveWeenieResult(GiveItemError.InvalidTargetObject, false, weenieId, targetWeenieId));
                return false;
            }

            // item must be in inventory / equipped
            if (!(_manager.GameState.Character.Weenie.AllItemIds.Contains(weenieId) ||
                _manager.GameState.Character.Weenie.EquipmentIds.Contains(weenieId) ||
                _manager.GameState.Character.Weenie.ContainerIds.Contains(weenieId))) {
                sCallback?.Invoke(new GiveWeenieResult(GiveItemError.ObjectMustBeInInventory, false, weenieId, targetWeenieId));
                return false;
            }

            EventHandler<Item_ServerSaysContainID_S2C_EventArgs> handleServerSaysContainId = null;
            EventHandler<Character_ServerSaysAttemptFailed_S2C_EventArgs> handleServerSaysAttemptFailed = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_ServerSaysContainID_S2C -= handleServerSaysContainId;
                _manager.MessageHandler.Character_ServerSaysAttemptFailed_S2C -= handleServerSaysAttemptFailed;
                ClearBusy();
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new GiveWeenieResult(GiveItemError.TimedOut, false, weenieId, targetWeenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleServerSaysContainId = (s, e) => {
                if (e.Data.itemID == weenieId && e.Data.containerID == targetWeenieId) {
                    sCallback?.Invoke(new GiveWeenieResult(GiveItemError.None, true, weenieId, targetWeenieId));
                }
            };
            handleServerSaysAttemptFailed = (s, e) => {
                if (e.Data.itemID == weenieId) {
                    sCallback?.Invoke(new GiveWeenieResult(GiveItemError.ServerError, false, weenieId, targetWeenieId) {
                        ErrorString = $"Server Said: {e.Data.reason}"
                    });
                }
            };

            _manager.MessageHandler.Item_ServerSaysContainID_S2C += handleServerSaysContainId;
            _manager.MessageHandler.Character_ServerSaysAttemptFailed_S2C += handleServerSaysAttemptFailed;

            _rawClientActions.GiveWeenie(weenieId, targetWeenieId);
            SetBusy(BusyAction.GivingObject);

            return true;
        }

        /// <summary>
        /// Attempt to give a weenie to another player/npc
        /// </summary>
        /// <param name="weenieId">The weenie id of the item to give</param>
        /// <param name="targetWeenieId">The weenie id of the target</param>
        /// <returns>A promise</returns>
        public Promise<GiveWeenieResult> GiveWeenie(uint weenieId, uint targetWeenieId) {
            var promise = new Promise<GiveWeenieResult>(_log, _manager);
            promise.Name = $"GiveObject:{weenieId:X8}:{targetWeenieId:X8}";

            GiveWeenie(weenieId, targetWeenieId, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to send a command to the chat window parser. Other plugins / scripts do not see
        /// these commands. It's more for things like `/ls` or `/say hello`. This is currently really
        /// dumb and will fail on unknown commands, but everything else will trigger the callback after
        /// 500ms.
        /// </summary>
        /// <param name="text">The text to send to the chat parser</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool InvokeChatParser(string text, Action<InvokeChatParserResult> callback) {
            // todo: probably split this up into multiple chatbox actions like Lifestone() // Say()
            var sCallback = CreateCallback(callback);
            sCallback.Timeout = TimeSpan.FromMilliseconds(500);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new InvokeChatParserResult(InvokeChatParserError.NotLoggedIn, false, text));
                return false;
            }

            EventHandler<Communication_TextboxString_S2C_EventArgs> handleTextboxString = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Communication_TextboxString_S2C -= handleTextboxString;
            });

            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new InvokeChatParserResult(InvokeChatParserError.None, true, text));
            });

            handleTextboxString = (s, e) => {
                if (e.Data.text.StartsWith("Unknown command: ")) {
                    sCallback?.Invoke(new InvokeChatParserResult(InvokeChatParserError.UnknownCommand, false, text));
                }
            };

            _manager.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;

            _rawClientActions.InvokeChatParser(text);

            return true;
        }

        /// <summary>
        /// Attempt to send a command to the chat window parser. Other plugins / scripts do not see
        /// these commands. It's more for things like `/ls` or `/say hello`. This is currently really
        /// dumb and will fail on unknown commands, but everything else will trigger the callback after
        /// 500ms.
        /// </summary>
        /// <param name="text">The text to send to the chat parser</param>
        /// <returns>A promise</returns>
        public Promise<InvokeChatParserResult> InvokeChatParser(string text) {
            var promise = new Promise<InvokeChatParserResult>(_log, _manager);
            promise.Name = $"InvokeChatParser:{text}";

            InvokeChatParser(text, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to log out the character
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool Logout(Action<LogoutResult> callback) {
            var sCallback = CreateCallback(callback);
            sCallback.Timeout = TimeSpan.FromSeconds(15);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new LogoutResult(LogoutError.NotLoggedIn, false));
                return false;
            }

            EventHandler<Login_LogOffCharacter_S2C_EventArgs> handleLogOffCharacter = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Login_LogOffCharacter_S2C -= handleLogOffCharacter;
                ClearBusy();
            });

            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new LogoutResult(LogoutError.TimedOut, false));
            });

            handleLogOffCharacter = (s, e) => {
                sCallback?.Invoke(new LogoutResult(LogoutError.None, true));
            };

            _manager.MessageHandler.Login_LogOffCharacter_S2C += handleLogOffCharacter;

            _rawClientActions.Logout();
            SetBusy(BusyAction.LoggingOut);

            return true;
        }

        /// <summary>
        /// Attempt to log out the character
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<LogoutResult> Logout() {
            var promise = new Promise<LogoutResult>(_log, _manager);
            promise.Name = $"Logout";

            Logout((res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to move a weenie to a weenie container.
        /// </summary>
        /// <param name="weenieId">The id of the item to move</param>
        /// <param name="containerWeenieId">The id of the container to move the item to</param>
        /// <param name="slot">The slot in the container to place the item. Slot 0 is the first slot.</param>
        /// <param name="stack">Wether or not to attempt to merge a stacked item with an existing stack in the container</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool MoveWeenie(uint weenieId, uint containerWeenieId, uint slot, bool stack, Action<MoveWeenieResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new MoveWeenieResult(MoveItemError.NotLoggedIn, false, weenieId, containerWeenieId, slot, stack));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new MoveWeenieResult(MoveItemError.TooBusy, false, weenieId, containerWeenieId, slot, stack));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(weenieId);
            if (weenie == null) {
                sCallback?.Invoke(new MoveWeenieResult(MoveItemError.InvalidObject, false, weenieId, containerWeenieId, slot, stack));
                return false;
            }

            // target must exist
            var target = _manager.GameState.WorldState.GetWeenie(containerWeenieId);
            if (target == null) {
                sCallback?.Invoke(new MoveWeenieResult(MoveItemError.InvalidTargetContainer, false, weenieId, containerWeenieId, slot, stack));
                return false;
            }

            EventHandler<Item_ServerSaysContainID_S2C_EventArgs> handleServerSaysContainId = null;
            EventHandler<Character_ServerSaysAttemptFailed_S2C_EventArgs> handleServerSaysAttemptFailed = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_ServerSaysContainID_S2C -= handleServerSaysContainId;
                _manager.MessageHandler.Character_ServerSaysAttemptFailed_S2C -= handleServerSaysAttemptFailed;
                ClearBusy();
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new MoveWeenieResult(MoveItemError.TimedOut, false, weenieId, containerWeenieId, slot, stack) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleServerSaysContainId = (s, e) => {
                if (e.Data.itemID == weenieId && e.Data.containerID == containerWeenieId) {
                    sCallback?.Invoke(new MoveWeenieResult(MoveItemError.None, true, weenieId, containerWeenieId, slot, stack));
                }
            };
            handleServerSaysAttemptFailed = (s, e) => {
                if (e.Data.itemID == weenieId) {
                    sCallback?.Invoke(new MoveWeenieResult(MoveItemError.ServerError, false, weenieId, containerWeenieId, slot, stack) {
                        ErrorString = $"Server Said: {e.Data.reason}"
                    });
                }
            };

            _manager.MessageHandler.Item_ServerSaysContainID_S2C += handleServerSaysContainId;
            _manager.MessageHandler.Character_ServerSaysAttemptFailed_S2C += handleServerSaysAttemptFailed;

            _rawClientActions.MoveWeenie(weenieId, containerWeenieId, slot, stack);
            SetBusy(BusyAction.MovingObject);

            return true;
        }

        /// <summary>
        /// Attempt to move an item to another container.
        /// </summary>
        /// <param name="weenieId">The id of the item to move</param>
        /// <param name="containerWeenieId">The id of the container to move the item to</param>
        /// <param name="slot">The slot in the container to place the item. Slot 0 is the first slot.</param>
        /// <param name="stack">Wether or not to attempt to merge a stacked item with an existing stack in the container</param>
        /// <returns>A promise</returns>
        public Promise<MoveWeenieResult> MoveWeenie(uint weenieId, uint containerWeenieId, uint slot, bool stack) {
            var promise = new Promise<MoveWeenieResult>(_log, _manager);
            promise.Name = $"MoveObject:{weenieId:X8}:{containerWeenieId:X8}:{slot}:{stack}";

            MoveWeenie(weenieId, containerWeenieId, slot, stack, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Request assessment data for a weenie
        /// </summary>
        /// <param name="weenieId">The id of the weenie to request assessment data for</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool Appraise(uint weenieId, Action<AppraiseResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new AppraiseResult(RequestIdError.NotLoggedIn, false, weenieId));
                return false;
            }

            var weenie = _manager.GameState.WorldState.GetWeenie(weenieId);

            // item must exist
            if (weenie == null) {
                sCallback?.Invoke(new AppraiseResult(RequestIdError.InvalidObject, false, weenieId));
                return false;
            }

            EventHandler<Item_SetAppraiseInfo_S2C_EventArgs> handleSetAppraiseInfo = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_SetAppraiseInfo_S2C -= handleSetAppraiseInfo;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new AppraiseResult(RequestIdError.TimedOut, false, weenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleSetAppraiseInfo = (s, e) => {
                if (e.Data.objectID == weenieId) {
                    if (e.Data.success) {
                        sCallback?.Invoke(new AppraiseResult(RequestIdError.None, true, weenieId));
                    }
                    else {
                        sCallback?.Invoke(new AppraiseResult(RequestIdError.ServerError, false, weenieId));
                    }
                }
            };

            _manager.MessageHandler.Item_SetAppraiseInfo_S2C += handleSetAppraiseInfo;

            return true;
        }

        /// <summary>
        /// Request assessment data for a weenie
        /// </summary>
        /// <param name="weenieId">The id of the weenie to request assessment data for</param>
        /// <returns>A promise</returns>
        public Promise<AppraiseResult> Appraise(uint weenieId) {
            var promise = new Promise<AppraiseResult>(_log, _manager);
            promise.Name = $"RequestId:{weenieId:X8}";

            Appraise(weenieId, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Adds a salvageable weenie to the salvage panel.
        /// </summary>
        /// <param name="weenieId">The id of the item to add to the salvage panel</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool SalvagePanelAdd(uint weenieId, Action<SalvagePanelAddResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.NotLoggedIn, false, weenieId));
                return false;
            }

            // must have ust
            var ust = _manager.GameState.Character.Weenie.AllItems.Where(w => w.ClassId == 20646).FirstOrDefault();
            if (ust == null) {
                sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.NoUst, false, weenieId));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(weenieId);
            if (weenie == null) {
                sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.InvalidObject, false, weenieId));
                return false;
            }

            // item must be salvageable
            if (weenie.Material == 0) {
                sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.UnsalvageableItem, false, weenieId));
                return false;
            }

            // we dont really verify this, since its client side only...
            _rawClientActions.SalvagePanelAdd(weenieId);
            sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.None, true, weenieId));

            return true;
        }

        /// <summary>
        /// Adds a salvageable weenie to the salvage panel.
        /// </summary>
        /// <param name="weenieId">The id of the item to add to the salvage panel</param>
        /// <returns>A promise</returns>
        public Promise<SalvagePanelAddResult> SalvagePanelAdd(uint weenieId) {
            var promise = new Promise<SalvagePanelAddResult>(_log, _manager);
            promise.Name = $"SalvagePanelAdd:{weenieId:X8}";

            SalvagePanelAdd(weenieId, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Salvages the weenie in the salvage panel
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool SalvagePanelSalvage(Action<SalvagePanelSalvageResult> callback) {
            var sCallback = CreateCallback(callback);
            var salvagedIds = new List<uint>();
            var awaitingItemDestroy = new List<uint>();

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new SalvagePanelSalvageResult(SalvagePanelSalvageError.NotLoggedIn, false, salvagedIds));
                return false;
            }

            // must have ust
            var usts = _manager.GameState.Character.Weenie.AllItems.Where(w => w.ClassId == 20646);
            if (usts.Count() == 0) {
                sCallback?.Invoke(new SalvagePanelSalvageResult(SalvagePanelSalvageError.NoUst, false, salvagedIds));
                return false;
            }

            EventHandler<Inventory_CreateTinkeringTool_C2S_EventArgs> handleCreateTinkeringTool = null;
            EventHandler<Item_ServerSaysRemove_S2C_EventArgs> handleServerSaysRemove = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Inventory_CreateTinkeringTool_C2S -= handleCreateTinkeringTool;
                _manager.MessageHandler.Item_ServerSaysRemove_S2C -= handleServerSaysRemove;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new SalvagePanelSalvageResult(SalvagePanelSalvageError.TimedOut, false, salvagedIds) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleCreateTinkeringTool = (s, e) => {
                if (usts.Any(w => w.Id == e.Data.toolID)) {
                    salvagedIds.AddRange(e.Data.items.items);
                    awaitingItemDestroy.AddRange(e.Data.items.items);
                }
            };

            handleServerSaysRemove = (s, e) => {
                awaitingItemDestroy.Remove(e.Data.objectID);

                if (awaitingItemDestroy.Count == 0) {
                    sCallback?.Invoke(new SalvagePanelSalvageResult(SalvagePanelSalvageError.None, true, salvagedIds));
                }
            };

            _manager.MessageHandler.Inventory_CreateTinkeringTool_C2S += handleCreateTinkeringTool;
            _manager.MessageHandler.Item_ServerSaysRemove_S2C += handleServerSaysRemove;

            _rawClientActions.SalvagePanelSalvage();

            return true;
        }

        /// <summary>
        /// Salvages the weenie in the salvage panel
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<SalvagePanelSalvageResult> SalvagePanelSalvage() {
            var promise = new Promise<SalvagePanelSalvageResult>(_log, _manager);
            promise.Name = $"SalvagePanelSalvage";

            SalvagePanelSalvage((res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Select a weenie. This call is client side, nothing gets sent to the server.
        /// </summary>
        /// <param name="weenieId">The id of the object to select</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool SelectWeenie(uint weenieId, Action<SelectWeenieResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new SelectWeenieResult(SelectObjectError.NotLoggedIn, false, weenieId));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(weenieId);
            if (weenie == null) {
                sCallback?.Invoke(new SelectWeenieResult(SelectObjectError.InvalidObject, false, weenieId));
                return false;
            }

            _rawClientActions.SelectWeenie(weenieId);
            sCallback?.Invoke(new SelectWeenieResult(SelectObjectError.None, true, weenieId));

            return true;
        }

        /// <summary>
        /// Select a weenie. This call is client side, nothing gets sent to the server.
        /// </summary>
        /// <param name="weenieId">The id of the object to select</param>
        /// <returns>A promise</returns>
        public Promise<SelectWeenieResult> SelectWeenie(uint weenieId) {
            var promise = new Promise<SelectWeenieResult>(_log, _manager);
            promise.Name = $"SelectObject:{weenieId:X8}";

            SelectWeenie(weenieId, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Attempt to use the specified weenie
        /// </summary>
        /// <param name="weenieId">The id of the object to use</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool UseWeenie(uint weenieId, Action<UseWeenietResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new UseWeenietResult(UseObjectError.NotLoggedIn, false, weenieId));
                return false;
            }

            // todo: we need to check if we are initiating movement towards the object, and increase the timeout accordingly
            sCallback.Timeout = TimeSpan.FromSeconds(10);

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new UseWeenietResult(UseObjectError.TooBusy, false, weenieId));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(weenieId);
            if (weenie == null) {
                sCallback?.Invoke(new UseWeenietResult(UseObjectError.InvalidObject, false, weenieId));
                return false;
            }

            EventHandler<Item_UseDone_S2C_EventArgs> handleUseDone = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_UseDone_S2C -= handleUseDone;
                ClearBusy();
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new UseWeenietResult(UseObjectError.TimedOut, false, weenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleUseDone = (s, e) => {
                switch (e.Data.failureType) {
                    case StatusMessage.None:
                        sCallback?.Invoke(new UseWeenietResult(UseObjectError.None, true, weenieId));
                        break;

                    case StatusMessage.YoureTooBusy:
                        sCallback?.Invoke(new UseWeenietResult(UseObjectError.TooBusy, false, weenieId));
                        break;

                    default:
                        sCallback?.Invoke(new UseWeenietResult(UseObjectError.ServerError, false, weenieId) {
                            ErrorString = $"Server Said: {e.Data.failureType}"
                        });
                        break;
                }
            };

            _manager.MessageHandler.Item_UseDone_S2C += handleUseDone;

            _rawClientActions.UseWeenie(weenieId);
            SetBusy(BusyAction.UsingItem);

            return true;
        }

        /// <summary>
        /// Attempt to use the specified object
        /// </summary>
        /// <param name="weenieId">The id of the weenie to use</param>
        /// <returns>A promise</returns>
        public Promise<UseWeenietResult> UseWeenie(uint weenieId) {
            var promise = new Promise<UseWeenietResult>(_log, _manager);
            promise.Name = $"UseObject:{weenieId:X8}";

            UseWeenie(weenieId, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Enable / disable autorunning
        /// </summary>
        /// <param name="enabled">Wether to enable or not</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool SetAutorun(bool enabled, Action<SetAutorunResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new SetAutorunResult(SetAutorunError.NotLoggedIn, false, enabled));
                return false;
            }

            EventHandler<Movement_SetObjectMovement_S2C_EventArgs> handleSetObjectMovement = null;
            EventHandler<Movement_PositionAndMovementEvent_S2C_EventArgs> handlePositionAndMovement = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Movement_SetObjectMovement_S2C += handleSetObjectMovement;
                _manager.MessageHandler.Movement_PositionAndMovementEvent_S2C += handlePositionAndMovement;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new SetAutorunResult(SetAutorunError.TimedOut, false, enabled) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleSetObjectMovement = (s, e) => {
                if (e.Data.objectID == _manager.GameState.CharacterId && e.Data.movementData.state.forwardCommand == UBCommon.Enums.MovementCommand.RunForward) {
                    sCallback?.Invoke(new SetAutorunResult(SetAutorunError.None, true, enabled));
                }
            };
            handlePositionAndMovement = (s, e) => {
                if (e.Data.objectID == _manager.GameState.CharacterId && e.Data.movementData.state.forwardCommand == UBCommon.Enums.MovementCommand.RunForward) {
                    sCallback?.Invoke(new SetAutorunResult(SetAutorunError.None, true, enabled));
                }
            };

            _manager.MessageHandler.Movement_SetObjectMovement_S2C += handleSetObjectMovement;
            _manager.MessageHandler.Movement_PositionAndMovementEvent_S2C += handlePositionAndMovement;

            _rawClientActions.SetAutorun(enabled);

            return true;
        }

        /// <summary>
        /// Enable / disable autorunning
        /// </summary>
        /// <param name="enabled">Wether to enable or not</param>
        /// <returns>A promise</returns>
        public Promise<SetAutorunResult> SetAutorun(bool enabled) {
            var promise = new Promise<SetAutorunResult>(_log, _manager);
            promise.Name = $"SetAutorun:{enabled}";

            SetAutorun(enabled, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Mark the current trade as accepted.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool TradeAccept(Action<TradeAcceptResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new TradeAcceptResult(TradeAcceptError.NotLoggedIn, false));
                return false;
            }

            // must be trading
            if (!_manager.GameState.Character.Trade.IsOpen) {
                sCallback?.Invoke(new TradeAcceptResult(TradeAcceptError.NoTradePartner, false));
                return false;
            }

            EventHandler<Trade_AcceptTrade_S2C_EventArgs> handleAcceptTrade = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Trade_AcceptTrade_S2C -= handleAcceptTrade;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new TradeAcceptResult(TradeAcceptError.TimedOut, false) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleAcceptTrade = (s, e) => {
                if (e.Data.sourceID == _manager.GameState.CharacterId) {
                    sCallback?.Invoke(new TradeAcceptResult(TradeAcceptError.None, true));
                }
            };

            _manager.MessageHandler.Trade_AcceptTrade_S2C += handleAcceptTrade;

            _rawClientActions.TradeAccept();

            return true;
        }

        /// <summary>
        /// Mark the current trade as accepted.
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<TradeAcceptResult> TradeAccept() {
            var promise = new Promise<TradeAcceptResult>(_log, _manager);
            promise.Name = $"TradeAccept";

            TradeAccept((res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Adds the specified weenie id to your side of the trade window
        /// </summary>
        /// <param name="weenieId">The id of the weenie to add</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool TradeAdd(uint weenieId, Action<TradeAddResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new TradeAddResult(TradeAddError.NotLoggedIn, false, weenieId));
                return false;
            }

            // must be trading
            if (!_manager.GameState.Character.Trade.IsOpen) {
                sCallback?.Invoke(new TradeAddResult(TradeAddError.NoTradePartner, false, weenieId));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(weenieId);
            if (weenie == null) {
                sCallback?.Invoke(new TradeAddResult(TradeAddError.InvalidObject, false, weenieId));
                return false;
            }

            // todo: check to make sure we can trade the weenie

            EventHandler<Trade_AddToTrade_S2C_EventArgs> handleAddToTrade = null;
            EventHandler<Trade_TradeFailure_S2C_EventArgs> handleTradeAddFailure = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Trade_AddToTrade_S2C -= handleAddToTrade;
                _manager.MessageHandler.Trade_TradeFailure_S2C -= handleTradeAddFailure;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new TradeAddResult(TradeAddError.TimedOut, false, weenieId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleAddToTrade = (s, e) => {
                if (e.Data.side == UBCommon.Enums.TradeSide.Self && e.Data.itemID == weenieId) {
                    sCallback?.Invoke(new TradeAddResult(TradeAddError.None, true, weenieId));
                }
            };
            handleTradeAddFailure = (s, e) => {
                if (e.Data.itemID == weenieId) {
                    sCallback?.Invoke(new TradeAddResult(TradeAddError.ServerError, false, weenieId) {
                        ErrorString = $"Server said: {e.Data.reason}"
                    });
                }
            };

            _manager.MessageHandler.Trade_AddToTrade_S2C += handleAddToTrade;
            _manager.MessageHandler.Trade_TradeFailure_S2C += handleTradeAddFailure;

            _rawClientActions.TradeAdd(weenieId);

            return true;
        }

        /// <summary>
        /// Adds the specified weenie id to your side of the trade window
        /// </summary>
        /// <param name="weenieId">The id of the weenie to add</param>
        /// <returns>A promise</returns>
        public Promise<TradeAddResult> TradeAdd(uint weenieId) {
            var promise = new Promise<TradeAddResult>(_log, _manager);
            promise.Name = $"TradeAdd:{weenieId:X8}";

            TradeAdd(weenieId, (res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Decline the current trade. This does not end the trade, just removes acceptance.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool TradeDecline(Action<TradeDeclineResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new TradeDeclineResult(TradeDeclineError.NotLoggedIn, false));
                return false;
            }

            // must be trading
            if (!_manager.GameState.Character.Trade.IsOpen) {
                sCallback?.Invoke(new TradeDeclineResult(TradeDeclineError.NoTradePartner, false));
                return false;
            }

            EventHandler<Trade_DeclineTrade_S2C_EventArgs> handleDeclineTrade = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Trade_DeclineTrade_S2C += handleDeclineTrade;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new TradeDeclineResult(TradeDeclineError.TimedOut, false) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleDeclineTrade = (s, e) => {
                if (e.Data.sourceID == _manager.GameState.CharacterId) {
                    sCallback?.Invoke(new TradeDeclineResult(TradeDeclineError.None, true));
                }
            };

            _manager.MessageHandler.Trade_DeclineTrade_S2C += handleDeclineTrade;

            _rawClientActions.TradeDecline();

            return true;
        }

        /// <summary>
        /// Decline the current trade. This does not end the trade, just removes acceptance.
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<TradeDeclineResult> TradeDecline() {
            var promise = new Promise<TradeDeclineResult>(_log, _manager);
            promise.Name = $"TradeDecline";

            TradeDecline((res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Ends the current trade.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool TradeEnd(Action<TradeEndResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new TradeEndResult(TradeEndError.NotLoggedIn, false));
                return false;
            }

            // must be trading
            if (!_manager.GameState.Character.Trade.IsOpen) {
                sCallback?.Invoke(new TradeEndResult(TradeEndError.NoTradePartner, false));
                return false;
            }

            EventHandler<Trade_CloseTrade_S2C_EventArgs> handleCloseTrade = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Trade_CloseTrade_S2C -= handleCloseTrade;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new TradeEndResult(TradeEndError.TimedOut, false) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleCloseTrade = (s, e) => {
                sCallback?.Invoke(new TradeEndResult(TradeEndError.None, true));
            };

            _manager.MessageHandler.Trade_CloseTrade_S2C += handleCloseTrade;

            _rawClientActions.TradeEnd();

            return true;
        }

        /// <summary>
        /// Ends the current trade.
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<TradeEndResult> TradeEnd() {
            var promise = new Promise<TradeEndResult>(_log, _manager);
            promise.Name = $"TradeEnd";

            TradeEnd((res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }

        /// <summary>
        /// Reset the current trade window. Clears all trade items and acceptance on both sides.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool TradeReset(Action<TradeResetResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.State == ClientState.In_Game) {
                sCallback?.Invoke(new TradeEndResult(TradeEndError.NotLoggedIn, false));
                return false;
            }

            // must be trading
            if (!_manager.GameState.Character.Trade.IsOpen) {
                sCallback?.Invoke(new TradeResetResult(TradeResetError.NoTradePartner, false));
                return false;
            }

            EventHandler<Trade_ResetTrade_S2C_EventArgs> handleResetTrade = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Trade_ResetTrade_S2C -= handleResetTrade;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new TradeResetResult(TradeResetError.TimedOut, false) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleResetTrade = (s, e) => {
                if (e.Data.sourceID == _manager.GameState.CharacterId) {
                    sCallback?.Invoke(new TradeResetResult(TradeResetError.None, true));
                }
            };

            _manager.MessageHandler.Trade_ResetTrade_S2C += handleResetTrade;

            _rawClientActions.TradeReset();

            return true;
        }

        /// <summary>
        /// Reset the current trade window. Clears all trade items and acceptance on both sides.
        /// </summary>
        /// <returns>A promise</returns>
        public Promise<TradeResetResult> TradeReset() {
            var promise = new Promise<TradeResetResult>(_log, _manager);
            promise.Name = $"TradeReset";

            TradeReset((res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);
                }
                catch (Exception ex) { _log.Log(ex); }
            });

            return promise;
        }
    }
}
