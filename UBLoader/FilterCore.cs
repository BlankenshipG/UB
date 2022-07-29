using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Decal.Adapter;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace UBLoader {
    [FriendlyName("UtilityBelt")]
    public class FilterCore : FilterBase {

        public FilterCore() {

        }

        protected override void Startup() {
            try {

            }
            catch (Exception ex) { LogException(ex); }
        }

        protected override void Shutdown() {
            try {

            }
            catch (Exception ex) { LogException(ex); }
        }

        private void LogException(Exception ex) {

        }
    }
}