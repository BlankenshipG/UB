using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace UBLootEditor.Lib.Behaviors {
    public static class TreeViewItemBehavior {
        public static bool GetBringSelectedItemIntoView(TreeViewItem treeViewItem) {
            return (bool)treeViewItem.GetValue(BringSelectedItemIntoViewProperty);
        }

        public static void SetBringSelectedItemIntoView(TreeViewItem treeViewItem, bool value) {
            treeViewItem.SetValue(BringSelectedItemIntoViewProperty, value);
        }

        public static readonly DependencyProperty BringSelectedItemIntoViewProperty =
            DependencyProperty.RegisterAttached(
                "BringSelectedItemIntoView",
                typeof(bool),
                typeof(TreeViewItemBehavior),
                new UIPropertyMetadata(false, BringSelectedItemIntoViewChanged));

        public static void BringSelectedItemIntoViewChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (!(args.NewValue is bool))
                return;

            var item = obj as TreeViewItem;

            if (item == null)
                return;

            if ((bool)args.NewValue)
                item.Selected += OnTreeViewItemSelected;
            else
                item.Selected -= OnTreeViewItemSelected;
        }

        public static void OnTreeViewItemSelected(object sender, RoutedEventArgs e) {
            var item = e.OriginalSource as TreeViewItem;
            item?.BringIntoView();

            // prevent this event bubbling up to any parent nodes
            e.Handled = true;
        }
    }
}
