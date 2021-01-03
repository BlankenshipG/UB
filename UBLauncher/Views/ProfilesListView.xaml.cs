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

namespace UBLauncher.Views {
    /// <summary>
    /// Interaction logic for ProfilesListView.xaml
    /// </summary>
    public partial class ProfilesListView : UserControl {
        private readonly SolidColorBrush activeBrush;

        public ProfilesListView() {
            InitializeComponent();

            activeBrush = new SolidColorBrush(Color.FromArgb(0xFF, 0x3F, 0x3F, 0x46));
        }
    }
}
