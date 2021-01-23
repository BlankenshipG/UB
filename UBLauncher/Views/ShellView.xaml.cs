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
using System.Windows.Shapes;

namespace UBLauncher.Views {
    /// <summary>
    /// Interaction logic for MainWindowView.xaml
    /// </summary>
    public partial class ShellView : Window {
        private readonly SolidColorBrush activeBrush;
        public ShellView() {
            InitializeComponent();

            activeBrush = new SolidColorBrush(Color.FromArgb(0xFF, 0x3F, 0x3F, 0x46));
            ShowProfiles.Background = activeBrush;
        }

        private void NavItem_Click(object sender, RoutedEventArgs e) {
            var menuitem = sender as MenuItem;
            var panel = menuitem.Parent as Menu;
            foreach (var child in panel.Items)
                ((MenuItem)child).Background = Brushes.Transparent;

            menuitem.Background = activeBrush;
        }
    }
}
