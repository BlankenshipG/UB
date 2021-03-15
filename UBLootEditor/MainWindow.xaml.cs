using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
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
using UBLootEditor.Lib;
using UBLootEditor.ViewModels;
using static UBLootEditor.ViewModels.LootProfileEntryViewModel;

namespace UBLootEditor {
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window {
        private Point startPoint;
        private DateTime startTime;
        private bool contextMenuOpened;
        private bool isDragging;
        private LootProfileEntryViewModel currentDropTarget = null;

        public MainWindow() {
            DataContext = new AppViewModel();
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
                    DragDrop.DoDragDrop(treeViewItem, dragData, DragDropEffects.Move);
                }
            }
            else {
                isDragging = false;
            }
        }

        private void TreeView_Drop(object sender, DragEventArgs e) {
            if (contextMenuOpened || !isDragging || DateTime.UtcNow - startTime < TimeSpan.FromMilliseconds(150))
                return;
            var treeView = sender as TreeView;
            LootProfileEntryViewModel dropItem = null;
            TreeViewItem treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);
            if (e.Data.GetDataPresent(typeof(LootDirectoryViewModel))) {
                dropItem = e.Data.GetData(typeof(LootDirectoryViewModel)) as LootDirectoryViewModel;
            }
            else if (e.Data.GetDataPresent(typeof(LootRuleViewModel))) {
                dropItem = e.Data.GetData(typeof(LootRuleViewModel)) as LootRuleViewModel;
            }
            var dragOverState = currentDropTarget == null ? DragOverStates.None : currentDropTarget.DragOverState;
            ClearDropTarget();

            if (treeViewItem == null || treeViewItem.Header == null || dropItem == null || dropItem == treeViewItem.Header)
                return;

            if (dropItem is LootDirectoryViewModel lootDir && lootDir.ContainsChild(treeViewItem.Header as LootProfileEntryViewModel))
                return;

            if (treeViewItem.Header is LootRuleViewModel ruleTarget) {
                var mod = (ruleTarget.Parent == dropItem.Parent && ruleTarget.Parent.Children.IndexOf(ruleTarget) > dropItem.Parent.Children.IndexOf(dropItem)) ? 0 : 1;
                if (dragOverState == DragOverStates.Above)
                    mod--;
                ruleTarget.Parent.InsertChild(dropItem, ruleTarget.Parent.Children.IndexOf(ruleTarget) + mod);
            }
            else if (treeViewItem.Header is LootDirectoryViewModel directoryTarget) {
                var mod = (directoryTarget.Parent == dropItem.Parent && directoryTarget.Parent.Children.IndexOf(directoryTarget) > dropItem.Parent.Children.IndexOf(dropItem)) ? -1 : 0;
                if (dragOverState == DragOverStates.Above)
                    directoryTarget.Parent.InsertChild(dropItem, directoryTarget.Parent.Children.IndexOf(directoryTarget) + mod);
                else if (directoryTarget.IsExpanded)
                    directoryTarget.InsertChild(dropItem, 0);
                else if (directoryTarget.Parent.Children.IndexOf(directoryTarget) + 1 == dropItem.Parent.Children.IndexOf(dropItem))
                    return;
                else {
                    mod = (directoryTarget.Parent == dropItem.Parent && directoryTarget.Parent.Children.IndexOf(directoryTarget) > dropItem.Parent.Children.IndexOf(dropItem)) ? 0 : 1;
                    directoryTarget.Parent.InsertChild(dropItem, directoryTarget.Parent.Children.IndexOf(directoryTarget) + mod);
                }
            }
            dropItem.IsSelected = true;
            isDragging = false;
        }

        private void TreeView_DragEnter(object sender, DragEventArgs e) {
            if (contextMenuOpened)
                return;
            if (e.Data.GetDataPresent(typeof(LootDirectoryViewModel))) {
                //(DataContext as AppViewModel).StatusText = $"Drag Enter: {(e.Data.GetData(typeof(LootDirectoryViewModel)) as LootDirectoryViewModel).Name}";
            }
            else if (e.Data.GetDataPresent(typeof(LootRuleViewModel))) {
                //(DataContext as AppViewModel).StatusText = $"Drag Enter: {(e.Data.GetData(typeof(LootRuleViewModel)) as LootRuleViewModel).Name}";
            }
            else {
                e.Effects = DragDropEffects.None;
            }
        }

        private void TreeView_DragOver(object sender, DragEventArgs e) {
            TreeViewItem treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);
            ClearDropTarget();
            if (treeViewItem == null)
                return;
            currentDropTarget = (treeViewItem.Header as LootProfileEntryViewModel);
            if (e.GetPosition(treeViewItem).Y <= treeViewItem.ActualHeight / 2)
                currentDropTarget.DragOverState = DragOverStates.Above;
            else
                currentDropTarget.DragOverState = DragOverStates.Below;
            //(DataContext as AppViewModel).StatusText = $"Drag Over: {currentDropTarget.Name} {DateTime.UtcNow.Ticks} {e.GetPosition(treeViewItem)}";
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
            e.Handled = true;
        }
    }
}
