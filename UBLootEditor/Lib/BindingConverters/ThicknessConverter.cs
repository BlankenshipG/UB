using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using static UBLootEditor.ViewModels.LootProfileEntryViewModel;

namespace UBLootEditor.Lib.BindingConverters {
    [ValueConversion(typeof(DragOverStates), typeof(Thickness))]
    public class ThicknessConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            DragOverStates state = (DragOverStates)value;
            return new Thickness(0, state == DragOverStates.Above ? 1 : 0, 0, state == DragOverStates.Below ? 1 : 0);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) {
            if (value is Thickness thickness)
                return thickness.Top == 1 ? DragOverStates.Above : (thickness.Bottom == 1 ? DragOverStates.Below : 0);
            return DependencyProperty.UnsetValue;
        }
    }
}
