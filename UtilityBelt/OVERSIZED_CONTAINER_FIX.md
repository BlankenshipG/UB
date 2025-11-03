# Oversized Container Fix

## Problem
When taking items from an oversized chest (one with too many slots), the game would crash with:
```
System.ArgumentOutOfRangeException: Index must be within the bounds of the List.
Parameter name: index
   at System.Collections.ObjectModel.Collection1.Insert(Int32 index, T item)
   at UtilityBelt.Scripting.Lib.WorldState.MessageHandler_Item_ServerSaysContainID_S2C
```

## Root Cause
The error occurs in the `UtilityBelt.Helper.dll`'s `WorldState` class. When an item is moved from a container, the code tries to insert the item at a specific index in a collection. For oversized containers (with more slots than expected), this index can be out of bounds.

## Solution
Created a new `HelperPatches` tool that uses Harmony to patch the problematic method. The patch:

1. Catches `ArgumentOutOfRangeException` exceptions in `WorldState.MessageHandler_Item_ServerSaysContainID_S2C`
2. Logs the error to help with debugging
3. Suppresses the exception to prevent the crash
4. Shows a warning message to the user

## Files Changed

### New Files
- `Tools/HelperPatches.cs` - New tool that applies Harmony patches to UBHelper.dll

### Modified Files
- `UtilityBelt.cs` - Added `HelperPatches` property to register the tool

## How It Works
The `HelperPatches` tool automatically loads when UtilityBelt starts and applies a Harmony finalizer patch to the problematic method. When an `ArgumentOutOfRangeException` occurs:

1. The exception is caught by the finalizer
2. An error message is logged: `"Caught ArgumentOutOfRangeException in WorldState.MessageHandler_Item_ServerSaysContainID_S2C"`
3. A chat message is displayed: `"Handled oversized container error - container may not display correctly"`
4. The exception is suppressed (returns null) to prevent the crash

## Testing
To test the fix:
1. Close the game (Asheron's Call)
2. Rebuild the project: `dotnet build UtilityBelt.csproj -c Release`
3. Restart the game
4. Try taking items from an oversized container
5. The game should no longer crash, though the container display may not be perfect

## Notes
- The container may not display perfectly after this fix, but it won't crash
- The error is logged so we can investigate further if needed
- This is a defensive fix that handles the symptom; the root cause is in UtilityBelt.Helper.dll which would need to be updated separately for a complete fix





