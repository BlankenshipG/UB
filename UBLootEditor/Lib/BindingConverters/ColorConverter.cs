using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace UBLootEditor.Lib.BindingConverters {
    [ValueConversion(typeof(Color), typeof(string))]
    public class ColorConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
                return ColorTranslator.ToHtml((Color)value);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) {
            return ColorTranslator.FromHtml((string)value);
        }
    }
}
