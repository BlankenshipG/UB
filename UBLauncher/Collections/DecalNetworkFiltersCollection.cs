using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.Collections {
    class DecalNetworkFiltersCollection : CollectionBase<DecalNetworkFilter> {
        public DecalNetworkFiltersCollection() : base() {

        }

        public override void Sort() {
            Items.Sort((c1, c2) => c1.Name.CompareTo(c2.Name));
        }
    }
}
