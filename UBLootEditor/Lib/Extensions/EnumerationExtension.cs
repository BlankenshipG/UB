using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Media;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Markup;
using UBLootEditor.Lib.Constants;

namespace UBLootEditor.Lib.Extensions {
    public class EnumerationExtension : MarkupExtension {
        private Type _enumType;
        private Func<object, bool> _filterFunc = null;

        public EnumerationExtension(Type enumType) {
            if (enumType == null)
                throw new ArgumentNullException("enumType");

            EnumType = enumType;
        }

        public EnumerationExtension(Type enumType, Func<object, bool> filterFunc = null) {
            if (enumType == null)
                throw new ArgumentNullException("enumType");

            EnumType = enumType;
            _filterFunc = filterFunc;
        }

        public Type EnumType {
            get { return _enumType; }
            private set {
                if (_enumType == value)
                    return;

                var enumType = Nullable.GetUnderlyingType(value) ?? value;

                if (enumType.IsEnum == false)
                    throw new ArgumentException("Type must be an Enum.");

                _enumType = value;
            }
        }

        public override object ProvideValue(IServiceProvider serviceProvider) {
            var enumValues = Enum.GetValues(EnumType);

            var ret = (
              from object enumValue in enumValues
              where _filterFunc == null || _filterFunc.Invoke(enumValue)
              select new EnumerationMember {
                  Value = enumValue,
                  DisplayValue = GetDisplayValue(enumValue),
                  Description = GetDescription(enumValue),
                  ForegroundColor = GetForegroundColor(enumValue),
              }).ToList();

            ret.Sort((a,b) => a.DisplayValue.CompareTo(b.DisplayValue));

            return ret.ToArray();
        }

        private static Brush NormalBrush = new SolidColorBrush(Color.FromRgb(0, 0, 0));
        private static Brush RequiresIDBrush = new SolidColorBrush(Color.FromRgb(255, 0, 0));

        private string GetDescription(object enumValue) {
            var descriptionAttribute = EnumType
              .GetField(enumValue.ToString())
              .GetCustomAttributes(typeof(DescriptionAttribute), false)
              .FirstOrDefault() as DescriptionAttribute;
            return descriptionAttribute != null ? descriptionAttribute.Description : enumValue.ToString();
        }

        private string GetDisplayValue(object enumValue) {
            return Regex.Replace(
                Regex.Replace(
                    enumValue.ToString(),
                    @"(\P{Ll})(\P{Ll}\p{Ll})",
                    "$1 $2"
                ),
                @"(\p{Ll})(\P{Ll})",
                "$1 $2"
            );
        }

        private Brush GetForegroundColor(object enumValue) {
            var requiresServerDataAttribute = EnumType
              .GetField(enumValue.ToString())
              .GetCustomAttributes(typeof(RequiresServerDataAttribute), false)
              .FirstOrDefault() as RequiresServerDataAttribute;
            return requiresServerDataAttribute != null ? RequiresIDBrush : NormalBrush;
        }

        public class EnumerationMember {
            public string DisplayValue { get; set; }
            public object Value { get; set; }
            public string Description { get; set; }
            public Brush ForegroundColor { get; set; }
        }
    }
}
