using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBLoader.Lib.Settings {
    public class HudComponent<T> : Setting<T> {
            public HudComponent(T initialValue) : base(initialValue) {
                SettingType = SettingType.GameEvent;
            }
        }
    }
}
