using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;

namespace UBLauncher.Models {
    public class ProfileCharacter : ModelBase {
        private bool _enabled = true;
        public bool Enabled {
            get => _enabled;
            set {
                _enabled = value;
                NotifyOfPropertyChange("Enabled");
            }
        }

        private int _profileId;
        [ForeignKey(typeof(Profile))]
        public int ProfileId {
            get => _profileId;
            set {
                _profileId = value;
                Profile = Database.Profiles.Items.Where(p => p.Id == _profileId).FirstOrDefault();
                NotifyOfPropertyChange("ProfileId");
                NotifyOfPropertyChange("Profile");
            }
        }

        [Ignore]
        public Profile Profile { get; private set; }

        private int _characterId;
        [ForeignKey(typeof(Character))]
        public int CharacterId {
            get => _characterId;
            set {
                _characterId = value;
                Character = Database.Characters.Items.Where(c => c.Id == _characterId).FirstOrDefault();
                NotifyOfPropertyChange("CharacterId");
                NotifyOfPropertyChange("Character");
            }
        }

        [Ignore]
        public Character Character { get; set; }

        private int _order = 0;
        public int Order {
            get => _order;
            set {
                _order = value;
                NotifyOfPropertyChange("Order");
            }
        }
    }
}
