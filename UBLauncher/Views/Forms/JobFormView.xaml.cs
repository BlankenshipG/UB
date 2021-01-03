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
using System.Windows.Threading;

namespace UBLauncher.Views.Forms {
    /// <summary>
    /// Interaction logic for TestView.xaml
    /// </summary>
    public partial class JobFormView : Window {
        public JobFormView() {
            InitializeComponent();
            Actions.SelectionChanged += (obj, e) =>
                Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
                    Actions.UnselectAll()));
        }
    }
}
