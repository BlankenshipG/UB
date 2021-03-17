using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using UBLootEditor.Models;

namespace UBLootEditor.ViewModels {
    [Serializable]
    public class LootDirectoryViewModel : LootProfileEntryViewModel {

        public List<LootProfileEntryViewModel> Children { get; set; } = new List<LootProfileEntryViewModel>();

        [IgnoreDataMember]
        public ObservableCollection<LootProfileEntryViewModel> VisibleChildren { get; set; } = new ObservableCollection<LootProfileEntryViewModel>();


        public LootDirectoryViewModel(LootDirectoryEntry entry, LootProfileViewModel profile) : base(profile) {
            if (entry != null) {
                Name = entry.Name;
                IsEnabled = entry.IsEnabled;
                foreach (var child in entry.Children) {
                    if (child is LootDirectoryEntry dirEntry)
                        Children.Add(new LootDirectoryViewModel(dirEntry, profile) { Parent = this });
                    else if (child is LootRuleEntry lootRuleEntry)
                        Children.Add(new LootRuleViewModel(lootRuleEntry, profile) { Parent = this });
                }
            }
        }

        public void AddChild(LootProfileEntryViewModel child, int index=-1) {
            if (child.Parent != null)
                child.Parent.RemoveChild(child);
            child.Parent = this;
            if (index >= 0) {
                Children.Insert(index, child);
                VisibleChildren.Insert(index, child);
            }
            else {
                Children.Add(child);
                VisibleChildren.Add(child);
            }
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

            var newChildren = new ObservableCollection<LootProfileEntryViewModel>();

            foreach (var child in Children) {
                child.CheckVisibility(searchText);
                VisibleChildOrSelf |= child.VisibleChildOrSelf;
                if (child.VisibleChildOrSelf)
                    newChildren.Add(child);
            }

            VisibleChildren = newChildren;
            OnPropertyChanged("VisibleChildren");
        }

        internal override void FixAfterPasting() {
            base.FixAfterPasting();

            foreach (var child in Children) {
                child.Parent = this;
                child.FixAfterPasting();
            }
        }
    }
}
