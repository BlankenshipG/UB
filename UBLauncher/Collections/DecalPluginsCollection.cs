using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.Collections {
    class DecalPluginsCollection : CollectionBase<DecalPlugin> {
        public DecalPluginsCollection() : base() {

        }

        public override void Sort() {
            Items.Sort((c1, c2) => c1.Name.CompareTo(c2.Name));
        }
    }
}
