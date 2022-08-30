using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Enums;
using UBScript.EventArgs;
using UBScript.Lib;

namespace UBScript.Interfaces {
    /// <summary>
    /// Provides an interface to perform client actions.
    /// </summary>
    public interface IClientActions : IDisposable {
        /// <summary>
        /// Check if your character is busy performing another action (like casting a spell, moving an item, switching combat states, etc).
        /// </summary>
        /// <returns>True if your character is busy, false otherwise</returns>
        bool IsBusy();

        /// <summary>
        /// Adds experience towards raising an attribute.
        /// </summary>
        /// <param name="attribute">The attribute to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <param name="callback">Called when the action completes.</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool AddAttributeExperience(AttributeID attribute, uint experienceToSpend, Action<AddAttributeExperienceResult> callback = null);

        /// <summary>
        /// Adds experience towards raising an attribute.
        /// </summary>
        /// <param name="attribute">The attribute to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <returns>A promise</returns>
        Promise<AddAttributeExperienceResult> AddAttributeExperience(AttributeID attribute, uint experienceToSpend);

        /// <summary>
        /// Adds experience towards raising a skill.
        /// </summary>
        /// <param name="skill">The skill to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <param name="callback">Called when the action completes.</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool AddSkillExperience(SkillID skill, uint experienceToSpend, Action<AddSkillExperienceResult> callback = null);

        /// <summary>
        /// Adds experience towards raising a skill.
        /// </summary>
        /// <param name="skill">The skill to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <returns>A promise</returns>
        Promise<AddSkillExperienceResult> AddSkillExperience(SkillID skill, uint experienceToSpend);

        /// <summary>
        /// Adds experience towards raising a vital.
        /// </summary>
        /// <param name="vital">The vital to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <param name="callback">Called when the action completes.</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool AddVitalExperience(VitalID vital, uint experienceToSpend, Action<AddVitalExperienceResult> callback = null);

        /// <summary>
        /// Adds experience towards raising a vital.
        /// </summary>
        /// <param name="vital">The vital to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <returns>A promise</returns>
        Promise<AddVitalExperienceResult> AddVitalExperience(VitalID vital, uint experienceToSpend);

        /// <summary>
        /// Attempt to use one item on another.
        /// </summary>
        /// <param name="sourceObjectId">source item id</param>
        /// <param name="targetObjectId">target item id</param>
        /// <param name="callback">Called when the action completes.</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool ApplyItem(uint sourceObjectId, uint targetObjectId, Action<ApplyItemResult> callback = null);

        /// <summary>
        /// Attempt to use one item on another.
        /// </summary>
        /// <param name="sourceObjectId">source item id</param>
        /// <param name="targetObjectId">target item id</param>
        /// <returns>A promise</returns>
        Promise<ApplyItemResult> ApplyItem(uint sourceObjectId, uint targetObjectId);

        /// <summary>
        /// Attempt to wield an item (weapons / armor). The item must be in your inventory or the landscape.
        /// </summary>
        /// <param name="objectId">the item id to wield</param>
        /// <param name="slot">The slot to place this item in. -1 for auto</param>
        /// <param name="callback">Called when the action completes.</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool AutoWield(uint objectId, int slot = -1, Action<AutoWieldItemResult> callback = null);

        /// <summary>
        /// Attempt to wield an item (weapons / armor). The item must be in your inventory or the landscape.
        /// </summary>
        /// <param name="objectId">the item id to wield</param>
        /// <param name="slot">The slot to place this item in. -1 for auto</param>
        /// <returns>A Promise</returns>
        Promise<AutoWieldItemResult> AutoWield(uint objectId, int slot=-1);

        /// <summary>
        /// Attempt to cast a spell by id. If this is an untargeted spell, set targetId to 0.
        /// </summary>
        /// <param name="spellId">SpellId to cast</param>
        /// <param name="targetId">TargetId to cast on (if none use 0)</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool CastSpell(uint spellId, uint targetId, Action<CastSpellResult> callback = null);

        /// <summary>
        /// Attempt to cast a spell by id. If this is an untargeted spell, set targetId to 0.
        /// </summary>
        /// <param name="spellId">SpellId to cast</param>
        /// <param name="targetId">TargetId to cast on (if none use 0)</param>
        /// <returns>A Promise</returns>
        Promise<CastSpellResult> CastSpell(uint spellId, uint targetId=0);

        /// <summary>
        /// Try to switch to the specified combat mode. You must have the appropriate weapon type equipped first.
        /// </summary>
        /// <param name="combatMode">CombatMode to switch to</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool SetCombatMode(CombatMode combatMode, Action<SetCombatModeResult> callback = null);

        /// <summary>
        /// Try to switch to the specified combat mode. You must have the appropriate weapon type equipped first.
        /// </summary>
        /// <param name="combatMode">CombatMode to switch to</param>
        /// <returns>A Promise</returns>
        Promise<SetCombatModeResult> SetCombatMode(CombatMode combatMode);

        /// <summary>
        /// Try and drop the specified objectId. It must be in your inventory.
        /// </summary>
        /// <param name="objectId">The objectId to attempt to drop</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool DropItem(uint objectId, Action<DropItemResult> callback = null);

        /// <summary>
        /// Try and drop the specified objectId. It must be in your inventory.
        /// </summary>
        /// <param name="objectId">The objectId to attempt to drop</param>
        /// <returns>A promise</returns>
        Promise<DropItemResult> DropItem(uint objectId);

        /// <summary>
        /// Attempt to create a fellowship.
        /// </summary>
        /// <param name="name">Name of the fellowship</param>
        /// <param name="shareExperience">Wether or not to share experience</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool FellowshipCreate(string name, bool shareExperience, Action<FellowshipCreateResult> callback = null);

        /// <summary>
        /// Attempt to create a fellowship.
        /// </summary>
        /// <param name="name">Name of the fellowship</param>
        /// <param name="shareExperience">Wether or not to share experience</param>
        /// <returns>A promise</returns>
        Promise<FellowshipCreateResult> FellowshipCreate(string name, bool shareExperience);

        /// <summary>
        /// Attempt to disband your current fellowship. You must be the leader.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool FellowshipDisband(Action<FellowshipDisbandResult> callback = null);

        /// <summary>
        /// Attempt to disband your current fellowship. You must be the leader.
        /// </summary>
        /// <returns>A promise</returns>
        Promise<FellowshipDisbandResult> FellowshipDisband();

        /// <summary>
        /// Attempt to dismiss a member from the fellowship. You must be the leader
        /// </summary>
        /// <param name="objectId">The objectId of the member you want to dismiss</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool FellowshipDismiss(uint objectId, Action<FellowshipDismissResult> callback = null);

        /// <summary>
        /// Attempt to dismiss a member from the fellowship. You must be the leader
        /// </summary>
        /// <param name="objectId">The objectId of the member you want to dismiss</param>
        /// <returns>A promise</returns>
        Promise<FellowshipDismissResult> FellowshipDismiss(uint objectId);

        /// <summary>
        /// Attempt to give leadership to another membership of the fellow. You must be the leader.
        /// </summary>
        /// <param name="objectId">The objectId of the member you want to give leadership to.</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool FellowshipGrantLeader(uint objectId, Action<FellowshipGrantLeaderResult> callback = null);

        /// <summary>
        /// Attempt to give leadership to another membership of the fellow. You must be the leader.
        /// </summary>
        /// <param name="objectId">The objectId of the member you want to give leadership to.</param>
        /// <returns>A promise</returns>
        Promise<FellowshipGrantLeaderResult> FellowshipGrantLeader(uint objectId);

        /// <summary>
        /// Attempt to quit your current fellowship.
        /// </summary>
        /// <param name="disband">Wether or not to disband the fellowship while quitting. If you specify true you must be the leader</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool FellowshipQuit(bool disband, Action<FellowshipQuitResult> callback = null);

        /// <summary>
        /// Attempt to quit your current fellowship.
        /// </summary>
        /// <returns>A promise</returns>
        Promise<FellowshipQuitResult> FellowshipQuit(bool disband);

        /// <summary>
        /// Attempt to recruit a member to the fellowship. The fellowship must be open (or you must be the leader).
        /// </summary>
        /// <param name="objectId">The objectId of the player to recruit</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool FellowshipRecruit(uint objectId, Action<FellowshipRecruitResult> callback = null);

        /// <summary>
        /// Attempt to recruit a member to the fellowship. The fellowship must be open (or you must be the leader).
        /// </summary>
        /// <param name="objectId">The objectId of the player to recruit</param>
        /// <returns>A promise</returns>
        Promise<FellowshipRecruitResult> FellowshipRecruit(uint objectId);

        /// <summary>
        /// Attempt to set the openness of the fellowship. Must be the leader.
        /// </summary>
        /// <param name="open">The openness to set the fellowship to</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool FellowshipSetOpen(bool open, Action<FellowshipSetOpenResult> callback = null);

        /// <summary>
        /// Attempt to set the openness of the fellowship. Must be the leader.
        /// </summary>
        /// <param name="open">The openness to set the fellowship to</param>
        /// <returns>A promise</returns>
        Promise<FellowshipSetOpenResult> FellowshipSetOpen(bool open);

        /// <summary>
        /// Attempt to give an item to another player/npc
        /// </summary>
        /// <param name="objectId">The id of the item to give</param>
        /// <param name="targetId">The id of the target</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool GiveItem(uint objectId, uint targetId, Action<GiveItemResult> callback = null);

        /// <summary>
        /// Attempt to give an item to another player/npc
        /// </summary>
        /// <param name="objectId">The id of the item to give</param>
        /// <param name="targetId">The id of the target</param>
        /// <returns>A promise</returns>
        Promise<GiveItemResult> GiveItem(uint objectId, uint targetId);

        /// <summary>
        /// Attempt to send a command to the chat window parser. Other plugins / scripts do not see
        /// these commands. It's more for things like `/ls` or `/say hello`. This is currently really
        /// dumb and will fail on unknown commands, but everything else will trigger the callback after
        /// 500ms.
        /// </summary>
        /// <param name="text">The text to send to the chat parser</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool InvokeChatParser(string text, Action<InvokeChatParserResult> callback = null);

        /// <summary>
        /// Attempt to send a command to the chat window parser. Other plugins / scripts do not see
        /// these commands. It's more for things like `/ls` or `/say hello`. This is currently really
        /// dumb and will fail on unknown commands, but everything else will trigger the callback after
        /// 500ms.
        /// </summary>
        /// <param name="text">The text to send to the chat parser</param>
        /// <returns>A promise</returns>
        Promise<InvokeChatParserResult> InvokeChatParser(string text);

        /// <summary>
        /// Attempt to log out the character
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool Logout(Action<LogoutResult> callback = null);

        /// <summary>
        /// Attempt to log out the character
        /// </summary>
        /// <returns>A promise</returns>
        Promise<LogoutResult> Logout();

        /// <summary>
        /// Attempt to move an item to another container.
        /// </summary>
        /// <param name="objectId">The id of the item to move</param>
        /// <param name="containerId">The id of the container to move the item to</param>
        /// <param name="slot">The slot in the container to place the item. Slot 0 is the first slot.</param>
        /// <param name="stack">Wether or not to attempt to merge a stacked item with an existing stack in the container</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool MoveItem(uint objectId, uint containerId, uint slot, bool stack, Action<MoveItemResult> callback = null);

        /// <summary>
        /// Attempt to move an item to another container.
        /// </summary>
        /// <param name="objectId">The id of the item to move</param>
        /// <param name="containerId">The id of the container to move the item to</param>
        /// <param name="slot">The slot in the container to place the item. Slot 0 is the first slot.</param>
        /// <param name="stack">Wether or not to attempt to merge a stacked item with an existing stack in the container</param>
        /// <returns>A promise</returns>
        Promise<MoveItemResult> MoveItem(uint objectId, uint containerId, uint slot, bool stack);

        /// <summary>
        /// Request assessment data for an object
        /// </summary>
        /// <param name="objectId">The id of the object to request assessment data for</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool RequestId(uint objectId, Action<RequestIdResult> callback = null);

        /// <summary>
        /// Request assessment data for an object
        /// </summary>
        /// <param name="objectId">The id of the object to request assessment data for</param>
        /// <returns>A promise</returns>
        Promise<RequestIdResult> RequestId(uint objectId);

        /// <summary>
        /// Adds a salvageable item to the salvage panel.
        /// </summary>
        /// <param name="objectId">The id of the item to add to the salvage panel</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool SalvagePanelAdd(uint objectId, Action<SalvagePanelAddResult> callback = null);

        /// <summary>
        /// Adds a salvageable item to the salvage panel.
        /// </summary>
        /// <param name="objectId">The id of the item to add to the salvage panel</param>
        /// <returns></returns>
        Promise<SalvagePanelAddResult> SalvagePanelAdd(uint objectId);

        /// <summary>
        /// Salvages the items in the salvage panel
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool SalvagePanelSalvage(Action<SalvagePanelSalvageResult> callback = null);

        /// <summary>
        /// Salvages the items in the salvage panel
        /// </summary>
        /// <returns>A promise</returns>
        Promise<SalvagePanelSalvageResult> SalvagePanelSalvage();

        /// <summary>
        /// Select an item. This call is client side, nothing gets sent to the server.
        /// </summary>
        /// <param name="objectId">The id of the object to select</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool SelectObject(uint objectId, Action<SelectObjectResult> callback = null);

        /// <summary>
        /// Select an item. This call is client side, nothing gets sent to the server.
        /// </summary>
        /// <param name="objectId">The id of the object to select</param>
        /// <returns>A promise</returns>
        Promise<SelectObjectResult> SelectObject(uint objectId);

        /// <summary>
        /// Attempt to use the specified object
        /// </summary>
        /// <param name="objectId">The id of the object to use</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool UseObject(uint objectId, Action<UseObjectResult> callback = null);

        /// <summary>
        /// Attempt to use the specified object
        /// </summary>
        /// <param name="objectId">The id of the object to use</param>
        /// <returns>A promise</returns>
        Promise<UseObjectResult> UseObject(uint objectId);

        /// <summary>
        /// Enable / disable autorunning
        /// </summary>
        /// <param name="enabled">Wether to enable or not</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool SetAutorun(bool enabled, Action<SetAutorunResult> callback = null);

        /// <summary>
        /// Enable / disable autorunning
        /// </summary>
        /// <param name="enabled">Wether to enable or not</param>
        /// <returns>A promise</returns>
        Promise<SetAutorunResult> SetAutorun(bool enabled);

        /// <summary>
        /// Mark the current trade as accepted.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool TradeAccept(Action<TradeAcceptResult> callback = null);

        /// <summary>
        /// Mark the current trade as accepted.
        /// </summary>
        /// <returns>A promise</returns>
        Promise<TradeAcceptResult> TradeAccept();

        /// <summary>
        /// Adds the specified objectId to your side of the trade window
        /// </summary>
        /// <param name="objectId">The id of the object to add</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool TradeAdd(uint objectId, Action<TradeAddResult> callback = null);

        /// <summary>
        /// Adds the specified objectId to your side of the trade window
        /// </summary>
        /// <param name="objectId">The id of the object to add</param>
        /// <returns>A promise</returns>
        Promise<TradeAddResult> TradeAdd(uint objectId);

        /// <summary>
        /// Decline the current trade. This does not end the trade, just removes acceptance.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool TradeDecline(Action<TradeDeclineResult> callback = null);

        /// <summary>
        /// Decline the current trade. This does not end the trade, just removes acceptance.
        /// </summary>
        /// <returns>A promise</returns>
        Promise<TradeDeclineResult> TradeDecline();

        /// <summary>
        /// Ends the current trade.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool TradeEnd(Action<TradeEndResult> callback = null);

        /// <summary>
        /// Ends the current trade.
        /// </summary>
        /// <returns>A promise</returns>
        Promise<TradeEndResult> TradeEnd();

        /// <summary>
        /// Reset the current trade window. Clears all trade items and acceptance on both sides.
        /// </summary>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not.</returns>
        bool TradeReset(Action<TradeResetResult> callback = null);

        /// <summary>
        /// Reset the current trade window. Clears all trade items and acceptance on both sides.
        /// </summary>
        /// <returns>A promise</returns>
        Promise<TradeResetResult> TradeReset();
    }

    /*
public interface IClientActions {
    //
    // Summary:
    //     Adds an item to the list of things to buy from a vendor. A vendor window must
    //     be open to use this command.
    //
    // Parameters:
    //   templateId:
    //     The GUID of the item template or item in the vendor's inventory. Templates are
    //     the generic items sold by vendors, such as spell components or trade notes.
    //
    //   count:
    //     The number of the specified item to add to the buy-list.
    public void VendorAddBuyList(int templateId, int count);
    //
    // Summary:
    //     Adds an item to the list of things to sell to a vendor. A vendor window must
    //     be open, and the item must be in the player's inventory.
    //
    // Parameters:
    //   itemId:
    //     The GUID of the item to add to the sell-list.
    public void VendorAddSellList(int itemId);
    //
    // Summary:
    //     Buys all of the items in the buy-list. The player must have enough pyreals and
    //     slots in the main pack to hold all of the items being bought.
    public void VendorBuyAll();
    //
    // Summary:
    //     Clears the buy-list.
    public void VendorClearBuyList();
    //
    // Summary:
    //     Clears the sell-list.
    public void VendorClearSellList();
    //
    // Summary:
    //     Sells all of the items in the sell-list. The player must have enough slots in
    //     the main pack to hold all of the stacks of pyreals obtained from the sale.
    public void VendorSellAll();
}
    */
}
