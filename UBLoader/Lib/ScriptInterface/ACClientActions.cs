using ACE.DatLoader.Entity;
using ACE.Entity;
using ACE.Entity.Enum;
using Decal.Adapter.Wrappers;
using Decal.Filters;
using Decal.Interop.Core;
using MoonSharp.Interpreter;
using MoonSharp.VsCodeDebugger.SDK;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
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
using static System.Net.Mime.MediaTypeNames;
using static UBHelper.Core;
using ChatMessageType = UBCommon.Enums.ChatMessageType;

namespace UBLoader.Lib.ScriptInterface {

    unsafe public class ACClientActions : IClientActions {
        private GameLogger _log;
        private readonly ScriptManager _manager;

        private Decal.Adapter.CoreManager Core => Decal.Adapter.CoreManager.Current;

        public ACClientActions(GameLogger logger, ScriptManager manager) {
            _log = logger;
            _manager = manager;
        }

        public bool IsBusy() {
            // todo: add casting and animation queue stuff here
            return Core.Actions.BusyState != 0;
        }

        private Callback CreateCallback<T>(Action<T> callback) where T : ActionResult {
            if (callback == null)
                return null;
            return _manager.RegisterCallback(callback);
        }

        public void Dispose() {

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
        
        public Promise<AddAttributeExperienceResult> AddAttributeExperience(AttributeID attribute, uint experienceToSpend) {
            var promise = new Promise<AddAttributeExperienceResult>(_log, _manager);
            promise.Name = $"AddAttributeExperience:{attribute}:{experienceToSpend}";

            AddAttributeExperience(attribute, experienceToSpend, (res) => {
                if (res.Success)
                    promise.Resolve(res);
                else
                    promise.Reject(res);
            });

            return promise;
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

        public Promise<AddSkillExperienceResult> AddSkillExperience(SkillID skill, uint experienceToSpend) {
            var promise = new Promise<AddSkillExperienceResult>(_log, _manager);
            promise.Name = $"AddSkillExperience:{skill}:{experienceToSpend}";

            AddSkillExperience(skill, experienceToSpend, (res) => {
                if (res.Success)
                    promise.Resolve(res);
                else
                    promise.Reject(res);
            });

            return promise;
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

            Core.Actions.AddVitalExperience((Decal.Adapter.Wrappers.VitalType)vital, (int)experienceToSpend);

            return true;
        }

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

        public bool ApplyItem(uint sourceObjectId, uint targetObjectId, Action<ApplyItemResult> callback = null) {
            // /ub lexec return game.actions.applyItem(sourceObjectId, targetObjectId, function(res) print("ApplyItem Error: "..res.ErrorString) end);

            var sCallback = CreateCallback(callback);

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

            // items must exist
            if (!Core.Actions.IsValidObject((int)sourceObjectId)) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.InvalidSourceItem, false, sourceObjectId, targetObjectId));
                return false;
            }
            if (!Core.Actions.IsValidObject((int)targetObjectId)) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.InvalidTargetItem, false, sourceObjectId, targetObjectId));
                return false;
            }

            // todo: check item use types so we can short circuit before we call to server if they are not compatible

            // sourceItem must be in inventory
            bool foundSourceInInventory = false;
            bool foundTargetInInventoryOrLandscape = false;
            using (var inventoryWOs = Core.WorldFilter.GetInventory()) {
                foreach (var wo in inventoryWOs) {
                    if (wo.Id == (int)sourceObjectId) {
                        foundSourceInInventory = true;
                    }
                    else if (wo.Id == (int)targetObjectId) {
                        foundTargetInInventoryOrLandscape = true;
                    }
                }
            }

            if (!foundSourceInInventory) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.SourceItemNotInInventory, false, sourceObjectId, targetObjectId));
                return false;
            }

            // check landscape for target if it wasn't in our inventory
            if (!foundTargetInInventoryOrLandscape) {
                using (var landscapeWOs = Core.WorldFilter.GetLandscape()) {
                    foreach (var wo in landscapeWOs) {
                        if (wo.Id == (int)targetObjectId) {
                            foundTargetInInventoryOrLandscape = true;
                            break;
                        }
                    }
                }
            }

            if (!foundSourceInInventory) {
                sCallback?.Invoke(new ApplyItemResult(ApplyItemError.TargetItemNotInInventoryOrLandscape, false, sourceObjectId, targetObjectId));
                return false;
            }

            EventHandler<Item_UseDone_S2C_EventArgs> handleUseDone = null;
            EventHandler<Communication_TextboxString_S2C_EventArgs> handleTextboxString = null;
            EventHandler<Communication_TransientString_S2C_EventArgs> handleTransientString = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Item_UseDone_S2C -= handleUseDone;
                FilterCore.Scripts.MessageHandler.Communication_TextboxString_S2C -= handleTextboxString;
                FilterCore.Scripts.MessageHandler.Communication_TransientString_S2C -= handleTransientString;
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

            FilterCore.Scripts.MessageHandler.Item_UseDone_S2C += handleUseDone;
            FilterCore.Scripts.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;
            FilterCore.Scripts.MessageHandler.Communication_TransientString_S2C += handleTransientString;

            Core.Actions.ApplyItem((int)sourceObjectId, (int)targetObjectId);

            return true;
        }

        public Promise<ApplyItemResult> ApplyItem(uint sourceObjectId, uint targetObjectId) {
            var promise = new Promise<ApplyItemResult>(_log, _manager);
            promise.Name = $"ApplyItem:{sourceObjectId:X8}:{targetObjectId:X8}";

            ApplyItem(sourceObjectId, targetObjectId, (res) => {
                if (res.Success)
                    promise.Resolve(res);
                else
                    promise.Reject(res);
            });

            return promise;
        }

        public bool AutoWield(uint objectId, int slot = -1, Action<AutoWieldItemResult> callback = null) {
            // /ub mexec chatbox[`/ub lexec objectId=`+hexstr[wobjectgetid[wobjectgetselection[]]]]
            // /ub mexec chatbox[`/ub lexec objectId2=`+hexstr[wobjectgetid[wobjectgetselection[]]]]
            // /ub lexec return game.actions.autoWield(objectId, function(res) print("AutoWieldItem: "..res.itemId.." was "..(res.success and "Success!" or "Error: "..res.errorString)) end);

            var sCallback = CreateCallback(callback);

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.TooBusy, false, objectId));
                return false;
            }

            // object must exist
            if (!Core.Actions.IsValidObject((int)objectId)) {
                sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.InvalidItem, false, objectId));
                return false;
            }

            // check if item is already wielded
            var wo = Core.WorldFilter[(int)objectId];
            if (wo.Values(Decal.Adapter.Wrappers.LongValueKey.EquippedSlots, 0) != 0) {
                sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.ItemAlreadyWielded, false, objectId));
                return false;
            }

            // objectId must be in inventory or landscape
            bool foundObjectInInventory = false;
            using (var inventoryWOs = Core.WorldFilter.GetInventory()) {
                foreach (var invWO in inventoryWOs) {
                    if (invWO.Id == (int)objectId) {
                        foundObjectInInventory = true;
                        break;
                    }
                }
            }

            bool foundObjectInLandscape = false;
            if (!foundObjectInInventory) {
                using (var landscapeWOs = Core.WorldFilter.GetLandscape()) {
                    foreach (var landWO in landscapeWOs) {
                        if (landWO.Id == (int)objectId) {
                            foundObjectInLandscape = true;
                            break;
                        }
                    }
                }
            }

            if (!foundObjectInInventory && !foundObjectInLandscape) {
                sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.ItemNotInInventoryOrLandscape, false, objectId));
                return false;
            }

            // must be in peace mode if object is in landscape
            if (foundObjectInLandscape) {
                // update timeout so we have time to run over there
                sCallback.Timeout = TimeSpan.FromSeconds(10);
                if (Core.Actions.CombatMode != Decal.Adapter.Wrappers.CombatState.Peace) {
                    sCallback?.Invoke(new AutoWieldItemResult(AutoWieldItemError.CannotPickThatUpWhileNotAtPeace, false, objectId));
                    return false;
                }
            }

            EventHandler<Item_UseDone_S2C_EventArgs> handleUseDone = null;
            EventHandler<Communication_TransientString_S2C_EventArgs> handleTransientString = null;
            EventHandler<Item_WearItem_S2C_EventArgs> handleWearItem = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Item_UseDone_S2C -= handleUseDone;
                FilterCore.Scripts.MessageHandler.Communication_TransientString_S2C -= handleTransientString;
                FilterCore.Scripts.MessageHandler.Item_WearItem_S2C -= handleWearItem;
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

            FilterCore.Scripts.MessageHandler.Item_UseDone_S2C += handleUseDone;
            FilterCore.Scripts.MessageHandler.Communication_TransientString_S2C += handleTransientString;
            FilterCore.Scripts.MessageHandler.Item_WearItem_S2C += handleWearItem;

            if (slot > -1)
                Core.Actions.AutoWield((int)objectId, slot, 1, 0);
            else
                Core.Actions.AutoWield((int)objectId);

            return true;
        }

        // /ub mexec chatbox[`/ub lexec objectId=`+hexstr[wobjectgetid[wobjectgetselection[]]]]
        // /ub mexec chatbox[`/ub lexec objectId2=`+hexstr[wobjectgetid[wobjectgetselection[]]]]
        // /ub lexec game.actions.autoWield(objectId).next(function(res) print("next res: "..tostring(res)) end);
        // /ub lexec game.actions.autoWield(objectId).next(function(res) game.actions.autoWield(objectId2) end).next(function(res) game.actions.autoWield(objectId) end).next(function(res) return 123; end).next(function(res) print("Final was:"..tostring(res)) end);
        // /ub lexec game.actions.autoWield(objectId).next(function(res) return game.actions.autoWield(objectId2) end).next(function(res) print("res was:"..tostring(res)); return "test"; end).next(function(res) print("final res was: ", res) end);

        // /ub lexec game.actions.autoWield(objectId).next(function(res) return game.actions.autoWield(objectId2) end).next(function(res) return game.actions.autoWield(objectId) end).next(function(res) print("Finished") end)
        // /ub lexec return tostring(game.actions.autoWield(0x80000733).next(function(res) print("resolved: " .. tostring(res)) end).catch(function(res) print("rejected: " .. tostring(res)) end))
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

        public bool CastSpell(uint spellId, uint targetId, Action<CastSpellResult> callback = null) {
            try {
                // /ub lexec game.actions.castSpell(6)
                // /ub lexec game.actions.castSpell(6, function(res) print("CastResult: "..tostring(res)) end)

                var sCallback = CreateCallback(callback);

                // check busy
                if (IsBusy()) {
                    sCallback?.Invoke(new CastSpellResult(CastSpellError.TooBusy, false, spellId, targetId));
                    return false;
                }

                // check combat mode
                if (Core.Actions.CombatMode != Decal.Adapter.Wrappers.CombatState.Magic) {
                    sCallback?.Invoke(new CastSpellResult(CastSpellError.NotInMagicCombatState, false, spellId, targetId));
                    return false;
                }

                // todo: check if jumping

                // make sure this spell is valid // known // we have components
                if (!_manager.GameState.CharacterState.SpellBook.TryGetSpell(spellId, out UBScript.Lib.Spell spell)) {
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
                    FilterCore.Scripts.MessageHandler.Item_UseDone_S2C -= handleUseDone;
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

                FilterCore.Scripts.MessageHandler.Item_UseDone_S2C += handleUseDone;

                Core.Actions.CastSpell((int)spellId, (int)targetId);

                return true;
            }
            catch (Exception ex) { _log.Log(ex); }

            return false;
        }

        public Promise<CastSpellResult> CastSpell(uint spellId, uint targetId = 0) {
            try {
                // /ub lexec return game.messages.Item_UseDone_S2C.once(function(args) print("args:", args) end)
                // /ub lexec game.actions.castSpell(12345)
                // /ub lexec local actions=game.actions; actions.castSpell(6).next(function(res) actions.castSpell(6) end).next(function(res) actions.castSpell(6) end).catch(function(res) print("Error Casting: "..tostring(res)) end)

                // /ub lexec local actions=game.actions; actions.castSpell(6).next(function(res) print("#1"..tostring(res));actions.castSpell(6) end).next(function(res) print("#2"..tostring(res));actions.castSpell(6) end).catch(function(r)print("Err"..tostring(e))end)

                // /ub lexec game.actions.castSpell(6).next(function(res) print("Res: "..tostring(res)) end).catch(function(err) print("Err: "..tostring(err)) end)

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

        public bool SetCombatMode(UBCommon.Enums.CombatMode combatMode, Action<SetCombatModeResult> callback = null) {
            var sCallback = CreateCallback(callback);

            // check if we are already in the requested combat mode
            if ((Decal.Adapter.Wrappers.CombatState)combatMode == Core.Actions.CombatMode) {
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
                FilterCore.Scripts.MessageHandler.Movement_SetObjectMovement_S2C -= handleSetObjectMovement;
            });

            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new SetCombatModeResult(SetCombatModeError.TimedOut, false, combatMode) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleSetObjectMovement = (s, e) => {
                if (e.Data.objectID == (int)Core.CharacterFilter.Id) {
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

            FilterCore.Scripts.MessageHandler.Movement_SetObjectMovement_S2C += handleSetObjectMovement;

            Core.Actions.SetCombatMode((Decal.Adapter.Wrappers.CombatState)combatMode);

            return true;
        }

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

        public bool DropItem(uint objectId, Action<DropItemResult> callback = null) {
            // /ub lexec game.actions.dropItem(0x8000040D).finally(function(res) print("Drop Result: " .. tostring(res)) end)

            var sCallback = CreateCallback(callback);

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new DropItemResult(DropItemError.TooBusy, false, objectId));
                return false;
            }

            // item must exist
            if (!Core.Actions.IsValidObject((int)objectId)) {
                sCallback?.Invoke(new DropItemResult(DropItemError.InvalidItem, false, objectId));
                return false;
            }

            // item must be in inventory / equipped
            if (!(_manager.GameState.CharacterState.Weenie.AllItemIds.Contains(objectId) ||
                _manager.GameState.CharacterState.Weenie.EquipmentIds.Contains(objectId) ||
                _manager.GameState.CharacterState.Weenie.ContainerIds.Contains(objectId))) {
                sCallback?.Invoke(new DropItemResult(DropItemError.ItemMustBeInInventory, false, objectId));
            }

            EventHandler<Item_ServerSaysMoveItem_S2C_EventArgs> handleServerSaysMoveItem = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Item_ServerSaysMoveItem_S2C -= handleServerSaysMoveItem;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new DropItemResult(DropItemError.TimedOut, false, objectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleServerSaysMoveItem = (s, e) => {
                if (e.Data.item == objectId) {
                    // todo: animation queue, need to wait for character to finish standing
                    sCallback?.InvokeAfter(TimeSpan.FromMilliseconds(350), new DropItemResult(DropItemError.None, true, objectId));
                }
            };

            FilterCore.Scripts.MessageHandler.Item_ServerSaysMoveItem_S2C += handleServerSaysMoveItem;

            Core.Actions.DropItem((int)objectId);

            return true;
        }

        public Promise<DropItemResult> DropItem(uint objectId) {
            var promise = new Promise<DropItemResult>(_log, _manager);
            promise.Name = $"DropItem:{objectId:X8}";

            DropItem(objectId, (res) => {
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

        public bool FellowshipCreate(string name, bool shareExperience, Action<FellowshipCreateResult> callback = null) {
            // /ub lexec return game.actions.fellowshipCreate("New fellowship", true).finally(function(res) print("FellowshipCreate: " .. tostring(res)) end)

            var sCallback = CreateCallback(callback);

            // check if we are already in a fellowship
            if (_manager.GameState.CharacterState.Fellowship.Exists) {
                sCallback?.Invoke(new FellowshipCreateResult(FellowshipCreateError.AlreadyInFellow, false, name, shareExperience));
                return false;
            }

            EventHandler<Fellowship_FullUpdate_S2C_EventArgs> handleFellowshipFullUpdate = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Fellowship_FullUpdate_S2C -= handleFellowshipFullUpdate;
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

            FilterCore.Scripts.MessageHandler.Fellowship_FullUpdate_S2C += handleFellowshipFullUpdate;

            UBHelper.Fellow.Create(name, shareExperience);
            return true;
        }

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

        public bool FellowshipDisband(Action<FellowshipDisbandResult> callback = null) {
            // /ub lexec return game.actions.fellowshipCreate("New fellowship", true).finally(function(res) print("FellowshipCreate: " .. tostring(res)) end)
            // /ub lexec return game.actions.fellowshipDisband().finally(function(res) print("FellowshipDisband: " .. tostring(res)) end)

            var sCallback = CreateCallback(callback);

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
                FilterCore.Scripts.MessageHandler.Fellowship_Disband_S2C -= handleFellowshipDisband;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipDisbandResult(FellowshipDisbandError.TimedOut, false) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowshipDisband = (s, e) => {
                sCallback?.Invoke(new FellowshipDisbandResult(FellowshipDisbandError.None, true));
            };

            FilterCore.Scripts.MessageHandler.Fellowship_Disband_S2C += handleFellowshipDisband;

            UBHelper.Fellow.Disband();
            return true;
        }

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

        public bool FellowshipDismiss(uint objectId, Action<FellowshipDismissResult> callback = null) {
            // /ub lexec return game.actions.fellowshipCreate("New fellowship", true).finally(function(res) print("FellowshipCreate: " .. tostring(res)) end)
            // /ub lexec return game.actions.fellowshipDismiss(0x50000125).finally(function(res) print("FellowshipDismiss: " .. tostring(res)) end)

            var sCallback = CreateCallback(callback);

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
                FilterCore.Scripts.MessageHandler.Fellowship_Dismiss_S2C -= handleFellowshipDismiss;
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

            FilterCore.Scripts.MessageHandler.Fellowship_Dismiss_S2C += handleFellowshipDismiss;

            UBHelper.Fellow.Dismiss((int)objectId);
            return true;
        }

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

        public bool FellowshipGrantLeader(uint objectId, Action<FellowshipGrantLeaderResult> callback = null) {
            // /ub lexec return game.actions.fellowshipCreate("New fellowship", true).finally(function(res) print("FellowshipCreate: " .. tostring(res)) end)
            // /ub lexec return game.actions.fellowshipGrantLeader(0x50000125).finally(function(res) print("FellowshipGrantLeader: " .. tostring(res)) end)

            var sCallback = CreateCallback(callback);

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

            EventHandler<Fellowship_Dismiss_S2C_EventArgs> handleFellowshipDismiss = null;
            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Fellowship_Dismiss_S2C -= handleFellowshipDismiss;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.TimedOut, false, objectId) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowshipDismiss = (s, e) => {
                if (e.Data.target == objectId) {
                    sCallback?.Invoke(new FellowshipGrantLeaderResult(FellowshipGrantLeaderError.None, true, objectId));
                }
            };

            FilterCore.Scripts.MessageHandler.Fellowship_Dismiss_S2C += handleFellowshipDismiss;

            UBHelper.Fellow.Leader = (int)objectId;
            return true;
        }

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

        public bool FellowshipQuit(bool disband, Action<FellowshipQuitResult> callback = null) {
            // /ub lexec return game.actions.fellowshipCreate("New fellowship", true).finally(function(res) print("FellowshipCreate: " .. tostring(res)) end)
            // /ub lexec return game.actions.fellowshipQuit(false).finally(function(res) print("FellowshipQuit: " .. tostring(res)) end)

            var sCallback = CreateCallback(callback);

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
                FilterCore.Scripts.MessageHandler.Fellowship_Quit_S2C -= handleFellowshipQuit;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new FellowshipQuitResult(FellowshipQuitError.TimedOut, false, disband) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleFellowshipQuit = (s, e) => {
                sCallback?.Invoke(new FellowshipQuitResult(FellowshipQuitError.None, true, disband));
            };

            FilterCore.Scripts.MessageHandler.Fellowship_Quit_S2C += handleFellowshipQuit;

            UBHelper.Fellow.Quit(disband);
            return true;
        }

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

        public bool FellowshipRecruit(uint objectId, Action<FellowshipRecruitResult> callback = null) {
            // /ub lexec return game.actions.fellowshipCreate("New fellowship", true).finally(function(res) print("FellowshipCreate: " .. tostring(res)) end)
            // /ub lexec return game.actions.fellowshipRecruit(0x50000125).finally(function(res) print("FellowshipRecruit: " .. tostring(res)) end)

            var sCallback = CreateCallback(callback);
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
            if (fellowship.Members.Count >= UBScript.Lib.Fellowship.MAX_FELLOW_COUNT) {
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
                FilterCore.Scripts.MessageHandler.Fellowship_UpdateFellow_S2C -= handleFellowshipUpdate;
                FilterCore.Scripts.MessageHandler.Communication_TextboxString_S2C -= handleTextboxString;
                FilterCore.Scripts.MessageHandler.Communication_WeenieErrorWithString_S2C -= handleWeenieErrorWithString;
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

            FilterCore.Scripts.MessageHandler.Fellowship_UpdateFellow_S2C += handleFellowshipUpdate;
            FilterCore.Scripts.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;
            FilterCore.Scripts.MessageHandler.Communication_WeenieErrorWithString_S2C += handleWeenieErrorWithString;

            UBHelper.Fellow.Recruit((int)objectId);
            return true;
        }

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

        public bool FellowshipSetOpen(bool open, Action<FellowshipSetOpenResult> callback = null) {
            // /ub lexec return game.actions.fellowshipCreate("New fellowship", true).finally(function(res) print("FellowshipCreate: " .. tostring(res)) end)
            // /ub lexec return game.actions.fellowshipSetOpen(false).finally(function(res) print("FellowshipOpen: " .. tostring(res)) end)

            var sCallback = CreateCallback(callback);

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
                FilterCore.Scripts.MessageHandler.Communication_WeenieErrorWithString_S2C -= handleWeenieErrorWithString;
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

            FilterCore.Scripts.MessageHandler.Communication_WeenieErrorWithString_S2C += handleWeenieErrorWithString;

            UBHelper.Fellow.Open = open;
            return true;
        }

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

        public bool GiveItem(uint objectId, uint targetId, Action<GiveItemResult> callback = null) {
            // /ub lexec game.actions.giveItem(0x8000040D).finally(function(res) print("Give Result: " .. tostring(res)) end)
            // /ub lexec game.actions.giveItem(0x800A7CDA,  0x800028D1).finally(function(res) print("Give Result: "..tostring(res)) end)

            var sCallback = CreateCallback(callback);

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new GiveItemResult(GiveItemError.TooBusy, false, objectId, targetId));
                return false;
            }

            // item must exist
            if (!Core.Actions.IsValidObject((int)objectId)) {
                sCallback?.Invoke(new GiveItemResult(GiveItemError.InvalidObject, false, objectId, targetId));
                return false;
            }

            // target must exist
            if (!Core.Actions.IsValidObject((int)targetId)) {
                sCallback?.Invoke(new GiveItemResult(GiveItemError.InvalidTargetObject, false, objectId, targetId));
                return false;
            }

            // item must be in inventory / equipped
            if (!(_manager.GameState.CharacterState.Weenie.AllItemIds.Contains(objectId) ||
                _manager.GameState.CharacterState.Weenie.EquipmentIds.Contains(objectId) ||
                _manager.GameState.CharacterState.Weenie.ContainerIds.Contains(objectId))) {
                sCallback?.Invoke(new GiveItemResult(GiveItemError.ObjectMustBeInInventory, false, objectId, targetId));
            }

            EventHandler<Item_ServerSaysContainID_S2C_EventArgs> handleServerSaysContainId = null;
            EventHandler<Character_ServerSaysAttemptFailed_S2C_EventArgs> handleServerSaysAttemptFailed = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Item_ServerSaysContainID_S2C -= handleServerSaysContainId;
                FilterCore.Scripts.MessageHandler.Character_ServerSaysAttemptFailed_S2C -= handleServerSaysAttemptFailed;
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

            FilterCore.Scripts.MessageHandler.Item_ServerSaysContainID_S2C += handleServerSaysContainId;
            FilterCore.Scripts.MessageHandler.Character_ServerSaysAttemptFailed_S2C += handleServerSaysAttemptFailed;

            Core.Actions.GiveItem((int)objectId, (int)targetId);

            return true;
        }

        public Promise<GiveItemResult> GiveItem(uint objectId, uint targetId) {
            var promise = new Promise<GiveItemResult>(_log, _manager);
            promise.Name = $"GiveItem:{objectId:X8}:{targetId:X8}";

            GiveItem(objectId, targetId, (res) => {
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

        public bool InvokeChatParser(string text, Action<InvokeChatParserResult> callback = null) {
            // todo: probably split this up into multiple chatbox actions like Lifestone() // Say()

            // /ub lexec game.actions.invokeChatParser("/say test").finally(function(res) print("Give Result: "..tostring(res)) end)

            var sCallback = CreateCallback(callback);
            sCallback.Timeout = TimeSpan.FromMilliseconds(500);

            EventHandler<Communication_TextboxString_S2C_EventArgs> handleTextboxString = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Communication_TextboxString_S2C -= handleTextboxString;
            });

            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new InvokeChatParserResult(InvokeChatParserError.None, true, text));
            });

            handleTextboxString = (s, e) => {
                if (e.Data.text.StartsWith("Unknown command: ")) {
                    sCallback?.Invoke(new InvokeChatParserResult(InvokeChatParserError.UnknownCommand, false, text));
                }
            };

            FilterCore.Scripts.MessageHandler.Communication_TextboxString_S2C += handleTextboxString;

            Core.Actions.InvokeChatParser(text);

            return true;
        }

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

        public bool Logout(Action<LogoutResult> callback = null) {
            // /ub lexec game.actions.logout().finally(function(res) print("Logout Result: "..tostring(res)) end)

            var sCallback = CreateCallback(callback);
            sCallback.Timeout = TimeSpan.FromSeconds(15);

            EventHandler<Login_LogOffCharacter_S2C_EventArgs> handleLogOffCharacter = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Login_LogOffCharacter_S2C -= handleLogOffCharacter;
            });

            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new LogoutResult(LogoutError.TimedOut, false));
            });

            handleLogOffCharacter = (s, e) => {
                sCallback?.Invoke(new LogoutResult(LogoutError.None, true));
            };

            FilterCore.Scripts.MessageHandler.Login_LogOffCharacter_S2C += handleLogOffCharacter;

            Core.Actions.Logout();

            return true;
        }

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

        public bool MoveItem(uint objectId, uint containerId, uint slot, bool stack, Action<MoveItemResult> callback = null) {
            // /ub lexec game.actions.moveItem(0x800A7CDA,  0x800028D1, 0, false).finally(function(res) print("Move Result: "..tostring(res)) end)

            var sCallback = CreateCallback(callback);

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new MoveItemResult(MoveItemError.TooBusy, false, objectId, containerId, slot, stack));
                return false;
            }

            // item must exist
            if (!Core.Actions.IsValidObject((int)objectId)) {
                sCallback?.Invoke(new MoveItemResult(MoveItemError.InvalidObject, false, objectId, containerId, slot, stack));
                return false;
            }

            // target must exist
            if (!Core.Actions.IsValidObject((int)containerId)) {
                sCallback?.Invoke(new MoveItemResult(MoveItemError.InvalidTargetContainer, false, objectId, containerId, slot, stack));
                return false;
            }

            EventHandler<Item_ServerSaysContainID_S2C_EventArgs> handleServerSaysContainId = null;
            EventHandler<Character_ServerSaysAttemptFailed_S2C_EventArgs> handleServerSaysAttemptFailed = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Item_ServerSaysContainID_S2C -= handleServerSaysContainId;
                FilterCore.Scripts.MessageHandler.Character_ServerSaysAttemptFailed_S2C -= handleServerSaysAttemptFailed;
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

            FilterCore.Scripts.MessageHandler.Item_ServerSaysContainID_S2C += handleServerSaysContainId;
            FilterCore.Scripts.MessageHandler.Character_ServerSaysAttemptFailed_S2C += handleServerSaysAttemptFailed;

            Core.Actions.MoveItem((int)objectId, (int)containerId, (int)slot, stack);

            return true;
        }

        public Promise<MoveItemResult> MoveItem(uint objectId, uint containerId, uint slot, bool stack) {
            var promise = new Promise<MoveItemResult>(_log, _manager);
            promise.Name = $"MoveItem:{objectId:X8}:{containerId:X8}:{slot}:{stack}";

            MoveItem(objectId, containerId, slot, stack, (res) => {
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

        [UnmanagedFunctionPointer(CallingConvention.StdCall)]
        private delegate bool RequestIdDelegate(int objectId);

        public bool RequestId(uint objectId, Action<RequestIdResult> callback = null) {
            // /ub lexec game.actions.requestId(0x800A7CDA).finally(function(res) print("RequestId Result: "..tostring(res)) end)

            var sCallback = CreateCallback(callback);

            // item must exist
            if (!Core.Actions.IsValidObject((int)objectId)) {
                sCallback?.Invoke(new RequestIdResult(RequestIdError.InvalidObject, false, objectId));
                return false;
            }

            EventHandler<Item_SetAppraiseInfo_S2C_EventArgs> handleSetAppraiseInfo = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Item_SetAppraiseInfo_S2C -= handleSetAppraiseInfo;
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

            FilterCore.Scripts.MessageHandler.Item_SetAppraiseInfo_S2C += handleSetAppraiseInfo;

            var _requestIdInternal = (RequestIdDelegate)Marshal.GetDelegateForFunctionPointer((IntPtr)(436554 << 4), typeof(RequestIdDelegate));
            _requestIdInternal((int)objectId);

            return true;
        }

        public Promise<RequestIdResult> RequestId(uint objectId) {
            var promise = new Promise<RequestIdResult>(_log, _manager);
            promise.Name = $"RequestId:{objectId:X8}";

            RequestId(objectId, (res) => {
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

        public bool SalvagePanelAdd(uint objectId, Action<SalvagePanelAddResult> callback = null) {
            // /ub lexec game.actions.salvagePanelAdd(0x800A7CDA).finally(function(res) print("SalvagePanelAdd Result: "..tostring(res)) end)

            var sCallback = CreateCallback(callback);

            // todo: check for ust

            // item must exist
            if (!Core.Actions.IsValidObject((int)objectId)) {
                sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.InvalidObject, false, objectId));
                return false;
            }
            
            // item must be salvageable
            var wo = Core.WorldFilter[(int)objectId];
            if (wo.Values(LongValueKey.Material) == 0) {
                sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.UnsalvageableItem, false, objectId));
                return false;
            }

            Core.Actions.SalvagePanelAdd((int)objectId);
            sCallback?.Invoke(new SalvagePanelAddResult(SalvagePanelAddError.None, true, objectId));

            return true;
        }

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

        public bool SalvagePanelSalvage(Action<SalvagePanelSalvageResult> callback = null) {
            // /ub lexec game.actions.salvagePanelSalvage().finally(function(res) print("SalvagePanelSalvage Result: "..tostring(res)) end)

            var sCallback = CreateCallback(callback);
            var salvagedIds = new List<uint>();
            var awaitingItemDestroy = new List<uint>();

            EventHandler<Inventory_CreateTinkeringTool_C2S_EventArgs> handleCreateTinkeringTool = null;
            EventHandler<Item_ServerSaysRemove_S2C_EventArgs> handleServerSaysRemove = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Inventory_CreateTinkeringTool_C2S -= handleCreateTinkeringTool;
                FilterCore.Scripts.MessageHandler.Item_ServerSaysRemove_S2C -= handleServerSaysRemove;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new SalvagePanelSalvageResult(SalvagePanelSalvageError.TimedOut, false, salvagedIds) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleCreateTinkeringTool = (s, e) => {
                // if (e.Data.toolID == ust.Id) {
                salvagedIds.AddRange(e.Data.items.items);
                awaitingItemDestroy.AddRange(e.Data.items.items);
                // }
            };

            handleServerSaysRemove = (s, e) => {
                awaitingItemDestroy.Remove(e.Data.objectID);

                if (awaitingItemDestroy.Count == 0) {
                    sCallback?.Invoke(new SalvagePanelSalvageResult(SalvagePanelSalvageError.None, true, salvagedIds));
                }
            };

            FilterCore.Scripts.MessageHandler.Inventory_CreateTinkeringTool_C2S += handleCreateTinkeringTool;
            FilterCore.Scripts.MessageHandler.Item_ServerSaysRemove_S2C += handleServerSaysRemove;

            Core.Actions.SalvagePanelSalvage();

            return true;
        }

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

        public bool SelectObject(uint objectId, Action<SelectObjectResult> callback = null) {
            // /ub lexec game.actions.selectObject(0x800A7CDA).finally(function(res) print("SelectObject Result: "..tostring(res)) end)

            var sCallback = CreateCallback(callback);

            // item must exist
            if (!Core.Actions.IsValidObject((int)objectId)) {
                sCallback?.Invoke(new SelectObjectResult(SelectObjectError.InvalidObject, false, objectId));
                return false;
            }

            Core.Actions.SelectItem((int)objectId);
            sCallback?.Invoke(new SelectObjectResult(SelectObjectError.None, true, objectId));

            return true;
        }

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

        public bool UseObject(uint objectId, Action<UseObjectResult> callback = null) {
            // /ub mexec chatbox[`/ub lexec objectId =`+hexstr[wobjectgetid[wobjectgetselection[]]]]
            // /ub lexec return game.actions.useObject(objectId).finally(function(res) print("SelectObject Result: "..tostring(res)) end)

            var sCallback = CreateCallback(callback);

            // todo: we need to check if we are initiating movement towards the object, and increase the timeout accordingly
            sCallback.Timeout = TimeSpan.FromSeconds(10);

            // check busy
            if (IsBusy()) {
                sCallback?.Invoke(new UseObjectResult(UseObjectError.TooBusy, false, objectId));
                return false;
            }

            // item must exist
            if (!Core.Actions.IsValidObject((int)objectId)) {
                sCallback?.Invoke(new UseObjectResult(UseObjectError.InvalidObject, false, objectId));
                return false;
            }

            EventHandler<Item_UseDone_S2C_EventArgs> handleUseDone = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Item_UseDone_S2C -= handleUseDone;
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

            FilterCore.Scripts.MessageHandler.Item_UseDone_S2C += handleUseDone;

            Core.Actions.UseItem((int)objectId, 0);

            return true;
        }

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

        public bool SetAutorun(bool enabled, Action<SetAutorunResult> callback = null) {
            // /ub lexec return game.actions.setAutorun(true).finally(function(res) print("SetAutorun Result: "..tostring(res)) end)

            var sCallback = CreateCallback(callback);

            Core.Actions.SetAutorun(enabled);
            sCallback?.Invoke(new SetAutorunResult(SetAutorunError.None, true, enabled));

            return true;
        }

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

        public bool TradeAccept(Action<TradeAcceptResult> callback = null) {
            var sCallback = CreateCallback(callback);

            // todo: we need to check if we are initiating movement towards the object, and increase the timeout accordingly
            sCallback.Timeout = TimeSpan.FromSeconds(10);

            // must be trading
            if (!_manager.GameState.CharacterState.Trade.Exists) {
                sCallback?.Invoke(new TradeAcceptResult(TradeAcceptError.NoTradePartner, false));
                return false;
            }

            EventHandler<Trade_AcceptTrade_S2C_EventArgs> handleAcceptTrade = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Trade_AcceptTrade_S2C -= handleAcceptTrade;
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

            FilterCore.Scripts.MessageHandler.Trade_AcceptTrade_S2C += handleAcceptTrade;

            Core.Actions.TradeAccept();

            return true;
        }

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

        public bool TradeAdd(uint objectId, Action<TradeAddResult> callback = null) {
            var sCallback = CreateCallback(callback);

            // todo: we need to check if we are initiating movement towards the object, and increase the timeout accordingly
            sCallback.Timeout = TimeSpan.FromSeconds(10);

            // must be trading
            if (!_manager.GameState.CharacterState.Trade.Exists) {
                sCallback?.Invoke(new TradeAddResult(TradeAddError.NoTradePartner, false, objectId));
                return false;
            }

            // item must exist
            if (!Core.Actions.IsValidObject((int)objectId)) {
                sCallback?.Invoke(new TradeAddResult(TradeAddError.InvalidObject, false, objectId));
                return false;
            }

            EventHandler<Trade_AddToTrade_S2C_EventArgs> handleAddToTrade = null;
            EventHandler<Trade_TradeFailure_S2C_EventArgs> handleTradeAddFailure = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Trade_AddToTrade_S2C -= handleAddToTrade;
                FilterCore.Scripts.MessageHandler.Trade_TradeFailure_S2C -= handleTradeAddFailure;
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

            FilterCore.Scripts.MessageHandler.Trade_AddToTrade_S2C += handleAddToTrade;
            FilterCore.Scripts.MessageHandler.Trade_TradeFailure_S2C += handleTradeAddFailure;

            Core.Actions.TradeAdd((int)objectId);

            return true;
        }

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

        public bool TradeDecline(Action<TradeDeclineResult> callback = null) {
            var sCallback = CreateCallback(callback);

            // todo: we need to check if we are initiating movement towards the object, and increase the timeout accordingly
            sCallback.Timeout = TimeSpan.FromSeconds(10);

            // must be trading
            if (!_manager.GameState.CharacterState.Trade.Exists) {
                sCallback?.Invoke(new TradeAcceptResult(TradeAcceptError.NoTradePartner, false));
                return false;
            }

            EventHandler<Trade_DeclineTrade_S2C_EventArgs> handleDeclineTrade = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Trade_DeclineTrade_S2C += handleDeclineTrade;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new TradeAcceptResult(TradeAcceptError.TimedOut, false) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleDeclineTrade = (s, e) => {
                if (e.Data.sourceID == _manager.GameState.CharacterId) {
                    sCallback?.Invoke(new TradeAcceptResult(TradeAcceptError.None, true));
                }
            };

            FilterCore.Scripts.MessageHandler.Trade_DeclineTrade_S2C += handleDeclineTrade;

            Core.Actions.TradeDecline();

            return true;
        }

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

        public bool TradeEnd(Action<TradeEndResult> callback = null) {
            var sCallback = CreateCallback(callback);

            // todo: we need to check if we are initiating movement towards the object, and increase the timeout accordingly
            sCallback.Timeout = TimeSpan.FromSeconds(10);

            // must be trading
            if (!_manager.GameState.CharacterState.Trade.Exists) {
                sCallback?.Invoke(new TradeEndResult(TradeEndError.NoTradePartner, false));
                return false;
            }

            EventHandler<Trade_CloseTrade_S2C_EventArgs> handleCloseTrade = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Trade_CloseTrade_S2C -= handleCloseTrade;
            });
            sCallback.HandleTimeout = new Action(() => {
                sCallback?.Invoke(new TradeEndResult(TradeEndError.TimedOut, false) {
                    ErrorString = $"Timed out ({sCallback.Timeout.TotalSeconds} seconds)"
                });
            });

            handleCloseTrade = (s, e) => {
                sCallback?.Invoke(new TradeEndResult(TradeEndError.None, true));
            };

            FilterCore.Scripts.MessageHandler.Trade_CloseTrade_S2C += handleCloseTrade;

            Core.Actions.TradeEnd();

            return true;
        }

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

        public bool TradeReset(Action<TradeResetResult> callback = null) {
            var sCallback = CreateCallback(callback);
            sCallback.Timeout = TimeSpan.FromSeconds(2);

            // must be trading
            if (!_manager.GameState.CharacterState.Trade.Exists) {
                sCallback?.Invoke(new TradeResetResult(TradeResetError.NoTradePartner, false));
                return false;
            }

            EventHandler<Trade_ResetTrade_S2C_EventArgs> handleResetTrade = null;

            sCallback.CleanupAction = new Action(() => {
                FilterCore.Scripts.MessageHandler.Trade_ResetTrade_S2C -= handleResetTrade;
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

            FilterCore.Scripts.MessageHandler.Trade_ResetTrade_S2C += handleResetTrade;

            Core.Actions.TradeReset();

            return true;
        }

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
