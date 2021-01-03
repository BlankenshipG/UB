using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Lib;

namespace UBLauncher.Models {
    public class Character : ModelBase {
        private int _characterId;
        public int CharacterId {
            get => _characterId;
            set {
                _characterId = value;
                NotifyOfPropertyChange("CharacterId");
            }
        }

        [Ignore]
        public IEnumerable<ProfileCharacter> ProfileCharacters { get => Database.ProfileCharacters.Items.Where(pc => pc.CharacterId == Id); }

        private string _name;
        [Indexed]
        public string Name {
            get => _name;
            set {
                _name = value;
                NotifyOfPropertyChange("Name");
            }
        }

        private int _accountId;
        public int AccountId {
            get => _accountId;
            set {
                _accountId = value;
                NotifyOfPropertyChange("AccountId");
                NotifyOfPropertyChange("Account");
            }
        }

        [Ignore]
        public Account Account { get => Database.Accounts.Items.Where(a => a.Id == AccountId).FirstOrDefault(); }

        public Character() : base() {
            Database.ProfileCharacters.Items.CollectionChanged += Items_CollectionChanged;
        }

        private void Items_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e) {
            if (e.NewItems != null)
                foreach (var item in e.NewItems)
                    if (item is ProfileCharacter pc && pc.CharacterId == Id) {
                        NotifyOfPropertyChange("ProfileCharacters");
                        return;
                    }

            if (e.OldItems != null)
                foreach (var item in e.OldItems)
                    if (item is ProfileCharacter pc && pc.CharacterId == Id) {
                        NotifyOfPropertyChange("ProfileCharacters");
                        return;
                    }
        }

        public override void Dispose() {
            Database.ProfileCharacters.Items.CollectionChanged -= Items_CollectionChanged;
            base.Dispose();
        }
    }
}
