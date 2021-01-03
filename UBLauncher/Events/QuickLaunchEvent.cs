using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Models;

namespace UBLauncher.Events {
    public class QuickLaunchEvent {
        public Account Account { get; set; }
        public Server Server { get; set; }
        public Character Character { get; set; }
    }
}
