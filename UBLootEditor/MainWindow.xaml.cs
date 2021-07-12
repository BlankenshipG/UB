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
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UBLootEditor.Lib;
using UBLootEditor.Lib.UndoRedo;
using UBLootEditor.Lib.UndoRedo.Commands;
using UBLootEditor.ViewModels;
using static UBLootEditor.ViewModels.LootProfileEntryViewModel;

namespace UBLootEditor {
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window {
        public MainWindow() {
            DataContext = new AppViewModel();
            InitializeComponent();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e) {
            if (AppViewModel.Instance.HasUnsavedChanges) {
                var res = System.Windows.Forms.MessageBox.Show("You have unsaved changes, are you sure you want exit? Unsaved changes will be lost!", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (res != System.Windows.Forms.DialogResult.OK) {
                    e.Cancel = true;
                }
            }
        }
    }
}
