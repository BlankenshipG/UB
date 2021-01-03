using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading;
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
using UBLauncher.ViewModels;

namespace UBLauncher.Views {
    public class LogEntryView {
        public DateTime DateTime { get; set; }

        public int Index { get; set; }

        public string Message { get; set; }
    }

    public class CollapsibleLogEntry : LogEntryView {
        public List<LogEntryView> Contents { get; set; }
    }

    /// <summary>
    /// Interaction logic for ChatView.xaml
    /// </summary>
    public partial class ChatView : UserControl {
        private readonly SolidColorBrush activeBrush;

        public ChatView() {
            InitializeComponent();

            activeBrush = new SolidColorBrush(Color.FromArgb(0xFF, 0x3F, 0x3F, 0x46));

            //ShowGlobalDefaults.Background = activeBrush;
        }

        private void NavItem_Click(object sender, RoutedEventArgs e) {
            var menuitem = sender as Button;
            var panel = menuitem.Parent as StackPanel;

            foreach (var child in panel.Children) {
                if (child.GetType() == typeof(Button)) {
                    ((Button)child).Background = Brushes.Transparent;
                }
                if (child.GetType() == typeof(StackPanel)) {
                    foreach (var subchild in ((StackPanel)child).Children) {
                        if (child.GetType() == typeof(Button)) {
                            ((Button)subchild).Background = Brushes.Transparent;
                        }
                    }
                }
            }

            menuitem.Background = activeBrush;
        }

        private bool AutoScroll = true;
        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e) {
            // User scroll event : set or unset autoscroll mode
            if (e.ExtentHeightChange == 0) {   // Content unchanged : user scroll event
                if ((e.Source as ScrollViewer).VerticalOffset == (e.Source as ScrollViewer).ScrollableHeight) {   // Scroll bar is in bottom
                                                                                                                  // Set autoscroll mode
                    AutoScroll = true;
                }
                else {   // Scroll bar isn't in bottom
                         // Unset autoscroll mode
                    AutoScroll = false;
                }
            }

            // Content scroll event : autoscroll eventually
            if (AutoScroll && e.ExtentHeightChange != 0) {   // Content changed and autoscroll mode set
                                                             // Autoscroll
                (e.Source as ScrollViewer).ScrollToVerticalOffset((e.Source as ScrollViewer).ExtentHeight);
            }
        }
    }
}
