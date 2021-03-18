using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Markup;

namespace UBLootEditor.Lib.Extensions {
    public class EnumerationExtension : MarkupExtension {
        private Type _enumType;


        public EnumerationExtension(Type enumType) {
            if (enumType == null)
                throw new ArgumentNullException("enumType");

            EnumType = enumType;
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
              select new EnumerationMember {
                  Value = enumValue,
                  DisplayValue = GetDisplayValue(enumValue),
                  Description = GetDescription(enumValue)
              }).ToList();

            ret.Sort((a,b) => a.DisplayValue.CompareTo(b.DisplayValue));

            return ret.ToArray();
        }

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

        public class EnumerationMember {
            public string DisplayValue { get; set; }
            public object Value { get; set; }
            public string Description { get; set; }
        }
    }
}
