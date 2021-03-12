using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using UBLootEditor.Lib;
using UBLootEditor.ViewModels;

namespace UBLootEditor {
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window {
        private Point startPoint;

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
            startPoint = e.GetPosition(null);
        }

        private void TreeView_PreviewMouseMove(object sender, MouseEventArgs e) {
            if (e.LeftButton == MouseButtonState.Pressed) {
                var mousePos = e.GetPosition(null);
                var diff = startPoint - mousePos;

                if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance
                    || Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance) {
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
        }

        private void TreeView_Drop(object sender, DragEventArgs e) {
            if (e.Data.GetDataPresent(typeof(LootDirectoryViewModel))) {
                var dropItem = e.Data.GetData(typeof(LootDirectoryViewModel)) as LootDirectoryViewModel;
                var treeViewItem = FindAncestor((DependencyObject)e.OriginalSource);

                if (treeViewItem.Header is LootDirectoryViewModel dropTarget) {
                    dropTarget.AddChild(dropItem);
                }
            }
        }

        private void TreeView_DragEnter(object sender, DragEventArgs e) {
            if (!e.Data.GetDataPresent(typeof(LootDirectoryViewModel))) {
                e.Effects = DragDropEffects.None;
            }
        }
    }
}
