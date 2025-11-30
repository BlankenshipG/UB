# PackSorter Tool

## Overview
PackSorter automatically organizes items from your main backpack into designated side pack slots based on customizable rules.

## Features
- **Rule-based sorting**: Define which items go into which pack slot (0-7)
- **First-match-wins priority**: Rules are checked top-to-bottom
- **Multiple match types**: Name contains, exact name, regex, object class, VTank rules
- **Profile system**: Save and load different sorting configurations
- **Auto-cram**: Optionally compress packs after sorting
- **GUI editor**: Visual interface to configure sorting rules

## Commands

### Sort Items
```
/ub packsort                 # Sort using current profile
/ub packsort <profile>       # Sort using specified profile
```

### View Rules
```
/ub packsortshow             # Display current sorting rules
```

### Manage Profiles
```
/ub packsortlist             # List all available profiles
/ub packsortreload           # Reload current profile from disk
```

### GUI
```
/ub set PackSorter.WindowVisible true    # Open configuration window
```

## How It Works

1. **Pack Slot Numbers**: Side packs are numbered 0-7 from top to bottom
2. **Rule Priority**: Rules within each pack slot are checked in order
3. **First Match Wins**: When an item matches a rule, it's moved to that pack and no further rules are checked
4. **Profile Storage**: Profiles are saved as JSON files in `UtilityBelt/packsorter/`

## Rule Match Types

- **NameContains**: Item name contains the pattern (case-insensitive)
  - Example: `Arrow` matches "Greater Arrow", "Arrow Shaft", etc.
  
- **NameEquals**: Item name exactly matches the pattern (case-insensitive)
  - Example: `Prismatic Taper` matches only exact name
  
- **NameRegex**: Item name matches a regular expression
  - Example: `.*Arrow.*|.*Quarrel.*` matches arrows and quarrels
  
- **ObjectClass**: Item's object class matches
  - Example: `Armor`, `MeleeWeapon`, `MissileWeapon`, etc.
  
- **VTankRule**: Item matches a specific VTank loot rule name
  - Example: `Keep` matches items with VTank "Keep" rule

## Example Profile

```json
{
  "Name": "default",
  "PackSlots": {
    "0": {
      "Name": "Arrows",
      "Rules": [
        { "MatchType": "NameContains", "Pattern": "Arrow" },
        { "MatchType": "NameContains", "Pattern": "Quarrel" }
      ]
    },
    "1": {
      "Name": "Salvage",
      "Rules": [
        { "MatchType": "NameContains", "Pattern": "Salvage" }
      ]
    },
    "2": {
      "Name": "Armor",
      "Rules": [
        { "MatchType": "ObjectClass", "Pattern": "Armor" }
      ]
    }
  }
}
```

## Settings

- **ActiveProfile**: Current profile name (default: "default")
- **AutoCramAfterSort**: Run AutoCram after sorting (default: true)
- **ThinkOnComplete**: Think to yourself when sorting completes (default: false)
- **WindowVisible**: Show/hide configuration window (default: false)

## Usage Tips

1. **Order Matters**: Put specific rules before general ones
   - Good: "Prismatic Taper" before "Taper"
   - Bad: "Taper" before "Prismatic Taper" (would never match prismatic)

2. **Pack Space**: Sorting will skip items if target pack is full

3. **Manual Editing**: Profiles are JSON files that can be edited directly in:
   `UtilityBelt/packsorter/<profile>.json`

4. **Testing**: Use `/ub packsortshow` to verify your rules before running

## Example Workflow

1. Open GUI: `/ub set PackSorter.WindowVisible true`
2. Add pack slot 0 named "Arrows"
3. Add rule: NameContains = "Arrow"
4. Add rule: NameContains = "Quarrel"
5. Save profile
6. Run: `/ub packsort`
7. All arrows and quarrels move to pack slot 0

## Advanced Examples

### Priority-based Sorting
```json
{
  "0": {
    "Name": "High Value",
    "Rules": [
      { "MatchType": "VTankRule", "Pattern": "Keep" }
    ]
  },
  "1": {
    "Name": "Salvage",
    "Rules": [
      { "MatchType": "VTankRule", "Pattern": "Salvage" }
    ]
  }
}
```

### Weapon Sorting
```json
{
  "0": {
    "Name": "Melee Weapons",
    "Rules": [
      { "MatchType": "ObjectClass", "Pattern": "MeleeWeapon" }
    ]
  },
  "1": {
    "Name": "Missile Weapons",
    "Rules": [
      { "MatchType": "ObjectClass", "Pattern": "MissileWeapon" }
    ]
  }
}
```

## Troubleshooting

**Items not moving?**
- Check pack has space
- Verify rule pattern matches item name
- Use `/ub packsortshow` to review rules

**Wrong items moving?**
- Check rule order (first match wins)
- Make specific rules come before general rules

**Profile not found?**
- Profiles are in `UtilityBelt/packsorter/`
- Default profile is created automatically
- Check spelling of profile name


