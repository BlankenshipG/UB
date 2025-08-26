using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UtilityBelt.Lib.Settings;

namespace UtilityBelt {
    public static class Logger {
        private const int MAX_LOG_SIZE = 1024 * 1024 * 10; // 10mb
        private const int MAX_LOG_AGE = 7; // in days
        private const int MAX_LOG_EXCEPTION = 50;
        private static uint exceptionCount = 0;

        public enum LogMessageType {
            Generic = 1,
            Expression = 2,
            Debug = 3,
            Error = 4
        }

        public class ExceptionlessUserData {
            public string WorldName { get; set; }
            public string UBVersion { get; set; }

            public ExceptionlessUserData() {
                try {
                    WorldName = UBHelper.Core.WorldName ?? "Unknown";
                }
                catch {
                    WorldName = "Unknown";
                }
                try {
                    UBVersion = Util.GetVersion(true);
                }
                catch {
                    UBVersion = "Unknown";
                }
            }
        }

        public static void Init() {
            try {
                TruncateLogFiles();
                PruneOldLogs();
                SetupVCS();
            }
            catch {
                // Logger initialization failed, continue without logging
            }
        }

        private static void SetupVCS() {
            try {
                try {
                    if (UtilityBeltPlugin.Instance?.Host != null) {
                        MyClasses.VCS_Connector.Initialize(UtilityBeltPlugin.Instance.Host, "UtilityBelt");
                        
                        // register message categories with vcs
                        var logMessageTypes = Enum.GetValues(typeof(LogMessageType)).Cast<LogMessageType>();
                        foreach (var logMessageType in logMessageTypes) {
                            try {
                                var typeStr = logMessageType.ToString();
                                MyClasses.VCS_Connector.InitializeCategory(typeStr, typeStr + " messages");
                            }
                            catch {
                                // Individual category initialization failed, continue with next
                            }
                        }
                    }
                }
                catch {
                    // VCS initialization failed
                }
            }
            catch { }
        }

        public static void Debug(string message) {
            try {
                try {
                    if (UtilityBeltPlugin.Instance?.Plugin?.Debug == true) {
                        Logger.WriteToChat(message, LogMessageType.Debug);
                    }
                    else {
                        try {
                            Util.WriteToDebugLog(message);
                        }
                        catch {
                            // Utility system not ready, ignore debug logging
                        }
                    }
                }
                catch {
                    // Plugin not fully initialized, ignore debug logging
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

        public static void WriteToChat(string message, LogMessageType messageType=LogMessageType.Generic, bool addUBTag = true, bool sendToVTank = true, bool writeToLog=true) {
            try {
                message = (addUBTag && !message.StartsWith("[UB]") ? "[UB] " : "") + message;
                var color = GetChatColor(messageType);
                var shouldShow = GetChatShouldShow(messageType);

                if (shouldShow) {
                    try {
                        MyClasses.VCS_Connector.SendChatTextCategorized(messageType.ToString(), message, color, 0);
                    }
                    catch {
                        // VCS connector not ready
                    }
                }
                if (sendToVTank) {
                    try {
                        UBHelper.vTank.Tell(message, color, 0);
                    }
                    catch {
                        // vTank not ready
                    }
                }
                if (writeToLog) {
                    try {
                        Util.WriteToDebugLog(message);
                    }
                    catch {
                        // Utility system not ready, ignore logging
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

        private static bool GetChatShouldShow(LogMessageType messageType) {
            try {
                if (UtilityBeltPlugin.Instance == null || UtilityBeltPlugin.Instance.Plugin == null)
                    return true;
                switch (messageType) {
                    case LogMessageType.Debug:
                        return UtilityBeltPlugin.Instance.Plugin.DebugMessageDisplay?.Enabled ?? true;
                    case LogMessageType.Error:
                        return UtilityBeltPlugin.Instance.Plugin.ErrorMessageDisplay?.Enabled ?? true;
                    case LogMessageType.Expression:
                        return UtilityBeltPlugin.Instance.Plugin.ExpressionMessageDisplay?.Enabled ?? true;
                    default:
                        return UtilityBeltPlugin.Instance.Plugin.GenericMessageDisplay?.Enabled ?? true;
                }
            }
            catch {
                // Plugin not fully initialized, show all messages
                return true;
            }
        }

        private static int GetChatColor(LogMessageType messageType) {
            try {
                if (UtilityBeltPlugin.Instance == null || UtilityBeltPlugin.Instance.Plugin == null)
                    return (int)ChatMessageType.Speech;
                switch (messageType) {
                    case LogMessageType.Debug:
                        var debugColor = UtilityBeltPlugin.Instance.Plugin.DebugMessageDisplay?.Color;
                        return (int)(debugColor?.Value ?? ChatMessageType.Speech);
                    case LogMessageType.Error:
                        var errorColor = UtilityBeltPlugin.Instance.Plugin.ErrorMessageDisplay?.Color;
                        return (int)(errorColor?.Value ?? ChatMessageType.Speech);
                    case LogMessageType.Expression:
                        var expressionColor = UtilityBeltPlugin.Instance.Plugin.ExpressionMessageDisplay?.Color;
                        return (int)(expressionColor?.Value ?? ChatMessageType.Speech);
                    default:
                        var genericColor = UtilityBeltPlugin.Instance.Plugin.GenericMessageDisplay?.Color;
                        return (int)(genericColor?.Value ?? ChatMessageType.Speech);
                }
            }
            catch {
                // Plugin not fully initialized, use default color
                return (int)ChatMessageType.Speech;
            }
        }

        internal static void Error(string message, bool sendToVTank=true, bool writeLog=true) {
            try {
                try {
                    Logger.WriteToChat("Error: " + message, LogMessageType.Error, true, sendToVTank, writeLog);
                }
                catch {
                    // Logging system not ready, ignore error logging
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

        private static void PruneOldLogs() {
            try {
                PruneLogDirectory(GetLogDirectory());
            }
            catch {
                // Log pruning failed, ignore
            }
        }

        private static void PruneLogDirectory(string logDirectory) {
            try {
                if (!Directory.Exists(logDirectory))
                    return;
                string[] files = Directory.GetFiles(logDirectory, "*.txt", SearchOption.TopDirectoryOnly);

                var logFileRe = new Regex(@"^\w+\.(?<date>\d+\-\d+\-\d+)\.txt$");

                foreach (var file in files) {
                    try {
                        var fName = file.Split('\\').Last();
                        var match = logFileRe.Match(fName);
                        if (match.Success) {
                            DateTime.TryParse(match.Groups["date"].ToString(), out DateTime logDate);

                            if (logDate != null && (DateTime.Now - logDate).TotalDays > MAX_LOG_AGE) {
                                File.Delete(file);
                            }
                        }
                    }
                    catch {
                        // Individual file operation failed, continue with next file
                    }
                }
            }
            catch {
                // Directory pruning failed, ignore
            }
        }
        
        private static string GetLogDirectory() {
            try {
                if (UBLoader.FilterCore.Global?.LogDirectory != null) {
                    return UBLoader.FilterCore.Global.LogDirectory;
                }
            }
            catch {
                // UBLoader not initialized yet
            }
            
            // Fallback to plugin directory if UBLoader directory is not available
            return Util.GetPluginDirectory();
        }
        
        private static string exceptionsLog => Path.Combine(GetLogDirectory(), "exceptions.txt");
        private static void TruncateLogFiles() {
            try {
                TruncateLogFile(exceptionsLog);
            }
            catch {
                // File truncation failed, ignore
            }
        }

        private static void TruncateLogFile(string logFile) {
            try {
                if (!File.Exists(logFile)) return;

                long length = new System.IO.FileInfo(logFile).Length;

                if (length > MAX_LOG_SIZE) {
                    File.Delete(logFile);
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

        public static void LogException(Exception ex, bool logToMothership=true) {
            logToMothership = false;
            if (exceptionCount > MAX_LOG_EXCEPTION) return;
            exceptionCount++;

            try {
                UBLoader.Lib.File.TryWrite(exceptionsLog, $"== {DateTime.Now} ==================================================\r\n{ex.ToString()}\r\n============================================================================\r\n\r\n", true);
            }
            catch {
                // UBLoader file system not ready, fallback to standard file operations
                try {
                    string directory = Path.GetDirectoryName(exceptionsLog);
                    if (!Directory.Exists(directory)) {
                        Directory.CreateDirectory(directory);
                    }
                    File.AppendAllText(exceptionsLog, $"== {DateTime.Now} ==================================================\r\n{ex.ToString()}\r\n============================================================================\r\n\r\n");
                }
                catch {
                    // If all else fails, just ignore the logging
                }
            }

            try {
                try {
                    if (logToMothership && UBLoader.FilterCore.Global?.UploadExceptions == true && !UBLoader.FilterCore.IsDevelopmentVersion()) {
                        //ex.ToExceptionless(false)
                        //    .SetUserName(UBLoader.FilterCore.GetAnonymousUserId())
                        //    .AddObject(new ExceptionlessUserData())
                        //    .Submit();
                    }
                }
                catch {
                    // UBLoader not fully initialized, ignore mothership logging
                }
            }
            catch { }
        }
        public static void LogException(string ex) {
            try {
                UBLoader.Lib.File.TryWrite(exceptionsLog, $"== {DateTime.Now} {ex}\r\n", true);
            }
            catch {
                // UBLoader file system not ready, fallback to standard file operations
                try {
                    string directory = Path.GetDirectoryName(exceptionsLog);
                    if (!Directory.Exists(directory)) {
                        Directory.CreateDirectory(directory);
                    }
                    File.AppendAllText(exceptionsLog, $"== {DateTime.Now} {ex}\r\n");
                }
                catch {
                    // If all else fails, just ignore the logging
                }
            }
        }
    }
}
