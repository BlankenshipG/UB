using HarmonyLib;
using System;
using System.Reflection;
using UtilityBelt.Lib;

namespace UtilityBelt.Tools {
    [Name("HelperPatches")]
    public class HelperPatches : ToolBase {
        private static Harmony harmony;
        private const string harmonyId = "com.utilitybelt.helperpatches";

        public HelperPatches(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }

        public override void Init() {
            base.Init();

            try {
                if (harmony == null) {
                    harmony = new Harmony(harmonyId);
                }

                PatchWorldState();
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void PatchWorldState() {
            try {
                // Get the UBHelper assembly
                var ubHelperAssembly = typeof(UBHelper.Core).Assembly;
                
                // Find the WorldState type
                var worldStateType = ubHelperAssembly.GetType("UBHelper.Scripting.Lib.WorldState");
                
                if (worldStateType == null) {
                    Logger.WriteToChat("[UB] Could not find WorldState type in UBHelper");
                    return;
                }

                // Find the MessageHandler_Item_ServerSaysContainID_S2C method
                var messageHandlerMethod = worldStateType.GetMethod(
                    "MessageHandler_Item_ServerSaysContainID_S2C",
                    BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static
                );

                if (messageHandlerMethod == null) {
                    Logger.WriteToChat("[UB] Could not find MessageHandler_Item_ServerSaysContainID_S2C method");
                    return;
                }

                // Apply the finalizer patch to catch exceptions
                var finalizerMethod = typeof(HelperPatches).GetMethod(
                    nameof(MessageHandler_Finalizer),
                    BindingFlags.Static | BindingFlags.NonPublic
                );

                harmony.Patch(
                    messageHandlerMethod,
                    finalizer: new HarmonyMethod(finalizerMethod)
                );

                Logger.WriteToChat("[UB] Successfully patched WorldState.MessageHandler_Item_ServerSaysContainID_S2C");
            }
            catch (Exception ex) {
                Logger.WriteToChat($"[UB] Error patching WorldState: {ex.Message}");
                Logger.LogException(ex);
            }
        }

        private static Exception MessageHandler_Finalizer(Exception __exception) {
            if (__exception != null && __exception is ArgumentOutOfRangeException) {
                // Log the exception but suppress it to prevent the crash
                Logger.Error($"[UB] Caught ArgumentOutOfRangeException in WorldState.MessageHandler_Item_ServerSaysContainID_S2C: {__exception.Message}");
                Logger.WriteToChat("[UB] Handled oversized container error - container may not display correctly");
                
                // Return null to suppress the exception
                return null;
            }

            // Return the exception as-is if it's not the one we're looking for
            return __exception;
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    try {
                        if (harmony != null) {
                            harmony.UnpatchAll(harmonyId);
                        }
                    }
                    catch (Exception ex) {
                        Logger.LogException(ex);
                    }
                }
                base.Dispose(disposing);
            }
        }
    }
}






