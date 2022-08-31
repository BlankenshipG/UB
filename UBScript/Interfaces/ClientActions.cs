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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new AddAttributeExperienceResult(AddAttributeExperienceError.NotLoggedIn, false, attributeId, experienceToSpend));
                return false;
            }

            var attribute = _manager.GameState.CharacterState.Weenie.Attributes[attributeId];
            var attributeXPTable = _portalDat.XpTable.AttributeXpList;

            // make sure we have enough unassigned experience
            if (experienceToSpend > _manager.GameState.CharacterState.Weenie.Value(Int64PropertyID.AvailableExperience)) {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.NotLoggedIn, false, skillId, experienceToSpend));
                return false;
            }

            var skill = _manager.GameState.CharacterState.Weenie.Skills[skillId];

            // make sure this skill is at least trained
            if (skill.Training < SkillTrainingType.Trained) {
                sCallback?.Invoke(new AddSkillExperienceResult(AddSkillExperienceError.NotTrained, false, skillId, experienceToSpend));
                return false;
            }

            // make sure we have enough unassigned experience
            if (experienceToSpend > _manager.GameState.CharacterState.Weenie.Value(Int64PropertyID.AvailableExperience)) {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new AddVitalExperienceResult(AddVitalExperienceError.NotLoggedIn, false, vitalId, experienceToSpend));
                return false;
            }

            var vital = _manager.GameState.CharacterState.Weenie.Vitals[vitalId];

            // make sure we have enough unassigned experience
            if (experienceToSpend > _manager.GameState.CharacterState.Weenie.Value(Int64PropertyID.AvailableExperience)) {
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
        /// Attempt to use one item on another.
        /// </summary>
        /// <param name="sourceObjectId">source item id</param>
        /// <param name="targetObjectId">target item id</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool ApplyObject(uint sourceObjectId, uint targetObjectId, Action<ApplyItemResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.NotLoggedIn, false, sourceObjectId, targetObjectId));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.TooBusy, false, sourceObjectId, targetObjectId));
                return false;
            }

            // can't use item on itself
            if (sourceObjectId == targetObjectId) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.CantUseOnItself, false, sourceObjectId, targetObjectId));
                return false;
            }


            // source item must exist
            var sourceWeenie = _manager.GameState.WorldState.GetWeenie(sourceObjectId);
            if (sourceWeenie == null) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.InvalidSourceItem, false, sourceObjectId, targetObjectId));
                return false;
            }

            // target item must exist
            var targetWeenie = _manager.GameState.WorldState.GetWeenie(targetObjectId);
            if (targetWeenie == null) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.InvalidTargetItem, false, sourceObjectId, targetObjectId));
                return false;
            }

            // todo: check item use types so we can short circuit before we call to server if they are not compatible

            var inventoryIds = _manager.GameState.CharacterState.Weenie.AllItemIds;

            // sourceItem must be in inventory
            var foundSourceInInventory = inventoryIds.Contains(sourceObjectId);

            if (!foundSourceInInventory) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.SourceItemNotInInventory, false, sourceObjectId, targetObjectId));
                return false;
            }

            // target must be in inventory / landscape
            bool foundTargetInInventoryOrLandscape = inventoryIds.Contains(targetObjectId) || _manager.GameState.WorldState.Weenies.ContainsKey(targetObjectId);

            if (!foundTargetInInventoryOrLandscape) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.TargetItemNotInInventoryOrLandscape, false, sourceObjectId, targetObjectId));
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
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.TimedOut, false, sourceObjectId, targetObjectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleUseDone = (s, e) => {
                switch (e.Data.failureType) {
                    case StatusMessage.None:
                        sCallback?.Invoke(new ApplyItemResult(ApplyItemError.None, true, sourceObjectId, targetObjectId));
                        break;

                    case StatusMessage.YouHaveBeenInPKBattleTooRecently:
                        sCallback?.Invoke(new ApplyItemResult(ApplyItemError.YouHaveBeenInPKBattleTooRecently, false, sourceObjectId, targetObjectId));
                        break;

                    case StatusMessage.TradeItemBeingTraded:
                        sCallback?.Invoke(new ApplyItemResult(ApplyItemError.ItemBeingTraded, false, sourceObjectId, targetObjectId));
                        break;

                    case StatusMessage.YoureTooBusy:
                        sCallback?.Invoke(new ApplyItemResult(ApplyItemError.TooBusy, false, sourceObjectId, targetObjectId));
                        break;

                    case StatusMessage.YouDoNotPassCraftingRequirements:
                        sCallback?.Invoke(new ApplyItemResult(ApplyItemError.YouDoNotPassCraftingRequirements, false, sourceObjectId, targetObjectId));
                        break;

                    default:
                        sCallback?.Invoke(new ApplyItemResult(ApplyItemError.ServerError, false, sourceObjectId, targetObjectId) {
                            ErrorString = $"Server Said: {e.Data.failureType}"
                        });
                        break;
                }
            };

            handleTextboxString = (s, e) => {
                if (e.Data.type == ChatMessageType.Default && Regex.IsMatch(e.Data.text, $"You must (wield|contain) the .* to use it\\.")) {
                    sCallback?.Invoke(new ApplyItemResult(ApplyItemError.ServerError, false, sourceObjectId, targetObjectId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
                else if (e.Data.type == ChatMessageType.Craft && Regex.IsMatch(e.Data.text, $"The .* cannot be combined with itself\\.")) {
                    sCallback?.Invoke(new ApplyItemResult(ApplyItemError.CantUseOnItself, false, sourceObjectId, targetObjectId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
                else if (e.Data.type == ChatMessageType.Craft && Regex.IsMatch(e.Data.text, $"The .* cannot be used on the .*\\.")) {
                    sCallback?.Invoke(new ApplyItemResult(ApplyItemError.ServerError, false, sourceObjectId, targetObjectId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };

            handleTransientString = (s, e) => {
                if (Regex.IsMatch(e.Data.text, "Cannot use the .* with the .*")) {
                    sCallback?.Invoke(new ApplyItemResult(ApplyItemError.ServerError, false, sourceObjectId, targetObjectId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };

            _manager.MessageHandler.Item_UseDone_S2C += handleUseDone;
            _manager.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;
            _manager.MessageHandler.Communication_TransientString_S2C += handleTransientString;

            _rawClientActions.ApplyObject(sourceObjectId, targetObjectId);
            SetBusy(BusyAction.Crafting);

            return true;
        }

        /// <summary>
        /// Attempt to use one item on another.
        /// </summary>
        /// <param name="sourceObjectId">source item id</param>
        /// <param name="targetObjectId">target item id</param>
        /// <returns>A promise</returns>
        public Promise<ApplyItemResult> ApplyObject(uint sourceObjectId, uint targetObjectId) {
            var promise = new Promise<ApplyItemResult>(_log, _manager);
            promise.Name = $"ApplyItem:{sourceObjectId:X8}:{targetObjectId:X8}";

            ApplyObject(sourceObjectId, targetObjectId, (res) => {
                if (res.Success)
                    promise.Resolve(res);
                else
                    promise.Reject(res);
            });

            return promise;
        }

        /// <summary>
        /// Attempt to wield an item (weapons / armor). The item must be in your inventory or the landscape.
        /// </summary>
        /// <param name="objectId">the item id to wield</param>
        /// <param name="slot">The slot to place this item in. -1 for auto</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool AutoWield(uint objectId, int slot, Action<AutoWieldItemResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.NotLoggedIn, false, objectId));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.TooBusy, false, objectId));
                return false;
            }

            var weenie = _manager.GameState.WorldState.GetWeenie(objectId);

            // object must exist
            if (weenie == null) {
                sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.InvalidItem, false, objectId));
                return false;
            }

            // check if item is already wielded
            if (weenie.Value(IntPropertyID.CurrentWieldedLocation) != 0) {
                sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.ItemAlreadyWielded, false, objectId));
                return false;
            }

            // objectId must be in inventory or landscape
            bool foundInInventory = _manager.GameState.CharacterState.Weenie.AllItemIds.Contains(objectId);
            bool foundInLandscape = _manager.GameState.WorldState.Weenies.ContainsKey(objectId);

            if (!foundInInventory && !foundInLandscape) {
                sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.ItemNotInInventoryOrLandscape, false, objectId));
                return false;
            }

            // must be in peace mode if object is in landscape
            if (foundInLandscape) {
                // update timeout so we have time to run over there
                sCallback.Timeout = TimeSpan.FromSeconds(10);
                if (_manager.GameState.CharacterState.Weenie.CombatMode != UBCommon.Enums.CombatMode.NonCombat) {
                    sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.CannotPickThatUpWhileNotAtPeace, false, objectId));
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
                sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.TimedOut, false, objectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleWearItem = (s, e) => {
                if (e.Data.itemID == objectId) {
                    sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.None, true, objectId));
                }
            };

            handleUseDone = (s, e) => {
                switch (e.Data.failureType) {
                    case StatusMessage.None:
                        sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.ServerError, false, objectId));
                        break;

                    case StatusMessage.Stuck:
                        sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.YouCantPickThatUp, false, objectId));
                        break;

                    case StatusMessage.InvalidInventoryLocation:
                        sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.InvalidInventoryLocation, false, objectId));
                        break;

                    default:
                        sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.ServerError, false, objectId) {
                            ErrorString = $"Server Said: {e.Data.failureType}"
                        });
                        break;
                }
            };

            handleTransientString = (s, e) => {
                if (e.Data.text.Equals("Item not found!")) {
                    sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.InvalidItem, false, objectId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
                else if (e.Data.text.Equals("You are too encumbered to carry that!")) {
                    sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.TooEncumbered, false, objectId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
                else if (e.Data.text.Equals("Cannot pick that up and wield it while not at peace!")) {
                    sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.CannotPickThatUpWhileNotAtPeace, false, objectId) {
                        ErrorString = $"Server said: {e.Data.text}"
                    });
                }
            };

            _manager.MessageHandler.Item_UseDone_S2C += handleUseDone;
            _manager.MessageHandler.Communication_TransientString_S2C += handleTransientString;
            _manager.MessageHandler.Item_WearItem_S2C += handleWearItem;

            _rawClientActions.AutoWield(objectId, slot);
            SetBusy(BusyAction.Wielding);

            return true;
        }

        /// <summary>
        /// Attempt to wield an item (weapons / armor). The item must be in your inventory or the landscape.
        /// </summary>
        /// <param name="objectId">the item id to wield</param>
        /// <param name="slot">The slot to place this item in. -1 for auto</param>
        /// <returns>A promise.</returns>
        public Promise<AutoWieldItemResult> AutoWield(uint objectId, int slot = -1) {
            var promise = new Promise<AutoWieldItemResult>(_log, _manager);
            promise.Name = $"AutoWield:{objectId:X8}:{slot}";

            AutoWield(objectId, slot, (res) => {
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
        /// <param name="targetId">TargetId to cast on (if none use 0)</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool CastSpell(uint spellId, uint targetId, Action<CastSpellResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new CastSpellResult(CastSpellError.NotLoggedIn, false, spellId, targetId));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new CastSpellResult(CastSpellError.TooBusy, false, spellId, targetId));
                return false;
            }

            // check combat mode
            if (_manager.GameState.CharacterState.Weenie.CombatMode != UBCommon.Enums.CombatMode.Magic) {
                sCallback?.Invoke(new CastSpellResult(CastSpellError.NotInMagicCombatState, false, spellId, targetId));
                return false;
            }

            // todo: check if jumping

            // make sure this spell is valid // known // we have components
            if (!_manager.GameState.CharacterState.SpellBook.TryGetSpell(spellId, out Spell spell)) {
                if (!spell.IsKnown()) {
                    sCallback?.Invoke(new CastSpellResult(CastSpellError.YouDontKnowThatSpell, false, spellId, targetId));
                    return false;
                }
                if (!spell.HasComponents(out IEnumerable<SpellComponent> missingComponents)) {
                    sCallback?.Invoke(new CastSpellResult(CastSpellError.MissingComponents, false, spellId, targetId) {
                        ErrorString = $"Missing Components: {string.Join(", ", missingComponents.Select(c => c.Name).ToArray())}"
                    });
                    return false;
                }
            }
            else {
                sCallback?.Invoke(new CastSpellResult(CastSpellError.UnknownSpellId, false, spellId, targetId));
                return false;
            }

            EventHandler<Item_UseDone_S2C_EventArgs> handleUseDone = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_UseDone_S2C -= handleUseDone;
                ClearBusy();
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new CastSpellResult(CastSpellError.TimedOut, false, spellId, targetId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleUseDone = (s, e) => {
                switch (e.Data.failureType) {
                    case StatusMessage.YoureTooBusy:
                        sCallback?.Invoke(new CastSpellResult(CastSpellError.TooBusy, false, spellId, targetId));
                        break;

                    case StatusMessage.YourSpellFizzled:
                        sCallback?.Invoke(new CastSpellResult(CastSpellError.Fizzled, false, spellId, targetId));
                        break;

                    case StatusMessage.None:
                        // todo: need animation queue to make sure we have finished the casting animation
                        sCallback?.InvokeAfter(TimeSpan.FromMilliseconds(350), new CastSpellResult(CastSpellError.None, true, spellId, targetId));
                        break;

                    default:
                        sCallback?.Invoke(new CastSpellResult(CastSpellError.ServerError, false, spellId, targetId) {
                            ErrorString = $"Server Said: {e.Data.failureType}"
                        });
                        break;
                }
            };

            _manager.MessageHandler.Item_UseDone_S2C += handleUseDone;

            _rawClientActions.CastSpell(spellId, targetId);
            SetBusy(BusyAction.SpellCasting);

            return true;
        }

        /// <summary>
        /// Attempt to cast a spell by id. If this is an untargeted spell, set targetId to 0.
        /// </summary>
        /// <param name="spellId">SpellId to cast</param>
        /// <param name="targetId">TargetId to cast on (if none use 0)</param>
        public Promise<CastSpellResult> CastSpell(uint spellId, uint targetId = 0) {
            try {
                var promise = new Promise<CastSpellResult>(_log, _manager);
                promise.Name = $"CastSpell:{spellId:X8}:{targetId:X8}";

                CastSpell(spellId, targetId, (res) => {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new SetCombatModeResult(SetCombatModeError.NotLoggedIn, false, combatMode));
                return false;
            }

            // check if we are already in the requested combat mode
            if (_manager.GameState.CharacterState.Weenie.CombatMode == combatMode) {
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
        /// Try and drop the specified objectId. It must be in your inventory.
        /// </summary>
        /// <param name="objectId">The objectId to attempt to drop</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool DropObject(uint objectId, Action<DropObjectResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new DropObjectResult(DropItemError.NotLoggedIn, false, objectId));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new DropObjectResult(DropItemError.TooBusy, false, objectId));
                return false;
            }

            var weenie = _manager.GameState.WorldState.GetWeenie(objectId);

            // item must exist
            if (weenie == null) {
                sCallback?.Invoke(new DropObjectResult(DropItemError.InvalidItem, false, objectId));
                return false;
            }

            // item must be in inventory / equipped
            if (!(_manager.GameState.CharacterState.Weenie.AllItemIds.Contains(objectId) ||
                _manager.GameState.CharacterState.Weenie.EquipmentIds.Contains(objectId) ||
                _manager.GameState.CharacterState.Weenie.ContainerIds.Contains(objectId))) {
                sCallback?.Invoke(new DropObjectResult(DropItemError.ItemMustBeInInventory, false, objectId));
                return false;
            }

            EventHandler<Item_ServerSaysMoveItem_S2C_EventArgs> handleServerSaysMoveItem = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_ServerSaysMoveItem_S2C -= handleServerSaysMoveItem;
                ClearBusy();
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new DropObjectResult(DropItemError.TimedOut, false, objectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleServerSaysMoveItem = (s, e) => {
                if (e.Data.item == objectId) {
                    // todo: animation queue, need to wait for character to finish standing
                    sCallback?.InvokeAfter(TimeSpan.FromMilliseconds(350), new DropObjectResult(DropItemError.None, true, objectId));
                }
            };

            _manager.MessageHandler.Item_ServerSaysMoveItem_S2C += handleServerSaysMoveItem;

            _rawClientActions.DropObject(objectId);
            SetBusy(BusyAction.DroppingObject);

            return true;
        }

        /// <summary>
        /// Try and drop the specified objectId. It must be in your inventory.
        /// </summary>
        /// <param name="objectId">The objectId to attempt to drop</param>
        /// <returns>A promise</returns>
        public Promise<DropObjectResult> DropObject(uint objectId) {
            var promise = new Promise<DropObjectResult>(_log, _manager);
            promise.Name = $"DropItem:{objectId:X8}";

            DropObject(objectId, (res) => {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipCreateResult(FellowshipCreateError.NotLoggedIn, false, name, shareExperience));
                return false;
            }

            // check if we are already in a fellowship
            if (_manager.GameState.CharacterState.Fellowship.Exists) {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipDisbandResult(FellowshipDisbandError.NotLoggedIn, false));
                return false;
            }

            // check if we are in a fellowship
            if (!_manager.GameState.CharacterState.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipDisbandResult(FellowshipDisbandError.NotInFellow, false));
                return false;
            }

            // check if we are the fellowship leader
            if (_manager.GameState.CharacterState.Fellowship.LeaderId != _manager.GameState.CharacterId) {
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
        /// <param name="objectId">The objectId of the member you want to dismiss</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool FellowshipDismiss(uint objectId, Action<FellowshipDismissResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.NotLoggedIn, false, objectId));
                return false;
            }

            // check if we are in a fellowship
            if (!_manager.GameState.CharacterState.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.NotInFellow, false, objectId));
                return false;
            }

            // check if we are the fellowship leader
            if (_manager.GameState.CharacterState.Fellowship.LeaderId != _manager.GameState.CharacterId) {
                sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.NotTheLeader, false, objectId));
                return false;
            }

            // check if the fellow member exists
            if (!_manager.GameState.CharacterState.Fellowship.Members.TryGetValue(objectId, out FellowshipMember member)) {
                sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.MemberDoesntExist, false, objectId));
                return false;
            }

            EventHandler<Fellowship_Dismiss_S2C_EventArgs> handleFellowshipDismiss = null;
            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Fellowship_Dismiss_S2C -= handleFellowshipDismiss;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.TimedOut, false, objectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowshipDismiss = (s, e) => {
                if (e.Data.target == objectId) {
                    sCallback?.Invoke(new FellowshipDismissResult(FellowshipDismissError.None, true, objectId));
                }
            };

            _manager.MessageHandler.Fellowship_Dismiss_S2C += handleFellowshipDismiss;

            _rawClientActions.FellowshipDismiss(objectId);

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
        /// <param name="objectId">The objectId of the member you want to give leadership to.</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool FellowshipGrantLeader(uint objectId, Action<FellowshipGrantLeaderResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.NotLoggedIn, false, objectId));
                return false;
            }

            // check if we are in a fellowship
            if (!_manager.GameState.CharacterState.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.NotInFellow, false, objectId));
                return false;
            }

            // check if we are the fellowship leader
            if (_manager.GameState.CharacterState.Fellowship.LeaderId != _manager.GameState.CharacterId) {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.NotTheLeader, false, objectId));
                return false;
            }

            // check if the fellow member exists
            if (!_manager.GameState.CharacterState.Fellowship.Members.TryGetValue(objectId, out FellowshipMember member)) {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.MemberDoesntExist, false, objectId));
                return false;
            }

            EventHandler<Fellowship_FullUpdate_S2C_EventArgs> handleFellowFullUpdate = null;
            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Fellowship_FullUpdate_S2C -= handleFellowFullUpdate;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.TimedOut, false, objectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowFullUpdate = (s, e) => {
                if (e.Data.fellowship.leader == objectId) {
                    sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.None, true, objectId));
                }
            };

            _manager.MessageHandler.Fellowship_FullUpdate_S2C += handleFellowFullUpdate;

            _rawClientActions.FellowshipGrantLeader(objectId);

            return true;
        }

        /// <summary>
        /// Attempt to give leadership to another membership of the fellow. You must be the leader.
        /// </summary>
        /// <param name="objectId">The objectId of the member you want to give leadership to.</param>
        /// <returns>A promise</returns>
        public Promise<FellowshipGrantLeaderResult> FellowshipGrantLeader(uint objectId) {
            var promise = new Promise<FellowshipGrantLeaderResult>(_log, _manager);
            promise.Name = $"FellowshipGrantLeader:{objectId:X8}";

            FellowshipGrantLeader(objectId, (res) => {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipQuitResult(FellowshipQuitError.NotLoggedIn, false, disband));
                return false;
            }

            // check if we are in a fellowship
            if (!_manager.GameState.CharacterState.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipQuitResult(FellowshipQuitError.NotInFellow, false, disband));
                return false;
            }

            // if disbanding, check if we are the fellowship leader
            if (disband && _manager.GameState.CharacterState.Fellowship.LeaderId != _manager.GameState.CharacterId) {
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
        /// <param name="objectId">The objectId of the player to recruit</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool FellowshipRecruit(uint objectId, Action<FellowshipRecruitResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.NotLoggedIn, false, objectId));
                return false;
            }

            var fellowship = _manager.GameState.CharacterState.Fellowship;

            var memberName = "";
            if (!_manager.GameState.WorldState.Weenies.TryGetValue(objectId, out Weenie foundWeenie)) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.InvalidObjectId, false, objectId));
                return false;
            }
            else {
                memberName = foundWeenie.Name;
                // todo: check if object is within range.
            }

            // check if we are in a fellowship
            if (!fellowship.Exists) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.NotInFellow, false, objectId));
                return false;
            }

            // check if fellowship is full
            if (fellowship.Members.Count >= Fellowship.MAX_FELLOW_COUNT) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.FellowshipIsFull, false, objectId));
                return false;
            }

            // check if the fellow is open (or we are the leader)
            if (!(fellowship.IsOpen || fellowship.LeaderId == _manager.GameState.CharacterId)) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.NotTheLeaderOrFellowshipClosed, false, objectId));
                return false;
            }

            // check that they aren't already a member of the fellowship
            if (fellowship.Members.TryGetValue(objectId, out FellowshipMember value)) {
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.AlreadyRecruited, false, objectId));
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
                sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.TimedOut, false, objectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowshipUpdate = (s, e) => {
                if (e.Data.objectId == objectId) {
                    sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.None, true, objectId));
                }
            };
            handleTextboxString = (s, e) => {
                if (e.Data.type == ChatMessageType.Default && (
                    e.Data.text.EndsWith($"{memberName} is already a member of a Fellowship.") ||
                    e.Data.text.EndsWith($"{memberName} is busy.") ||
                    e.Data.text.EndsWith($"{memberName} is not accepting fellowship requests.")
                )) {
                    sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.ServerError, false, objectId) {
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
                        sCallback?.Invoke(new FellowshipRecruitResult(FellowshipRecruitError.ServerError, false, objectId) {
                            ErrorString = $"Server said: {e.Data.text}"
                        });
                        break;
                }
            };

            _manager.MessageHandler.Fellowship_UpdateFellow_S2C += handleFellowshipUpdate;
            _manager.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;
            _manager.MessageHandler.Communication_WeenieErrorWithString_S2C += handleWeenieErrorWithString;

            _rawClientActions.FellowshipRecruit(objectId);

            return true;
        }

        /// <summary>
        /// Attempt to recruit a member to the fellowship. The fellowship must be open (or you must be the leader).
        /// </summary>
        /// <param name="objectId">The objectId of the player to recruit</param>
        /// <returns>A promise</returns>
        public Promise<FellowshipRecruitResult> FellowshipRecruit(uint objectId) {
            var promise = new Promise<FellowshipRecruitResult>(_log, _manager);
            promise.Name = $"FellowshipRecruit:{objectId:X8}";

            FellowshipRecruit(objectId, (res) => {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new FellowshipSetOpenResult(FellowshipSetOpenError.NotLoggedIn, false, open));
                return false;
            }

            // check if we are in a fellowship
            if (!_manager.GameState.CharacterState.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipSetOpenResult(FellowshipSetOpenError.NotInFellow, false, open));
                return false;
            }

            // check if we are the fellowship leader
            if (_manager.GameState.CharacterState.Fellowship.LeaderId != _manager.GameState.CharacterId) {
                sCallback?.Invoke(new FellowshipSetOpenResult(FellowshipSetOpenError.NotTheLeader, false, open));
                return false;
            }

            // check if fellowship is locked
            if (_manager.GameState.CharacterState.Fellowship.Locked) {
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
        /// Attempt to give an item to another player/npc
        /// </summary>
        /// <param name="objectId">The id of the item to give</param>
        /// <param name="targetId">The id of the target</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool GiveObject(uint objectId, uint targetId, Action<GiveItemResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new GiveItemResult(GiveItemError.NotLoggedIn, false, objectId, targetId));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new GiveItemResult(GiveItemError.TooBusy, false, objectId, targetId));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(objectId);
            if (weenie == null) {
                sCallback?.Invoke(new GiveItemResult(GiveItemError.InvalidObject, false, objectId, targetId));
                return false;
            }

            // target must exist
            var target = _manager.GameState.WorldState.GetWeenie(targetId);
            if (target == null) {
                sCallback?.Invoke(new GiveItemResult(GiveItemError.InvalidTargetObject, false, objectId, targetId));
                return false;
            }

            // item must be in inventory / equipped
            if (!(_manager.GameState.CharacterState.Weenie.AllItemIds.Contains(objectId) ||
                _manager.GameState.CharacterState.Weenie.EquipmentIds.Contains(objectId) ||
                _manager.GameState.CharacterState.Weenie.ContainerIds.Contains(objectId))) {
                sCallback?.Invoke(new GiveItemResult(GiveItemError.ObjectMustBeInInventory, false, objectId, targetId));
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
                sCallback?.Invoke(new GiveItemResult(GiveItemError.TimedOut, false, objectId, targetId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleServerSaysContainId = (s, e) => {
                if (e.Data.itemID == objectId && e.Data.containerID == targetId) {
                    sCallback?.Invoke(new GiveItemResult(GiveItemError.None, true, objectId, targetId));
                }
            };
            handleServerSaysAttemptFailed = (s, e) => {
                if (e.Data.itemID == objectId) {
                    sCallback?.Invoke(new GiveItemResult(GiveItemError.ServerError, false, objectId, targetId) {
                        ErrorString = $"Server Said: {e.Data.reason}"
                    });
                }
            };

            _manager.MessageHandler.Item_ServerSaysContainID_S2C += handleServerSaysContainId;
            _manager.MessageHandler.Character_ServerSaysAttemptFailed_S2C += handleServerSaysAttemptFailed;

            _rawClientActions.GiveObject(objectId, targetId);
            SetBusy(BusyAction.GivingObject);

            return true;
        }

        /// <summary>
        /// Attempt to give an item to another player/npc
        /// </summary>
        /// <param name="objectId">The id of the item to give</param>
        /// <param name="targetId">The id of the target</param>
        /// <returns>A promise</returns>
        public Promise<GiveItemResult> GiveObject(uint objectId, uint targetId) {
            var promise = new Promise<GiveItemResult>(_log, _manager);
            promise.Name = $"GiveObject:{objectId:X8}:{targetId:X8}";

            GiveObject(objectId, targetId, (res) => {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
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
        /// Attempt to move an item to another container.
        /// </summary>
        /// <param name="objectId">The id of the item to move</param>
        /// <param name="containerId">The id of the container to move the item to</param>
        /// <param name="slot">The slot in the container to place the item. Slot 0 is the first slot.</param>
        /// <param name="stack">Wether or not to attempt to merge a stacked item with an existing stack in the container</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool MoveObject(uint objectId, uint containerId, uint slot, bool stack, Action<MoveItemResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new MoveItemResult(MoveItemError.NotLoggedIn, false, objectId, containerId, slot, stack));
                return false;
            }

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new MoveItemResult(MoveItemError.TooBusy, false, objectId, containerId, slot, stack));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(objectId);
            if (weenie == null) {
                sCallback?.Invoke(new MoveItemResult(MoveItemError.InvalidObject, false, objectId, containerId, slot, stack));
                return false;
            }

            // target must exist
            var target = _manager.GameState.WorldState.GetWeenie(containerId);
            if (target == null) {
                sCallback?.Invoke(new MoveItemResult(MoveItemError.InvalidTargetContainer, false, objectId, containerId, slot, stack));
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
                sCallback?.Invoke(new MoveItemResult(MoveItemError.TimedOut, false, objectId, containerId, slot, stack) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleServerSaysContainId = (s, e) => {
                if (e.Data.itemID == objectId && e.Data.containerID == containerId) {
                    sCallback?.Invoke(new MoveItemResult(MoveItemError.None, true, objectId, containerId, slot, stack));
                }
            };
            handleServerSaysAttemptFailed = (s, e) => {
                if (e.Data.itemID == objectId) {
                    sCallback?.Invoke(new MoveItemResult(MoveItemError.ServerError, false, objectId, containerId, slot, stack) {
                        ErrorString = $"Server Said: {e.Data.reason}"
                    });
                }
            };

            _manager.MessageHandler.Item_ServerSaysContainID_S2C += handleServerSaysContainId;
            _manager.MessageHandler.Character_ServerSaysAttemptFailed_S2C += handleServerSaysAttemptFailed;

            _rawClientActions.MoveObject(objectId, containerId, slot, stack);
            SetBusy(BusyAction.MovingObject);

            return true;
        }

        /// <summary>
        /// Attempt to move an item to another container.
        /// </summary>
        /// <param name="objectId">The id of the item to move</param>
        /// <param name="containerId">The id of the container to move the item to</param>
        /// <param name="slot">The slot in the container to place the item. Slot 0 is the first slot.</param>
        /// <param name="stack">Wether or not to attempt to merge a stacked item with an existing stack in the container</param>
        /// <returns>A promise</returns>
        public Promise<MoveItemResult> MoveObject(uint objectId, uint containerId, uint slot, bool stack) {
            var promise = new Promise<MoveItemResult>(_log, _manager);
            promise.Name = $"MoveObject:{objectId:X8}:{containerId:X8}:{slot}:{stack}";

            MoveObject(objectId, containerId, slot, stack, (res) => {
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
        /// Request assessment data for an object
        /// </summary>
        /// <param name="objectId">The id of the object to request assessment data for</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool Appraise(uint objectId, Action<RequestIdResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new RequestIdResult(RequestIdError.NotLoggedIn, false, objectId));
                return false;
            }

            var weenie = _manager.GameState.WorldState.GetWeenie(objectId);

            // item must exist
            if (weenie == null) {
                sCallback?.Invoke(new RequestIdResult(RequestIdError.InvalidObject, false, objectId));
                return false;
            }

            EventHandler<Item_SetAppraiseInfo_S2C_EventArgs> handleSetAppraiseInfo = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_SetAppraiseInfo_S2C -= handleSetAppraiseInfo;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new RequestIdResult(RequestIdError.TimedOut, false, objectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleSetAppraiseInfo = (s, e) => {
                if (e.Data.objectID == objectId) {
                    if (e.Data.success) {
                        sCallback?.Invoke(new RequestIdResult(RequestIdError.None, true, objectId));
                    }
                    else {
                        sCallback?.Invoke(new RequestIdResult(RequestIdError.ServerError, false, objectId));
                    }
                }
            };

            _manager.MessageHandler.Item_SetAppraiseInfo_S2C += handleSetAppraiseInfo;

            return true;
        }

        /// <summary>
        /// Request assessment data for an object
        /// </summary>
        /// <param name="objectId">The id of the object to request assessment data for</param>
        /// <returns>A promise</returns>
        public Promise<RequestIdResult> Appraise(uint objectId) {
            var promise = new Promise<RequestIdResult>(_log, _manager);
            promise.Name = $"RequestId:{objectId:X8}";

            Appraise(objectId, (res) => {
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
        /// Adds a salvageable item to the salvage panel.
        /// </summary>
        /// <param name="objectId">The id of the item to add to the salvage panel</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool SalvagePanelAdd(uint objectId, Action<SalvagePanelAddResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.NotLoggedIn, false, objectId));
                return false;
            }

            // must have ust
            var ust = _manager.GameState.WorldState.Weenies.Values.Where(w => w.ClassId == 20646).FirstOrDefault();
            if (ust == null) {
                sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.NoUst, false, objectId));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(objectId);
            if (weenie == null) {
                sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.InvalidObject, false, objectId));
                return false;
            }

            // item must be salvageable
            if (weenie.Material == 0) {
                sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.UnsalvageableItem, false, objectId));
                return false;
            }

            // we dont really verify this, since its client side only...
            _rawClientActions.SalvagePanelAdd(objectId);
            sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.None, true, objectId));

            return true;
        }

        /// <summary>
        /// Adds a salvageable item to the salvage panel.
        /// </summary>
        /// <param name="objectId">The id of the item to add to the salvage panel</param>
        /// <returns>A promise</returns>
        public Promise<SalvagePanelAddResult> SalvagePanelAdd(uint objectId) {
            var promise = new Promise<SalvagePanelAddResult>(_log, _manager);
            promise.Name = $"SalvagePanelAdd:{objectId:X8}";

            SalvagePanelAdd(objectId, (res) => {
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
        /// Salvages the items in the salvage panel
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool SalvagePanelSalvage(Action<SalvagePanelSalvageResult> callback) {
            var sCallback = CreateCallback(callback);
            var salvagedIds = new List<uint>();
            var awaitingItemDestroy = new List<uint>();

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new SalvagePanelSalvageResult(SalvagePanelSalvageError.NotLoggedIn, false, salvagedIds));
                return false;
            }

            // must have ust
            var usts = _manager.GameState.WorldState.Weenies.Values.Where(w => w.ClassId == 20646);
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
        /// Salvages the items in the salvage panel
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
        /// Select an item. This call is client side, nothing gets sent to the server.
        /// </summary>
        /// <param name="objectId">The id of the object to select</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool SelectObject(uint objectId, Action<SelectObjectResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new SelectObjectResult(SelectObjectError.NotLoggedIn, false, objectId));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(objectId);
            if (weenie == null) {
                sCallback?.Invoke(new SelectObjectResult(SelectObjectError.InvalidObject, false, objectId));
                return false;
            }

            _rawClientActions.SelectObject(objectId);
            sCallback?.Invoke(new SelectObjectResult(SelectObjectError.None, true, objectId));

            return true;
        }

        /// <summary>
        /// Select an item. This call is client side, nothing gets sent to the server.
        /// </summary>
        /// <param name="objectId">The id of the object to select</param>
        /// <returns>A promise</returns>
        public Promise<SelectObjectResult> SelectObject(uint objectId) {
            var promise = new Promise<SelectObjectResult>(_log, _manager);
            promise.Name = $"SelectObject:{objectId:X8}";

            SelectObject(objectId, (res) => {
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
        /// Attempt to use the specified object
        /// </summary>
        /// <param name="objectId">The id of the object to use</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool UseObject(uint objectId, Action<UseObjectResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new UseObjectResult(UseObjectError.NotLoggedIn, false, objectId));
                return false;
            }

            // todo: we need to check if we are initiating movement towards the object, and increase the timeout accordingly
            sCallback.Timeout = TimeSpan.FromSeconds(10);

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new UseObjectResult(UseObjectError.TooBusy, false, objectId));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(objectId);
            if (weenie == null) {
                sCallback?.Invoke(new UseObjectResult(UseObjectError.InvalidObject, false, objectId));
                return false;
            }

            EventHandler<Item_UseDone_S2C_EventArgs> handleUseDone = null;

            sCallback.CleanupAction = new Action(() => {
                _manager.MessageHandler.Item_UseDone_S2C -= handleUseDone;
                ClearBusy();
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new UseObjectResult(UseObjectError.TimedOut, false, objectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleUseDone = (s, e) => {
                switch (e.Data.failureType) {
                    case StatusMessage.None:
                        sCallback?.Invoke(new UseObjectResult(UseObjectError.None, true, objectId));
                        break;

                    case StatusMessage.YoureTooBusy:
                        sCallback?.Invoke(new UseObjectResult(UseObjectError.TooBusy, false, objectId));
                        break;

                    default:
                        sCallback?.Invoke(new UseObjectResult(UseObjectError.ServerError, false, objectId) {
                            ErrorString = $"Server Said: {e.Data.failureType}"
                        });
                        break;
                }
            };

            _manager.MessageHandler.Item_UseDone_S2C += handleUseDone;

            _rawClientActions.UseObject(objectId);
            SetBusy(BusyAction.UsingItem);

            return true;
        }

        /// <summary>
        /// Attempt to use the specified object
        /// </summary>
        /// <param name="objectId">The id of the object to use</param>
        /// <returns>A promise</returns>
        public Promise<UseObjectResult> UseObject(uint objectId) {
            var promise = new Promise<UseObjectResult>(_log, _manager);
            promise.Name = $"UseObject:{objectId:X8}";

            UseObject(objectId, (res) => {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new TradeAcceptResult(TradeAcceptError.NotLoggedIn, false));
                return false;
            }

            // must be trading
            if (!_manager.GameState.CharacterState.Trade.IsOpen) {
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
        /// Adds the specified objectId to your side of the trade window
        /// </summary>
        /// <param name="objectId">The id of the object to add</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>true if the action is likely to succeed</returns>
        public bool TradeAdd(uint objectId, Action<TradeAddResult> callback) {
            var sCallback = CreateCallback(callback);

            // make sure we are in game
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new TradeAddResult(TradeAddError.NotLoggedIn, false, objectId));
                return false;
            }

            // must be trading
            if (!_manager.GameState.CharacterState.Trade.IsOpen) {
                sCallback?.Invoke(new TradeAddResult(TradeAddError.NoTradePartner, false, objectId));
                return false;
            }

            // item must exist
            var weenie = _manager.GameState.WorldState.GetWeenie(objectId);
            if (weenie == null) {
                sCallback?.Invoke(new TradeAddResult(TradeAddError.InvalidObject, false, objectId));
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
                sCallback?.Invoke(new TradeAddResult(TradeAddError.TimedOut, false, objectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleAddToTrade = (s, e) => {
                if (e.Data.side == UBCommon.Enums.TradeSide.Self && e.Data.itemID == objectId) {
                    sCallback?.Invoke(new TradeAddResult(TradeAddError.None, true, objectId));
                }
            };
            handleTradeAddFailure = (s, e) => {
                if (e.Data.itemID == objectId) {
                    sCallback?.Invoke(new TradeAddResult(TradeAddError.ServerError, false, objectId) {
                        ErrorString = $"Server said: {e.Data.reason}"
                    });
                }
            };

            _manager.MessageHandler.Trade_AddToTrade_S2C += handleAddToTrade;
            _manager.MessageHandler.Trade_TradeFailure_S2C += handleTradeAddFailure;

            _rawClientActions.TradeAdd(objectId);

            return true;
        }

        /// <summary>
        /// Adds the specified objectId to your side of the trade window
        /// </summary>
        /// <param name="objectId">The id of the object to add</param>
        /// <returns>A promise</returns>
        public Promise<TradeAddResult> TradeAdd(uint objectId) {
            var promise = new Promise<TradeAddResult>(_log, _manager);
            promise.Name = $"TradeAdd:{objectId:X8}";

            TradeAdd(objectId, (res) => {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new TradeDeclineResult(TradeDeclineError.NotLoggedIn, false));
                return false;
            }

            // must be trading
            if (!_manager.GameState.CharacterState.Trade.IsOpen) {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new TradeEndResult(TradeEndError.NotLoggedIn, false));
                return false;
            }

            // must be trading
            if (!_manager.GameState.CharacterState.Trade.IsOpen) {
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
            if (_manager.GameState.ClientState == ClientState.In_Game) {
                sCallback?.Invoke(new TradeEndResult(TradeEndError.NotLoggedIn, false));
                return false;
            }

            // must be trading
            if (!_manager.GameState.CharacterState.Trade.IsOpen) {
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
