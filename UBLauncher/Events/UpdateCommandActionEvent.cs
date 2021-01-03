using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Models;
using UBLauncher.Models.LoginActions;

namespace UBLauncher.Events {
    public class UpdateCommandActionEvent {
        public CommandAction CommandAction { get; set; }
    }
}
