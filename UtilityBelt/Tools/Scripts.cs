using System;
using System.Collections.Generic;
using System.Linq;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib;
using System.Text.RegularExpressions;
using System.Text;
using System.IO;
using UtilityBelt.Lib.ScriptInterface;
using ACE.DatLoader.Entity;
using Decal.Filters;
using UBCommon.Enums;

namespace UtilityBelt.Tools {
    [Name("Scripts")]
    [Summary("TODO Scripts")]
    [FullDescription(@"TODO Scripts")]
    public class Scripts : ToolBase {
        #region Config
        [Summary("Enabled")]
        public Setting<bool> Enabled = new Setting<bool>(true);
        private UBScript.UBScript script;
        #endregion // Config

        #region Commands

        #region /ub lexec
        [Summary("Run lua code")]
        [Usage("/ub lexec <script>")]
        [Example("/ub lexec 1+1", "returns 2")]
        [CommandPattern("lexec", @"^ *(?<script>.*)$")]
        public void Lexec(string command, Match args) {
            try {
                if (script == null) {
                    script = UBLoader.FilterCore.Scripts.CreateScript("test");
                }

                // /ub lexec local s=""; for a,b in pairs(game.world.weenies) do s = s .. tostring(a) .. "    " .. string.format("0x%x", b.id) .. "    " .. string.format("%-40s", b.value(StringPropertyID.name)) .. "    " .. tostring(b.weenieDesc.type) .. "\n"; end; print(s)
                var watch = new System.Diagnostics.Stopwatch();
                Logger.WriteToChat($"Evaluating script: \"{args.Groups["script"].Value}\"", Logger.LogMessageType.Expression, true, false);
                watch.Start();
                var res = script.RunText(args.Groups["script"].Value);
                watch.Stop();
                Logger.WriteToChat($"Result: [{(res == null ? "null" : res.GetType().ToString())}] {res} ({Math.Round(watch.ElapsedTicks / 10000.0, 3)}ms)");
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        #endregion // /ub lexec

        #region /ub lexecf
        [Summary("Run lua code from a file")]
        [Usage("/ub lexec <file>")]
        [Example("/ub lexec file.lua", "returns 2")]
        [CommandPattern("lexecf", @"^ *(?<file>.*)$")]
        public void Lexecf(string command, Match args) {
        }
        #endregion // /ub lexec

        #region /ub comparescriptweenies
        [Summary("debug command to compare differences between script environment weenies and decal weenies")]
        [Usage("/ub comparescriptweenies")]
        [Example("/ub comparescriptweenies", "stuff")]
        [CommandPattern("comparescriptweenies", @"^.*$")]
        public void CompareScriptWeenies(string command, Match args) {
            Logger.WriteToChat($"Starting script environment comparison to decal"); 
            try {
                /*
                foreach (var weenie in script.Context.GameInterface.World.Weenies) {
                    if (!UB.Core.Actions.IsValidObject((int)weenie.Id)) {
                        Logger.Error($"Script Weenie {weenie.Value(StringPropertyID.Name)} (0x{weenie.Id:X8}) does not exist in decal");
                    }
                }

                var wos = UB.Core.WorldFilter.GetAll();
                foreach (var wo in wos) {
                    if (script.Context.GameInterface.World.GetWeenie((uint)wo.Id) == null) {
                        Logger.Error($"Decal Weenie {wo.Name} (0x{wo.Id:X8}) does not exist in scipt environment");
                    }
                }
                wos.Dispose();
                */
            }
            catch (Exception ex) { Logger.Error(ex.ToString()); }
            Logger.WriteToChat($"Done comparing. If no errors above everything is good.");
        }
        #endregion // /ub comparescriptweenies

        #endregion //Commands

        public Scripts(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();

            UBHelper.Core.GameStateChanged += Core_GameStateChanged;
        }

        private void Core_GameStateChanged(UBHelper.GameState previous, UBHelper.GameState new_state) {
            try {
                Logger.WriteToChat($"Core_GameStateChanged: {new_state}");
                if (new_state == UBHelper.GameState.In_Game) {
                    script = UBLoader.FilterCore.Scripts.CreateScript("test");
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
            UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
            script?.Dispose();
            script = null;
        }
    }
}
