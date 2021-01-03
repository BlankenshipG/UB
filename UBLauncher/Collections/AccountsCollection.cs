using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.Collections {
    class AccountsCollection : CollectionBase<Account> {
        public AccountsCollection() : base() {

        }

        public override async Task Remove(Account account) {
            var characters = account.Characters.ToArray();
            foreach (var character in characters) {
                await Database.Characters.Remove(character);
            }
            await base.Remove(account);
        }

        public override void Sort() {
            Items.Sort((c1, c2) => c1.FriendlyName.CompareTo(c2.FriendlyName));
        }
    }
}
