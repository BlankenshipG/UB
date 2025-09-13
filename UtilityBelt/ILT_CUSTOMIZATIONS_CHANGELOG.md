# UtilityBelt ILT Customizations - New Features & Improvements

## 🎉 **Version 1.0.0-ILT-Customizations**

This document outlines all the new features, improvements, and bug fixes added to UtilityBelt for the Infinite Leaftide server and beyond.

---

## 🆕 **Major New Features**

### **1. HealingBuddy Tool (Formerly DuleHealer)**
- **Smart Pet Selection**: Choose between "Dule in a Box" and "Healing Buddy" pets
- **New Command**: `/ub healingbuddy` with subcommands:
  - `/ub healingbuddy` - Toggle the tool on/off
  - `/ub healingbuddy pettype [dule|healingbuddy]` - Set preferred pet type
  - `/ub healingbuddy help` - Show all available commands
- **Automatic Healing**: Automatically summons healing pets when health drops below threshold
- **Smart Pet Management**: Automatically despawns and respawns pets for continuous healing
- **Configurable Settings**: Health threshold, respawn delay, and pet type preferences

### **2. Enhanced MiniRemote Interface**
- **Redesigned Layout**: Tall and narrow design for better space utilization
- **Streamlined Interface**: Action buttons moved to main LeaftideView for better organization
- **Focused Purpose**: Now primarily for portal gems and statistics display
- **Improved Portal Gem Buttons**: 
  - Wider buttons (32px) with proper 5px spacing
  - Better organized in 2-column grid
  - New portal gem buttons: TL, WW, TN, Sub (renamed from AM)
- **Enhanced Statistics Display**: 
  - Per-hour XP, Luminance, and Coin earning rates
  - New "Lum5" row showing 5-minute rolling average luminance
  - Real-time updates and calculations
- **Persistent Window Settings**: Remembers position and size across sessions and hot reloads
- **Compact Design**: Reduced height from 520px to 400px for better screen real estate

### **3. Reorganized Tool Controls**
- **Centralized Settings**: All tool toggles now in the main LeaftideView for better organization
- **Logical Grouping**: Tools organized by function (Core Tools, Combat & Buffs, Future Features)
- **Better UX**: Users can find all tool controls in one centralized location
- **Improved Layout**: 
  - First column: Core tools (Dispel, HealingBuddy, Enlighten, StatusHUD)
  - Second column: Combat & buffs (Chunk Aetheria, SurgingStrength, Chunk Corrupted, Clap)
  - Third column: Reserved for future features

### **4. SurgingStrength Tool Enhancements**
- **Always Active Mode**: Default 15-second cooldown (reduced from 30 seconds)
- **New "Stay Active" Setting**: Casts immediately when spell expires instead of waiting for cooldown
- **Enhanced UI Controls**: 
  - Stay Active checkbox
  - Configurable cooldown settings
  - Real-time status display
- **New Commands**: 
  - `/ub surgingstrength stayactive` - Toggle Stay Active mode
  - `/ub surgingstrength cooldown [seconds]` - Set custom cooldown

### **5. XP Calculator Tool Improvements**
- **Fixed Message Eating**: XP cost messages are now properly captured and processed
- **Improved Initialization**: Better timing and initialization order management
- **Enhanced Data Collection**: More reliable XP data gathering from `/xp all` commands
- **Better Error Handling**: Improved null checks and error recovery

---

## 🔧 **Technical Improvements**

### **UI & Interface**
- **Better Button Mappings**: Improved tool integration with UI controls
- **Enhanced Error Handling**: More robust null checks and exception handling
- **Improved Logging**: Reduced verbose logging, better debug information
- **Window Persistence**: Better handling of window positions and sizes

### **Performance & Stability**
- **Initialization Order**: Fixed tool initialization timing issues
- **Memory Management**: Better resource cleanup and disposal
- **Event Handling**: Improved event registration and cleanup
- **Hot Reload Support**: Better handling of plugin reloads without losing settings

---

## 🐛 **Bug Fixes**

### **Critical Fixes**
- **XP Allocation Commands**: Fixed broken attribute raising buttons (now uses correct `/attr` commands)
- **Client UI Initialization**: Resolved "ClientUIProfilesCombo is null" errors
- **Duplicate Initialization**: Prevented tools from initializing multiple times
- **Message Processing**: Fixed XP cost message eating and processing

### **UI Fixes**
- **MiniRemote Resizing**: Fixed window size changes during hot reload
- **Button Functionality**: Restored all portal gem button functionality
- **Display Issues**: Fixed "Total XP:" display width for large values
- **Layout Problems**: Resolved button overlap and spacing issues

---

## 📱 **New Commands & Controls**

### **HealingBuddy Commands**
```
/ub healingbuddy                    - Toggle healing pet automation
/ub healingbuddy pettype dule       - Use Dule in a Box pets
/ub healingbuddy pettype healingbuddy - Use Healing Buddy pets
/ub healingbuddy help               - Show all commands
```

### **SurgingStrength Commands**
```
/ub surgingstrength stayactive      - Toggle immediate casting mode
/ub surgingstrength cooldown 15     - Set custom cooldown (seconds)
/ub surgingstrength help            - Show all commands
```

### **XP Calculator Commands**
```
/xp all                             - Refresh XP cost data
/ub xpdebug                         - Show debug information
```

---

## 🎮 **How to Use New Features**

### **Getting Started with HealingBuddy**
1. Open the Leaftide tab in UtilityBelt
2. Check "Auto-Healing Buddy" to enable
3. Choose your preferred pet type (Dule or Healing Buddy)
4. Set your health threshold (default: 80%)
5. The tool will automatically manage healing pets

### **Using the Enhanced MiniRemote**
1. The MiniRemote now has a tall, narrow design focused on statistics and portal gems
2. Portal gem buttons are organized in a 2-column grid
3. Statistics update in real-time showing per-hour rates
4. Window position and size are automatically saved
5. **Note**: Action buttons (Dispel, HealingBuddy, etc.) are now in the main LeaftideView tab

### **Accessing Tool Controls**
1. Open the Leaftide tab in UtilityBelt
2. All tool toggles are now organized in the Main page:
   - **Core Tools**: Auto-Dispel, Auto-Healing Buddy, Auto-Enlighten, StatusHUD controls
   - **Combat & Buffs**: Auto-Chunk Aetheria, Surging Strength, Auto-Chunk Corrupted, Auto-Clap
   - **Future Features**: Reserved for upcoming tools
3. Use the individual tool tabs (like "Sur Str") for detailed settings

### **Configuring SurgingStrength**
1. Open the "Sur Str" tab in Leaftide settings
2. Enable "Stay Active" for immediate spell recasting
3. Adjust cooldown settings as needed
4. Use the "Now" button for immediate casting

---

## 🔄 **Migration Notes**

### **From Previous Versions**
- **DuleHealer users**: Your settings will automatically migrate to HealingBuddy
- **MiniRemote users**: Your window position will be preserved
- **XP Calculator users**: All existing data will be maintained

### **Settings Changes**
- New settings are automatically created with sensible defaults
- Existing settings are preserved and enhanced
- No manual migration required

---

## 🚀 **Performance Improvements**

- **Reduced Logging**: Less verbose output for better performance
- **Optimized Initialization**: Faster plugin startup
- **Better Memory Usage**: Improved resource management
- **Enhanced Stability**: Fewer crashes and errors

---

## 📋 **System Requirements**

- **UtilityBelt Version**: 1.0.0-ILT-Customizations or higher
- **Server**: Compatible with Infinite Leaftide and similar servers
- **Game Version**: Asheron's Call with Decal support
- **Memory**: No additional requirements beyond base UtilityBelt

---

## 🆘 **Troubleshooting**

### **Common Issues**
- **HealingBuddy not working**: Check that you have the correct pet type selected
- **MiniRemote not saving position**: Try restarting the plugin
- **XP buttons not working**: Ensure you have unassigned XP available

### **Getting Help**
- Check the in-game help commands for each tool
- Review the tool status displays for error information
- Use `/ub [toolname] help` for detailed command information

---

## 🎯 **Future Enhancements**

- **Additional Pet Types**: Support for more healing pet varieties
- **Enhanced Statistics**: More detailed performance tracking
- **Customizable Layouts**: User-configurable MiniRemote arrangements
- **Advanced Automation**: More sophisticated healing and buff management

---

*This changelog covers all major changes from the master branch to ILT_Customizations. For detailed technical information, refer to the source code or contact the development team.*
