using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models;
using UBLootEditor.Models.LootConditions;

namespace UBLootEditor.ViewModels {
    public enum LootRuleType {
        Trophy = 1,
        Weapon = 2,
        Armor = 3,
        Salvage = 4,
        Advanced = 5
    }

    [Serializable]
    public class LootRuleViewModel : LootProfileEntryViewModel {
        private LootRuleType type = LootRuleType.Advanced;
        [IgnoreDataMember]
        public LootRuleType Type {
            get => type;
            set {
                type = value;
                OnPropertyChanged("Type");
            }
        }

        [IgnoreDataMember]
        public IEnumerable<LootRuleType> AvailableTypes {
            get => (LootRuleType[])Enum.GetValues(typeof(LootRuleType));
        }

        public RootCondition Root { get; set; } = new RootCondition();

        public LootRuleViewModel(LootRuleEntry entry, LootProfileViewModel profile) : base(profile) {
            if (entry != null) {
                Name = entry.Name;
                IsEnabled = entry.IsEnabled;
                foreach (var child in entry.RootCondition.Children)
                    Root.Children.Add(child);
            }
        }
    }
}
