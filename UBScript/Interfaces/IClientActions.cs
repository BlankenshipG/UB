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
        /// Adds experience towards raising an attribute. For proper verification you'll need to check that the
        /// server responded with an attribute increase message.
        /// </summary>
        /// <param name="attribute">The attribute to spend experience towards</param>
        /// <param name="experienceToSpend">The amount of experience to spend</param>
        /// <param name="callback">Called when the action completes.</param>
        /// <returns>Returns true if the attempt will probably succeed, false if not. (not enough xp, attribute maxed)</returns>
        bool AddAttributeExperience(AttributeID attribute, uint experienceToSpend, Action<AddAttributeExperienceResult> callback = null);
        bool IsBusy();
        bool OpenTrade(uint playerId);
    }


    /*
public interface IClientActions {
    //
    // Summary:
    //     Spends experience points on an attribute.
    //
    // Parameters:
    //   attrib:
    //     The attribute to raise.
    //
    //   experience:
    //     The number of experience points to spend. Cannot be more than the player's unspent
    //     experience.
    public void AddAttributeExperience(AttributeType attrib, int experience);
    //
    // Summary:
    //     Adds a line of text to the default chat window for the specified text color.
    //
    // Parameters:
    //   text:
    //     The text to add to the chat window.
    //
    //   color:
    //     The color ID of the text to add. This also determines in which chat window the
    //     text will appear, as per the user's chat settings.
    public void AddChatText(string text, int color);
    //
    // Summary:
    //     Adds a line of text to the specified chat window.
    //
    // Parameters:
    //   text:
    //     The text to add to the chat window.
    //
    //   color:
    //     The color ID of the text to add.
    //
    //   target:
    //     The chat window where the text will appear.
    //     0 is the default chat window for the given color, 1 is main chat, and 2-5 are
    //     chat tabs #1-4, respectively.
    public void AddChatText(string text, int color, int target);
    //
    // Summary:
    //     Adds text to the default chat window for the specified text color.
    //
    // Parameters:
    //   text:
    //     The text to add to the chat window.
    //
    //   color:
    //     The color ID of the text to add. This also determines in which chat window the
    //     text will appear, as per the user's chat settings.
    public void AddChatTextRaw(string text, int color);
    //
    // Summary:
    //     Adds text to the specified chat window.
    //
    // Parameters:
    //   text:
    //     The text to add to the chat window.
    //
    //   color:
    //     The color ID of the text to add.
    //
    //   target:
    //     The chat window where the text will appear.
    //     0 is the default chat window for the given color, 1 is main chat, and 2-5 are
    //     chat tabs #1-4, respectively.
    public void AddChatTextRaw(string text, int color, int target);
    //
    // Summary:
    //     Spends experience points on a skill.
    //
    // Parameters:
    //   skill:
    //     The skill to raise.
    //
    //   experience:
    //     The number of experience points to spend. Cannot be more than the player's unspent
    //     experience.
    public void AddSkillExperience(SkillType skill, int experience);
    //
    // Summary:
    //     Adds a red status message to the status area at the top of the screen.
    //
    // Parameters:
    //   text:
    //     The status message.
    public void AddStatusText(string text);
    //
    // Summary:
    //     Spends experience points on a vital.
    //
    // Parameters:
    //   vital:
    //     The vital to raise.
    //
    //   experience:
    //     The number of experience points to spend. Cannot be more than the player's unspent
    //     experience.
    public void AddVitalExperience(VitalType vital, int experience);
    //
    // Summary:
    //     Uses one item on another (for crafting, etc.)
    //     This command will fail if the player is busy using an item, casting a spell,
    //     etc. If you are using multiple items, you must wait until the previous action
    //     is complete before attempting to use the next item.
    //
    // Parameters:
    //   useThis:
    //     The GUID of the item to use.
    //
    //   onThis:
    //     The GUID of the target.
    public void ApplyItem(int useThis, int onThis);
    //
    // Summary:
    //     Attempts to wield an item
    //     This command will fail if the player is busy using an item, casting a spell,
    //     etc. If you are using multiple items, you must wait until the previous action
    //     is complete before attempting to use the next item.
    //
    // Parameters:
    //   item:
    //     The GUID of the item to use.
    public void AutoWield(int item);
    //
    // Summary:
    //     Attempts to wield an item
    //     This command will fail if the player is busy using an item, casting a spell,
    //     etc. If you are using multiple items, you must wait until the previous action
    //     is complete before attempting to use the next item.
    //
    // Parameters:
    //   item:
    //     The GUID of the item to use.
    //
    //   slot:
    //     The slot to use
    //
    //   explic:
    //     1 if explicit placement, 0 if automatic placement
    //
    //   notexplic:
    //     0 if explic is 1, 1 if explic is 0
    public void AutoWield(int item, int slot, int explic, int notexplic);
    //
    // Summary:
    //     Attempts to wield an item
    //     This command will fail if the player is busy using an item, casting a spell,
    //     etc. If you are using multiple items, you must wait until the previous action
    //     is complete before attempting to use the next item.
    //
    // Parameters:
    //   item:
    //     The GUID of the item to use.
    //
    //   slot:
    //     The slot to use
    //
    //   explic:
    //     1 if explicit placement, 0 if automatic placement
    //
    //   notexplic:
    //     0 if explic is 1, 1 if explic is 0
    //
    //   zero1:
    //     Zero
    //
    //   zero2:
    //     Zero
    public void AutoWield(int item, int slot, int explic, int notexplic, int zero1, int zero2);
    //
    // Summary:
    //     Causes the player to attempt to cast a spell. The player must be in spellcasting
    //     mode and the spell must be in his spellbook.
    //
    // Parameters:
    //   spellId:
    //     The ID of the spell to cast.
    //
    //   objectId:
    //     The GUID of the target. This is ignored for non-targeted spells, such as self
    //     spells and ring spells.
    public void CastSpell(int spellId, int objectId);
    //
    // Summary:
    //     Releases the resources used by this HooksWrapper. No plugin or filter should
    //     use this function!
    public void Dispose();
    //
    // Summary:
    //     Drop an item from the player's inventory onto the ground.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the item to drop.
    public void DropItem(int objectId);
    //
    // Summary:
    //     Causes the player to turn to the specified heading.
    //
    // Parameters:
    //   heading:
    //     The desired heading (in degrees).
    //
    //   bUnknown:
    //     Unknown.
    //
    // Returns:
    //     Always returns true.
    public bool FaceHeading(double heading, bool bUnknown);
    //
    // Summary:
    //     Disbands the current fellowship.
    public void FellowshipDisband();
    //
    // Summary:
    //     Dismisses another player from the fellowship.
    //
    // Parameters:
    //   lObjectID:
    //     The GUID of the character to remove from the fellowship.
    public void FellowshipDismiss(int lObjectID);
    //
    // Summary:
    //     Give fellowship leadership to a player.
    //
    // Parameters:
    //   lObjectID:
    //     The GUID of the character to become the leader.
    public void FellowshipGrantLeader(int lObjectID);
    //
    // Summary:
    //     Quits the current fellowship.
    public void FellowshipQuit();
    //
    // Summary:
    //     Recruit someone to your fellowship.
    //
    // Parameters:
    //   lObjectID:
    //     The GUID of the character to recruit.
    public void FellowshipRecruit(int lObjectID);
    //
    // Summary:
    //     Opens or closes the fellowship.
    //
    // Parameters:
    //   IsOpen:
    //     True if the fellowship should be made open, false if it should be made closed.
    public void FellowshipSetOpen(bool IsOpen);
    //
    // Summary:
    //     Gives an object from the player's inventory to another player or NPC.
    //
    // Parameters:
    //   lObject:
    //     The GUID of the object to give.
    //
    //   lDestination:
    //     The GUID of the player or NPC to receive the object.
    public void GiveItem(int lObject, int lDestination);
    //
    // Summary:
    //     Sends text to AC's chat parser as if the user had typed the text into the chat
    //     bar. This text will not be sent to other plugins via the Decal.Adapter.Extension.CommandLineText
    //     event, so this function cannot be used to send chat commands to other plugins.
    //
    // Parameters:
    //   text:
    //     The text to send.
    public void InvokeChatParser(string text);
    //
    // Summary:
    //     Checks if the AC client knows about an object GUID. The client must know about
    //     an object for it to be used in other HooksWrapper functions.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the object to check.
    //
    // Returns:
    //     true if the client knows about an object, or false if not.
    public bool IsValidObject(int objectId);
    //
    // Summary:
    //     Logs out the current character and returns to the character selection screen.
    public void Logout();
    //
    // Summary:
    //     Moves an item to the specified pack in the player's inventory.
    //     This command will fail if the player is busy moving an item, casting a spell,
    //     etc. If you are moving multiple items, you must wait until the previous action
    //     is complete before attempting to move the next item.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the object to move.
    //
    //   packId:
    //     The GUID of the destination container.
    //
    //   slot:
    //     The slot within the pack, where 0 is the first slot. If this number is greater
    //     than the number of items in the pack, the object will be placed in the first
    //     unused slot in the pack.
    //
    //   stack:
    //     A flag indicating whether to add the object to a stack in the pack, if one exists.
    public void MoveItem(int objectId, int packId, int slot, bool stack);
    //
    // Summary:
    //     Moves an item to the front of the specified container. If the item is not in
    //     the player's inventory, the destination must be the player's main pack (the GUID
    //     of the player), or one of his side packs.
    //     This command will fail if the player is busy moving an item, casting a spell,
    //     etc. If you are moving multiple items, you must wait until the previous action
    //     is complete before attempting to move the next item.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the item to move.
    //
    //   destinationId:
    //     The GUID of the destination container.
    public void MoveItem(int objectId, int destinationId);
    //
    // Summary:
    //     Moves an item to the specified container, with flags indicating how the move
    //     should be performed.
    //     This command will fail if the player is busy moving an item, casting a spell,
    //     etc. If you are moving multiple items, you must wait until the previous action
    //     is complete before attempting to move the next item.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the object to move.
    //
    //   destinationId:
    //     The GUID of the destination container.
    //
    //   moveFlags:
    //     Flags indicating how the move should be performed.
    public void MoveItem(int objectId, int destinationId, int moveFlags);
    //
    // Summary:
    //     Gets a physics object.
    //
    // Parameters:
    //   objectId:
    //     The ID of the physics object.
    //
    // Returns:
    //     A pointer to a physics object.
    public IntPtr PhysicsObject(int objectId);
    //
    // Summary:
    //     Causes the player to turn to the specified heading.
    //
    // Parameters:
    //   heading:
    //     The desired heading (in radians).
    //
    //   bUnknown:
    //     Unknown
    public bool RadianFaceHeading(double heading, bool bUnknown);
    //
    // Summary:
    //     Adds an identify-request to the end of the request queue.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the object to request an ID for.
    public void RequestId(int objectId);
    //
    // Summary:
    //     Adds a salvagable item to the salvage panel.
    //     The salvage panel does not need to be open for this command, but it does need
    //     to be open for Decal.Adapter.Wrappers.HooksWrapper.SalvagePanelSalvage, and opening
    //     the salvage panel after adding items to it will clear the panel.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the object to add.
    public void SalvagePanelAdd(int objectId);
    //
    // Summary:
    //     Salvages the items in the salvage panel. The salvage panel must be open.
    public void SalvagePanelSalvage();
    //
    // Summary:
    //     Selects an item.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the object to select, or 0 to clear the current selection.
    public void SelectItem(int objectId);
    //
    // Summary:
    //     Turns player's autorun on or off.
    //
    // Parameters:
    //   on:
    //     true to turn on autorun; false to turn it off.
    public void SetAutorun(bool on);
    //
    // Summary:
    //     Attempts to put the player in the specified combat stance. The player must be
    //     wielding the proper weapon type (melee, bow, magic caster) for the given combat
    //     stance.
    //
    // Parameters:
    //   newMode:
    //     The desired combat stance.
    //     1 is out of combat mode; 2 is melee attack mode; 4 is missile attack mode; 8
    //     is magic casting mode.
    public void SetCombatMode(CombatState newMode);
    //
    // Summary:
    //     Moves the mouse cursor to the given coordinates, relative to the AC window.
    //
    // Parameters:
    //   x:
    //     The X-coordinate.
    //
    //   y:
    //     The Y-coordinate.
    public void SetCursorPosition(int x, int y);
    //
    // Summary:
    //     Sets the amount of time that the player can be idle (no mouse or keyboard input)
    //     before AC automatically logs out. The default value is 1200 seconds (20 minutes).
    //
    // Parameters:
    //   timeout:
    //     The idle timeout (in seconds).
    public void SetIdleTime(double timeout);
    //
    // Summary:
    //     Adds a spell to the specified tab on the player's spell bar. The spell must be
    //     in the player's spell book. Each spell tab can contain only one copy of each
    //     spell. Putting a spell onto a tab that already contains that spell will just
    //     move the spell to the new index.
    //
    // Parameters:
    //   tab:
    //     The zero-based tab index to add the spell.
    //
    //   index:
    //     The zero-based slot on the tab to add the spell. If this index is greater than
    //     the number of spells on the tab, the spell will be added to the first unused
    //     slot.
    //
    //   spellId:
    //     The ID of the spell to be added.
    //
    // Remarks:
    //     This function does not always work if you call it multiple times in a loop. Consider
    //     putting the loop in the System.Windows.Forms.Timer.Tick event of a System.Windows.Forms.Timer,
    //     and then running the timer for one tick.
    public void SpellTabAdd(int tab, int index, int spellId);
    //
    // Summary:
    //     Removes a spell from the specified tab on the player's spell bar. This function
    //     can safely be called multiple times in a row with no time delay between calls.
    //
    // Parameters:
    //   tab:
    //     The tab from which to remove the spell.
    //
    //   spellId:
    //     The ID of the spell to be removed.
    public void SpellTabDelete(int tab, int spellId);
    //
    // Summary:
    //     Accepts a trade with another player.
    public void TradeAccept();
    //
    // Summary:
    //     Adds an object to the trade window with another player. The object must be in
    //     the player's inventory.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the object to add.
    public void TradeAdd(int objectId);
    //
    // Summary:
    //     Declines (un-accepts) a trade with another player.
    public void TradeDecline();
    //
    // Summary:
    //     Ends the current trade, leaving the trade window open.
    public void TradeEnd();
    //
    // Summary:
    //     Clears the contents of the trade window.
    public void TradeReset();
    //
    // Summary:
    //     Gets a UIElement instance.
    //
    // Parameters:
    //   TypeID:
    //     The TypeID of the UIElement instance.
    //
    // Returns:
    //     A pointer to the UIElement instance.
    public IntPtr UIElementLookup(UIElementType pUIElementType);
    //
    // Summary:
    //     Sets the position of a UIElement region in the AC window.
    //
    // Parameters:
    //   TypeID:
    //     The TypeID of the UIElement instance.
    //
    //   x:
    //     The x-axis position the UIElement instance.
    //
    //   y:
    //     The y-axis position of the UIElement instance.
    public void UIElementMove(UIElementType pUIElementType, int x, int y);
    //
    // Summary:
    //     Gets the bounding box of a UIElement region in the AC window.
    public Rectangle UIElementRegion(UIElementType pUIElementType);
    //
    // Summary:
    //     Sets the position of a UIElement region in the AC window.
    //
    // Parameters:
    //   TypeID:
    //     The TypeID of the UIElement instance.
    //
    //   width:
    //     The width of the UIElement instance.
    //
    //   height:
    //     The height of the UIElement instance.
    public void UIElementResize(UIElementType pUIElementType, int width, int height);
    //
    // Summary:
    //     Uses an item, such as a potion, healing kit, etc.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the item to use.
    //
    //   useState:
    //     The purpose of this argument is not entirely known. Valid values appear to be
    //     0 and 1: 0 uses an item by itself (like a potion); 1 uses an item on the current
    //     selection.
    //
    // Remarks:
    //     This command will fail if the player is busy using an item, casting a spell,
    //     etc. If you are using multiple items, you must wait until the previous action
    //     is complete before attempting to use the next item.
    public void UseItem(int objectId, int useState);
    //
    // Summary:
    //     Uses an item, such as a potion, healing kit, casts the spell on a wand/orb, etc.
    //
    // Parameters:
    //   objectId:
    //     The GUID of the item to use.
    //
    //   useState:
    //     The purpose of this argument is not entirely known. Valid values appear to be
    //     0 and 1: 0 uses an item by itself (like a potion); 1 uses an item on the current
    //     selection.
    //
    //   useMethod:
    //     The purpose of this argument is not entirely known. It may be a target GUID for
    //     wand/orb spells, or some other flag
    //
    // Remarks:
    //     This command will fail if the player is busy using an item, casting a spell,
    //     etc. If you are using multiple items, you must wait until the previous action
    //     is complete before attempting to use the next item.
    public void UseItem(int objectId, int useState, int useMethod);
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
