using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace UBLootEditor.Lib.BindingConverters {
    [ValueConversion(typeof(Enum), typeof(string))]
    public class EnumConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) {
            if (value is string stringValue && !string.IsNullOrWhiteSpace(stringValue))
                return Enum.Parse(targetType, stringValue, true);
            return DependencyProperty.UnsetValue;
        }
    }
}
