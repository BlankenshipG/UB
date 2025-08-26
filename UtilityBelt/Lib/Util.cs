using Decal.Adapter.Wrappers;
using Decal.Filters;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml;
using System.Linq;
using System.Net;
using Decal.Adapter;
using Microsoft.Win32;
using System.Diagnostics;
using System.Text.RegularExpressions;
using Microsoft.DirectX;
using UtilityBelt.Lib;

namespace UtilityBelt {
    public static class Util {
        private static string pluginDirectory;
        private static UtilityBeltPlugin UB;
        public static void Init(UtilityBeltPlugin ub, string assemblyLocation, string storagePath) {
            try {
                if (ub != null && !string.IsNullOrEmpty(assemblyLocation) && !string.IsNullOrEmpty(storagePath)) {
                    UB = ub;
                    AssemblyLocation = assemblyLocation;
                    pluginDirectory = storagePath;
                }
            }
            catch {
                // Initialization failed, continue with defaults
            }
        }

        public static string AssemblyLocation = "";
        public static string AssemblyDirectory { 
            get { 
                try {
                    if (!string.IsNullOrEmpty(AssemblyLocation)) {
                        return System.IO.Path.GetDirectoryName(AssemblyLocation);
                    }
                }
                catch {
                    // Assembly location not initialized yet
                }
                
                // Fallback to current directory if assembly location is not available
                return Environment.CurrentDirectory;
            } 
        }

        private static FileService fileService = null;
        public static FileService FileService {
            get {
                try {
                    if (fileService == null && CoreManager.Current != null) {
                        fileService = CoreManager.Current.Filter<FileService>();
                    }
                }
                catch {
                    // Core manager not initialized yet
                }
                return fileService;
            }
        }

        private static readonly Regex releaseBranchVersion = new Regex(@"^\d+\.\d+.\d+\.release");
        public static string GetVersion(bool includeGitExtras = false) {
            try {
                if (!string.IsNullOrEmpty(AssemblyLocation)) {
                    var productVersion = FileVersionInfo.GetVersionInfo(AssemblyLocation).ProductVersion;

                    // show the short version for release branch builds
                    if (releaseBranchVersion.IsMatch(productVersion) && !includeGitExtras) {
                        return FileVersionInfo.GetVersionInfo(AssemblyLocation).FileVersion;
                    }
                    else {
                        return productVersion;
                    }
                }
            }
            catch (Exception ex) { 
                try {
                    Logger.LogException(ex);
                }
                catch {
                    // Even exception logging failed, ignore
                }
            }

            return "0.0.0";
        }

        public static bool IsReleaseVersion() {
            try {
                System.Reflection.Assembly assembly = System.Reflection.Assembly.GetAssembly(typeof(UtilityBeltPlugin));

                if (assembly != null && !string.IsNullOrEmpty(AssemblyLocation)) {
                    var productVersion = FileVersionInfo.GetVersionInfo(AssemblyLocation).ProductVersion;
                    return releaseBranchVersion.IsMatch(productVersion);
                }
            }
            catch {
                // Assembly system not initialized yet
            }
            return false;
        }

        public static string GetPluginDirectory() {
            try {
                if (!string.IsNullOrEmpty(pluginDirectory)) {
                    return pluginDirectory;
                }
            }
            catch {
                // Plugin directory not initialized yet
            }
            
            // Fallback to assembly directory if plugin directory is not available
            return AssemblyDirectory;
        }

        public static string GetServerDirectory() {
            try {
                if (!string.IsNullOrEmpty(UB.WorldName)) {
                    return Path.Combine(GetPluginDirectory(), UB.WorldName);
                }
            }
            catch {
                // UB system not initialized yet
            }
            return GetPluginDirectory();
        }

        public static string GetCharacterDirectory() {
            try {
                if (!string.IsNullOrEmpty(UB.WorldName) && !string.IsNullOrEmpty(UB.CharacterName)) {
                    String path = Path.Combine(GetPluginDirectory(), UB.WorldName);
                    path = Path.Combine(path, UB.CharacterName);
                    return path;
                }
            }
            catch {
                // UB system not initialized yet
            }
            return GetPluginDirectory();
        }

        public static string GetProfilesDirectory() {
            return Path.Combine(GetPluginDirectory(), "profiles");
        }

        internal static string GetResourcesDirectory() {
            try {
                if (!string.IsNullOrEmpty(AssemblyDirectory)) {
                    return Path.Combine(AssemblyDirectory, "Resources");
                }
            }
            catch {
                // Assembly directory not initialized yet
            }
            
            // Fallback to current directory if assembly directory is not available
            return Path.Combine(Environment.CurrentDirectory, "Resources");
        }

        public static void CreateDataDirectories() {
            try {
                System.IO.Directory.CreateDirectory(GetPluginDirectory());
                try {
                    System.IO.Directory.CreateDirectory(GetCharacterDirectory());
                }
                catch {
                    // Character directory creation failed, continue
                }
                try {
                    System.IO.Directory.CreateDirectory(GetProfilesDirectory());
                }
                catch {
                    // Profiles directory creation failed, continue
                }
            }
            catch {
                // Plugin directory creation failed
            }
        }

        public static void WriteToDebugLog(string message) {
            WriteToLogFile("debug", message, true);
        }

        public unsafe static void WriteToLogFile(string logName, string message, bool addTimestamp = false) {
            if (UtilityBeltPlugin.Instance != null && UtilityBeltPlugin.Instance.Plugin.Debug) {
                // Check if UBLoader is initialized and LogDirectory is available
                string logDirectory = null;
                try {
                    if (UBLoader.FilterCore.Global?.LogDirectory != null) {
                        logDirectory = UBLoader.FilterCore.Global.LogDirectory;
                    }
                }
                catch {
                    // UBLoader not initialized yet
                }
                
                // Fallback to plugin directory if UBLoader directory is not available
                if (string.IsNullOrEmpty(logDirectory)) {
                    logDirectory = GetPluginDirectory();
                }
                
                string logFileName = $"{logDirectory}\\{logName}.{DateTime.Now.ToString("yyyy-MM-dd")}.txt";
                
                // Add null checks for AcClient to prevent crashes
                string worldName = "Unknown";
                string accountHash = "00000000";
                try {
                    if (AcClient.Client.m_instance != null) {
                        var instancePtr = *AcClient.Client.m_instance;
                        if (instancePtr != null) {
                            try {
                                var worldNamePtr = instancePtr->m_worldName;
                                worldName = worldNamePtr.ToString();
                            }
                            catch {
                                // World name not accessible
                            }
                            try {
                                var accountPtr = instancePtr->m_account;
                                accountHash = accountPtr.name.ToString().GetHashCode().ToString("X8");
                            }
                            catch {
                                // Account info not accessible
                            }
                        }
                    }
                }
                catch {
                    // Client not fully initialized yet
                }
                
                string logMessage = $"{(addTimestamp ? DateTime.Now.ToString("yy/MM/dd H:mm:ss ") : null)}[{worldName}:{accountHash}] {message}\r\n";
                try {
                    UBLoader.Lib.File.TryWrite(logFileName, logMessage);
                }
                catch {
                    // UBLoader file system not ready, fallback to standard file operations
                    try {
                        string directory = Path.GetDirectoryName(logFileName);
                        if (!Directory.Exists(directory)) {
                            Directory.CreateDirectory(directory);
                        }
                        File.AppendAllText(logFileName, logMessage);
                    }
                    catch {
                        // If all else fails, just ignore the logging
                    }
                }
                //File.AppendAllText(Path.Combine(Util.GetLogDirectory(), logFileName), message + Environment.NewLine);
            }
        }

        internal static int UnixTimeStamp() {
            try {
                return (Int32)(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1))).TotalSeconds;
            }
            catch {
                // Error occurred during calculation, return 0
                return 0;
            }
        }

        internal static double GetDistance(CoordsObject c1, CoordsObject c2) {
            try {
                return Math.Abs(Math.Sqrt(Math.Pow(c1.NorthSouth - c2.NorthSouth, 2) + Math.Pow(c1.EastWest - c2.EastWest, 2))) * 240;
            }
            catch {
                // Error occurred during calculation, return 0
                return 0.0;
            }
        }

        internal static double GetDistance(Vector3Object v1, Vector3Object v2) {
            try {
                return Math.Abs(Math.Sqrt(Math.Pow(v1.X - v2.X, 2) + Math.Pow(v1.Y - v2.Y, 2) + Math.Pow(v1.Z - v2.Z, 2))) * 240;
            }
            catch {
                // Error occurred during calculation, return 0
                return 0.0;
            }
        }

        internal static double GetDistance(Vector3 v1, Vector3 v2) {
            try {
                return Math.Abs(Math.Sqrt(Math.Pow(v1.X - v2.X, 2) + Math.Pow(v1.Y - v2.Y, 2) + Math.Pow(v1.Z - v2.Z, 2))) * 240;
            }
            catch {
                // Error occurred during calculation, return 0
                return 0.0;
            }
        }

        internal static int GetChatId() {
            try {
                if (UB.PluginName != null) {
                    return UB.PluginName.GetHashCode() & int.MaxValue;
                }
            }
            catch {
                // Plugin name not initialized yet
            }
            return 0;
        }

        public static Object GetPropValue(this Object obj, String name) {
            try {
                if (obj == null || string.IsNullOrEmpty(name)) { return null; }
                
                foreach (String part in name.Split('.')) {
                    if (obj == null) { return null; }

                    Type type = obj.GetType();
                    PropertyInfo info = type.GetProperty(part);
                    if (info == null) { return null; }

                    obj = info.GetValue(obj, null);
                }
                return obj;
            }
            catch {
                // Reflection operation failed, return null
                return null;
            }
        }

        public static T GetFieldValue<T>(this Object obj, String name) {
            try {
                Object retval = GetFieldValue(obj, name);
                //if (retval == null) { return default(T); }

                // throws InvalidCastException if types are incompatible
                return (T)retval;
            }
            catch {
                // Reflection operation failed, return default
                return default(T);
            }
        }

        public static Object GetFieldValue(this Object obj, String name) {
            try {
                if (obj == null || string.IsNullOrEmpty(name)) { return null; }
                
                foreach (String part in name.Split('.')) {
                    if (obj == null) { return null; }

                    Type type = obj.GetType();
                    FieldInfo info = type.GetField(part);
                    if (info == null) { return null; }

                    obj = info.GetValue(obj);
                }
                return obj;
            }
            catch {
                // Reflection operation failed, return null
                return null;
            }
        }

        public static T GetPropValue<T>(this Object obj, String name) {
            try {
                Object retval = GetPropValue(obj, name);
                //if (retval == null) { return default(T); }

                // throws InvalidCastException if types are incompatible
                return (T)retval;
            }
            catch {
                // Reflection operation failed, return default
                return default(T);
            }
        }

        public static int GetOverallSlot(WorldObject wo) { //Just for sorting for now. TODO: math real numbers, based on actual pack slots
            try {
                if (wo.Container == (UB.Core?.CharacterFilter?.Id ?? 0))
                    return wo.Values(LongValueKey.Slot, 0);
                if (wo.Container == 0 || UB.Core?.WorldFilter?[wo.Container] == null)
                    return int.MaxValue;
                return wo.Values(LongValueKey.Slot, 0) + 1000 + (100 * UB.Core.WorldFilter[wo.Container].Values(LongValueKey.Slot, 0));
            }
            catch {
                // Core system not initialized yet, return max value
                return int.MaxValue;
            }
        }
        public static string GetItemLocation(int id) {
            try {
                if (id == 0 || UB.Core?.WorldFilter?[id] == null)
                    return "Does Not Exist";
                WorldObject wo = UB.Core.WorldFilter[id];
                if (wo.Container == 0)
                    return wo.Coordinates().ToString();
                string location = "";
                if (wo.Container == (UB.Core?.CharacterFilter?.Id ?? 0))
                    return $"Main Pack";
                try {
                    wo = UB.Core.WorldFilter[wo.Container];
                    if (wo != null && wo.Container != 0) {
                        location = $"{wo.Name} #{1 + wo.Values(LongValueKey.Slot, 0)} => {location}";
                        wo = UB.Core.WorldFilter[wo.Container];
                    }
                    if (wo != null && wo.Id != (UB.Core?.CharacterFilter?.Id ?? 0))
                        location = $"{wo.Name}[{wo.Coordinates().ToString()}] => {location}";
                }
                catch {
                    // World filter not ready, return basic location
                    return wo.Coordinates().ToString();
                }
                return location.Substring(0, location.Length - 4);
            }
            catch {
                // Core system not initialized yet, return unknown location
                return "Unknown Location";
            }
        }
        internal static string GetVTankProfilesDirectory() {
            var defaultPath = @"C:\Games\VirindiPlugins\VirindiTank\";
            try {
                var path = Registry.LocalMachine.OpenSubKey("Software\\Decal\\Plugins\\{642F1F48-16BE-48BF-B1D4-286652C4533E}").GetValue("ProfilePath").ToString();

                if (!string.IsNullOrEmpty(path)) {
                    return path;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }

            return defaultPath;
        }

        internal static int GetItemCountInInventoryByName(string name) {
            int count = 0;
            try {
                using (var inv = UB.Core?.WorldFilter?.GetInventory()) {
                    if (inv != null) {
                        foreach (var wo in inv) {
                            if (wo.Name == name) {
                                if (wo.Values(LongValueKey.StackCount, 0) > 0) {
                                    count += wo.Values(LongValueKey.StackCount);
                                }
                                else {
                                    ++count;
                                }
                            }
                        }
                    }
                }
            }
            catch {
                // Core system not initialized yet
            }
            return count;
        }

        internal static int GetItemCountInInventoryByObjectClass(ObjectClass objectClass) {
            int count = 0;
            try {
                using (var inv = UB.Core?.WorldFilter?.GetInventory()) {
                    if (inv != null) {
                        foreach (var wo in inv) {
                            if (wo.ObjectClass == objectClass) {
                                if (wo.Values(LongValueKey.StackCount, 0) > 0) {
                                    count += wo.Values(LongValueKey.StackCount);
                                }
                                else {
                                    ++count;
                                }
                            }
                        }
                    }
                }
            }
            catch {
                // Core system not initialized yet
            }
            return count;
        }

        public static double GetFriendlyBurden() {
            try {
                if (CoreManager.Current?.CharacterFilter != null) {
                    int burdenAugs = CoreManager.Current.CharacterFilter.GetCharProperty((int)Augmentations.MightSeventhMule);
                    int strength = CoreManager.Current.CharacterFilter.EffectiveAttribute[CharFilterAttributeType.Strength];
                    double burdenUnits = CoreManager.Current.CharacterFilter.BurdenUnits;
                    double capacity = (150 * strength) + (strength * burdenAugs * 30);
                    double friendlyBurden = burdenUnits / capacity * 100;
                    return friendlyBurden;
                }
            }
            catch {
                // Core manager not initialized yet
            }
            return 0.0;
        }

        internal static bool IsItemSafeToGetRidOf(int id) {
            try {
                return IsItemSafeToGetRidOf(UB.Core?.WorldFilter?[id]);
            }
            catch {
                // Core system not initialized yet
                return false;
            }
        }

        internal static bool IsItemSafeToGetRidOf(WorldObject wo) {
            try {
                if (wo == null) return false;

                // skip attuned
                if (wo.Values(LongValueKey.Attuned, 0) > 1) return false;

                // skip retained
                if (wo.Values(BoolValueKey.Retained, false) == true) return false;

                // skip packs
                if (wo.ObjectClass == ObjectClass.Container) return false;

                // skip foci
                if (wo.ObjectClass == ObjectClass.Foci) return false;

                // skip equipped
                if (wo.Values(LongValueKey.EquippedSlots, 0) > 0) return false;

                // skip wielded
                if (wo.Values(LongValueKey.Slot, -1) == -1) return false;

                // skip tinkered
                if (wo.Values(LongValueKey.NumberTimesTinkered, 0) > 1) return false;

                // skip imbued
                if (wo.Values(LongValueKey.Imbued, 0) > 1) return false;

                // skip inscribed
                if (!string.IsNullOrEmpty(wo.Values(StringValueKey.Inscription))) return false;

                return true;
            }
            catch {
                // Object property access failed, assume unsafe
                return false;
            }
        }

        internal static int PyrealCount() {
            int total = 0;
            try {
                using (var inv = UB.Core?.WorldFilter?.GetInventory()) {
                    if (inv != null) {
                        foreach (var wo in inv) {
                            if (wo.Values(LongValueKey.Type, 0) == 273/* pyreals */) {
                                try {
                                    var stackCount = (new UBHelper.Weenie(wo.Id)).StackCount;
                                    total += stackCount;
                                }
                                catch {
                                    // Weenie system not ready, assume stack count of 1
                                    total += 1;
                                }
                            }
                        }
                    }
                }
            }
            catch {
                // Core system not initialized yet
            }
            return total;
        }


        [DllImport("Decal.dll")]
        static extern int DispatchOnChatCommand(ref IntPtr str, [MarshalAs(UnmanagedType.U4)] int target);

        public static bool Decal_DispatchOnChatCommand(string cmd) {
            IntPtr bstr = Marshal.StringToBSTR(cmd);

            try {
                bool eaten = (DispatchOnChatCommand(ref bstr, 1) & 0x1) > 0;

                return eaten;
            }
            finally {
                Marshal.FreeBSTR(bstr);
            }
        }

        /// <summary>
        /// This will first attempt to send the messages to all plugins. If no plugins set e.Eat to true on the message, it will then simply call InvokeChatParser.
        /// </summary>
        /// <param name="cmd"></param>
        public static void DispatchChatToBoxWithPluginIntercept(string cmd) {
            try {
                if (!Decal_DispatchOnChatCommand(cmd)) {
                    try {
                        if (CoreManager.Current?.Actions != null) {
                            CoreManager.Current.Actions.InvokeChatParser(cmd);
                        }
                    }
                    catch {
                        // Core manager not initialized yet
                    }
                }
            }
            catch {
                // Plugin intercept system not ready
            }
        }

        internal static string GetTilePath() {
            try {
                if (!string.IsNullOrEmpty(AssemblyDirectory)) {
                    return Path.Combine(Path.Combine(AssemblyDirectory, "Resources"), "tiles");
                }
            }
            catch {
                // Assembly directory not initialized yet
            }
            
            // Fallback to current directory if assembly directory is not available
            return Path.Combine(Path.Combine(Environment.CurrentDirectory, "Resources"), "tiles");
        }

        internal static void Think(string message) {
            try {
                try {
                    if (UB.Core?.CharacterFilter?.Name != null) {
                        DispatchChatToBoxWithPluginIntercept(string.Format("/tell {0}, {1}", UB.Core.CharacterFilter.Name, message));
                    }
                }
                catch {
                    // Core system not initialized yet
                }
            }
            catch (Exception ex) { 
                try {
                    Logger.LogException(ex);
                }
                catch {
                    // Even exception logging failed, ignore
                }
            }
        }

        internal static void ThinkOrWrite(string message, bool think = false) {
            try {
                if (think) {
                    try {
                        if (UB.Core?.CharacterFilter?.Name != null) {
                            DispatchChatToBoxWithPluginIntercept(string.Format("/tell {0}, {1}", UB.Core.CharacterFilter.Name, message));
                        }
                    }
                    catch {
                        // Core system not initialized yet
                    }
                }
                else {
                    try {
                        Logger.WriteToChat(string.Format("{0}", message));
                    }
                    catch {
                        // Logging system not ready
                    }
                }
            }
            catch (Exception ex) { 
                try {
                    Logger.LogException(ex);
                }
                catch {
                    // Even exception logging failed, ignore
                }
            }
        }

        public static string GetObjectName(int id) {
            try {
                if (UB.Core?.Actions?.IsValidObject(id) != true) {
                    return string.Format("<{0}>", id);
                }
                var wo = CoreManager.Current?.WorldFilter?[id];

                if (wo == null) return string.Format("<{0}>", id);

                if (wo.Values(LongValueKey.Material, 0) > 0) {
                    try {
                        FileService service = UB.Core?.Filter<FileService>();
                        if (service?.MaterialTable != null) {
                            var material = service.MaterialTable.GetById(wo.Values(LongValueKey.Material, 0));

                            // this accounts for gems, where the material is the same as the name.  That way we don't
                            // get names like Jet Jet or White Sapphire White Sapphire
                            if (material?.Name == wo.Name || wo.Name.Contains(material?.Name ?? "")) {
                                return wo.Name.Trim();
                            }
                            else {
                                return string.Format("{0} {1}", material?.Name?.Trim() ?? "", wo.Name.Trim());
                            }
                        }
                    }
                    catch {
                        // Material system not ready, fall back to object name only
                    }
                }
                
                return string.Format("{0}", wo.Name.Trim());
            }
            catch {
                // Core system not initialized yet, return generic name
                return string.Format("<{0}>", id);
            }
        }

        //Do not use this in a loop, it gets an F for eFFiciency.
        public static WorldObject FindName(string searchname, bool partial, ObjectClass[] oc) {
            try {
                if (TryFindBySpecialName(searchname, oc, out WorldObject wobj)) {
                    return wobj;
                }

                searchname = searchname.ToLower();
                //try slow search...
                WorldObject found = null;

                double lastDistance = double.MaxValue;
                double thisDistance;
                try {
                    using (var woc = CoreManager.Current?.WorldFilter?.GetLandscape()) {
                        if (woc != null) {
                            foreach (WorldObject thisOne in woc) {
                                if (!CheckObjectClassArray(thisOne.ObjectClass, oc)) continue;
                                try {
                                    thisDistance = UBHelper.Core.DirtyDistance(thisOne.Id);
                                }
                                catch {
                                    thisDistance = double.MaxValue;
                                }
                                if (thisOne.Id != (UB.Core?.CharacterFilter?.Id ?? 0) && (found == null || lastDistance > thisDistance)) {
                                    string thisLowerName = thisOne.Name.ToLower();
                                    if (partial && (searchname.Length == 0 || thisLowerName.Contains(searchname)) && CheckObjectClassArray(thisOne.ObjectClass, oc)) {
                                        found = thisOne;
                                        lastDistance = thisDistance;
                                    }
                                    else if ((searchname.Length == 0 || thisLowerName.Equals(searchname)) && CheckObjectClassArray(thisOne.ObjectClass, oc)) {
                                        found = thisOne;
                                        lastDistance = thisDistance;
                                    }
                                }
                            }
                        }
                    }
                }
                catch {
                    // World filter not ready
                }
                return found;
            }
            catch {
                // Core system not initialized yet, return null
                return null;
            }
        }

        private static bool TryFindBySpecialName(string searchname, ObjectClass[] oc, out WorldObject wobj) {
            wobj = null;
            try {
                //try int id
                if (int.TryParse(searchname, out int id)) {
                    try {
                        if (UB.Core?.WorldFilter?[id] != null && CheckObjectClassArray(UB.Core.WorldFilter[id].ObjectClass, oc)) {
                            // Util.WriteToChat("Found by id");
                            wobj = UB.Core.WorldFilter[id];
                            return true;
                        }
                    }
                    catch {
                        // World filter not ready
                    }
                }
                //try hex...
                try {
                    int intValue = Convert.ToInt32(searchname, 16);
                    try {
                        if (UB.Core?.WorldFilter?[intValue] != null && CheckObjectClassArray(UB.Core.WorldFilter[intValue].ObjectClass, oc)) {
                            // Util.WriteToChat("Found vendor by hex");
                            wobj = UB.Core.WorldFilter[intValue];
                            return true;
                        }
                    }
                    catch {
                        // World filter not ready
                    }
                }
                catch {
                    // Hex conversion failed
                }
                
                //try "selected"
                if (searchname.Equals("selected")) {
                    try {
                        if (UB.Core?.Actions?.CurrentSelection != 0 && UB.Core?.WorldFilter?[UB.Core.Actions.CurrentSelection] != null && CheckObjectClassArray(UB.Core.WorldFilter[UB.Core.Actions.CurrentSelection].ObjectClass, oc)) {
                            wobj = UB.Core.WorldFilter[UB.Core.Actions.CurrentSelection];
                            return true;
                        }
                    }
                    catch {
                        // Core system not ready
                    }
                }
            }
            catch {
                // Core system not initialized yet
            }
            return false;
        }

        private static bool TryFindBySpecialName(string name, WOSearchFlags flags, WorldObject excludeObject, out WorldObject wobj) {
            try {
                if (TryFindBySpecialName(name, new ObjectClass[] { }, out WorldObject fwobj)) {
                    wobj = fwobj;
                    return true;
                }
            }
            catch {
                // Special name search failed
            }

            wobj = null;
            return false;
        }

        public static WorldObject FindClosestByObjectClass(ObjectClass objectclass) {
            WorldObject closest = null;
            try {
                var wos = UtilityBeltPlugin.Instance?.Core?.WorldFilter?.GetByObjectClass(objectclass);
                if (wos != null) {
                    var closestDistance = double.MaxValue;
                    foreach (var wo in wos) {
                        try {
                            var d = PhysicsObject.GetDistance(wo.Id);
                            if (d < closestDistance) {
                                closest = wo;
                                closestDistance = d;
                            }
                        }
                        catch {
                            // Physics system not ready, skip this object
                        }
                    }
                    wos.Dispose();
                }
            }
            catch {
                // Core system not initialized yet
            }
            return closest;
        }


        public static WorldObject FindInventoryObjectByName(string name, bool partial = false, WorldObject excludeObject = null) {
            WorldObject returnWO = null;
            try {
                using (var inv = UB.Core?.WorldFilter?.GetInventory()) {
                    if (inv != null) {
                        foreach (var item in inv) {
                            if (item == excludeObject) continue;
                            if (partial && item.Name.ToLower().Contains(name.ToLower())) {
                                returnWO = item;
                            }
                            else if (item.Name.Equals(name)) {
                                returnWO = item;
                            }
                            if (returnWO != null) break;
                        }
                    }
                }
            }
            catch {
                // Core system not initialized yet
            }
            return returnWO;
        }
        public static WorldObject FindContainerObjectByName(string name, bool partial = false, WorldObject excludeObject = null) {
            WorldObject returnWO = null;
            try {
                if (CoreManager.Current?.Actions?.OpenedContainer != 0) {
                    using (var container = CoreManager.Current?.WorldFilter?.GetByContainer(CoreManager.Current.Actions.OpenedContainer)) {
                        if (container != null) {
                            foreach (var item in container) {
                                if (item == excludeObject) continue;
                                if (partial && item.Name.ToLower().Contains(name.ToLower())) {
                                    returnWO = item;
                                }
                                else if (item.Name.Equals(name)) {
                                    returnWO = item;
                                }
                                if (returnWO != null) break;
                            }
                        }
                    }
                }
            }
            catch {
                // Core manager not initialized yet
            }
            return returnWO;
        }

        public static WorldObject FindLandscapeObjectByName(string name, bool partial = false, WorldObject excludeObject = null) {
            WorldObject returnWO = null;
            try {
                List<WorldObject> wos = new List<WorldObject>();
                using (var landscape = UB.Core?.WorldFilter?.GetLandscape()) {
                    if (landscape != null) {
                        foreach (var item in landscape) {
                            if (item == excludeObject) continue;
                            if (partial && item.Name.ToLower().Contains(name.ToLower())) {
                                wos.Add(item);
                            }
                            else if (item.Name.Equals(name)) {
                                wos.Add(item);
                            }
                        }
                    }
                }
                
                var closestDistance = double.MaxValue;
                foreach (var wo in wos) {
                    try {
                        var distance = PhysicsObject.GetDistance(wo.Id);
                        if (distance < closestDistance) {
                            returnWO = wo;
                            closestDistance = distance;
                        }
                    }
                    catch {
                        // Physics system not ready, skip this object
                    }
                }
            }
            catch {
                // Core system not initialized yet
            }
            return returnWO;
        }

        public enum WOSearchFlags { Landscape = 0x0001, Inventory = 0x0002, All = 0x0004 }

        public static WorldObject FindObjectByName(string name, WOSearchFlags flags, bool partial = false, WorldObject excludeObject = null) {
            try {
                if (TryFindBySpecialName(name, flags, excludeObject, out WorldObject wobj)) {
                    return wobj;
                }

                WorldObject returnWO = null;
                switch (flags) {
                    case WOSearchFlags.Inventory:
                        try {
                            returnWO = FindInventoryObjectByName(name, partial, excludeObject);
                        }
                        catch {
                            // Inventory search failed
                        }
                        break;
                    case WOSearchFlags.Landscape:
                        try {
                            returnWO = FindLandscapeObjectByName(name, partial, excludeObject);
                        }
                        catch {
                            // Landscape search failed
                        }
                        break;
                    case WOSearchFlags.All:
                        try {
                            returnWO = FindInventoryObjectByName(name, partial, excludeObject);
                        }
                        catch {
                            // Inventory search failed
                        }
                        if (returnWO == null) {
                            try {
                                returnWO = FindContainerObjectByName(name, partial, excludeObject);
                            }
                            catch {
                                // Container search failed
                            }
                        }
                        if (returnWO == null) {
                            try {
                                returnWO = FindLandscapeObjectByName(name, partial, excludeObject);
                            }
                            catch {
                                // Landscape search failed
                            }
                        }
                        break;
                }
                return returnWO;
            }
            catch {
                // Object search failed, return null
                return null;
            }
        }

        private static bool CheckObjectClassArray(ObjectClass needle, ObjectClass[] haystack) {
            try {
                if (haystack == null || haystack.Length == 0) return true;
                foreach (ObjectClass o in haystack) {
                    if (needle == o) return true;
                }
                return false;
            }
            catch {
                // Array operation failed, return true to allow all object classes
                return true;
            }
        }


        public static DateTime UnixTimeStampToDateTime(double unixTimeStamp) {
            try {
                DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
                dtDateTime = dtDateTime.AddSeconds(unixTimeStamp);
                return dtDateTime;
            }
            catch {
                // Error occurred during conversion, return current time
                return DateTime.UtcNow;
            }
        }

        public static string GetFriendlyTimeDifference(TimeSpan difference) {
            try {
                string output = "";

                if (difference.Days > 0) output += difference.Days.ToString() + "d ";
                if (difference.Hours > 0) output += difference.Hours.ToString() + "h ";
                if (difference.Minutes > 0) output += difference.Minutes.ToString() + "m ";
                if (difference.Seconds > 0) output += difference.Seconds.ToString() + "s ";

                if (output.Length == 0)
                    return "0s";
                return output.Trim();
            }
            catch {
                // Error occurred during formatting, return generic format
                return difference.ToString();
            }
        }

        public static string GetFriendlyTimeDifference(long difference) {
            try {
                return GetFriendlyTimeDifference(TimeSpan.FromSeconds(difference));
            }
            catch {
                // Error occurred during conversion, return original value
                return difference.ToString();
            }
        }

        public static Point RotatePoint(Point pointToRotate, Point centerPoint, double angleInDegrees) {
            try {
                double angleInRadians = angleInDegrees * (Math.PI / 180);
                double cosTheta = Math.Cos(angleInRadians);
                double sinTheta = Math.Sin(angleInRadians);
                return new Point {
                    X =
                        (int)
                        (cosTheta * (pointToRotate.X - centerPoint.X) -
                        sinTheta * (pointToRotate.Y - centerPoint.Y) + centerPoint.X),
                    Y =
                        (int)
                        (sinTheta * (pointToRotate.X - centerPoint.X) +
                        cosTheta * (pointToRotate.Y - centerPoint.Y) + centerPoint.Y)
                };
            }
            catch {
                // Error occurred during rotation, return original point
                return pointToRotate;
            }
        }

        public static PointF RotatePoint(PointF pointToRotate, PointF centerPoint, double angleInDegrees) {
            try {
                double angleInRadians = angleInDegrees * (Math.PI / 180f);
                double cosTheta = Math.Cos(angleInRadians);
                double sinTheta = Math.Sin(angleInRadians);
                return new PointF {
                    X =
                        (float)
                        (cosTheta * (pointToRotate.X - centerPoint.X) -
                        sinTheta * (pointToRotate.Y - centerPoint.Y) + centerPoint.X),
                    Y =
                        (float)
                        (sinTheta * (pointToRotate.X - centerPoint.X) +
                        cosTheta * (pointToRotate.Y - centerPoint.Y) + centerPoint.Y)
                };
            }
            catch {
                // Error occurred during rotation, return original point
                return pointToRotate;
            }
        }

        public static PointF MovePoint(PointF point, double degrees, double distance) {
            try {
                var rad = degrees * Math.PI / 180;

                return new PointF(
                    (float)(point.X + (distance * Math.Cos(rad))),
                    (float)(point.Y + (distance * Math.Sin(rad)))
                );
            }
            catch {
                // Error occurred during movement, return original point
                return point;
            }
        }

        public static bool CompareFiles(string path1, string path2) {
            try {
                if (!File.Exists(path1) || !File.Exists(path2)) {
                    return false;
                }
                
                byte[] file1 = File.ReadAllBytes(path1);
                byte[] file2 = File.ReadAllBytes(path2);
                if (file1.Length == file2.Length) {
                    for (int i = 0; i < file1.Length; i++) {
                        if (file1[i] != file2[i]) {
                            return false;
                        }
                    }
                    return true;
                }
                return false;
            }
            catch {
                // File system not accessible, return false
                return false;
            }
        }

        public static int GetDamerauLevenshteinDistance(string one, string two) {
            try {
                if (one == null || two == null) {
                    return -1;
                }
                
                var bounds = new { Height = one.Length + 1, Width = two.Length + 1 };

                int[,] matrix = new int[bounds.Height, bounds.Width];

                for (int height = 0; height < bounds.Height; height++) { matrix[height, 0] = height; };
                for (int width = 0; width < bounds.Width; width++) { matrix[0, width] = width; };

                for (int height = 1; height < bounds.Height; height++) {
                    for (int width = 1; width < bounds.Width; width++) {
                        int cost = (one[height - 1] == two[width - 1]) ? 0 : 1;
                        int insertion = matrix[height, width - 1] + 1;
                        int deletion = matrix[height - 1, width] + 1;
                        int substitution = matrix[height - 1, width - 1] + cost;

                        int distance = Math.Min(insertion, Math.Min(deletion, substitution));

                        if (height > 1 && width > 1 && one[height - 1] == two[width - 2] && one[height - 2] == two[width - 1]) {
                            distance = Math.Min(distance, matrix[height - 2, width - 2] + cost);
                        }

                        matrix[height, width] = distance;
                    }
                }

                return matrix[bounds.Height - 1, bounds.Width - 1];
            }
            catch {
                // Error occurred during calculation, return -1
                return -1;
            }
        }
        [DllImport("user32.dll")]
        public static extern IntPtr SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int x, int y, int width, int height, int wFlags);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hwnd, ref Rect rectangle);

        public struct Rect {
            public int Left { get; set; }
            public int Top { get; set; }
            public int Right { get; set; }
            public int Bottom { get; set; }
        }

        #region IsClientActive()
        public static bool IsClientActive() {
            try {
                if (UB.Core?.Decal?.Hwnd != IntPtr.Zero) {
                    return GetForegroundWindow() == UB.Core.Decal.Hwnd;
                }
            }
            catch {
                // Core system not initialized yet
            }
            return false;
        }
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();
        #endregion
        public static string formatExperience(double value) {
            try {
                string[] sizes = { "", "k", "m", "b" };
                int order = 0;
                while (value >= 1000 && order < sizes.Length - 1) {
                    order++;
                    value /= 1000;
                }
                return String.Format("{0:0.##}{1}", value, sizes[order]);
            }
            catch {
                // Error occurred during formatting, return original value
                return value.ToString();
            }
        }
        public static string formatDuration(double value) {
            try {
                if (value < 60) return $"{value:n0}s";
                if (value < 60 * 60) return $"{(int)(value/60):n0}m{(int)(value %60):n0}s";
                if (value < 24 * 60 * 60) return $"{(int)((value / 3600) % 24):n0}h{(int)((value / 60) % 60):n0}m{(int)(value % 60):n0}s";
                return $"{(int)(value / 86400):n0}d{(int)((value / 3600) % 24):n0}h{(int)((value / 60) % 60):n0}m{(int)(value % 60):n0}s";
            }
            catch {
                // Error occurred during formatting, return original value
                return value.ToString();
            }
        }

        public static int GetClosestPower(int x) {
            try {
                if (x < 2) {
                    return 1;
                }
                return (int)Math.Pow(2, (int)Math.Log(x - 1, 2) + 1);
            }
            catch {
                // Error occurred during calculation, return original value
                return x;
            }
        }
    }
}
