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

namespace UBLauncher.Views {
    /// <summary>
    /// Interaction logic for SelectCharactersView.xaml
    /// </summary>
    public partial class SelectCharactersView : Window {
        public SelectCharactersView() {
            InitializeComponent();
            FilteredCharacters.SelectionChanged += (obj, e) =>
                Dispatcher.BeginInvoke(DispatcherPriority.Render, new Action(() =>
                    FilteredCharacters.UnselectAll()));
        }
    }
}
