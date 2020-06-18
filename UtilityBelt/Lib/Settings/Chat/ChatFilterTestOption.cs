using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Settings.Chat {
    public class ChatFilterTestOption : SectionBase {
        private bool testTag;
        [DefaultValue(true)]
        [Summary("Enabled / Disabled")]
        public bool TestTag {
            get { return testTag; }
            set {
                if (testTag == value) return;
                testTag = value;
                OnPropertyChanged("TestTag");
            }
        }

        public ChatFilterTestOption(SectionBase parent, bool show) : base(parent) {
            //HealKit = show;
            TestTag = show;
        }

        new public string ToString() {
            return $"TestTag:{TestTag}";
        }

        public bool Equals(ChatFilterTestOption obj) {
            return ToString() == obj.ToString();
        }
    }


}
