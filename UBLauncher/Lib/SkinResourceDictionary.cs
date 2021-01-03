using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UBLauncher.Lib {
    public class SkinResourceDictionary : ResourceDictionary {
        private Uri _source;
        public Uri ThemeSource {
            get { return _source; }
            set {
                _source = value;
                UpdateSource();
            }
        }

        private void UpdateSource() {
            base.Source = _source;
        }
    }
}
