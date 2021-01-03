using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UBLauncher.Models {
    public class ImportedServer : DependencyObject {
        public int Id { get; set; }

        public Guid Guid { get; set; }

        public bool ShouldImport { get; set; }

        public int ActiveAccounts { get; set; }

        public int ActiveCharacters { get; set; }

        public List<ImportedAccount> Accounts { get; set; } = new List<ImportedAccount>();

        public string Title {
            get {
                var accounts = Accounts.Count();
                var characters = Accounts.Sum(a => a.Characters.Count);
                return $"{Name} ({accounts} accounts, {characters} characters)";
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

        public Server Server { get; set; }
    }
}
