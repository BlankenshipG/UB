using System;
using Decal.Adapter.Wrappers;
using UBHelper;

namespace UtilityBelt.Lib.WorldObjectHelper {
    class GetWO {

        public WorldObject GetObjectByNameAndMinKeysRemaining(string name, int minKeysRemaining) {
            WorldObject returnWO = null;
            foreach (var invItem in Decal.Adapter.CoreManager.Current.WorldFilter.GetInventory()) {
                if (invItem.Name == name && invItem.Values(LongValueKey.KeysHeld) >= minKeysRemaining) {
                    returnWO = invItem;
                }
                else {
                    continue;
                }
            }
            //UB.Core.WorldFilter.GetInventory().Dispose();
            return returnWO;
        }
    }
}
