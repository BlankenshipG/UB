using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models;

namespace UBLootEditor.ViewModels {
    public class LootDirectoryViewModel : LootProfileEntryViewModel {

        public ObservableCollection<LootProfileEntryViewModel> Children { get; set; } = new ObservableCollection<LootProfileEntryViewModel>();

        LootProfileEntry entry;

        public LootDirectoryViewModel(LootDirectoryEntry entry) {
            this.entry = entry;
            Name = entry.Name;
            IsEnabled = entry.IsEnabled;
            foreach (var child in entry.Children) {
                if (child is LootDirectoryEntry dirEntry)
                    Children.Add(new LootDirectoryViewModel(dirEntry));
                else if (child is LootRuleEntry lootRuleEntry)
                    Children.Add(new LootRuleViewModel(lootRuleEntry));
            }
        }

        public void AddChild(LootProfileEntryViewModel child) {
            if (child.Parent != null)
                child.Parent.Children.Remove(child);
            child.Parent = this;
            Children.Add(child);
        }

        internal override void CheckVisibility(string searchText) {
            base.CheckVisibility(searchText);

            foreach (var child in Children) {
                child.CheckVisibility(searchText);
                VisibleChildOrSelf |= child.VisibleChildOrSelf;
            }
        }
    }
}
