using SQLiteNetExtensionsAsync.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.Collections {
    class LoginCommandsCollection : CollectionBase<LoginCommand> {
        public LoginCommandsCollection() : base() {

        }

        public override void Sort() {
            Items.Sort((c1, c2) => c1.Order.CompareTo(c2.Order));
        }
    }
}
