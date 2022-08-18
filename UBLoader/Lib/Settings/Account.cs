using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBLoader.Lib.Settings {
    public class Account<T> : Setting<T> {
        public Account(T initialValue) : base(initialValue) {
            SettingType = SettingType.Account;
        }
    }
}
