using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.Collections {
    class ProfilesCollection : CollectionBase<Profile> {
        public ProfilesCollection() : base() {

        }

        public override async Task Remove(Profile profile) {
            foreach (var cprofile in profile.ProfileCharacters.ToList()) {
                await Database.ProfileCharacters.Remove(cprofile);
            }
            await base.Remove(profile);
        }

        public override void Sort() {
            Items.Sort((c1, c2) => c1.Name.CompareTo(c2.Name));
        }
    }
}
