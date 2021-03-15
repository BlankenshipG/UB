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

        public List<LootProfileEntryViewModel> Children { get; set; } = new List<LootProfileEntryViewModel>();

        public ObservableCollection<LootProfileEntryViewModel> VisibleChildren { get; set; } = new ObservableCollection<LootProfileEntryViewModel>();

        LootProfileEntry entry;

        public LootDirectoryViewModel(LootDirectoryEntry entry) {
            this.entry = entry;
            Name = entry.Name;
            IsEnabled = entry.IsEnabled;
            foreach (var child in entry.Children) {
                if (child is LootDirectoryEntry dirEntry)
                    Children.Add(new LootDirectoryViewModel(dirEntry) { Parent = this });
                else if (child is LootRuleEntry lootRuleEntry)
                    Children.Add(new LootRuleViewModel(lootRuleEntry) { Parent = this });
            }
        }

        public void AddChild(LootProfileEntryViewModel child) {
            if (child.Parent != null)
                child.Parent.RemoveChild(child);
            child.Parent = this;
            Children.Add(child);
            VisibleChildren.Add(child);
        }

        internal void InsertChild(LootProfileEntryViewModel child, int position) {
            if (child.Parent != null)
                child.Parent.RemoveChild(child);
            child.Parent = this;
            Children.Insert(position, child);
            VisibleChildren.Insert(position, child);
        }

        public void RemoveChild(LootProfileEntryViewModel child) {
            Children.Remove(child);
            VisibleChildren.Remove(child);
        }

        internal bool ContainsChild(LootProfileEntryViewModel lootProfileEntryViewModel) {
            foreach (var child in Children) {
                if (child is LootDirectoryViewModel lootDir && lootDir.ContainsChild(lootProfileEntryViewModel))
                    return true;
                else if (child == lootProfileEntryViewModel)
                    return true;
            }
            return false;
        }

        internal override void CheckVisibility(string searchText) {
            base.CheckVisibility(searchText);

            var newChildren = new ObservableCollection<LootProfileEntryViewModel>(); ;

            foreach (var child in Children) {
                child.CheckVisibility(searchText);
                VisibleChildOrSelf |= child.VisibleChildOrSelf;
                if (child.VisibleChildOrSelf)
                    newChildren.Add(child);
            }

            VisibleChildren = newChildren;
            OnPropertyChanged("VisibleChildren");
        }
    }
}
