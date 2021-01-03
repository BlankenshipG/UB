using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.Collections {
    class ServersCollection : CollectionBase<Server> {
        public ServersCollection() : base() {

        }

        public override async Task Remove(Server server) {
            var accounts = server.Accounts.ToArray();
            foreach (var account in accounts) {
                await Database.Accounts.Remove(account);
            }
            await base.Remove(server);
        }

        public override void Sort() {
            Items.Sort((c1, c2) => c1.Name.CompareTo(c2.Name));
        }
    }
}
