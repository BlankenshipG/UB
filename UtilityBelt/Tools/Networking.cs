using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UtilityBelt.Lib;
using System.ComponentModel;
using System.Windows.Forms;
using UBLoader.Lib.Settings;
using NetworkCommsDotNet;
using System.Collections.Concurrent;
using NetworkCommsDotNet.Connections.TCP;
using NetworkCommsDotNet.Connections;
using UtilityBelt.Lib.Networking.Messages;
using NetworkCommsDotNet.DPSBase;
using System.Text.RegularExpressions;
using System.Threading;
using UBNetworking;

namespace UtilityBelt.Tools {
    [Name("Networking")]
    public class Networking : ToolBase {

        #region Commands
        #region /ub bc <millisecondDelay> <command>
        [Summary("Broadcasts a command to all open clients, with optional <millisecondDelay> inbetween each")]
        [Usage("/ub bc [millisecondDelay] <command>")]
        [Example("/ub bc 5000 /say hello", "Runs \"/say hello\" on every client, with a 5000ms delay between each")]
        [Example("/ub bc /say hello", "Runs \"/say hello\" on every client, with no delay")]
        [CommandPattern("bc", @"^(?<delay>\d*) ?(?<command>.*)$")]
        public void DoBroadcast(string _, Match args) {
            var command = args.Groups["command"].Value;
            int delay = 0;

            if (!string.IsNullOrEmpty(args.Groups["delay"].Value) && !int.TryParse(args.Groups["delay"].Value, out delay)) {
                Logger.Error($"Unable to broadcast command, invalid delay: {args.Groups["delay"].Value}");
                return;
            }
            if (delay < 0) {
                Logger.Error($"Delay must be greater than zero: {delay}");
                return;
            }

            Logger.WriteToChat($"Broadcasting command to all clients: \"{command}\" with delay inbetween of {delay}ms");

            UBLoader.FilterCore.UBNet.SendObject("CommandBroadcastMessage", new CommandBroadcastMessage(command, delay));
        }
        #endregion /ub bc <millisecondDelay> <command>
        #endregion Commands

        public Networking(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();
            UBLoader.FilterCore.UBNet.OnCommandBroadcastMessage += NetworkClient_OnCommandBroadcastMessage;
        }

        private void NetworkClient_Connected(object sender, EventArgs e) {
            UBLoader.FilterCore.UBNet.SendObject("LoginMessage", new LoginMessage(UB.Core.CharacterFilter.Name));
        }

        private void NetworkClient_OnCommandBroadcastMessage(object sender, EventArgs e) {
            if (sender is CommandBroadcastMessage incomingObject)
                UB.Plugin.AddDelayedCommand(incomingObject.Command, incomingObject.DelayMsBetweenClients * incomingObject.ClientIndex);
        }

        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
            UBLoader.FilterCore.UBNet.OnCommandBroadcastMessage -= NetworkClient_OnCommandBroadcastMessage;
        }
    }
}
