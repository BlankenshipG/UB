using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Models;

namespace UBLauncher.Lib {
    public class ItemHelper : DependencyObject {
        public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.RegisterAttached("IsChecked", typeof(bool?), typeof(ItemHelper), new PropertyMetadata(false, new PropertyChangedCallback(OnIsCheckedPropertyChanged)));

        private static void OnIsCheckedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is ImportedServer && ((bool?)e.NewValue).HasValue)
                foreach (ImportedAccount p in (d as ImportedServer).Accounts)
                    ItemHelper.SetIsChecked(p, (bool?)e.NewValue);

            if (d is ImportedAccount) {
                int checkedcount = ((d as ImportedAccount).GetValue(ItemHelper.ParentProperty) as ImportedServer).Accounts.Where(x => ItemHelper.GetIsChecked(x) == true).Count();
                int uncheckedcount = ((d as ImportedAccount).GetValue(ItemHelper.ParentProperty) as ImportedServer).Accounts.Where(x => ItemHelper.GetIsChecked(x) == false).Count();
                if (uncheckedcount > 0 && checkedcount > 0) {
                    ItemHelper.SetIsChecked((d as ImportedAccount).GetValue(ItemHelper.ParentProperty) as DependencyObject, null);
                    return;
                }
                if (checkedcount > 0) {
                    ItemHelper.SetIsChecked((d as ImportedAccount).GetValue(ItemHelper.ParentProperty) as DependencyObject, true);
                    return;
                }
                ItemHelper.SetIsChecked((d as ImportedAccount).GetValue(ItemHelper.ParentProperty) as DependencyObject, false);
            }
        }
        public static void SetIsChecked(DependencyObject element, bool? IsChecked) {
            element.SetValue(ItemHelper.IsCheckedProperty, IsChecked);
        }
        public static bool? GetIsChecked(DependencyObject element) {
            return (bool?)element.GetValue(ItemHelper.IsCheckedProperty);
        }

        public static readonly DependencyProperty ParentProperty = DependencyProperty.RegisterAttached("Parent", typeof(object), typeof(ItemHelper));

        public static void SetParent(DependencyObject element, object Parent) {
            element.SetValue(ItemHelper.ParentProperty, Parent);
        }
        public static object GetParent(DependencyObject element) {
            return (object)element.GetValue(ItemHelper.ParentProperty);
        }
    }
}
