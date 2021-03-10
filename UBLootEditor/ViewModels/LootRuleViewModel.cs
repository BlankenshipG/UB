using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models;

namespace UBLootEditor.ViewModels {
    public enum LootRuleType {
        Trophy = 1,
        Weapon = 2,
        Armor = 3,
        Salvage = 4,
        Advanced = 5
    }

    public class LootRuleViewModel : LootProfileEntryViewModel {
        private LootRuleType type = LootRuleType.Advanced;
        public LootRuleType Type {
            get => type;
            set {
                type = value;
                OnPropertyChanged("Type");
            }
        }

        public IEnumerable<LootRuleType> AvailableTypes {
            get => (LootRuleType[])Enum.GetValues(typeof(LootRuleType));
        }

        LootProfileEntry entry;

        public LootRuleViewModel(LootRuleEntry entry) {
            this.entry = entry;
            Name = entry.Name;
            IsEnabled = entry.IsEnabled;
        }
    }
}
