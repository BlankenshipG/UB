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

namespace UBLootEditor.Views {
    /// <summary>
    /// Interaction logic for PropertyComboBox.xaml
    /// </summary>
    public partial class PropertyComboBox : UserControl {
        public PropertyComboBox() {
            InitializeComponent();
        }

        public object PropertyEnum {
            get { return (object)GetValue(PropertyEnumProperty); }
            set { SetValue(PropertyEnumProperty, value); }
        }

        // Using a DependencyProperty as the backing store for PropertyEnum.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty PropertyEnumProperty =
            DependencyProperty.Register("PropertyEnum", typeof(object), typeof(PropertyComboBox), new PropertyMetadata(0));

        public object SelectedValue {
            get { return (object)GetValue(SelectedValueProperty); }
            set { SetValue(SelectedValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for PropertyEnum.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SelectedValueProperty =
            DependencyProperty.Register("SelectedValue", typeof(object), typeof(PropertyComboBox), new PropertyMetadata(0));


    }
}
