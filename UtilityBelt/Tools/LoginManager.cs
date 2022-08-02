using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Decal.Interop.Input;
using Microsoft.DirectX;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Dungeon;
using UtilityBelt.Lib.Maps.Markers;
using UtilityBelt.Lib.Settings;
using VirindiViewService;
using static UtilityBelt.Tools.VTankControl;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib.Expressions;
using Antlr4.Runtime.Misc;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Tools {
    /// <summary>
    /// Helper for using Mag-Filter: https://github.com/Mag-nus/Mag-Plugins/wiki/Mag%E2%80%90Filter
    /// </summary>
    [Name("LoginManagerCommand")]
    public class LoginManager : ToolBase {

        #region Expressions

        #endregion Expressions

        #region Commands
        const string CommandPattern = @"^(?<command>next|clear|list)(?<args>.+)?$";  //Should match LoginManagerCommand enum
        static string HostCommands = String.Join("|", Enum.GetNames(typeof(LoginManagerCommand)).OrderBy(x => x).ToArray()).ToLower();

        [Summary("Sets or clears a character to login as after logging out")]
        [Usage(@"/ub login { clear | list | next[r][l] [part of name|index]}>")]
        [Example("/ub login next 2", "Logs in the character at index 2 (the third one)")]
        [Example("/ub login nextr -1", "Logs in the character with a name before the current one alphabetically")]
        [Example("/ub login nextrl 1", "Logs in the character that comes next alphabetically, looping to the beginning")]
        [Example("/ub login next salv", "Logs in the first character with 'salv' as part of their name")]
        [Example("/ub login clear", "Clears the next login.")]
        [Example("/ub login list", "Lists the characters and indices for this account.")]
        //[Example("/ub autosalvage", "Adds all matching items to your salvage window")]
        [CommandPattern("login", CommandPattern)]
        public void HandleLoginCommand(string command, Match args) {
            if (!args.Groups["command"].Value.EnumTryParse<LoginManagerCommand>(out var cmd)) {
                Logger.WriteToChat($"Available /ub login commands are: {HostCommands}");
                return;
            }

            var argsText = args.Groups["args"].Value.Trim();
            bool noArgs = String.IsNullOrEmpty(argsText);

            switch (cmd) {
                case LoginManagerCommand.Next:
                    if (noArgs) {
                        Logger.WriteToChat("Specify part of name or index: /ub login next <name|index>");
                        return;
                    }
                    bool relative = false, looping = false;
                    if (argsText.StartsWith("r")) {
                        relative = true;
                        argsText = argsText.Substring(1);
                    }
                    if (argsText.StartsWith("l")) {
                        looping = true;
                        argsText = argsText.Substring(1);
                    }

                    if (int.TryParse(argsText, out int index))
                        SetNextLogin(index, relative, looping);
                    else
                        SetNextLoginByName(argsText);
                    break;

                case LoginManagerCommand.List:
                    PrintLogins();
                    break;

                case LoginManagerCommand.Clear:
                    ClearLogin();
                    break;
            }
        }
        #endregion

        #region Enums / Factory
        //Enums used in regex and parsing commands
        enum LoginManagerCommand {
            Next,
            List,
            Clear,
        }
        #endregion

        public LoginManager(UtilityBeltPlugin ub, string name) : base(ub, name) { }

        //LINQ causes errors with Characters
        private List<string> GetSortedCharacterNames() {
            var names = new List<string>();
            var chars = CoreManager.Current.CharacterFilter.Characters;
            for (var i = 0; i < chars.Count; i++)
                names.Add(chars[i].Name);

            names.Sort();
            return names;
        }

        public void ClearLogin() {
            Logger.WriteToChat("Next login cleared.");
            UBLoader.LoaderLogin.ClearNextLogin();
        }

        public void SetNextLoginByName(string name) {
            var chars = GetSortedCharacterNames();

            var index = chars.FindIndex(x => x.Contains(name, StringComparison.InvariantCultureIgnoreCase));
            if (index < 0) {
                Logger.WriteToChat($"No character found with name {name}.  Clearing next login.");
                ClearLogin();
            }

            SetNextLogin(index);
        }

        /// <summary>
        /// Set next login by name or relative index.
        /// </summary>
        public void SetNextLogin(int index, bool relative = false, bool looping = false) {
            //Get a sorted list of characters
            var chars = GetSortedCharacterNames();
            var currentName = CoreManager.Current.CharacterFilter.Name;

            if (relative) {
                //Find current login to offset
                var currentIndex = chars.FindIndex(x => x.Contains(currentName, StringComparison.InvariantCultureIgnoreCase));

                if (currentIndex < 0) {
                    Logger.WriteToChat("Unable to login relative to newly created characters.");
                    ClearLogin();
                    return;
                }
                index += currentIndex;
            }

            //If looping convert index its in-range equivalent
            if (looping)
                index = ((index + chars.Count) % chars.Count + chars.Count) % chars.Count;

            if (index < 0 || index >= chars.Count) {
                Logger.WriteToChat($"Login index is out of bounds.  Use the [l]oop option to wrap around: /ub login nextl -100");
                ClearLogin();
                return;
            }

            Logger.WriteToChat($"Logging in as {chars[index]} next at index {index}");
            UBLoader.LoaderLogin.SetNextLogin(index, chars[index]);
        }

        public void PrintLogins() {
            var chars = GetSortedCharacterNames();
            var currentName = CoreManager.Current.CharacterFilter.Name;

            var sb = new StringBuilder();

            sb.Append($"Listing {chars.Count} logins.\n");
            sb.Append($"{"Index",-10}{"Name"}\n");

            for (var i = 0; i < chars.Count; i++)
                sb.Append($"{i,-10}{(chars[i] == currentName ? $"**{chars[i]}**" : chars[i])}\n");

            Logger.WriteToChat(sb.ToString());
        }

        public override void Init() {
            base.Init();
        }
    }
}