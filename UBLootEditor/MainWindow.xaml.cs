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
        public MainWindow() {
            var parser = new UTLParser(@"C:\Games\VirindiPlugins\VirindiTank\LootSnobV4.utl");
            var profile = parser.Parse();
            LootProfileViewModel VM = new LootProfileViewModel(profile);
            DataContext = VM;
            InitializeComponent();
        }
    }
}
