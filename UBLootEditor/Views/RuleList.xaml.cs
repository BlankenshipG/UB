using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UBLootEditor.Lib.UndoRedo;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.ViewModels;
using static UBLootEditor.ViewModels.LootProfileEntryViewModel;

namespace UBLootEditor.Views {
    /// <summary>
    /// Interaction logic for RuleList.xaml
    /// </summary>
    public partial class RuleList : UserControl {
        private Point startPoint;
        private DateTime startTime;
        private bool contextMenuOpened;
        private bool isDragging;
        private LootProfileEntryViewModel currentDropTarget = null;

        private UnDoRedo UndoRedo { get => AppViewModel.UndoRedo; }

        public RuleList() {
            InitializeComponent();
        }

        private static TreeViewItem FindAncestor(DependencyObject current) {
            do {
                if (current is TreeViewItem) {
                    return (TreeViewItem)current;
                }
                current = VisualTreeHelper.GetParent(current);
            }
            while (current != null);
            return null;
        }

        private void TreeView_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e) {
            if (contextMenuOpened)
                return;
            startPoint = e.GetPosition(null);
            startTime = DateTime.UtcNow;
            isDragging = true;
        }

        private void TreeView_PreviewMouseMove(object sender, MouseEventArgs e) {
            if (contextMenuOpened)
                return;
            if (e.LeftButton == MouseButtonState.Pressed && isDragging) {
                var mousePos = e.GetPosition(null);
                var diff = startPoint - mousePos;

                if (Math.Abs(diff.Y) > 8) {
                    var treeView = sender as TreeView;
                    var treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);

                    if (treeView == null || treeViewItem == null)
                        return;

                    var folderViewModel = treeView.SelectedItem as LootProfileEntryViewModel;
                    if (folderViewModel == null)
                        return;

                    var dragData = new DataObject(folderViewModel);
                    DragDrop.DoDragDrop(treeViewItem, dragData, DragDropEffects.Move | DragDropEffects.None);
                }
            }
            else {
                isDragging = false;
            }
        }

        private void TreeView_Drop(object sender, DragEventArgs e) {
            // the 150ms check here is because when you are rapidly right clicking no different rules, one would get
            // dragged somehow...
            if (contextMenuOpened || !isDragging || DateTime.UtcNow - startTime < TimeSpan.FromMilliseconds(150))
                return;

            TreeViewItem treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);
            Type dropItemType = e.Data.GetDataPresent(typeof(LootDirectoryViewModel)) ? typeof(LootDirectoryViewModel) : typeof(LootRuleViewModel);
            LootProfileEntryViewModel dropItem = e.Data.GetData(dropItemType) as LootProfileEntryViewModel;
            var dragOverState = currentDropTarget == null ? DragOverStates.None : currentDropTarget.DragOverState;

            ClearDropTarget();

            // check that we have a valid target
            if (treeViewItem == null || treeViewItem.Header == null || dropItem == null || dropItem == treeViewItem.Header)
                return;

            // don't allow droping a parent into itself
            if (dropItem is LootDirectoryViewModel lootDir && lootDir.ContainsChild(treeViewItem.Header as LootProfileEntryViewModel))
                return;

            // dropping on a rule
            if (treeViewItem.Header is LootRuleViewModel ruleTarget) {
                int index = ruleTarget.Parent.Children.IndexOf(ruleTarget);

                if (dragOverState == DragOverStates.Below)
                    index++;

                if (ruleTarget.Parent == dropItem.Parent && ruleTarget.Position > dropItem.Position)
                    index--;

                // no need to trigger a move when nothing is actually moving
                if (dropItem.Parent == ruleTarget.Parent && index == dropItem.Position)
                    return;

                UndoRedo.PushCommand(new MoveRuleCommand(dropItem, ruleTarget.Parent, index));
            }

            // dropping on a directory
            else if (treeViewItem.Header is LootDirectoryViewModel directoryTarget) {
                int index;
                LootDirectoryViewModel newParent;
                if (dragOverState == DragOverStates.Above) {
                    index = directoryTarget.Parent.Children.IndexOf(directoryTarget);
                    newParent = directoryTarget.Parent;
                }
                else if (directoryTarget.IsExpanded) {
                    index = 0;
                    newParent = directoryTarget;
                }
                else {
                    index = directoryTarget.Parent.Children.IndexOf(directoryTarget) + 1;
                    newParent = directoryTarget.Parent;
                }

                // no need to trigger a move when nothing is actually moving
                if (dropItem.Parent == newParent && index == dropItem.Position)
                    return;

                UndoRedo.PushCommand(new MoveRuleCommand(dropItem, newParent, index));
            }
            dropItem.IsSelected = true;
            isDragging = false;
        }

        private void TreeView_DragEnter(object sender, DragEventArgs e) {
            TreeViewItem treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);
            if (contextMenuOpened || treeViewItem == null)
                return;
            if (treeViewItem.Header is LootDirectoryViewModel lootDir) {
                e.Effects = DragDropEffects.Move;
            }
            else if (treeViewItem.Header is LootRuleViewModel lootRule) {
                e.Effects = DragDropEffects.Move;
            }
            else {
                e.Effects = DragDropEffects.None;
            }
        }

        private void TreeView_DragLeave(object sender, DragEventArgs e) {
            e.Effects = DragDropEffects.None;
        }

        private void TreeView_DragOver(object sender, DragEventArgs e) {
            TreeViewItem treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);
            ClearDropTarget();
            if (treeViewItem == null) {
                e.Effects = DragDropEffects.None;
                return;
            }
            currentDropTarget = (treeViewItem.Header as LootProfileEntryViewModel);
            if (e.GetPosition(treeViewItem).Y <= treeViewItem.ActualHeight / 2)
                currentDropTarget.DragOverState = DragOverStates.Above;
            else
                currentDropTarget.DragOverState = DragOverStates.Below;
        }

        private void ClearDropTarget() {
            if (currentDropTarget != null)
                currentDropTarget.DragOverState = DragOverStates.None;
            currentDropTarget = null;
        }

        private void ContextMenu_Opened(object sender, RoutedEventArgs e) {
            contextMenuOpened = true;
        }

        private void ContextMenu_Closed(object sender, RoutedEventArgs e) {
            contextMenuOpened = false;
        }

        private void TreeViewItem_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e) {
            var treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);
            if (treeViewItem != null) {
                treeViewItem.IsSelected = true;
                e.Handled = true;
            }
        }

        private void TreeViewItem_RequestBringIntoView(object sender, RequestBringIntoViewEventArgs e) {
            // todo: leaving this unhandled breaks things, but now we need to manually implement scrolling requested items into view
            e.Handled = true;
        }
    }
}
