using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;

namespace UBLauncher.Models {
    class RemoteServer {
        public int Id { get; set; }

        public Guid Guid { get; set; }

        public bool IsNotImported {
            get {
                return Database.Servers.Items.Where(s => s.Name == Name).Count() == 0;
            }
        }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public string WebsiteUrl { get; set; } = "";

        public string DiscordUrl { get; set; } = "";

        public string Type { get; set; } = "";

        public string Host { get; set; } = "";

        public int Port { get; set; } = 9000;

        public ServerType ServerType { get; set; } = ServerType.ACE;

        public bool ReadOnlyDat { get; set; } = true;
    }
}
