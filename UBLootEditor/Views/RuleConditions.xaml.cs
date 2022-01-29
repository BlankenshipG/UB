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
using UBLootEditor.ViewModels.Conditions;
using static UBLootEditor.ViewModels.Conditions.LootConditionBaseViewModel;

namespace UBLootEditor.Views {
    /// <summary>
    /// Interaction logic for RuleConditions.xaml
    /// </summary>
    public partial class RuleConditions : UserControl {
        private Point startPoint;
        private DateTime startTime;
        private bool isDragging;
        private LootConditionBaseViewModel currentDropTarget = null;

        private UnDoRedo UndoRedo { get => AppViewModel.UndoRedo; }
        public RuleConditions() {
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
            startPoint = e.GetPosition(null);
            startTime = DateTime.UtcNow;
            isDragging = true;
        }

        private void TreeView_PreviewMouseMove(object sender, MouseEventArgs e) {
            if (e.LeftButton == MouseButtonState.Pressed && isDragging) {
                var mousePos = e.GetPosition(null);
                var diff = startPoint - mousePos;

                if (Math.Abs(diff.Y) > 8) {
                    var treeView = sender as TreeView;
                    var treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);

                    if (treeView == null || treeViewItem == null)
                        return;

                    var folderViewModel = treeView.SelectedItem as LootConditionBaseViewModel;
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
            if (!isDragging || DateTime.UtcNow - startTime < TimeSpan.FromMilliseconds(150))
                return;

            TreeViewItem treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);
            LootConditionBaseViewModel dropItem = null;
            var dragOverState = currentDropTarget == null ? DragOverStates.None : currentDropTarget.DragOverState;
            var formats = "";
            foreach (var format in e.Data.GetFormats(true)) {
                if (typeof(LootConditionBaseViewModel).IsAssignableFrom(Type.GetType(format)))
                    dropItem = e.Data.GetData(format) as LootConditionBaseViewModel;
            }
            //AppViewModel.Instance.StatusText = $"treeViewItem.HEader={treeViewItem.Header} dropItem={dropItem} -- {formats}";

            ClearDropTarget();

            // check that we have a valid target
            if (treeViewItem == null || treeViewItem.Header == null || dropItem == null || dropItem == treeViewItem.Header)
                return;

            // don't allow droping a parent into itself
            //if (dropItem is LootConditionBaseViewModel lootDir && lootDir.ContainsChild(treeViewItem.Header as LootConditionBaseViewModel))
            //    return;

            // dropping on a
            AppViewModel.Instance.StatusText = $"header is {treeViewItem.Header.GetType()} ";
            if (treeViewItem.Header is LootConditionBaseViewModel ruleTarget) {
                int index = ruleTarget.Parent.Children.IndexOf(ruleTarget);

                if (dragOverState == DragOverStates.Below)
                    index++;

                if (ruleTarget.Parent == dropItem.Parent && ruleTarget.Position > dropItem.Position)
                    index--;

                AppViewModel.Instance.StatusText += $"index is {index} == {dropItem.Position}";

                // no need to trigger a move when nothing is actually moving
                if (dropItem.Parent == ruleTarget.Parent && index == dropItem.Position)
                    return;

                UndoRedo.PushCommand(new MoveRuleConditionCommand(dropItem, ruleTarget.ParentRule, index));
            }
            dropItem.IsSelected = true;
            isDragging = false;
        }

        private void TreeView_DragEnter(object sender, DragEventArgs e) {
            TreeViewItem treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);
            if (treeViewItem == null)
                return;
            if (treeViewItem.Header is LootConditionBaseViewModel condition) {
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
            currentDropTarget = (treeViewItem.Header as LootConditionBaseViewModel);
            if (e.GetPosition(treeViewItem).Y <= treeViewItem.ActualHeight / 2)
                currentDropTarget.DragOverState = DragOverStates.Above;
            else
                currentDropTarget.DragOverState = DragOverStates.Below;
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

        private void ClearDropTarget() {
            if (currentDropTarget != null)
                currentDropTarget.DragOverState = DragOverStates.None;
            currentDropTarget = null;
        }
    }
}
