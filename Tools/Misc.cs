using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Mag.Shared.Settings;
using UtilityBelt.Lib.VendorCache;
using UtilityBelt.Views;
using VirindiViewService.Controls;
using System.Text.RegularExpressions;

namespace UtilityBelt.Tools
{
    public class Misc : IDisposable
    {
        private TimeSpan THINK_INTERVAL = TimeSpan.FromMilliseconds(500);
        private DateTime firstThought = DateTime.MinValue;
        private DateTime lastThought = DateTime.MinValue;
        private bool disposed = false;

        public Misc()
        {
            try
            {
                Globals.Core.CommandLineText += Current_CommandLineText;
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        private static readonly Regex regex = new Regex(@"^\/ub (?<command>\w+)( )?(?<params>.*)?");
        private void Current_CommandLineText(object sender, ChatParserInterceptEventArgs e)
        {
            try
            {
                if (e.Text.ToLower().StartsWith("/ub "))
                {
                    Match match = regex.Match(e.Text);
                    if (!match.Success)
                    {
                        return;
                    }
                    e.Eat = true;
                    switch (match.Groups["command"].Value.ToLower())
                    {
                        case "help":
                            UB_help();
                            break;
                        case "testblock":
                            UB_testBlock(match.Groups["params"].Value);
                            break;
                    }
                    // Util.WriteToChat("UB called with command <" + match.Groups["command"].Value + ">, params <" + match.Groups["params"].Value+">");




                    return;
                }
                else if (e.Text.ToLower().Equals("/ub"))
                {
                    e.Eat = true;
                    UB();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        public void UB()
        {
            Util.WriteToChat("UtilityBelt vBLAH by blah type /ub help for moar!");
        }
        public void UB_help()
        {
            Util.WriteToChat("Even more blah here!");
            Util.WriteToChat("But now you get 2 lines!");
        }
        public void UB_invalid(string command)
        {
            Util.WriteToChat("Unrecognized command: \"/ub " + command + "\" use /ub help for something useful.. possibly even helpful!");
        }
        public void UB_testBlock(string theRest)
        {
            string[] rest = theRest.Split(' ');
            if (theRest.Length == 0 || rest.Length != 2)
            {
                Util.WriteToChat("Usage: /ub testblock <int> <duration>");
                return;
            }
            var num = str2int(rest[0]);
            var durat = str2int(rest[1]);
            Util.WriteToChat("VTankControl.Decision_Lock((uTank2.ActionLockType)" + num + ", TimeSpan.FromMilliseconds(" + durat + "));");
            VTankControl.Decision_Lock((uTank2.ActionLockType)num, TimeSpan.FromMilliseconds(durat));
        }



        public int str2int(string str)
        {
            try
            {
                return Int32.Parse(str);
            }
            catch (FormatException e)
            {
                Util.WriteToChat("Unable to parse int: " + e.Message);
                return 0;
            }
        }
        public void Think()
        {
            try
            {
                if (DateTime.UtcNow - lastThought >= THINK_INTERVAL)
                {
                    lastThought = DateTime.UtcNow;
                    // Nothing here yet
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    Globals.Core.CommandLineText -= Current_CommandLineText;
                }
                disposed = true;
            }
        }
    }
}
